using System.Net;

namespace lng_api.Exceptions
{
    public class BaseException : Exception
    {
        public HttpStatusCode ErrCode { get; set; }

        public BaseException(HttpStatusCode errorCode, string details = null, Exception ex = null, ILogger logger = null) : base(errorCode.ToString() + ": " + details, ex)
        {
            if (logger != null)
            {
                logger.LogError(Message);
            }
            ErrCode = errorCode;
        }
    }
}
