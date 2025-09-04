using Azure.Storage.Queues;

var queueName = $"myqueue{Guid.NewGuid()}";
var connectionString = "secret";

var queueClient = new QueueClient(connectionString, queueName);
await queueClient.CreateIfNotExistsAsync();

// create messages
var messageCount = 3;
var sendTasks = new List<Task>();
for (int i = 0; i < messageCount; i++)
{
    sendTasks.Add(queueClient.SendMessageAsync($"Message {i}"));
}
await Task.WhenAll(sendTasks);

// list and update messages
var response = await queueClient.ReceiveMessagesAsync();
var messages = response.Value;

foreach (var msg in messages)
{
    Console.WriteLine($"{msg.MessageId} : {msg.Body}");

    await queueClient.DeleteMessageAsync(msg.MessageId, msg.PopReceipt);
}

await queueClient.DeleteAsync();