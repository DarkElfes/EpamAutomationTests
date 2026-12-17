# Test Automation Framework – epam.com

UI tests for [epam.com](https://www.epam.com/) on C#, Selenium WebDriver, xUnit, Serilog and Allure.

## Tests

All tests are in `TestAutomationFramework.Tests/Tests/EpamSiteTests.cs`. Each one runs once per row of test data.

| Test | What it checks |
|------|----------------|
| `UserCanSearchPositionByCriteria` | Careers → job search by location and language → "Remote" filter → the last vacancy mentions the language |
| `PolicyFileCanBeDownloaded` | Footer → a policy PDF is downloaded to the downloads folder |
| `ArticleTitleMatchesCarouselTitle` | Insights → move the carousel forward N slides → "Read More" → the article title contains the slide title |

Test data: `TestAutomationFramework.Tests/TestData/testdata.json`. Locators: [Locators.md](TestAutomationFramework.Tests/Locators.md).

## Structure

| Project | Layer | Contents |
|---------|-------|----------|
| `TestAutomationFramework.Core` | Core | `Config/` – settings from `appsettings.json` and `TAF_*` environment variables, checked once at start.<br>`Driver/` – `WebDriverFactory` (the only browser-specific code) and `WebDriverWrapper` (click, type, wait, scroll; every action waits and is logged).<br>`Logging/` – Serilog setup.<br>`Pages/BasePage` – base of every page object: click, type, scroll, read and explicit waits (all logged, done by `WebDriverWrapper`).<br>`Testing/BaseTest` (browser per test, screenshot + HTML + URL on failure, Allure attachments).<br>`Validation/Check` – assertions as Allure steps, logged.<br>`Data/TestDataReader`, `Utils/` (downloads, diagnostics). |
| `TestAutomationFramework.Application` | Business | Page objects for epam.com (`Pages/`, `Components/`) and the test data model (`Data/`). No asserts. |
| `TestAutomationFramework.Tests` | Tests | The test class, test data source, `appsettings.json`, test data JSON, Allure config. |

## Requirements

- .NET 10 SDK
- Chrome, Edge or Firefox. The matching driver is downloaded by Selenium Manager automatically.
- Node.js (only to build the HTML report)

## Run tests

From the repository root:

```bash
dotnet test TestAutomationFramework.Tests --settings TestAutomationFramework.Tests/.runsettings
```

`.runsettings` forces the Allure reporter, in case another one (e.g. a CI one) is detected. Locally Allure turns on by itself,
so `dotnet test TestAutomationFramework.Tests` is enough.

Run one test:

```bash
dotnet test TestAutomationFramework.Tests --settings TestAutomationFramework.Tests/.runsettings --filter "FullyQualifiedName~PolicyFileCanBeDownloaded"
```

## Choose the browser

The browser is a profile name from `Browsers` in `TestAutomationFramework.Tests/appsettings.json`:
`chrome`, `chrome-headless`, `edge`, `firefox`, `firefox-headless`.

1. In the config file: `"Browser": "edge"`.
2. Or for one run, with an environment variable (it overrides the file):

   ```powershell
   # PowerShell
   $env:TAF_Browser = "edge"; dotnet test TestAutomationFramework.Tests --settings TestAutomationFramework.Tests/.runsettings
   ```

   ```bash
   # bash
   TAF_Browser=edge dotnet test TestAutomationFramework.Tests --settings TestAutomationFramework.Tests/.runsettings
   ```

Any setting can be overridden the same way: `TAF_` + the path with `__` between sections,
e.g. `TAF_Timeouts__DefaultSeconds=30`. A wrong value stops the run at the first test with a list of all problems.

## Allure report

Test results are written to `allure-results` in the build output folder (set in `allureConfig.json`), next to `Logs` and `Downloads`.
The HTML report is a separate step. Build it from the same folder (`allurerc.mjs` is copied there):

```bash
cd TestAutomationFramework.Tests/bin/Debug/net10.0
npx allure generate allure-results
```

The report is `allure-report/index.html` in that folder – one self-contained file, opens with a double click.
Each test shows its steps, checks and log; a failed test also has a screenshot, the page HTML and the URL.

Results add up between runs. To report only the next run, delete them first:

```bash
rm -rf allure-results      # bash
Remove-Item -Recurse -Force allure-results   # PowerShell
```

## Logs and diagnostics

In `TestAutomationFramework.Tests/bin/Debug/net10.0/`:

| Folder | Contents |
|--------|----------|
| `Logs/` | `log-<date>_<time>.txt` – one file per run: test start/end, every action, check results |
| `Diagnostics/` | `<test>_<data>_<browser>.png / .html / .url.txt` – saved when a test fails |
| `Downloads/` | Files downloaded by the tests |

## Known issues

epam.com is behind Cloudflare bot protection. Sometimes it shows "Verify you are human" instead of the page,
and the test fails with a timeout. The screenshot in the report shows this check.

- **Firefox** is blocked more often than Chrome. The check can also replace a page in the middle of a test
  (e.g. the article page), so the test fails on a text check. The log then says
  "The page is a Cloudflare bot check", and the screenshot shows it.
- **Headless** runs are blocked as well.
- Many runs in a row can trigger the check in Chrome too. Wait a few minutes and run again.
- careers.epam.com also has a rate limit. After several runs in a row it shows "Rate limit exceeded"
  instead of the vacancy, or the search finds no positions (and the page has no filters). Wait a few minutes and run again.
