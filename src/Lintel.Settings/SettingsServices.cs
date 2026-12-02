using Lintel.Settings.Providers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Lintel.Settings;

/// <summary>
/// The provider of <typeparamref name="TSettings"/>, registered by <c>AddJson</c>, <c>AddXml</c>, <c>AddInMemory</c> or <c>AddProvider</c>.
/// </summary>
/// <typeparam name="TSettings">The settings type.</typeparam>
/// <param name="provider">The settings provider.</param>
internal sealed class SettingsRegistration<TSettings>(SettingsProvider<TSettings> provider) where TSettings : class, new()
{
    public SettingsProvider<TSettings> Provider { get; } = provider ?? throw new ArgumentNullException(nameof(provider));
}

/// <summary>
/// Default <see cref="ISettings{TSettings}"/>.
/// </summary>
/// <typeparam name="TSettings">The settings type.</typeparam>
/// <param name="registration">The registered provider.</param>
internal sealed class SettingsAccessor<TSettings>(SettingsRegistration<TSettings> registration) : ISettings<TSettings>
    where TSettings : class, new()
{
    public TSettings Value => registration.Provider.GetSettings();
}

/// <summary>
/// Default <see cref="ISettingsWriter{TSettings}"/>.
/// </summary>
/// <typeparam name="TSettings">The settings type.</typeparam>
/// <param name="registration">The registered provider.</param>
internal sealed class SettingsWriter<TSettings>(SettingsRegistration<TSettings> registration) : ISettingsWriter<TSettings>
    where TSettings : class, new()
{
    public void Update(Action<TSettings> changes)
    {
        ArgumentNullException.ThrowIfNull(changes);

        var provider = registration.Provider;
        var settings = provider.GetSettings();
        changes(settings);
        provider.SetSettings(settings);
    }
}

/// <summary>
/// Registers settings types: <c>services.AddSettings().AddJson&lt;MySettings&gt;("settings.json")</c>.
/// </summary>
/// <param name="services">The service collection.</param>
public class SettingsServiceBuilder(IServiceCollection services)
{
    /// <summary>The service collection.</summary>
    public IServiceCollection Services { get; } = services ?? throw new ArgumentNullException(nameof(services));
}

/// <summary>
/// Registration of settings providers.
/// </summary>
public static class SettingsServiceBuilderExtensions
{
    /// <summary>Registers a provider instance for <typeparamref name="TSettings"/>.</summary>
    /// <typeparam name="TSettings">The settings type.</typeparam>
    /// <param name="builder">The builder.</param>
    /// <param name="provider">The provider.</param>
    /// <returns>The same builder.</returns>
    public static SettingsServiceBuilder AddProvider<TSettings>(this SettingsServiceBuilder builder, SettingsProvider<TSettings> provider)
        where TSettings : class, new()
    {
        ArgumentNullException.ThrowIfNull(provider);

        return builder.AddProvider(_ => provider);
    }

    /// <summary>Registers a provider factory for <typeparamref name="TSettings"/>; the first registration wins.</summary>
    /// <typeparam name="TSettings">The settings type.</typeparam>
    /// <param name="builder">The builder.</param>
    /// <param name="providerFactory">Creates the provider once.</param>
    /// <returns>The same builder.</returns>
    /// <exception cref="ArgumentNullException">If any argument is <see langword="null"/>.</exception>
    public static SettingsServiceBuilder AddProvider<TSettings>(this SettingsServiceBuilder builder,
        Func<IServiceProvider, SettingsProvider<TSettings>> providerFactory)
        where TSettings : class, new()
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(providerFactory);

