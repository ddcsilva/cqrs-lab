using ExemploMediator.Repositories;
using ExemploMediator.Swagger;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddMediatR(options => options.RegisterServicesFromAssemblyContaining<Program>());
builder.Services.AddSingleton<IPessoaRepository, PessoaRepository>();
builder.Services.AddSwaggerGen(options =>
{
    options.SchemaFilter<ExemploPessoaFilter>();
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Cadastro de pessoas",
        Version = "v1",
        Description = "Exemplo de CQRS com MediatR. Comece pelo POST e use o ID retornado nas demais operações. Os dados ficam em memória."
    });
});

var app = builder.Build();
app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.DocumentTitle = "Pessoas · CQRS com MediatR";
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Pessoas v1");
        options.EnableTryItOutByDefault();
    });
    app.MapGet("/", () => Results.Redirect("/swagger/")).ExcludeFromDescription();
}
else
{
    app.UseHttpsRedirection();
}

app.MapControllers();
app.Run();

public partial class Program;
