using System.Collections.ObjectModel;
using Interfaces;
using Microsoft.EntityFrameworkCore;
using Models;
using Services;

namespace Database.Repositories;

public class EntryRepository(MyDbContext context, SessionContext session, SecurityService security) : IEntryRepository
{
    public int Add(Entry entity)
    {
        var key = session.CurrentKey;
        context.Entries.Add(entity);
        context.SaveChanges();
        return entity.Id;
    }
    
    public Entry? Get(int id)
    {
        return context.Entries
            .Include(e => e.Category) 
            .FirstOrDefault(e => e.Id == id);
    }
    
    public bool Update(Entry entry)
    {
        if (!context.Entries.Any(e => e.Id == entry.Id)) return false;
        
        return context.SaveChanges() > 0;
    }
    
    public bool Delete(int id)
    {
        var entity = context.Entries.Find(id);
        
        if (entity == null) return false;
        
        context.Entries.Remove(entity);
        return context.SaveChanges() > 0;
    }
    
    public List<Entry> GetAll(EntryFilter filter)
    {
        var query = context.Entries
            .Include(e => e.Category)
            .AsQueryable();
        
        if (!string.IsNullOrEmpty(filter.Email))
        {
            query = query.Where(e => e.Email == filter.Email);
        }
        
        if (filter.CategoryId.HasValue)
        {
            query = query.Where(e => e.CategoryId == filter.CategoryId.Value);
        }
        
        if (filter.AddingDate.HasValue)
        {
            var date = filter.AddingDate.Value;
            query = query.Where(e => e.AddingDate == date);
        }
        
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.ToLower();
            
            query = query.Where(e => 
                e.Name.ToLower().Contains(search) || 
                e.Username.ToLower().Contains(search)
            );
        }
        
        return query.ToList();
    }
    
    public List<string> GetEmails()
    {
        return context.Entries
            .Select(e => e.Email)
            .Distinct()
            .ToList();
    }
}