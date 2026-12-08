// Allure 3 report config: one self-contained HTML file, so it opens with a double click (no server needed)
export default {
  name: "EPAM website tests",
  output: "./bin/Debug/net10.0/allure-report",
  plugins: {
    awesome: {
      options: {
        singleFile: true,
      },
    },
  },
};
