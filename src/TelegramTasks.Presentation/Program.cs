using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OpenApi.Generated;
using System.Reflection;
using FluentValidation;
using TelegramTasks.API.Presentation.Contracts.UserController;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddTransient<IValidator<CreateUserRequest>, CreateUserRequestValidator>();
builder.Services.AddTransient<IValidator<GetUserDataRequest>, GetUserDataRequestValidator>();
builder.Services.AddTransient<IValidator<PatchUserRequest>, PatchUserRequestValidator>();
builder.Services.AddTransient<IValidator<DeleteUserRequest>, DeleteUserRequestValidator>();
builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());


builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    //app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
