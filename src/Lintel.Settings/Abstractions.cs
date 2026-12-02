using Microsoft.AspNetCore.DataProtection;

namespace Lintel.Settings;

/// <summary>
/// Read access to typed settings. Inject <c>ISettings&lt;MySettings&gt;</c> and read <see cref="Value"/>.
/// </summary>
/// <remarks>
/// A typed view over a settings file that the application can also change at runtime
/// (<see cref="ISettingsWriter{TSettings}"/>).
/// </remarks>
/// <typeparam name="TSettings">The settings type.</typeparam>
public interface ISettings<out TSettings> where TSettings : class, new()
{
    /// <summary>The current settings. With caching on, the same instance updated when the file changes.</summary>
    TSettings Value { get; }
}

/// <summary>
/// Write access to typed settings.
/// </summary>
/// <typeparam name="TSettings">The settings type.</typeparam>
public interface ISettingsWriter<TSettings> where TSettings : class, new()
{
    /// <summary>
    /// Applies <paramref name="changes"/> to the current settings and saves them.
    /// </summary>
    /// <param name="changes">The changes.</param>
    void Update(Action<TSettings> changes);
}

/// <summary>
/// Configures how a property is stored.
/// </summary>
[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public sealed class SettingAttribute : Attribute
{
    /// <summary>The name of the property in the file, instead of the property name.</summary>
    public string? Alias { get; set; }

    /// <summary>The value used when the property is missing in the file.</summary>
    public object? DefaultValue { get; set; }

    /// <summary>
    /// Encrypts the string property with AES using this passphrase (the Structr format, kept for existing files).
    /// The passphrase is part of the code; prefer <see cref="Protected"/> for new settings.
    /// </summary>
    public string? EncryptionPassphrase { get; set; }

    /// <summary>
    /// Encrypts the string property with ASP.NET Core Data Protection
    /// (<see cref="SettingsProviderOptions.DataProtector"/> must be set).
    /// </summary>
    public bool Protected { get; set; }
}

/// <summary>
/// Options of a <see cref="SettingsProvider{TSettings}"/>.
/// </summary>
public class SettingsProviderOptions
{
    /// <summary>
    /// <see langword="true"/> (default): settings are loaded once and the same instance is updated when the file changes.
    /// <see langword="false"/>: settings are loaded on every access.
    /// </summary>
    public bool Cache { get; set; } = true;

    /// <summary>The protector of <see cref="SettingAttribute.Protected"/> properties.</summary>
    /// <example><c>options.DataProtector = sp.GetRequiredService&lt;IDataProtectionProvider&gt;().CreateProtector("Settings");</c></example>
    public IDataProtector? DataProtector { get; set; }
}
