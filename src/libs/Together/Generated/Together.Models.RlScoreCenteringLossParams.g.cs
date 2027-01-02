
#nullable enable

namespace Together
{
    /// <summary>
    /// Configures Score Centering to reduce drift when the sampling and training policies differ. Set `capture_stability_info` when sampling, then pass each sequence's `capture_key` in a `stability_info_segments` entry when training. All parameters are optional.
    /// </summary>
    public sealed partial class RlScoreCenteringLossParams
    {
        /// <summary>
        /// Detached weight on each trained token's score, from the importance ratio r between the trained policy's and the sampler's probability of the sampled token. SCORE_CENTERING_IMPORTANCE_WEIGHTING_NONE applies no weight. SCORE_CENTERING_IMPORTANCE_WEIGHTING_TIS truncates the ratio at tis_clip, min(r, tis_clip). SCORE_CENTERING_IMPORTANCE_WEIGHTING_MIS keeps the ratio inside [mis_low, mis_high] and gives a token outside that band weight 0. Defaults to SCORE_CENTERING_IMPORTANCE_WEIGHTING_NONE.<br/>
        /// Default Value: SCORE_CENTERING_IMPORTANCE_WEIGHTING_NONE
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("importance_weighting")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Together.JsonConverters.RlScoreCenteringImportanceWeightingJsonConverter))]
        public global::Together.RlScoreCenteringImportanceWeighting? ImportanceWeighting { get; set; }

        /// <summary>
        /// Upper bound on the importance ratio under SCORE_CENTERING_IMPORTANCE_WEIGHTING_TIS, and only valid with it. Must be greater than 0. Defaults to 2.0.<br/>
        /// Default Value: 2.0<br/>
        /// Example: 2
        /// </summary>
        /// <example>2</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("tis_clip")]
        public float? TisClip { get; set; }

        /// <summary>
        /// Lowest importance ratio SCORE_CENTERING_IMPORTANCE_WEIGHTING_MIS keeps, and only valid with it. Must be &gt;= 0 and below mis_high. Defaults to 0.5.<br/>
        /// Default Value: 0.5<br/>
        /// Example: 0.5
        /// </summary>
        /// <example>0.5</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("mis_low")]
        public float? MisLow { get; set; }

        /// <summary>
        /// Highest importance ratio SCORE_CENTERING_IMPORTANCE_WEIGHTING_MIS keeps, and only valid with it. Must be above mis_low. Defaults to 5.0.<br/>
        /// Default Value: 5.0<br/>
        /// Example: 5
        /// </summary>
        /// <example>5</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("mis_high")]
        public float? MisHigh { get; set; }

        /// <summary>
        /// Coefficient on a per-token penalty on the KL divergence from the sampler to the trained policy at the sampled token, estimated with kl_estimator and added at every trained token whatever its advantage. 0 disables the penalty. Must be &gt;= 0. Defaults to 0.<br/>
        /// Default Value: 0.0<br/>
        /// Example: 0.03
        /// </summary>
        /// <example>0.03</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("kl_coeff")]
        public float? KlCoeff { get; set; }

        /// <summary>
        /// Per-token estimator of the KL divergence kl_coeff penalizes, with r the importance ratio at the sampled token: SCORE_CENTERING_KL_ESTIMATOR_K3 is r - log r - 1, SCORE_CENTERING_KL_ESTIMATOR_K1 is -log r. Defaults to SCORE_CENTERING_KL_ESTIMATOR_K3.<br/>
        /// Default Value: SCORE_CENTERING_KL_ESTIMATOR_K3
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kl_estimator")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Together.JsonConverters.RlScoreCenteringKLEstimatorJsonConverter))]
        public global::Together.RlScoreCenteringKLEstimator? KlEstimator { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RlScoreCenteringLossParams" /> class.
        /// </summary>
        /// <param name="importanceWeighting">
        /// Detached weight on each trained token's score, from the importance ratio r between the trained policy's and the sampler's probability of the sampled token. SCORE_CENTERING_IMPORTANCE_WEIGHTING_NONE applies no weight. SCORE_CENTERING_IMPORTANCE_WEIGHTING_TIS truncates the ratio at tis_clip, min(r, tis_clip). SCORE_CENTERING_IMPORTANCE_WEIGHTING_MIS keeps the ratio inside [mis_low, mis_high] and gives a token outside that band weight 0. Defaults to SCORE_CENTERING_IMPORTANCE_WEIGHTING_NONE.<br/>
        /// Default Value: SCORE_CENTERING_IMPORTANCE_WEIGHTING_NONE
        /// </param>
        /// <param name="tisClip">
        /// Upper bound on the importance ratio under SCORE_CENTERING_IMPORTANCE_WEIGHTING_TIS, and only valid with it. Must be greater than 0. Defaults to 2.0.<br/>
        /// Default Value: 2.0<br/>
        /// Example: 2
        /// </param>
        /// <param name="misLow">
        /// Lowest importance ratio SCORE_CENTERING_IMPORTANCE_WEIGHTING_MIS keeps, and only valid with it. Must be &gt;= 0 and below mis_high. Defaults to 0.5.<br/>
        /// Default Value: 0.5<br/>
        /// Example: 0.5
        /// </param>
        /// <param name="misHigh">
        /// Highest importance ratio SCORE_CENTERING_IMPORTANCE_WEIGHTING_MIS keeps, and only valid with it. Must be above mis_low. Defaults to 5.0.<br/>
        /// Default Value: 5.0<br/>
        /// Example: 5
        /// </param>
        /// <param name="klCoeff">
        /// Coefficient on a per-token penalty on the KL divergence from the sampler to the trained policy at the sampled token, estimated with kl_estimator and added at every trained token whatever its advantage. 0 disables the penalty. Must be &gt;= 0. Defaults to 0.<br/>
        /// Default Value: 0.0<br/>
        /// Example: 0.03
        /// </param>
        /// <param name="klEstimator">
        /// Per-token estimator of the KL divergence kl_coeff penalizes, with r the importance ratio at the sampled token: SCORE_CENTERING_KL_ESTIMATOR_K3 is r - log r - 1, SCORE_CENTERING_KL_ESTIMATOR_K1 is -log r. Defaults to SCORE_CENTERING_KL_ESTIMATOR_K3.<br/>
        /// Default Value: SCORE_CENTERING_KL_ESTIMATOR_K3
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RlScoreCenteringLossParams(
            global::Together.RlScoreCenteringImportanceWeighting? importanceWeighting,
            float? tisClip,
            float? misLow,
            float? misHigh,
            float? klCoeff,
            global::Together.RlScoreCenteringKLEstimator? klEstimator)
        {
            this.ImportanceWeighting = importanceWeighting;
            this.TisClip = tisClip;
            this.MisLow = misLow;
            this.MisHigh = misHigh;
            this.KlCoeff = klCoeff;
            this.KlEstimator = klEstimator;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RlScoreCenteringLossParams" /> class.
        /// </summary>
        public RlScoreCenteringLossParams()
        {
        }

    }
}