var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Olá, Mundo!!!");

app.MapPost("/login", (MinimalApi.DTO.LoginDTO loginDTO) =>
{
    if (loginDTO.Email == "admin@admin.com" && loginDTO.Senha == "123456")
        return Results.Ok("Logado com sucesso!!");
    else
        return Results.Unauthorized();
});

app.Run();