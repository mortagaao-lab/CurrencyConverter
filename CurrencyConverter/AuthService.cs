namespace CurrencyConverter
{
    public interface IAuthService
    {
        bool Validate(string username, string password);
    }

    public class AuthService : IAuthService
    {
        private const string User = "Admin";
        private const string Pass = "123";

        public bool Validate(string username, string password)
        {
            return username == User && password == Pass;
        }
    }
}