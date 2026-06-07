using Microsoft.EntityFrameworkCore;
using WebApplication.Data;

var builder = global::Microsoft.AspNetCore.Builder.WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200") // رابط الفرونت اند الخاص بك
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
builder.Services.AddDbContext<WebApplication.Data.AppDbContext>(options =>
    options.UseInMemoryDatabase("InMem"));
builder.Services.AddScoped<WebApplication.Data.IPlatformRepo, WebApplication.Data.PlatformRepo>();
builder.Services.AddHttpClient<WebApplication.SyncDataServices.Http.ICommandDataClient, WebApplication.SyncDataServices.Http.HttpCommandDataClient>();
builder.Services.AddControllers();
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddMaps(AppDomain.CurrentDomain.GetAssemblies());
});
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

Console.WriteLine($"--> CommandService Endpoint {builder.Configuration["CommandService"]}");

builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// 2. تفعيل السياسة (يجب وضعها قبل UseAuthorization)
app.UseCors("AllowAngular");

app.UseAuthorization();

app.MapControllers();

PrepDb.PrepPopulation(app);

app.Run();
