namespace DesafioSOLID.OCP.Solucao
{
    public class DescontoBlackFriday : IDesconto
    {
        public decimal Calcular(decimal preco)
        {
            return preco * 0.5m; // 50% de desconto
        }
    }
}