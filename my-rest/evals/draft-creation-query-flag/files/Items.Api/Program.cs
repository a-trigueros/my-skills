using Items.Api.Domain;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<IItemService, ItemService>();
var app = builder.Build();
app.Run();
