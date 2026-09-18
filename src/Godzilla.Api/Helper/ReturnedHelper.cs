namespace Godzilla.Api.Helper
{
    public static class Resturned
    {
        public static object Ret(
            dynamic? dados = null,
            string? message = "Ok",
            int? status = 200
        )
        {
            return new
            {
                error = (status > 399) ? true : false,
                message = message,
                status = status,
                dados = dados
            };
        }
    }
}