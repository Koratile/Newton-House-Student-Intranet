namespace NewtonHouse.ViewModels;

public class ErrorViewModel
{
    public string? RequestId { get; set; }
    public int StatusCode { get; set; } = 500;
    public string Title { get; set; } = "Something went wrong";
    public string Message { get; set; } = "An unexpected error occurred. Please try again, or contact the school office if the problem continues.";

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

    public static ErrorViewModel ForStatus(int statusCode, string? requestId) => statusCode switch
    {
        400 => new ErrorViewModel { StatusCode = 400, RequestId = requestId, Title = "That request didn't look right", Message = "The page may have expired. Please go back, refresh the page and try again." },
        403 => new ErrorViewModel { StatusCode = 403, RequestId = requestId, Title = "You don't have access to this page", Message = "This area is restricted. If you think you should have access, please contact the school office." },
        404 => new ErrorViewModel { StatusCode = 404, RequestId = requestId, Title = "We couldn't find that page", Message = "The link may be broken or the page may have been moved." },
        405 => new ErrorViewModel { StatusCode = 405, RequestId = requestId, Title = "That action isn't allowed", Message = "Please go back and use the buttons on the page instead." },
        429 => new ErrorViewModel { StatusCode = 429, RequestId = requestId, Title = "Too many requests", Message = "Please wait a minute and try again." },
        _ => new ErrorViewModel { StatusCode = statusCode, RequestId = requestId }
    };
}
