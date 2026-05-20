var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Root path");
app.MapGet("/downloads", () => "Downloads path");
app.MapPut("/", () => "This is a put");
app.MapDelete("/", () => "This is a delete");
app.MapPost("/", () => "This is a post");

app.Run();
