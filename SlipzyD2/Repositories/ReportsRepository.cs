
using Dapper;
using SlipzyD2.Data;
using SlipzyD2.Models;
using SlipzyD2.Repositories.Interfaces;

namespace SlipzyD2.Repositories
{
    public class ReportsRepository : IReportsRepository
    {
        private readonly IDbConnectionFactory _factory;

        public ReportsRepository(IDbConnectionFactory factory)
        {
            _factory = factory;
        }

        public async Task<ReportsData> GetReportDataAsync(
            string userId,
            DateTime? fromDate,
            DateTime? toDate)
        {
            const string sql = @"
                SELECT
                    COUNT(*) AS TotalPurchases,
                    COALESCE(SUM(p.TotalAmount), 0) AS TotalSpent,
                    COALESCE(AVG(p.TotalAmount), 0) AS AveragePurchase
                FROM dbo.Purchases p
                WHERE p.UserId = @UserId
                    AND (@FromDate IS NULL
                         OR p.PurchaseDate >= @FromDate)
                    AND (@ToDate IS NULL
                         OR p.PurchaseDate < DATEADD(DAY, 1, @ToDate));

                SELECT
                    c.CategoryName,
                    SUM(p.TotalAmount) AS Amount
                FROM dbo.Purchases p
                INNER JOIN dbo.Categories c
                    ON c.CategoryId = p.CategoryId
                WHERE p.UserId = @UserId
                    AND (@FromDate IS NULL
                         OR p.PurchaseDate >= @FromDate)
                    AND (@ToDate IS NULL
                         OR p.PurchaseDate < DATEADD(DAY, 1, @ToDate))
                GROUP BY c.CategoryName
                ORDER BY Amount DESC;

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
                    AND (@FromDate IS NULL
                         OR p.PurchaseDate >= @FromDate)
                    AND (@ToDate IS NULL
                         OR p.PurchaseDate < DATEADD(DAY, 1, @ToDate))
                ORDER BY p.PurchaseDate DESC;";

            using var connection = _factory.CreateConnection();

            using var multi =
                await connection.QueryMultipleAsync(
                    sql,
                    new
                    {
                        UserId = userId,
                        FromDate = fromDate,
                        ToDate = toDate
                    });

            var data =
                await multi.ReadSingleAsync<ReportsData>();

            data.CategoryTotals =
                (await multi.ReadAsync<ReportCategoryTotal>())
                .ToList();

            data.Purchases =
                (await multi.ReadAsync<ExpenseSummary>())
                .ToList();

            return data;
        }
    }
}
