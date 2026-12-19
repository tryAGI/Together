
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public enum ResponsesInputContentPartVariant1Type
    {
        /// <summary>
        ///
        /// </summary>
        InputText,
        /// <summary>
        ///
        /// </summary>
        OutputText,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponsesInputContentPartVariant1TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponsesInputContentPartVariant1Type value)
        {
            return value switch
            {
                ResponsesInputContentPartVariant1Type.InputText => "input_text",
                ResponsesInputContentPartVariant1Type.OutputText => "output_text",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponsesInputContentPartVariant1Type? ToEnum(string value)
        {
            return value switch
            {
                "input_text" => ResponsesInputContentPartVariant1Type.InputText,
                "output_text" => ResponsesInputContentPartVariant1Type.OutputText,
                _ => null,
            };
        }
    }
}