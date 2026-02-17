using CamelRegistry.Data;
using CamelRegistry.Models;
using Microsoft.EntityFrameworkCore;

namespace CamelRegistry.Tests;

public class CamelDbTests
{
    private CamelDb GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<CamelDb>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new CamelDb(options);
    }

    [Fact]
    public async Task AddCamel_ShouldSaveToDatabase()
    {
        using var db = GetInMemoryDbContext();
        var camel = new Camel { Name = "Góliát", HumpCount = 2, Color = "Barna" };

        db.Camels.Add(camel);
        await db.SaveChangesAsync();

        var savedCamel = await db.Camels.FirstOrDefaultAsync(c => c.Name == "Góliát");

        Assert.NotNull(savedCamel);
        Assert.Equal(2, savedCamel.HumpCount);
        Assert.NotEqual(0, savedCamel.Id);
    }

    [Fact]
    public async Task DeleteCamel_ShouldRemoveFromDatabase()
    {
        using var db = GetInMemoryDbContext();
        var camel = new Camel { Name = "Eltűnő", HumpCount = 1 };
        db.Camels.Add(camel);
        await db.SaveChangesAsync();

        db.Camels.Remove(camel);
        await db.SaveChangesAsync();

        var deletedCamel = await db.Camels.FindAsync(camel.Id);
        Assert.Null(deletedCamel);
    }
}