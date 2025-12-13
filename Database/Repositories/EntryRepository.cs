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
        
        var entryDb = new Entry
        {
            Name = entity.Name,
            CategoryId = entity.CategoryId,
            AddingDate = DateOnly.FromDateTime(DateTime.Now),
            ModifyingDate = DateOnly.FromDateTime(DateTime.Now),

            Username = security.Encrypt(entity.Username, key),
            Password = security.Encrypt(entity.Password, key),
            Email = security.Encrypt(entity.Email, key),
            URL = entity.URL,
        };
        
        context.Entries.Add(entryDb);
        context.SaveChanges();
        return entryDb.Id;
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
        var key = session.CurrentKey;
        
        var query = context.Entries
            .Include(e => e.Category)
            .AsQueryable();
        
        if (filter.CategoryId.HasValue)
        {
            query = query.Where(e => e.CategoryId == filter.CategoryId.Value);
        }
        
        if (filter.AddingDate.HasValue)
        {
            var date = filter.AddingDate.Value;
            query = query.Where(e => e.AddingDate == date);
        }
        
        var encryptedList = query.ToList();
        var finalResult = new List<Entry>();
        
        var search = string.IsNullOrWhiteSpace(filter.Search) ? string.Empty : filter.Search.Trim().ToLower();
        
        foreach (var item in encryptedList)
        {
            try 
            {
                item.Username = security.Decrypt(item.Username, key);
                item.Email = security.Decrypt(item.Email, key);
            }
            catch
            {
                continue; 
            }
            
            if (string.IsNullOrEmpty(search))
            {
                finalResult.Add(item);
                continue;
            }
            
            var rawUrl = item.URL?.ToLower() ?? "";
            var cleanUrl = rawUrl
                .Replace("https://", "")
                .Replace("http://", "")
                .Replace("www.", ""); 

            var isMatch = false || (item.Name.Contains(search, StringComparison.CurrentCultureIgnoreCase) || 
                                    cleanUrl.Contains(search, StringComparison.CurrentCultureIgnoreCase) ||
                                    item.Username.Contains(search, StringComparison.CurrentCultureIgnoreCase) ||
                                    item.Email.Contains(search, StringComparison.CurrentCultureIgnoreCase));
            
            if (isMatch) finalResult.Add(item);
        }
        return finalResult;
    }
    
    public List<string> GetEmails()
    {
        return context.Entries
            .Select(e => e.Email)
            .Distinct()
            .ToList();
    }
}