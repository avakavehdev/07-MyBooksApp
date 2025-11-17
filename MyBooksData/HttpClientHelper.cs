using System.Text;
using System.Text.Json;

namespace MyBooksData
{
    //--GIT---
    public static class HttpClientHelper
    {
        private static string _url = "http://192.168.2.31:8085/";  //Server Adress

        // client  ==> MAUI
        public static async Task<HttpResponseMessage> GetAsync(string controller, string method)
        {
            HttpClient httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(_url);  //Be vasile Class e httpClient darkhast (HTTPRequest) ersal miknim be server. Be _url(BaseAddress) darkhast req miknim.
            HttpResponseMessage result = await httpClient.GetAsync($"api/{controller}/{method}");
            return result;
        }

        public static async Task<HttpResponseMessage> GetAsync(string controller, string method, string input1, string input2)
        {
            HttpClient httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(_url);
            HttpResponseMessage result = await httpClient.GetAsync($"api/{controller}/{method}/{input1}/{input2}");
            return result;
        }

        public static async Task<HttpResponseMessage> SaveAsync<T>(string controller, string method, T t)
        {
            using HttpClient httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(_url);

            string json = JsonSerializer.Serialize(t);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage result = await httpClient.PostAsync($"api/{controller}/{method}", content);
            return result;
        }

        public static async Task<HttpResponseMessage> UpdateAsync<T>(string controller, string method, T t)
        {
            using HttpClient httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(_url);

            string json = JsonSerializer.Serialize(t);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage result = await httpClient.PutAsync($"api/{controller}/{method}", content);
            return result;
        }
    }
}
