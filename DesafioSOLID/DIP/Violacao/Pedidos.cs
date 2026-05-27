namespace DesafioSOLID.DIP.Violacao
{
    public class EmailService
    {
        public void EnviarEmail(string mensagem)
        {
            Console.WriteLine($"Email enviado: {mensagem}");
        }
    }
    public class Pedidos
    {
        private EmailService _emailService = new EmailService();

        public void Finalizar()
        {
            _emailService.EnviarEmail("Seu pedido foi finalizado!!!");
        }
    }
}