namespace DesafioSOLID.OCP.Violacao
{
    public class CalculadoraDeDesconto
    {
        public decimal Calcular(string tipoDesconto, decimal preco)
        {
            if(tipoDesconto == "BlackFriday")
            {
                return preco * 0.5m; // 50% de desconto
            }
            else if(tipoDesconto == "Lançamento")
            {
                return preco * 0.9m; // 10% de desconto
            }
            else
            {
                return preco; // Sem desconto
            }
        }
    }
}