namespace DesafioSOLID.ISP.Solucao
{
    public class Geladeira : IEletrodomestico, IResfriador
    {
        public void Ligar()
        {
            Console.WriteLine("Geladeira ligada.");
        }

        public void Desligar()
        {
            Console.WriteLine("Geladeira desligada.");
        }

        public void Esfriar()
        {
           
            Console.WriteLine("Geladeira resfriando.");
        }
    }
}