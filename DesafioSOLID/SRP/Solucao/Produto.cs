namespace DesafioSOLID.SRP.Solucao
{
    public class Produto
    {
        public string Nome { get; set; }
        public decimal Preco { get; set; }
        public int Quantidade { get; set; }

        public decimal CalcularValorTotal()
        {
            return Preco * Quantidade;
        }
    }
}