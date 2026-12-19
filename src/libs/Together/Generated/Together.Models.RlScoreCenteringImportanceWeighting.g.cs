
#nullable enable

namespace Together
{
    /// <summary>
    /// Detached weight on each trained token's score under the Score Centering loss.<br/>
    /// Default Value: SCORE_CENTERING_IMPORTANCE_WEIGHTING_UNSPECIFIED
    /// </summary>
    public enum RlScoreCenteringImportanceWeighting
    {
        /// <summary>
        ///
        /// </summary>
        ScoreCenteringImportanceWeightingMis,
        /// <summary>
        ///
        /// </summary>
        ScoreCenteringImportanceWeightingNone,
        /// <summary>
        ///
        /// </summary>
        ScoreCenteringImportanceWeightingTis,
        /// <summary>
        ///
        /// </summary>
        ScoreCenteringImportanceWeightingUnspecified,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class RlScoreCenteringImportanceWeightingExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this RlScoreCenteringImportanceWeighting value)
        {
            return value switch
            {
                RlScoreCenteringImportanceWeighting.ScoreCenteringImportanceWeightingMis => "SCORE_CENTERING_IMPORTANCE_WEIGHTING_MIS",
                RlScoreCenteringImportanceWeighting.ScoreCenteringImportanceWeightingNone => "SCORE_CENTERING_IMPORTANCE_WEIGHTING_NONE",
                RlScoreCenteringImportanceWeighting.ScoreCenteringImportanceWeightingTis => "SCORE_CENTERING_IMPORTANCE_WEIGHTING_TIS",
                RlScoreCenteringImportanceWeighting.ScoreCenteringImportanceWeightingUnspecified => "SCORE_CENTERING_IMPORTANCE_WEIGHTING_UNSPECIFIED",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static RlScoreCenteringImportanceWeighting? ToEnum(string value)
        {
            return value switch
            {
                "SCORE_CENTERING_IMPORTANCE_WEIGHTING_MIS" => RlScoreCenteringImportanceWeighting.ScoreCenteringImportanceWeightingMis,
                "SCORE_CENTERING_IMPORTANCE_WEIGHTING_NONE" => RlScoreCenteringImportanceWeighting.ScoreCenteringImportanceWeightingNone,
                "SCORE_CENTERING_IMPORTANCE_WEIGHTING_TIS" => RlScoreCenteringImportanceWeighting.ScoreCenteringImportanceWeightingTis,
                "SCORE_CENTERING_IMPORTANCE_WEIGHTING_UNSPECIFIED" => RlScoreCenteringImportanceWeighting.ScoreCenteringImportanceWeightingUnspecified,
                _ => null,
            };
        }
    }
}