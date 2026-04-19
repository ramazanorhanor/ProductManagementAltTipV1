using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;

namespace ProductManagement.Models
{
    public class NorthwindDbContext : DbContext
    {
        public NorthwindDbContext() : base("name=NorthwindConnection")
        {
            Database.SetInitializer<NorthwindDbContext>(null);
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        // ============================================================
        // NorthwindDbContext sınıfı içinde, mevcut DbSet'lerin ALTINA ekle:
        // ADD INSIDE NorthwindDbContext class, BELOW existing DbSets:
        //
        // public DbSet<OrderDetail> OrderDetails { get; set; }  ← bu satırın ALTINA
        // ============================================================

        public DbSet<SupplierRelation> SupplierRelations { get; set; }
        public DbSet<ProductSupplierDetail> ProductSupplierDetails { get; set; }
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Product mapping
            modelBuilder.Entity<Product>().ToTable("Products");
            modelBuilder.Entity<Product>().Property(p => p.ProductID).HasColumnName("ProductID");
            modelBuilder.Entity<Product>().Property(p => p.ProductName).HasColumnName("ProductName");
            modelBuilder.Entity<Product>().Property(p => p.CategoryID).HasColumnName("CategoryID");
            modelBuilder.Entity<Product>().Property(p => p.SupplierID).HasColumnName("SupplierID");
            modelBuilder.Entity<Product>().Property(p => p.UnitPrice).HasColumnName("UnitPrice");
            modelBuilder.Entity<Product>().Property(p => p.UnitsInStock).HasColumnName("UnitsInStock");

            // Category mapping
            modelBuilder.Entity<Category>().ToTable("Categories");
            modelBuilder.Entity<Category>().Property(c => c.CategoryID).HasColumnName("CategoryID");
            modelBuilder.Entity<Category>().Property(c => c.CategoryName).HasColumnName("CategoryName");

            // Supplier mapping
            modelBuilder.Entity<Supplier>().ToTable("Suppliers");
            modelBuilder.Entity<Supplier>().Property(s => s.SupplierID).HasColumnName("SupplierID");
            modelBuilder.Entity<Supplier>().Property(s => s.CompanyName).HasColumnName("CompanyName");
            modelBuilder.Entity<Supplier>().Property(s => s.Country).HasColumnName("Country");
            modelBuilder.Entity<Supplier>().Property(s => s.City).HasColumnName("City");

            // Order mapping
            modelBuilder.Entity<Order>().ToTable("Orders");
            modelBuilder.Entity<Order>().Property(o => o.OrderID).HasColumnName("OrderID");
            modelBuilder.Entity<Order>().Property(o => o.CustomerID).HasColumnName("CustomerID");
            modelBuilder.Entity<Order>().Property(o => o.OrderDate).HasColumnName("OrderDate");

            // OrderDetail mapping
            modelBuilder.Entity<OrderDetail>().ToTable("Order Details");
            modelBuilder.Entity<OrderDetail>().Property(od => od.OrderID).HasColumnName("OrderID");
            modelBuilder.Entity<OrderDetail>().Property(od => od.ProductID).HasColumnName("ProductID");
            modelBuilder.Entity<OrderDetail>().Property(od => od.UnitPrice).HasColumnName("UnitPrice");
            modelBuilder.Entity<OrderDetail>().Property(od => od.Quantity).HasColumnName("Quantity");

            // Composite key for OrderDetail
            modelBuilder.Entity<OrderDetail>()
                .HasKey(od => new { od.OrderID, od.ProductID });

            // Relationships
            modelBuilder.Entity<OrderDetail>()
                .HasRequired(od => od.Order)
                .WithMany(o => o.OrderDetails)
                .HasForeignKey(od => od.OrderID);

            modelBuilder.Entity<OrderDetail>()
                .HasRequired(od => od.Product)
                .WithMany(p => p.OrderDetails)
                .HasForeignKey(od => od.ProductID);
            // ============================================================
            // OnModelCreating içinde, base.OnModelCreating(modelBuilder); satırından ÖNCE ekle
            // ADD BEFORE base.OnModelCreating(modelBuilder); line
            // ============================================================

            // SupplierRelations mapping
            modelBuilder.Entity<SupplierRelation>().ToTable("SupplierRelations");

            // Self-referencing döngüsel cascade delete'i kapat
            // Disable cascading delete for self-referencing foreign keys
            modelBuilder.Entity<SupplierRelation>()
                .HasRequired(r => r.ParentSupplier)
                .WithMany()
                .HasForeignKey(r => r.ParentSupplierID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SupplierRelation>()
                .HasRequired(r => r.ChildSupplier)
                .WithMany()
                .HasForeignKey(r => r.ChildSupplierID)
                .WillCascadeOnDelete(false);

            // ProductSupplierDetail mapping
            modelBuilder.Entity<ProductSupplierDetail>().ToTable("ProductSupplierDetail");

            // Bir ürünün tek alt tedarikçi kaydı olabilir
            // One product can have only one sub-supplier record
            modelBuilder.Entity<ProductSupplierDetail>()
                .HasRequired(d => d.Product)
                .WithMany()
                .HasForeignKey(d => d.ProductID)
                .WillCascadeOnDelete(false);
            base.OnModelCreating(modelBuilder);
        }
    }

