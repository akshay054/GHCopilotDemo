using Newtonsoft.Json;
using RestSharp;
using System;
using System.IO;

namespace SeleniumTests
{
    // This class is responsible for creating bug work items in Azure DevOps via the REST API.
    public class AzureDevOpsBugCreator
    {
        // Azure DevOps organization URL
        private string azureDevOpsUrl;
        // Azure DevOps project name
        private string project;
        // Personal Access Token for authentication
        private string personalAccessToken;

        // Constructor: Loads the Azure DevOps configuration from appsettings.json
        public AzureDevOpsBugCreator()
        {
            // Read configuration settings from a JSON file
            var config = File.ReadAllText("appsettings.json");
            dynamic settings = JsonConvert.DeserializeObject(config);
            azureDevOpsUrl = settings.AzureDevOpsUrl;
            project = settings.Project;
            personalAccessToken = settings.PersonalAccessToken;
        }

        // Creates a bug in Azure DevOps with the specified title
        public void CreateBug(string bugTitle)
        {
            // Set up the API endpoint URL for creating a bug work item
            var client = new RestClient($"{azureDevOpsUrl}/{project}/_apis/wit/workitems/$Bug?api-version=6.0");
            var request = new RestRequest(Method.POST);

            // Add required headers for JSON Patch and authentication
            request.AddHeader("Content-Type", "application/json-patch+json");
            string authToken = Convert.ToBase64String(System.Text.Encoding.ASCII.GetBytes($":{personalAccessToken}"));
            request.AddHeader("Authorization", $"Basic {authToken}");

            // Prepare the array of operations for the bug fields (title, description, assignee, repro steps)
            var bugData = new[]
            {
                new { op = "add", path = "/fields/System.Title", value = bugTitle },
                new { op = "add", path = "/fields/System.Description", value = "Bug created automatically due to failed Selenium test." },
                new { op = "add", path = "/fields/System.AssignedTo", value = "shahab@tecoholic.com" },
                new { op = "add", path = "/fields/Microsoft.VSTS.TCM.ReproSteps", value = "See attached logs for detailed error." }
            };

            // Add the bug data to the request body in JSON format
            request.AddParameter("application/json-patch+json", JsonConvert.SerializeObject(bugData), ParameterType.RequestBody);

            // Execute the request and get the response from Azure DevOps
            IRestResponse response = client.Execute(request);

            // Check if the request was successful and output the appropriate message
            if (response.IsSuccessful)
            {
                Console.WriteLine("Bug created successfully in Azure DevOps.");
            }
            else
            {
                Console.WriteLine("Failed to create bug: " + response.ErrorMessage);
            }
        }
    }
}
