using Models;

namespace Interfaces;

public interface ICategoryRepository : IRepository<Category>
{
    List<Category> GetAll();
}