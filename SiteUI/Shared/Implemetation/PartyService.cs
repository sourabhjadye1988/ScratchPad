using Models;
namespace SiteUI.Shared
{
    public class PartyService : IPartyService
    {
        private readonly HttpClient _httpClient;

        public PartyService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<Party[]> GetPartiesAsync()
        {
            return await _httpClient.GetFromJsonAsync<Party[]>("api/Party");
        }

        public async Task<Party> GetPartyAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<Party>($"api/Party/{id}");
        }

        public async Task<Party> CreatePartyAsync(Party party)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Party", party);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Party>();
        }

        public async Task<Party> UpdatePartyAsync(Party party)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Party/{party.Id}", party);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Party>();
        }

        public async Task DeletePartyAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/Party/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}