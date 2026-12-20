# Lab 2 - Selenium + SpecFlow (variant 12)

Site: https://www.saucedemo.com/  |  User: `problem_user` (password `secret_sauce`)  |  Operation: REMOVE

Stack: C# / .NET 8, Selenium WebDriver 4, SpecFlow 3.9 + NUnit, Page Object pattern, BDD (Gherkin).

## Run
1. Open `SauceDemo.BDD.sln` in Visual Studio 2022 (workload ".NET desktop development").
2. Build the solution (Ctrl+Shift+B) - NuGet packages restore automatically.
3. Test > Test Explorer > Run All. Google Chrome must be installed.

Headless mode: set environment variable `HEADLESS=1`.

## Expected results
- `Remove a product from the cart page` and `Remove one of two products from the cart page` - **pass**
  (removing on the cart page works even for `problem_user`).
- `Remove a product directly from the products page` (3 examples, tag `@known-defect`) - **fail by design**:
  `problem_user` has a site defect, the "Remove" button on the Products page does not remove the product
  (the cart badge stays) or does not appear at all. The failing tests document this defect.
