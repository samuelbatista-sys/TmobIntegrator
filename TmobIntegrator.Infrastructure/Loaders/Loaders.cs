using Dapper;
using Npgsql;
using TmobIntegrator.Domain.Entities;
using TmobIntegrator.Domain.Interfaces;

namespace TmobIntegrator.Infrastructure.Loaders;

public class VendaCreditoAppLoader : ILoader<VendaCreditoApp>
{
    private readonly string _connectionString;

    public VendaCreditoAppLoader(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task LoadAsync(IEnumerable<VendaCreditoApp> data)
    {
        const string insertQuery = @"
            INSERT INTO commerce.vendas_credito
            (card_number, quantity, value, created_at, dealer, product, payment_type)
            VALUES (@CardNumber, @Quantity, @Value, @CreatedAt, @Dealer, @Product, @PaymentType);";

        using var connection = new NpgsqlConnection(_connectionString);

        await connection.ExecuteAsync(insertQuery, data);
    }
}
