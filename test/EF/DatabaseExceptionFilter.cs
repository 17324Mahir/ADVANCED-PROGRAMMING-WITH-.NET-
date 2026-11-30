using Azure.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace MyFirstWebAPI.EF
{
    public class DatabaseExceptionFilter : ActionFilterAttribute
    {
        private readonly IConfiguration _configuration;

        public DatabaseExceptionFilter(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public override void OnActionExecuted(ActionExecutedContext context)
        {
            if (context.Exception == null || context.ExceptionHandled || context.Controller is not ControllerBase controller)
            {
                return;
            }

            // The students table has no concurrency token. Zero affected rows means the student was deleted.
            if (context.Exception is DbUpdateConcurrencyException)
            {
                context.Result = controller.NotFound();
                context.ExceptionHandled = true;
                return;
            }

            var detail = GetRecoveryStep(context.Exception);
            if (detail == null)
            {
                return;
            }

            const int status = StatusCodes.Status503ServiceUnavailable;
            if (controller is Controller page)
            {
                var view = page.View("DatabaseUnavailable", detail);
                view.StatusCode = status;
                context.Result = view;
            }
            else
            {
                context.Result = controller.Problem(detail, statusCode: status, title: "Database unavailable");
            }
            context.ExceptionHandled = true;
        }

        private string? GetRecoveryStep(Exception exception)
        {
            var connectionString = _configuration.GetConnectionString("DefaultConnection");
            if (exception is InvalidOperationException && string.IsNullOrWhiteSpace(connectionString))
            {
                return "Set ConnectionStrings:DefaultConnection in this project's user secrets, then restart the app.";
            }

            if (exception is ArgumentException)
            {
                try
                {
                    new SqlConnectionStringBuilder(connectionString);
                }
                catch (ArgumentException)
                {
                    return "Check the format of ConnectionStrings:DefaultConnection in your user secrets.";
                }
            }

            for (Exception? error = exception; error != null; error = error.InnerException)
            {
                if (error is AuthenticationFailedException || error is SqlException { Number: 18456 })
                {
                    return "Run az login with the account that has permission to access this database, then try again.";
                }

                if (error is SqlException sql)
                {
                    switch (sql.Number)
                    {
                        case 40615:
                            return "In the Azure portal, open the SQL server's Networking settings and allow your current client IPv4 address.";
                        case 208:
                            return "Check the configured database and apply the project's EF Core migration to create the students table.";
                        case 40613:
                            return "Azure SQL is temporarily unavailable. A paused database may take a moment to resume. Try again shortly.";
                    }
                }

                if (error is TimeoutException || error is SqlException { IsTransient: true }
                    || error is SqlException { Number: -2 or -1 or 0 or 2 or 20 or 53 or 64 or 258 or 4060 or 11001 })
                {
                    return "Check the Azure SQL server name, database name and network connection, then try again.";
                }
            }
            return null;
        }
    }
}
