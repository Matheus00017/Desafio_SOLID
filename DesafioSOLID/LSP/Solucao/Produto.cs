namespace DesafioSOLID.LSP.Solucao
{
    public abstract class Produto
    {
        public string Nome { get; set; }
        public decimal Preco { get; set; }
        public int Quantidade { get; set; }
        public abstract decimal AplicarDesconto(decimal percentual);
    }
    public class ProdutoComDesconto : Produto
    {
        public override decimal AplicarDesconto(decimal percentual)
        {
            return Preco - (Preco * percentual / 100);
        }
    }
    public class ProdutoSemDesconto : Produto
    {
        public override decimal AplicarDesconto(decimal percentual)
        {
            throw new InvalidOperationException("Este produto não aceita desconto!");
        }
    }

}