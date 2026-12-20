Feature: JSONPlaceholder posts API
  As an API consumer
  I want to work with posts of a public test API (category: Test Data)
  So that I can verify the API behaves according to its specification

  Background:
    Given the JSONPlaceholder API is available

  Scenario: Get all posts
    When I request all posts
    Then the response status code should be 200
    And the response should contain 100 posts

  Scenario: Get a single post
    When I request the post with id 1
    Then the response status code should be 200
    And the post should have id 1 and user id 1
    And the post title should not be empty

  Scenario: Get a post that does not exist
    When I request the post with id 9999
    Then the response status code should be 404

  Scenario: Filter posts by user
    When I request posts of user 3
    Then the response status code should be 200
    And all returned posts should belong to user 3

  Scenario: Create a new post
    When I create a post with title "Lab 3" body "Web API testing" for user 1
    Then the response status code should be 201
    And the post should have id 101
    And the post title should be "Lab 3"

  Scenario: Update a post
    When I update post 1 with title "Updated title" body "Updated body" for user 1
    Then the response status code should be 200
    And the post title should be "Updated title"

  Scenario: Partially update a post
    When I patch post 1 with title "Patched title"
    Then the response status code should be 200
    And the post title should be "Patched title"

  Scenario: Delete a post
    When I delete the post with id 1
    Then the response status code should be 200
