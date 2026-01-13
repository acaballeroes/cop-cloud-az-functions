using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using SendGrid.Helpers.Mail;

namespace QueueTriggerApp;

public class QueueTriggerExample
{
    private readonly ILogger<QueueTriggerExample> _logger;

    public QueueTriggerExample(ILogger<QueueTriggerExample> logger)
    {
        _logger = logger;
    }

    [Function(nameof(QueueTriggerExample))]
    [SendGridOutput(ApiKey = "SENDGRID_API_KEY")]
    public SendGridMessage Run([QueueTrigger("myqueue-items", Connection = "QUEUE_STORAGE_CONNECTION")] QueueMessage queueMessage)
    {
        _logger.LogInformation("C# Queue trigger function processed: {messageText}", queueMessage);

        /*
         {
            "from": "ingalexi@hotmail.com",
            "to": "ingalexi@gmail.com",
            "subject": "Queue Triggered Email",
            "htmlBody": "This email was triggered by a message in the queue: <b>CoP Cloude</b>"
        }
         */

        var sendGridMessage = new SendGridMessage();
        sendGridMessage.From = new EmailAddress(queueMessage.From, "CoP Cloud");
        sendGridMessage.Subject = queueMessage.Subject;
        sendGridMessage.Contents = new List<Content> { new Content("text/html", queueMessage.HtmlBody) };
        sendGridMessage.AddTo(new EmailAddress(queueMessage.To));

        return sendGridMessage;
    }
}

public record QueueMessage(string From, string To, string Subject, string HtmlBody);