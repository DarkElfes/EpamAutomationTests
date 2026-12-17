# CLAUDE.md

UI test framework for epam.com: C# / .NET 10, Selenium, xUnit, Serilog, Allure.
README.md has the full picture (structure, running, browsers, report) – read it when you need details.

## Commands (from repo root)

- Build: `dotnet build TestAutomationFramework.slnx`
- All tests: `dotnet test TestAutomationFramework.Tests --settings TestAutomationFramework.Tests/.runsettings`
- One test: add `--filter "FullyQualifiedName~<TestName>"`
- Other browser for one run: `$env:TAF_Browser = "edge"` (any setting: `TAF_` + path with `__`)
- `--settings` only forces the Allure reporter when another one (e.g. CI) is detected; locally Allure works without it.
- HTML report: `cd TestAutomationFramework.Tests/bin/Debug/net10.0`, then `npx allure generate allure-results`.

## Layer rules

- **Core** knows nothing about epam.com. **Application** = page objects only, no asserts. **Tests** = test classes + data, no locators, no Selenium calls.
- Pages use the protected methods of `BasePage` (`Click`, `Type`, `WaitUntil`, `WaitVisible`, …); they delegate to `WebDriverWrapper`, which waits, retries stale/intercepted and logs. A new kind of interaction goes into the wrapper + a one-line delegate in `BasePage`. `Driver` in a page is only for passing on to the next page or a component. Pages never hold `IWebElement`, never call `IWebDriver` directly. No `Thread.Sleep` – use `WaitUntil` / `TryWaitUntil`.
- No browser checks (`if Firefox`) anywhere: a browser difference is solved once in `WebDriverWrapper` for all browsers (see `Click`, `ScrollTo`). Browser-specific options live only in `WebDriverFactory`.
- Locators: `private static readonly By` fields in the page/component. When adding or changing one, update `TestAutomationFramework.Tests/Locators.md`.
- New page: `sealed class XPage(WebDriverWrapper driver) : BasePage(driver)`, implement `WaitUntilLoaded()`, navigation methods return `Loaded(new NextPage(Driver))`. Public actions get `[AllureStep("...")]` and return a page (fluent).
- Assertions only in tests, wrapped in `Check.That("description", () => Assert...)`.
- Test body is always `RunTest(caseName, () => { ... })` – that is what saves screenshot/HTML/URL on failure.
- Test data: `TestData/testdata.json` → model in `Application/Data/TestDataSet.cs` → `Tests/Data/TestDataSource.cs` as `TheoryData` of plain values (so xUnit lists each row).
- Config: new setting → property in `Core/Config/Settings.cs` (+ validation attributes) and value in `appsettings.json`. Settings are loaded once per run (static), never reloaded.

## Gotchas

- epam.com is behind Cloudflare: headless is blocked every time, Firefox often, Chrome after many runs; after a burst of runs the whole IP is blocked for an hour or more. The check can replace any page mid-test. On failure `BaseTest` logs "The page is a Cloudflare bot check" – then it is not a code bug: wait and rerun, don't "fix" the test.
- careers.epam.com rate-limits after a few runs in a row: "Rate limit exceeded" page, or a search with no results (no filters on the page). Check the screenshot in `Diagnostics/` before debugging; wait several minutes before rerunning.
- The site re-renders after load and can swallow clicks / clear inputs. Fix with a retry loop that checks the result (see `JobSearchPage.Search` / `SelectRemote`), not with longer timeouts.
- `xunit.runner.visualstudio` is pinned to 2.8.2 on purpose – 3.x breaks Allure.Xunit. Don't upgrade it.
- Logs, diagnostics, downloads, `allure-results` and `allure-report` go to `TestAutomationFramework.Tests/bin/Debug/net10.0/`. Allure results accumulate between runs.
- Shared build settings (TFM, nullable, SonarAnalyzer) are in `Directory.Build.props` – don't repeat them in csproj files. Don't add new Sonar warnings.
