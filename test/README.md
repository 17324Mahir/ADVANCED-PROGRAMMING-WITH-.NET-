# MyFirstWebAPI

This .NET 10 project reads and writes student records in Azure SQL Database. The student page follows the course's MVC example. The JSON API uses the same table to demonstrate the DTO pattern from the Web API lesson. [Course MVC example](https://github.com/hamid-aiub/.Net_B_Fall_26-27/tree/main/Code_First_B) · [Course Web API example](https://github.com/hamid-aiub/.Net_B_Fall_26-27/tree/main/IntroToWebApi_B)

## Run the repaired project on this Mac

Open a terminal in the folder containing `MyFirstWebAPI.csproj` and run the command below. Keep that terminal open while using the app. The development profile reads the Azure SQL connection from .NET user secrets.

```sh
dotnet run --launch-profile http
```

Open the database check in Chrome. A successful response looks like `{"status":"connected","database":"MyFirstWebAPI"}`. The home page also links to the student table and the JSON response. [Database check](http://localhost:5184/api/database) · [Student page](http://localhost:5184/Student) · [Student JSON](http://localhost:5184/api/students)

## Connect a fresh checkout to your own Azure SQL database

1. In Chrome, open the Azure portal and search for **SQL databases**. Select your practice database, or use **Create** if you need a new one. For a free-tier database, select the free offer if your subscription is eligible and choose to pause at the free limit. Review the cost shown before creating it. [Azure SQL setup](https://learn.microsoft.com/en-us/azure/azure-sql/database/free-tier?view=azuresql)
2. On the database **Overview** page, copy the database name and server name. For this Entra sign-in setup, use an account with permission to create tables in the practice database. For a new practice server, you can select your account as its Microsoft Entra administrator.
3. Open the logical SQL server's **Networking** settings. Under public access for **Selected networks**, allow your current client IPv4 address and save. A home or campus network can assign a different address later.
4. In the project directory, sign in and save the connection string below. Replace `YOUR_SERVER` with the server name before `.database.windows.net`, and replace `YOUR_DATABASE` with the database name from Overview.

```sh
az login
dotnet user-secrets set 'ConnectionStrings:DefaultConnection' 'Server=tcp:YOUR_SERVER.database.windows.net,1433;Database=YOUR_DATABASE;Authentication=Active Directory Default;Encrypt=True;TrustServerCertificate=False;Connect Timeout=30'
```

5. Restore the project's EF Core tool and apply the existing migration. It creates the `students` table and inserts the sample student. EF records which migrations it has applied.

```sh
dotnet tool restore
ASPNETCORE_ENVIRONMENT=Development dotnet ef database update
dotnet run --launch-profile http
```

6. In Chrome, open your database's **Query editor**, sign in with Microsoft Entra, and run this query. Compare the rows to the student page. [Azure portal query editor](https://learn.microsoft.com/en-us/azure/azure-sql/database/connect-query-portal?view=azuresql)

```sql
SELECT id, name, department, email
FROM dbo.students
ORDER BY name, id;
```

## How one request reaches the database

When you open `GET /api/students`, ASP.NET Core routes the request to `GetAll` in `Controllers/StudentsApiController.cs`. That action queries `AppDbContext.Students`. EF Core translates the query to SQL and selects the four fields defined in `Models/StudentListItem.cs`. ASP.NET Core sends those fields back as JSON.

A DTO (data transfer object) defines the fields a request accepts or a response returns. For example, `DTOs/CreateStudentDto.cs` accepts a password when creating a student. The entity in `Models/Student.cs` stores the password hash. The response DTO contains only the ID, name, department, and email.

| Method | Path | What it does |
| --- | --- | --- |
| GET | `/api/students` | Lists students |
| GET | `/api/students/{id}` | Reads one student |
| POST | `/api/students` | Accepts name, email, password, and optional department. Returns 201 with the new ID and a Location header |
| PUT | `/api/students/{id}` | Replaces the profile fields using name, email, and optional department. Keeps the password and returns 204 |
| DELETE | `/api/students/{id}` | Removes the student and returns 204 |

The MVC student page also has two course-example actions. **Update** sets the selected student's department to `CNCS`. **Delete** removes the selected row from Azure SQL. Use a practice student to try either button.

If the database check returns 503, read its `detail` field. It gives the next step for a blocked address, an expired sign-in, or a missing connection setting. Azure SQL can also take a moment to resume after being idle.
