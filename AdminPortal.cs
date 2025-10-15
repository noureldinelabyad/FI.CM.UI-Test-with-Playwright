namespace PlaywrightUiTest;

using Microsoft.Playwright;

public class AdminPortal : TestSetups
{
    public IPage page;

    [SetUp]
    public async Task SetUp()
    {
        SlowMo = 3000;
        page = this.Page;
    }


    [Test]
    public async Task Certificates()
    {

        await Page.GotoAsync(Url);

        await this.page.WaitForLoadStateAsync();

        await page.GetByLabel("Domain\\Benutzernamen eingeben zum Suchen")
            .ClickAsync();

        await page.GetByLabel("Domain\\Benutzernamen eingeben zum Suchen")
            .FillAsync("V990DTVD\\S270730");

        await page.GetByRole(AriaRole.Button, new() { NameString = "SUCHEN" })
            .ClickAsync();

        await page.WaitForLoadStateAsync();

        ////////////////////////////////////////////////
        
        await page.Locator(".header-title-block").ClickAsync();

        await page.Locator("td:nth-child(11)").First.ClickAsync();

        await page.Locator(".content-container").ClickAsync();

        await page.GetByRole(AriaRole.Columnheader, new() { NameString = "AUSSTELLER" })
            .Nth(0)
            .ClickAsync();

        await page.GetByRole(AriaRole.Columnheader, new() { NameString = "STATUS" })
            .Nth(0)
            .ClickAsync();

        await page.GetByRole(AriaRole.Columnheader, new() { NameString = "GÜLTIG AB" })
            .Nth(0)
            .ClickAsync();

        await page.GetByRole(AriaRole.Columnheader, new() { NameString = "ABLAUFDATUM" })
            .Nth(0)
            .ClickAsync();

        await page.Locator(".type-column > .p-input-icon-left > .p-inputtext")
            .ClickAsync();

        await page.Locator(".type-column > .p-input-icon-left > .p-inputtext")
            .FillAsync("co");

        await page.Locator("td:nth-child(6)")
            .First
            .ClickAsync();

        await page.GetByRole(AriaRole.Button, new() { NameString = "dropdown trigger" })
            .ClickAsync();

        await page.GetByRole(AriaRole.Option, new() { NameString = "20" })
            .ClickAsync();

    }

    [Test]
    public async Task CertificatesDistribution()
    {
        await page.GotoAsync(Url);

        await page.WaitForURLAsync(Url);

        await page.GetByRole(AriaRole.Link, new() { NameString = "ZERTIFIKATE NACH INSTITUT" })
            .ClickAsync();

        await page.GetByRole(AriaRole.Heading, new() { NameString = "Zertifikate nach Institut" })
            .ClickAsync();

        await page.GetByText("Hier können alle Benutzerzertifikate innerhalb eines Instituts an MobileIron ges")
            .ClickAsync();

        await page.GetByText("Derzeit geplante Sendevorgänge: 0").ClickAsync();

        await page.GetByRole(AriaRole.Link, new() { NameString = "ZERTIFIKATE NACH NUTZER" })
            .ClickAsync();

        await page.GetByLabel("Domain\\Benutzernamen eingeben zum Suchen")
            .ClickAsync();

        await page.GetByLabel("Domain\\Benutzernamen eingeben zum Suchen")
            .FillAsync("V990DTVD\\S270730");

        await page.GetByRole(AriaRole.Button, new() { NameString = "SUCHEN" })
            .ClickAsync();

        await page.GetByRole(AriaRole.Link, new() { NameString = "ZERTIFIKATE NACH INSTITUT" })
            .ClickAsync();

        await page.Locator("button.p-splitbutton-menubutton.p-button-icon-only")
            .Nth(0)
            .ClickAsync();

        await page.Locator("a:has-text(\"Historienzertifikate übertragen\")")
            .ClickAsync();

        await page.GetByText("Hierdurch werden Zertifikats-Historien-Slots von MobileIron gepusht. Die erste K")
            .ClickAsync();

        await page.GetByText("Historienzertifikate übertragen für das Institut")
            .ClickAsync();

        await page.GetByRole(AriaRole.Button, new() { NameString = "Abbrechen" })
            .ClickAsync();

        await page.Locator("button.p-splitbutton-menubutton.p-button-icon-only")
            .Nth(0)
            .ClickAsync();

        await page.Locator("a:has-text(\"Einzelne Nutzer wählen\")")
            .ClickAsync();

        await page.GetByRole(AriaRole.Heading, new() { NameString = "Zertifikate ausgewählter Benutzer an MobileIron senden?" })
            .ClickAsync();

        await page.GetByLabel("Domäne\\Benutzername (Mehrere Nutzer möglich)")
            .ClickAsync();

        await page.GetByText("Nur Historienzertifikate senden")
            .ClickAsync();

        await page.GetByRole(AriaRole.Button, new() { NameString = "Abbrechen" })
            .ClickAsync();

    }

