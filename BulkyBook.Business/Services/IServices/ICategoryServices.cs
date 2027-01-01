using System;
using BulkyBook.Models;

namespace BulkyBook.Business.Services.IServices;

public interface ICategoryServices
{
    Task<Category?> FindCategoryAsync(int id);
    Task<IEnumerable<Category>> GetAllCategoriesAsync(); 
    Task<Category> CreateCategoryAsync(Category category);
    Task<Category> UpdateCategoryAsync(Category category);
    Task<bool> DeleteCategoryAsync(int id);
    Task<bool> IsCategoryNameExistsAsync(string name, int? categoryId = null);
}
