namespace TmobIntegrator.Domain.Interfaces;

public interface IExtractor<T>
{
    Task<IEnumerable<T>> ExtractAsync();
}
