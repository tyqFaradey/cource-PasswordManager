using Microsoft.EntityFrameworkCore;

using Interfaces;
using Models;

namespace Database.Repositories;

public class CategoryRepository(MyDbContext context) : ICategoryRepository
{
    public int Add(Category category)
    {
        context.Categories.Add(category);
        context.SaveChanges();
        return category.Id;
    }
    
    public Category? Get(int id)
    {
        return context.Categories.FirstOrDefault(c => c.Id == id);
    }
    
    public bool Update(Category category)
    {
        if (!context.Categories.Any(e => e.Id == category.Id)) return false;
        
        return context.SaveChanges() > 0;
    }
    
    public bool Delete(int id)
    {
        var entity = context.Categories.Find(id);
        
        if (entity == null) return false;
        
        context.Categories.Remove(entity);
        return context.SaveChanges() > 0;
    }
    
    public List<Category> GetAll()
    {
        return context.Categories.ToList();
    }
}