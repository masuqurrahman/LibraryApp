using Xunit;
using Microsoft.EntityFrameworkCore;
using LibraryApp.Api.Controllers;
using LibraryApp.Data;
using LibraryApp.Models;
using LibraryApp.UnitTests.TestHelpers;
using LibraryApp.Api.Dtos.Requisitions; // Ensure DTO namespace matches
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryApp.UnitTests.Api.Controllers
{
    public class RequisitionsApiControllerTests
    {
        // -------------------------------------------------------------------
        // TEST 1: GET /api/Requisitions
        // Verifies correct DTO projection (CustomerName/BookTitle mapping)
        // -------------------------------------------------------------------
        [Fact]
        public async Task GetRequisitions_ReturnsListOfRequisitionDtos()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                // Seed Dependencies
                context.Authors.Add(new Author { Id = 1, Name = "A", DateOfBirth = DateTime.Now, Nationality = Author.AuthorNationality.Other });
                context.LibraryBranches.Add(new LibraryBranch { Id = 1, BranchName = "B", Location = LibraryBranch.BCLibraryLocation.VancouverCentral });

                context.Books.Add(new Book { Id = 10, Title = "Test Book", AuthorId = 1, LibraryBranchId = 1 });
                context.Customers.Add(new Customer { Id = 5, Name = "Test Customer", Email = "t@t.com" });

                // Seed Requisition
                context.Requisitions.Add(new Requisition
                {
                    Id = 1,
                    BookId = 10,
                    CustomerId = 5,
                    RequisitionDate = DateTime.Now,
                    IsReturned = false
                });

                await context.SaveChangesAsync();
            }

            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new RequisitionsApiController(context);

                // ACT
                var result = await controller.GetRequisitions();

                // ASSERT
                var actionResult = Assert.IsType<ActionResult<IEnumerable<RequisitionDto>>>(result);
                // Access Value directly since controller returns list
                var reqList = Assert.IsAssignableFrom<IEnumerable<RequisitionDto>>(actionResult.Value);

                Assert.Single(reqList);
                var dto = reqList.First();

                Assert.Equal(1, dto.Id);
                // Verify Name Mapping logic
                Assert.Equal("Test Book", dto.BookTitle);
                Assert.Equal("Test Customer", dto.CustomerName);
                Assert.False(dto.IsReturned);
            }
        }

        // -------------------------------------------------------------------
        // TEST 2: GET /api/Requisitions/{id} - Success
        // -------------------------------------------------------------------
        [Fact]
        public async Task GetRequisition_ReturnsDto_WhenIdIsValid()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                context.Authors.Add(new Author { Id = 1, Name = "A", DateOfBirth = DateTime.Now, Nationality = Author.AuthorNationality.Other });
                context.LibraryBranches.Add(new LibraryBranch { Id = 1, BranchName = "B", Location = LibraryBranch.BCLibraryLocation.VancouverCentral });
                context.Books.Add(new Book { Id = 20, Title = "Target Book", AuthorId = 1, LibraryBranchId = 1 });
                context.Customers.Add(new Customer { Id = 2, Name = "Jane Doe", Email = "j@j.com" });

                context.Requisitions.Add(new Requisition { Id = 100, BookId = 20, CustomerId = 2 });
                await context.SaveChangesAsync();
            }

            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new RequisitionsApiController(context);

                // ACT
                var result = await controller.GetRequisition(100);

                // ASSERT
                var actionResult = Assert.IsType<ActionResult<RequisitionDto>>(result);
                var dto = Assert.IsType<RequisitionDto>(actionResult.Value);

                Assert.Equal("Target Book", dto.BookTitle);
            }
        }

        // -------------------------------------------------------------------
        // TEST 3: POST - Fail (Business Logic: Book Borrowed)
        // Verifies Conflict (409) when book is already out
        // -------------------------------------------------------------------
        [Fact]
        public async Task PostRequisition_ReturnsConflict_WhenBookIsAlreadyBorrowed()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                context.Authors.Add(new Author { Id = 1, Name = "A", DateOfBirth = DateTime.Now, Nationality = Author.AuthorNationality.Other });
                context.LibraryBranches.Add(new LibraryBranch { Id = 1, BranchName = "B", Location = LibraryBranch.BCLibraryLocation.VancouverCentral });
                context.Books.Add(new Book { Id = 50, Title = "Popular Book", AuthorId = 1, LibraryBranchId = 1 });
                context.Customers.Add(new Customer { Id = 1, Name = "C1", Email = "c1@c.com" });
                context.Customers.Add(new Customer { Id = 2, Name = "C2", Email = "c2@c.com" });

                // C1 has the book
                context.Requisitions.Add(new Requisition { Id = 1, BookId = 50, CustomerId = 1, IsReturned = false });
                await context.SaveChangesAsync();
            }

            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new RequisitionsApiController(context);

                var newReqDto = new RequisitionCreateDto
                {
                    BookId = 50, // Same book
                    CustomerId = 2
                };

                // ACT
                var result = await controller.PostRequisition(newReqDto);

                // ASSERT
                var conflictResult = Assert.IsType<ConflictObjectResult>(result.Result);
                // You can check the message if needed, but Type check is usually enough
            }
        }

        // -------------------------------------------------------------------
        // TEST 4: POST - Success
        // -------------------------------------------------------------------
        [Fact]
        public async Task PostRequisition_ReturnsCreatedAtAction_WhenValid()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                context.Authors.Add(new Author { Id = 1, Name = "A", DateOfBirth = DateTime.Now, Nationality = Author.AuthorNationality.Other });
                context.LibraryBranches.Add(new LibraryBranch { Id = 1, BranchName = "B", Location = LibraryBranch.BCLibraryLocation.VancouverCentral });
                context.Books.Add(new Book { Id = 99, Title = "New Book", AuthorId = 1, LibraryBranchId = 1 });
                context.Customers.Add(new Customer { Id = 10, Name = "New Customer", Email = "n@n.com" });
                await context.SaveChangesAsync();
            }

            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new RequisitionsApiController(context);

                var newReqDto = new RequisitionCreateDto
                {
                    BookId = 99,
                    CustomerId = 10
                };

                // ACT
                var result = await controller.PostRequisition(newReqDto);

                // ASSERT
                var createdAtResult = Assert.IsType<CreatedAtActionResult>(result.Result);
                Assert.Equal(201, createdAtResult.StatusCode);

                var createdDto = Assert.IsType<RequisitionDto>(createdAtResult.Value);
                Assert.Equal("New Book", createdDto.BookTitle);
                Assert.Equal("New Customer", createdDto.CustomerName);
            }
        }

        // -------------------------------------------------------------------
        // TEST 5: PUT - Success (Returning a book)
        // -------------------------------------------------------------------
        [Fact]
        public async Task PutRequisition_ReturnsNoContent_WhenMarkingAsReturned()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                context.Authors.Add(new Author { Id = 1, Name = "A", DateOfBirth = DateTime.Now, Nationality = Author.AuthorNationality.Other });
                context.LibraryBranches.Add(new LibraryBranch { Id = 1, BranchName = "B", Location = LibraryBranch.BCLibraryLocation.VancouverCentral });
                context.Books.Add(new Book { Id = 1, Title = "B", AuthorId = 1, LibraryBranchId = 1 });
                context.Customers.Add(new Customer { Id = 1, Name = "C", Email = "c@c.com" });

                context.Requisitions.Add(new Requisition { Id = 10, BookId = 1, CustomerId = 1, IsReturned = false });
                await context.SaveChangesAsync();
            }

            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new RequisitionsApiController(context);

                var updateDto = new RequisitionUpdateDto
                {
                    IsReturned = true // Check in the book
                };

                // ACT
                var result = await controller.PutRequisition(10, updateDto);

                // ASSERT
                Assert.IsType<NoContentResult>(result);

                var reqInDb = await context.Requisitions.FindAsync(10);
                Assert.NotNull(reqInDb);
                Assert.True(reqInDb.IsReturned);
            }
        }

        // -------------------------------------------------------------------
        // TEST 6: DELETE - Success
        // -------------------------------------------------------------------
        [Fact]
        public async Task DeleteRequisition_ReturnsNoContent_WhenDeleted()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                context.Authors.Add(new Author { Id = 1, Name = "A", DateOfBirth = DateTime.Now, Nationality = Author.AuthorNationality.Other });
                context.LibraryBranches.Add(new LibraryBranch { Id = 1, BranchName = "B", Location = LibraryBranch.BCLibraryLocation.VancouverCentral });
                context.Books.Add(new Book { Id = 1, Title = "B", AuthorId = 1, LibraryBranchId = 1 });
                context.Customers.Add(new Customer { Id = 1, Name = "C", Email = "c@c.com" });

                context.Requisitions.Add(new Requisition { Id = 99, BookId = 1, CustomerId = 1 });
                await context.SaveChangesAsync();
            }

            using (var context = DbContextHelper.GetInMemoryDbContext(dbName))
            {
                var controller = new RequisitionsApiController(context);

                // ACT
                var result = await controller.DeleteRequisition(99);

                // ASSERT
                Assert.IsType<NoContentResult>(result);
                Assert.Equal(0, await context.Requisitions.CountAsync());
            }
        }
    }
}