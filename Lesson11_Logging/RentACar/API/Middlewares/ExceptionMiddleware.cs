using API.Common;
using Core.Exceptions;

namespace API.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            context.Response.ContentType = "application/json";

            int statusCode;

            switch (ex)
            {
                case NotFoundException:
                    statusCode = StatusCodes.Status404NotFound;
                    break;

                case ConflictException:
                    statusCode = StatusCodes.Status409Conflict;
                    break;

                case ValidationException:
                    statusCode = StatusCodes.Status400BadRequest;
                    break;

                //לדוגמא: לא הצלחנו לגשת למסד הנתונים
                default:
                    statusCode = StatusCodes.Status500InternalServerError;
                    break;
            }
            //var statusCode = ex switch
            //{
            //    NotFoundException => StatusCodes.Status404NotFound,
            //    ConflictException => StatusCodes.Status409Conflict,
            //    ValidationException => StatusCodes.Status400BadRequest,
            //    _ => StatusCodes.Status500InternalServerError
            //};

            context.Response.StatusCode = statusCode;

            var response = new ErrorResponse
            {
                Status = statusCode,
                Message = ex.Message,
                TraceId = context.TraceIdentifier
            };

            return context.Response.WriteAsJsonAsync(response);
        }
    }
}
