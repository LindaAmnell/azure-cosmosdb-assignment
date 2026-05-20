using System.Net;
using System.Net.Mail;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using mini_api.Data.Entities;

namespace CRM.Function;

public class CustomerNotificationFunction
{
    private readonly ILogger<CustomerNotificationFunction> _logger;

    public CustomerNotificationFunction(ILogger<CustomerNotificationFunction> logger)
    {
        _logger = logger;
    }

    [Function("CustomerNotificationFunction")]
    public async Task Run([CosmosDBTrigger(
        databaseName: "CRMDatabase",
        containerName: "Customers",
        Connection = "CosmosDBConnection",
        LeaseContainerName = "leases",
        CreateLeaseContainerIfNotExists = true)] 
        IReadOnlyList<Customer> customers)
    {
        if (customers == null || customers.Count == 0)
            return;

            foreach (var customer in customers)
            {
                if (customer.SalesPerson == null || string.IsNullOrWhiteSpace(customer.SalesPerson.Email))
                    continue;
                _logger.LogInformation("FUNCTION TRIGGERED");
                 await SendEmailAsync(customer);

                _logger.LogInformation($"Email sent to {customer.SalesPerson.Email}");
            }
        
    }

    private async Task SendEmailAsync(Customer customer) {
        var host = Environment.GetEnvironmentVariable("Mailtrap:Host");
        var port = int.Parse(Environment.GetEnvironmentVariable("Mailtrap:Port")!);
        var user = Environment.GetEnvironmentVariable("Mailtrap:User");
        var pass = Environment.GetEnvironmentVariable("Mailtrap:Pass");
     


        var subject = $"New customer: {customer.Name}";

        var body =
            $"Hey {customer.SalesPerson.Name}!\n\n" +
            $"You are responsible for this customer:\n\n" +
            $"Name: {customer.Name}\n" +
            $"Title: {customer.Title}\n" +
            $"Phone: {customer.Phone}\n" +
            $"Email: {customer.Email}\n" +
            $"Address: {customer.Address}\n\n" +
            $"Best regards\nCRM System";

        using var client = new SmtpClient(host, port)
        {
            Credentials = new NetworkCredential(user, pass),
            EnableSsl = true
        };

        var message = new MailMessage("crm@system.com",
            customer.SalesPerson.Email,
            subject,
            body);

        _logger.LogInformation($"Host: {host}");
        _logger.LogInformation($"Port: {port}");
        _logger.LogInformation($"User exists: {!string.IsNullOrWhiteSpace(user)}");
        _logger.LogInformation($"Pass exists: {!string.IsNullOrWhiteSpace(pass)}");
        _logger.LogInformation($"To: {customer.SalesPerson.Email}");


        await client.SendMailAsync(message);

    }
}

