using Microsoft.AspNetCore.Mvc;
using MvcSolidDemo.Services;

namespace MvcSolidDemo.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;

        // DI Container sẽ tự động tìm kiếm cấu hình trong Program.cs và truyền ProductService vào đây (DIP)
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        public IActionResult Index()
        {
            var products = _productService.GetAllProducts();
            return View(products); // Truyền dữ liệu danh sách sản phẩm sang giao diện View hiển thị
        }
    }
}