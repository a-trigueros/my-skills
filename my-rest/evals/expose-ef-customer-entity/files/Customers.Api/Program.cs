using Customers.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddDbContext<CustomersDbContext>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
var app = builder.Build();
app.MapControllers();
app.Run();
