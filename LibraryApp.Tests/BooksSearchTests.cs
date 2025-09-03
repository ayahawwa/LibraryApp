using LibraryApp.Controllers;
using Microsoft.AspNetCore.Mvc;
using FluentAssertions;

namespace LibraryApp.Tests;

public class BooksSearchTests
{
    [Fact]
    public async Task Index_Search_Is_Case_Insensitive()
    {
        // Arrange
        var db = TestHelpers.CreateDbContext();
        TestHelpers.SeedBasic(db);

        var controller = new BooksController(db);

        // Act: call Index with different casing (e.g., "clean")
        var result = await controller.Index("cLeAn", null) as ViewResult;
        result.Should().NotBeNull();

        var model = result!.Model as IEnumerable<LibraryApp.Models.Book>;
        model.Should().NotBeNull();

        // Assert: should match "Clean Code"
        model!.Select(b => b.Title).Should().Contain("Clean Code");
    }

    [Fact]
    public async Task Index_Filter_Status_Available_Only()
    {
        // Arrange
        var db = TestHelpers.CreateDbContext();
        TestHelpers.SeedBasic(db);

        // make one book checked out
        var b = db.Book.First();
        b.IsCheckedOut = true;
        db.SaveChanges();

        var controller = new BooksController(db);

        // Act
        var result = await controller.Index(null, "available") as ViewResult;
        var model = result!.Model as IEnumerable<LibraryApp.Models.Book>;

        // Assert
        model!.Should().OnlyContain(x => x.IsCheckedOut == false);
    }
}
