using Azure.Storage.Blobs;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using SendGrid;
using SendGrid.Helpers.Mail;
using System.Globalization;

namespace BirthdayNotification;

public class BirthdayNotificationFunction
{
    private readonly ILogger _logger;

    public BirthdayNotificationFunction(ILoggerFactory loggerFactory)
    {
        _logger = loggerFactory.CreateLogger<BirthdayNotificationFunction>();
    }

    [Function("BirthdayNotification")]
    public async Task Run([TimerTrigger("0 0 7 * * *", RunOnStartup = true)] TimerInfo myTimer)
    {
        _logger.LogInformation("C# Timer trigger function executed at: {executionTime}", DateTime.Now);

        try
        {
            // Leer el archivo CSV desde Azure Storage
            var connectionString = Environment.GetEnvironmentVariable("STORAGE_CONNECTION");
            var containerName = Environment.GetEnvironmentVariable("CONTAINER_BIRTHDAYS") ?? "birthdays";
            var blobName = Environment.GetEnvironmentVariable("BLOB_NAME") ?? "birthdays.csv";

            var blobServiceClient = new BlobServiceClient(connectionString);
            var containerClient = blobServiceClient.GetBlobContainerClient(containerName);
            var blobClient = containerClient.GetBlobClient(blobName);

            if (!await blobClient.ExistsAsync())
            {
                _logger.LogWarning("Blob {blobName} no existe en el contenedor {containerName}", blobName, containerName);
                return;
            }

            // Descargar y leer el CSV
            using var stream = await blobClient.OpenReadAsync();
            using var reader = new StreamReader(stream);
            using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HeaderValidated = null,
                MissingFieldFound = null
            });

            var records = csv.GetRecords<BirthdayRecord>().ToList();
            _logger.LogInformation("Se leyeron {count} registros del archivo CSV", records.Count);

            var today = DateTime.Today;
            var birthdayPeople = records.Where(r =>
                r.Birthday.Month == today.Month &&
                r.Birthday.Day == today.Day
            ).ToList();

            _logger.LogInformation("Se encontraron {count} cumpleañeros hoy", birthdayPeople.Count);

            // Enviar correos usando SendGrid
            foreach (var person in birthdayPeople)
            {
                await SendBirthdayEmail(person);
                _logger.LogInformation("Correo enviado a {email} ({name})", person.Email, person.Name);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al procesar notificaciones de cumpleaños");
            throw;
        }

        if (myTimer.ScheduleStatus is not null)
        {
            _logger.LogInformation("Next timer schedule at: {nextSchedule}", myTimer.ScheduleStatus.Next);
        }
    }

    private async Task SendBirthdayEmail(BirthdayRecord person)
    {
        var apiKey = Environment.GetEnvironmentVariable("SENDGRID_API_KEY");
        var fromEmail = Environment.GetEnvironmentVariable("FROM_EMAIL") ?? "noreply@company.com";
        var client = new SendGridClient(apiKey);

        var message = new SendGridMessage();
        message.From = new EmailAddress(fromEmail, "Birthday Notifications");
        message.Subject = $"¡Feliz Cumpleaños {person.Name}!";

        var htmlContent = $@"
            <html>
                <body>
                    <h1>¡Feliz Cumpleaños {person.Name}!</h1>
                    <p>Esperamos que tengas un día maravilloso lleno de alegría y felicidad.</p>
                    <p>¡Que todos tus deseos se hagan realidad!</p>
                    <br/>
                    <p>Saludos,<br/>El equipo</p>
                </body>
            </html>";

        message.AddContent(MimeType.Html, htmlContent);
        message.AddTo(new EmailAddress(person.Email, person.Name));

        var response = await client.SendEmailAsync(message);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError("Error al enviar correo a {email}. Status: {status}",
                person.Email, response.StatusCode);
        }
    }
}

public record BirthdayRecord(string Name, DateTime Birthday, string Email);