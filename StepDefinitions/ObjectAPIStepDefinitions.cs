using API.Requests;
using API.Responses;
using API.Utilities;
using Microsoft.Testing.Platform.Extensions.Messages;
using Newtonsoft.Json;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using Reqnroll;
using Reqnroll.Formatters.PayloadProcessing.Cucumber;
using RestSharp;
using System;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace API.StepDefinitions
{
    [Binding]
    public class ObjectAPIStepDefinitions(ScenarioContext scenarioContext)
    {
        //for rebase
        //feature branch
        public string getEndPoint;
        public string postEndpoint;
        public string putEndpoint;
        public string deleteEndpoint;

        public HttpResponseMessage response;
        public HttpResponseMessage postResponse;
        public HttpResponseMessage putResponse;
        public HttpResponseMessage deleteResponse;
        public HttpResponseMessage negativeResponse;

        public RestRequest request;

        public RestResponse getRestResponse;
        public RestResponse postRestResponse;
        public RestResponse putRestResponse;
        public RestResponse deleteRestResponse; 

        public string json;
        //private string objectId;

        HttpClient client = new HttpClient();

        RestClient restClient = new RestClient();

        [Given("the GET API endpoint is configured")]
        public void GivenTheGETAPIEndpointIsConfigured()
        {
            getEndPoint = AppSettings.config.GetObjectsApi;
        }


        [When("I send a GET request")]
        public async Task WhenISendAGETRequest()
        {
            var request = new RestRequest(getEndPoint,Method.Get);
            getRestResponse = await restClient.GetAsync(request);
        }

        [Then("the response status code should be {int}")]
        public void ThenTheResponseStatusCodeShouldBe(int p0)
        {
            Assert.That((int)getRestResponse.StatusCode, Is.EqualTo(p0));

        }

        [Then("the response should contain {string}")]
        public async Task ThenTheResponseShouldContain(string productName)
        {
            var objects = JsonConvert.DeserializeObject<List<ObjectResponse>>(getRestResponse.Content);

            var nameExist = objects.Any(obj => obj.name == productName);
            Assert.That(nameExist, Is.True,$"Expected product '{productName}' was not found in the response");



        }

        [Then("the user get the List of Names")]
        public async Task ThenTheUserGetTheListOfNames()
        {
            var objects = JsonConvert.DeserializeObject<List<ObjectResponse>>(getRestResponse.Content);

            foreach (var obj in objects)
            {
                TestContext.WriteLine("The Names are:"+obj.name);

            }


        }

        // For Post API

        [Given("the POST API endpoint is configured")]
        public void GivenThePOSTAPIEndpointIsConfigured()
        {
            postEndpoint = AppSettings.config.PostObjectsApi;

        }



        [Given("the request body is ready")]
        public void GivenTheRequestBodyIsReady()
        {
            var requestBody = new ObjectRequestBody
            {
                name = "OnePlus",
                Data = new Requests.ObjectData(
                    2020,
                    15000,
                    "Intel Core i10",
                    "2 TB"
                    )


            };
            json = JsonConvert.SerializeObject(requestBody);

        }



        [When("I send a POST request")]
        public async Task WhenISendAPOSTRequest()
        {
            var request = new RestRequest(postEndpoint, Method.Post);
            request.AddHeader("Content-Type", "application/json");
            request.AddStringBody(json,DataFormat.Json);
            postRestResponse = await restClient.PostAsync(request);
            var objects = JsonConvert.DeserializeObject<ObjectRequestBody>(postRestResponse.Content);
            TestContext.WriteLine("Name: " + objects.name);
            TestContext.WriteLine("Year: " + objects.Data.year);
            TestContext.WriteLine("Price: " + objects.Data.price);
            TestContext.WriteLine("CPU: " + objects.Data.cpuModel);
            TestContext.WriteLine("Disk: " + objects.Data.hardDiskSize);
        }


        [Then("the post response status code should be {int}")]
        public void ThenThePostResponseStatusCodeShouldBe(int postStatus)
        {
            Assert.That((int)postRestResponse.StatusCode, Is.EqualTo(postStatus));
        }


        [Then("the response should contain name {string}")]
        public async Task ThenTheResponseShouldContainName(string onePlus)
        {
            var objects = JsonConvert.DeserializeObject<ObjectRequestBody>(postRestResponse.Content);
            Assert.That(objects.name, Is.EqualTo(onePlus));
        }


        //PUT API

        [Given("the PUT API endpoint is configured")]
        public void GivenThePUTAPIEndpointIsConfigured()
        {
            putEndpoint = AppSettings.config.PutObjectsApi;

        }


        [Given("the put request body is ready")]
        public void GivenThePutRequestBodyIsReady()
        {
            ObjectRequestBody putRequestBody = new ObjectRequestBody
            {
                name = "OnePlus 5G",
                Data = new Requests.ObjectData
                (
                    2020,
                    15000,
                    "Intel Core i11",
                    "5 TB"

                )


            };
            json = JsonConvert.SerializeObject(putRequestBody);

        }


        [When("I send a PUT request")]
        public async Task WhenISendAPUTRequest()
        {
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            putResponse = await client.PutAsync(putEndpoint, content);
            var responseBody = await putResponse.Content.ReadAsStringAsync();
            var objects = JsonConvert.DeserializeObject<ObjectRequestBody>(responseBody);
            TestContext.WriteLine("Name: " + objects.name);
            TestContext.WriteLine("Year: " + objects.Data.year);
            TestContext.WriteLine("Price: " + objects.Data.price);
            TestContext.WriteLine("CPU: " + objects.Data.cpuModel);
            TestContext.WriteLine("Disk: " + objects.Data.hardDiskSize);


            Assert.That(putResponse, Is.Not.Null, "PUT response is NULL");
        }

        [Then("the put response status code should be {int}")]
        public void ThenThePutResponseStatusCodeShouldBe(int putStatus)
        {
            Assert.That((int)putResponse.StatusCode, Is.EqualTo(putStatus));

        }


        [Then("the putresponse should contain name {string}")]
        public async Task ThenThePutresponseShouldContainName(string onePlus5G)
        {
            var responseBody = await putResponse.Content.ReadAsStringAsync();
            var objects = JsonConvert.DeserializeObject<ObjectRequestBody>(responseBody);
            Assert.That(objects.name, Is.EqualTo(onePlus5G));

          
        }


        // Delete API method

        [Given("the DELETE API endpoint is configured")]
        public void GivenTheDELETEAPIEndpointIsConfigured()
        {
            deleteEndpoint = AppSettings.config.DeleteObjectsApi;

        }



        [When("I send a Delete request")]
        public async Task WhenISendADeleteRequest()
        {
            deleteResponse = await client.DeleteAsync(deleteEndpoint);
            TestContext.WriteLine("Successfully deleted");

        }

        [Then("the delete response status code should be {int}")]
        public void ThenTheDeleteResponseStatusCodeShouldBe(int deleteStatus)
        {
            Assert.That((int)deleteResponse.StatusCode, Is.EqualTo(deleteStatus));

        }

        //API Chaining


        [Given("the POST API endpoint for APIChaining is configured")]
        public void GivenThePOSTAPIEndpointForAPIChainingIsConfigured()
        {
            postEndpoint = AppSettings.config.PostObjectsApi;

        }


        [Given("the request body for APIChaining is ready")]
        public void GivenTheRequestBodyForAPIChainingIsReady()
        {
            var requestBody = new ObjectRequestBody
            {
                name = "MotoRola",
                Data = new Requests.ObjectData
                (
                    2026,
                    20000,
                    "Intel Core i10",
                    "5 TB"

                )


            };
            json = JsonConvert.SerializeObject(requestBody);
        }

   




        [When("I send a POST request for API Chaining")]
        public async Task WhenISendAPOSTRequestForAPIChaining()
        {

            var content = new StringContent(json, Encoding.UTF8, "application/json");
            postResponse = await client.PostAsync(postEndpoint, content);


            var responseBody = await postResponse.Content.ReadAsStringAsync();
            var objects = JsonConvert.DeserializeObject<ObjectResponse>(responseBody);
            TestContext.WriteLine("Name: " + objects.name);
            TestContext.WriteLine("Year: " + objects.Data.year);
            TestContext.WriteLine("Price: " + objects.Data.price);
            TestContext.WriteLine("CPU: " + objects.Data.cpuModel);
            TestContext.WriteLine("Disk: " + objects.Data.hardDiskSize);
        }


        [Then("the post response status code for API chaining should be {int}")]
        public void ThenThePostResponseStatusCodeForAPIChainingShouldBe(int postStatus)
        {
            Assert.That((int)postResponse.StatusCode, Is.EqualTo(postStatus));
        }

        [Then("I store the created object id")]
        public async Task ThenIStoreTheCreatedObjectId()
        {
            var responseBody = await postResponse.Content.ReadAsStringAsync();
            var objects = JsonConvert.DeserializeObject<ObjectResponse>(responseBody);
            scenarioContext["ObjectID"] = objects.id;
            TestContext.WriteLine("The stored object id is "+objects.id);

        }


        [When("I send a GET request for APIChaining using stored id")]
        public async Task WhenISendAGETRequestUsingStoredId()
        {
            string objectID = scenarioContext["ObjectID"].ToString();
            string getUrl = $"{postEndpoint}/{objectID}";
            response = await client.GetAsync(getUrl);
            var responseBody = await response.Content.ReadAsStringAsync();
            var objects = JsonConvert.DeserializeObject<ObjectRequestBody>(responseBody);

            TestContext.WriteLine("After Getting the objects using Id");

            TestContext.WriteLine("Name: " + objects.name);
            TestContext.WriteLine("Year: " + objects.Data.year);
            TestContext.WriteLine("Price: " + objects.Data.price);
            TestContext.WriteLine("CPU: " + objects.Data.cpuModel);
            TestContext.WriteLine("Disk: " + objects.Data.hardDiskSize);



        }

        [Then("the response status  code for APIChaining should be {int}")]
        public void ThenTheResponseStatusCodeForAPIChainingShouldBe(int getStatus)
        {
            Assert.That((int)response.StatusCode, Is.EqualTo(getStatus));

        }

        [When("I send a PUT request using stored id")]
        public async Task WhenISendAPUTRequestUsingStoredId()
        {
            var updateBody = new ObjectRequestBody
            {

                name = "MotoRola",
                Data = new Requests.ObjectData
                (
                    2026,
                    25000,
                    "Intel Core i10",
                    "2 TB"

                )

            };

            json = JsonConvert.SerializeObject(updateBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            string putURL = $"{postEndpoint}/{scenarioContext["ObjectID"]}";
            putResponse = await client.PutAsync(putURL,content);
            var responseBody = await putResponse.Content.ReadAsStringAsync();
            var objects = JsonConvert.DeserializeObject<ObjectRequestBody>(responseBody);

            TestContext.WriteLine("After Updating the objects using Id");

            TestContext.WriteLine("Name: " + objects.name);
            TestContext.WriteLine("Year: " + objects.Data.year);
            TestContext.WriteLine("Price: " + objects.Data.price);
            TestContext.WriteLine("CPU: " + objects.Data.cpuModel);
            TestContext.WriteLine("Disk: " + objects.Data.hardDiskSize);


        }

        [Then("the put response status code for APIChaining should be {int}")]
        public void ThenThePutResponseStatusCodeForAPIChainingShouldBe(int putStatus)
        {
            Assert.That((int)putResponse.StatusCode, Is.EqualTo(putStatus));
        }


        [When("I send a DELETE request using stored id")]
        public async Task WhenISendADELETERequestUsingStoredId()
        {
            var deleteURL = $"{postEndpoint}/{scenarioContext["ObjectID"]}";
            deleteResponse = await client.DeleteAsync(deleteURL);
            TestContext.WriteLine("Successfully deleted using Object ID");
        }

        [Then("the delete response status code for APIChaining should be {int}")]
        public void ThenTheDeleteResponseStatusCodeForAPIChainingShouldBe(int deleteStatus)
        {
            Assert.That((int)deleteResponse.StatusCode, Is.EqualTo(deleteStatus));

        }

        //Authentication GET API

        [Given("the authenticated GET API endpoint")]
        public void GivenTheAuthenticatedGETAPIEndpoint()
        {
            getEndPoint = AppSettings.config.AuthGetApi;
        }

        [Given("the API key is set")]
        public void GivenTheAPIKeyIsSet()
        {
            request = new RestRequest(getEndPoint, Method.Get);
            request.AddHeader("x-api-key",AppSettings.config.ProjectApiKey);
  
        }

        [When("I send the GET request")]
        public async Task WhenISendTheGETRequest()
        {
            getRestResponse = await restClient.GetAsync(request);
            var objects = JsonConvert.DeserializeObject<AuthDemo>(getRestResponse.Content);

            foreach(var users in objects.Data)
            {
                TestContext.WriteLine(users.first_name);
            }
        }

        [Then("the response status code for get data should be {int}")]
        public void ThenTheResponseStatusCodeForGetDataShouldBe(int getStatus)
        {
            Assert.That((int)getRestResponse.StatusCode, Is.EqualTo(getStatus));

        }


        //Negative Scenarios
        //Unsupported Http Method
        [Given("the get endpoint is configured")]
        public void GivenTheGetEndpointIsConfigured()
        {
            getEndPoint = AppSettings.config.GetObjectsApi;

        }

        [When("i send the put request")]
        public async Task WhenISendThePostRequest()
        {
            var putRequest = new HttpRequestMessage(HttpMethod.Put, getEndPoint);
            negativeResponse = await client.SendAsync(putRequest);
        }

        [Then("the response status should be {int}")]
        public void ThenTheResponseStatusShouldBe(int statusCode)
        {
            Assert.That((int)negativeResponse.StatusCode, Is.EqualTo(statusCode));
            TestContext.WriteLine("The Status Code is " + (int)negativeResponse.StatusCode);
        }

        //Invalid Parameter
        [Given("the endpoint is configured")]
        public void GivenTheEndpointIsConfigured()
        {
            getEndPoint = AppSettings.config.GetObjectsApi; 
        }

        [When("I send that end point with invalid parameter {string}")]
        public async Task WhenISendThatEndPointWithInvalidParameter(string param)
        {
            response = await client.GetAsync(getEndPoint+param);
            TestContext.WriteLine(getEndPoint+param);
        }

        [Then("the Invalid query parameter of response status should be {int}")]
        public void ThenTheInvalidQueryParameterOfResponseStatusShouldBe(int statusCode)
        {
            Assert.That((int)response.StatusCode,Is.EqualTo(statusCode));
            TestContext.WriteLine(statusCode);
        }

        //Invalid JSON format -POST
        [Given("the endpoint for invalid JSON format is configured")]
        public void GivenTheEndpointForInvalidJSONFormatIsConfigured()
        {
           postEndpoint = AppSettings.config.PostObjectsApi;
        }

        [When("I send a post request")]
        public async Task WhenISendAPostRequest()
        {
            string invalidJson = @"{
                  ""name"": ""MotoRola"",
                  ""data"": {
                  ""year"": 2026,
                  ""price"": 25000,
                  ""cpu"": ""Intel Core i10"",
                  ""storage"": ""2 TB"" ";



            var request = new HttpRequestMessage(HttpMethod.Post, postEndpoint);
            request.Content = new StringContent(invalidJson, Encoding.UTF8, "application/json");
            postResponse = await client.SendAsync(request);
            var responseBody = await postResponse.Content.ReadAsStringAsync();
            var objects = JsonConvert.DeserializeObject<ObjectResponse>(responseBody);
            TestContext.WriteLine("The Object Id is " + objects.id);

        }

        [Then("the invalid JSON format of response should be {int}")]
        public void ThenTheInvalidJSONFormatOfResponseShouldBe(int statusCode)
        {
            Assert.That((int)postResponse.StatusCode,Is.EqualTo(statusCode));
        }

        //Without API key
        [Given("the endpoint for without apikey is configured")]
        public void GivenTheEndpointForWithoutApikeyIsConfigured()
        {
            getEndPoint = AppSettings.config.AuthGetApi;
        }

        [When("i send a get request for without apikey is configured")]
        public async Task WhenISendAGetRequestForWithoutApikeyIsConfigured()
        {
            var options = new RestClientOptions
            {
                ThrowOnAnyError = false
            };

            restClient = new RestClient(options);
            request = new RestRequest(getEndPoint, Method.Get);
            getRestResponse = await restClient.ExecuteAsync(request);

        }

        [Then("the without apikey of response should be {int}")]
        public void ThenTheWithoutApikeyOfResponseShouldBe(int statusCode)
        {
            Assert.That((int)getRestResponse.StatusCode, Is.EqualTo(statusCode));
            TestContext.WriteLine((int)getRestResponse.StatusCode);
        }


    }
}
