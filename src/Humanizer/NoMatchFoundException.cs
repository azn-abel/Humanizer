namespace Humanizer;

/// <summary>
/// Exception thrown when a string cannot be mapped to a target enum during the dehumanization process.
/// </summary>
#pragma warning disable 1591
public class NoMatchFoundException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="NoMatchFoundException"/> class.
    /// </summary>
    public NoMatchFoundException()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="NoMatchFoundException"/> class with a specified error message.
    /// </summary>
    /// <param name="message">The error message that explains the reason for the exception.</param>
    public NoMatchFoundException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="NoMatchFoundException"/> class with a specified error message and a reference to the inner exception that is the cause of this exception.
    /// </summary>
    /// <param name="message">The error message that explains the reason for the exception.</param>
    /// <param name="inner">The exception that is the cause of the current exception, or a null reference if no inner exception is specified.</param>
    public NoMatchFoundException(string message, Exception inner)
        : base(message, inner)
    {
    }
}
#pragma warning restore 1591