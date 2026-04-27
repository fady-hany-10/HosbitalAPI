using HosbitalAPI;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // بيمنع المشاكل مع الأسماء الكبيرة والصغيرة (PascalCase vs camelCase)
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
        // بيخلي الـ API يتعامل بمرونة أكبر مع الأنواع المختلفة
        options.JsonSerializerOptions.ReferenceHandler = null;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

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