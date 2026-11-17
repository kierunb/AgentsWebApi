namespace AgentsWebApi.Extensions;

public static class WebApiExtensions
{
    extension(WebApplicationBuilder builder)
    {
        public void AddOpenApiServices()
        {
            builder.Services.AddOpenApi();
            builder.Services.AddValidation();
        }

        public void AddCorsServices()
        {
            builder.Services.AddCors(options =>
            {
                options.AddPolicy(
                    name: "allowAllPolicy",
                    policy =>
                    {
                        policy.WithOrigins("*").AllowAnyHeader().AllowAnyMethod();
                    }
                );
            });
        }
    }
}
