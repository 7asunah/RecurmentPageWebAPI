using Microsoft.EntityFrameworkCore;
using RecurmentPageWebAPI.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Get connection string from environment (Render)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// DbContext „⁄ PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql("Host=db.cpkbrmjiomjgdnnotbnb.supabase.co;Port=5432;Database=postgres;Username=postgres;Password=@@@R19ec27@@@;SSL Mode=Require;Trust Server Certificate=true;"));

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