using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Lintel.EntityFrameworkCore;

/// <summary>
/// Calls <see cref="DbContextExtensions.Audit(DbContext, TimeProvider?, AuditSignProvider?)"/>
/// before every <c>SaveChanges</c> / <c>SaveChangesAsync</c>.
/// </summary>
/// <example>
/// <code>
/// services.AddDbContext&lt;AppDbContext&gt;((sp, options) =&gt; options
///     .UseSqlServer(connectionString)
///     .AddInterceptors(new AuditSaveChangesInterceptor(
///         TimeProvider.System,
///         () =&gt; sp.GetRequiredService&lt;IHttpContextAccessor&gt;().HttpContext?.User.Identity?.Name)));
/// </code>
/// </example>
public sealed class AuditSaveChangesInterceptor : SaveChangesInterceptor
{
    private readonly TimeProvider? _timeProvider;
    private readonly AuditSignProvider? _signProvider;

    /// <summary>
    /// Initializes the interceptor.
    /// </summary>
    /// <param name="timeProvider">
    /// The clock: timestamps are written in UTC. Without it, <see cref="DateTime.Now"/> (local time) is written, as in
    /// Structr; on PostgreSQL pass <see cref="TimeProvider.System"/>.
    /// </param>
    /// <param name="signProvider">Supplies the user name; <see langword="null"/> by default.</param>
    public AuditSaveChangesInterceptor(TimeProvider? timeProvider = null, AuditSignProvider? signProvider = null)
    {
        _timeProvider = timeProvider;
        _signProvider = signProvider;
    }

    /// <inheritdoc />
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        eventData.Context?.Audit(_timeProvider, _signProvider);
        return result;
    }

    /// <inheritdoc />
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        eventData.Context?.Audit(_timeProvider, _signProvider);
        return ValueTask.FromResult(result);
    }
}
