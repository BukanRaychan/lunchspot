using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace LunchSpot.Infrastructure.Data;

public sealed class SqlitePragmaInterceptor(int busyTimeoutMs = 10_000) : DbConnectionInterceptor
{
  public override void ConnectionOpened(DbConnection connection, ConnectionEndEventData eventData)
  {
    ApplyPragmas(connection);
    base.ConnectionOpened(connection, eventData);
  }

  public override async Task ConnectionOpenedAsync(
    DbConnection connection,
    ConnectionEndEventData eventData,
    CancellationToken cancellationToken = default)
  {
    ApplyPragmas(connection);
    await base.ConnectionOpenedAsync(connection, eventData, cancellationToken);
  }

  private void ApplyPragmas(DbConnection connection)
  {
    using DbCommand command = connection.CreateCommand();

    command.CommandText =
      $"PRAGMA journal_mode=WAL; PRAGMA busy_timeout={busyTimeoutMs}; PRAGMA synchronous=NORMAL;";
    command.ExecuteNonQuery();
  }
}
