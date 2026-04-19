using System;
using System.Threading.Tasks;
using ProductManagement.Models;

namespace ProductManagement.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Product> Products { get; }
        IRepository<Category> Categories { get; }
        IRepository<Supplier> Suppliers { get; }
        IRepository<Order> Orders { get; }
        IRepository<OrderDetail> OrderDetails { get; }
        // ============================================================
        // Dosya: Repositories/IUnitOfWork.cs
        // MEVCUT INTERFACE'E EKLE — IRepository<OrderDetail> satırının ALTINA
        // ADD TO EXISTING INTERFACE — BELOW IRepository<OrderDetail> line
        // ============================================================

        // Köprü tablo repository'leri / Bridge table repositories
        IRepository<SupplierRelation> SupplierRelations { get; }
        IRepository<ProductSupplierDetail> ProductSupplierDetails { get; }

        int Complete();
        Task<int> CompleteAsync();
        void BeginTransaction();
        void CommitTransaction();
        void RollbackTransaction();
    }
}