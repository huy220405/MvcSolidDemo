using MvcSolidDemo.Models;

namespace MvcSolidDemo.Services
{
    // Interface cho chiến lược giảm giá (Áp dụng nguyên lý OCP - Mở rộng cấu hình chính sách mới không sửa code cũ)
    public interface IDiscountStrategy
    {
        double ApplyDiscount(double originalPrice);
    }

    // Chiến lược 1: Không giảm giá
    public class DefaultDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double originalPrice) => originalPrice;
    }

    // Chiến lược 2: Giảm giá xả kho 20%
    public class ClearanceDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double originalPrice) => originalPrice * 0.8;
    }
}