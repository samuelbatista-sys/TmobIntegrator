using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TmobIntegrator.Application.Services;
using TmobIntegrator.Domain.Entities;
using TmobIntegrator.Domain.Interfaces;
using TmobIntegrator.Infrastructure.Extractors;
using TmobIntegrator.Infrastructure.Transformers;
using TmobIntegrator.Infrastructure.Loaders;

Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        var conn = context.Configuration.GetConnectionString("Postgre");

        services.AddSingleton<IExtractor<VendaCreditoAppRaw>>(new VendaCreditoAppExtractor(conn));
        services.AddSingleton<ITransformer<VendaCreditoAppRaw, VendaCreditoApp>, VendaCreditoAppTransformer>();
        services.AddSingleton<ILoader<VendaCreditoApp>>(new VendaCreditoAppLoader(conn));

        services.AddSingleton<IEtlService, EtlService>();

        services.AddHostedService<Worker>();
    })
    .Build()
    .Run();
