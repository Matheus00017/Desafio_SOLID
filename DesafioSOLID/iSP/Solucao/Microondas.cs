namespace DesafioSOLID.ISP.Solucao
{
    public class Microondas : IEletrodomestico, IAquecedor
    {
        public void Ligar()
        {
            Console.WriteLine("Microondas ligado.");
        }

        public void Desligar()
        {
            Console.WriteLine("Microondas desligado.");
        }

        public void Aquecer()
        {
            
            Console.WriteLine("Microondas aquecendo.");
        }
    }
}