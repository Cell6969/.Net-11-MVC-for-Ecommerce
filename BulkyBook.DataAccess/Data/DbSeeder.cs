using System;
using BulkyBook.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BulkyBook.DataAccess.Data;

public class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var initialCategories = new[]
        {
            new Category {Name="Action", DisplayOrder=1},
            new Category {Name="SciFI", DisplayOrder=2},
            new Category {Name="History", DisplayOrder=3}
        };

        foreach (var item in initialCategories)
        {
            var exists = await context.Categories.AnyAsync(c => c.Name == item.Name);
            if (!exists)
            {
                context.Categories.Add(item);
                Console.WriteLine($"add Category: {item.Name}");
            }
        }

        await context.SaveChangesAsync();
    }
}
