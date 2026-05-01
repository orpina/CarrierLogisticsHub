namespace CarrierLogisticsHub.Application.Common.Models;

/// <summary>
/// Extension methods for Result types
/// </summary>
public static class ResultExtensions
{
    /// <summary>
    /// Gets a formatted error message from the Result, handling both single Error and multiple Errors
    /// </summary>
    /// <param name="result">The result object</param>
    /// <param name="defaultMessage">Default message if no errors are present</param>
    /// <returns>A formatted error message</returns>
    public static string GetErrorMessage(this Result result, string defaultMessage = "An error occurred")
    {
        if (!string.IsNullOrWhiteSpace(result.Error))
        {
            return result.Error;
        }

        if (result.Errors != null && result.Errors.Any())
        {
            return string.Join("; ", result.Errors);
        }

        return defaultMessage;
    }

    /// <summary>
    /// Gets all error messages as a collection
    /// </summary>
    /// <param name="result">The result object</param>
    /// <returns>A collection of all error messages</returns>
    public static IEnumerable<string> GetErrorMessages(this Result result)
    {
        if (!string.IsNullOrWhiteSpace(result.Error))
        {
            yield return result.Error;
        }

        if (result.Errors != null)
        {
            foreach (var error in result.Errors)
            {
                if (!string.IsNullOrWhiteSpace(error))
                {
                    yield return error;
                }
            }
        }
    }

    /// <summary>
    /// Checks if the result has any errors
    /// </summary>
    /// <param name="result">The result object</param>
    /// <returns>True if there are any errors, false otherwise</returns>
    public static bool HasErrors(this Result result)
    {
        return !string.IsNullOrWhiteSpace(result.Error) || 
               (result.Errors != null && result.Errors.Any());
    }
}
