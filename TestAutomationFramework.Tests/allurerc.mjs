// Allure 3 report config (read by `npx allure generate`, not by the tests).
// Copied to the build output folder; run the command there. Results are in allure-results next to it (set in allureConfig.json);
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
