using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;

namespace ClienteApiManagement.Services
{
    public class ServiceManagement
    {
        private MediaTypeWithQualityHeaderValue header;
        private string ApiUrl;
        public ServiceManagement()
        {
            this.header = new MediaTypeWithQualityHeaderValue("application/json");
            this.ApiUrl = "https://apimanagementacv.azure-api.net/";
        }

        public async Task<string> GetEmpleadosAsync()
        {
            string request = "empleados/api/Empleados";
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(ApiUrl);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(this.header);
                HttpResponseMessage response = await client.GetAsync(request);
                if(response.IsSuccessStatusCode)
                {
                    string data = await response.Content.ReadAsStringAsync();
                    return data;
                }
                else
                {
                    return "Error gordo: " + response.StatusCode; 
                }
            }
        }
        public async Task<string> GetDepartamentosAsync()
        {
            string request = "cruddept/api/Departamentos";
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(ApiUrl);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(this.header);

                string key = "9fde83624a854e50bdc9afefbcad5946";
                client.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", key);

                HttpResponseMessage response = await client.GetAsync(request);
                if (response.IsSuccessStatusCode)
                {
                    string data = await response.Content.ReadAsStringAsync();
                    return data;
                }
                else
                {
                    return "Error gordo: " + response.StatusCode;
                }
            }
        }
    }
}
