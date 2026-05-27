namespace DesafioSOLID.ISP.Solucao
{
    public interface IEletrodomestico
    {
        void Ligar();
        void Desligar();
    }

    public interface IResfriador
    {
        void Esfriar();
    }

    public interface IAquecedor
    {
        void Aquecer();
    }

    public interface ITriturador
    {
        void Triturar();
    }
}