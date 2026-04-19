using System.Collections.Generic;
using System.Threading.Tasks;
using ProductManagement.DTOs;

namespace ProductManagement.Services
{
    public interface IProductService
    {
        Task<List<ProductDto>> GetAllProductsAsync();
        Task<ProductDto> GetProductByIdAsync(int id);
        // Task<bool> UpdateProductAsync(UpdateProductDto productDto);
        Task<(bool Success, string Message)> UpdateProductAsync(UpdateProductDto productDto);
        Task<List<CascadingDto>> GetCategoriesAsync();
        Task<List<SupplierCascadingDto>> GetSuppliersAsync();
        Task<List<CascadingDto>> GetCountriesAsync();
        //  Task<List<CascadingDto>> GetCitiesByCountryAsync(string country);
        Task<List<CityDto>> GetCitiesByCountryAsync(string country);
        // ============================================================
        // Dosya: Services/IProductService.cs
        // MEVCUT INTERFACE'E EKLE — GetCitiesByCountryAsync satırının ALTINA
        // ADD TO EXISTING INTERFACE — BELOW GetCitiesByCountryAsync line
        // ============================================================

        /// <summary>
        /// Verilen tedarikçinin alt tedarikçilerini getirir.
        /// Returns sub-suppliers for the given parent supplier.
        /// </summary>
        Task<List<SubSupplierDto>> GetSubSuppliersAsync(int parentSupplierID);
    }
}