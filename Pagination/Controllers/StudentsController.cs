using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pagination.Data;
using Pagination.Models;

namespace Pagination.Controllers;

public class StudentsController(ApplicationDbContext context, IWebHostEnvironment environment) : Controller
{
    private const int PageSize = 5;
    private const long MaxImageSize = 2 * 1024 * 1024;
    private static readonly byte[] PngSignature = [137, 80, 78, 71, 13, 10, 26, 10];

    public async Task<IActionResult> Index(string? searchString, int pageNumber = 1)
    {
        searchString = searchString?.Trim() ?? string.Empty;
        pageNumber = Math.Max(pageNumber, 1);

        var query = context.Students.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(searchString))
        {
            query = query.Where(student =>
                student.FirstName.Contains(searchString) ||
                student.LastName.Contains(searchString) ||
                student.Specialty.Contains(searchString));
        }

        var totalCount = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)PageSize));
        pageNumber = Math.Min(pageNumber, totalPages);

        var students = await query
            .OrderBy(student => student.Id)
            .Skip((pageNumber - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        return View(new StudentListViewModel
        {
            Students = students,
            SearchString = searchString,
            PageNumber = pageNumber,
            TotalPages = totalPages,
            TotalCount = totalCount
        });
    }

    [HttpGet]
    public IActionResult Create() => View(new CreateStudentViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateStudentViewModel model)
    {
        string? savedImagePath = null;

        if (model.ProfileImage is { Length: > 0 } image)
        {
            var validationError = await ValidateImageAsync(image);
            if (validationError is not null)
            {
                ModelState.AddModelError(nameof(model.ProfileImage), validationError);
            }
            else
            {
                var extension = Path.GetExtension(image.FileName).ToLowerInvariant();
                var fileName = $"{Guid.NewGuid():N}{extension}";
                var uploadsDirectory = Path.Combine(environment.ContentRootPath, "uploads");
                Directory.CreateDirectory(uploadsDirectory);
                var imagePath = Path.Combine(uploadsDirectory, fileName);

                await using (var stream = new FileStream(imagePath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    await image.CopyToAsync(stream);
                }

                savedImagePath = $"uploads/{fileName}";
            }
        }

        if (!ModelState.IsValid)
        {
            if (savedImagePath is not null)
            {
                System.IO.File.Delete(Path.Combine(environment.ContentRootPath, savedImagePath.Replace('/', Path.DirectorySeparatorChar)));
            }

            return View(model);
        }

        var student = new Student
        {
            FirstName = model.FirstName.Trim(),
            LastName = model.LastName.Trim(),
            Specialty = model.Specialty.Trim(),
            ProfileImagePath = savedImagePath
        };

        context.Students.Add(student);
        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            if (savedImagePath is not null)
            {
                System.IO.File.Delete(Path.Combine(environment.ContentRootPath, savedImagePath.Replace('/', Path.DirectorySeparatorChar)));
            }

            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult ProfileImage(string? fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return NotFound();
        }

        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        if (!Guid.TryParse(Path.GetFileNameWithoutExtension(fileName), out _) || extension is not (".jpg" or ".jpeg" or ".png"))
        {
            return NotFound();
        }

        var path = Path.Combine(environment.ContentRootPath, "uploads", fileName);
        if (!System.IO.File.Exists(path))
        {
            return NotFound();
        }

        var contentType = extension == ".png" ? "image/png" : "image/jpeg";
        return PhysicalFile(path, contentType);
    }

    private static async Task<string?> ValidateImageAsync(IFormFile image)
    {
        if (image.Length > MaxImageSize)
        {
            return "Сурет өлшемі 2 МБ-тан аспауы керек.";
        }

        var extension = Path.GetExtension(image.FileName).ToLowerInvariant();
        var isJpeg = extension is ".jpg" or ".jpeg";
        var isPng = extension == ".png";
        if (!isJpeg && !isPng)
        {
            return "Тек .jpg, .jpeg және .png файлдарына рұқсат етіледі.";
        }

        var expectedContentType = isPng ? "image/png" : "image/jpeg";
        if (!string.Equals(image.ContentType, expectedContentType, StringComparison.OrdinalIgnoreCase))
        {
            return "Файлдың MIME түрі кеңейтіміне сәйкес емес.";
        }

        var header = new byte[8];
        await using var stream = image.OpenReadStream();
        var signatureLength = isPng ? PngSignature.Length : 3;
        var bytesRead = await stream.ReadAtLeastAsync(header.AsMemory(), signatureLength, throwOnEndOfStream: false);
        var hasPngSignature = bytesRead >= PngSignature.Length && header.AsSpan().SequenceEqual(PngSignature);
        var hasJpegSignature = bytesRead >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;

        if (isPng && !hasPngSignature || isJpeg && !hasJpegSignature)
        {
            return "Файлдың мазмұны көрсетілген сурет түріне сәйкес емес.";
        }

        return null;
    }
}
