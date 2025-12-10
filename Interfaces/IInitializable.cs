namespace Interfaces;

public interface IPreNavigateInitializable
{
    void Init(object parameter);
}

public interface IInitializable
{
    void Init<T>(Action<T> method);
}

public interface IInitializing
{
    void PerformInit<T>(IInitializable obj, Action<T> method);
}
