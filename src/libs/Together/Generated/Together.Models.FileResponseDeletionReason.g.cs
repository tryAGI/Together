
#nullable enable

namespace Together
{
    /// <summary>
    /// Why the file was deleted. `user` means it was deleted by a user request, and `retention` means it was not used within the file retention period. Absent on files that have not been deleted.
    /// </summary>
    public enum FileResponseDeletionReason
    {
        /// <summary>
        ///
        /// </summary>
        Retention,
        /// <summary>
        ///
        /// </summary>
        User,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class FileResponseDeletionReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FileResponseDeletionReason value)
        {
            return value switch
            {
                FileResponseDeletionReason.Retention => "retention",
                FileResponseDeletionReason.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FileResponseDeletionReason? ToEnum(string value)
        {
            return value switch
            {
                "retention" => FileResponseDeletionReason.Retention,
                "user" => FileResponseDeletionReason.User,
                _ => null,
            };
        }
    }
}