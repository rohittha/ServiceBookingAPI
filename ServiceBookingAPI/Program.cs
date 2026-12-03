using Azure.Monitor.OpenTelemetry.AspNetCore;
using Mapster;
using OpenTelemetry.Resources;
using ServiceBooking.Application;
using ServiceBooking.Application.Common.Models;
using ServiceBooking.Domain.Entities;
using ServiceBooking.Infrastructure;
using ServiceBooking.Infrastructure.Messaging;
using ServiceBooking.WebUI.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices(); // (Assuming you have an Application/DependencyInjection.cs)
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHostedService<BookingCreatedEmailConsumer>();

builder.Services.AddControllers();

// 1. ADD CORS SERVICE
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
// Allow Mapster to map onto private setters and private parameterless constructors
TypeAdapterConfig<BusinessProfileCacheDto, BusinessProfile>.NewConfig()
    .ConstructUsing(() => (BusinessProfile)Activator.CreateInstance(typeof(BusinessProfile), true)!)
    .Map(dest => dest.Employees, src => src.Employees.Adapt<List<Employee>>())
    .Map(dest => dest.ServiceCategories, src => src.Categories.Adapt<List<ServiceCategory>>());

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseHttpsRedirection();

app.UseAuthorization(); app.UseCors("AllowAll");

app.MapControllers();

app.Run();

