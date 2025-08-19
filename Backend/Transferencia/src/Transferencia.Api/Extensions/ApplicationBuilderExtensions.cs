using System.Diagnostics.CodeAnalysis;

namespace API.Extensions
{
    [ExcludeFromCodeCoverage]
    public static class ApplicationBuilderExtensions
    {
        public static WebApplication UsebankmorePipeline(this WebApplication app)
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "bankmore API");
                c.RoutePrefix = string.Empty;
            });

            //app.UseHttpsRedirection();            

            return app;
        }
    }
}