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
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LibraryApp.UnitTests.Web.Controllers
{
    public class RequisitionsControllerTests
    {
        [Fact]
        public async Task Index_ReturnsView_WithListOfRequisitions()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                context.Authors.Add(new Author { Id = 1, Name = "Test Author", DateOfBirth = DateTime.Now, Nationality = Author.AuthorNationality.American });
                context.LibraryBranches.Add(new LibraryBranch { Id = 1, BranchName = "Main", Location = LibraryBranch.BCLibraryLocation.VancouverCentral });
                context.Books.Add(new Book { Id = 10, Title = "Book 1", AuthorId = 1, LibraryBranchId = 1 });
                context.Customers.Add(new Customer { Id = 5, Name = "John Doe", Email = "john@test.com" });

                context.Requisitions.Add(new Requisition { Id = 1, BookId = 10, CustomerId = 5, RequisitionDate = DateTime.Now });
                await context.SaveChangesAsync();
            }

            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new RequisitionsController(context);
                var result = await controller.Index();
                var viewResult = Assert.IsType<ViewResult>(result);
                var model = Assert.IsAssignableFrom<IEnumerable<Requisition>>(viewResult.ViewData.Model);

                // FIX: Use Assert.Single instead of Assert.Equal(1, count)
                Assert.Single(model);
            }
        }

        [Fact]
        public async Task Details_ReturnsView_WhenIdIsValid()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                context.Authors.Add(new Author { Id = 1, Name = "Author", DateOfBirth = DateTime.Now, Nationality = Author.AuthorNationality.British });
                context.LibraryBranches.Add(new LibraryBranch { Id = 1, BranchName = "Main", Location = LibraryBranch.BCLibraryLocation.SurreyCityCentre });
                context.Books.Add(new Book { Id = 20, Title = "Target Book", AuthorId = 1, LibraryBranchId = 1 });
                context.Customers.Add(new Customer { Id = 2, Name = "Jane Doe", Email = "jane@test.com" });

                context.Requisitions.Add(new Requisition { Id = 100, BookId = 20, CustomerId = 2 });
                await context.SaveChangesAsync();
            }

            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new RequisitionsController(context);
                var result = await controller.Details(100);

                var viewResult = Assert.IsType<ViewResult>(result);
                var model = Assert.IsType<Requisition>(viewResult.ViewData.Model);
                Assert.Equal(100, model.Id);
                Assert.Equal("Target Book", model.Book?.Title);
            }
        }

        [Fact]
        public void Create_GET_ExcludesBorrowedBooks()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                // FIX: Swapped .Other (invalid) for .VancouverCentral (valid)
                context.Authors.Add(new Author { Id = 1, Name = "A", DateOfBirth = DateTime.Now, Nationality = Author.AuthorNationality.Other });
                context.LibraryBranches.Add(new LibraryBranch { Id = 1, BranchName = "B", Location = LibraryBranch.BCLibraryLocation.VancouverCentral });

                context.Books.Add(new Book { Id = 1, Title = "Available Book", AuthorId = 1, LibraryBranchId = 1 });
                context.Books.Add(new Book { Id = 2, Title = "Borrowed Book", AuthorId = 1, LibraryBranchId = 1 });

                context.Customers.Add(new Customer { Id = 1, Name = "C", Email = "c@c.com" });
                context.Requisitions.Add(new Requisition { Id = 1, BookId = 2, CustomerId = 1, IsReturned = false });
                context.SaveChanges();
            }

            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new RequisitionsController(context);
                var result = controller.Create();

                var viewResult = Assert.IsType<ViewResult>(result);
                var bookList = Assert.IsType<SelectList>(viewResult.ViewData["BookId"]);

                // FIX: Use Assert.Single to check count is 1
                Assert.Single(bookList);
                Assert.Equal("Available Book", bookList.First().Text);
            }
        }

        [Fact]
        public async Task Create_POST_RedirectsToIndex_WhenValid()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                context.Authors.Add(new Author { Id = 1, Name = "A", DateOfBirth = DateTime.Now, Nationality = Author.AuthorNationality.Other });
                context.LibraryBranches.Add(new LibraryBranch { Id = 1, BranchName = "B", Location = LibraryBranch.BCLibraryLocation.AbbotsfordCommunity });
                context.Books.Add(new Book { Id = 50, Title = "New Book", AuthorId = 1, LibraryBranchId = 1 });
                context.Customers.Add(new Customer { Id = 10, Name = "New Cust", Email = "n@n.com" });
                await context.SaveChangesAsync();
            }

            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new RequisitionsController(context);
                var newReq = new Requisition { BookId = 50, CustomerId = 10 };

                var result = await controller.Create(newReq);

                var redirectResult = Assert.IsType<RedirectToActionResult>(result);
                Assert.Equal("Index", redirectResult.ActionName);
                Assert.Equal(1, await context.Requisitions.CountAsync());
            }
        }

        [Fact]
        public async Task Edit_GET_IncludesCurrentBook_EvenIfBorrowed()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                context.Authors.Add(new Author { Id = 1, Name = "A", DateOfBirth = DateTime.Now, Nationality = Author.AuthorNationality.Other });
                context.LibraryBranches.Add(new LibraryBranch { Id = 1, BranchName = "B", Location = LibraryBranch.BCLibraryLocation.LangleyTownship });
                context.Books.Add(new Book { Id = 1, Title = "My Book", AuthorId = 1, LibraryBranchId = 1 });
                context.Customers.Add(new Customer { Id = 1, Name = "C", Email = "c@c.com" });

                context.Requisitions.Add(new Requisition { Id = 5, BookId = 1, CustomerId = 1, IsReturned = false });
                await context.SaveChangesAsync();
            }

            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new RequisitionsController(context);
                var result = await controller.Edit(5);

                var viewResult = Assert.IsType<ViewResult>(result);
                var bookList = Assert.IsType<SelectList>(viewResult.ViewData["BookId"]);

                Assert.Contains(bookList, x => x.Text == "My Book");
            }
        }

        [Fact]
        public async Task DeleteConfirmed_RedirectsToIndex_AndRemovesRequisition()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                context.Authors.Add(new Author { Id = 1, Name = "A", DateOfBirth = DateTime.Now, Nationality = Author.AuthorNationality.Other });

                // FIX: Changed .Other (invalid) to .RichmondBrighouse (valid)
                context.LibraryBranches.Add(new LibraryBranch { Id = 1, BranchName = "B", Location = LibraryBranch.BCLibraryLocation.RichmondBrighouse });

                context.Books.Add(new Book { Id = 1, Title = "To Delete", AuthorId = 1, LibraryBranchId = 1 });
                context.Customers.Add(new Customer { Id = 1, Name = "C", Email = "c@c.com" });
                context.Requisitions.Add(new Requisition { Id = 99, BookId = 1, CustomerId = 1 });
                await context.SaveChangesAsync();
            }

            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new RequisitionsController(context);
                var result = await controller.DeleteConfirmed(99);

                var redirectResult = Assert.IsType<RedirectToActionResult>(result);
                Assert.Equal("Index", redirectResult.ActionName);
                Assert.Equal(0, await context.Requisitions.CountAsync());
            }
        }
    }
}