namespace ShopLite.Web.Services;

// Deliberately concrete dependency for the Session 1 tight-coupling discussion.
// Safe teaching stub: it writes to the console and never sends real email.
public class SmtpMailer(string host) : IMailer
{
    public Task SendAsync(string recipient, string message)
    {
        Console.WriteLine($"[DEMO EMAIL via {host}] To: {recipient} | {message}");
        return Task.CompletedTask;
    }
}
