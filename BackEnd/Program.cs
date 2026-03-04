using ElBruno.OllamaSharp.Extensions;
using Microsoft.AspNetCore.HttpLogging;
using Middlewares;
using OllamaSharp;
using Scalar.AspNetCore;
using Services;



var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

builder.Services.AddHttpLogging(logging =>
{
    logging.LoggingFields =
        HttpLoggingFields.RequestPath
        | HttpLoggingFields.RequestQuery
        | HttpLoggingFields.RequestMethod
        | HttpLoggingFields.ResponseStatusCode;
    logging.CombineLogs = true;
    logging.RequestHeaders.Clear();
    logging.ResponseHeaders.Clear();
});


builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

string ollamaHost = builder.Configuration["Ollama:Host"] ?? "http://localhost:11434";
string ollamaModel = builder.Configuration["Ollama:Model"] ?? "granite3.2-vision:latest";

var ollamaClient = new OllamaApiClient(new Uri(ollamaHost), ollamaModel);
ollamaClient.WithLongTimeout();

builder.Services.AddChatClient(ollamaClient);

// Services

builder.Services.AddScoped<ImagesService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

app.MapControllers();

app.Run();
