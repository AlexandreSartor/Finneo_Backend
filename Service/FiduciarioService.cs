using System.Net.Http.Json;
using Finneo.Models;
using System.Text.Json;

namespace Finneo.Services
{
    public class FiduciarioService
    {
        private readonly HttpClient _http;

        public FiduciarioService()
        {
            _http = new HttpClient();
        }

        public async Task<List<AtivoB3Info>> GerarCarteiraFiduciariaAsync(List<AtivoB3Info> carteira)
        {
            var resultado = new List<AtivoB3Info>();

            foreach (var ativo in carteira)
            {
                try
                {
                    // Requisição BRAPI com modules=summaryProfile para setor e range=1y para histórico
                    string url = $"https://brapi.dev/api/quote/{ativo.Ticker}?modules=summaryProfile&range=1y&interval=1d";
                    var response = await _http.GetAsync(url);

                    if (!response.IsSuccessStatusCode)
                    {
                        resultado.Add(CriarErro(ativo, "Erro na API"));
                        continue;
                    }

                    var json = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(json);
                    var root = doc.RootElement;
                    var res = root.GetProperty("results")[0];

                    decimal precoBrl = res.GetProperty("regularMarketPrice").GetDecimal();

                    // Valor em carteira
                    decimal valorCarteira = precoBrl * ativo.Quantidade;

                    // Setor
                    string setor = "";
                    if (res.TryGetProperty("summaryProfile", out var profile) &&
                        profile.TryGetProperty("sector", out var sectorProp))
                    {
                        setor = sectorProp.GetString() ?? "";
                    }

                    // Rendimento último ano
                    decimal rendimento = 0;
                    if (res.TryGetProperty("historicalDataPrice", out var hist))
                    {
                        var prices = hist.EnumerateArray().ToList();
                        if (prices.Count > 0)
                        {
                            decimal precoInicio = prices.First().GetProperty("close").GetDecimal();
                            rendimento = ((precoBrl - precoInicio) / precoInicio) * 100;
                        }
                    }

                    resultado.Add(new AtivoB3Info
                    {
                        Ticker = ativo.Ticker,
                        Nome = res.GetProperty("longName").GetString() ?? "",
                        Setor = setor,
                        Quantidade = ativo.Quantidade,
                        PrecoBrl = precoBrl,
                        ValorCarteiraBrl = valorCarteira,
                        RendimentoUltAno = Math.Round(rendimento, 2) // arredonda para 2 casas
                    });
                }
                catch
                {
                    resultado.Add(CriarErro(ativo, "Erro inesperado"));
                }
            }

            return resultado;
        }

        private AtivoB3Info CriarErro(AtivoB3Info ativo, string msg)
        {
            return new AtivoB3Info
            {
                Ticker = ativo.Ticker,
                Nome = msg,
                Quantidade = ativo.Quantidade,
                PrecoBrl = 0,
                ValorCarteiraBrl = 0,
                RendimentoUltAno = 0,
                Setor = ""
            };
        }
    }
}
