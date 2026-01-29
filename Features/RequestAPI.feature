Feature: Get Object API

@tag1
  Scenario: Verify Apple MacBook Pro object details
    Given the GET API endpoint is configured
    When I send a GET request
    Then the response status code should be 200
    Then the response should contain "<Product Name>"
    Then the user get the List of Names
    Examples: 
     | Product Name      |
     | Apple MacBook Pro |
     | Asus              |
     | Apple AirPods     |


Scenario: Create a new object using POST API
  Given the POST API endpoint is configured
  And the request body is ready
  When I send a POST request
  Then the post response status code should be 200
  And the response should contain name "OnePlus"

Scenario: Update a Data using PUT API
Given the PUT API endpoint is configured
And the put request body is ready
When I send a PUT request
Then the put response status code should be 200
  And the putresponse should contain name "OnePlus 5G"

  Scenario: Delete a Data using Delete API
  Given the DELETE API endpoint is configured
  When I send a Delete request
  Then the delete response status code should be 200


  Scenario: Create, Get, Update and Delete Object

  Given the POST API endpoint for APIChaining is configured
  And the request body for APIChaining is ready
  When I send a POST request for API Chaining
  Then the post response status code for API chaining should be 200
  And I store the created object id
   When I send a GET request for APIChaining using stored id
   Then the response status  code for APIChaining should be 200
     When I send a PUT request using stored id
     Then the put response status code for APIChaining should be 200
      When I send a DELETE request using stored id
      Then the delete response status code for APIChaining should be 200


  Scenario: Get data using x-api-key authentication
    Given the authenticated GET API endpoint
    And the API key is set
    When I send the GET request
    Then the response status code for get data should be 200








   
