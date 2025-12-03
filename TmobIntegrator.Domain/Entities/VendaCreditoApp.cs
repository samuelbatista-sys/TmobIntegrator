namespace TmobIntegrator.Domain.Entities;

public class VendaCreditoApp
{
    public string CardNumber { get; set; }
    public int Quantity { get; set; }
    public decimal Value { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Dealer { get; set; }
    public string Product { get; set; }
    public string PaymentType { get; set; }
}
