using MailKit.Net.Smtp;
using MimeKit;
using Microsoft.Extensions.Configuration;

namespace Encuestas.Aplicacion.Helpers;

public class ServicioCorreo
{
    private readonly IConfiguration _config;

    public ServicioCorreo(IConfiguration config)
    {
        _config = config;
    }

    public async Task EnviarNotificacionAsync(string asunto, string cuerpo)
    {
        var mensaje = new MimeMessage();
        mensaje.From.Add(MailboxAddress.Parse(_config["Correo:Usuario"]));
        mensaje.To.Add(MailboxAddress.Parse(_config["Correo:AdminEmail"]));
        mensaje.Subject = asunto;

        mensaje.Body = new TextPart("plain") { Text = cuerpo };

        using var cliente = new SmtpClient();
        await cliente.ConnectAsync(_config["Correo:Host"], int.Parse(_config["Correo:Puerto"]), MailKit.Security.SecureSocketOptions.StartTls);
        await cliente.AuthenticateAsync(_config["Correo:Usuario"], _config["Correo:Contrasena"]);
        await cliente.SendAsync(mensaje);
        await cliente.DisconnectAsync(true);
    }
}

