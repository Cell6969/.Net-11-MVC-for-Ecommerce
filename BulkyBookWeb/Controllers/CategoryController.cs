using BulkyBook.Business.Services.IServices;
using BulkyBook.Models;
using Microsoft.AspNetCore.Mvc;

namespace BulkyBookWeb.Controllers
{
    public class CategoryController : Controller
    {

        private readonly ICategoryServices _categoryServices;

        // Set constructor
        public CategoryController(ICategoryServices categoryServices)
        {
            _categoryServices = categoryServices;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var categories = await _categoryServices.GetAllCategoriesAsync();
            return View("Index", categories);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Create")]
        public async Task<IActionResult> CreateSave(Category category)
        {

            if (!String.IsNullOrEmpty(category.Name) && (await _categoryServices.IsCategoryNameExistsAsync(category.Name)))
            {
                ModelState.AddModelError("", "Category Name already Exists");
            }

            if (ModelState.IsValid)
            {
                await _categoryServices.CreateCategoryAsync(category);
                TempData["success"] = "Successfully create category";
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Update(int? id)
        {

            if (id == null || id < 1)
            {
                return NotFound();
            }
            var category = await _categoryServices.FindCategoryAsync(id.Value);
            if (category == null)
            {
                return NotFound();
            }

            return View("Update", category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Update")]
        public async Task<IActionResult> UpdateSave(Category category)
        {
            if (!String.IsNullOrEmpty(category.Name) && (await _categoryServices.IsCategoryNameExistsAsync(category.Name, category.Id)))
            {
                ModelState.AddModelError("", "Category Name already Exists");
            }

            if (ModelState.IsValid)
            {
                await _categoryServices.UpdateCategoryAsync(category);
                TempData["success"] = "Successfully update category";
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> Delete(int id)
        {
            await _categoryServices.DeleteCategoryAsync(id);
            TempData["success"] = "Successfully delete category";
            return RedirectToAction("Index");
        }
    }
}
