using System.Threading.Tasks;
using System.Web.Mvc;
using ProductManagement.DTOs;
using ProductManagement.Services;

namespace ProductManagement.Controllers
{
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly IProductService _productService;

        public OrderController(IOrderService orderService, IProductService productService)
        {
            _orderService = orderService;
            _productService = productService;
        }

        [HttpGet]
        public async Task<ActionResult> Index()
        {
            var products = await _productService.GetAllProductsAsync();
            return View(products);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> CreateOrder(CreateOrderDto orderDto)
        {
            if (!ModelState.IsValid)
            {
                return Json(new OrderResultDto { Success = false, Message = "Geçersiz veri" });
            }

            var result = await _orderService.CreateOrderWithTransactionAsync(orderDto);
            return Json(result);
        }
    }
}