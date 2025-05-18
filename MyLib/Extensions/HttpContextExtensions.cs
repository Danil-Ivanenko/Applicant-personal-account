using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using MyLib.Constants;
using MyLib.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyLib.Extensions
{
    public static class HttpContextExtensions
    {
        public static string getToken(this HttpContext context)
        {
            var token = context.GetTokenAsync("access_token").Result;
            if(token == null)
            {
                throw new CredentialsException(ErrorTitles.UNAUTHORIZED, ErrorMessages.INVALID_CREDENTIALS);
            }
            return token;
        }
    }
}
