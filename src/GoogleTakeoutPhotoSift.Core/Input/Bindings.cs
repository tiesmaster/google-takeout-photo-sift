namespace Tiesmaster.GoogleTakeoutPhotoSift.Core.Input;

public enum Command
{
    Next,
    Previous,
    First,
    Last,
    NextAlbum,
    PreviousAlbum,
    AlbumEnd,
    LoosePhotos,
    WhatsAppPhotos,
    GroupWhatsApp,
    NewPerson,
    AssignCamera,
    UnassignCamera,
    GroupPeople,
    AlbumPicker,
    GoToNumber,
    RotateRight,
    RotateLeft,
    Rotate180,
    Delete,
    DeleteKeyHint,
    Undo,
    ToggleAlbumList,
    ToggleStrip,
    StripSize,
    ToggleFullScreen,
    ToggleTiming,
    Info,
    Reveal,
    OpenInApp,
    CopyPath,
    Help,
    Escape,
}

public enum Group
{
    Navigate,
    Albums,
    People,
    Edit,
    View,
    Other,
}

/// <summary>Whether holding the key down repeats the command.</summary>
public enum Repeat
{
    Allow,
    Ignore,
}

/// <param name="Keys">Each a key (<c>j</c>, <c>Shift+Right</c>) or a two-key sequence (<c>g a</c>).</param>
/// <param name="Short">A few words for the pending-key hint (<c>g …  a albums</c>); defaults to the description.</param>
public sealed record Binding(Command Command, IReadOnlyList<string> Keys, Group Group, string Description, Repeat Repeat,
    string? Short = null);

/// <summary>
/// Every keyboard shortcut, in one place. The help overlay and the README table are generated from it.
/// </summary>
public static class Bindings
{
    public static readonly IReadOnlyList<Binding> All =
    [
        new(Command.Next, ["Right", "j", "Space", "PageDown"], Group.Navigate, "Next photo", Repeat.Allow),
        new(Command.Previous, ["Left", "k", "Backspace", "PageUp"], Group.Navigate, "Previous photo", Repeat.Allow),
        new(Command.First, ["Home", "g g"], Group.Navigate, "First photo of the batch", Repeat.Ignore, "first"),
        new(Command.Last, ["End", "G"], Group.Navigate, "Last photo of the batch", Repeat.Ignore),
        new(Command.NextAlbum, ["Shift+Right", "J", "]"], Group.Albums,
            "First photo of the next album (the loose and WhatsApp photos count as the last albums)", Repeat.Allow),
        new(Command.PreviousAlbum, ["Shift+Left", "K", "["], Group.Albums,
            "First photo of the previous album", Repeat.Allow),
        new(Command.AlbumEnd, ["g e"], Group.Albums, "Last photo of this album", Repeat.Ignore, "album end"),
        new(Command.LoosePhotos, ["g l"], Group.Albums, "First loose photo (in no album)", Repeat.Ignore, "loose"),
        new(Command.WhatsAppPhotos, ["g w"], Group.Albums, "First WhatsApp photo (the loose ones, grouped last)", Repeat.Ignore, "whatsapp"),
        new(Command.GroupWhatsApp, ["W"], Group.Albums,
            "WhatsApp photos grouped last, or back between the loose photos by date", Repeat.Ignore),
        new(Command.NewPerson, ["n"], Group.People, "New name (Mario), and give it the camera of this photo", Repeat.Ignore),
        new(Command.AssignCamera, ["a"], Group.People, "Give the camera of this photo to a name, or to nobody", Repeat.Ignore),
        new(Command.UnassignCamera, ["D"], Group.People, "Take the camera of this photo away from its name", Repeat.Ignore),
        new(Command.GroupPeople, ["P"], Group.People,
            "Group the photos within each album by name (your own first), or back by date", Repeat.Ignore),
        new(Command.AlbumPicker, ["g a"], Group.Albums, "Album picker: type to filter, Up/Down, Enter to jump", Repeat.Ignore, "albums"),
        new(Command.GoToNumber, [":", "Ctrl+G"], Group.Navigate, "Go to photo number", Repeat.Ignore),
        new(Command.RotateRight, ["r"], Group.Edit, "Rotate right 90°", Repeat.Ignore),
        new(Command.RotateLeft, ["l"], Group.Edit, "Rotate left 90°", Repeat.Ignore),
        new(Command.Rotate180, ["R"], Group.Edit, "Rotate 180°", Repeat.Ignore),
        new(Command.Delete, ["d"], Group.Edit, "Delete the photo and all its copies (to batches\\deleted)", Repeat.Ignore),
        // The Delete key itself does nothing but explain, so the habit doesn't silently fail.
        new(Command.DeleteKeyHint, ["Delete", "Shift+Delete"], Group.Edit, "Shows that delete is d", Repeat.Ignore),
        new(Command.Undo, ["z", "Ctrl+Z"], Group.Edit, "Undo the last delete", Repeat.Ignore),
        new(Command.ToggleAlbumList, ["s"], Group.View, "Show or hide the album list", Repeat.Ignore),
        new(Command.ToggleStrip, ["t"], Group.View, "Show or hide the thumbnail strip", Repeat.Ignore),
        new(Command.StripSize, ["T"], Group.View, "More or fewer thumbnails: 5, 8 or 3 each side", Repeat.Ignore),
        new(Command.ToggleFullScreen, ["f", "F11", "Enter"], Group.View, "Full screen", Repeat.Ignore),
        new(Command.ToggleTiming, ["F12"], Group.View, "Timing overlay", Repeat.Ignore),
        new(Command.Info, ["i"], Group.View, "Info panel: dates, camera, copies, albums, sidecar", Repeat.Ignore),
        new(Command.Reveal, ["o"], Group.Other, "Show the file in Explorer", Repeat.Ignore),
        new(Command.OpenInApp, ["p"], Group.Other, "Open in its default app: plays a video", Repeat.Ignore),
        new(Command.CopyPath, ["y"], Group.Other, "Copy the file path", Repeat.Ignore),
        new(Command.Help, ["?"], Group.Other, "This help", Repeat.Ignore),
        new(Command.Escape, ["Escape"], Group.Other, "Close overlay, leave full screen, else quit (after pending writes)", Repeat.Ignore),
    ];

    /// <summary>The README's shortcut table (between its <c>&lt;!-- shortcuts --&gt;</c> markers).</summary>
    public static string MarkdownTable()
    {
        var lines = new List<string> { "| Group | Keys | Action | Held key repeats |", "| --- | --- | --- | --- |" };
        foreach (var group in Enum.GetValues<Group>())
        {
            var first = true;
            foreach (var binding in All.Where(b => b.Group == group))
            {
                var keys = string.Join(" ", binding.Keys.Select(k => $"`{Display(k).Replace("|", "\\|")}`"));
                lines.Add($"| {(first ? $"**{group}**" : "")} | {keys} | {binding.Description} | {(binding.Repeat == Repeat.Allow ? "yes" : "")} |");
                first = false;
            }
        }
        return string.Join("\n", lines);
    }

    /// <summary>How a key looks in the help and the README: <c>Shift+→</c>, <c>PgDn</c>, <c>g a</c>.</summary>
    public static string Display(string key) =>
        string.Join(" ", key.Split(' ').Select(chord => string.Join("+", chord.Split('+').Select(part => part switch
        {
            "Right" => "→",
            "Left" => "←",
            "Up" => "↑",
            "Down" => "↓",
            "PageDown" => "PgDn",
            "PageUp" => "PgUp",
            "Escape" => "Esc",
            _ => part,
        }))));
}
