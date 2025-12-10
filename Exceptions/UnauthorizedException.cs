namespace SampleCustomerAPI.Exceptions
{
    /// <summary>
    ///   <br />
    /// </summary>
    public class UnauthorizedException : Exception
    {
        /// <summary>Initializes a new instance of the <see cref="UnauthorizedException" /> class.</summary>
        public UnauthorizedException()
        { }

        /// <summary>Initializes a new instance of the <see cref="UnauthorizedException" /> class.</summary>
        /// <param name="message">The message that describes the error.</param>
        public UnauthorizedException(string message) : base(message)
        {
        }

        /// <summary>Initializes a new instance of the <see cref="UnauthorizedException" /> class.</summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="innerException">
        /// The exception that is the cause of the current exception, or a null reference (<span class="keyword"><span class="languageSpecificText"><span class="cs">null</span><span class="vb">Nothing</span><span class="cpp">nullptr</span></span></span><span class="nu">a null reference (<span class="keyword">Nothing</span> in Visual Basic)</span> in Visual Basic) if no inner exception is specified.
        /// </param>
        public UnauthorizedException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
