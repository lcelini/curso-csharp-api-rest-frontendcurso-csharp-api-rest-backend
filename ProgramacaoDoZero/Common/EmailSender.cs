using System.Net;
using System.Net.Mail;

namespace ProgramacaoDoZero.Common
{
    public class EmailSender
    {

        public void EnviarEmail(string assunto, string corpo, string emailDestino)
        {
            try
            {
                //dispara email njie kytd jhem udmz
                var fromEmail = "leandrocelini@gmail.com";
                var fromPassword = "njiekytdjhemudmz";
                var fromhost = "smtp.gmail.com";

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(fromEmail, "Leandro Celini");
                mail.To.Add(emailDestino);
                mail.Subject = "Assunto do E-mail";
                mail.Body = corpo;
                mail.IsBodyHtml = false; // Defina como true se for enviar HTML

                // 2. Configura o cliente SMTP do Gmail
                using (SmtpClient smtp = new SmtpClient(fromhost))
                {
                    smtp.Port = 587; // Porta obrigatória para TLS no C#
                    smtp.EnableSsl = true; // Ativa a segurança obrigatória do Gmail

                    // IMPORTANTE: Insira seu e-mail e a Senha de App de 16 dígitos aqui
                    smtp.Credentials = new NetworkCredential(fromEmail, fromPassword);

                    // 3. Envia o e-mail
                    smtp.Send(mail);
                }
                Console.WriteLine("E-mail enviado com sucesso!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao enviar e-mail: " + ex.Message);
            }

        }
    }
}
