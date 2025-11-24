namespace Finneo.Models
{
    public class FiiInfo
    {
        public string Ticker { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public string Setor { get; set; } = string.Empty;
        public decimal Quantidade { get; set; }
        public decimal PrecoBrl { get; set; }
        public decimal ValorCarteiraBrl { get; set; }
        public decimal RendimentoUltAno { get; set; } // DY em %
        public string Status { get; set; } = "OK";
    }
}
