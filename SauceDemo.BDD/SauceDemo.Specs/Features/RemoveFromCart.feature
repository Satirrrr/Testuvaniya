Feature: Removing products from the cart (problem_user)
  As the problem_user of https://www.saucedemo.com
  I want to remove products I have added to my cart
  So that only the products I really want stay in the order

  Background:
    Given the user opens the Sauce Demo login page
    And the user logs in as "problem_user" with password "secret_sauce"

  @remove @cart
  Scenario: Remove a product from the cart page
    Given the user adds "Sauce Labs Backpack" to the cart
    And the user opens the cart
    When the user removes "Sauce Labs Backpack" on the cart page
    Then the cart page should not contain "Sauce Labs Backpack"
    And the cart badge should not be displayed

  @remove @cart
  Scenario: Remove one of two products from the cart page
    Given the user adds "Sauce Labs Backpack" to the cart
    And the user adds "Sauce Labs Bike Light" to the cart
    And the user opens the cart
    When the user removes "Sauce Labs Backpack" on the cart page
    Then the cart page should not contain "Sauce Labs Backpack"
    And the cart page should contain "Sauce Labs Bike Light"
    And the cart badge should show 1

  @remove @inventory @known-defect
  Scenario Outline: Remove a product directly from the products page
    Given the user adds "<product>" to the cart
    When the user removes "<product>" on the products page
    Then the cart badge should not be displayed

    Examples:
      | product                 |
      | Sauce Labs Backpack     |
      | Sauce Labs Bike Light   |
      | Sauce Labs Bolt T-Shirt |
