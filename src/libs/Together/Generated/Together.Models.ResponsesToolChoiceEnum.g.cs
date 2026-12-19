
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public enum ResponsesToolChoiceEnum
    {
        /// <summary>
        ///
        /// </summary>
        Auto,
        /// <summary>
        ///
        /// </summary>
        None,
        /// <summary>
        ///
        /// </summary>
        Required,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponsesToolChoiceEnumExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponsesToolChoiceEnum value)
        {
            return value switch
            {
                ResponsesToolChoiceEnum.Auto => "auto",
                ResponsesToolChoiceEnum.None => "none",
                ResponsesToolChoiceEnum.Required => "required",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponsesToolChoiceEnum? ToEnum(string value)
        {
            return value switch
            {
                "auto" => ResponsesToolChoiceEnum.Auto,
                "none" => ResponsesToolChoiceEnum.None,
                "required" => ResponsesToolChoiceEnum.Required,
                _ => null,
            };
        }
    }
}