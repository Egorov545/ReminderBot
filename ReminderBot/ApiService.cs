using System.Text;
using Newtonsoft.Json;

namespace ReminderBot
{    
    public static class ApiService
    {
        public static async Task<string> Get(string Url)
        {
            HttpClient client = new HttpClient();
            var response = await client.GetAsync(Url);
            return await response.Content.ReadAsStringAsync();
        }

        public static async Task<string> Post<T>(T obj, string Url)
        {
            try
            {
                HttpClient httpClient = new HttpClient();
                StringContent jsonContent = new StringContent(
                    JsonConvert.SerializeObject(obj),
                    Encoding.UTF8,
                    "application/json"
                );
                HttpResponseMessage response = await httpClient.PostAsync(Url, jsonContent);
                return await response.Content.ReadAsStringAsync();
            }
            catch { return "false"; }
        }
    }
}
