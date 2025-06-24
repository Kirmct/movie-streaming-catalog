using MovieStreaming.Catalog.Api.Extensions.String;
using System.Text.Json;

namespace MovieStreaming.Catalog.Api.Configurations.Policies;

public class JsonSnakeCasePolicy : JsonNamingPolicy
{
    public override string ConvertName(string name)
        => name.ToSnakeCase();
}