    [Table("Products")]
    public class Product
    {
        [Key]
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public int? CategoryID { get; set; }
        public int? SupplierID { get; set; }
        public decimal? UnitPrice { get; set; }
        public short? UnitsInStock { get; set; }
        public bool Discontinued { get; set; }

        [ForeignKey("CategoryID")]
        public virtual Category Category { get; set; }

        [ForeignKey("SupplierID")]
        public virtual Supplier Supplier { get; set; }

        public virtual ICollection<OrderDetail> OrderDetails { get; set; }
    }

    [Table("Categories")]
    public class Category
    {
        [Key]
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public virtual ICollection<Product> Products { get; set; }
    }

    [Table("Suppliers")]
    public class Supplier
    {
        [Key]
        public int SupplierID { get; set; }
        public string CompanyName { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public virtual ICollection<Product> Products { get; set; }
    }

    [Table("Orders")]
    public class Order
    {
        [Key]
        public int OrderID { get; set; }
        public string CustomerID { get; set; }
        public DateTime? OrderDate { get; set; }
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }
    }

    [Table("Order Details")]
    public class OrderDetail
    {
        public int OrderID { get; set; }
        public int ProductID { get; set; }
        public decimal UnitPrice { get; set; }
        public short Quantity { get; set; }
        public float Discount { get; set; }

        [ForeignKey("OrderID")]
        public virtual Order Order { get; set; }

        [ForeignKey("ProductID")]
        public virtual Product Product { get; set; }
    }
    // ============================================================
    // [Katman: Domain/Model] — NorthwindDbContext.cs dosyasına ekle
    // EKLENECEK YER: Dosyanın sonundaki kapanış } öncesine
    // OrderDetail sınıfının HEMEN ALTINA ekle
    // ============================================================

    /// <summary>
    /// Tedarikçi → Alt Tedarikçi köprü tablosu entity'si.
    /// Bridge table entity for Parent → Child supplier relationship.
    ///
    /// ARCHITECT NOTE:
    /// Self-referencing (ParentSupplierID on Suppliers) yerine köprü tablo seçildi.
    /// Sebep: Mevcut Suppliers tablosuna dokunmadan ilişki tipini (RelationType)
    /// ayrıca saklayabiliyoruz. Open/Closed Principle korunuyor.
    /// </summary>
    [Table("SupplierRelations")]
    public class SupplierRelation
    {
        [Key]
        public int RelationID { get; set; }

        // Ana tedarikçi ID / Parent supplier ID
        [Required]
        public int ParentSupplierID { get; set; }

        // Alt tedarikçi ID / Child supplier ID
        [Required]
        public int ChildSupplierID { get; set; }

        // İlişki tipi: "subsidiary" | "branch" | "partner"
        // Relationship type
        [MaxLength(50)]
        public string RelationType { get; set; }

        // Soft delete — kaydı silmeden pasife alabiliyoruz
        // Soft delete — deactivate without physical deletion
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation properties — EF lazy loading için virtual
        // virtual keyword enables EF lazy loading
        [ForeignKey("ParentSupplierID")]
        public virtual Supplier ParentSupplier { get; set; }

        [ForeignKey("ChildSupplierID")]
        public virtual Supplier ChildSupplier { get; set; }
    }

    /// <summary>
    /// Ürün bazında seçilen alt tedarikçi kaydı.
    /// Stores the selected sub-supplier record per product.
    ///
    /// ARCHITECT NOTE:
    /// Products tablosuna SubSupplierID kolonu eklemek (shotgun surgery) yerine
    /// ayrı tablo kullanıldı. Single Responsibility Principle:
    /// - Products şeması kirlenmiyor
    /// - Alt tedarikçisi olmayan ürünler için boş satır yok (NULL-free design)
    /// - İleride birden fazla alt tedarikçiye genişletilebilir
    /// </summary>
    [Table("ProductSupplierDetail")]
    public class ProductSupplierDetail
    {
        [Key]
        public int DetailID { get; set; }

        [Required]
        public int ProductID { get; set; }

        [Required]
        public int SubSupplierID { get; set; }

        // SupplierRelations'dan kopyalanır — join maliyetini düşürür
        // Denormalized from SupplierRelations — reduces join cost on reads
        [MaxLength(50)]
        public string RelationType { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Nullable: her güncellemede doldurulur
        // Nullable: populated on each update
        public DateTime? UpdatedAt { get; set; }

        [ForeignKey("ProductID")]
        public virtual Product Product { get; set; }

        [ForeignKey("SubSupplierID")]
        public virtual Supplier SubSupplier { get; set; }
    }
}