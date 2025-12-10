using Models;

namespace Interfaces;

public interface ICategoryRepository
{
    int Add(Category request);
    bool Update(Category request);
    bool Delete(int id);
    Category? Get(int id);
    List<Category> GetAll();
}