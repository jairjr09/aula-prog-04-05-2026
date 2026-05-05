using RabbitMQ.Client;
using System.Text;
using System.Threading.Tasks;

namespace umfg.publisher.console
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

                Console.WriteLine("Início de envio de mensagens!");

                await channel.QueueDeclareAsync(C_QUEUE, 
                    durable: false,
                    exclusive: false,
                    autoDelete: false,
                    arguments: null);

                foreach (var numero in Enumerable.Range(1, 10))
                {
                    await Task.Delay(TimeSpan.FromSeconds(1));
                    await channel.BasicPublishAsync(
                        exchange: "",
                        routingKey: C_QUEUE,
                        mandatory: false,
                        basicProperties: null,
                        body: Encoding.UTF8.GetBytes($"{numero}° Hello World!"),
                        cancellationToken: null);
                }

                Console.WriteLine("Fim de envio de mensagens!");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
