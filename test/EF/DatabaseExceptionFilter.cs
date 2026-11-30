using Azure.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Data.SqlClient;

namespace MyFirstWebAPI.EF;

public class DatabaseExceptionFilter(IConfiguration configuration) : ActionFilterAttribute
{
    public override void OnActionExecuted(ActionExecutedContext context)
    {
        if (context.Exception is null || context.ExceptionHandled || context.Controller is not ControllerBase controller)
            return;

        var detail = GetRecoveryStep(context.Exception);
        if (detail is null)
            return;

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
        if (exception is InvalidOperationException &&
            string.IsNullOrWhiteSpace(configuration.GetConnectionString("DefaultConnection")))
            return "Set ConnectionStrings:DefaultConnection in this project's user secrets, then restart the app.";

        if (exception is ArgumentException)
        {
            try { _ = new SqlConnectionStringBuilder(configuration.GetConnectionString("DefaultConnection")); }
            catch (ArgumentException) { return "Check the format of ConnectionStrings:DefaultConnection in your user secrets."; }
        }

        for (Exception? error = exception; error is not null; error = error.InnerException)
        {
            switch (error)
            {
                case SqlException { Number: 40615 }:
                    return "In the Azure portal, open the SQL server's Networking settings and allow your current client IPv4 address.";
                case SqlException { Number: 208 }:
                    return "Check the configured database and apply the project's EF Core migration to create the students table.";
                case SqlException { Number: 40613 }:
                    return "Azure SQL is temporarily unavailable. A paused database may take a moment to resume. Try again shortly.";
                case AuthenticationFailedException:
                case SqlException { Number: 18456 }:
                    return "Run az login with the account that has permission to access this database, then try again.";
                case TimeoutException:
                case SqlException { IsTransient: true }:
                case SqlException { Number: -2 or -1 or 0 or 2 or 20 or 53 or 64 or 258 or 4060 or 11001 }:
                    return "Check the Azure SQL server name, database name and network connection, then try again.";
            }
        }
        return null;
    }
}
