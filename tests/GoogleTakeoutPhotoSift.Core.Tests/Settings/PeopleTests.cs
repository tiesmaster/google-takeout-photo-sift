using Tiesmaster.GoogleTakeoutPhotoSift.Core.Index;
using Tiesmaster.GoogleTakeoutPhotoSift.Core.Settings;
using Tiesmaster.GoogleTakeoutPhotoSift.Core.Tests.Support;

namespace Tiesmaster.GoogleTakeoutPhotoSift.Core.Tests.Settings;

public sealed class PeopleTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory("photo-sift-people").FullName;

    public void Dispose() => Directory.Delete(_dir, recursive: true);

    [Fact]
    public void Starts_with_only_the_partner()
    {
        var people = People.Load(Path.Combine(_dir, "missing.json"));

        Assert.Equal([People.PartnerName], people.Persons.Select(p => p.Name));
        Assert.Empty(people.Persons[0].Cameras);
    }

    [Fact]
    public void New_names_get_a_colour_no_one_has()
    {
        var people = People.Default();
        people.Persons[0].Color = 1;

        var mario = people.Add("Mario");
        var anita = people.Add(" Anita ");

        Assert.Equal(0, mario.Color);
        Assert.Equal(2, anita.Color);
        Assert.Equal("Anita", anita.Name);
        Assert.Same(mario, people.Add("mario"));
    }

    [Fact]
    public void A_camera_belongs_to_one_name_and_can_move_or_go()
    {
        var people = People.Default();
        var mario = people.Add("Mario");
        var partner = people.Find(People.PartnerName)!;

        people.Assign("NIKON D3200", partner);
        people.Assign("nikon d3200 ", mario);
        Assert.Same(mario, people.OfCamera("NIKON D3200"));
        Assert.Empty(partner.Cameras);

        people.Assign("NIKON D3200", null);
        Assert.Null(people.OfCamera("NIKON D3200"));
    }

    [Fact]
    public void The_camera_decides_before_partner_sharing()
    {
        using var batch = new FakeBatch().Year("a.jpg").Year("b.jpg").Year("c.jpg");
        var index = BatchIndex.Load(batch.BatchPath);
        var (a, b, c) = (index.Photos[0], index.Photos[1], index.Photos[2]);
        a.CameraModel = "NIKON D3200";
        b.CameraModel = "GT-I9195";
        var people = People.Default();
        var mario = people.Add("Mario");
        people.Assign("NIKON D3200", mario);

        Assert.Same(mario, people.Of(a));
        Assert.Null(people.Of(b));
        Assert.Null(people.Of(c));
        Assert.Equal([2, 0, 0], index.Photos.Select(people.GroupOf));
    }

    [Fact]
    public void Saves_and_loads()
    {
        var path = Path.Combine(_dir, "people.json");
        var people = People.Default();
        people.Assign("GT-I9195", people.Persons[0]);
        people.Add("Mario").Cameras.Add("NIKON D3200");

        people.Save(path);
        var loaded = People.Load(path);

        Assert.Equal(["Partner", "Mario"], loaded.Persons.Select(p => p.Name));
        Assert.Equal(["GT-I9195"], loaded.Persons[0].Cameras);
        Assert.Equal(1, loaded.Persons[1].Color);
        Assert.Contains("\"people\"", File.ReadAllText(path));
    }
}
