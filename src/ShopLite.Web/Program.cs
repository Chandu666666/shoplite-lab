using Microsoft.EntityFrameworkCore;
using ShopLite.Web.Services;
using ShopLite.Web.Data;

var builder = WebApplication.CreateBuilder(args);
var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__ShopLiteDb")
    ?? builder.Configuration.GetConnectionString("ShopLiteDb")
    ?? "Server=localhost;Database=ShopLiteDb;Trusted_Connection=True;TrustServerCertificate=True";

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ShopLiteDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddCors(options => options.AddPolicy("AngularClient", policy =>
    policy.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddScoped<IOrderPricing, OrderPricing>();
var app = builder.Build();
app.UseHttpsRedirection();
app.UseCors("AngularClient");
app.MapControllers();
app.MapControllerRoute(name: "default", pattern: "{controller=Orders}/{action=Index}/{id?}");
app.Run();
