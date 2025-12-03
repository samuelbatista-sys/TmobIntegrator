namespace TmobIntegrator.Domain.Entities;

public class VendaCreditoAppRaw
{
    public string NrCard { get; set; }
    public int QtFinancialEntry { get; set; }
    public decimal VlRecharge { get; set; }
    public DateTime DtCreate { get; set; }
    public string NmDealer { get; set; }
    public string NmProduct { get; set; }
    public string DsPaymentType { get; set; }
}
