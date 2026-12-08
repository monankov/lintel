using System.Text.Json;
using System.Text.Json.Nodes;
using Lintel.Settings.Providers;
using Lintel.Settings.Tests.TestUtils;
using Microsoft.AspNetCore.DataProtection;

namespace Lintel.Settings.Tests;

/// <summary>A provider of the application's own storage (a key-value store, a database) that keeps JSON text.</summary>
public sealed class StringSettingsProvider<TSettings>(SettingsProviderOptions options) : SettingsProvider<TSettings>(options)
    where TSettings : class, new()
{
    public string Json { get; set; } = "{}";

    protected override TSettings LoadSettings() => JsonSerializer.Deserialize<TSettings>(Json, SerializerOptions) ?? new TSettings();

    protected override void UpdateSettings(TSettings settings) => Json = JsonSerializer.Serialize(settings, SerializerOptions);

    protected override void RememberStorageState()
    {
    }

    protected override bool IsSettingsModified() => false;
}

public sealed class CustomSettingsProviderTests : IDisposable
{
    private readonly TempDirectory _temp = new();

    public void Dispose() => _temp.Dispose();

    [Fact]
    public void Custom_provider_reads_and_writes_the_format_of_JsonSettingsProvider()
    {
        var path = _temp.File("settings.json", "{}");
        new JsonSettingsProvider<TestSettings>(path, new SettingsProviderOptions())
            .SetSettings(new TestSettings { OwnerName = "owner", FileName = "file" });
        var provider = new StringSettingsProvider<TestSettings>(new SettingsProviderOptions { Cache = false })
        {
            Json = File.ReadAllText(path),
        };

        var settings = provider.GetSettings();
        provider.SetSettings(settings);

        settings.OwnerName.Should().Be("owner");
        provider.Json.Should().Contain("\"SomeOwnerNameAlias\": \"owner\"");
        provider.Json.Should().Be(File.ReadAllText(path));
    }

    [Fact]
    public void Custom_provider_encrypts_protected_properties()
    {
        var protector = new EphemeralDataProtectionProvider().CreateProtector("tests");
        var provider = new StringSettingsProvider<ProtectedSettings>(new SettingsProviderOptions { DataProtector = protector, Cache = false });

        provider.SetSettings(new ProtectedSettings { Password = "p@ss" });

        var stored = JsonNode.Parse(provider.Json)!["Password"]!.GetValue<string>();
        protector.Unprotect(stored).Should().Be("p@ss");
        provider.GetSettings().Password.Should().Be("p@ss");
    }
}
