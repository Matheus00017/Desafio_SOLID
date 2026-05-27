namespace DesafioSOLID.SRP.Solucao
{
    public class ProdutoExibido
    {
        public void Exibir(Produto produto)
        {
            Console.WriteLine($"Produto: {produto.Nome}");
            Console.WriteLine($"Preço: {produto.Preco:C}");
            Console.WriteLine($"Quantidade: {produto.Quantidade}");
            Console.WriteLine($"Valor Total: {produto.CalcularValorTotal():C}");
        }
    }
}