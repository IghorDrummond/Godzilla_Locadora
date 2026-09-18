namespace Godzilla.Domain.Exceptions
{
    public class RegraNegocioException : Exception
    {
        public int statusCode {get;}

        public RegraNegocioException(string message, int statusCode = 403) : base(message)
        {
            this.statusCode = statusCode;
        }
    }
}