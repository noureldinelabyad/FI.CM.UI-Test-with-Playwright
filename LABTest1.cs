/////////
///  this Test file is just to test the connection and perfomance in the LAB 
////////////

namespace PlaywrightUiTest;


public class LABTest1 : TestSetups
{
    [SetUp]
    public async Task SetUp() => SlowMo = 3000;

    [Test]
    public async Task LabTest()
    {
        await this.Page.GotoAsync("https://de.wikipedia.org/wiki/Wikipedia:Hauptseite");

        await this.Page.WaitForURLAsync("https://de.wikipedia.org/wiki/Wikipedia:Hauptseite");

        await this.Page.GetByText("Diskussionsseite").First.ClickAsync();

        await this.Page.WaitForURLAsync("https://de.wikipedia.org/wiki/Benutzer_Diskussion:90.187.86.165");

        await this.Page.Locator("h1", new() { HasTextString = "Benutzer Diskussion" })
            .IsVisibleAsync();

    }

}


