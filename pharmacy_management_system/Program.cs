using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using pharmacy_management_system.Data;
using pharmacy_management_system.Data.Models;
using pharmacy_management_system.Repoes.IRepoes;
using pharmacy_management_system.Repoes.MainRepoes;
using pharmacy_management_system.Services.IServices;
using pharmacy_management_system.Services.MainServices;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers().AddNewtonsoftJson();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddMemoryCache();

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseLazyLoadingProxies()
           .UseSqlServer(builder.Configuration.GetConnectionString("Pharmacy_mangement_system"))
);

// Redis
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = "localhost:6379";
    options.InstanceName = "Projectone";
});

builder.Services.AddIdentity<AppUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();


// Dependency Injection
builder.Services.AddScoped(typeof(IRepo<>), typeof(MainRepo<>));
builder.Services.AddScoped<IUserService, MainUserService>();
builder.Services.AddScoped<ICategoryService , MainCategoryService>();
builder.Services.AddScoped<ILogService, MainLogService>();
builder.Services.AddScoped<IDrugService , MainDrugService>();
builder.Services.AddScoped<ISaleService , MainSaleService>();

var app = builder.Build();

// Middleware pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
