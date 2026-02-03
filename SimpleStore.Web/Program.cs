using Microsoft.EntityFrameworkCore;
using SimpleStore.BLL;
using SimpleStore.DAL;
using SimpleStore.Web.Middleware;
 
var builder = WebApplication.CreateBuilder(args);
 
builder.Services.AddControllersWithViews();
 
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
 
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();
 
var app = builder.Build();
 
app.UseMiddleware<RequestLoggerMiddleware>();
 
app.UseStaticFiles();
app.UseRouting();
 
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Product}/{action=Index}/{id?}");
 
app.Run();