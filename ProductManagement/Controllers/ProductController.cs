using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using Newtonsoft.Json;
using ProductManagement.DTOs;
using ProductManagement.Services;

namespace ProductManagement.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        //[HttpGet]
        //public async Task<ActionResult> Index()
        //{
        //    var products = await _productService.GetAllProductsAsync();
        //    var categories = await _productService.GetCategoriesAsync();
        //    var suppliers = await _productService.GetSuppliersAsync();
        //    var countries = await _productService.GetCountriesAsync();

        //    ViewBag.Categories = categories;
        //    ViewBag.Suppliers = suppliers;
        //    ViewBag.Countries = countries;

        //    return View(products);
        //}
        [HttpGet]
        public async Task<ActionResult> Index()
        {
            var products = await _productService.GetAllProductsAsync();
            var categories = await _productService.GetCategoriesAsync();
            var suppliers = await _productService.GetSuppliersAsync();
            var countries = await _productService.GetCountriesAsync();

            var viewModel = new ProductPageViewModel
            {
                Products = products,
                Categories = categories,
                Suppliers = suppliers,
                Countries = countries,
                CategoriesJson = JsonConvert.SerializeObject(categories),
                SuppliersJson = JsonConvert.SerializeObject(suppliers),
                CountriesJson = JsonConvert.SerializeObject(countries),
                SubSuppliersJson = "[]",
            };

            return View(viewModel);
        }
        [HttpGet]
        public async Task<JsonResult> GetProduct(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            return Json(new { Success = true, Data = product }, JsonRequestBehavior.AllowGet);
        }

        //[HttpGet]
        //public async Task<JsonResult> GetCitiesByCountry(string country)
        //{
        //    var cities = await _productService.GetCitiesByCountryAsync(country);
        //    return Json(new { Success = true, Data = cities }, JsonRequestBehavior.AllowGet);
        //}
        [HttpGet]
        public async Task<JsonResult> GetCitiesByCountry(string country)
        {
            var cities = await _productService.GetCitiesByCountryAsync(country);
            return Json(new { Success = true, Data = cities }, JsonRequestBehavior.AllowGet);
        }
        // ============================================================
        // Dosya: Controllers/ProductController.cs
        // GetCitiesByCountry action'ının HEMEN ALTINA ekle
        // ADD IMMEDIATELY BELOW GetCitiesByCountry action
        // ============================================================

        /// <summary>
        /// AJAX endpoint: Seçilen tedarikçinin alt tedarikçilerini döner.
        /// AJAX endpoint: Returns sub-suppliers for the selected supplier.
        ///
        /// GET /Product/GetSubSuppliers?parentSupplierID=1
        ///
        /// ARCHITECT NOTE:
        /// [HttpGet] + idempotent — veri değiştirmiyor, sadece okuyor.
        /// [HttpGet] + idempotent — read-only, no data modification.
        /// Boş liste döndürmek 404'ten iyidir — UI sessizce handle eder.
        /// Returning empty list is better than 404 — UI handles it silently.
        /// </summary>
        [HttpGet]
        public async Task<JsonResult> GetSubSuppliers(int parentSupplierID)
        {
            // Sınır kontrolü — invalid ID için boş liste döndür
            // Boundary check — return empty list for invalid ID
            if (parentSupplierID <= 0)
                return Json(
                    new AjaxResponse(true, string.Empty, new List<SubSupplierDto>()),
                    JsonRequestBehavior.AllowGet);

            var subSuppliers = await _productService.GetSubSuppliersAsync(parentSupplierID);

            return Json(
                new AjaxResponse(true, string.Empty, subSuppliers),
                JsonRequestBehavior.AllowGet);
        }
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<JsonResult> UpdateProduct(UpdateProductDto productDto)
        //{
        //    var result = await _productService.UpdateProductAsync(productDto);
        //    var products = await _productService.GetAllProductsAsync();
        //    return Json(new { Success = result, Data = products, Message = result ? "Güncellendi" : "Hata" });
        //}
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<JsonResult> UpdateProduct(UpdateProductDto productDto)
        //{
        //    try
        //    {
        //        if (!ModelState.IsValid)
        //        {
        //            var errors = ModelState.Values
        //                .SelectMany(v => v.Errors)
        //                .Select(e => e.ErrorMessage);
        //            return Json(new AjaxResponse { Success = false, Message = string.Join(", ", errors) });
        //        }

        //        var (success, message) = await _productService.UpdateProductAsync(productDto);

        //        if (!success)
        //            return Json(new AjaxResponse { Success = false, Message = message });

        //        var products = await _productService.GetAllProductsAsync();
        //        return Json(new AjaxResponse { Success = true, Message = message, Data = products });
        //    }
        //    catch (Exception ex)
        //    {
        //        // Logging eklenecek
        //        // _logger.LogError(ex, "Product update failed for ID {ProductId}", productDto?.ProductID);
        //        return Json(new AjaxResponse { Success = false, Message = $"Sistem hatası: {ex.Message}" });
        //    }
        //}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> UpdateProduct(UpdateProductDto productDto)
        {
            try
            {
                // DTO'nun doğru geldiğini kontrol et
                System.Diagnostics.Debug.WriteLine($"Gelen Ülke: {productDto.SupplierCountry}");
                System.Diagnostics.Debug.WriteLine($"Gelen Şehir: {productDto.SupplierCity}");

                var result = await _productService.UpdateProductAsync(productDto);
                var products = await _productService.GetAllProductsAsync();

                return Json(new { Success = result.Success, Data = products, Message = result.Message });
            }
            catch (Exception ex)
            {
                return Json(new { Success = false, Message = ex.Message });
            }
        }
    }
}