using TmobIntegrator.Domain.Entities;
using TmobIntegrator.Domain.Interfaces;

namespace TmobIntegrator.Application.Services;

public class EtlService : IEtlService
{
    private readonly IExtractor<VendaCreditoAppRaw> _extractor;
    private readonly ITransformer<VendaCreditoAppRaw, VendaCreditoApp> _transformer;
    private readonly ILoader<VendaCreditoApp> _loader;

    public EtlService(
        IExtractor<VendaCreditoAppRaw> extractor,
        ITransformer<VendaCreditoAppRaw, VendaCreditoApp> transformer,
        ILoader<VendaCreditoApp> loader)
    {
        _extractor = extractor;
        _transformer = transformer;
        _loader = loader;
    }

    public async Task RunAsync()
    {
        var extracted = await _extractor.ExtractAsync();

        var transformed = _transformer.Transform(extracted);

        await _loader.LoadAsync(transformed);
    }
}
