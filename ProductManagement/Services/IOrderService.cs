using System.Threading.Tasks;
using ProductManagement.DTOs;

namespace ProductManagement.Services
{
    public interface IOrderService
    {
        Task<OrderResultDto> CreateOrderWithTransactionAsync(CreateOrderDto orderDto);
    }
}