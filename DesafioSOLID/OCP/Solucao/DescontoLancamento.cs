namespace DesafioSOLID.OCP.Solucao
{
    public class DescontoLancamento : IDesconto
    {
        public decimal Calcular(decimal preco)
        {
            return preco * 0.9m; // 10% de desconto
        }
    }
}