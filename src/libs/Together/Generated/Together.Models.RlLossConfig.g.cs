
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RlLossConfig
    {
        /// <summary>
        /// Type of loss function to use<br/>
        /// Default Value: LOSS_TYPE_UNSPECIFIED
        /// </summary>
        /// <default>global::Together.RlLossType.LossTypeUnspecified</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Together.JsonConverters.RlLossTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Together.RlLossType Type { get; set; } = global::Together.RlLossType.LossTypeUnspecified;

        /// <summary>
        /// Cross-entropy loss parameters (currently empty).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cross_entropy_params")]
        public global::Together.RlCrossEntropyLossParams? CrossEntropyParams { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("grpo_params")]
        public global::Together.RlGRPOLossParams? GrpoParams { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ppo_params")]
        public global::Together.RlPPOLossParams? PpoParams { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cispo_params")]
        public global::Together.RlCISPOLossParams? CispoParams { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dro_params")]
        public global::Together.RlDROLossParams? DroParams { get; set; }

        /// <summary>
        /// Parameters for DPPO loss. Only valid when `type` is `LOSS_TYPE_DPPO`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dppo_params")]
        public global::Together.RlDPPOLossParams? DppoParams { get; set; }

        /// <summary>
        /// Parameters for Score Centering loss. Only valid when `type` is `LOSS_TYPE_SCORE_CENTERING`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("score_centering_params")]
        public global::Together.RlScoreCenteringLossParams? ScoreCenteringParams { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RlLossConfig" /> class.
        /// </summary>
        /// <param name="type">
        /// Type of loss function to use<br/>
        /// Default Value: LOSS_TYPE_UNSPECIFIED
        /// </param>
        /// <param name="crossEntropyParams">
        /// Cross-entropy loss parameters (currently empty).
        /// </param>
        /// <param name="grpoParams"></param>
        /// <param name="ppoParams"></param>
        /// <param name="cispoParams"></param>
        /// <param name="droParams"></param>
        /// <param name="dppoParams">
        /// Parameters for DPPO loss. Only valid when `type` is `LOSS_TYPE_DPPO`.
        /// </param>
        /// <param name="scoreCenteringParams">
        /// Parameters for Score Centering loss. Only valid when `type` is `LOSS_TYPE_SCORE_CENTERING`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RlLossConfig(
            global::Together.RlLossType type,
            global::Together.RlCrossEntropyLossParams? crossEntropyParams,
            global::Together.RlGRPOLossParams? grpoParams,
            global::Together.RlPPOLossParams? ppoParams,
            global::Together.RlCISPOLossParams? cispoParams,
            global::Together.RlDROLossParams? droParams,
            global::Together.RlDPPOLossParams? dppoParams,
            global::Together.RlScoreCenteringLossParams? scoreCenteringParams)
        {
            this.Type = type;
            this.CrossEntropyParams = crossEntropyParams;
            this.GrpoParams = grpoParams;
            this.PpoParams = ppoParams;
            this.CispoParams = cispoParams;
            this.DroParams = droParams;
            this.DppoParams = dppoParams;
            this.ScoreCenteringParams = scoreCenteringParams;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RlLossConfig" /> class.
        /// </summary>
        public RlLossConfig()
        {
        }

    }
}