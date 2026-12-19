
#nullable enable

namespace Together
{
    /// <summary>
    /// Order of the returned sessions: a field name, `created_at` or `updated_at`, optionally followed by ` asc` or ` desc`. A field without a direction sorts ascending. When omitted, the newest created sessions come first. Paging with `after` under `updated_at` is best-effort, since a session updated while you page can move to another page.<br/>
    /// Example: updated_at desc
    /// </summary>
    public enum ListTrainingSessionsOrderBy
    {
        /// <summary>
        /// a field name, `created_at` or `updated_at`, optionally followed by ` asc` or ` desc`. A field without a direction sorts ascending. When omitted, the newest created sessions come first. Paging with `after` under `updated_at` is best-effort, since a session updated while you page can move to another page.
        /// </summary>
        CreatedAt,
        /// <summary>
        ///
        /// </summary>
        CreatedAtAsc,
        /// <summary>
        ///
        /// </summary>
        CreatedAtDesc,
        /// <summary>
        /// a field name, `created_at` or `updated_at`, optionally followed by ` asc` or ` desc`. A field without a direction sorts ascending. When omitted, the newest created sessions come first. Paging with `after` under `updated_at` is best-effort, since a session updated while you page can move to another page.
        /// </summary>
        UpdatedAt,
        /// <summary>
        ///
        /// </summary>
        UpdatedAtAsc,
        /// <summary>
        ///
        /// </summary>
        UpdatedAtDesc,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListTrainingSessionsOrderByExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListTrainingSessionsOrderBy value)
        {
            return value switch
            {
                ListTrainingSessionsOrderBy.CreatedAt => "created_at",
                ListTrainingSessionsOrderBy.CreatedAtAsc => "created_at asc",
                ListTrainingSessionsOrderBy.CreatedAtDesc => "created_at desc",
                ListTrainingSessionsOrderBy.UpdatedAt => "updated_at",
                ListTrainingSessionsOrderBy.UpdatedAtAsc => "updated_at asc",
                ListTrainingSessionsOrderBy.UpdatedAtDesc => "updated_at desc",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListTrainingSessionsOrderBy? ToEnum(string value)
        {
            return value switch
            {
                "created_at" => ListTrainingSessionsOrderBy.CreatedAt,
                "created_at asc" => ListTrainingSessionsOrderBy.CreatedAtAsc,
                "created_at desc" => ListTrainingSessionsOrderBy.CreatedAtDesc,
                "updated_at" => ListTrainingSessionsOrderBy.UpdatedAt,
                "updated_at asc" => ListTrainingSessionsOrderBy.UpdatedAtAsc,
                "updated_at desc" => ListTrainingSessionsOrderBy.UpdatedAtDesc,
                _ => null,
            };
        }
    }
}