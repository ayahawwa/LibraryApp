using LibraryApp.Data;
using LibraryApp.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace LibraryApp.Tests;

public static class TestHelpers
{
    public static AppDbContext CreateDbContext(string dbName = "TestDb")
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: dbName + Guid.NewGuid()) // isolated per test
        .Options;

        var ctx = new AppDbContext(options);
        return ctx;
    }

    public static void SeedBasic(AppDbContext db)
    {
        db.Book.AddRange(
            new Book { Title = "Clean Code", Author = "Robert C. Martin", Genre = "Software", Tags = "coding" },
            new Book { Title = "1984", Author = "George Orwell", Genre = "Fiction", Tags = "dystopia" },
            new Book { Title = "The Pragmatic Programmer", Author = "Andrew Hunt", Genre = "Software", Tags = "craftsmanship" }
        );
        db.SaveChanges();
    }
    public static void AttachTempData(Controller controller)
    {
        var httpContext = new DefaultHttpContext();
        var tempDataProvider = new Mock<ITempDataProvider>();
        var tempData = new TempDataDictionary(httpContext, tempDataProvider.Object);
        controller.TempData = tempData;
    }

}
