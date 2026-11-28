using EquipmentBorrowing.Application.Interfaces;
using EquipmentBorrowing.Application.Services;
using EquipmentBorrowing.Infrastructure.Persistence;
using EquipmentBorrowing.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<EquipmentBorrowingDbContext>(options =>
{
    var connectionString = Environment.GetEnvironmentVariable("EQUIPMENT_BORROWING_CONNECTION");
    if (string.IsNullOrWhiteSpace(connectionString))
        throw new InvalidOperationException("Set EQUIPMENT_BORROWING_CONNECTION for the API process.");

    options.UseNpgsql(connectionString);
});
builder.Services.AddScoped<IStudentRepository, EfStudentRepository>();
builder.Services.AddScoped<IEquipmentRepository, EfEquipmentRepository>();
builder.Services.AddScoped<IBorrowingRepository, EfBorrowingRepository>();
builder.Services.AddScoped<IUnitOfWork, EfUnitOfWork>();
builder.Services.AddScoped<BorrowEquipmentService>();
builder.Services.AddScoped<ReturnEquipmentService>();
builder.Services.AddScoped<RegisterStudentService>();
builder.Services.AddScoped<RegisterEquipmentService>();
builder.Services.AddScoped<UpdateEquipmentService>();
builder.Services.AddScoped<UpdateStudentService>();
builder.Services.AddScoped<CheckoutEquipmentService>();

var app = builder.Build();
app.UseExceptionHandler(error => error.Run(async context =>
{
    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
    await context.Response.WriteAsJsonAsync(new
    {
        code = "server_error",
        message = "The API could not complete the request."
    });
}));
app.MapOpenApi();
app.MapControllers();
app.Run();