    [Test]
    public async Task LockedCertificates()
    {
        await page.GotoAsync(Url);

        await page.WaitForURLAsync(Url);

        await page.GetByRole(AriaRole.Link, new() { NameString = "AUSSCHLUSSLISTE" })
            .First
            .ClickAsync();

        await page.GetByRole(AriaRole.Heading, new() { NameString = "Ausschlussliste für Zertifikate" })
            .ClickAsync();

        var fingerPrintElement = page.GetByRole(AriaRole.Cell, new() { NameString = "4287CD54488E1630907597045ACAF5E6CB44BF73" });
        if (await fingerPrintElement.CountAsync() > 0)
        {
            await page.GetByRole(AriaRole.Cell, new() { NameString = "4287CD54488E1630907597045ACAF5E6CB44BF73" })
                .ClickAsync();

            await page.GetByRole(AriaRole.Checkbox)
                .Nth(3)
                .ClickAsync();

            await page.GetByRole(AriaRole.Button, new() { NameString = "LÖSCHEN" })
                .ClickAsync();

            await page.GetByText("Erfolg")
                .Nth(0)
                .ClickAsync();

            await page.GetByText("Die Löschung wurde erfolgreich ausgeführt")
                .ClickAsync();

        }

        await page.GetByRole(AriaRole.Button, new() { NameString = "HINZUFÜGEN" })
            .ClickAsync();

        await page.GetByRole(AriaRole.Heading, new() { NameString = "Fingerabdruck hinzufügen" })
            .ClickAsync();

        await page.GetByText("Geben Sie hier den Fingerabdruck eines Zertifikates ein, um es hinzuzufügen.")
            .ClickAsync();

        await page.GetByLabel("FINGERABDRUCK")
            .ClickAsync();

        await page.GetByLabel("FINGERABDRUCK")
            .FillAsync("4287CD54488E1630907597045ACAF5E6CB44BF73");

        await page.Locator("div[role=\"dialog\"]:has-text(\"Fingerabdruck hinzufügen Geben Sie hier den Fingerabdruck eines Zertifikates ein\")")
            .GetByRole(AriaRole.Button, new() { NameString = "HINZUFÜGEN" })
            .ClickAsync();

        await page.GetByText("Erfolg")
            .First
            .ClickAsync();

        await page.GetByRole(AriaRole.Cell, new() { NameString = "4287CD54488E1630907597045ACAF5E6CB44BF73" })
            .ClickAsync();

        await page.GetByRole(AriaRole.Checkbox)
            .Nth(3)
            .ClickAsync();

        await page.GetByRole(AriaRole.Button, new() { NameString = "LÖSCHEN" })
            .ClickAsync();

        await page.GetByText("Erfolg")
            .Nth(0)
            .ClickAsync();

        await page.GetByText("Die Löschung wurde erfolgreich ausgeführt")
            .ClickAsync();

    }

    private async Task RowClick(string rows)
    {
        var localDate = DateTime.Now.ToShortTimeString();

        var targetRows = page.Locator("tr", new() { HasTextString = rows });
        // see secletor of the element better than locator

        for (int i = 0; i < await targetRows.CountAsync(); i++)
        {
            var row = targetRows.Nth(0);
            var neuText = await row.InnerTextAsync();

            if (neuText.Contains("Neu") && neuText.Contains($"{localDate}"))
            {
                // await targetRows.First.ClickAsync();
                await row.ClickAsync(new LocatorClickOptions { Force = true });
                break; // Exit the loop after clicking the first matching row
            }
        }

    }

