using Gencubinex.Repositories;
using Gencubinex.Services;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddScoped<ISignupRepository, SignupRepository>();
builder.Services.AddScoped<SignupService>();
builder.Services.AddSingleton<S3Service>();
builder.Services.AddScoped<ISigninRepository, SigninRepository>();
builder.Services.AddScoped<SigninService>();
builder.Services.AddScoped<OrderRepository>();
builder.Services.AddScoped<IMessageRepository, MessageRepository>();


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});

var app = builder.Build();

app.UseHttpsRedirection();

app.UseCors("AllowReact");

app.UseAuthorization();

app.MapControllers();

app.Run();