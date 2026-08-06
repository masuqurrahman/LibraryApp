using Xunit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryApp.Controllers;
using LibraryApp.Models;
using LibraryApp.UnitTests.TestHelpers;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System;

namespace LibraryApp.UnitTests.Web.Controllers
{
    public class BooksControllerTests
    {
        [Fact]
        public async Task Index_ReturnsView_WithListOfBooks()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                // FIX: Added DateOfBirth and Nationality
                context.Authors.Add(new Author
                {
                    Id = 1,
                    Name = "Test Author",
                    DateOfBirth = DateTime.Now.AddYears(-40),
                    Nationality = Author.AuthorNationality.Canadian
                });

                context.LibraryBranches.Add(new LibraryBranch { Id = 1, BranchName = "Main Branch", Location = LibraryBranch.BCLibraryLocation.VancouverCentral });
                context.Books.Add(new Book { Id = 1, Title = "Book A", AuthorId = 1, LibraryBranchId = 1 });
                context.Books.Add(new Book { Id = 2, Title = "Book B", AuthorId = 1, LibraryBranchId = 1 });
                await context.SaveChangesAsync();
            }

            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new BooksController(context);
                var result = await controller.Index();
                var viewResult = Assert.IsType<ViewResult>(result);
                var model = Assert.IsAssignableFrom<IEnumerable<Book>>(viewResult.ViewData.Model);
                Assert.Equal(2, model.Count());
            }
        }

        [Fact]
        public async Task Details_ReturnsView_WhenIdIsValid()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                // FIX: Added DateOfBirth and Nationality
                context.Authors.Add(new Author
                {
                    Id = 1,
                    Name = "J.K. Rowling",
                    DateOfBirth = DateTime.Now.AddYears(-50),
                    Nationality = Author.AuthorNationality.British
                });

                context.LibraryBranches.Add(new LibraryBranch { Id = 1, BranchName = "London", Location = LibraryBranch.BCLibraryLocation.BurnabyMetrotown });
                context.Books.Add(new Book { Id = 50, Title = "Harry Potter", AuthorId = 1, LibraryBranchId = 1 });
                await context.SaveChangesAsync();
            }

            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new BooksController(context);
                var result = await controller.Details(50);
                var viewResult = Assert.IsType<ViewResult>(result);
                var model = Assert.IsType<Book>(viewResult.ViewData.Model);
                Assert.Equal("Harry Potter", model.Title);
                Assert.Equal("J.K. Rowling", model.Author?.Name);
            }
        }


        [Fact]
        public async Task Details_ReturnsNotFound_WhenIdIsNull()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new BooksController(context);
                var result = await controller.Details(null);
                Assert.IsType<NotFoundResult>(result);
            }
        }

        [Fact]
        public async Task Create_RedirectsToIndex_WhenModelIsValid()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new BooksController(context);
                var newBook = new Book
                {
                    Title = "New MVC Book",
                    Price = 15.00,
                    AuthorId = 1,
                    LibraryBranchId = 1,
                    Category = Book.BookCategory.Science,
                    PublishedDate = DateTime.Now
                };
                var result = await controller.Create(newBook);
                var redirectResult = Assert.IsType<RedirectToActionResult>(result);
                Assert.Equal("Index", redirectResult.ActionName);
                Assert.Equal(1, await context.Books.CountAsync());
            }
        }

        [Fact]
        public async Task Create_ReturnsView_WhenModelIsInvalid()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new BooksController(context);
                controller.ModelState.AddModelError("Title", "Required");
                var invalidBook = new Book { Price = 20 };
                var result = await controller.Create(invalidBook);
                var viewResult = Assert.IsType<ViewResult>(result);
                Assert.IsType<Book>(viewResult.ViewData.Model);
                Assert.Equal(0, await context.Books.CountAsync());
            }
        }
    }
}