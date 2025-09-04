using System.Diagnostics;
using System.Text;

namespace CatalogOrder.Api.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var requestId = Guid.NewGuid().ToString();
        
        // Log the incoming request
        await LogRequestAsync(context, requestId);

        // Capture the original response body stream
        var originalBodyStream = context.Response.Body;
        
        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        try
        {
            // Call the next middleware in the pipeline
            await _next(context);
            
            stopwatch.Stop();
            
            // Log the response
            await LogResponseAsync(context, requestId, stopwatch.ElapsedMilliseconds, responseBody);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            
            // Log the error
            _logger.LogError(ex, 
                "Request {RequestId} failed after {ElapsedMs}ms - {Method} {Path} - Error: {ErrorMessage}",
                requestId, stopwatch.ElapsedMilliseconds, context.Request.Method, context.Request.Path, ex.Message);
            
            throw;
        }
        finally
        {
            // Copy the response back to the original stream
            responseBody.Seek(0, SeekOrigin.Begin);
            await responseBody.CopyToAsync(originalBodyStream);
        }
    }

    private async Task LogRequestAsync(HttpContext context, string requestId)
    {
        var request = context.Request;
        
        // Read request body for POST/PUT requests
        string requestBody = "";
        if (request.ContentLength > 0 && 
            (request.Method == "POST" || request.Method == "PUT" || request.Method == "PATCH"))
        {
            request.EnableBuffering();
            var buffer = new byte[Convert.ToInt32(request.ContentLength)];
            await request.Body.ReadAsync(buffer, 0, buffer.Length);
            requestBody = Encoding.UTF8.GetString(buffer);
            request.Body.Position = 0; // Reset position for the next middleware
        }

        _logger.LogInformation(
            "📥 Request {RequestId} started - {Method} {Protocol} {Path}{QueryString} from {RemoteIp} | ContentType: {ContentType} | ContentLength: {ContentLength}",
            requestId,
            request.Method,
            request.Protocol,
            request.Path,
            request.QueryString,
            context.Connection.RemoteIpAddress,
            request.ContentType ?? "N/A",
            request.ContentLength ?? 0);

        // Log headers (excluding sensitive ones)
        var headers = request.Headers
            .Where(h => !IsSensitiveHeader(h.Key))
            .ToDictionary(h => h.Key, h => string.Join(", ", h.Value.ToArray()));
        
        if (headers.Any())
        {
            _logger.LogDebug("Request {RequestId} Headers: {@Headers}", requestId, headers);
        }

        // Log request body for non-GET requests (be careful with sensitive data)
        if (!string.IsNullOrEmpty(requestBody) && !ContainsSensitiveData(requestBody))
        {
            _logger.LogDebug("Request {RequestId} Body: {RequestBody}", requestId, requestBody);
        }
    }

    private async Task LogResponseAsync(HttpContext context, string requestId, long elapsedMs, MemoryStream responseBody)
    {
        var response = context.Response;
        
        // Read response body
        responseBody.Seek(0, SeekOrigin.Begin);
        var responseBodyText = await new StreamReader(responseBody).ReadToEndAsync();
        responseBody.Seek(0, SeekOrigin.Begin);

        var logLevel = response.StatusCode >= 400 ? LogLevel.Warning : LogLevel.Information;
        var statusEmoji = GetStatusEmoji(response.StatusCode);

        _logger.Log(logLevel,
            "{StatusEmoji} Request {RequestId} completed in {ElapsedMs}ms - {Method} {Path} responded {StatusCode} | ContentType: {ContentType} | ContentLength: {ContentLength}",
            statusEmoji,
            requestId,
            elapsedMs,
            context.Request.Method,
            context.Request.Path,
            response.StatusCode,
            response.ContentType ?? "N/A",
            response.ContentLength ?? responseBodyText.Length);

        // Log response body for errors or debug level
        if (response.StatusCode >= 400 || _logger.IsEnabled(LogLevel.Debug))
        {
            if (!string.IsNullOrEmpty(responseBodyText) && responseBodyText.Length < 1000) // Limit size
            {
                _logger.LogDebug("Response {RequestId} Body: {ResponseBody}", requestId, responseBodyText);
            }
        }
    }

    private static bool IsSensitiveHeader(string headerName)
    {
        var sensitiveHeaders = new[] { "authorization", "cookie", "x-api-key", "x-auth-token" };
        return sensitiveHeaders.Contains(headerName.ToLowerInvariant());
    }

    private static bool ContainsSensitiveData(string requestBody)
    {
        var sensitiveKeywords = new[] { "password", "token", "secret", "key", "authorization" };
        return sensitiveKeywords.Any(keyword => requestBody.ToLowerInvariant().Contains(keyword));
    }

    private static string GetStatusEmoji(int statusCode)
    {
        return statusCode switch
        {
            >= 200 and < 300 => "✅",
            >= 300 and < 400 => "🔄",
            >= 400 and < 500 => "⚠️",
            >= 500 => "❌",
            _ => "ℹ️"
        };
    }
}
