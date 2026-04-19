using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using ProductManagement.DTOs;
using ProductManagement.Models;
using ProductManagement.Repositories;

namespace ProductManagement.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<ProductDto>> GetAllProductsAsync()
        {
            var products = await _unitOfWork.Products
                .GetAll()
                .Select(p => new ProductDto
                {
                    ProductID = p.ProductID,
                    ProductName = p.ProductName,
                    CategoryID = p.CategoryID,
                    CategoryName = p.Category.CategoryName,
                    SupplierID = p.SupplierID,
                    SupplierName = p.Supplier.CompanyName,
                    SupplierCountry = p.Supplier.Country,
                    SupplierCity = p.Supplier.City,
                    UnitPrice = p.UnitPrice,
                    UnitsInStock = p.UnitsInStock
                }).ToListAsync();

            return products;
        }
        public async Task<ProductDto> GetProductByIdAsync(int id)
        {
            // ============================================================
            // ARCHITECT NOTE:
            // EF6, Select() projection içinde başka bir repository metodunu
            // SQL'e çeviremez — "cannot be translated into a store expression".
            // Çözüm: İki ayrı sorgu, sonra C# tarafında birleştir.
            // EF6 cannot translate nested repository calls inside Select().
            // Solution: Two separate queries, then combine in C# memory.
            // Bu yaklaşım N+1 sorgu değil — sadece 2 sabit sorgu.
            // This is NOT N+1 — it's exactly 2 fixed queries.
            // ============================================================

            // Sorgu 1: Ürün bilgisi / Query 1: Product info
            var product = await _unitOfWork.Products
                .Find(p => p.ProductID == id)
                .Select(p => new ProductDto
                {
                    ProductID = p.ProductID,
                    ProductName = p.ProductName,
                    CategoryID = p.CategoryID,
                    SupplierID = p.SupplierID,
                    SupplierCountry = p.Supplier.Country,
                    SupplierCity = p.Supplier.City,
                    UnitPrice = p.UnitPrice,
                    UnitsInStock = p.UnitsInStock
                })
                .FirstOrDefaultAsync();

            if (product == null) return null;

            // Sorgu 2: Alt tedarikçi bilgisi — ayrı sorgu olarak
            // Query 2: Sub-supplier info — as a separate query
            var subDetail = await _unitOfWork.ProductSupplierDetails
                .Find(d => d.ProductID == id)
                .Select(d => new { d.SubSupplierID, d.RelationType })
                .FirstOrDefaultAsync();

            // C# tarafında birleştir — EF expression tree sorunu yok
            // Combine in C# memory — no EF expression tree issue
            if (subDetail != null)
            {
                product.SubSupplierID = subDetail.SubSupplierID;
                product.SubRelationType = subDetail.RelationType;
            }

            return product;
        }
        //    public async Task<ProductDto> GetProductByIdAsync(int id)
        //    {
        //        var product = await _unitOfWork.Products
        //            .Find(p => p.ProductID == id)
        //            .Select(p => new ProductDto
        //            {
        //                ProductID = p.ProductID,
        //                ProductName = p.ProductName,
        //                CategoryID = p.CategoryID,
        //                SupplierID = p.SupplierID,
        //                SupplierCountry = p.Supplier.Country,
        //                SupplierCity = p.Supplier.City,
        //                SubSupplierID = _unitOfWork.ProductSupplierDetails
        //.Find(d => d.ProductID == id)
        //.Select(d => (int?)d.SubSupplierID)
        //.FirstOrDefault(),

        //                SubRelationType = _unitOfWork.ProductSupplierDetails
        //.Find(d => d.ProductID == id)
        //.Select(d => d.RelationType)
        //.FirstOrDefault(),
        //                UnitPrice = p.UnitPrice,
        //                UnitsInStock = p.UnitsInStock,
        //            }).FirstOrDefaultAsync();

        //        return product;
        //    }

        //public async Task<bool> UpdateProductAsync(UpdateProductDto productDto)
        //{
        //    var product = await _unitOfWork.Products.GetByIdAsync(productDto.ProductID);
        //    if (product == null) return false;

        //    product.ProductName = productDto.ProductName;
        //    product.CategoryID = productDto.CategoryID;
        //    product.SupplierID = productDto.SupplierID;
        //    product.UnitPrice = productDto.UnitPrice;
        //    product.UnitsInStock = productDto.UnitsInStock;

        //    _unitOfWork.Products.Update(product);
        //    await _unitOfWork.CompleteAsync();
        //    return true;
        //}
        //public async Task<(bool Success, string Message)> UpdateProductAsync(UpdateProductDto productDto)
        //{
        //    // Validation
        //    if (productDto == null)
        //        return (false, "Ürün bilgisi boş olamaz");

        //    if (string.IsNullOrWhiteSpace(productDto.ProductName))
        //        return (false, "Ürün adı zorunludur");

        //    if (productDto.ProductName.Length > 40)
        //        return (false, "Ürün adı maksimum 40 karakter olabilir");

        //    if (productDto.UnitPrice <= 0)
        //        return (false, "Fiyat 0'dan büyük olmalıdır");

        //    if (productDto.UnitsInStock < 0)
        //        return (false, "Stok negatif olamaz");

        //    var product = await _unitOfWork.Products.GetByIdAsync(productDto.ProductID);
        //    if (product == null)
        //        return (false, "Ürün bulunamadı");

        //    product.ProductName = productDto.ProductName;
        //    product.CategoryID = productDto.CategoryID;
        //    product.SupplierID = productDto.SupplierID;
        //    product.UnitPrice = productDto.UnitPrice;
        //    product.UnitsInStock = productDto.UnitsInStock;

        //    _unitOfWork.Products.Update(product);
        //    await _unitOfWork.CompleteAsync();

        //    return (true, "Ürün başarıyla güncellendi");
        //}

        public async Task<(bool Success, string Message)> UpdateProductAsync(UpdateProductDto productDto)
        {
            if (productDto == null)
                return (false, "Ürün bilgisi boş olamaz");

            if (string.IsNullOrWhiteSpace(productDto.ProductName))
                return (false, "Ürün adı zorunludur");

            var product = await _unitOfWork.Products.GetByIdAsync(productDto.ProductID);
            if (product == null)
                return (false, "Ürün bulunamadı");

            // Ürün bilgilerini güncelle
            product.ProductName = productDto.ProductName;
            product.CategoryID = productDto.CategoryID;
            product.UnitPrice = productDto.UnitPrice;
            product.UnitsInStock = productDto.UnitsInStock;

            // Tedarikçi değiştiyse
            if (productDto.SupplierID.HasValue && product.SupplierID != productDto.SupplierID)
            {
                product.SupplierID = productDto.SupplierID;
            }

            // Tedarikçinin ülke ve şehir bilgilerini güncelle
            if (!string.IsNullOrEmpty(productDto.SupplierCountry) || !string.IsNullOrEmpty(productDto.SupplierCity))
            {
                int supplierId = productDto.SupplierID ?? product.SupplierID ?? 0;

                if (supplierId > 0)
                {
                    var supplier = await _unitOfWork.Suppliers.GetByIdAsync(supplierId);
                    if (supplier != null)
                    {
                        if (!string.IsNullOrEmpty(productDto.SupplierCountry))
                            supplier.Country = productDto.SupplierCountry;

                        if (!string.IsNullOrEmpty(productDto.SupplierCity))
                            supplier.City = productDto.SupplierCity;

                        _unitOfWork.Suppliers.Update(supplier);
                    }
                }
            }
            // ============================================================
            // Dosya: Services/ProductService.cs
            // UpdateProductAsync metodu içinde
            // _unitOfWork.Products.Update(product); satırının HEMEN ÜSTÜNE ekle
            // ADD JUST BEFORE _unitOfWork.Products.Update(product); line
            // ============================================================

            // Alt tedarikçi seçilmişse kaydet ya da güncelle (UPSERT pattern)
            // Save or update sub-supplier if selected (UPSERT pattern)
            //
            // ARCHITECT NOTE:
            // UPSERT = INSERT or UPDATE in one operation.
            // Kayıt varsa güncelle, yoksa ekle — idempotent davranış.
            // If record exists update it, otherwise insert — idempotent behavior.
            if (productDto.SubSupplierID.HasValue && productDto.SubSupplierID.Value > 0)
            {
                var existingDetail = _unitOfWork.ProductSupplierDetails
                    .Find(d => d.ProductID == productDto.ProductID)
                    .FirstOrDefault();

                if (existingDetail != null)
                {
                    // UPDATE — mevcut kaydı güncelle / update existing record
                    existingDetail.SubSupplierID = productDto.SubSupplierID.Value;
                    existingDetail.RelationType = productDto.SubRelationType ?? "subsidiary";
                    existingDetail.UpdatedAt = DateTime.Now;
                    _unitOfWork.ProductSupplierDetails.Update(existingDetail);
                }
                else
                {
                    // INSERT — yeni kayıt ekle / insert new record
                    _unitOfWork.ProductSupplierDetails.Add(new ProductSupplierDetail
                    {
                        ProductID = productDto.ProductID,
                        SubSupplierID = productDto.SubSupplierID.Value,
                        RelationType = productDto.SubRelationType ?? "subsidiary",
                        CreatedAt = DateTime.Now
                    });
                }
            }
            _unitOfWork.Products.Update(product);
            await _unitOfWork.CompleteAsync();

            return (true, "Ürün başarıyla güncellendi");
        }
        public async Task<List<CascadingDto>> GetCategoriesAsync()
        {
            var categories = await _unitOfWork.Categories
                .GetAll()
                .Select(c => new CascadingDto { Id = c.CategoryID, Name = c.CategoryName })
                .ToListAsync();
            return categories;
        }

        public async Task<List<SupplierCascadingDto>> GetSuppliersAsync()
        {
            var suppliers = await _unitOfWork.Suppliers
                .GetAll()
                .Select(s => new SupplierCascadingDto
                {
                    SupplierID = s.SupplierID,
                    CompanyName = s.CompanyName,
                    Country = s.Country,
                    City = s.City
                }).ToListAsync();
            return suppliers;
        }

        public async Task<List<CascadingDto>> GetCountriesAsync()
        {
            var countries = await _unitOfWork.Suppliers
                .GetAll()
                .Where(s => !string.IsNullOrEmpty(s.Country))
                .Select(s => s.Country)
                .Distinct()
                .Select(c => new CascadingDto { Id = 0, Name = c })
                .ToListAsync();
            return countries;
        }

        //public async Task<List<CascadingDto>> GetCitiesByCountryAsync(string country)
        //{
        //    var cities = await _unitOfWork.Suppliers
        //        .GetAll()
        //        .Where(s => s.Country == country && !string.IsNullOrEmpty(s.City))
        //        .Select(s => s.City)
        //        .Distinct()
        //        .Select(c => new CascadingDto { Id = 0, Name = c })
        //        .ToListAsync();
        //    return cities;
        //}
        public async Task<List<CityDto>> GetCitiesByCountryAsync(string country)
        {
            var cities = await _unitOfWork.Suppliers
                .GetAll()
                .Where(s => s.Country == country && !string.IsNullOrEmpty(s.City))
                .Select(s => new CityDto
                {
                    CityId = s.SupplierID,  // Benzersiz ID için SupplierID kullanıyoruz
                    CityName = s.City,
                    CountryName = s.Country
                })
                .Distinct()
                .ToListAsync();

            return cities;
        }
        // ============================================================
        // Dosya: Services/ProductService.cs
        // SINIFIN SONUNA EKLE — GetCitiesByCountryAsync metodunun ALTINA
        // ADD TO END OF CLASS — BELOW GetCitiesByCountryAsync method
        // ============================================================

        /// <summary>
        /// Verilen ana tedarikçinin alt tedarikçilerini getirir.
        /// Returns sub-suppliers of the given parent supplier.
        ///
        /// ARCHITECT NOTE:
        /// Sadece IsActive=true olan ilişkiler döner.
        /// Soft delete pattern: fiziksel silme yerine IsActive=false.
        /// Only IsActive=true relations are returned.
        /// Soft delete pattern: IsActive=false instead of physical deletion.
        /// </summary>
        public async Task<List<SubSupplierDto>> GetSubSuppliersAsync(int parentSupplierID)
        {
            // Geçersiz ID için boş liste döndür — exception fırlatma
            // Return empty list for invalid ID — don't throw exception
            if (parentSupplierID <= 0)
                return new List<SubSupplierDto>();

            // SupplierRelations → Suppliers (child taraf) JOIN
            // SupplierRelations → Suppliers (child side) JOIN
            var subSuppliers = await _unitOfWork.SupplierRelations
                .Find(r => r.ParentSupplierID == parentSupplierID && r.IsActive)
                .Select(r => new SubSupplierDto
                {
                    SupplierID = r.ChildSupplierID,
                    CompanyName = r.ChildSupplier.CompanyName,
                    RelationType = r.RelationType
                })
                .OrderBy(s => s.CompanyName)   // Alfabetik / Alphabetical
                .ToListAsync();

            return subSuppliers;
        }
    }
}