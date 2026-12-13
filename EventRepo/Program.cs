using EventRepo.Interfaces;
using EventRepo.Middleware;
using EventRepo.Services;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Reflection;
using System.Text.Json.Serialization;

namespace EventRepo
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            
            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                })
                .ConfigureApiBehaviorOptions(options =>
                {
                    options.InvalidModelStateResponseFactory = context =>
                    {
                        var errors = context.ModelState
                            .Where(x => x.Value?.Errors.Count > 0)
                            .SelectMany(x => x.Value!.Errors)
                            .Select(x => x.ErrorMessage)
                            .Distinct()
                            .ToList();

                        var errorMessage = string.Join("; ", errors);

                        var response = new ApiResult
                        {
                            Success = false,
                            StatusCode = HttpStatusCode.BadRequest,
                            Message = $"Ошибка валидации: {errorMessage}"
                        };

                        return new BadRequestObjectResult(response);
                    };
                });

            builder.Services.AddSingleton<IEventService>(_ => new EventService());
            builder.Services.AddSingleton<IBookingService, BookingService>();
            builder.Services.AddHostedService<BookingBackgroundService>();

            builder.Services.AddSwaggerGen(options =>
            {
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                options.IncludeXmlComments(xmlPath);
            });

            var app = builder.Build();

            app.UseMiddleware<GlobalExceptionHandlingMiddleware>();
            app.UseStatusCodePages(async context =>
            {
                var response = context.HttpContext.Response;
                var statusCode = response.StatusCode;

                var message = statusCode switch
                {
                    StatusCodes.Status404NotFound => "Маршрут или объект не найден",
                    StatusCodes.Status405MethodNotAllowed => "Метод HTTP не поддерживается для этого маршрута",
                    StatusCodes.Status409Conflict => "Конфликт с текущим состоянием целевого ресурса на сервере",
                    _ => "Запрос не может быть обработан"
                };

                response.ContentType = "application/json";

                await response.WriteAsJsonAsync(new ApiResult
                {
                    Success = false,
                    StatusCode = (HttpStatusCode)statusCode,
                    Message = message
                });
            });

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.MapControllers();

            app.Run();
        }
    }
}
