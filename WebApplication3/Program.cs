var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () =>
{
    var html = """
        <!DOCTYPE html>
        <html>
        <head>
            <title>.NET Platform Information</title>
        </head>
        <body>

        <h1>Welcome to ASP.NET Core</h1>

        <h2>.NET Platforms</h2>
        <ul>
            <li>.NET</li>
            <li>.NET Framework</li>
            <li>Mono</li>
        </ul>

        <h2>ASP.NET Technologies</h2>
        <ul>
            <li>ASP.NET Core</li>
            <li>ASP.NET MVC</li>
            <li>ASP.NET Web API</li>
        </ul>

        <h3>Status: Application executed successfully</h3>

        </body>
        </html>
        """;

    return Results.Content(html, "text/html");
});

app.Run();