using Xunit;
using Microsoft.EntityFrameworkCore;
using LibraryApp.Api.Controllers;
using LibraryApp.Data;
using LibraryApp.Models;
using LibraryApp.UnitTests.TestHelpers;
using LibraryApp.Api.Dtos.LibraryBranches; // Namespace for Branch DTOs
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryApp.UnitTests.Api.Controllers
{
    public class LibraryBranchesApiControllerTests
    {
        // -------------------------------------------------------------------
        // TEST 1: GET /api/LibraryBranches
        // Verifies correct DTO projection including nested Books
        // -------------------------------------------------------------------
        [Fact]
        public async Task GetLibraryBranches_ReturnsListOfBranchDtos()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                // Seed Dependencies
                context.Authors.Add(new Author { Id = 1, Name = "Branch Author", DateOfBirth = DateTime.Now, Nationality = Author.AuthorNationality.Canadian });

                // Seed Branch
                var branch = new LibraryBranch
                {
                    Id = 1,
                    BranchName = "Main API Branch",
                    Location = LibraryBranch.BCLibraryLocation.VancouverCentral
                };
                context.LibraryBranches.Add(branch);

                // Seed Book associated with Branch
                context.Books.Add(new Book
                {
                    Id = 100,
                    Title = "Branch Book 1",
                    Price = 15,
                    AuthorId = 1,
                    LibraryBranchId = 1,
                    Category = Book.BookCategory.Science
                });

                await context.SaveChangesAsync();
            }

            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new LibraryBranchesController(context);

                // ACT
                var result = await controller.GetLibraryBranches();

                // ASSERT
                var actionResult = Assert.IsType<ActionResult<IEnumerable<LibraryBranchDto>>>(result);
                // Since Controller returns the list directly (not wrapped in Ok()), access Value directly
                var branchList = Assert.IsAssignableFrom<IEnumerable<LibraryBranchDto>>(actionResult.Value);

                Assert.Single(branchList);
                var dto = branchList.First();

                Assert.Equal("Main API Branch", dto.BranchName);
                Assert.Equal(LibraryBranch.BCLibraryLocation.VancouverCentral.ToString(), dto.Location);

                // Verify Nested Books DTO
                Assert.NotNull(dto.Books);
                Assert.Single(dto.Books);
                Assert.Equal("Branch Book 1", dto.Books.First().Title);
                Assert.Equal("Branch Author", dto.Books.First().AuthorName);
            }
        }

        // -------------------------------------------------------------------
        // TEST 2: GET /api/LibraryBranches/{id} - Success
        // -------------------------------------------------------------------
        [Fact]
        public async Task GetLibraryBranch_ReturnsBranchDto_WhenIdIsValid()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                context.LibraryBranches.Add(new LibraryBranch
                {
                    Id = 5,
                    BranchName = "Target API Branch",
                    Location = LibraryBranch.BCLibraryLocation.SurreyCityCentre
                });
                await context.SaveChangesAsync();
            }

            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new LibraryBranchesController(context);

                // ACT
                var result = await controller.GetLibraryBranch(5);

                // ASSERT
                var actionResult = Assert.IsType<ActionResult<LibraryBranchDto>>(result);
                var dto = Assert.IsType<LibraryBranchDto>(actionResult.Value);

                Assert.Equal("Target API Branch", dto.BranchName);
            }
        }

        // -------------------------------------------------------------------
        // TEST 3: GET /api/LibraryBranches/{id} - Not Found
        // -------------------------------------------------------------------
        [Fact]
        public async Task GetLibraryBranch_ReturnsNotFound_WhenIdDoesNotExist()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new LibraryBranchesController(context);
                var result = await controller.GetLibraryBranch(999);
                Assert.IsType<NotFoundResult>(result.Result);
            }
        }

        // -------------------------------------------------------------------
        // TEST 4: POST /api/LibraryBranches - Success
        // -------------------------------------------------------------------
        [Fact]
        public async Task PostLibraryBranch_ReturnsCreatedAtAction_WhenValid()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new LibraryBranchesController(context);

                var newBranchDto = new LibraryBranchCreateDto
                {
                    BranchName = "New API Branch",
                    Location = LibraryBranch.BCLibraryLocation.RichmondBrighouse
                };

                // ACT
                var result = await controller.PostLibraryBranch(newBranchDto);

                // ASSERT
                var createdAtResult = Assert.IsType<CreatedAtActionResult>(result.Result);
                Assert.Equal(201, createdAtResult.StatusCode);

                var createdDto = Assert.IsType<LibraryBranchDto>(createdAtResult.Value);
                Assert.Equal("New API Branch", createdDto.BranchName);

                // Verify DB
                Assert.Equal(1, await context.LibraryBranches.CountAsync());
            }
        }

        // -------------------------------------------------------------------
        // TEST 5: PUT /api/LibraryBranches/{id} - Success
        // -------------------------------------------------------------------
        [Fact]
        public async Task PutLibraryBranch_ReturnsNoContent_WhenUpdateIsSuccessful()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                context.LibraryBranches.Add(new LibraryBranch
                {
                    Id = 10,
                    BranchName = "Old Name",
                    Location = LibraryBranch.BCLibraryLocation.BurnabyMetrotown
                });
                await context.SaveChangesAsync();
            }

            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new LibraryBranchesController(context);

                var updateDto = new LibraryBranchUpdateDto
                {
                    BranchName = "Updated Name",
                    Location = LibraryBranch.BCLibraryLocation.CoquitlamCityCentre
                };

                // ACT
                var result = await controller.PutLibraryBranch(10, updateDto);

                // ASSERT
                Assert.IsType<NoContentResult>(result);

                var updatedBranch = await context.LibraryBranches.FindAsync(10);
                Assert.NotNull(updatedBranch);
                Assert.Equal("Updated Name", updatedBranch.BranchName);
                Assert.Equal(LibraryBranch.BCLibraryLocation.CoquitlamCityCentre, updatedBranch.Location);
            }
        }

        // -------------------------------------------------------------------
        // TEST 6: DELETE /api/LibraryBranches/{id} - Success
        // -------------------------------------------------------------------
        [Fact]
        public async Task DeleteLibraryBranch_ReturnsNoContent_WhenDeleted()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                context.LibraryBranches.Add(new LibraryBranch
                {
                    Id = 99,
                    BranchName = "Delete Me",
                    Location = LibraryBranch.BCLibraryLocation.DeltaGeorgeMackie
                });
                await context.SaveChangesAsync();
            }

            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new LibraryBranchesController(context);

                // ACT
                var result = await controller.DeleteLibraryBranch(99);

                // ASSERT
                Assert.IsType<NoContentResult>(result);
                Assert.Equal(0, await context.LibraryBranches.CountAsync());
            }
        }
    }
}