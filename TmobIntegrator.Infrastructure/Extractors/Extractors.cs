using Dapper;
using Npgsql;
using TmobIntegrator.Domain.Entities;
using TmobIntegrator.Domain.Interfaces;

namespace TmobIntegrator.Infrastructure.Extractors;

public class VendaCreditoAppExtractor : IExtractor<VendaCreditoAppRaw>
{
    private readonly string _connectionString;

    public VendaCreditoAppExtractor(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<IEnumerable<VendaCreditoAppRaw>> ExtractAsync()
    {
        const string query = @"
            SELECT
                nr_card AS NrCard,
                qt_financial_entry AS QtFinancialEntry,
                vl_recharge AS VlRecharge,
                dt_create AS DtCreate,
                nm_dealer AS NmDealer,
                nm_product AS NmProduct,
                ds_payment_type AS DsPaymentType
            FROM vendas_credito_app;";

        using var connection = new NpgsqlConnection(_connectionString);
        return await connection.QueryAsync<VendaCreditoAppRaw>(query);
    }
}
