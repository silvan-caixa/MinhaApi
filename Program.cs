var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/name/{nome}", (string nome) =>
{
    return Results.Ok($"Olá {nome}!");
});
app.MapGet("/banana", () => "Banana é uma fruta!!");

app.MapPost("/", (User user) =>
{
    return Results.Ok(user);
});

app.Run();

public class User
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
}
