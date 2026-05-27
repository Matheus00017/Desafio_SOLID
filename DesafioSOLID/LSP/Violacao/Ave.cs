namespace DesafioSOLID.LSP.Violacao
{
    public class Produto
    {
        public string Nome { get; set; }
        public decimal Preco { get; set; }

        public virtual decimal AplicarDesconto(decimal percentual)
        {
            
            return Preco - (Preco * percentual / 100);
        }
    }

    public class ProdutoSemDesconto : Produto
    {
        public override decimal AplicarDesconto(decimal percentual)
        {
            
            throw new Exception("Este produto não aceita desconto!");
        }
    }
}