using MyLib;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;

var config = new ConfigurationBuilder()
    .AddUserSecrets<Program>()
    .Build();


var factory = new ConnectionFactory { HostName = "localhost" };
using var connection = await factory.CreateConnectionAsync();
using var channel = await connection.CreateChannelAsync();

await channel.QueueDeclareAsync(queue: config["QueueName"], durable: false, exclusive: false, autoDelete: false,
    arguments: null);

//Console.WriteLine(" [*] Waiting for messages.");

var consumer = new AsyncEventingBasicConsumer(channel);
consumer.ReceivedAsync += async (model, ea) =>
{
    var body = ea.Body.ToArray();
    var jsonString = Encoding.UTF8.GetString(body);

    var emailMessage = JsonSerializer.Deserialize<MessageRabbitMQ>(jsonString);
    //Console.WriteLine($" [x] Received {emailMessage.to} {emailMessage.body}");
    try
    {
        await sendMessage(emailMessage.to, emailMessage.body, ea.DeliveryTag); 
        await channel.BasicAckAsync(deliveryTag: ea.DeliveryTag, multiple: false); 
    }
    catch { }
    
};

await channel.BasicConsumeAsync(config["QueueName"], autoAck: false, consumer: consumer);

//Console.WriteLine(" Press [enter] to exit.");
Console.ReadLine();

async Task sendMessage(string email, string body, ulong deliveryTag)
{
    try
    {
        using (MailMessage message = new MailMessage(config["FromMail"], email))
        {
            
            message.Body = body;
            using (SmtpClient client = new SmtpClient
            {
                EnableSsl = true,
                Host = config["Host"],
                Port = int.Parse(config["Port"]),
                Credentials = new NetworkCredential(config["FromMail"], config["MailPassword"])
            })
            {
                await client.SendMailAsync(message);
            }
        }
    }
    catch { throw;  }
}