using ApplicationLayer.Mappings;
using ApplicationLayer.ServiceInterfaces;
using ApplicationLayer.Services;
using Car.Model.Interfaces;
using DataAccessLayer;
using DataAccessLayer.Repository;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using PresentationLayer.Mappings;

var builder = WebApplication.CreateBuilder(args);

//  Database 
builder.Services.AddDbContext<CarShowRoomDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

//  AutoMapper 
builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);

//  Swagger 
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//  Repositories 
builder.Services.AddScoped<ICarModelRepository, CarRepository>();
builder.Services.AddScoped<ICustumerRepository, CustumerRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IEngineRepository, EngineRepository>();
builder.Services.AddScoped<ICustumerProfileRepository, CustumerProfileRepository>();


//  Services 
builder.Services.AddScoped<ICarService, CarService>();
builder.Services.AddScoped<IEngineService, EngineService>();
builder.Services.AddScoped<ICustumerService, CustumerService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ICustumerProfileService, CustumerProfileService>();

builder.Services.AddControllers();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();