    [Test]
    public async Task ManualBlocking()
    {
        var localDate = DateTime.Today;

        await page.GotoAsync(Url + "manual-blocking");

        await page.WaitForURLAsync(Url + "manual-blocking");

        await page.GetByRole(AriaRole.Heading, new() { NameString = "Ausschlussliste für Benutzer und Institute" })
            .ClickAsync();

        await page.GetByText("Mit dieser Funktion können Benutzer und Institute für einen definierten Zeitraum")
            .ClickAsync();

        await page.GotoAsync(Url + "manual-blocking/11");

        await page.GetByRole(AriaRole.Button, new() { NameString = "ZURÜCK" })
            .ClickAsync();

        await page.GetByRole(AriaRole.Button, new() { NameString = "Benutzer sperren" })
            .ClickAsync();

        await page.GetByRole(AriaRole.Heading, new() { NameString = "Benutzer zur Ausschlussliste hinzufügen" })
            .ClickAsync();

        await page.GetByText("Mit dieser Funktion wird ein Nutzer auf die Ausschlussliste gesetzt. Für diesen")
            .ClickAsync();

        await page.GetByLabel("Domain\\Benutzernamen")
            .ClickAsync();

        await page.GetByLabel("Domain\\Benutzernamen")
            .FillAsync("V990DTVD\\S2707301");

        await page.Locator("span:has-text(\"Auf Ausschlussliste bis\") input[type=\"text\"]")
            .ClickAsync();

        await page.Locator("td:not(.p-datepicker-other-month) span")
            .Filter( new() { HasTextString = $"{localDate.AddDays(1).Day}" })
            .First
            .ClickAsync();

        await page.Locator("textarea")
            .ClickAsync();

        await page.Locator("textarea")
            .FillAsync("Test Automation");

        await page.GetByRole(AriaRole.Button, new() { NameString = "SPEICHERN" })
            .ClickAsync();

        await page.GetByText("Eintrag erfolgreich angelegt")
           .First
           .ClickAsync();

        await RowClick("V990DTVD\\S2707301");

        await page.GetByText("AUSSCHLUSSLISTEN-EINTRAG ABBRECHEN")
            .ClickAsync();

        await page.GetByText("Ausschlusslisten-Eintrag erfolgreich zurückgenommen")
            .ClickAsync();

        await page.GetByRole(AriaRole.Button, new() { NameString = "Institut sperren" })
            .ClickAsync();

        await page.GetByLabel("Institut")
            .ClickAsync();

        await page.GetByLabel("Institut")
            .FillAsync("D270");

        await page.Locator("span:has-text(\"Auf Ausschlussliste bis\") input[type=\"text\"]")
            .ClickAsync();

        await page.Locator("td:not(.p-datepicker-other-month) span")
            .Filter(new() { HasTextString = $"{localDate.AddDays(1).Day}" })
            .First
            .ClickAsync();

        await page.Locator("textarea")
            .ClickAsync();

        await page.Locator("textarea")
            .FillAsync("Test Automation");

        await page.GetByRole(AriaRole.Button, new() { NameString = "SPEICHERN" })
            .ClickAsync();

        await page.GetByText("Eintrag erfolgreich angelegt")
           .First
           .ClickAsync();

        await RowClick("D270");

        await page.GetByRole(AriaRole.Button, new() { NameString = "AUSSCHLUSSLISTEN-EINTRAG ABBRECHEN" })
            .ClickAsync();

        await page.GetByText("Ausschlusslisten-Eintrag erfolgreich zurückgenommen")
            .ClickAsync();

    }

    [Test]
    public async Task ManualRevocing()
    {
        await page.GotoAsync(Url);

        await page.WaitForURLAsync(Url);

        await page.GetByRole(AriaRole.Link, new() { NameString = "MANUELLE REVOZIERUNG" })
            .ClickAsync();

        await page.GetByText("Hier können Sie alle Revozierungsaufträge finden und wenn nötig die bevorstehend")
            .ClickAsync();

        await page.GetByRole(AriaRole.Columnheader, new() { NameString = "Beschreibung" })
            .Locator("path")
            .Nth(1)
            .ClickAsync();

        await page.GetByRole(AriaRole.Columnheader, new() { NameString = "Erstellt am" })
            .ClickAsync();

    }

   private async Task DeleteTemplate()
    {
        await page.GetByRole(AriaRole.Row, new() { NameString = "S/MIME Automation Test 123 " })
              .GetByRole(AriaRole.Checkbox)
              .Nth(1)
              .ClickAsync();

        await page.GetByRole(AriaRole.Button, new() { NameString = "LÖSCHEN" })
            .ClickAsync();

        await page.GetByText("Erfolg")
            .First
            .ClickAsync();

    }

