using Microsoft.EntityFrameworkCore;
using PaymentManagement.Application.Interfaces;
using PaymentManagment.Application.Services;
using PaymentManagment.Infrastucture.Data;
using PaymentManagment.Infrastucture.Repositories.Interfaces;
using PaymentManagment.Infrastucture.Repositories;
using PaymentManagment.Infrastucture.Providers.PaymentManagement.Infrastructure.Repositories; // adjust if different namespace

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddTransient<IPaymentService, PaymentService>();
builder.Services.AddTransient<IPaymentRepository, PaymentRepository>();
builder.Services.AddControllers();
builder.Services.AddDbContext<PaymentDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("PaymentDatabase")));

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
