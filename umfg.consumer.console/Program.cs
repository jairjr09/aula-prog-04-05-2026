using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

namespace umfg.consumer.console
{
    internal class Program
    {
        private const string C_CONNECTION = "amqps://nsberkgo:dtHxBp9FZVLmFqfpem0FIHueplxtKbyz@jackal.rmq.cloudamqp.com/nsberkgo";
        private const string C_QUEUE = "umfg-programacao-iv-teste-2026";

        static async Task Main(string[] args)
        {
            try
            {
                var connectionFactory = new ConnectionFactory()
                {
                    Uri = new Uri(C_CONNECTION),
                };
                var connection = await connectionFactory.CreateConnectionAsync();
                var channel = await connection.CreateChannelAsync();

                Console.WriteLine("Inicio da recepção de mensagens!");

                await channel.QueueDeclareAsync(
                    queue: C_QUEUE,
                    durable: false,
                    exclusive: false,
                    autoDelete: false,
                    arguments: null
                   );

                var consumer = new AsyncEventingBasicConsumer(channel);
                consumer.ReceivedAsync += ConsumerReceivedAsync; // delegado

                await channel.BasicConsumeAsync(
                    queue: C_QUEUE,
                    autoAck: true,
                    consumer: consumer
                    );

                Console.WriteLine("Fim da recepção de mensagens!");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private static async Task ConsumerReceivedAsync(object sender, BasicDeliverEventArgs e)
        {
            await Task.Run(() =>
            {
                Console.WriteLine($"[NOVA MENSAGEM] | " +
                    $"{DateTime.Now} | " +
                    $"{Encoding.UTF8.GetString(e.Body.ToArray())}");
            });
        }
    }
}
