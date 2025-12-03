namespace TmobIntegrator.Domain.Interfaces;

public interface ITransformer<TInput, TOutput>
{
    IEnumerable<TOutput> Transform(IEnumerable<TInput> data);
}
