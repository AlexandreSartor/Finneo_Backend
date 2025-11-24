namespace Finneo.Models
{
    public class AtivoB3Info
    {
        public string Ticker { get; set; } = string.Empty;        // Ex: PETR4
        public string Nome { get; set; } = string.Empty;          // Nome da empresa
        public string Setor { get; set; } = string.Empty;         // Setor da empresa
        public decimal Quantidade { get; set; }                   // Quantidade na carteira
        public decimal PrecoBrl { get; set; }                     // Preço atual em BRL
        public decimal ValorCarteiraBrl { get; set; }             // Preço * Quantidade
        public decimal RendimentoUltAno { get; set; }             // % de rendimento último ano
        public string Status { get; set; } = "OK";                // OK ou mensagem de erro
    }
}
