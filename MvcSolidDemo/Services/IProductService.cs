using MvcSolidDemo.Models;

namespace MvcSolidDemo.Services
{
    // Interface quản lý Sản phẩm (Áp dụng nguyên lý DIP - Controller sẽ phụ thuộc vào cái này chứ không gọi trực tiếp class cụ thể)
    public interface IProductService
    {
        List<Product> GetAllProducts();
    }

    public class ProductService : IProductService
    {
        private readonly IDiscountStrategy _discountStrategy;

        // Ép buộc Inject chiến lược giảm giá qua Constructor (DI)
        public ProductService(IDiscountStrategy discountStrategy)
        {
            _discountStrategy = discountStrategy;
        }

        public List<Product> GetAllProducts()
        {
            // Giả lập dữ liệu cứng theo yêu cầu đề bài
            var list = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop ASUS TUF", Price = 20000000, Stock = 10 },
                new Product { Id = 2, Name = "Chuột Logitech G102", Price = 400000, Stock = 50 },
                new Product { Id = 3, Name = "Bàn phím Akko K316", Price = 1500000, Stock = 5 }
            };

            // Duyệt danh sách và tính lại giá dựa trên chiến lược được cấu hình trong DI Container
            foreach (var prod in list)
            {
                prod.Price = _discountStrategy.ApplyDiscount(prod.Price);
            }
            return list;
        }
    }
}