using System.Net;
using System.Text;

namespace LOS.CustomMiddleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate next; //stores the next middleware Pass request to next middleware
        private readonly string filepath = "Logs/exceptions.txt"; //Defines where exception logs will be stored

        public ExceptionMiddleware(RequestDelegate next)
        {
            this.next = next;
        }

        public async Task Invoke(HttpContext context) //This is the main middleware execution method, HttpContext context - Contains everything about current request.
        {
            try
            {
                await next(context); //Pass request to next middleware.
            }
            catch (Exception ex) //Catches all unhandled exceptions.
            {
                await HandleException(context, ex);
            }
        }

        private async Task HandleException(HttpContext context, Exception ex) //This method handles all error logic.
        {
            Directory.CreateDirectory("Logs");
            HttpStatusCode statusCode; //This contains all the http status code like 200,400,401,500
            string message; //Stores error message sent to client.

            switch (ex) //Checks exception type.
            {
                case ArgumentException: //Occurs when invalid method argument passed. A method received an invalid input/parameter
                    statusCode = HttpStatusCode.BadRequest; //400 Bad Request. Client sent invalid data
                    message = ex.Message;
                    break;

                case UnauthorizedAccessException: //Occurs when user has no permission.
                    statusCode = HttpStatusCode.Unauthorized; //401 Unauthorized
                    message = ex.Message;
                    break;

                case KeyNotFoundException: //Occurs when key/item not found.
                    statusCode = HttpStatusCode.NotFound; //404 Not Found
                    message = ex.Message;
                    break;

                case InvalidOperationException: //Occurs when operation is invalid in current state.
                    statusCode = HttpStatusCode.BadRequest;
                    message = ex.Message;
                    break;

                default:
                    statusCode = HttpStatusCode.InternalServerError; //500 Internal Server Error
                    message = ex.Message;
                    break;
            }
            var log = $"[{DateTime.Now}] {ex.GetType().Name}: {ex.Message}\n"; //Creates formatted log text.  [24-05-2026 10:30] NullReferenceException: Object reference not set...
            await File.AppendAllTextAsync(filepath, log, Encoding.UTF8); //Adds log into file.  Append - Adds new text without deleting old logs
            context.Response.StatusCode = (int)statusCode; //Converts enum to integer. HttpStatusCode.BadRequest → 400
            context.Response.ContentType = "application/json"; //Defines response format.
            await context.Response.WriteAsync($"{{\"error\":\"{message}\"}}"); //Sends JSON response.
        }
    }
}
