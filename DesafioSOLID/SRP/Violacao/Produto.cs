namespace DesafioSOLID.SRP.Violacao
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

        public void ExibirInformacoes()
        {
            Console.WriteLine($"Produto: {Nome}");
            Console.WriteLine($"Preço: {Preco:C}");
            Console.WriteLine($"Quantidade: {Quantidade}");
            Console.WriteLine($"Valor Total: {CalcularValorTotal():C}");
        }
    }
}