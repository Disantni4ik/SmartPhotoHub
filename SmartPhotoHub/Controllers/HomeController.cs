using System.Diagnostics;
using Azure;
using Azure.AI.Vision.ImageAnalysis;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartPhotoHub.Context;
using SmartPhotoHub.Models;

namespace SmartPhotoHub.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;
        public HomeController(AppDbContext context, IConfiguration configuration, IWebHostEnvironment environment)
        {
            _context = context;
            _configuration = configuration;
            _environment = environment;
        }
        public IActionResult Index(string searchString)
        {
            var photosQuery = _context.Photos.Include(p => p.Tags).AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                searchString = searchString.Trim().ToLower();

                photosQuery = photosQuery.Where(p =>
                    p.UrlPath.ToLower().Contains(searchString) ||
                    p.Tags.Any(t => t.Name.ToLower().Contains(searchString))
                );
            }

            ViewBag.CurrentFilter = searchString;

            var photos = photosQuery.ToList();
            return View(photos);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(IFormFile formFile)
        {
            if (formFile == null || formFile.Length == 0)
            {
                ModelState.AddModelError("", "Please select a file.");
                return View();
            }

            string folder = Path.Combine(_environment.WebRootPath, "uploads");
            Directory.CreateDirectory(folder);

            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(formFile.FileName);
            string filePath = Path.Combine(folder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await formFile.CopyToAsync(stream);
            }

            string endpoint = _configuration["VisionAPIEndpoint"];
            string apiKey = _configuration["VisionAPIKey"];

            using var imageStream = formFile.OpenReadStream();
            var imageBytes = BinaryData.FromStream(imageStream);

            var futures = VisualFeatures.Tags;

            var client = new ImageAnalysisClient(new Uri(endpoint), new AzureKeyCredential(apiKey));

            ImageAnalysisResult result = await client.AnalyzeAsync(imageBytes, futures);

            var tagList = result.Tags.Values.Select(t => t.Name).ToList();

            var newPhoto = new Photo
            {
                UrlPath = "/uploads/" + fileName
            };

            foreach (var tagName in tagList)
            {
                var photoTag = new PhotoTag
                {
                    Name = tagName,
                    Photo = newPhoto
                };
                _context.PhotoTags.Add(photoTag);
            }

            _context.Photos.Add(newPhoto);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}
