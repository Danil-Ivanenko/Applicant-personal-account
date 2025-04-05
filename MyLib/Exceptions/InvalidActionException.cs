using Microsoft.AspNetCore.Http;

namespace University.Exceptions
{
    public class InvalidActionException : CustomException
    {
        public InvalidActionException(string error, string message) :
            base(StatusCodes.Status400BadRequest, error, message)
        {
        }
    }
}
