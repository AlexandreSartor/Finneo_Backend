namespace Finneo.Models
{
    public class CryptoInfo
    {
        public string Id { get; set; }
        public string Nome { get; set; }
        public decimal PrecoUsd { get; set; }
        public decimal PrecoBrl { get; set; }
        public decimal Quantidade { get; set; }
        public decimal ValorCarteiraBrl { get; set; }
        public decimal RendimentoUltAno { get; set; }
        
    }
}
