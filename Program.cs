var builder =
WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();
// Aqui entram o Swagger e os endpoints
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();


    app.UseSwaggerUI(Options =>
    {
        Options.SwaggerEndpoint(
            "/openapi/v1.json",
            "Minha API v1"
        );
    } );
   
}
var livros = new List<Livro>
{
    new(1, "Dom Casmurro", "Machado de Assis"),
    new(2, "O Cortiço", "Aluísio Azevedo")
};
var proximoId =3;
app.MapGet("/Livros", () => Results.Ok(livros));
app.MapGet("/Livros/{id}", (id) =>
{
    var livro =livros.FirstOrDefault(1 => 1.Id == id);
    return livro is null
    ?
?Results.NotFound()
:Results.Ok(Livro);
});