    [Test]
    public async Task Templates()
    {
        await page.GotoAsync(Url);

        await page.WaitForURLAsync(Url);

        await page.GetByRole(AriaRole.Link, new() { NameString = "TEMPLATES" })
            .ClickAsync();

        await page.GetByRole(AriaRole.Heading, new() { NameString = "Templates" })
            .ClickAsync();

        await page.GetByRole(AriaRole.Button, new() { NameString = "CA KONFIGURATION" })
            .ClickAsync();

        await page.GetByRole(AriaRole.Dialog)
            .Locator("div:has-text(\"CA Konfiguration\")")
            .GetByRole(AriaRole.Button)
            .ClickAsync();

        await page.Locator("tf-page div:has-text(\"CA KONFIGURATIONLÖSCHENHINZUFÜGEN\")")
            .Nth(2)
            .ClickAsync();

        var template = Page.Locator("tr").Filter(new() { HasTextString = "Automation" });

        if (await template.CountAsync() > 0)
        {

            await DeleteTemplate();
        }

        await page.GetByRole(AriaRole.Button, new() { NameString = "HINZUFÜGEN" })
            .ClickAsync();

        await page.Locator("div[role=\"dialog\"]:has-text(\"Template Geben Sie bitte die Daten eines Templates ein. emptyZERTIFIKATSTYPTEMPL\")")
            .First
            .ClickAsync();

        await page.Locator("#type div:has-text(\"empty\")")
            .ClickAsync();

        await page.Locator("span:has-text(\"S/MIME\")")
            .ClickAsync();

        await page.GetByLabel("TEMPLATE NAME")
            .FillAsync("Automation");

        await page.GetByLabel("NAMENSQUELLE")
            .FillAsync("Test");

        await page.GetByLabel("TEMPLATE NUMMER")
            .FillAsync("123");

        await page.Locator("p-checkbox:has-text(\"AKTIV\") div")
            .Nth(2)
            .ClickAsync();

        await page.GetByRole(AriaRole.Button, new() { NameString = "SPEICHERN" })
            .ClickAsync();

        await page.GetByText("Erfolg")
            .First
            .ClickAsync();

        await DeleteTemplate();
    }

    private async Task DeleteUserMatching()
    {
        await this.page.Locator("tr", new() { HasTextString = "S270730" })
            .Locator("p-tablecheckbox")
            .First
            .ClickAsync();

        await page.GetByRole(AriaRole.Button, new() { NameString = "LÖSCHEN" })
            .ClickAsync();

        await page.GetByText("Erfolg").Nth(0).ClickAsync();

    }

    [Test]
    public async Task UserMatching()
    {
        await page.GotoAsync(Url);

        await page.WaitForURLAsync(Url);

        await page.GetByRole(AriaRole.Link, new() { NameString = "BENUTZERZUORDNUNG" })
            .ClickAsync();

        //await page.WaitForURLAsync(Url + "user-matchings");

        await page.GetByRole(AriaRole.Heading, new() { NameString = "Benutzerzuordnung" })
            .ClickAsync();

        await page.GetByText("Hier können Zertifikate mit bestimmten Ausstelldatum einem anderen Benutzer zuge")
            .IsVisibleAsync();

        await Task.Delay(5000);

        await page.WaitForLoadStateAsync();

        var user = page.GetByRole(AriaRole.Cell, new() { NameString = "S270730" });

        while (await user.CountAsync() > 0)
        {
          await DeleteUserMatching();
        }

        await page.GetByRole(AriaRole.Button, new() { NameString = "HINZUFÜGEN" })
            .ClickAsync();

        await page.GetByLabel("INTERNER NUTZER")
            .ClickAsync();

        await page.GetByLabel("INTERNER NUTZER")
            .FillAsync("S270730");

        await page.GetByLabel("INTERNER NUTZER")
            .PressAsync("Tab");

        await page.Locator("span:has-text(\"ZUSÄTZLICHER NUTZER\") input[type=\"text\"]")
            .FillAsync("Test");

        await page.Locator("#certificateTypes div:has-text(\"empty\")")
            .Nth(1)
            .ClickAsync();

        await page.Locator("p-dialog div:has-text(\"Alle\")")
            .Nth(3)
            .ClickAsync();

        await page.Locator("p-dialog:has-text(\"Benutzerzuordnung Geben Sie den Zeitpunkt und den internen Nutzer sowie, zusätzl\")")
            .GetByRole(AriaRole.Checkbox)
            .Nth(1)
            .ClickAsync();

        await page.Locator("p-multiselect:has-text(\"S/MIME, User, Code Signing\") div")
            .Nth(4)
            .ClickAsync();

        await page.GetByRole(AriaRole.Button, new() { NameString = "SPEICHERN" })
            .ClickAsync();

        //await page.GetByRole(AriaRole.Cell, new() { NameString = "S270730" })
        //    .ClickAsync();

        //await page.Locator(".content-container")
        //    .ClickAsync();

        //await page.WaitForURLAsync(Url + "certificates");

        //await page.GotoAsync(Url + "user-matchings");

        await page.WaitForLoadStateAsync();

       await DeleteUserMatching();

    }
}
