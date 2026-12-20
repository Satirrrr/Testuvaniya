Feature: Restful-Booker CRUD operations
  As an API consumer
  I want to create, read, update and delete bookings
  So that I can manage hotel reservations through the Web API

  Background:
    Given the Restful-Booker API is available
    And I am authorized as admin

  Scenario: Create a new booking
    When I create a booking for "Ivan" "Petrenko" with total price 150
    Then the response status code should be 200
    And the response should contain a booking id
    And the created booking should have first name "Ivan" and last name "Petrenko"

  Scenario: Read an existing booking
    Given a booking exists for "Olena" "Kovalenko" with total price 200
    When I request the booking by its id
    Then the response status code should be 200
    And the returned booking should have first name "Olena" and last name "Kovalenko"
    And the returned booking should have total price 200

  Scenario: Get all booking ids
    When I request the list of all bookings
    Then the response status code should be 200
    And the list should not be empty

  Scenario: Update an existing booking
    Given a booking exists for "Taras" "Shevchenko" with total price 100
    When I update the booking to "Taras" "Bondarenko" with total price 300
    Then the response status code should be 200
    And the returned booking should have first name "Taras" and last name "Bondarenko"
    And the returned booking should have total price 300

  Scenario: Partially update an existing booking
    Given a booking exists for "Maria" "Lysenko" with total price 120
    When I partially update the booking first name to "Oksana"
    Then the response status code should be 200
    And the returned booking should have first name "Oksana" and last name "Lysenko"

  Scenario: Delete an existing booking
    Given a booking exists for "Andrii" "Melnyk" with total price 80
    When I delete the booking
    Then the response status code should be 201
    And requesting the booking again should return status code 404

  Scenario: Update a booking without authorization is forbidden
    Given a booking exists for "Yuliia" "Hrytsenko" with total price 90
    When I update the booking without a token
    Then the response status code should be 403
