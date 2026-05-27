namespace DesafioSOLID.ISP.Violacao
{
    public interface IEletrodomestico
    {
        void Ligar();
        void Desligar();
        void Aquecer();
        void Esfriar();
        void Triturar();
    }
    public class Geladeira : IEletrodomestico
    {
        public void Ligar()
        {
            Console.WriteLine("Geladeira ligada.");
        }

        public void Desligar()
        {
            Console.WriteLine("Geladeira desligada.");
        }

        public void Aquecer()
        {
            throw new NotImplementedException("Geladeira não pode aquecer.");
        }

        public void Esfriar()
        {
            Console.WriteLine("Geladeira resfriando.");
        }

        public void Triturar()
        {
            throw new NotImplementedException("Geladeira não pode triturar.");
        }
    }
}