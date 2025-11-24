using HtmlAgilityPack;
using Finneo.Models;

namespace Finneo.Services
{
    public class FiiService
    {
        public async Task<List<FiiInfo>> GerarCarteiraFiisAsync(List<FiiInfo> carteira)
        {
            var resultado = new List<FiiInfo>();

            foreach (var fii in carteira)
            {
                try
                {
                    // URL do Status Invest ou site que mostra preço e DY
                    string url = $"https://statusinvest.com.br/fundos-imobiliarios/{fii.Ticker}";

                    var web = new HtmlWeb();
                    var doc = await web.LoadFromWebAsync(url);

                    // Exemplo: pegar preço atual
                    var precoNode = doc.DocumentNode.SelectSingleNode("//div[contains(@class,'value')]");
                    decimal precoBrl = 0;
                    if (precoNode != null)
                        decimal.TryParse(precoNode.InnerText.Replace("R$", "").Replace(".", "").Replace(",", "."), out precoBrl);

                    // Exemplo: pegar dividend yield
                    var dyNode = doc.DocumentNode.SelectSingleNode("//small[contains(text(),'Dividend Yield')]/following-sibling::span");
                    decimal dy = 0;
                    if (dyNode != null)
                        decimal.TryParse(dyNode.InnerText.Replace("%", "").Replace(",", "."), out dy);

                    resultado.Add(new FiiInfo
                    {
                        Ticker = fii.Ticker,
                        Nome = fii.Ticker,
                        Setor = "", // pode ser adicionado scraping do setor se quiser
                        Quantidade = fii.Quantidade,
                        PrecoBrl = precoBrl,
                        ValorCarteiraBrl = precoBrl * fii.Quantidade,
                        RendimentoUltAno = dy,
                        Status = "OK"
                    });
                }
                catch
                {
                    resultado.Add(new FiiInfo
                    {
                        Ticker = fii.Ticker,
                        Nome = "Erro no scraping",
                        Setor = "",
                        Quantidade = fii.Quantidade,
                        PrecoBrl = 0,
                        ValorCarteiraBrl = 0,
                        RendimentoUltAno = 0,
                        Status = "ERRO"
                    });
                }
            }

            return resultado;
        }
    }
}
