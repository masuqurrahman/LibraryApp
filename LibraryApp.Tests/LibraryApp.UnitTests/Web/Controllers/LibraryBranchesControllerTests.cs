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
    public class LibraryBranchesControllerTests
    {
        // -------------------------------------------------------------------
        // TEST 1: Index Page
        // Verifies that the list of library branches loads correctly
        // -------------------------------------------------------------------
        [Fact]
        public async Task Index_ReturnsView_WithListOfBranches()
        {
            // ARRANGE
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                context.LibraryBranches.Add(new LibraryBranch { Id = 1, BranchName = "Central", Location = LibraryBranch.BCLibraryLocation.VancouverCentral });
                context.LibraryBranches.Add(new LibraryBranch { Id = 2, BranchName = "Surrey", Location = LibraryBranch.BCLibraryLocation.SurreyCityCentre });
                await context.SaveChangesAsync();
            }

            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new LibraryBranchesController(context);

                // ACT
                var result = await controller.Index();

                // ASSERT
                var viewResult = Assert.IsType<ViewResult>(result);
                var model = Assert.IsAssignableFrom<IEnumerable<LibraryBranch>>(viewResult.ViewData.Model);
                Assert.Equal(2, model.Count());
            }
        }

        // -------------------------------------------------------------------
        // TEST 2: Details Page (Success)
        // Verifies fetching a valid branch by ID
        // -------------------------------------------------------------------
        [Fact]
        public async Task Details_ReturnsView_WhenIdIsValid()
        {
            // ARRANGE
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                context.LibraryBranches.Add(new LibraryBranch { Id = 5, BranchName = "Target Branch", Location = LibraryBranch.BCLibraryLocation.BurnabyMetrotown });
                await context.SaveChangesAsync();
            }

            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new LibraryBranchesController(context);

                // ACT
                var result = await controller.Details(5);

                // ASSERT
                var viewResult = Assert.IsType<ViewResult>(result);
                var model = Assert.IsType<LibraryBranch>(viewResult.ViewData.Model);
                Assert.Equal("Target Branch", model.BranchName);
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
                var controller = new LibraryBranchesController(context);

                // ACT
                var result = await controller.Details(null);

                // ASSERT
                Assert.IsType<NotFoundResult>(result);
            }
        }

        // -------------------------------------------------------------------
        // TEST 4: Create (POST) - Success
        // Verifies saving a new branch
        // -------------------------------------------------------------------
        [Fact]
        public async Task Create_RedirectsToIndex_WhenModelIsValid()
        {
            // ARRANGE
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new LibraryBranchesController(context);

                var newBranch = new LibraryBranch
                {
                    BranchName = "New Branch",
                    Location = LibraryBranch.BCLibraryLocation.RichmondBrighouse
                };

                // ACT
                var result = await controller.Create(newBranch);

                // ASSERT
                // 1. Check Redirect
                var redirectResult = Assert.IsType<RedirectToActionResult>(result);
                Assert.Equal("Index", redirectResult.ActionName);

                // 2. Check Database Count
                Assert.Equal(1, await context.LibraryBranches.CountAsync());

                // 3. Verify Data
                var savedBranch = await context.LibraryBranches.FirstAsync();
                Assert.Equal("New Branch", savedBranch.BranchName);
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
                var controller = new LibraryBranchesController(context);

                // Simulate invalid state (Missing Branch Name)
                controller.ModelState.AddModelError("BranchName", "Required");

                var invalidBranch = new LibraryBranch
                {
                    // Missing BranchName
                    Location = LibraryBranch.BCLibraryLocation.CoquitlamCityCentre
                };

                // ACT
                var result = await controller.Create(invalidBranch);

                // ASSERT
                var viewResult = Assert.IsType<ViewResult>(result);
                Assert.IsType<LibraryBranch>(viewResult.ViewData.Model);

                // Ensure nothing was saved
                Assert.Equal(0, await context.LibraryBranches.CountAsync());
            }
        }

        // -------------------------------------------------------------------
        // TEST 6: Edit (POST) - Success
        // Verifies updating an existing branch
        // -------------------------------------------------------------------
        [Fact]
        public async Task Edit_RedirectsToIndex_WhenUpdateIsSuccessful()
        {
            // ARRANGE
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                context.LibraryBranches.Add(new LibraryBranch { Id = 10, BranchName = "Old Name", Location = LibraryBranch.BCLibraryLocation.LangleyTownship });
                await context.SaveChangesAsync();
            }

            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new LibraryBranchesController(context);

                var updatedBranch = new LibraryBranch
                {
                    Id = 10,
                    BranchName = "Updated Name",
                    Location = LibraryBranch.BCLibraryLocation.LangleyTownship
                };

                // ACT
                var result = await controller.Edit(10, updatedBranch);

                // ASSERT
                var redirectResult = Assert.IsType<RedirectToActionResult>(result);
                Assert.Equal("Index", redirectResult.ActionName);

                // Verify DB update
                var branchInDb = await context.LibraryBranches.FindAsync(10);

                // Prevent CS8602 warning
                Assert.NotNull(branchInDb);

                Assert.Equal("Updated Name", branchInDb.BranchName);
            }
        }

        // -------------------------------------------------------------------
        // TEST 7: Delete (POST) - Success
        // Verifies removing a branch
        // -------------------------------------------------------------------
        [Fact]
        public async Task DeleteConfirmed_RedirectsToIndex_AndRemovesBranch()
        {
            // ARRANGE
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                context.LibraryBranches.Add(new LibraryBranch { Id = 99, BranchName = "To Delete", Location = LibraryBranch.BCLibraryLocation.DeltaGeorgeMackie });
                await context.SaveChangesAsync();
            }

            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new LibraryBranchesController(context);

                // ACT
                var result = await controller.DeleteConfirmed(99);

                // ASSERT
                var redirectResult = Assert.IsType<RedirectToActionResult>(result);
                Assert.Equal("Index", redirectResult.ActionName);

                Assert.Equal(0, await context.LibraryBranches.CountAsync());
            }
        }
    }
}