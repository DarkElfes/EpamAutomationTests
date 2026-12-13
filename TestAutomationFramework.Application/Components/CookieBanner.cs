namespace TestAutomationFramework.Application.Components;

/// <summary>The OneTrust cookie banner. epam.com and careers.epam.com use the same one.</summary>
public sealed class CookieBanner(WebDriverWrapper driver)
{
    private static readonly By AcceptButton = By.Id("onetrust-accept-btn-handler");

    /// <summary>For a page where the banner must appear (first visit). Fails if it never does.</summary>
    public void Accept() => driver.Click(AcceptButton);

    /// <summary>For a page where the banner may or may not appear. Moves on if there is none.</summary>
    public void AcceptIfShown() => driver.ClickIfShown(AcceptButton);
}
