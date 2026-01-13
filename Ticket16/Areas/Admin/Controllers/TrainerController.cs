using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Ticket16.Context;
using Ticket16.Helper;
using Ticket16.Models;
using Ticket16.ViewModel.Trainer;

namespace Ticket16.Areas.Admin.Controllers;
[Area("Admin")]
public class TrainerController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;
    private string _fullPath;

    public TrainerController(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
        _fullPath = Path.Combine(_env.WebRootPath, "images");
    }

    public async Task<IActionResult> Index()
    {
        var trainers = await _context.Trainers.Include(x => x.Category).Select(t => new TrainerGetVM()
        {
            Id =  t.Id,
            Name = t.Name,
            Description = t.Description,
            Image = t.Image,
            CategoryName =  t.Category.Name
        }).ToListAsync();
        return View(trainers);
    }


    public async Task<IActionResult> Create()
    {
        await _sendCategoriesWithViewBag();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(TrainerCreateVM vm)
    {
        await _sendCategoriesWithViewBag();
        
        if (!ModelState.IsValid)
            return View(vm);

        var isExistCategory = await _context.Categories.AnyAsync(c => c.Id == vm.CategoryId);
        if (!isExistCategory)
        {
            ModelState.AddModelError("CategoryId", "The category does not exist");
            return View(vm);
        }
        
        if (!vm.Image.CheckSize(2))
        {
            ModelState.AddModelError("Image", "The image size must be smaller than 2 MB");
            return View(vm);
        }

        if (!vm.Image.CheckType("image"))
        {
            ModelState.AddModelError("Image", "The image type must be image");
            return View(vm);
        }
        
        string uniqueFileName = await vm.Image.SaveFailAsync(_fullPath);
        
        
        Trainer trainer = new()
        {
            Name =  vm.Name,
            Description =  vm.Description,
            CategoryId = vm.CategoryId,
            Image = uniqueFileName
        };
        await _context.Trainers.AddAsync(trainer);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var trainer = await _context.Trainers.FindAsync(id);
        if (trainer == null)
            return NotFound();
        _context.Trainers.Remove(trainer);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Update(int id)
    {
        var trainer = await _context.Trainers.FindAsync(id);
        if(trainer == null)
            return NotFound();
        TrainerUpdateVM vm = new()
        {
            Name =  trainer.Name,
            Description = trainer.Description,
            CategoryId =  trainer.CategoryId,
        };
        await _sendCategoriesWithViewBag();
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Update(TrainerUpdateVM vm)
    {
        await _sendCategoriesWithViewBag();
        if(!ModelState.IsValid)
            return View(vm);

        var isExistCategory = await _context.Categories.AnyAsync(x => x.Id == vm.Id);
        if (!isExistCategory)
        {
            ModelState.AddModelError("CategoryId", "The category does not exist");
            return View(vm);
        }

        if (!vm.Image.CheckSize(2))
        {
            ModelState.AddModelError("Image", "Size must be smaller than 2 MB");
            return View(vm);
        }

        if (!vm.Image.CheckType("image"))
        {
            ModelState.AddModelError("Image", "The image type must be image");
            return View(vm);
        }
        
        var existTrainer = await _context.Trainers.FindAsync(vm.Id);
        if (existTrainer == null)
            return NotFound();
        
        existTrainer.Name = vm.Name;
        existTrainer.Description = vm.Description;
        existTrainer.CategoryId = vm.CategoryId;

        if (vm.Image is { })
        {
            string newImagePath = await vm.Image.SaveFailAsync(_fullPath);
            string oldImagePath = Path.Combine(_fullPath,existTrainer.Image);
            ExtensionMethods.DeleteFile(oldImagePath);
            existTrainer.Image = newImagePath;
        }
        
        _context.Trainers.Update(existTrainer);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    
    
    private async Task _sendCategoriesWithViewBag()
    {
        var categories = await _context.Categories.Select(c => new SelectListItem()
        {
            Value = c.Id.ToString(),
            Text = c.Name
        }).ToListAsync();

        ViewBag.Categories = categories;
    }
}