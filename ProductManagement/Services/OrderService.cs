using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ProductManagement.DTOs;
using ProductManagement.Models;
using ProductManagement.Repositories;

namespace ProductManagement.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OrderResultDto> CreateOrderWithTransactionAsync(CreateOrderDto orderDto)
        {
            var result = new OrderResultDto { Success = false };
            var stockUpdates = new List<StockUpdateDto>();

            try
            {
                // TRANSACTION BAŞLAT
                _unitOfWork.BeginTransaction();

                // 1. Order oluştur
                var order = new Order
                {
                    CustomerID = orderDto.CustomerID,
                    OrderDate = orderDto.OrderDate ?? DateTime.Now
                    //OrderDate = orderDto.OrderDate.HasValue ? orderDto.OrderDate.Value : DateTime.Now
                };

                _unitOfWork.Orders.Add(order);
                await _unitOfWork.CompleteAsync();

                // 2. Order Details ekle ve stokları düş
                foreach (var item in orderDto.Items)
                {
                    var product = await _unitOfWork.Products.GetByIdAsync(item.ProductID);
                    if (product == null)
                    {
                        result.Message = $"Ürün bulunamadı: ID {item.ProductID}";
                        _unitOfWork.RollbackTransaction();
                        return result;
                    }

                    if (product.UnitsInStock < item.Quantity)
                    {
                        result.Message = $"Yetersiz stok: {product.ProductName} (Mevcut: {product.UnitsInStock}, İstenen: {item.Quantity})";
                        _unitOfWork.RollbackTransaction();
                        return result;
                    }

                    // Stock update için kaydet
                    stockUpdates.Add(new StockUpdateDto
                    {
                        ProductID = product.ProductID,
                        ProductName = product.ProductName,
                        OldStock = product.UnitsInStock ?? 0,
                        NewStock = (short)((product.UnitsInStock ?? 0) - item.Quantity)
                    });

                    // Stok düş
                    product.UnitsInStock = (short)((product.UnitsInStock ?? 0) - item.Quantity);
                    _unitOfWork.Products.Update(product);

                    // Order detail ekle
                    var orderDetail = new OrderDetail
                    {
                        OrderID = order.OrderID,
                        ProductID = item.ProductID,
                        UnitPrice = item.UnitPrice,
                        Quantity = (short)item.Quantity,
                        Discount = 0
                    };

                    _unitOfWork.OrderDetails.Add(orderDetail);
                }

                // Tüm değişiklikleri kaydet
                await _unitOfWork.CompleteAsync();

                // COMMIT - TEK TRANSACTION İÇİNDE HER ŞEY
                _unitOfWork.CommitTransaction();

                result.Success = true;
                result.OrderID = order.OrderID;
                result.Message = "Sipariş başarıyla oluşturuldu ve stoklar güncellendi";
                result.StockUpdates = stockUpdates;
            }
            catch (Exception ex)
            {
                _unitOfWork.RollbackTransaction();
                result.Success = false;
                result.Message = $"Hata: {ex.Message}";
            }

            return result;
        }
    }
}