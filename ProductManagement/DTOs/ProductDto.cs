namespace ProductManagement.DTOs
{
    public class ProductDto
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public int? CategoryID { get; set; }
        public string CategoryName { get; set; }
        public int? SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string SupplierCountry { get; set; }
        public string SupplierCity { get; set; }
        public int? CityId { get; set; }        // YENİ - Şehir ID'si
        public string CityName { get; set; }    // YENİ - Şehir adı
        public decimal? UnitPrice { get; set; }
        public short? UnitsInStock { get; set; }
        // ============================================================
        // Dosya: DTOs/ProductDto.cs
        // ProductDto sınıfına ekle — UnitsInStock property'sinin ALTINA
        // ADD TO ProductDto — BELOW UnitsInStock property
        // ============================================================

        // Alt tedarikçi bilgisi — sadece okuma / read-only
        public int? SubSupplierID { get; set; }
        public string SubRelationType { get; set; }
    }
    public class UpdateProductDto
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public int? CategoryID { get; set; }
        public int? SupplierID { get; set; }
        public decimal? UnitPrice { get; set; }
        public short? UnitsInStock { get; set; }
        // YENİ - Tedarikçi bilgileri için
        public string SupplierCountry { get; set; }
        public string SupplierCity { get; set; }
        // ============================================================
        // Dosya: DTOs/ProductDto.cs
        // UpdateProductDto sınıfına ekle — SupplierCity property'sinin ALTINA
        // ADD TO UpdateProductDto — BELOW SupplierCity property
        // ============================================================

        // Alt tedarikçi ID — nullable çünkü her ürünün olmayabilir
        // Sub-supplier ID — nullable because not every product has one
        public int? SubSupplierID { get; set; }

        // İlişki tipi — formdan hidden field olarak gelir
        // Relation type — comes from hidden field in form
        public string SubRelationType { get; set; }
    }
}