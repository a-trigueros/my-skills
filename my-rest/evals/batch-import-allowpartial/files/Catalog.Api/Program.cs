using Catalog.Api.Domain;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddScoped<IProductImportService, ProductImportService>();
var app = builder.Build();
app.MapControllers();
app.Run();
