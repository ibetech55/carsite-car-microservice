using Confluent.Kafka;
using System.Text.Json;

namespace CarMicroservice.API.src.Kafka
{
    public class KafkaConsumerService : BackgroundService
    {
        private readonly string KafkaHost;
        private readonly string TopicUserMSUserCreated;
        private readonly KafkaActions _KafkaActions;
        private readonly IServiceScopeFactory _ScopeFactory;


        private readonly string GroupId;
        public KafkaConsumerService(IConfiguration Configuration, IServiceScopeFactory ScopeFactory, KafkaActions KafkaActions)
        {
            _ScopeFactory = ScopeFactory;

            _KafkaActions = KafkaActions;

            KafkaHost = Configuration["Kafka:Host"] ?? string.Empty;
            TopicUserMSUserCreated = Configuration["Kafka:Topics:SecurityMSUserCreated"] ?? string.Empty;

            GroupId = Configuration["Kafka:GroupId"] ?? string.Empty;
            Console.WriteLine($"Connected to Kafka Service on {KafkaHost}");
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            return Task.Run(() => {
                Consume(TopicUserMSUserCreated, stoppingToken);

            }, stoppingToken);
        }

        public void Consume(string topic, CancellationToken stoppingToken)
        {
            var config = new ConsumerConfig
            {
                BootstrapServers = KafkaHost,
                AutoOffsetReset = AutoOffsetReset.Earliest,
                GroupId = GroupId,
            };


            using var consumer = new ConsumerBuilder<string, string>(config).Build();
            consumer.Subscribe(topic);

            try
            {
                while(!stoppingToken.IsCancellationRequested)
                {
                    var data = consumer.Consume(stoppingToken);
                    _KafkaActions.Execute(topic, data.Message.Value);
                }
            } 
            catch(Exception ex)
            {
                Console.WriteLine(ex);
            } 
            finally
            {
                consumer.Close();
            }
        }
    }
}
