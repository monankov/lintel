using Lintel.Settings.Providers;
using Lintel.Settings.Tests.TestUtils;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.DependencyInjection;

namespace Lintel.Settings.Tests;

public sealed class SettingsServicesTests : IDisposable
{
    private readonly TempDirectory _temp = new();

    [Fact]
    public void AddJson_registers_settings_and_writer()
    {
        var path = _temp.File("settings.json", """{ "FileName": "readme.txt" }""");
        var services = new ServiceCollection();
        services.AddSettings().AddJson<TestSettings>(path);
        var provider = services.BuildServiceProvider();

        var settings = provider.GetRequiredService<ISettings<TestSettings>>();
        settings.Value.FileName.Should().Be("readme.txt");

        provider.GetRequiredService<ISettingsWriter<TestSettings>>().Update(s => s.FileName = "changed.txt");

        settings.Value.FileName.Should().Be("changed.txt");
        File.ReadAllText(path).Should().Contain("changed.txt");
    }

    [Fact]
    public void AddXml_registers_settings_and_writer()
    {
        var path = _temp.File("settings.xml", "<settings><FileName>readme.txt</FileName><Enabled>true</Enabled></settings>");
        var services = new ServiceCollection();
        services.AddSettings().AddXml<TestSettings>(path, options => options.Cache = false);
        var provider = services.BuildServiceProvider();

        var settings = provider.GetRequiredService<ISettings<TestSettings>>();
        settings.Value.Should().Match<TestSettings>(s => s.FileName == "readme.txt" && s.Enabled);

        provider.GetRequiredService<ISettingsWriter<TestSettings>>().Update(s => s.FileName = "changed.txt");

        settings.Value.FileName.Should().Be("changed.txt");
        System.Xml.Linq.XDocument.Load(path).Root!.Element("FileName")!.Value.Should().Be("changed.txt");
    }

    [Fact]
    public void AddJson_with_service_provider_can_set_data_protector()
    {
        var path = _temp.File("protected.json", "{}");
        var services = new ServiceCollection().AddDataProtection().Services;
        services.AddSettings().AddJson<ProtectedSettings>(path, (sp, options) =>
            options.DataProtector = sp.GetRequiredService<IDataProtectionProvider>().CreateProtector("settings"));
        var provider = services.BuildServiceProvider();

        provider.GetRequiredService<ISettingsWriter<ProtectedSettings>>().Update(s => s.Password = "p@ss");

        File.ReadAllText(path).Should().NotContain("p@ss");
        provider.GetRequiredService<ISettings<ProtectedSettings>>().Value.Password.Should().Be("p@ss");
    }

    [Fact]
    public void First_registration_of_a_settings_type_wins()
    {
        var services = new ServiceCollection();
        services.AddSettings()
            .AddInMemory(new TestSettings { FileName = "first" })
            .AddInMemory(new TestSettings { FileName = "second" });

        services.BuildServiceProvider().GetRequiredService<ISettings<TestSettings>>().Value.FileName.Should().Be("first");
    }

    [Fact]
    public void InMemory_provider_keeps_changes()
    {
        var services = new ServiceCollection();
        services.AddSettings().AddInMemory(new TestSettings { FileName = "a" });
        var provider = services.BuildServiceProvider();

        provider.GetRequiredService<ISettingsWriter<TestSettings>>().Update(s => s.SetNote("note"));

        provider.GetRequiredService<ISettings<TestSettings>>().Value.InternalNote.Should().Be("note");
    }

    [Fact]
    public void Custom_provider_is_supported()
    {
        var custom = new InMemorySettingsProvider<TestSettings>(new TestSettings { FileName = "custom" }, new SettingsProviderOptions());
        var services = new ServiceCollection();
        services.AddSettings().AddProvider(custom);

        services.BuildServiceProvider().GetRequiredService<ISettings<TestSettings>>().Value.FileName.Should().Be("custom");
    }

    [Fact]
    public void Arguments_are_validated()
    {
        var writer = new SettingsWriter<TestSettings>(new SettingsRegistration<TestSettings>(
            new InMemorySettingsProvider<TestSettings>(new TestSettings(), new SettingsProviderOptions())));

        var withoutChanges = () => writer.Update(null!);
        var withoutProvider = () => new SettingsRegistration<TestSettings>(null!);
        var withoutServices = () => ((IServiceCollection)null!).AddSettings();

        withoutChanges.Should().Throw<ArgumentNullException>();
        withoutProvider.Should().Throw<ArgumentNullException>();
        withoutServices.Should().Throw<ArgumentNullException>();
    }

    public void Dispose() => _temp.Dispose();
}
