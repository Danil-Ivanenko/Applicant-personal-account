using Microsoft.AspNetCore.Http;

namespace University.Exceptions
{
    public class CredentialsException : CustomException
    {
        public CredentialsException(string error, string message) :
            base(StatusCodes.Status400BadRequest, error, message)
        {
        }
    }
}
