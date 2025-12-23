using Database;
using Interfaces;
using Microsoft.EntityFrameworkCore;
using Models;

namespace Database;

public class DataBaseInitializeService(MyDbContext dbContext)
{
    public void Initialize()
    {
        dbContext.Database.Migrate();
        
        if (dbContext.Categories.Any()) return;
        
        dbContext.Categories.Add(new Category { Name = "Без категории" });
        dbContext.SaveChanges();
    }
}