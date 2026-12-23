
using Dapper;
using SlipzyD2.Data;
using SlipzyD2.Models;
using SlipzyD2.Repositories.Interfaces;

namespace SlipzyD2.Repositories
{
    public class WarrantiesRepository : IWarrantiesRepository
    {
        private readonly IDbConnectionFactory _factory;

        public WarrantiesRepository(IDbConnectionFactory factory)
        {
            _factory = factory;
        }

        public async Task<IEnumerable<WarrantyRecord>>
            GetWarrantyRecordsAsync(string userId)
        {
            const string sql = @"
                SELECT
                    p.PurchaseId,
                    p.StoreName,
                    p.PurchaseDate,
                    p.WarrantyStart,
                    p.WarrantyMonths,
                    p.WarrantyExpiry,
                    p.ReturnDeadline,
                    (
                        SELECT STRING_AGG(pi.ProductName, ', ')
                        FROM dbo.PurchaseItems pi
                        WHERE pi.PurchaseId = p.PurchaseId
                    ) AS ProductNames
                FROM dbo.Purchases p
                WHERE p.UserId = @UserId
                    AND (
                        p.WarrantyExpiry IS NOT NULL
                        OR p.ReturnDeadline IS NOT NULL
                    )
                ORDER BY
                    CASE
                        WHEN p.ReturnDeadline >= CAST(GETDATE() AS DATE)
                        THEN p.ReturnDeadline
                        ELSE p.WarrantyExpiry
                    END;";

            using var connection = _factory.CreateConnection();

            return await connection.QueryAsync<WarrantyRecord>(
                sql,
                new { UserId = userId });
        }
    }
}
