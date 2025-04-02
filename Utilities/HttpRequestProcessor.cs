namespace TwitchAuthService.Utilities
{
    public class HttpRequestProcessor(HttpClient httpClient)
    {
        private readonly HttpClient _httpClient = httpClient;

        public async Task<string?> GetResponseContentAsync(string url)
        {
            var response = await _httpClient.PostAsync(url, null);

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Error: {response.StatusCode}");
                return null;
            }

            return await response.Content.ReadAsStringAsync();
        }
    }
}
