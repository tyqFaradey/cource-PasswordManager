using Models;

namespace Interfaces;

public interface IEntryRepository
{
    int Add(Entry request);
    bool Update(Entry request);
    bool Delete(int id);
    Entry? Get(int id);
    List<Entry> GetAll(EntryFilter filter);
}