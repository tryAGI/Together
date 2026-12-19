
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public enum ResponsesInputContentPartVariant2Type
    {
        /// <summary>
        ///
        /// </summary>
        InputImage,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponsesInputContentPartVariant2TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponsesInputContentPartVariant2Type value)
        {
            return value switch
            {
                ResponsesInputContentPartVariant2Type.InputImage => "input_image",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponsesInputContentPartVariant2Type? ToEnum(string value)
        {
            return value switch
            {
                "input_image" => ResponsesInputContentPartVariant2Type.InputImage,
                _ => null,
            };
        }
    }
}