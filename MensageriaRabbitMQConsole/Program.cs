// See https://aka.ms/new-console-template for more information


using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

var factory = new ConnectionFactory() { HostName = "localhost" };
using var connection = factory.CreateConnection();
using var channel = connection.CreateModel();

//criar a fila
channel.QueueDeclare(queue: "envio",
    durable: false,
    exclusive: false,
    autoDelete: false,
    arguments: null);

Console.WriteLine("Digite mensagens para enviar (enter vazio para sair):");

string mensagem;
while ((mensagem = Console.ReadLine()) != "")
{
    var msg = Encoding.UTF8.GetBytes(mensagem);
    channel.BasicPublish(exchange: "",
        routingKey: "envio",
        basicProperties: null,
        body: msg);

    Console.WriteLine("Mensagem enviada: " + mensagem);
}
