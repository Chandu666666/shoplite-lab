namespace ShopLite.Web.Services
{
    public interface IMailer
    {
        Task SendAsync(string recipient, string message);
    }
}