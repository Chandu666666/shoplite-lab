namespace ShopLite.Web.Services;

public class ThrowingMailer : IMailer
{
    public Task SendAsync(string to, string body)
    {
        throw new InvalidOperationException(
            "Mail host unreachable");
    }
}
