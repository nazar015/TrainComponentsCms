using Application;
using Application.Filters;
using Application.Repositories;
using Application.Services;
using AutoMapper;
using Domain.Entities;
using Infrastructure;
using Infrastructure.FilterHandlers;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Infrastructure.Sorters;
using Microsoft.EntityFrameworkCore;
using TcmsApi.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("SqlServer");

builder.Services.AddDbContext<ComponentDbContext>(options =>
{
    options.UseSqlServer(connectionString);
});

builder.Services.AddScoped<IRepository<Component, ComponentFilter>, ComponentRepository>();
builder.Services.AddScoped<IRepository<Rule, DefaultFilter>, RuleRepository>();

builder.Services.AddScoped<ISorter<Component>, ComponentSorter>();
builder.Services.AddScoped<ISorter<Rule>, RuleSorter>();

builder.Services.AddScoped<IFilterHandler<Component, ComponentFilter>, ComponentFilterHandler>();
builder.Services.AddScoped<IFilterHandler<Rule, DefaultFilter>, RuleFilterHandler>();

builder.Services.AddScoped<IComponentService, ComponentService>();
builder.Services.AddScoped<IRuleService, RuleService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
        options.RoutePrefix = string.Empty;
    });
}

app.UseMiddleware<ExceptionHandlerMiddleware>();
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
