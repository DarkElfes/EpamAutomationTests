# Locators

All locators live in the page objects of `TestAutomationFramework.Application` (`Pages/`, `Components/`).
Pages pass them to the interaction methods of `BasePage` (click, type, wait) and never hold `IWebElement` themselves.

## Career search (previous module, Tasks 1 & 2)

**Test case:** the user can search for a position based on criteria (`UserCanSearchPositionByCriteria`).

| # | Task step | Element on the site | Locator (type) | Where |
|---|-----------|---------------------|----------------|-------|
| 1 | Click "Accept all" in the cookie banner | "Accept All" button (same ID on epam.com and careers.epam.com) | **ID:** `onetrust-accept-btn-handler` | `Components/CookieBanner.cs` |
| 2 | Find the "Carriers" link and click it | "Careers" link in the top menu | **LinkText:** `Careers` | `HomePage.cs` |
| 3 | Click "Start your search here" | "Start your search here" button (CSS shows the text in uppercase) | **PartialLinkText:** `START YOUR SEARCH` | `CareersPage.cs` |
| 4 | Select a value in the "Location" field | Country dropdown (the first dropdown on the page) | **ClassName:** `dropdown__input` | `JobSearchPage.cs` |
| 5 | Select "All Locations" (test parameter) | "All available countries" option | **XPath with operator:** `//div[contains(@class,'dropdown__option') and normalize-space(.)='{location}']` | `JobSearchPage.cs` |
| 6 | Type a programming language in "Keywords" (test parameter) | "Search by Role or Keyword" input | **Name:** `search` | `JobSearchPage.cs` |
| 7 | Select the "Remote" option | Label of the "Remote" checkbox (clicked) | **XPath with axes:** `//input[@name='vacancy_type-Remote']/following-sibling::label` | `JobSearchPage.cs` |
| 8 | *(check)* | The "Remote" checkbox itself (is it selected?) | **Name:** `vacancy_type-Remote` | `JobSearchPage.cs` |
| 9 | Click "Search" | "SEARCH" button | **XPath (relative):** `//button[@name='submit_search_box_button']` | `JobSearchPage.cs` |
| 10 | Find the latest element and click "View and apply" | Title link of the last job card (opens the vacancy) | **CSS with pseudo-class:** `div[class^='List_list'] > div:last-child a[data-testid='job-card-link']` | `JobSearchPage.cs` |
| 11 | Check that the language is on the page | Vacancy page `careers.epam.com/en/vacancy/...` | **TagName:** `body` (its text must contain the language) | `VacancyPage.cs` |

### Required locator types

| Required type | Row(s) |
|---------------|--------|
| ID | 1 |
| Name | 6, 8 |
| ClassName | 4 |
| TagName | 11 |
| LinkText | 2 |
| PartialLinkText | 3 |
| CSS (with a pseudo-class) | 10 (`:last-child`, attribute selectors `^=`) |
| XPath (relative path) | 9 |
| XPath with an operator | 5 (`and`) |
| XPath with axes | 7 (`following-sibling::`) |

### Differences between the task text and the live site

| Task says | Live site (Dec 2026) | How the test handles it |
|-----------|----------------------|-------------------------|
| "Carriers" link | Link text is **Careers** | `By.LinkText("Careers")` |
| "Start your search here" | Rendered in uppercase by CSS. Selenium matches the rendered text | `By.PartialLinkText("START YOUR SEARCH")` |
| Search form on epam.com | The button opens **careers.epam.com/en/jobs**, a separate site with its own cookie banner | The banner is accepted again if it appears |
| "All Locations" | The option is named **All available countries** | Test data value |
| "View and apply" button | Cards have a title link (opens the vacancy) and an **Apply** button that needs a login | The last card's title link opens the vacancy page |
| Remote option | A filter checkbox. Results re-render after Search and can swallow an early click | The click is retried until the URL has `vacancy_type=remote` |

## Policy file download (Task 3)

| Element | Locator (type) | Where |
|---------|----------------|-------|
| Page footer (scrolled to with the mouse wheel, Actions API) | **TagName:** `footer` | `HomePage.cs` |
| Footer link by its text, e.g. "Code of Ethical Conduct (PDF)" (CSS uppercases it, so the DOM text is matched) | **XPath:** `//footer//a[normalize-space()='{text}']` | `HomePage.cs` |

## Insights carousel (Task 4)

| Element | Locator (type) | Where |
|---------|----------------|-------|
| "Insights" in the top menu | **XPath with operator:** `//a[contains(@class,'top-navigation__item-link') and normalize-space()='Insights']` | `HomePage.cs` |
| "Next" arrow of the hero carousel | **CSS:** `.slider-ui-23 .slider__right-arrow` | `InsightsPage.cs` |
| Title of the slide on screen (Owl Carousel marks it `active`) | **CSS:** `.slider-ui-23 .owl-item.active .text-ui-23` | `InsightsPage.cs` |
| "Read More" on the active slide | **CSS:** `.slider-ui-23 .owl-item.active a.slider-cta-link` | `InsightsPage.cs` |
| Article heading | **TagName:** `h1` (first non-empty one) | `ArticlePage.cs` |

## Page load checks

A page counts as open when its URL matches. Cloudflare shows its bot check at the same URL as the real page,
so the home page and the careers page also wait for a key element:

| Page | Check |
|------|-------|
| Home | URL starts with `BaseUrl` + top menu `.top-navigation__item-link` is visible |
| Careers | URL contains `/careers` + "Start your search" button is visible |
| Job search | URL contains `/jobs` |
| Vacancy | URL contains `/vacancy` |
| Insights | URL contains `/insights` |
| Article | URL no longer ends with `/insights` + the heading has text |
