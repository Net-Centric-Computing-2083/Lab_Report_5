using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () =>
{
    var html = @"
<h1>Welcome to ASP.NET Core </h1>
<h2>Aakriti Dhungana 80010911 </h2>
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
";

    return Results.Content(html, "text/html");
});

app.Run();