

using Dapper;
using SlipzyD2.Data;
using SlipzyD2.Models;
using SlipzyD2.Repositories.Interfaces;

namespace SlipzyD2.Repositories
{
    public class ExpensesRepository : IExpensesRepository
    {
        private readonly IDbConnectionFactory _factory;

        public ExpensesRepository(IDbConnectionFactory factory)
        {
            _factory = factory;
        }

        public async Task<IEnumerable<ExpenseSummary>> GetExpensesAsync(
            string userId,
            DateTime? fromDate,
            DateTime? toDate)
        {
            const string sql = @"
                SELECT
                    p.PurchaseId,
                    p.StoreName,
                    c.CategoryName,
                    p.PurchaseDate,
                    p.TotalAmount,
                    (
                        SELECT STRING_AGG(pi.ProductName, ', ')
                        FROM dbo.PurchaseItems pi
                        WHERE pi.PurchaseId = p.PurchaseId
                    ) AS ProductNames
                FROM dbo.Purchases p
                INNER JOIN dbo.Categories c
                    ON c.CategoryId = p.CategoryId
                WHERE p.UserId = @UserId
                    AND (
                        @FromDate IS NULL
                        OR p.PurchaseDate >= @FromDate
                    )
                    AND (
                        @ToDate IS NULL
                        OR p.PurchaseDate < DATEADD(DAY, 1, @ToDate)
                    )
                ORDER BY p.PurchaseDate DESC, p.PurchaseId DESC;";

            using var connection = _factory.CreateConnection();

            var result =
                await connection.QueryAsync<ExpenseSummary>(
                    sql,
                    new
                    {
                        UserId = userId,
                        FromDate = fromDate,
                        ToDate = toDate
                    });

            return result;
        }
    }
}
