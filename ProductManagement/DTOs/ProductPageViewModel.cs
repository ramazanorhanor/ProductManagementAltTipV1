using System.Collections.Generic;

namespace ProductManagement.DTOs
{
    public class ProductPageViewModel
    {
        public IEnumerable<ProductDto> Products { get; set; }
        public IEnumerable<CascadingDto> Categories { get; set; }
        public IEnumerable<SupplierCascadingDto> Suppliers { get; set; }
        public IEnumerable<CascadingDto> Countries { get; set; }

        // Client-side için JSON serialize edilmiş halleri
        public string CategoriesJson { get; set; }
        public string SuppliersJson { get; set; }
        public string CountriesJson { get; set; }
        // ============================================================
        // Dosya: DTOs/ProductPageViewModel.cs
        // MEVCUT SINIFA EKLE — CountriesJson property'sinin ALTINA
        // ADD TO EXISTING CLASS — BELOW CountriesJson property
        // ============================================================

        // Alt tedarikçi JSON — View'da JS değişkenine aktarılır
        // Sub-supplier JSON — transferred to JS variable in View
        public string SubSuppliersJson { get; set; }
    }
}