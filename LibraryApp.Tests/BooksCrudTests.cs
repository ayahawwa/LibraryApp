using LibraryApp.Controllers;
using LibraryApp.Models;
using Microsoft.AspNetCore.Mvc;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Tests;

public class BooksCrudTests
{
    [Fact]
    public async Task Create_Adds_Book_And_Redirects()
    {
        var db = TestHelpers.CreateDbContext();
        var controller = new BooksController(db);
        TestHelpers.AttachTempData(controller);   // <-- important

        var newBook = new Book { Title = "Domain-Driven Design", Author = "Eric Evans" };

        var result = await controller.Create(newBook) as RedirectToActionResult;

        result.Should().NotBeNull();
        result!.ActionName.Should().Be("Index");
        db.Book.Should().ContainSingle(b => b.Title == "Domain-Driven Design");
    }

    [Fact]
    public async Task Edit_Updates_Existing_Book()
    {
        var db = TestHelpers.CreateDbContext();
        TestHelpers.SeedBasic(db);

        var existing = db.Book.First();

        // Detach the tracked instance to simulate a new request/DbContext
        db.Entry(existing).State = EntityState.Detached;

        var controller = new BooksController(db);
        TestHelpers.AttachTempData(controller);

        var updated = new Book { Id = existing.Id, Title = "Clean Code (2nd ed.)", Author = existing.Author };

        var result = await controller.Edit(existing.Id, updated) as RedirectToActionResult;

        result.Should().NotBeNull();
        result!.ActionName.Should().Be("Index");
        db.Book.Find(existing.Id)!.Title.Should().Be("Clean Code (2nd ed.)");
    }

}
