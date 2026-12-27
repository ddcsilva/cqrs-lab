using System.Text.Json.Nodes;
using ExemploMediator.Application.Commands;
using ExemploMediator.Application.Models;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace ExemploMediator.Swagger;

public sealed class ExemploPessoaFilter : ISchemaFilter
{
    public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
    {
        if (schema is not OpenApiSchema model)
            return;

        if (context.Type == typeof(CadastraPessoaCommand))
            model.Example = JsonNode.Parse("""{"nome":"Ana Lima","idade":32,"sexo":"F"}""");
        else if (context.Type == typeof(AlteraPessoaCommand))
            model.Example = JsonNode.Parse("""{"id":1,"nome":"Ana Lima","idade":33,"sexo":"F"}""");
        else if (context.Type == typeof(Pessoa))
            model.Example = JsonNode.Parse("""{"id":1,"nome":"Ana Lima","idade":32,"sexo":"F"}""");
    }
}
