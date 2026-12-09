namespace EmployeeManagementApi;

class Program
{
    public static void Main(string[] args)
    {

        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();
        builder.Services.AddControllers();

        //the below line is equivalent to : builder.Services.AddSingleton<IExceptionHandler, GlobalExceptionHandler>();
        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
        builder.Services.AddProblemDetails();

        builder.Services.AddScoped<IEmployeeService, EmployeeService>();
        builder.Services.AddSingleton<IEmployeeRepository, EmployeeRepository>();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }
        #region Middleware
        app.UseExceptionHandler();
        app.UseHttpsRedirection();
        app.Use(async (httpContext, next) =>
        {
            Console.WriteLine($"Request Method: {httpContext.Request.Method}");
            Console.WriteLine($"Request Path: {httpContext.Request.Path}");
            //This awaits the current delegate for the next task/delegate in the HTTP pipeline to complete. The control is restored once the next task/delegate is completed.
            await next();
            Console.WriteLine($"Request processing completed");

        });
        #endregion Middleware
        #region Routing

        #region Minimal API design

        app.MapGet("/hello", () =>
        {
            var jsonObj = new
            {
                message = "Welcome to Employee Management API",
                version = "1.0.0"
            };
            return Results.Ok(jsonObj);
        });

        // app.MapGet("/test-exception", () =>
        // {
        //     throw new InvalidOperationException("Simulated internal application failure.");
        // });

        // app.MapGet("/employees", () =>
        // {
        //     return Results.Ok(_lstEmployees);
        // });

        #endregion Minimal API design

        #region Controller API design

        app.MapControllers();

        #endregion Controller API design

        #endregion Routing

        app.Run();
    }
}
//lsof -nP -iTCP:5210 -sTCP:LISTEN
