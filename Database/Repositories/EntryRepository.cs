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
        var key = session.CurrentKey;

        var existingEntry = context.Entries.FirstOrDefault(e => e.Id == entry.Id);
        if (existingEntry == null) return false;

        existingEntry.Name = entry.Name;
        existingEntry.CategoryId = entry.CategoryId;
        existingEntry.ModifyingDate = DateOnly.FromDateTime(DateTime.Now);
        
        existingEntry.Username = security.Encrypt(entry.Username, key);
        existingEntry.Password = security.Encrypt(entry.Password, key);
        existingEntry.Email = security.Encrypt(entry.Email, key);
        existingEntry.URL = entry.URL; 
        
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
            .AsNoTracking()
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
        
        List<Entry> result = query.AsEnumerable()
            .Select(entry => TryDecryptEntry(entry, key))
            .Where(entry => entry != null)
            .Where(entry => string.IsNullOrEmpty(filter.Email) 
                            || string.Equals(entry.Email, filter.Email, StringComparison.OrdinalIgnoreCase))
            .Where(entry => IsSearchMatch(entry, filter.Search))
            .ToList();
        
        return result;  
    }
    
    public List<string> GetEmails()
    {
        var key = session.CurrentKey;
        
        var encryptedEmails = context.Entries
            
            .Select(e => e.Email)
            .ToList();
        
        var plainEmails = encryptedEmails
            .Select(encEmail => 
            {
                try
                {
                    return security.Decrypt(encEmail, key);
                }
                catch
                {
                    return null;
                }
            })
            .Where(email => !string.IsNullOrWhiteSpace(email))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        return plainEmails;
    }
    
    private Entry? TryDecryptEntry(Entry entry, byte[] key)
    {
        try
        {
            entry.Username = security.Decrypt(entry.Username, key);
            entry.Password = security.Decrypt(entry.Password, key);
            entry.Email = security.Decrypt(entry.Email, key);
            return entry;
        }
        catch
        {
            return null;
        }
    }
    
    private bool IsSearchMatch(Entry entry, string? searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText)) return true;

        var search = searchText.Trim().ToLower();
        
        string cleanUrl = entry.URL?.ToLower()
            .Replace("https://", "")
            .Replace("http://", "")
            .Replace("www.", "") ?? "";

        return (entry.Name.ToLower().Contains(search)) || cleanUrl.Contains(search) ||
               (entry.Username.ToLower().Contains(search));
    }
    
    
}