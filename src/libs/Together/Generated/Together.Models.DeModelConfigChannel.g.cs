
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public enum DeModelConfigChannel
    {
        /// <summary>
        ///
        /// </summary>
        ConfigChannelRc,
        /// <summary>
        ///
        /// </summary>
        ConfigChannelStable,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DeModelConfigChannelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DeModelConfigChannel value)
        {
            return value switch
            {
                DeModelConfigChannel.ConfigChannelRc => "CONFIG_CHANNEL_RC",
                DeModelConfigChannel.ConfigChannelStable => "CONFIG_CHANNEL_STABLE",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DeModelConfigChannel? ToEnum(string value)
        {
            return value switch
            {
                "CONFIG_CHANNEL_RC" => DeModelConfigChannel.ConfigChannelRc,
                "CONFIG_CHANNEL_STABLE" => DeModelConfigChannel.ConfigChannelStable,
                _ => null,
            };
        }
    }
}