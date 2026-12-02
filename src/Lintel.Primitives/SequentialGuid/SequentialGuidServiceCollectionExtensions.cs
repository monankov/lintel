using Lintel.Primitives;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Registration of <see cref="ISequentialGuidProvider"/> in an <see cref="IServiceCollection"/>.
/// </summary>
public static class SequentialGuidServiceCollectionExtensions
{
    /// <summary>
    /// Adds a singleton <see cref="ISequentialGuidProvider"/> based on <see cref="Guid.NewGuid"/> and
    /// <see cref="TimeProvider.System"/>.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection.</returns>
    public static IServiceCollection AddSequentialGuidProvider(this IServiceCollection services)
        => AddSequentialGuidProvider(services, Guid.NewGuid, TimeProvider.System);

    /// <summary>
    /// Adds a singleton <see cref="ISequentialGuidProvider"/> with a custom random part and the system clock.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="initializer">Supplies the random part.</param>
    /// <returns>The same service collection.</returns>
    public static IServiceCollection AddSequentialGuidProvider(this IServiceCollection services,
        SequentialGuidInitializer initializer)
        => AddSequentialGuidProvider(services, initializer, TimeProvider.System);

    /// <summary>
    /// Adds a singleton <see cref="ISequentialGuidProvider"/> with a custom random part and clock.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="initializer">Supplies the random part.</param>
    /// <param name="timeProvider">The clock.</param>
    /// <returns>The same service collection.</returns>
    /// <exception cref="ArgumentNullException">If any argument is <see langword="null"/>.</exception>
    public static IServiceCollection AddSequentialGuidProvider(this IServiceCollection services,
        SequentialGuidInitializer initializer,
        TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(initializer);
        ArgumentNullException.ThrowIfNull(timeProvider);

        services.TryAddSingleton<ISequentialGuidProvider>(new SequentialGuidProvider(initializer, timeProvider));
        return services;
    }
}
