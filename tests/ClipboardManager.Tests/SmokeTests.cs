using ClipboardManager.Services;

namespace ClipboardManager.Tests;

public class SmokeTests
{
    [Fact]
    public void New_vault_service_on_an_empty_folder_has_no_vault()
    {
        using var dir = new TempDir();
        var vault = new VaultService(dir.File("vault.dat"));

        Assert.False(vault.VaultExists);
        Assert.False(vault.IsUnlocked);
    }
}
