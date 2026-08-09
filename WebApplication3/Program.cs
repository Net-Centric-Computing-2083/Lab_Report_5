var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () =>
{
    string html = """
    <!DOCTYPE html>
    <html>
    <head>
        <title>Introduction to .NET</title>
        <style>
            body {
                font-family: Arial, sans-serif;
                margin: 40px;
                background-color: #f4f4f4;
            }

            .container {
                max-width: 800px;
                margin: auto;
                background-color: white;
                padding: 30px;
                border-radius: 10px;
            }

            h1 {
                color: #512bd4;
            }

            h2 {
                color: #333;
                margin-top: 25px;
            }

            li {
                margin: 8px 0;
            }

            .status {
                margin-top: 30px;
                padding: 15px;
                background-color: #e8f5e9;
                border-radius: 5px;
                color: #2e7d32;
                font-weight: bold;
            }
        </style>
    </head>

    <body>
        <div class="container">

            <h1>Welcome to ASP.NET Core</h1>

            <p>
                This application demonstrates basic information
                about the .NET platform and ASP.NET technologies.
            </p>

            <h2>.NET Platforms</h2>

            <ul>
                <li>.NET Framework</li>
                <li>.NET</li>
                <li>Mono</li>
            </ul>

            <h2>ASP.NET Technologies</h2>

            <ul>
                <li>ASP.NET Web Forms</li>
                <li>ASP.NET MVC</li>
                <li>ASP.NET Web API</li>
                <li>ASP.NET Core</li>
            </ul>

            <h2>CLR, MSIL and CLI</h2>

            <ul>
                <li>
                    <strong>CLR:</strong>
                    Common Language Runtime executes .NET programs.
                </li>

                <li>
                    <strong>MSIL:</strong>
                    Microsoft Intermediate Language is the
                    intermediate code generated after compilation.
                </li>

                <li>
                    <strong>CLI:</strong>
                    Common Language Infrastructure provides
                    specifications for executable code and
                    runtime environments.
                </li>
            </ul>

            <div class="status">
                Status: Application executed successfully
            </div>

        </div>
    </body>
    </html>
    """;

    return Results.Content(html, "text/html");
});

app.Run();