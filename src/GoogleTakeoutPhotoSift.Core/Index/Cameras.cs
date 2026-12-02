namespace Tiesmaster.GoogleTakeoutPhotoSift.Core.Index;

/// <summary>Camera names as people say them, from the EXIF make and model.</summary>
public static class Cameras
{
    /// <summary>
    /// <c>Nikon D3200</c> from make <c>NIKON CORPORATION</c> and model <c>NIKON D3200</c>: the make's first
    /// word (an all-caps one in title case), then the model without that word repeated. Null without either.
    /// </summary>
    public static string? Name(string? make, string? model)
    {
        make = Clean(make);
        model = Clean(model);
        var brand = make?.Split(' ', StringSplitOptions.RemoveEmptyEntries)[0] is { } word ? Brand(word) : null;
        if (model is null)
            return brand;
        if (brand is null)
            return model;
        if (model.StartsWith(brand + " ", StringComparison.OrdinalIgnoreCase))
            model = model[(brand.Length + 1)..].TrimStart();
        return $"{brand} {model}";
    }

    /// <summary>The model as EXIF has it, trimmed; what names are assigned by. Null when empty.</summary>
    public static string? Clean(string? value) =>
        value?.Trim().TrimEnd('\0').Trim() is { Length: > 0 } clean ? clean : null;

    // SAMSUNG and samsung both become Samsung; short ones (LGE, HMD) and mixed case (Canon) stay.
    private static string Brand(string word)
    {
        if (word.Length > 3 && !word.Any(char.IsLower))
            return word[0] + word[1..].ToLowerInvariant();
        return char.IsLower(word[0]) ? char.ToUpperInvariant(word[0]) + word[1..] : word;
    }
}
