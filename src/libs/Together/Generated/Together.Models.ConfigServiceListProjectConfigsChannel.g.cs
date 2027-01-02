
#nullable enable

namespace Together
{
    /// <summary>
    /// Release channel to list. `CONFIG_CHANNEL_STABLE` lists each Model Garden profile's pinned revision, plus the newest certified revision of configs the Garden never pins; the first page carries every pinned row on top of `limit`, so later pages may run short. When omitted, lists the newest certified revision of each config.
    /// </summary>
    public enum ConfigServiceListProjectConfigsChannel
    {
        /// <summary>
        ///
        /// </summary>
        ConfigChannelStable,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ConfigServiceListProjectConfigsChannelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ConfigServiceListProjectConfigsChannel value)
        {
            return value switch
            {
                ConfigServiceListProjectConfigsChannel.ConfigChannelStable => "CONFIG_CHANNEL_STABLE",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ConfigServiceListProjectConfigsChannel? ToEnum(string value)
        {
            return value switch
            {
                "CONFIG_CHANNEL_STABLE" => ConfigServiceListProjectConfigsChannel.ConfigChannelStable,
                _ => null,
            };
        }
    }
}