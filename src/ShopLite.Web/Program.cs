using Microsoft.EntityFrameworkCore;
using ShopLite.Web.Services;
using ShopLite.Web.Data;
using ShopLite.Web.Filters;

var builder = WebApplication.CreateBuilder(args);
var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__ShopLiteDb")
    ?? builder.Configuration.GetConnectionString("ShopLiteDb")
    ?? "Server=localhost;Database=ShopLiteDb;Trusted_Connection=True;TrustServerCertificate=True";

builder.Services.AddControllersWithViews(options => options.Filters.Add<ShopLiteExceptionFilter>());
builder.Services.AddDbContext<ShopLiteDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddCors(options => options.AddPolicy("AngularClient", policy =>
    policy.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddScoped<IOrderPricing, OrderPricing>();

if (builder.Configuration["Mail:Mode"] == "offline")
{
    builder.Services.AddScoped<IMailer, ThrowingMailer>();
}
else
{
    builder.Services.AddScoped<IMailer>(sp => new SmtpMailer(builder.Configuration["Mail:Host"] ?? "smtp.example.com"));
}

builder.Services.AddScoped<IOrderService, OrderService>();

var app = builder.Build();
app.UseHttpsRedirection();
app.UseCors("AngularClient");
app.MapControllers();
app.MapControllerRoute(name: "default", pattern: "{controller=Orders}/{action=Index}/{id?}");
app.Run();
