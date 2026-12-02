using LibraryProject.API.Common;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace LibraryProject.API.Middleware
{
    /// <summary>
    /// Global exception handler middleware.
    /// — Parses Oracle ORA-2xxxx errors (RAISE_APPLICATION_ERROR) → 400 Bad Request
    /// — Parses Oracle ORA-00001 unique constraint           → 409 Conflict
    /// — Parses Oracle ORA-02291 FK / ORA-02292 FK child     → 400 Bad Request
    /// — ArgumentException / InvalidOperationException        → 400 Bad Request
    /// — Everything else                                      → 500 Internal Server Error
    /// All responses use the standard ApiResponse envelope.
    /// </summary>
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate   _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        // ORA-20001: message text\nORA-... (stop at next ORA- line or end)
        private static readonly Regex _oraCustomMsg = new(
            @"ORA-2\d{4}:\s*(.+?)(?:\nORA-|\s*at\s|\Z)",
            RegexOptions.Singleline | RegexOptions.Compiled);

        private static readonly Regex _oraNumber = new(
            @"ORA-(\d+)", RegexOptions.Compiled);

        public GlobalExceptionMiddleware(RequestDelegate next,
            ILogger<GlobalExceptionMiddleware> logger)
        {
            _next   = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception on {Method} {Path}",
                    context.Request.Method, context.Request.Path);

                await HandleExceptionAsync(context, ex);
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            context.Response.ContentType = "application/json";

            var (statusCode, message) = Classify(ex);

            context.Response.StatusCode = statusCode;

            var response = ApiResponse.Fail(message);
            var json     = JsonSerializer.Serialize(response,
                new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

            await context.Response.WriteAsync(json);
        }

        // ─────────────────────────────────────────────────────────────────────
        private static (int statusCode, string message) Classify(Exception ex)
        {
            var typeName = ex.GetType().FullName ?? string.Empty;

            // ── Oracle exceptions (detected by type name — no extra package ref needed) ──
            if (typeName.Contains("Oracle") && typeName.Contains("Exception"))
            {
                var rawMsg    = ex.Message;
                var numMatch  = _oraNumber.Match(rawMsg);
                var oraNumber = numMatch.Success ? int.Parse(numMatch.Groups[1].Value) : 0;

                // RAISE_APPLICATION_ERROR range: ORA-20000 .. ORA-20999
                if (oraNumber >= 20000 && oraNumber <= 20999)
                {
                    var friendly = ExtractOraCustomMessage(rawMsg);
                    return (StatusCodes.Status400BadRequest, friendly);
                }

                // ORA-00001: unique constraint violated → 409 Conflict
                if (oraNumber == 1)
                    return (StatusCodes.Status409Conflict,
                        "A record with the same unique value already exists.");

                // ORA-02291: FK constraint violated (parent key not found)
                if (oraNumber == 2291)
                    return (StatusCodes.Status400BadRequest,
                        "Referenced record does not exist (foreign key constraint).");

                // ORA-02292: FK child records exist → cannot delete parent
                if (oraNumber == 2292)
                    return (StatusCodes.Status409Conflict,
                        "Cannot delete this record because it is referenced by other records.");

                // ORA-01400: cannot insert NULL
                if (oraNumber == 1400)
                    return (StatusCodes.Status400BadRequest,
                        "A required field value is missing.");

                // Other Oracle errors
                return (StatusCodes.Status500InternalServerError,
                    "A database error occurred. Please try again later.");
            }

            // ── Application-level exceptions ───────────────────────────────────
            if (ex is ArgumentException or ArgumentNullException)
                return (StatusCodes.Status400BadRequest, ex.Message);

            if (ex is InvalidOperationException)
                return (StatusCodes.Status400BadRequest, ex.Message);

            if (ex is UnauthorizedAccessException)
                return (StatusCodes.Status401Unauthorized, ex.Message);

            if (ex is KeyNotFoundException)
                return (StatusCodes.Status404NotFound, ex.Message);

            // ── Fallback ───────────────────────────────────────────────────────
            return (StatusCodes.Status500InternalServerError,
                "An unexpected error occurred. Please try again later.");
        }

        /// <summary>
        /// Extracts the user-friendly text from an ORA-2xxxx message.
        /// Oracle format: "ORA-20001: Your custom message here\nORA-06512: at ..."
        /// </summary>
        private static string ExtractOraCustomMessage(string rawMessage)
        {
            var match = _oraCustomMsg.Match(rawMessage);
            if (match.Success)
                return match.Groups[1].Value.Trim();

            // Fallback: grab first line after first colon
            var colonIdx = rawMessage.IndexOf(':');
            if (colonIdx >= 0 && colonIdx < rawMessage.Length - 1)
            {
                var after = rawMessage[(colonIdx + 1)..].Split('\n')[0].Trim();
                if (!string.IsNullOrEmpty(after))
                    return after;
            }

            return "A business rule violation occurred.";
        }
    }

    // Extension method for clean registration in Program.cs
    public static class GlobalExceptionMiddlewareExtensions
    {
        public static IApplicationBuilder UseGlobalExceptionHandler(
            this IApplicationBuilder app) =>
            app.UseMiddleware<GlobalExceptionMiddleware>();
    }
}

