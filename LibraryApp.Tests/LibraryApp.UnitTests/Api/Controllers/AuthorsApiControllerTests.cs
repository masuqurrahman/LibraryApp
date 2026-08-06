using Xunit;
using Microsoft.EntityFrameworkCore;
using LibraryApp.Api.Controllers;
using LibraryApp.Data;
using LibraryApp.Models;
using LibraryApp.UnitTests.TestHelpers;
using LibraryApp.Api.Dtos.Authors; // Ensure this namespace matches your DTO location
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryApp.UnitTests.Api.Controllers
{
    public class AuthorsApiControllerTests
    {
        // -------------------------------------------------------------------
        // TEST 1: GET /api/Authors
        // Verifies correct DTO projection and data retrieval
        // -------------------------------------------------------------------
        [Fact]
        public async Task GetAuthors_ReturnsListOfAuthorDtos()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                // Seed Author with Books
                var author = new Author
                {
                    Id = 1,
                    Name = "J.R.R. Tolkien",
                    Nationality = Author.AuthorNationality.British,
                    DateOfBirth = new DateTime(1892, 1, 3)
                };

                context.Authors.Add(author);

                // Seed related Books to test DTO mapping
                context.Books.Add(new Book
                {
                    Id = 101,
                    Title = "The Hobbit",
                    Price = 20,
                    AuthorId = 1,
                    LibraryBranchId = 1,
                    Category = Book.BookCategory.Fiction
                });

                // Add dummy branch required for Book validation if any
                context.LibraryBranches.Add(new LibraryBranch { Id = 1, BranchName = "Main" });

                await context.SaveChangesAsync();
            }

            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new AuthorsApiController(context);

                // ACT
                var result = await controller.GetAuthors();

                // ASSERT
                var actionResult = Assert.IsType<ActionResult<IEnumerable<AuthorDto>>>(result);
                // Because you return the list directly (not wrapped in Ok()), access .Value directly
                var authorList = Assert.IsAssignableFrom<IEnumerable<AuthorDto>>(actionResult.Value);

                Assert.Single(authorList);
                var authorDto = authorList.First();

                Assert.Equal("J.R.R. Tolkien", authorDto.Name);
                Assert.Equal("British", authorDto.Nationality); // Verifies Enum.ToString() conversion

                // Verify Nested Books DTO
                Assert.NotNull(authorDto.Books);
                Assert.Single(authorDto.Books);
                Assert.Equal("The Hobbit", authorDto.Books.First().Title);
            }
        }

        // -------------------------------------------------------------------
        // TEST 2: GET /api/Authors/{id} - Success
        // -------------------------------------------------------------------
        [Fact]
        public async Task GetAuthor_ReturnsAuthorDto_WhenIdIsValid()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                context.Authors.Add(new Author
                {
                    Id = 5,
                    Name = "Jane Austen",
                    Nationality = Author.AuthorNationality.British,
                    DateOfBirth = new DateTime(1775, 12, 16)
                });
                await context.SaveChangesAsync();
            }

            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new AuthorsApiController(context);

                // ACT
                var result = await controller.GetAuthor(5);

                // ASSERT
                var actionResult = Assert.IsType<ActionResult<AuthorDto>>(result);
                var authorDto = Assert.IsType<AuthorDto>(actionResult.Value);

                Assert.Equal("Jane Austen", authorDto.Name);
            }
        }

        // -------------------------------------------------------------------
        // TEST 3: GET /api/Authors/{id} - Not Found
        // -------------------------------------------------------------------
        [Fact]
        public async Task GetAuthor_ReturnsNotFound_WhenIdDoesNotExist()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new AuthorsApiController(context);
                var result = await controller.GetAuthor(999);
                Assert.IsType<NotFoundResult>(result.Result);
            }
        }

        // -------------------------------------------------------------------
        // TEST 4: POST /api/Authors - Success
        // -------------------------------------------------------------------
        [Fact]
        public async Task PostAuthor_ReturnsCreatedAtAction_WhenValid()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new AuthorsApiController(context);

                var newAuthorDto = new AuthorCreateDto
                {
                    Name = "New Author",
                    Biography = "Bio",
                    DateOfBirth = new DateTime(1980, 1, 1),
                    Nationality = Author.AuthorNationality.Canadian
                };

                // ACT
                var result = await controller.PostAuthor(newAuthorDto);

                // ASSERT
                var createdAtResult = Assert.IsType<CreatedAtActionResult>(result.Result);
                Assert.Equal(201, createdAtResult.StatusCode);

                var createdAuthor = Assert.IsType<Author>(createdAtResult.Value);
                Assert.Equal("New Author", createdAuthor.Name);

                // Verify DB
                Assert.Equal(1, await context.Authors.CountAsync());
            }
        }

        // -------------------------------------------------------------------
        // TEST 5: PUT /api/Authors/{id} - Success
        // -------------------------------------------------------------------
        [Fact]
        public async Task PutAuthor_ReturnsNoContent_WhenUpdateIsSuccessful()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                context.Authors.Add(new Author { Id = 10, Name = "Old Name", DateOfBirth = DateTime.Now, Nationality = Author.AuthorNationality.Other });
                await context.SaveChangesAsync();
            }

            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new AuthorsApiController(context);

                var updateDto = new AuthorUpdateDto
                {
                    Name = "Updated Name",
                    Biography = "Updated Bio",
                    DateOfBirth = DateTime.Now,
                    Nationality = Author.AuthorNationality.French
                };

                // ACT
                var result = await controller.PutAuthor(10, updateDto);

                // ASSERT
                Assert.IsType<NoContentResult>(result);

                var updatedAuthor = await context.Authors.FindAsync(10);
                Assert.NotNull(updatedAuthor);
                Assert.Equal("Updated Name", updatedAuthor.Name);
                Assert.NotNull(updatedAuthor.UpdatedAt); // Check timestamp logic
            }
        }

        // -------------------------------------------------------------------
        // TEST 6: DELETE /api/Authors/{id} - Success
        // -------------------------------------------------------------------
        [Fact]
        public async Task DeleteAuthor_ReturnsNoContent_WhenDeleted()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                context.Authors.Add(new Author { Id = 99, Name = "Delete Me", DateOfBirth = DateTime.Now, Nationality = Author.AuthorNationality.Other });
                await context.SaveChangesAsync();
            }

            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new AuthorsApiController(context);

                // ACT
                var result = await controller.DeleteAuthor(99);

                // ASSERT
                Assert.IsType<NoContentResult>(result);
                Assert.Equal(0, await context.Authors.CountAsync());
            }
        }
    }
}