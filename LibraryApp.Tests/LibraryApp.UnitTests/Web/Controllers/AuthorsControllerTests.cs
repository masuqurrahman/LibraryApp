using Xunit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryApp.Controllers; // MVC Controller
using LibraryApp.Models;
using LibraryApp.UnitTests.TestHelpers;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System;

namespace LibraryApp.UnitTests.Web.Controllers
{
    public class AuthorsControllerTests
    {
        // -------------------------------------------------------------------
        // TEST 1: Index Page
        // Verifies that the list of authors loads correctly
        // -------------------------------------------------------------------
        [Fact]
        public async Task Index_ReturnsView_WithListOfAuthors()
        {
            // ARRANGE
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                context.Authors.Add(new Author
                {
                    Id = 1,
                    Name = "J.K. Rowling",
                    DateOfBirth = new DateTime(1965, 7, 31),
                    Nationality = Author.AuthorNationality.British
                });
                context.Authors.Add(new Author
                {
                    Id = 2,
                    Name = "George Orwell",
                    DateOfBirth = new DateTime(1903, 6, 25),
                    Nationality = Author.AuthorNationality.British
                });
                await context.SaveChangesAsync();
            }

            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new AuthorsController(context);

                // ACT
                var result = await controller.Index();

                // ASSERT
                var viewResult = Assert.IsType<ViewResult>(result);
                var model = Assert.IsAssignableFrom<IEnumerable<Author>>(viewResult.ViewData.Model);
                Assert.Equal(2, model.Count());
            }
        }

        // -------------------------------------------------------------------
        // TEST 2: Details Page (Success)
        // Verifies fetching a valid author by ID
        // -------------------------------------------------------------------
        [Fact]
        public async Task Details_ReturnsView_WhenIdIsValid()
        {
            // ARRANGE
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                context.Authors.Add(new Author
                {
                    Id = 10,
                    Name = "Test Author",
                    DateOfBirth = DateTime.Now,
                    Nationality = Author.AuthorNationality.Canadian
                });
                await context.SaveChangesAsync();
            }

            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new AuthorsController(context);

                // ACT
                var result = await controller.Details(10);

                // ASSERT
                var viewResult = Assert.IsType<ViewResult>(result);
                var model = Assert.IsType<Author>(viewResult.ViewData.Model);
                Assert.Equal("Test Author", model.Name);
            }
        }

        // -------------------------------------------------------------------
        // TEST 3: Details Page (Fail)
        // Verifies 404 behavior for missing ID
        // -------------------------------------------------------------------
        [Fact]
        public async Task Details_ReturnsNotFound_WhenIdIsNull()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new AuthorsController(context);

                // ACT
                var result = await controller.Details(null);

                // ASSERT
                Assert.IsType<NotFoundResult>(result);
            }
        }

        // -------------------------------------------------------------------
        // TEST 4: Create (POST) - Success
        // Verifies saving a new author
        // -------------------------------------------------------------------
        [Fact]
        public async Task Create_RedirectsToIndex_WhenModelIsValid()
        {
            // ARRANGE
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new AuthorsController(context);

                var newAuthor = new Author
                {
                    Name = "New Author",
                    Biography = "Bio",
                    DateOfBirth = new DateTime(1990, 1, 1),
                    Nationality = Author.AuthorNationality.American
                };

                // ACT
                var result = await controller.Create(newAuthor);

                // ASSERT
                // 1. Check Redirect
                var redirectResult = Assert.IsType<RedirectToActionResult>(result);
                Assert.Equal("Index", redirectResult.ActionName);

                // 2. Check Database Count
                Assert.Equal(1, await context.Authors.CountAsync());

                // 3. Check Date Logic (Controller sets CreatedAt)
                var savedAuthor = await context.Authors.FirstAsync();
                Assert.NotEqual(default(DateTime), savedAuthor.CreatedAt);
            }
        }

        // -------------------------------------------------------------------
        // TEST 5: Create (POST) - Validation Fail
        // Verifies invalid data returns the view with errors
        // -------------------------------------------------------------------
        [Fact]
        public async Task Create_ReturnsView_WhenModelIsInvalid()
        {
            // ARRANGE
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new AuthorsController(context);

                // Simulate invalid state (Missing Name)
                controller.ModelState.AddModelError("Name", "Required");

                var invalidAuthor = new Author
                {
                    // Missing Name
                    Nationality = Author.AuthorNationality.French
                };

                // ACT
                var result = await controller.Create(invalidAuthor);

                // ASSERT
                var viewResult = Assert.IsType<ViewResult>(result);
                Assert.IsType<Author>(viewResult.ViewData.Model);

                // Ensure nothing was saved
                Assert.Equal(0, await context.Authors.CountAsync());
            }
        }

        // -------------------------------------------------------------------
        // TEST 6: Edit (POST) - Success
        // Verifies updating an existing author
        // -------------------------------------------------------------------
        [Fact]
        public async Task Edit_RedirectsToIndex_WhenUpdateIsSuccessful()
        {
            // ARRANGE
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                context.Authors.Add(new Author
                {
                    Id = 5,
                    Name = "Old Name",
                    DateOfBirth = DateTime.Now,
                    Nationality = Author.AuthorNationality.German
                });
                await context.SaveChangesAsync();
            }

            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new AuthorsController(context);

                var updatedAuthor = new Author
                {
                    Id = 5,
                    Name = "Updated Name",
                    DateOfBirth = DateTime.Now,
                    Nationality = Author.AuthorNationality.German,
                    CreatedAt = DateTime.Now
                };

                // ACT
                var result = await controller.Edit(5, updatedAuthor);

                // ASSERT
                var redirectResult = Assert.IsType<RedirectToActionResult>(result);
                Assert.Equal("Index", redirectResult.ActionName);

                // Verify DB update
                var authorInDb = await context.Authors.FindAsync(5);
                Assert.NotNull(authorInDb);
                Assert.Equal("Updated Name", authorInDb.Name);

                // Verify Update Timestamp logic
                Assert.NotNull(authorInDb.UpdatedAt);
            }
        }

        // -------------------------------------------------------------------
        // TEST 7: Delete (POST) - Success
        // Verifies removing an author
        // -------------------------------------------------------------------
        [Fact]
        public async Task DeleteConfirmed_RedirectsToIndex_AndRemovesAuthor()
        {
            // ARRANGE
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                context.Authors.Add(new Author
                {
                    Id = 99,
                    Name = "To Delete",
                    DateOfBirth = DateTime.Now,
                    Nationality = Author.AuthorNationality.Other
                });
                await context.SaveChangesAsync();
            }

            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new AuthorsController(context);

                // ACT
                var result = await controller.DeleteConfirmed(99);

                // ASSERT
                var redirectResult = Assert.IsType<RedirectToActionResult>(result);
                Assert.Equal("Index", redirectResult.ActionName);

                Assert.Equal(0, await context.Authors.CountAsync());
            }
        }
    }
}