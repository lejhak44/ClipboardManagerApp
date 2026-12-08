using System.Text.Json;
using ClipboardManager.Models;

namespace ClipboardManager.Tests;

public class PresetGroupTests
{
    private static readonly PresetGroup Work = new() { Name = "Work" };
    private static readonly PresetGroup Bank = new() { Name = "banking" };

    private static VaultData Data() => new()
    {
        Groups = { Work, Bank },
        Presets =
        {
            new Preset { Name = "A", GroupId = Work.Id },
            new Preset { Name = "B", GroupId = Bank.Id },
            new Preset { Name = "C" },
        },
    };

    [Fact]
    public void Deleting_a_group_keeps_every_preset_and_ungroups_only_its_own()
    {
        var data = Data();

        data.DeleteGroup(Work.Id);

        Assert.Equal(new[] { "banking" }, data.Groups.Select(g => g.Name));
        Assert.Equal(new Guid?[] { null, Bank.Id, null }, data.Presets.Select(p => p.GroupId));
    }

    [Fact]
    public void A_name_is_taken_ignoring_case_and_surrounding_spaces()
    {
        Assert.True(Data().IsGroupNameTaken(" work "));
        Assert.False(Data().IsGroupNameTaken("School"));
    }

    [Fact]
    public void A_group_can_keep_its_own_name_when_renamed()
    {
        Assert.False(Data().IsGroupNameTaken("WORK", exceptId: Work.Id));
        Assert.True(Data().IsGroupNameTaken("Banking", exceptId: Work.Id));
    }

    [Fact]
    public void Groups_are_sorted_by_name_ignoring_case()
    {
        Assert.Equal(new[] { "banking", "Work" }, Data().GroupsByName().Select(g => g.Name));
    }

    [Fact]
    public void Data_saved_without_groups_loads_with_ungrouped_presets()
    {
        var data = JsonSerializer.Deserialize<VaultData>("""{ "Presets": [ { "Name": "Old" } ] }""")!;

        Assert.Empty(data.Groups);
        Assert.Null(Assert.Single(data.Presets).GroupId);
    }
}
