# Lintel.Settings

Typed settings stored in JSON or XML files. Unlike `IOptions<T>`, the application can also **change** the settings
at run time and save them back to the file. Properties can be encrypted.

Use it for settings that an administrator edits in the application (mail server, limits, texts). For settings that
only change with a deployment, the standard `IConfiguration` and `IOptions<T>` are enough.

## Install

```
dotnet add package Lintel.Settings
```

## Read and change settings

```csharp
using Lintel.Settings;

public sealed class SmtpSettings
{
    public string Host { get; set; } = "";

    [Setting(DefaultValue = 25)]
    public int Port { get; set; }

    [Setting(Alias = "user")]
    public string? UserName { get; set; }
}

builder.Services.AddSettings()
    .AddJson<SmtpSettings>(Path.Combine(builder.Environment.ContentRootPath, "App_Data", "smtp.json"));
```

```csharp
public sealed class MailService(ISettings<SmtpSettings> settings, ISettingsWriter<SmtpSettings> writer)
{
    public string Host => settings.Value.Host;                         // read

    public void ChangeHost(string host) => writer.Update(s => s.Host = host); // change and save
}
```

`AddXml<T>` stores the settings in XML, and `AddInMemory<T>` keeps them only in memory (for tests).
The file must exist: a missing file throws `FileNotFoundException`. A change is written to a temporary file first and
then moved over the original, so readers never see a half-written file.

## Options

| Option | Meaning |
|---|---|
| `[Setting(Alias = "...")]` | another name of the property in the file |
| `[Setting(DefaultValue = ...)]` | the value when the file has none |
| `[Setting(Protected = true)]` | the string is encrypted in the file with ASP.NET Core Data Protection; set `DataProtector` in the provider options |
| `[Setting(EncryptionPassphrase = "...")]` | the string is encrypted with a passphrase in the code (the Structr format, for existing files only) |

Settings are cached and read again when the file changes. Turn the cache off with
`AddJson<T>(path, o => o.Cache = false)`.

## Your own storage

To keep settings elsewhere (a key-value store, a database), derive from `SettingsProvider<T>` and register it with
`AddProvider(...)`. Serialize with `SerializerOptions`: it gives the JSON format of `AddJson<T>` with all the options above,
encryption included.

```csharp
public sealed class DatabaseSettingsProvider<T>(SettingsProviderOptions options, IDatabase database)
    : SettingsProvider<T>(options) where T : class, new()
{
    protected override T LoadSettings() => JsonSerializer.Deserialize<T>(database.Read(typeof(T).Name), SerializerOptions) ?? new T();

    protected override void UpdateSettings(T settings) => database.Write(typeof(T).Name, JsonSerializer.Serialize(settings, SerializerOptions));

    protected override void RememberStorageState() => _version = database.Version(typeof(T).Name);

    protected override bool IsSettingsModified() => database.Version(typeof(T).Name) != _version;

    private long _version;
}
```

## Lintel

[Lintel](https://github.com/monankov/lintel) is a set of small libraries for .NET 10 applications. See the other [`Lintel.*` packages](https://github.com/monankov/lintel#packages).
