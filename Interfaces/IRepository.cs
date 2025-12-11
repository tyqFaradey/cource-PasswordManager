namespace Interfaces;

public interface IRepository<T>
{
    int Add(T request);
    bool Update(T request);
    bool Delete(int id);
    T? Get(int id);
}