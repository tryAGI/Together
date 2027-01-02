
#nullable enable

namespace Together
{
    /// <summary>
    /// Per-token estimator of the KL divergence the Score Centering loss penalizes.<br/>
    /// Default Value: SCORE_CENTERING_KL_ESTIMATOR_UNSPECIFIED
    /// </summary>
    public enum RlScoreCenteringKLEstimator
    {
        /// <summary>
        ///
        /// </summary>
        ScoreCenteringKlEstimatorK1,
        /// <summary>
        ///
        /// </summary>
        ScoreCenteringKlEstimatorK3,
        /// <summary>
        ///
        /// </summary>
        ScoreCenteringKlEstimatorUnspecified,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class RlScoreCenteringKLEstimatorExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this RlScoreCenteringKLEstimator value)
        {
            return value switch
            {
                RlScoreCenteringKLEstimator.ScoreCenteringKlEstimatorK1 => "SCORE_CENTERING_KL_ESTIMATOR_K1",
                RlScoreCenteringKLEstimator.ScoreCenteringKlEstimatorK3 => "SCORE_CENTERING_KL_ESTIMATOR_K3",
                RlScoreCenteringKLEstimator.ScoreCenteringKlEstimatorUnspecified => "SCORE_CENTERING_KL_ESTIMATOR_UNSPECIFIED",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static RlScoreCenteringKLEstimator? ToEnum(string value)
        {
            return value switch
            {
                "SCORE_CENTERING_KL_ESTIMATOR_K1" => RlScoreCenteringKLEstimator.ScoreCenteringKlEstimatorK1,
                "SCORE_CENTERING_KL_ESTIMATOR_K3" => RlScoreCenteringKLEstimator.ScoreCenteringKlEstimatorK3,
                "SCORE_CENTERING_KL_ESTIMATOR_UNSPECIFIED" => RlScoreCenteringKLEstimator.ScoreCenteringKlEstimatorUnspecified,
                _ => null,
            };
        }
    }
}