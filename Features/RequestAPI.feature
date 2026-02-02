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
     | Google Pixel 6 Pro|
     | Apple AirPods     |
     | Apple iPad Air    |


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


Scenario:Verify the Unsupported HTTP method
Given the get endpoint is configured
When  i send the put request
Then the response status should be 405

Scenario: Verify API behavior with Invalid query parameter
Given the endpoint is configured
When I send that end point with invalid parameter "<Param>"
Then the Invalid query parameter of response status should be 404
Examples: 
| Param   |
| <param> |

Scenario: Verify API behaviour with invalid JSON format
Given the endpoint for invalid JSON format is configured
When I send a post request
Then the invalid JSON format of response should be 400


Scenario:Verify the API behaviour without API key for GET method
Given the endpoint for without apikey is configured
When i send a get request for without apikey is configured
Then the without apikey of response should be 403

   
