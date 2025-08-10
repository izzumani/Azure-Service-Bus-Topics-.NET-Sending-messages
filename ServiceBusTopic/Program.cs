
using System.Text.Json;
using Azure.Messaging.ServiceBus;
using ServiceBusTopic;

string topicName="apptopic";
string connectionString="Endpoint=sb://<service-bus-namespace>.servicebus.windows.net/;SharedAccessKeyName=<shared-access-key-name>;SharedAccessKey=<shared-access-key>;EntityPath=<service-bus-topic>";


List<Order> orders=new List<Order>();
orders.Add(new Order {Id=1,CourseName="AZ-204 Developer",Price=10.99m});
orders.Add(new Order {Id=2,CourseName="AZ-104 Azure Administrator",Price=11.99m});
orders.Add(new Order {Id=3,CourseName="DP-203 Azure Data Engineer",Price=12.99m});

await SendMessages(orders);

async Task SendMessages(List<Order> orders)
{
    ServiceBusClient serviceBusClient=new ServiceBusClient(connectionString);
    ServiceBusSender serviceBusSender=serviceBusClient.CreateSender(topicName);
   
    using ServiceBusMessageBatch serviceBusMessageBatch= await serviceBusSender.CreateMessageBatchAsync();
    {
        
        foreach(Order order in orders)
        {
            ServiceBusMessage serviceBusMessage=new ServiceBusMessage(JsonSerializer.Serialize(order));
            serviceBusMessage.ContentType="application/json";                    
            serviceBusMessageBatch.TryAddMessage(serviceBusMessage);
        }
    }

    await serviceBusSender.SendMessagesAsync(serviceBusMessageBatch);
    Console.WriteLine("All Messages sent");
    await serviceBusSender.DisposeAsync();
    await serviceBusClient.DisposeAsync();
}