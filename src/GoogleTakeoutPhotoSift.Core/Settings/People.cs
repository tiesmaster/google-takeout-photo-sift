using System.Text.Json;
using System.Text.Json.Serialization;
using Tiesmaster.GoogleTakeoutPhotoSift.Core.Index;

namespace Tiesmaster.GoogleTakeoutPhotoSift.Core.Settings;

/// <summary>A name (Mario, Partner) with the camera models that are theirs.</summary>
public sealed class Person
{
    public required string Name { get; set; }

    /// <summary>Index into the app's palette; each name keeps its own.</summary>
    public int Color { get; set; }

    /// <summary>EXIF camera models, as <see cref="Cameras.Clean"/> gives them.</summary>
    public List<string> Cameras { get; set; } = [];
}

/// <summary>
/// Who took a photo, for every batch (<c>%LOCALAPPDATA%\GoogleTakeoutPhotoSift\people.json</c>). A photo is
/// someone's when its camera model is theirs; a photo whose camera is no one's but that came in through
/// partner sharing is <see cref="PartnerName"/>'s.
/// </summary>
public sealed class People
{
    public const string PartnerName = "Partner";

    /// <summary>How many distinct colours the app has; names past that share one.</summary>
    public const int PaletteSize = 10;

    [JsonPropertyName("people")]
    public List<Person> Persons { get; init; } = [];

    public static string DefaultPath => Path.Combine(SiftSettings.AppDataFolder, "people.json");

    /// <summary>The start: only <see cref="PartnerName"/>, without cameras (partner sharing still counts).</summary>
    public static People Default() => new() { Persons = [new Person { Name = PartnerName }] };

    public static People Load(string? path = null)
    {
        path ??= DefaultPath;
        try
        {
            return File.Exists(path)
                ? JsonSerializer.Deserialize<People>(File.ReadAllText(path), SiftSettings.Json) ?? Default()
                : Default();
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
        {
            return Default();
        }
    }

    /// <summary>Writes atomically (temp file, then replace), so a crash never leaves half a file.</summary>
    public void Save(string? path = null)
    {
        path ??= DefaultPath;
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var temp = path + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(this, SiftSettings.Json));
        File.Move(temp, path, overwrite: true);
    }

    public Person? Find(string name) =>
        Persons.FirstOrDefault(p => string.Equals(p.Name, name.Trim(), StringComparison.CurrentCultureIgnoreCase));

    /// <summary>The name, new with the first colour no one has yet; an existing one is returned as is.</summary>
    public Person Add(string name)
    {
        if (Find(name) is { } existing)
            return existing;
        var used = Persons.Select(p => p.Color).ToHashSet();
        var color = Enumerable.Range(0, PaletteSize).Where(c => !used.Contains(c))
            .DefaultIfEmpty(Persons.Count % PaletteSize).First();
        var person = new Person { Name = name.Trim(), Color = color };
        Persons.Add(person);
        return person;
    }

    /// <summary>Makes the camera model <paramref name="person"/>'s (taking it from anyone else), or no one's.</summary>
    public void Assign(string model, Person? person)
    {
        model = Cameras.Clean(model) ?? throw new ArgumentException("no camera model", nameof(model));
        foreach (var other in Persons)
            other.Cameras.RemoveAll(c => string.Equals(c, model, StringComparison.OrdinalIgnoreCase));
        person?.Cameras.Add(model);
    }

    public Person? OfCamera(string? model) =>
        Cameras.Clean(model) is { } clean
            ? Persons.FirstOrDefault(p => p.Cameras.Contains(clean, StringComparer.OrdinalIgnoreCase))
            : null;

    /// <summary>Whose photo it is: by its camera, else by partner sharing; null for your own.</summary>
    public Person? Of(Photo photo) =>
        OfCamera(photo.CameraModel) ?? (photo.FromPartnerSharing ? Find(PartnerName) : null);

    /// <summary>For grouping within an album: 0 for your own photos, then each name in list order.</summary>
    public int GroupOf(Photo photo) => Of(photo) is { } person ? Persons.IndexOf(person) + 1 : 0;
}
