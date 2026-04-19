using System.Data.Entity;
using System.Threading.Tasks;
using ProductManagement.Models;

namespace ProductManagement.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly NorthwindDbContext _context;
        private DbContextTransaction _transaction;

        public UnitOfWork(NorthwindDbContext context)
        {
            _context = context;
            Products = new Repository<Product>(_context);
            Categories = new Repository<Category>(_context);
            Suppliers = new Repository<Supplier>(_context);
            Orders = new Repository<Order>(_context);
            OrderDetails = new Repository<OrderDetail>(_context);
            // ============================================================
            // Dosya: Repositories/UnitOfWork.cs
            // Constructor içinde, OrderDetails = new Repository... satırının ALTINA ekle
            // ADD INSIDE constructor, BELOW OrderDetails = new Repository... line
            // ============================================================

            SupplierRelations = new Repository<SupplierRelation>(_context);
            ProductSupplierDetails = new Repository<ProductSupplierDetail>(_context);
        }

        public IRepository<Product> Products { get; private set; }
        public IRepository<Category> Categories { get; private set; }
        public IRepository<Supplier> Suppliers { get; private set; }
        public IRepository<Order> Orders { get; private set; }
        public IRepository<OrderDetail> OrderDetails { get; private set; }
        // ============================================================
        // public IRepository<OrderDetail> OrderDetails { get; private set; }
        // satırının ALTINA ekle / ADD BELOW that line
        // ============================================================

        public IRepository<SupplierRelation> SupplierRelations { get; private set; }
        public IRepository<ProductSupplierDetail> ProductSupplierDetails { get; private set; }

        public int Complete()
        {
            return _context.SaveChanges();
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void BeginTransaction()
        {
            _transaction = _context.Database.BeginTransaction();
        }

        public void CommitTransaction()
        {
            _transaction?.Commit();
        }

        public void RollbackTransaction()
        {
            _transaction?.Rollback();
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context?.Dispose();
        }
    }
}