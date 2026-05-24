using CarMicroservice.API.src.Services.Interfaces;

namespace CarMicroservice.API.src.Kafka
{
    public class KafkaActions
    {
        private readonly IServiceScopeFactory _ScopeFactory;


        public KafkaActions(IServiceScopeFactory ScopeFactory)
        {
            _ScopeFactory = ScopeFactory;
        }
        public async Task Execute(string topic, string data) 
        {
            using var scope = _ScopeFactory.CreateScope();

            switch (topic)
            {
                case "SecurityMS-User-Created":
                    var userService = scope.ServiceProvider
                        .GetRequiredService<IUserService>();

                    await userService.CreateUser(data);
                    break;
            }


        }
    }
}
