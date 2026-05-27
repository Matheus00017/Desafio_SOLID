namespace DesafioSOLID.ISP.Solucao
{
    public class Liquidificador : IEletrodomestico, ITriturador
    {
        public void Ligar()
        {
            Console.WriteLine("Liquidificador ligado.");
        }

        public void Desligar()
        {
            Console.WriteLine("Liquidificador desligado.");
        }

        public void Triturar()
        {
            Console.WriteLine("Liquidificador triturando.");
        }
    }
}