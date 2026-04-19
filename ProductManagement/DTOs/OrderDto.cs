using System;
using System.Collections.Generic;

namespace ProductManagement.DTOs
{
    public class CreateOrderDto
    {
        public string CustomerID { get; set; }
        public DateTime? OrderDate { get; set; }
        public List<OrderItemDto> Items { get; set; }

    }

    public class OrderItemDto
    {
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    public class OrderResultDto
    {
        public int OrderID { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
        public List<StockUpdateDto> StockUpdates { get; set; }
    }

    public class StockUpdateDto
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public short OldStock { get; set; }
        public short NewStock { get; set; }
    }
}