namespace PlaywrightUiTest;

using Microsoft.Playwright;

public class MobileironPage : TestSetups
{
    private IPage page;

    [SetUp]
    public async Task SetUp() => SlowMo = 3000;

    [Test]
    public async Task Mobileiron_Konfiguration()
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
