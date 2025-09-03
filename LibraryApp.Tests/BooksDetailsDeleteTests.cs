using LibraryApp.Controllers;
using Microsoft.AspNetCore.Mvc;
using FluentAssertions;

namespace LibraryApp.Tests;

public class BooksDetailsDeleteTests
{
    [Fact]
    public async Task Details_Returns_View_With_Book()
    {
        var db = TestHelpers.CreateDbContext();
        TestHelpers.SeedBasic(db);
        var id = db.Book.Select(b => b.Id).First();

        var controller = new BooksController(db);

        var result = await controller.Details(id) as ViewResult;

        result.Should().NotBeNull();
        result!.Model.Should().NotBeNull();
    }

    [Fact]
    public async Task Delete_Removes_Book_And_Redirects()
    {
        var db = TestHelpers.CreateDbContext();
        TestHelpers.SeedBasic(db);
        var id = db.Book.Select(b => b.Id).First();

        var controller = new BooksController(db);

        // Delete GET -> view
        var get = await controller.Delete(id) as ViewResult;
        get.Should().NotBeNull();

        // Delete POST -> confirmed
        var post = await controller.DeleteConfirmed(id) as RedirectToActionResult;
        post.Should().NotBeNull();
        db.Book.Any(b => b.Id == id).Should().BeFalse();
    }
}
