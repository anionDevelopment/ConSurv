namespace ConSurvBackend.Core.Model.DTOs
{
    /// <summary>Data transfer object for an operation whose payload is a single string-value which is optional.</summary>
    public class OptionalStringValueDTO
    {
        /// <summary>The transported value, or <see langword="null"/> if there is none.</summary>
        public string? Value { get; set; }
    }
}
