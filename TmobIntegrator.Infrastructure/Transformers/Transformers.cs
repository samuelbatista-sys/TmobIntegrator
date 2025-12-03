using TmobIntegrator.Domain.Entities;
using TmobIntegrator.Domain.Interfaces;

namespace TmobIntegrator.Infrastructure.Transformers;

public class VendaCreditoAppTransformer :
    ITransformer<VendaCreditoAppRaw, VendaCreditoApp>
{
    public IEnumerable<VendaCreditoApp> Transform(IEnumerable<VendaCreditoAppRaw> data)
    {
        return data.Select(x => new VendaCreditoApp
        {
            CardNumber = x.NrCard,
            Quantity = x.QtFinancialEntry,
            Value = x.VlRecharge,
            CreatedAt = x.DtCreate,
            Dealer = x.NmDealer,
            Product = x.NmProduct,
            PaymentType = x.DsPaymentType
        });
    }
}
