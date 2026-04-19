using System.Collections.Generic;

namespace ProductManagement.DTOs
{
    public class CascadingDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ParentValue { get; set; }
    }
    // Şehir için özel DTO (ID bazlı)
    public class CityDto
    {
        public int CityId { get; set; }
        public string CityName { get; set; }
        public string CountryName { get; set; }
    }
    // ============================================================
    // Dosya: DTOs/CascadingDto.cs
    // MEVCUT DOSYAYA EKLE — CityDto sınıfının ALTINA
    // ADD TO EXISTING FILE — BELOW CityDto class
    // ============================================================

    /// <summary>
    /// Alt tedarikçi dropdown için kullanılan DTO.
    /// DTO used to populate the sub-supplier dropdown.
    ///
    /// ARCHITECT NOTE:
    /// Entity doğrudan View'a geçirilmez — her zaman DTO kullanılır.
    /// Entities are NEVER passed directly to Views — always use DTOs.
    /// Sebep: View'ın ihtiyacı olmayan alanlar (navigation properties vb.)
    /// gönderilmez, güvenlik ve performans sağlanır.
    /// </summary>
    public class SubSupplierDto
    {
        public int SupplierID { get; set; }
        public string CompanyName { get; set; }
        // İlişki tipi: subsidiary / branch / partner
        // Relationship type label
        public string RelationType { get; set; }
    }
    public class SupplierCascadingDto
    {
        public int SupplierID { get; set; }
        public string CompanyName { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
    }
}