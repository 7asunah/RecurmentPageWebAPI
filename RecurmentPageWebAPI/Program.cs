using Microsoft.EntityFrameworkCore;
using RecurmentPageWebAPI.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// **«Õ’· ⁄·Ï Connection String „‰ Environment Variable (Render)**
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    //app.UseSwagger();
    //app.UseSwaggerUI();
}

//  ÕœÌœ «·’›Õ… «·«› —«÷Ì…
var defaultFilesOptions = new DefaultFilesOptions();
defaultFilesOptions.DefaultFileNames.Clear();
defaultFilesOptions.DefaultFileNames.Add("client-search.html");

app.UseDefaultFiles(defaultFilesOptions);

app.UseHttpsRedirection();

app.UseAuthorization();

// ** ›⁄Ì· «·„·›«  «·À«» …**
app.UseStaticFiles();

app.MapControllers();

app.Run();
