namespace TmobIntegrator.Domain.Interfaces;

public interface ILoader<T>
{
    Task LoadAsync(IEnumerable<T> data);
}
