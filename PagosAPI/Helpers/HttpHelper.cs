using Microsoft.AspNetCore.DataProtection.KeyManagement;
using System.Net.Http.Json;
using System.Runtime.Intrinsics.Arm;
using System.Text;

namespace PagosAPI.Helpers
{
    public static class HttpHelper
    {
        public static async Task<TResponse> PostAsync<TRequest, TResponse>(string url, TRequest body)
        {
            using var client = new HttpClient();


            client.DefaultRequestHeaders.Add("x-api-key", "apikey-1dsojfadxcza8i");
            var response = await client.PostAsJsonAsync(url, body);


            if(!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                throw new HttpRequestException($"POST {url} failed: {response.StatusCode} | {error}");
            }

            return await response.Content.ReadFromJsonAsync<TResponse>();
        }
        public static async Task<bool> PutAsync(string url)
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Add("x-api-key", "apikey-1dsojfadxcza8i");

            var response = await client.PutAsync(url, null);


            return response.IsSuccessStatusCode;
            
        }


    }
}
