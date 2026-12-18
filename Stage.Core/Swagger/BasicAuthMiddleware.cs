    using System.Text;

    public class BasicAuthMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly string _username;
        private readonly string _password;

        public BasicAuthMiddleware(RequestDelegate next, IConfiguration config)
        {
            _next = next;
            _username = config["SwaggerAuth:Username"];
            _password = config["SwaggerAuth:Password"];
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Swagger is public when no credentials are configured (demo mode)
            var enabled = !string.IsNullOrEmpty(_username) && !string.IsNullOrEmpty(_password);
            if (enabled && context.Request.Path.StartsWithSegments("/swagger"))
            {
                string authHeader = context.Request.Headers["Authorization"];

                if (authHeader != null && authHeader.StartsWith("Basic "))
                {
                    // Extract credentials from the Authorization header
                    var encodedUsernamePassword = authHeader.Substring("Basic ".Length).Trim();
                    var decodedUsernamePassword = Encoding.UTF8.GetString(Convert.FromBase64String(encodedUsernamePassword));
                    var usernamePasswordArray = decodedUsernamePassword.Split(':');
                    var username = usernamePasswordArray[0];
                    var password = usernamePasswordArray[1];

                    // Check if credentials match
                    if (username == _username && password == _password)
                    {
                        await _next(context); // User is authenticated, continue
                        return;
                    }
                }

                // If authentication fails, return 401 Unauthorized
                context.Response.Headers["WWW-Authenticate"] = "Basic realm=\"Swagger\"";
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("Unauthorized access. Please provide valid Swagger credentials.");
            }
            else
            {
                await _next(context);
            }
        }
    }