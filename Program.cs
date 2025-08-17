// using Microsoft.AspNetCore.Builder;
// using Microsoft.Extensions.DependencyInjection;

using System.Diagnostics;

namespace SsrApi;

public record Product(string Id, string Name, decimal Price);

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddCors(opt =>
        {
            opt.AddPolicy("AllowNext", p => p
                .AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader()
            );
        });

        var app = builder.Build();

        // app.UseHttpsRedirection();
        app.UseCors("AllowNext");
        app.UseStaticFiles();


        app.MapGet("/products", () =>
        {
            Trace.WriteLine("Here");
            var items = new[]
            {
                new Product("p1", "Keyboard", 49.99m),
                new Product("p2", "Mouse", 29.90m),
                new Product("p3", "Monitor", 299.00m),
            };
            return Results.Ok(items);
        });



        app.MapGet("/description", async context =>
        {
            context.Response.ContentType = "text/html; charset=utf-8";

            var filePath = Path.Combine("", "./html/geo.html");
            var html = await File.ReadAllTextAsync(filePath);

            await context.Response.WriteAsync(html);
        });

        app.MapGet("/description-products", async context =>
        {
            context.Response.ContentType = "text/html; charset=utf-8";

            var filePath = Path.Combine("", "./html/products.html");
            var html = await File.ReadAllTextAsync(filePath);

            await context.Response.WriteAsync(html);
        });

        app.MapGet("/health", () => new { status = "ok" });

        app.Run();
    }
}
