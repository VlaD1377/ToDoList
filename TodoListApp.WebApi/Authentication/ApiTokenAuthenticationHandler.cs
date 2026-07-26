using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace TodoListApp.WebApi.Authentication
{
    /// <summary>
    /// Handles simple bearer token authentication for the Web API.
    /// </summary>
    public class ApiTokenAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        private const string SchemeName = "Bearer";
        private const string TokenSectionName = "ApiAuthentication:Token";

        private readonly IConfiguration configuration;

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiTokenAuthenticationHandler"/> class.
        /// </summary>
        public ApiTokenAuthenticationHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            IConfiguration configuration)
            : base(options, logger, encoder)
        {
            this.configuration = configuration;
        }

        /// <inheritdoc/>
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            string? expectedToken = this.configuration[TokenSectionName];

            if (string.IsNullOrWhiteSpace(expectedToken))
            {
                return Task.FromResult(AuthenticateResult.Fail("API token is not configured."));
            }

            string? authorizationHeader = this.Request.Headers.Authorization;

            if (string.IsNullOrWhiteSpace(authorizationHeader) ||
                !authorizationHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                return Task.FromResult(AuthenticateResult.Fail("Authorization header is missing."));
            }

            string actualToken = authorizationHeader["Bearer ".Length..].Trim();

            if (!string.Equals(actualToken, expectedToken, StringComparison.Ordinal))
            {
                return Task.FromResult(AuthenticateResult.Fail("Invalid API token."));
            }

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, "TodoListApp.WebApp"),
            };

            var identity = new ClaimsIdentity(claims, SchemeName);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, SchemeName);

            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
    }
}
