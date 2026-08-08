var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => Results.Content(GetHtmlContent(), "text/html"));

app.Run();

static string GetHtmlContent()
{
    return """
    <!DOCTYPE html>
    <html lang="en">
    <head>
        <meta charset="UTF-8">
        <title>.NET Platform Info</title>
        <style>
            body { font-family: Arial, sans-serif; margin: 40px; }
            h2 { color: #512BD4; }
            h3 { color: #2b2b2b; }
            li { margin-bottom: 4px; }
        </style>
    </head>
    <body>
        <h2>Welcome to ASP.NET Core</h2>
        <p>This application demonstrates a simple ASP.NET Core web page.</p>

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

        <p><b>Status:</b> Application executed successfully.</p>
    </body>
    </html>
    """;
}