        builder.Services.TryAddSingleton(serviceProvider => new SettingsRegistration<TSettings>(providerFactory(serviceProvider)));
        return builder;
    }

    /// <summary>Stores <typeparamref name="TSettings"/> in a JSON file.</summary>
    /// <typeparam name="TSettings">The settings type.</typeparam>
    /// <param name="builder">The builder.</param>
    /// <param name="path">The path of the file; it must exist.</param>
    /// <param name="configure">Configures the provider options.</param>
    /// <returns>The same builder.</returns>
    public static SettingsServiceBuilder AddJson<TSettings>(this SettingsServiceBuilder builder, string path,
        Action<SettingsProviderOptions>? configure = null)
        where TSettings : class, new()
        => builder.AddJson<TSettings>(path, (_, options) => configure?.Invoke(options));

    /// <summary>Stores <typeparamref name="TSettings"/> in a JSON file.</summary>
    /// <typeparam name="TSettings">The settings type.</typeparam>
    /// <param name="builder">The builder.</param>
    /// <param name="path">The path of the file; it must exist.</param>
    /// <param name="configure">Configures the provider options with access to services (for example the data protector).</param>
    /// <returns>The same builder.</returns>
    public static SettingsServiceBuilder AddJson<TSettings>(this SettingsServiceBuilder builder, string path,
        Action<IServiceProvider, SettingsProviderOptions>? configure)
        where TSettings : class, new()
        => builder.AddProvider(serviceProvider => new JsonSettingsProvider<TSettings>(path, Options(serviceProvider, configure)));

    /// <summary>Stores <typeparamref name="TSettings"/> in an XML file.</summary>
    /// <typeparam name="TSettings">The settings type.</typeparam>
    /// <param name="builder">The builder.</param>
    /// <param name="path">The path of the file; it must exist.</param>
    /// <param name="configure">Configures the provider options.</param>
    /// <returns>The same builder.</returns>
    public static SettingsServiceBuilder AddXml<TSettings>(this SettingsServiceBuilder builder, string path,
        Action<SettingsProviderOptions>? configure = null)
        where TSettings : class, new()
        => builder.AddXml<TSettings>(path, (_, options) => configure?.Invoke(options));

    /// <summary>Stores <typeparamref name="TSettings"/> in an XML file.</summary>
    /// <typeparam name="TSettings">The settings type.</typeparam>
    /// <param name="builder">The builder.</param>
    /// <param name="path">The path of the file; it must exist.</param>
    /// <param name="configure">Configures the provider options with access to services.</param>
    /// <returns>The same builder.</returns>
    public static SettingsServiceBuilder AddXml<TSettings>(this SettingsServiceBuilder builder, string path,
        Action<IServiceProvider, SettingsProviderOptions>? configure)
        where TSettings : class, new()
        => builder.AddProvider(serviceProvider => new XmlSettingsProvider<TSettings>(path, Options(serviceProvider, configure)));

    /// <summary>Keeps <typeparamref name="TSettings"/> in memory.</summary>
    /// <typeparam name="TSettings">The settings type.</typeparam>
    /// <param name="builder">The builder.</param>
    /// <param name="settings">The initial settings.</param>
    /// <param name="configure">Configures the provider options.</param>
    /// <returns>The same builder.</returns>
    public static SettingsServiceBuilder AddInMemory<TSettings>(this SettingsServiceBuilder builder, TSettings settings,
        Action<SettingsProviderOptions>? configure = null)
        where TSettings : class, new()
        => builder.AddInMemory(settings, (_, options) => configure?.Invoke(options));

    /// <summary>Keeps <typeparamref name="TSettings"/> in memory.</summary>
    /// <typeparam name="TSettings">The settings type.</typeparam>
    /// <param name="builder">The builder.</param>
    /// <param name="settings">The initial settings.</param>
    /// <param name="configure">Configures the provider options with access to services.</param>
    /// <returns>The same builder.</returns>
    public static SettingsServiceBuilder AddInMemory<TSettings>(this SettingsServiceBuilder builder, TSettings settings,
        Action<IServiceProvider, SettingsProviderOptions>? configure)
        where TSettings : class, new()
        => builder.AddProvider(serviceProvider => new InMemorySettingsProvider<TSettings>(settings, Options(serviceProvider, configure)));

    private static SettingsProviderOptions Options(IServiceProvider serviceProvider, Action<IServiceProvider, SettingsProviderOptions>? configure)
    {
        var options = new SettingsProviderOptions();
        configure?.Invoke(serviceProvider, options);
        return options;
    }
}

/// <summary>
/// Registration of settings services.
/// </summary>
public static class SettingsServiceCollectionExtensions
{
    /// <summary>
    /// Adds <see cref="ISettings{TSettings}"/> and <see cref="ISettingsWriter{TSettings}"/>; register settings types on the returned builder.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The builder.</returns>
    /// <exception cref="ArgumentNullException">If <paramref name="services"/> is <see langword="null"/>.</exception>
    public static SettingsServiceBuilder AddSettings(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.TryAddSingleton(typeof(ISettings<>), typeof(SettingsAccessor<>));
        services.TryAddSingleton(typeof(ISettingsWriter<>), typeof(SettingsWriter<>));
        return new SettingsServiceBuilder(services);
    }
}
