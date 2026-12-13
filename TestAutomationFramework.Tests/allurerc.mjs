// Allure 3 report config (read by `npx allure generate`, not by the tests).
// Results come from allure-results next to this file (set in allureConfig.json);
// the report is one self-contained HTML file, so it opens with a double click.
export default {
  name: "EPAM website tests",
  output: "./allure-report",
  plugins: {
    awesome: {
      options: {
        singleFile: true,
      },
    },
  },
};
