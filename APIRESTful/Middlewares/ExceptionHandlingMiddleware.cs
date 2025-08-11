using APIRESTful.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace APIRESTful.API.Middlewares
{
	public class ExceptionHandlingMiddleware
	{
		private readonly RequestDelegate _next;
		private readonly ILogger<ExceptionHandlingMiddleware> _logger;
		public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
		{
			_next = next; _logger = logger;
		}
		public async Task Invoke(HttpContext ctx)
		{
			try
			{
				await _next(ctx);
			}
			catch (DomainException dex)
			{
				ctx.Response.StatusCode = StatusCodes.Status400BadRequest;
				var problem = new ProblemDetails
				{
					Type = "https://miapi/errors/domain",
					Title = "Domain error",
					Status = StatusCodes.Status400BadRequest,
					Detail = dex.Message
				};
				await ctx.Response.WriteAsJsonAsync(problem);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Unhandled error");
				var problem = new ProblemDetails
				{
					Type = "https://miapi/errors/internal",
					Title = "Internal Server Error",
					Status = StatusCodes.Status500InternalServerError,
					Detail = "Ocurrió un error interno"
				};
				ctx.Response.StatusCode = StatusCodes.Status500InternalServerError;
				await ctx.Response.WriteAsJsonAsync(problem);
			}
		}
	}
}