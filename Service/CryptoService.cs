using System.Text.Json;
using Finneo.Models;

namespace Finneo.Services
{
    public class CryptoService
    {
        private readonly HttpClient _http;

        public CryptoService()
        {
            _http = new HttpClient();
        }

        public async Task<CryptoInfo> GerarCriptoAsync(string id, decimal quantidade)
        {
            try
            {
                string url = $"https://api.coingecko.com/api/v3/coins/{id}?localization=false&tickers=false&market_data=true";

                var response = await _http.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                    return CriarErro(id, quantidade, "Erro na API");

                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);

                var root = doc.RootElement;

                string nome = root.GetProperty("name").GetString() ?? "Desconhecido";

                var market = root.GetProperty("market_data");

                decimal precoUsd = market.GetProperty("current_price").GetProperty("usd").GetDecimal();
                decimal precoBrl = market.GetProperty("current_price").GetProperty("brl").GetDecimal();

                decimal retorno1Ano = market.GetProperty("price_change_percentage_1y").GetDecimal();

                return new CryptoInfo
                {
                    Id = id,
                    Nome = nome,
                    PrecoUsd = precoUsd,
                    PrecoBrl = precoBrl,
                    Quantidade = quantidade,
                    ValorCarteiraBrl = precoBrl * quantidade,
                    RendimentoUltAno = retorno1Ano,
                    
                };
            }
            catch
            {
                return CriarErro(id, quantidade, "Erro inesperado");
            }
        }

        private CryptoInfo CriarErro(string id, decimal quantidade, string msg)
        {
            return new CryptoInfo
            {
                Id = id,
                Nome = msg,
                Quantidade = quantidade,
                PrecoUsd = 0,
                PrecoBrl = 0,
                ValorCarteiraBrl = 0,
                RendimentoUltAno = 0,
                
            };
        }
    }
}
