var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () =>
{
    return Results.Content("""
        <!DOCTYPE html>-
        <html>
        <head>
            <title>.NET Platform</title>
        </head>
        <body>
            <h2>Welcome to ASP.NET Core</h2>

            <p>
                This application demonstrates a simple ASP.NET Core web page.
            </p>

            <h3>.NET Platforms</h3>
            <ul>
                <li>.NET Framework</li>
                <li>.NET</li>
                <li>Mono</li>
            </ul>

            <h3>ASP.NET Technologies</h3>
            <ul>
                <li>Web Forms</li>
                <li>MVC</li>
                <li>Web API</li>
                <li>ASP.NET Core</li>
            </ul>

            <p>
                <b>Status:</b> Application executed successfully.
            </p>
        </body>
        </html>
        """, "text/html");
});

app.Run();