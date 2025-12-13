using Models;

namespace Interfaces;

public interface IEntryRepository : IRepository<Entry>
{
    List<Entry> GetAll(EntryFilter filter);
    List<string> GetEmails();
}