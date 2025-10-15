namespace PlaywrightUiTest;

using Microsoft.Playwright;

public class PUSH_KONFIGURATION : TestSetups
{
    [SetUp]
    public async Task SetUp() => SlowMo = 3000;

    [Test]
    public async Task PUSH_KONFIGURATION_ANPASSEN()
    {
        var page = Page;

        var url = Url;

        await page.GotoAsync(url + "mobileiron");

        await page.GetByRole(AriaRole.Button, new() { NameString = "PUSH-KONFIGURATION ANPASSEN" })
            .ClickAsync();

        await page.GetByRole(AriaRole.Dialog)
            .Locator("div:has-text(\"Hier können die Push-Konfigurationsnamen eingestellt werden, die für den Push vo\")")
            .ClickAsync();

        await page.GetByLabel("Push-Konfigurationsnamen")
            .ClickAsync();

        await page.GetByLabel("Push-Konfigurationsnamen")
            .PressAsync("Control+a");

        await page.GetByLabel("Push-Konfigurationsnamen")
            .FillAsync("A,B,C");

        await page.GetByRole(AriaRole.Button, new() { NameString = "SPEICHERN" })
            .ClickAsync();

        await page.Locator("div[role=\"alert\"]:has-text(\"ErfolgKonfigurations-Namen erfolgreich eingestellt\")")
            .ClickAsync();

        await page.GetByText(new Regex("Die\\s+primäre\\s+Push-Konfiguration\\s+ist\\s+\"A\"\\s+Die\\s+Push-Konfigurationen\\s+für\\s+Historien-Ze"))
            .ClickAsync();

    }

    [Test]
    public async Task PUSH_KONFIGURATION_ANPASSEN_CLEANUP()
    {
        var page = Page;

        var url = Url;

        await page.GotoAsync(url + "mobileiron");

        await page.GetByRole(AriaRole.Button, new() { NameString = "PUSH-KONFIGURATION ANPASSEN" })
            .ClickAsync();

        await page.GetByLabel("Push-Konfigurationsnamen")
            .DblClickAsync();

        await page.GetByLabel("Push-Konfigurationsnamen")
            .PressAsync("Control+a");

        await page.GetByLabel("Push-Konfigurationsnamen")
            .FillAsync("CertPushMDM,CertPushMDM-H1,CertPushMDM-H2");

        await page.GetByRole(AriaRole.Button, new() { NameString = "SPEICHERN" })
            .ClickAsync();

        await page.Locator("div[role=\"alert\"]:has-text(\"ErfolgKonfigurations-Namen erfolgreich eingestellt\")")
            .ClickAsync();

        await page.GetByText(new Regex("Die\\s+primäre\\s+Push-Konfiguration\\s+ist\\s+\"CertPushMDM\"\\s+Die\\s+Push-Konfigurationen\\s+für\\s+Historien-Ze"))
            .ClickAsync();
    }
}
