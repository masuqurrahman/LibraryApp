using Xunit;
using Microsoft.EntityFrameworkCore;
using LibraryApp.Api.Controllers;
using LibraryApp.Data;
using LibraryApp.Models;
using LibraryApp.UnitTests.TestHelpers;
using LibraryApp.Api.Dtos.Books;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryApp.UnitTests.Api.Controllers
{
    public class BooksApiControllerTests
    {
        // -------------------------------------------------------------------
        // TEST 1: GET /api/BooksApi
        // -------------------------------------------------------------------
        [Fact]
        public async Task GetBooks_ReturnsOkResult_WithListOfBookDtos()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                // Seed Dependencies (Author/Branch) with valid data
                context.Authors.Add(new Author { Id = 1, Name = "Api Author", DateOfBirth = DateTime.Now, Nationality = Author.AuthorNationality.American });
                context.LibraryBranches.Add(new LibraryBranch { Id = 1, BranchName = "Api Branch", Location = LibraryBranch.BCLibraryLocation.SurreyCityCentre });

                // Seed Books
                context.Books.Add(new Book { Id = 101, Title = "API Book 1", AuthorId = 1, LibraryBranchId = 1, Price = 10, Category = Book.BookCategory.Fiction });
                context.Books.Add(new Book { Id = 102, Title = "API Book 2", AuthorId = 1, LibraryBranchId = 1, Price = 20, Category = Book.BookCategory.NonFiction });
                await context.SaveChangesAsync();
            }

            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new BooksApiController(context);

                // ACT
                var result = await controller.GetBooks();

                // ASSERT
                // 1. Check that the Result is an OkObjectResult (because you used 'return Ok()')
                var okResult = Assert.IsType<OkObjectResult>(result.Result);

                // 2. Check that the value inside is a List of BookDto
                var returnedBooks = Assert.IsAssignableFrom<IEnumerable<BookDto>>(okResult.Value);

                Assert.Equal(2, returnedBooks.Count());
            }
        }

        // -------------------------------------------------------------------
        // TEST 2: GET /api/BooksApi/{id} - Success
        // -------------------------------------------------------------------
        [Fact]
        public async Task GetBook_ReturnsOkResult_WithBookDto()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                context.Authors.Add(new Author { Id = 1, Name = "Target Author", DateOfBirth = DateTime.Now, Nationality = Author.AuthorNationality.Canadian });
                context.LibraryBranches.Add(new LibraryBranch { Id = 1, BranchName = "Target Branch", Location = LibraryBranch.BCLibraryLocation.VancouverCentral });
                context.Books.Add(new Book { Id = 500, Title = "Target Book", AuthorId = 1, LibraryBranchId = 1, Price = 15, Category = Book.BookCategory.Science });
                await context.SaveChangesAsync();
            }

            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new BooksApiController(context);

                // ACT
                var result = await controller.GetBook(500);

                // ASSERT
                var okResult = Assert.IsType<OkObjectResult>(result.Result);
                var bookDto = Assert.IsType<BookDto>(okResult.Value);

                Assert.Equal("Target Book", bookDto.Title);
            }
        }

        // -------------------------------------------------------------------
        // TEST 3: GET /api/BooksApi/{id} - Not Found
        // -------------------------------------------------------------------
        [Fact]
        public async Task GetBook_ReturnsNotFound_WhenIdDoesNotExist()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new BooksApiController(context);
                var result = await controller.GetBook(999);

                // ASSERT
                // Checks for return NotFound()
                Assert.IsType<NotFoundResult>(result.Result);
            }
        }

        // -------------------------------------------------------------------
        // TEST 4: POST /api/BooksApi - Success
        // -------------------------------------------------------------------
        [Fact]
        public async Task CreateBook_ReturnsCreatedAtAction_WhenValid()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                context.Authors.Add(new Author { Id = 10, Name = "Post Author", DateOfBirth = DateTime.Now, Nationality = Author.AuthorNationality.French });
                context.LibraryBranches.Add(new LibraryBranch { Id = 20, BranchName = "Post Branch", Location = LibraryBranch.BCLibraryLocation.RichmondBrighouse });
                await context.SaveChangesAsync();
            }

            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new BooksApiController(context);

                var newBookDto = new BookCreateDto
                {
                    Title = "New API Book",
                    Price = 25.50M,
                    AuthorId = 10,
                    LibraryBranchId = 20,
                    Category = (int)Book.BookCategory.Technology,
                    PublishedDate = DateTime.Now
                };

                // ACT: Using 'CreateBook' to match your controller method name
                var result = await controller.CreateBook(newBookDto);

                // ASSERT
                var createdAtResult = Assert.IsType<CreatedAtActionResult>(result.Result);
                Assert.Equal(201, createdAtResult.StatusCode);

                // Check DTO returned
                var createdBookDto = Assert.IsType<BookDto>(createdAtResult.Value);
                Assert.Equal("New API Book", createdBookDto.Title);
            }
        }

        // -------------------------------------------------------------------
        // TEST 5: PUT /api/BooksApi/{id} - Success
        // -------------------------------------------------------------------
        [Fact]
        public async Task UpdateBook_ReturnsNoContent_WhenSuccessful()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                context.Authors.Add(new Author { Id = 1, Name = "Original Author", DateOfBirth = DateTime.Now, Nationality = Author.AuthorNationality.British });
                context.LibraryBranches.Add(new LibraryBranch { Id = 1, BranchName = "Original Branch", Location = LibraryBranch.BCLibraryLocation.BurnabyMetrotown });
                context.Books.Add(new Book { Id = 100, Title = "Old Title", Price = 10, AuthorId = 1, LibraryBranchId = 1, Category = Book.BookCategory.Fiction });
                await context.SaveChangesAsync();
            }

            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new BooksApiController(context);

                var updateDto = new UpdateBookDto
                {
                    Title = "Updated Title",
                    Price = 15.00M,
                    AuthorId = 1,
                    LibraryBranchId = 1,
                    Category = (int)Book.BookCategory.NonFiction,
                    PublishedDate = DateTime.Now
                };

                // ACT: Using 'UpdateBook' to match your controller method name
                var result = await controller.UpdateBook(100, updateDto);

                // ASSERT
                Assert.IsType<NoContentResult>(result);

                // Verify DB update
                var updatedBook = await context.Books.FindAsync(100);
                Assert.NotNull(updatedBook);
                Assert.Equal("Updated Title", updatedBook.Title);
            }
        }

        // -------------------------------------------------------------------
        // TEST 6: DELETE /api/BooksApi/{id} - Success
        // -------------------------------------------------------------------
        [Fact]
        public async Task DeleteBook_ReturnsNoContent_WhenDeleted()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                context.Authors.Add(new Author { Id = 1, Name = "Del Author", DateOfBirth = DateTime.Now, Nationality = Author.AuthorNationality.Other });
                context.LibraryBranches.Add(new LibraryBranch { Id = 1, BranchName = "Del Branch", Location = LibraryBranch.BCLibraryLocation.CoquitlamCityCentre });
                context.Books.Add(new Book { Id = 300, Title = "To Be Deleted", AuthorId = 1, LibraryBranchId = 1 });
                await context.SaveChangesAsync();
            }

            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new BooksApiController(context);

                // ACT
                var result = await controller.DeleteBook(300);

                // ASSERT
                Assert.IsType<NoContentResult>(result);
                Assert.Equal(0, await context.Books.CountAsync());
            }
        }
    }
}