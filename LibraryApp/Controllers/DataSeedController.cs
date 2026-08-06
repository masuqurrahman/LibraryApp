using LibraryApp.Data;
using LibraryApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace LibraryApp.Controllers
{
    public class DataSeedController : Controller
    {
        private readonly AppDbContext _context;
        private readonly string _seedFolder;

        public DataSeedController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _seedFolder = Path.Combine(env.ContentRootPath, "DataSeed"); 
        }

        // Show list of JSON files
        public IActionResult Index()
        {
            if (!Directory.Exists(_seedFolder))
            {
                Directory.CreateDirectory(_seedFolder);
            }

            var files = Directory.GetFiles(_seedFolder, "*.json")
                                 .Select(Path.GetFileName)
                                 .ToList();

            ViewBag.Message = TempData["Message"];
            ViewBag.Logs = TempData["Logs"];

            return View(files);
        }
        public IActionResult ViewFile(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return BadRequest("File name cannot be empty.");

            // Sanitize file name to avoid path injection
            fileName = Path.GetFileName(fileName);
            var filePath = Path.Combine(_seedFolder, fileName);

            if (!System.IO.File.Exists(filePath))
                return NotFound($"File not found: {fileName}");

            var content = System.IO.File.ReadAllText(filePath);
            ViewBag.FileName = fileName;

            // Pass JSON content to view as the model
            return View((object)content);
        }


        // Run seed script sequentially
        [HttpPost]
        public IActionResult RunSeed()
        {
            var logBuilder = new StringBuilder();
            logBuilder.AppendLine("Starting data import...\n");

            ClearDatabaseInternal(logBuilder);

            // Then import data
            ImportJson<Author>("Authors.json", logBuilder);
            ImportJson<LibraryBranch>("LibraryBranches.json", logBuilder);
            ImportJson<Customer>("Customers.json", logBuilder);
            ImportJson<Book>("Books.json", logBuilder);

            try
            {
                _context.SaveChanges();
                logBuilder.AppendLine("\nData imported successfully!");
                TempData["Message"] = "Data import complete!";
            }
            catch (Exception ex)
            {
                logBuilder.AppendLine($"\nError saving data: {ex.Message}");
                TempData["Message"] = "Data import failed!";
            }

            TempData["Logs"] = logBuilder.ToString();
            return RedirectToAction("Index");
        }

        private void ImportJson<T>(string fileName, StringBuilder logBuilder) where T : class
        {
            var filePath = Path.Combine(_seedFolder, fileName);
            if (!System.IO.File.Exists(filePath))
            {
                logBuilder.AppendLine($"File not found: {fileName}");
                return;
            }
            var json = System.IO.File.ReadAllText(filePath);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new JsonStringEnumConverter() }
            };

            try
            {
                var data = JsonSerializer.Deserialize<List<T>>(json, options);

                if (data != null)
                {
                    _context.Set<T>().AddRange(data);
                    logBuilder.AppendLine($"Imported {data.Count} records from {fileName}");
                }
                else
                {
                    logBuilder.AppendLine($"No valid data in {fileName}");
                }
            }
            catch (Exception ex)
            {
                logBuilder.AppendLine($"Failed to import {fileName}: {ex.Message}");
            }
        }

        [HttpPost]
        public IActionResult ClearDatabaseInternal(StringBuilder? logBuilder = null)
        {
            logBuilder ??= new StringBuilder();
            logBuilder.AppendLine("Clearing all tables...");

            try
            {
                _context.Books.RemoveRange(_context.Books);
                _context.Authors.RemoveRange(_context.Authors);
                _context.Customers.RemoveRange(_context.Customers);
                _context.LibraryBranches.RemoveRange(_context.LibraryBranches);
                _context.SaveChanges();

                logBuilder.AppendLine("All tables cleared successfully!\n");
            }
            catch (Exception ex)
            {
                logBuilder.AppendLine($"Error clearing database: {ex.Message}\n");
            }

            return Content(logBuilder.ToString());
        }

        // Public action for Clear button
        [HttpPost]
        public IActionResult ClearDatabase()
        {
            var logBuilder = new StringBuilder();
            ClearDatabaseInternal(logBuilder);

            TempData["Message"] = "Database cleared successfully!";
            TempData["Logs"] = logBuilder.ToString();

            return RedirectToAction("Index");
        }
    }
}