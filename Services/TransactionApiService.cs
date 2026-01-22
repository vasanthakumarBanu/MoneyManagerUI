using MoneyManager_2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace MoneyManager_2.Services
{
    public class TransactionApiService
    {
        private readonly HttpClient _httpClient;

        public TransactionApiService(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient("MoneyManagerApi");
        }

        public async Task<List<Transaction>> GetAllAsync()
        {
            return await _httpClient
                .GetFromJsonAsync<List<Transaction>>("api/transactions");
        }

        public async Task AddAsync(Transaction request)
        {
            var response = await _httpClient.PostAsJsonAsync(
                "api/transactions", request);

            response.EnsureSuccessStatusCode();
        }
    }

}
