namespace PlaywrightUiTest;

using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class SmokeTest : TestSetups
{

    [SetUp]
    public async Task SetUp() => SlowMo = 3000;

    [Test]
    public async Task AdminPortal()
    {
        var page = Page;

        var url = Url;

        await page.GotoAsync(url + "certificates");

        await page.GetByRole(AriaRole.Heading, new() { NameString = "Zertifikate" })
            .ClickAsync();

        await page.GetByLabel("Domain\\Benutzernamen eingeben zum Suchen")
            .ClickAsync();

        await page.GetByRole(AriaRole.Link, new() { NameString = "ZERTIFIKATE NACH INSTITUT" })
            .ClickAsync();

        await page.GetByRole(AriaRole.Heading, new() { NameString = "Zertifikate nach Institut" })
            .ClickAsync();

        await page.GetByText("Hier können alle Benutzerzertifikate innerhalb eines Instituts an MobileIron ges")
            .ClickAsync();

        await page.GetByText("Derzeit geplante Sendevorgänge: 0")
            .ClickAsync();

        await page.Locator("sortalticon")
            .ClickAsync();

        await page.GetByRole(AriaRole.Columnheader, new() { NameString = "Institut" })
            .ClickAsync();

        await page.GetByRole(AriaRole.Cell, new() { NameString = "Aktion" })
            .ClickAsync();

        await page.GetByRole(AriaRole.Cell, new() { NameString = "Information" })
            .ClickAsync();

        await page.GetByPlaceholder("Suche nach Institut")
            .ClickAsync();

        await page.GetByRole(AriaRole.Button, new() { NameString = "" })
            .ClickAsync();

        await page.GetByRole(AriaRole.Button, new() { NameString = "" })
            .ClickAsync();

        await page.Locator("p-dropdown div:has-text(\"15\")")
            .ClickAsync();

        await page.GetByRole(AriaRole.Option, new() { NameString = "20" })
            .ClickAsync();

        await page.GetByRole(AriaRole.Link, new() { NameString = "AUSSCHLUSSLISTE" })
            .First
            .ClickAsync();

        await page.GetByRole(AriaRole.Heading, new() { NameString = "Ausschlussliste für Zertifikate" })
            .ClickAsync();

        await page.GetByText("Zertifikate in dieser Liste werden vom CM System ignoriert und nicht verteilt.")
            .ClickAsync();

        await page.GetByRole(AriaRole.Link, new() { NameString = "AUSSCHLUSSLISTE" })
            .Nth(1)
            .ClickAsync();

        await page.GetByRole(AriaRole.Heading, new() { NameString = "Ausschlussliste für Benutzer und Institute" })
            .ClickAsync();

        await page.GetByText("Mit dieser Funktion können Benutzer und Institute für einen definierten Zeitraum")
            .ClickAsync();

        await page.GetByRole(AriaRole.Button, new() { NameString = "Institut sperren" })
            .ClickAsync();

        await page.GetByRole(AriaRole.Heading, new() { NameString = "Institut zur Ausschlussliste hinzufügen" })
            .ClickAsync();

        await page.GetByText("Mit dieser Funktion werden alle Nutzer des Instituts auf die Ausschlussliste ges")
            .ClickAsync();

        await page.GetByLabel("Institut")
            .ClickAsync();

        await page.GetByRole(AriaRole.Button, new() { NameString = "Abbrechen" })
            .ClickAsync();

        await page.GetByRole(AriaRole.Button, new() { NameString = "Benutzer sperren" })
            .ClickAsync();

        await page.GetByRole(AriaRole.Heading, new() { NameString = "Benutzer zur Ausschlussliste hinzufügen" })
            .ClickAsync();

        await page.GetByText("Mit dieser Funktion wird ein Nutzer auf die Ausschlussliste gesetzt. Für diesen")
            .ClickAsync();

        await page.GetByRole(AriaRole.Dialog)
            .Locator("div:has-text(\"Mit dieser Funktion wird ein Nutzer auf die Ausschlussliste gesetzt. Für diesen \")")
            .ClickAsync();

        await page.GetByRole(AriaRole.Dialog)
            .Locator("div:has-text(\"Benutzer zur Ausschlussliste hinzufügen\")")
            .GetByRole(AriaRole.Button)
            .ClickAsync();

        await page.Locator("apl-features div:has-text(\"Ausschlussliste für Benutzer und InstituteInstitut sperrenBenutzer sperren Mit d\")")
            .ClickAsync();

        await page.GetByRole(AriaRole.Link, new() { NameString = "MANUELLE REVOZIERUNG" })
            .ClickAsync();

        await page.GetByRole(AriaRole.Heading, new() { NameString = "Manuelle Revozierungsaufträge" })
            .ClickAsync();

        await page.GetByText("Hier können Sie alle Revozierungsaufträge finden und wenn nötig die bevorstehend")
            .ClickAsync();

        await page.GetByRole(AriaRole.Columnheader, new() { NameString = "Beschreibung" })
            .ClickAsync();

        await page.Locator("apl-features div:has-text(\"Manuelle Revozierungsaufträge Hier können Sie alle Revozierungsaufträge finden u\")")
            .ClickAsync();

        await page.GetByRole(AriaRole.Link, new() { NameString = "TEMPLATES" })
            .ClickAsync();

        await page.GetByRole(AriaRole.Heading, new() { NameString = "Templates" })
            .ClickAsync();

        await page.Locator("tf-page div:has-text(\"CA KONFIGURATIONLÖSCHENHINZUFÜGEN\")")
            .Nth(2)
            .ClickAsync();

        await page.GetByRole(AriaRole.Link, new() { NameString = "BENUTZERZUORDNUNG" })
            .ClickAsync();

        await page.GetByRole(AriaRole.Heading, new() { NameString = "Benutzerzuordnung" })
            .ClickAsync();

        await page.Locator("tf-page-description:has-text(\"Hier können Zertifikate mit bestimmten Ausstelldatum einem anderen Benutzer zuge\") div")
            .ClickAsync();

        await page.Locator("apl-features div:has-text(\"BenutzerzuordnungLÖSCHENHINZUFÜGEN Hier können Zertifikate mit bestimmten Ausste\")")
            .ClickAsync();

        await page.GetByRole(AriaRole.Link, new() { NameString = "MOBILE DEVICE MANAGEMENT" })
            .ClickAsync();

        await page.Locator(".header-extensions-section")
            .ClickAsync();

        await page.GetByRole(AriaRole.Heading, new() { NameString = "Mobile Device Management" })
            .ClickAsync();

        await page.Locator("apl-features div:has-text(\"Mobile Device ManagementMobile-Iron Push KonfigurationenPUSH-KONFIGURATION ANPAS\")")
            .ClickAsync();

        await page.GetByRole(AriaRole.Cell, new() { NameString = "*" })
            .ClickAsync();

        await page.GetByRole(AriaRole.Link, new() { NameString = "FUNKTIONSVERWALTUNG" })
            .ClickAsync();

        await page.Locator("apl-features div:has-text(\"Funktionsverwaltung Hier können die Audit- und Exportfunktion auf Institutebene \")")
            .ClickAsync();

        await page.GetByText("DEAKTIVIEREN")
            .First
            .ClickAsync();

        await page.GetByRole(AriaRole.Heading, new() { NameString = "Bestätigung der Änderungen" })
            .ClickAsync();

        await page.GetByRole(AriaRole.Button, new() { NameString = "Abbrechen" })
            .ClickAsync();

        await page.GetByRole(AriaRole.Link, new() { NameString = "AUDIT STATUS ÄNDERN" })
            .ClickAsync();

        await page.Locator("apl-features div:has-text(\"Fehlerhafte Auditanfragen verwalten Hier können Auditanfragen mit dem Status 'Fe\")")
            .ClickAsync();

        await page.GetByRole(AriaRole.Heading, new() { NameString = "Fehlerhafte Auditanfragen verwalten" })
            .ClickAsync();

        await page.GetByText("Hier können Auditanfragen mit dem Status 'Fehler' verwaltet werden.")
            .ClickAsync();

        await page.GetByRole(AriaRole.Columnheader, new() { NameString = "Zertifikat von" })
            .ClickAsync();

        await page.GetByRole(AriaRole.Columnheader, new() { NameString = "Thumbprint" })
            .ClickAsync();

        await page.GetByRole(AriaRole.Columnheader, new() { NameString = "Angefragt an" })
            .ClickAsync();

        await page.GetByRole(AriaRole.Columnheader, new() { NameString = "Angefragt von" })
            .ClickAsync();

        await page.GetByRole(AriaRole.Link, new() { NameString = "EXPORT MANAGEMENT" })
            .ClickAsync();

        await page.Locator("apl-features div:has-text(\"Zertifikat-Exporte Verwalten Hier können Exporte manuell abgebrochen oder neu ge\")")
            .ClickAsync();

        await page.GetByRole(AriaRole.Link, new() { NameString = "REPORTING" })
            .ClickAsync();

        await page.Locator("apl-features div:has-text(\"ReportingZeitraum von Lebenszyklus Zertifikate Template Prozesse zur Zertifikats\")")
            .ClickAsync(); 

        await page.GetByText("ReportingZeitraum von Lebenszyklus Zertifikate Template Prozesse zur Zertifikats")
            .ClickAsync();

        await page.GetByText("Lebenszyklus Zertifikate Template Prozesse zur Zertifikatserstellung Davon revoz")
            .ClickAsync();

        await page.GetByRole(AriaRole.Link, new() { NameString = "WHITELIST" })
            .ClickAsync();

        await page.Locator("apl-features div:has-text(\"WhitelistEintrag zur Whitelist hinzufügen Auf dieser Seite können die Whitelist-\")")
            .ClickAsync();

        await page.Locator("tf-page-description:has-text(\"Auf dieser Seite können die Whitelist-Einträge zu Regionen und Instituten verwal\") div")
            .ClickAsync();

        await page.Locator("tf-page div:has-text(\"Whitelist\")")
            .Nth(2)
            .ClickAsync();

        await page.GetByRole(AriaRole.Button, new() { NameString = "Eintrag zur Whitelist hinzufügen" })
            .ClickAsync();

        await page.GetByRole(AriaRole.Heading, new() { NameString = "Institut / Region zur Whitelist hinzufügen" })
            .ClickAsync();

        await page.GetByText("Mit dieser Funktion werden alle Nutzer des Instituts/der Region auf die Whitelis")
            .ClickAsync();

        await page.Locator("#region div:has-text(\"empty\")")
            .Nth(1)
            .ClickAsync();

        await page.Locator("p-multiselect:has-text(\"empty\") svg")
            .ClickAsync();

        await page.GetByLabel("Institute")
            .ClickAsync();

        await page.GetByLabel("Beschreibung")
            .ClickAsync();

        await page.GetByRole(AriaRole.Button, new() { NameString = "Abbrechen" })
            .ClickAsync();

    }
}
