using MvcSolidDemo.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// --- ĐOẠN ĐĂNG KÝ DI CONTAINER ---
// Nếu muốn chạy chiến lược Xả kho (giảm 20%):
builder.Services.AddTransient<IDiscountStrategy, ClearanceDiscount>();

// Nếu sau này muốn đổi sang không giảm giá, bạn chỉ cần thay ClearanceDiscount thành DefaultDiscount tại đây mà không cần sửa bất kỳ dòng code nào ở Controller hay Service.
// builder.Services.AddTransient<IDiscountStrategy, DefaultDiscount>();

// Đăng ký dịch vụ ProductService với vòng đời Scoped
builder.Services.AddScoped<IProductService, ProductService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Product}/{action=Index}/{id?}");


app.Run();
