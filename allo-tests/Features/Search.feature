Feature: Product search on allo.ua

  Background:
    Given I am on the allo.ua home page

  Scenario: Search button shows results
    When I search for "iphone"
    And I wait for the search results page
    Then at least one product is displayed
    And the first product title contains "iPhone"

  Scenario: Search with Enter key
    When I enter "ноутбук" in the search field
    And I submit search with Enter key
    And I wait for the search results page
    Then at least one product is displayed

  Scenario: Search with no results
    When I search for "xyznonexistentquery12345"
    And I wait for the search results page
    Then no products are displayed
    And the empty results message is shown
    And the page title contains "xyznonexistentquery12345"

  Scenario: Clear search field
    When I enter "samsung" in the search field
    Then the search field contains "samsung"
    When I clear the search field
    Then the search field is empty
