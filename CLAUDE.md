# CLAUDE.md

UI test framework for epam.com: C# / .NET 10, Selenium, xUnit, Serilog, Allure.
README.md has the full picture (structure, running, browsers, report) – read it when you need details.

## Commands (from repo root)

- Build: `dotnet build TestAutomationFramework.slnx`
- All tests: `dotnet test TestAutomationFramework.Tests --settings TestAutomationFramework.Tests/.runsettings`
- One test: add `--filter "FullyQualifiedName~<TestName>"`
- Other browser for one run: `$env:TAF_Browser = "edge"` (any setting: `TAF_` + path with `__`)
- Without `--settings .runsettings` tests run but Allure writes nothing.

## Layer rules

- **Core** knows nothing about epam.com. **Application** = page objects only, no asserts. **Tests** = test classes + data, no locators, no Selenium calls.
- All browser work goes through `WebDriverWrapper` (it waits, retries stale/intercepted, logs). Pages never hold `IWebElement`, never call `IWebDriver` directly. No `Thread.Sleep` – use `WaitUntil` / `TryWaitUntil`.
- Locators: `private static readonly By` fields in the page/component. When adding or changing one, update `TestAutomationFramework.Tests/Locators.md`.
- New page: `sealed class XPage(WebDriverWrapper driver) : BasePage(driver)`, implement `WaitUntilLoaded()`, navigation methods return `Loaded(new NextPage(Driver))`. Public actions get `[AllureStep("...")]` and return a page (fluent).
- Assertions only in tests, wrapped in `Check.That("description", () => Assert...)`.
- Test body is always `RunTest(caseName, () => { ... })` – that is what saves screenshot/HTML/URL on failure.
- Test data: `TestData/testdata.json` → model in `Application/Data/TestDataSet.cs` → `Tests/Data/TestDataSource.cs` as `TheoryData` of plain values (so xUnit lists each row).
- Config: new setting → property in `Core/Config/Settings.cs` (+ validation attributes) and value in `appsettings.json`. Settings are loaded once per run (static), never reloaded.

## Gotchas

- epam.com is behind Cloudflare: Firefox and headless get "Verify you are human" every time; Chrome too after many runs. A timeout with that screen in the screenshot is not a code bug – use Chrome/Edge, wait and rerun.
- careers.epam.com rate-limits after a few runs in a row: "Rate limit exceeded" page, or a search with no results (no filters on the page). Check the screenshot in `Diagnostics/` before debugging; wait several minutes before rerunning.
- The site re-renders after load and can swallow clicks / clear inputs. Fix with a retry loop that checks the result (see `JobSearchPage.Search` / `SelectRemote`), not with longer timeouts.
- `xunit.runner.visualstudio` is pinned to 2.8.2 on purpose – 3.x breaks Allure.Xunit. Don't upgrade it.
- Logs, diagnostics, downloads go to `TestAutomationFramework.Tests/bin/Debug/net10.0/`; Allure results to `TestAutomationFramework.Tests/allure-results` (accumulate between runs).
- Shared build settings (TFM, nullable, SonarAnalyzer) are in `Directory.Build.props` – don't repeat them in csproj files. Don't add new Sonar warnings.
