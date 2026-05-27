namespace DesafioSOLID.DIP.Solucao
{
    public interface INotificacao
    {
        void Enviar(string mensagem);
    }

    public class EmailService : INotificacao
    {
        public void Enviar(string mensagem)
        {
            Console.WriteLine($"Email enviado: {mensagem}");
        }
    }

    public class SmsService : INotificacao
    {
        public void Enviar(string mensagem)
        {
            Console.WriteLine($"SMS enviado: {mensagem}");
        }
    }

    public class Pedidos
    {
        private INotificacao _notificacao;

        public Pedidos(INotificacao notificacao)
        {
            _notificacao = notificacao;
        }

        public void Finalizar()
        {
            _notificacao.Enviar("Seu pedido foi finalizado!!!");
        }
    }
}