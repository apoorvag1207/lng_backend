namespace lng_api.Commons.Utils
{
    public static class LogExtensions
    {
        public static void LogErrorExt(this ILogger logger, Exception exception, string methodName, Dictionary<string, string> methodParams, string details)
        {
            string msg = GetLogMessage(methodName, methodParams, details);
            logger.LogError(exception, msg);
        }

        public static void LogInformationExt(this ILogger logger, string methodName, Dictionary<string, string> methodParams, string details)
        {
            string msg = GetLogMessage(methodName, methodParams, details);
            logger.LogInformation(msg);
        }

        public static void LogWarningExt(this ILogger logger, string methodName, Dictionary<string, string> methodParams, string details)
        {
            string msg = GetLogMessage(methodName, methodParams, details);
            logger.LogWarning(msg);
        }

        public static string GetLogMessage(string methodName, Dictionary<string, string> methodParams, string details)
        {
            string methodParam = methodParams.ConvertToString();
            string msg = $"{methodName}({methodParam}): {details}";

            return msg;
        }

        public static string GetNullLog(this string paramName)
        {
            return $"{paramName} was null.";
        }

        public static string GetInvalidIntLog(this string paramName)
        {
            return $"{paramName} int was null or less than 0";
        }

        public static string GetNullOrEmptyLog(this string paramName)
        {
            return $"{paramName} was null or empty.";
        }
    }
}
