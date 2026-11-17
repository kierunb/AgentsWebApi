using AgentsWebApi.Endpoints;

namespace AgentsWebApi.Extensions;

public static class EndpointExtensions
{
    extension(IEndpointRouteBuilder app)
    {
        public void MapEndpoints()
        {
            var endpointTypes = typeof(Program)
                .Assembly.GetTypes()
                .Where(t =>
                    t is { IsClass: true, IsAbstract: false } && t.IsAssignableTo(typeof(IEndpoint))
                );

            foreach (var type in endpointTypes)
            {
                var endpoint = (IEndpoint)Activator.CreateInstance(type)!;

                endpoint.MapEndpoint(app);
            }
        }
    }
}
