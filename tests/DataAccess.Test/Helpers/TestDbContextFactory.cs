using System.Data.Common;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Test.Helpers;

public class TestDbContextFactory : IDisposable
{
    private DbConnection? _connection;

    public SqlContext CreateDbContext()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<SqlContext>()
            .UseSqlite(_connection)
            .Options;

        var dbContext = new SqlContext(options);

        dbContext.Database.EnsureDeleted();
        dbContext.Database.EnsureCreated();

        return dbContext;
    }

    public void Dispose()
    {
        _connection?.Dispose();
    }
}
