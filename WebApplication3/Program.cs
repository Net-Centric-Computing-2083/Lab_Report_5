var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () =>
{
    var html = @"
<h1>Welcome to ASP.NET Core</h1>

<h2>.NET Platforms</h2>
<ul>
    <li>.NET Framework</li>
    <li>.NET Core</li>
    <li>Mono</li>
</ul>

<h2>ASP.NET Technologies</h2>
<ul>
    <li>ASP.NET Web Forms</li>
    <li>ASP.NET MVC</li>
    <li>ASP.NET Core</li>
</ul>

<p>Status: Application executed successfully.</p>
";

    return Results.Content(html, "text/html");
});

app.Run();   