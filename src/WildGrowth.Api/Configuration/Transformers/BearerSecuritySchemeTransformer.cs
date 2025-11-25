using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace WildGrowth.Configuration.Transformers;

/// <summary>
///     Transforms an OpenAPI document to include a "Bearer" security scheme if it is supported by the authentication scheme provider.
/// </summary>
public class BearerSecuritySchemeTransformer(IAuthenticationSchemeProvider authenticationSchemeProvider) : IOpenApiDocumentTransformer
{
    /// <summary>
    ///     Transforms the provided OpenAPI document by adding security schemes based on the available authentication schemes.
    /// </summary>
    /// <param name="document">The OpenAPI document to be transformed. Cannot be null.</param>
    /// <param name="context">The context for the transformation, providing additional metadata. Cannot be null.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> to cancel the operation.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public async Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        var authenticationSchemes = await authenticationSchemeProvider.GetAllSchemesAsync();

        if (authenticationSchemes.Any(authScheme => authScheme.Name == Microsoft.Identity.Web.Constants.Bearer))
        {
            var securitySchema =
                new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.OAuth2,
                    Scheme = Microsoft.Identity.Web.Constants.Bearer,
                    BearerFormat = "JWT",
                    Flows = new OpenApiOAuthFlows
                    {
                        AuthorizationCode = new OpenApiOAuthFlow()
                    }
                };

            var securityRequirement = new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference(Microsoft.Identity.Web.Constants.Bearer, document)] = []
            };
            document.Security = [securityRequirement];
            document.Components = new OpenApiComponents
            {
                SecuritySchemes = new Dictionary<string, IOpenApiSecurityScheme>
                {
                    {
                        Microsoft.Identity.Web.Constants.Bearer, securitySchema
                    }
                }
            };
        }
    }
}
