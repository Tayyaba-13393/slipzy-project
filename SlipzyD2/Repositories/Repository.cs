using Dapper;
using SlipzyD2.Data;
using SlipzyD2.Repositories.Interfaces;
using System.Reflection;
using System.Text.RegularExpressions;

namespace SlipzyD2.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly IDbConnectionFactory _factory;
        private readonly string _tableName;
        private readonly string _keyColumn;

        public Repository(
            IDbConnectionFactory factory,
            string tableName,
            string keyColumn)
        {
            _factory = factory;
            _tableName = QuoteIdentifier(tableName);
            _keyColumn = QuoteIdentifier(keyColumn);
        }

        private static string QuoteIdentifier(string name)
        {
            var parts = name.Split('.');

            foreach (var part in parts)
            {
                if (!Regex.IsMatch(part, @"^[A-Za-z_][A-Za-z0-9_]*$"))
                {
                    throw new ArgumentException("Invalid SQL identifier.");
                }
            }

            return string.Join(".", parts.Select(x => $"[{x}]"));
        }

        private static bool IsSimpleType(Type type)
        {
            type = Nullable.GetUnderlyingType(type) ?? type;

            return type.IsPrimitive
                || type.IsEnum
                || type == typeof(string)
                || type == typeof(decimal)
                || type == typeof(DateTime)
                || type == typeof(Guid);
        }

        private static PropertyInfo[] GetColumns()
        {
            return typeof(T).GetProperties()
                .Where(p => p.CanRead && IsSimpleType(p.PropertyType))
                .ToArray();
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            string sql = $"SELECT * FROM {_tableName};";

            using var connection = _factory.CreateConnection();

            return await connection.QueryAsync<T>(sql);
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            string sql = $@"
                SELECT *
                FROM {_tableName}
                WHERE {_keyColumn} = @Id;";

            using var connection = _factory.CreateConnection();

            return await connection.QueryFirstOrDefaultAsync<T>(
                sql,
                new { Id = id });
        }

        public async Task<int> AddAsync(T entity)
        {
            var properties = GetColumns()
                .Where(p => p.Name != _keyColumn.Trim('[', ']'))
                .ToArray();

            var columns = string.Join(
                ", ",
                properties.Select(p => $"[{p.Name}]"));

            var parameters = string.Join(
                ", ",
                properties.Select(p => $"@{p.Name}"));

            string sql = $@"
                INSERT INTO {_tableName} ({columns})
                VALUES ({parameters});

                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using var connection = _factory.CreateConnection();

            return await connection.ExecuteScalarAsync<int>(sql, entity);
        }

        public async Task<bool> UpdateAsync(T entity)
        {
            var properties = GetColumns();

            var keyProperty = properties.FirstOrDefault(
                p => p.Name == _keyColumn.Trim('[', ']'));

            if (keyProperty == null)
            {
                throw new InvalidOperationException(
                    "Primary key property was not found.");
            }

            var updateProperties = properties
                .Where(p => p.Name != keyProperty.Name)
                .ToArray();

            string setClause = string.Join(
                ", ",
                updateProperties.Select(p => $"[{p.Name}] = @{p.Name}"));

            int id = Convert.ToInt32(keyProperty.GetValue(entity));

            var parameters = new DynamicParameters(entity);
            parameters.Add("Id", id);

            string sql = $@"
        UPDATE {_tableName}
        SET {setClause}
        WHERE {_keyColumn} = @Id;";

            using var connection = _factory.CreateConnection();

            return await connection.ExecuteAsync(sql, parameters) > 0;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            string sql = $@"
                DELETE FROM {_tableName}
                WHERE {_keyColumn} = @Id;";

            using var connection = _factory.CreateConnection();

            return await connection.ExecuteAsync(
                sql,
                new { Id = id }) > 0;
        }
    }
}