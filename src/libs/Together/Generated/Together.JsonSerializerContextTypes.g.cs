
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class JsonSerializerContextTypes
    {
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? StringStringDictionary { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, object>? StringObjectDictionary { get; set; }

        /// <summary>
        /// Runtime object lists used by dynamic JSON payloads such as tool arguments.
        /// </summary>
        public global::System.Collections.Generic.List<object>? ObjectList { get; set; }

        /// <summary>
        /// String arrays used by dynamic JSON option values.
        /// </summary>
        public string[]? StringArray { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Text.Json.JsonElement? JsonElement { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::Together.DeListPublicEndpointsResponse? Type0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DePublicEndpoint>? Type1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DePublicEndpoint? Type2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string? Type3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.DateTime? Type4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeListEndpointsResponse? Type5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeEndpoint>? Type6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeEndpoint? Type7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeTrafficSplitEntry>? Type8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeTrafficSplitEntry? Type9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeEndpointVisibility? Type10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeEndpointEndpointType? Type11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeDeploymentSummary>? Type12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeDeploymentSummary? Type13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeIPAllowlist? Type14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<string>? Type15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeDeploymentSummaryTrafficMode? Type16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeDeploymentSummaryState? Type17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeAutoscalingResponse? Type18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public int? Type19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public double? Type20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeCreateEndpointRequest? Type21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeCreateEndpointRequestVisibility? Type22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeEndpointUpdate? Type23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeEndpointUpdateVisibility? Type24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeCreateDeploymentRequest? Type25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeAutoscaling? Type26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DePlacement? Type27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeUpdateDeploymentRequest? Type28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeCreateABExperimentRequest? Type29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeABExperimentMember>? Type30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeABExperimentMember? Type31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeUpdateABExperimentRequest? Type32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeCreateRemoteUploadSpec? Type33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeListFilesResponse? Type34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeListFilesResponseFile>? Type35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeListFilesResponseFile? Type36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeDeleteResponse? Type37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeListEndpointAccessResponse? Type38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeAccessEntry>? Type39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeAccessEntry? Type40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeListInferenceInstanceTypesResponse? Type41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeInferenceInstanceType>? Type42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeInferenceInstanceType? Type43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeRevokeEndpointAccessResponse? Type44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeListRemoteUploadsResponse? Type45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeRemoteUpload>? Type46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeRemoteUpload? Type47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeListPlacementProfilesResponse? Type48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DePlacementProfile>? Type49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DePlacementProfile? Type50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeListRemoteUploadEventsResponse? Type51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeRemoteUploadEvent>? Type52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeRemoteUploadEvent? Type53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeRevokeEndpointAccessRequest? Type54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeGrantEndpointAccessRequest? Type55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeDeployment? Type56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeDeploymentTrafficMode? Type57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeRuntimeInfo? Type58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeDeploymentStatus? Type59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeAdapterEntry? Type60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeDeploymentAdapterStatus>? Type61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeDeploymentAdapterStatus? Type62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeAdapterEntryServingState? Type63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeDeploymentAdapterStatusState? Type64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public bool? Type65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeListAdaptersResponse? Type66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeAdapterEntry>? Type67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeAddAdapterRequest? Type68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeUpdateAdapterRequest? Type69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeListRolloutsResponse? Type70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeRollout>? Type71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeRollout? Type72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeCreateRolloutRequest? Type73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeCanaryConfig? Type74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeBlueGreenConfig? Type75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeRollingConfig? Type76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeMetricRule>? Type77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeMetricRule? Type78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public object? Type79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeRolloutStep>? Type80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeRolloutStep? Type81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeMetricRuleName? Type82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeMetricRuleStat? Type83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeThresholdCheck? Type84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeRegressionCheck? Type85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeThresholdCheckOperator? Type86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeRegressionCheckDirection? Type87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DePauseRolloutRequest? Type88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeResumeRolloutRequest? Type89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeCancelRolloutRequest? Type90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeCancelRolloutRequestDisposition? Type91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DePromoteRolloutRequest? Type92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeRolloutDefaultsPreview? Type93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DePreviewWarning>? Type94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DePreviewWarning? Type95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DePauseInfo? Type96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeRolloutStrategy? Type97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeRolloutState? Type98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeRolloutStatus? Type99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeRolloutCondition? Type100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeRolloutStepStatus>? Type101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeRolloutStepStatus? Type102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeRolloutCondition>? Type103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeRolloutConditionCategory? Type104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeMetricResult>? Type105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeMetricResult? Type106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeRolloutConditionType? Type107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeRolloutStepStatusState? Type108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeMetricResultStat? Type109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeMetricResultCheck? Type110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeMetricResultOperator? Type111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeMetricResultDirection? Type112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeMetricResultVerdict? Type113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeABExperiment? Type114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeABExperimentMemberRole? Type115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DePlacementVariant1? Type116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeInlinePlacement? Type117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DePlacementVariant2? Type118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeInlinePlacementConstraint? Type119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeCompliancePolicy? Type120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeListModelsResponse? Type121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeModel>? Type122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeModel? Type123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeListSupportedModelsResponse? Type124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeSupportedModel>? Type125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeSupportedModel? Type126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeSupportedModelDeploymentProfile? Type127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeSupportedModelPerformanceBenchmarks? Type128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeSupportedModelDeploymentProfileAdapterMode? Type129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeSupportedModelPricing? Type130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeSupportedModelUnitPrice? Type131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeSupportedModelUnitPriceUnit? Type132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeSupportedModelUnitPriceTier? Type133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeSupportedModelInputModalitie>? Type134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeSupportedModelInputModalitie? Type135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeSupportedModelOutputModalitie>? Type136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeSupportedModelOutputModalitie? Type137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeSupportedModelProduct>? Type138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeSupportedModelProduct? Type139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeSupportedModelFeature>? Type140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeSupportedModelFeature? Type141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeSupportedModelCapabilitie>? Type142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeSupportedModelCapabilitie? Type143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeSupportedModelStatus? Type144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeSupportedModelUnitPrice>? Type145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeSupportedModelDeploymentProfile>? Type146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeListEndpointEventsResponse? Type147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeEndpointEvent>? Type148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeEndpointEvent? Type149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeListRevisionsResponse? Type150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeListRevisionsResponseRevision>? Type151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeListRevisionsResponseRevision? Type152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeListProjectConfigsResponse? Type153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeModelConfig>? Type154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeModelConfig? Type155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeListDeploymentsResponse? Type156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeDeployment>? Type157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeListABExperimentsResponse? Type158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeABExperiment>? Type159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeCreateShadowExperimentRequest? Type160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeShadowExperimentSource? Type161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeCreateShadowExperimentTargetRequest>? Type162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeCreateShadowExperimentTargetRequest? Type163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeUpdateShadowExperimentRequest? Type164 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeUpdateShadowExperimentTargetRequest? Type165 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeListShadowExperimentsResponse? Type166 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeShadowExperiment>? Type167 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeShadowExperiment? Type168 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeListShadowExperimentTargetsResponse? Type169 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeShadowExperimentTarget>? Type170 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeShadowExperimentTarget? Type171 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeShadowExperimentSourceResponse? Type172 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeShadowExperimentState? Type173 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeShadowExperimentEndpointSource? Type174 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeShadowExperimentSampling? Type175 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeShadowExperimentEndpointSourceResponse? Type176 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeShadowExperimentSamplingResponse? Type177 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeShadowExperimentSamplingResponseVariant1? Type178 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeShadowExperimentUniformSamplingResponse? Type179 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeShadowExperimentSamplingResponseVariant2? Type180 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeShadowExperimentKeyBasedSamplingResponse? Type181 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeShadowExperimentSamplingResponseVariant3? Type182 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeShadowExperimentAdaptiveUniformSamplingResponse? Type183 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeShadowExperimentSamplingResponseVariant4? Type184 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeShadowExperimentAdaptiveKeyBasedSamplingResponse? Type185 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeShadowExperimentSamplingVariant1? Type186 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeShadowExperimentUniformSampling? Type187 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeShadowExperimentSamplingVariant2? Type188 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeShadowExperimentKeyBasedSampling? Type189 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeShadowExperimentSamplingVariant3? Type190 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeShadowExperimentAdaptiveUniformSampling? Type191 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeShadowExperimentSamplingVariant4? Type192 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeShadowExperimentAdaptiveKeyBasedSampling? Type193 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeUpdateModelRequest? Type194 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeUpdateModelRequestVisibility? Type195 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeCreateModelRequest? Type196 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeRegion>? Type197 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeRegion? Type198 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeHeadroom? Type199 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeComplianceAvailability>? Type200 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeComplianceAvailability? Type201 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeHeadroomRelation? Type202 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeAnalyticsData? Type203 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeMetricsTimeRange? Type204 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeEndpointMetrics? Type205 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeTimeSeriesDataPoint>? Type206 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeTimeSeriesDataPoint? Type207 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeDeploymentAnalyticsData>? Type208 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeDeploymentAnalyticsData? Type209 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeRemoteUploadStatus? Type210 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeCertification>? Type211 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeCertification? Type212 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeSelector>? Type213 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeSelector? Type214 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeModelConfigChannel>? Type215 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeModelConfigChannel? Type216 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeModelWeights? Type217 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeModelVisibility? Type218 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeRemoteUploadEventLevel? Type219 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeScalingMetric>? Type220 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeScalingMetric? Type221 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeScalingRules? Type222 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeDeploymentStatusState? Type223 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeStatusDetails? Type224 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeRegionStatus>? Type225 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeRegionStatus? Type226 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeEndpointEventLevel? Type227 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeEndpointEventSourceKind? Type228 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeListRevisionsResponseRevisionValidationStatus? Type229 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeRevisionValidationError>? Type230 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeRevisionValidationError? Type231 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeDeploymentMetrics? Type232 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeRequestMetrics? Type233 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeLatencyMetrics? Type234 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeThroughputMetrics? Type235 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeErrorMetrics? Type236 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeResourceUtilization? Type237 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeTokenMetrics? Type238 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeDeploymentMetrics>? Type239 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, double>? Type240 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeConfig? Type241 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeConfigEngineType? Type242 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeConfigDeploymentFramework? Type243 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeConfigSelector>? Type244 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeConfigSelector? Type245 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeCertificationTarget? Type246 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeCertificationCertificationType? Type247 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeModelExternal? Type248 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeModelLicense? Type249 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeModelWeightsType? Type250 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeModelWeightsSpeculatorMechanism? Type251 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeModelWeightsDraftSpeculatorType? Type252 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeModelParameters? Type253 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeScalingPolicy? Type254 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeScalingPolicyType? Type255 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeScalingPolicy>? Type256 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeScalingRulesSelectPolicy? Type257 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeScalingMetricName? Type258 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeScalingMetricType? Type259 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? Type260 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeModelDTypeCount>? Type261 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeModelDTypeCount? Type262 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlOptimStepBody? Type263 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlAdamParams? Type264 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlMuonParams? Type265 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlWeightsSyncBody? Type266 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlWeightSyncType? Type267 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlSampleBody? Type268 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RlModelInput>? Type269 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlModelInput? Type270 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlSamplingParams? Type271 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlForwardBackwardBody? Type272 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RlTrainingSample>? Type273 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlTrainingSample? Type274 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlLossConfig? Type275 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RlModelInputChunk>? Type276 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlModelInputChunk? Type277 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<string, int?>? Type278 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlEncodedTextChunk? Type279 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlListMeta? Type280 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlModelFullModeConfig? Type281 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlModelLoraModeConfig? Type282 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlComputeConfig? Type283 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlComputeConfigGpuType? Type284 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlComputeConfigCreateRequest? Type285 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlComputeConfigCreateRequestGpuType? Type286 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlModelResourcesStatus? Type287 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlModelResources? Type288 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlModelResourcesError? Type289 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlModelResourcesStatusDetails? Type290 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlOptimizerConfig? Type291 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public long? Type292 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlModelResourcesErrorCode? Type293 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlCreateModelResourcesRequest? Type294 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlExtendModelResourcesExpiryRequest? Type295 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlModelResourcesEstimateCostResponse? Type296 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlEstimateRolloutRequest? Type297 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlEstimateRolloutResponse? Type298 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlModelResourcesListResponse? Type299 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RlModelResources>? Type300 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlModelTrainerConfig? Type301 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlModelSamplingDefaults? Type302 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlModelGeneratorConfig? Type303 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlSupportedModelComputeConfig? Type304 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlSupportedModelComputeConfigGpuType? Type305 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlSupportedModel? Type306 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlSupportedModelDefaultGpuType? Type307 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RlSupportedModelComputeConfig>? Type308 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.OneOf<string, int?>>? Type309 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlDType? Type310 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlLossType? Type311 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlCrossEntropyLossParams? Type312 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlGRPOLossParams? Type313 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public float? Type314 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlGRPOLossAggregationType? Type315 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlGRPOLossRatioType? Type316 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlPPOLossParams? Type317 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlCISPOLossParams? Type318 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlDROLossParams? Type319 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlDPPOLossParams? Type320 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlLossFnOutput? Type321 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Together.RlTensorData>? Type322 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlTensorData? Type323 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<double>? Type324 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlTensorDataDtype? Type325 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<int>? Type326 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlPolicyVersionSegment? Type327 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlPromptTopLogprobs? Type328 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlOptimStepOperation? Type329 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlTrainingOperationStatus? Type330 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlOptimStepResult? Type331 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlTrainingOperationError? Type332 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlWeightsSyncOperation? Type333 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlWeightsSyncResult? Type334 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlSampleOperation? Type335 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlSampleBatchResult? Type336 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RlSampleResult>? Type337 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlSampleResult? Type338 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RlSampledSequence>? Type339 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlSampledSequence? Type340 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RlPromptTopLogprobs>? Type341 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RlPolicyVersionSegment>? Type342 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlStopReason? Type343 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlForwardBackwardOperation? Type344 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlForwardBackwardResult? Type345 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RlLossFnOutput>? Type346 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlCustomForwardBackwardBody? Type347 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RlTargetLogprobGradients>? Type348 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlTargetLogprobGradients? Type349 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlCustomForwardBackwardOperation? Type350 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlCustomForwardBackwardResult? Type351 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlTrainingOperationErrorCode? Type352 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlStartTrainingSessionRequest? Type353 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlLoraConfig? Type354 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlTrainingSessionMetadata? Type355 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlUpdateTrainingSessionRequest? Type356 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlTrainingSessionStatus? Type357 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlTrainingSessionError? Type358 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlTrainingSessionErrorCode? Type359 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlWandbMetadata? Type360 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlSessionPolicyState? Type361 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlTrainingSession? Type362 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RlInferenceCheckpoint>? Type363 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlInferenceCheckpoint? Type364 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RlTrainingCheckpoint>? Type365 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlTrainingCheckpoint? Type366 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlTrainingSessionsListResponse? Type367 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RlTrainingSession>? Type368 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlSupportedModelsListResponse? Type369 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RlSupportedModel>? Type370 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlAdamConfig? Type371 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlMuonConfig? Type372 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlMuonScalingStrategy? Type373 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlInferenceCheckpointOperation? Type374 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlInferenceCheckpointResult? Type375 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlInferenceCheckpointRegistration? Type376 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlModelRegistryArtifact? Type377 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlTrainingCheckpointResult? Type378 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlTrainingCheckpointOperation? Type379 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlCheckpointsListResponse? Type380 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RlCheckpoint>? Type381 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlCheckpoint? Type382 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlCheckpointType? Type383 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlCheckpointVariant? Type384 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlCheckpointFile? Type385 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<string, long?>? Type386 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlCheckpointDownloadResponse? Type387 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RlCheckpointFile>? Type388 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ErrorResponse? Type389 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterControlPlaneNode? Type390 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.NodePhaseTransition>? Type391 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.NodePhaseTransition? Type392 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterCreateRequest? Type393 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterCreateRequestNvidiaVersion? Type394 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterCreateRequestLegacyNvidia? Type395 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterCreateRequestCommon? Type396 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterCreateRequestCommonClusterType? Type397 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterCreateRequestCommonGpuType? Type398 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClustersSharedVolumeCreateRequest? Type399 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterCreateRequestCommonBillingType? Type400 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OIDCConfig? Type401 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AcceptanceTestsParams? Type402 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.InstanceClusterConfig? Type403 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.AddOnCreateRequest>? Type404 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AddOnCreateRequest? Type405 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterGPUWorkerNode? Type406 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.Remediation? Type407 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterInfo? Type408 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterInfoClusterType? Type409 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterInfoGpuType? Type410 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.GPUClusterVolume>? Type411 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterVolume? Type412 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterInfoStatus? Type413 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.GPUClusterControlPlaneNode>? Type414 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.GPUClusterGPUWorkerNode>? Type415 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ClusterPhaseTransition>? Type416 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ClusterPhaseTransition? Type417 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterInfoBillingType? Type418 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.AddOnInfo>? Type419 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AddOnInfo? Type420 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.GPUClusterNodeLifecycleEvent>? Type421 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterNodeLifecycleEvent? Type422 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterUpdateRequest? Type423 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterUpdateRequestClusterType? Type424 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.AddOnUpdateRequest>? Type425 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AddOnUpdateRequest? Type426 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusters? Type427 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.GPUClusterInfo>? Type428 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.InstanceTypesResponse? Type429 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.InstanceTypesResponseType>? Type430 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.InstanceTypesResponseType? Type431 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RegionListResponse? Type432 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RegionListResponseRegion>? Type433 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RegionListResponseRegion? Type434 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ClusterDriverVersionInfo>? Type435 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ClusterDriverVersionInfo? Type436 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AcceptanceTestsParamsDcgmDiagLevel? Type437 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AddOnConfig? Type438 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DashboardConfig? Type439 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.IngressConfig? Type440 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.SlurmWebConfig? Type441 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.HeadlampConfig? Type442 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AddOnState? Type443 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DashboardState? Type444 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.IngressState? Type445 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.SlurmWebState? Type446 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.HeadlampState? Type447 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CommentBody? Type448 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ApproveRemediationRequest? Type449 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ApproveRemediationRequestMode? Type450 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ClusterAddOnCreateRequest? Type451 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ClusterAddOnDeleteResponse? Type452 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ClusterAddOnUpdateRequest? Type453 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ClusterAddOnsListResponse? Type454 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ClusterIngressConfig? Type455 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ClusterPhaseTransitionPhase? Type456 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterDeleteResponse? Type457 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.InstanceClusterConfigLoadBalancer? Type458 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.SlurmStartupScripts? Type459 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ObservabilityConfig? Type460 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ListRemediationsResponse? Type461 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.Remediation>? Type462 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.NodePhaseTransitionPhase? Type463 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ListPassiveHealthCheckAlertsResponse? Type464 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.PassiveHealthCheckAlert>? Type465 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.PassiveHealthCheckAlert? Type466 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.PHCAnnotation? Type467 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.XidDetail? Type468 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.SlurmNodeUnavailableDetail? Type469 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.PassiveHealthCheckAlertSeverity? Type470 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RemediationMode? Type471 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RemediationTrigger? Type472 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RemediationState? Type473 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClustersSharedVolumeDeleteResponse? Type474 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClustersSharedVolume? Type475 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClustersSharedVolumeStatus? Type476 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClustersSharedVolumeUpdateRequest? Type477 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClustersSharedVolumes? Type478 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.GPUClustersSharedVolume>? Type479 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.XidEvent>? Type480 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.XidEvent? Type481 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ListVoicesResponse? Type482 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ModelVoices>? Type483 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ModelVoices? Type484 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ModelVoicesVoice>? Type485 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ModelVoicesVoice? Type486 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RerankRequest? Type487 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AnyOf<global::Together.RerankRequestModel?, string>? Type488 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RerankRequestModel? Type489 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::System.Collections.Generic.IList<object>, global::System.Collections.Generic.IList<string>>? Type490 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<object>? Type491 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RerankResponse? Type492 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RerankResponseResult>? Type493 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RerankResponseResult? Type494 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RerankResponseResultDocument? Type495 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.UsageData? Type496 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ErrorData? Type497 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ErrorDataError? Type498 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FinishReason? Type499 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.LogprobsPart? Type500 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.PromptPartItem>? Type501 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.PromptPartItem? Type502 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.InferenceWarning? Type503 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.CompletionChoicesDataItem>? Type504 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CompletionChoicesDataItem? Type505 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CompletionRequest? Type506 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AnyOf<global::Together.CompletionRequestModel?, string>? Type507 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CompletionRequestModel? Type508 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AnyOf<global::Together.CompletionRequestSafetyModel?, string>? Type509 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CompletionRequestSafetyModel? Type510 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CompletionResponse? Type511 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CompletionStream? Type512 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CompletionEvent? Type513 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.StreamSentinel? Type514 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CompletionChunk? Type515 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CompletionToken? Type516 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.CompletionChoice>? Type517 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CompletionChoice? Type518 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AllOf<global::Together.UsageData, object>? Type519 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AllOf<global::Together.FinishReason?, object>? Type520 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CompletionChoiceDelta? Type521 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CompletionChoiceDeltaRole? Type522 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ToolChoice>? Type523 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ToolChoice? Type524 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ChatCompletionChoicesDataItem>? Type525 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionChoicesDataItem? Type526 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionMessage? Type527 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AllOf<object, global::Together.LogprobsPart>? Type528 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionMessageRole? Type529 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionTool? Type530 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionToolType? Type531 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionToolFunction? Type532 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionRequest? Type533 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ChatCompletionMessageParam>? Type534 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionMessageParam? Type535 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionRequestContextLengthExceededBehavior? Type536 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.ChatCompletionRequestFunctionCallEnum?, global::Together.ChatCompletionRequestFunctionCallEnum2>? Type537 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionRequestFunctionCallEnum? Type538 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionRequestFunctionCallEnum2? Type539 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponseFormat? Type540 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponseFormatText? Type541 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponseFormatJsonSchema? Type542 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponseFormatJsonObject? Type543 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionRequestResponseFormatDiscriminator? Type544 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionRequestResponseFormatDiscriminatorType? Type545 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ToolsPart>? Type546 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ToolsPart? Type547 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<string, global::Together.ToolChoice>? Type548 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionRequestReasoningEffort? Type549 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionRequestReasoning? Type550 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponseFormatTextType? Type551 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponseFormatJsonObjectType? Type552 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponseFormatJsonSchemaType? Type553 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponseFormatJsonSchemaJsonSchema? Type554 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponseFormatJsonSchemaSchema? Type555 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionSystemMessageParam? Type556 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageParam? Type557 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionAssistantMessageParam? Type558 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionToolMessageParam? Type559 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionSystemMessageParamRole? Type560 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageContent? Type561 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageParamRole? Type562 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageContentMultimodalItemVariant1? Type563 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageContentMultimodalItemVariant1Type? Type564 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageContentMultimodalItemVariant2? Type565 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageContentMultimodalItemVariant2Type? Type566 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageContentMultimodalItemVariant2ImageUrl? Type567 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageContentMultimodalItemVideo? Type568 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageContentMultimodalItemVideoType? Type569 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageContentMultimodalItemVideoVideoUrl? Type570 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageContentMultimodalItemAudio? Type571 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageContentMultimodalItemAudioType? Type572 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageContentMultimodalItemAudioAudioUrl? Type573 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageContentMultimodalItemInputAudio? Type574 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageContentMultimodalItemInputAudioType? Type575 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageContentMultimodalItemInputAudioInputAudio? Type576 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageContentMultimodalItemInputAudioInputAudioFormat? Type577 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionAssistantMessageParamRole? Type578 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionToolMessageParamRole? Type579 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionResponse? Type580 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.InferenceWarning>? Type581 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionStream? Type582 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionEvent? Type583 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionChunk? Type584 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ChatCompletionChunkChoice>? Type585 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionChunkChoice? Type586 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionChunkChoiceDelta? Type587 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionChunkChoiceDeltaRole? Type588 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioSpeechRequest? Type589 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AnyOf<global::Together.AudioSpeechRequestModel?, string>? Type590 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioSpeechRequestModel? Type591 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioSpeechRequestResponseFormat? Type592 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioSpeechRequestResponseEncoding? Type593 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioSpeechRequestExtraParams? Type594 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranscriptionRequest? Type595 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<byte[], string>? Type596 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public byte[]? Type597 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranscriptionRequestModel? Type598 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranscriptionRequestResponseFormat? Type599 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.AudioTranscriptionRequestTimestampGranularities?, global::System.Collections.Generic.IList<global::Together.AudioTranscriptionRequestTimestampGranularitie>>? Type600 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranscriptionRequestTimestampGranularities? Type601 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.AudioTranscriptionRequestTimestampGranularitie>? Type602 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranscriptionRequestTimestampGranularitie? Type603 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranscriptionResponse? Type604 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranscriptionJsonResponse? Type605 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranscriptionVerboseJsonResponse? Type606 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.AudioTranscriptionSegment>? Type607 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranscriptionSegment? Type608 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.AudioTranscriptionWord>? Type609 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranscriptionWord? Type610 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.AudioTranscriptionSpeakerSegment>? Type611 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranscriptionSpeakerSegment? Type612 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranslationRequest? Type613 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranslationRequestModel? Type614 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranslationRequestResponseFormat? Type615 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.AudioTranslationRequestTimestampGranularities?, global::System.Collections.Generic.IList<global::Together.AudioTranslationRequestTimestampGranularitie>>? Type616 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranslationRequestTimestampGranularities? Type617 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.AudioTranslationRequestTimestampGranularitie>? Type618 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranslationRequestTimestampGranularitie? Type619 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranslationResponse? Type620 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranslationJsonResponse? Type621 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranslationVerboseJsonResponse? Type622 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioSpeechStreamResponse? Type623 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioSpeechStreamEvent? Type624 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioSpeechStreamChunk? Type625 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.StreamSentinelData? Type626 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionToken? Type627 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionChoice? Type628 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionChoiceDelta? Type629 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionChoiceDeltaRole? Type630 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EmbeddingsRequest? Type631 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AnyOf<global::Together.EmbeddingsRequestModel?, string>? Type632 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EmbeddingsRequestModel? Type633 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<string, global::System.Collections.Generic.IList<string>>? Type634 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EmbeddingsResponse? Type635 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.EmbeddingsResponseDataItem>? Type636 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EmbeddingsResponseDataItem? Type637 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ImageResponse? Type638 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DataItem>? Type639 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DataItem? Type640 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ImageResponseDataB64? Type641 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ImageResponseDataUrl? Type642 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ImageResponseDataItemDiscriminator? Type643 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ImageResponseDataItemDiscriminatorType? Type644 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ImageResponseDataB64Type? Type645 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ImageResponseDataUrlType? Type646 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ToolsPartFunction? Type647 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ToolChoiceType? Type648 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ToolChoiceFunction? Type649 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FileResponse? Type650 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FilePurpose? Type651 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FileType? Type652 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FileProcessingStatus? Type653 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FileValidationReport? Type654 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FileValidationReportErrorType? Type655 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FileList? Type656 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.FileResponse>? Type657 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FileDeleteResponse? Type658 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FinetuneResponse? Type659 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Guid? Type660 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<int?, global::Together.FinetuneResponseBatchSize?>? Type661 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FinetuneResponseBatchSize? Type662 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.LRScheduler? Type663 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<bool?, global::Together.FinetuneResponseTrainOnInputs?>? Type664 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FinetuneResponseTrainOnInputs? Type665 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.TrainingMethodSFT, global::Together.TrainingMethodDPO>? Type666 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.TrainingMethodSFT? Type667 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.TrainingMethodDPO? Type668 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.FullTrainingType, global::Together.LoRATrainingType>? Type669 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FullTrainingType? Type670 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.LoRATrainingType? Type671 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.MultimodalParams? Type672 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FinetuneJobStatus? Type673 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.FineTuneEvent>? Type674 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FineTuneEvent? Type675 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FineTuneProgress? Type676 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FinetuneResponseTruncated? Type677 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FinetuneDeleteResponse? Type678 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FineTunePreviewRequest? Type679 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FineTunePreviewRequestTrainingMethod? Type680 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FineTunePreviewResponse? Type681 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FineTunePreviewResponseDatasetFormat? Type682 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.FineTunePreviewRow>? Type683 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FineTunePreviewRow? Type684 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<int>>? Type685 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FineTunePreviewMessageError? Type686 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FineTunePreviewDetailError? Type687 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FineTuneModelLimits? Type688 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FineTuneModelLimitsFullTraining? Type689 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FineTuneModelLimitsLoraTraining? Type690 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FinetuneEventLevels? Type691 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FinetuneEventType? Type692 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FinetuneTruncatedList? Type693 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.FinetuneResponseTruncated>? Type694 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FinetuneListEvents? Type695 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FineTuneTokenizedDatasetRetrieveResponse? Type696 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FinetuneListCheckpoints? Type697 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.FineTuneCheckpoint>? Type698 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FineTuneCheckpoint? Type699 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FineTuneCheckpointCheckpoint? Type700 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ShapingJobType? Type701 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ShapingJobStatus? Type702 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EventLevel? Type703 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.BaseShapingJob? Type704 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QuantizationRequest? Type705 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QuantizationPipelineInputs? Type706 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QuantizationEstimate? Type707 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QuantizationPipelineConfiguration? Type708 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QuantizationPipelineSpec? Type709 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QuantizationResults? Type710 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QuantizationJob? Type711 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QuantizationJobVariant2? Type712 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.QuantizationEvent>? Type713 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QuantizationEvent? Type714 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.BaseShapingEvent? Type715 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QuantizationEventVariant2? Type716 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QuantizationEventVariant2Type? Type717 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EventsList? Type718 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ShapingJobsList? Type719 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.QuantizationJob>? Type720 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FullTrainingTypeType? Type721 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.LoRATrainingTypeType? Type722 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.TrainingMethodSFTMethod? Type723 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<bool?, global::Together.TrainingMethodSFTTrainOnInputs?>? Type724 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.TrainingMethodSFTTrainOnInputs? Type725 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.TrainingMethodDPOMethod? Type726 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.LRSchedulerLrSchedulerType? Type727 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.LinearLRSchedulerArgs, global::Together.CosineLRSchedulerArgs>? Type728 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.LinearLRSchedulerArgs? Type729 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CosineLRSchedulerArgs? Type730 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateBatchRequest? Type731 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateBatchRequestEndpoint? Type732 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.BatchErrorResponse? Type733 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.BatchJobWithWarning? Type734 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.BatchJob? Type735 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.BatchJobStatus? Type736 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationTypedRequest? Type737 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationTypedRequestType? Type738 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.EvaluationClassifyParameters, global::Together.EvaluationScoreParameters, global::Together.EvaluationCompareParameters>? Type739 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationClassifyParameters? Type740 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationScoreParameters? Type741 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationCompareParameters? Type742 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationJudgeModelConfig? Type743 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationModelOrString? Type744 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.EvaluationModelRequest, string>? Type745 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationModelRequest? Type746 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationJudgeModelConfigModelSource? Type747 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationModelRequestModelSource? Type748 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationResponse? Type749 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationResponseStatus? Type750 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationJob? Type751 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationJobType? Type752 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationJobStatus? Type753 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.EvaluationJobStatusUpdate>? Type754 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationJobStatusUpdate? Type755 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.EvaluationClassifyResults, global::Together.EvaluationScoreResults, global::Together.EvaluationCompareResults, global::Together.EvaluationJobResults>? Type756 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationClassifyResults? Type757 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationScoreResults? Type758 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationCompareResults? Type759 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationJobResults? Type760 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationScoreResultsAggregatedScores? Type761 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateVideoBody? Type762 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VideoOutputFormat? Type763 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VideoMedia? Type764 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VideoStatus? Type765 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VideoFrameImageInput? Type766 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AnyOf<double?, global::Together.VideoFrameImageInputFrame?>? Type767 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VideoFrameImageInputFrame? Type768 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.VideoFrameImageInput>? Type769 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.VideoRef>? Type770 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VideoRef? Type771 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<string, global::Together.VideoRef>? Type772 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.OneOf<string, global::Together.AudioRef>>? Type773 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<string, global::Together.AudioRef>? Type774 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioRef? Type775 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VideoJob? Type776 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VideoJobError? Type777 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VideoJobOutputs? Type778 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ContainerStatus? Type779 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.SignedURLResponse? Type780 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateDeploymentRequest? Type781 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.HTTPAutoscalingConfig, global::Together.QueueAutoscalingConfig, global::Together.CustomMetricAutoscalingConfig>? Type782 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.HTTPAutoscalingConfig? Type783 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QueueAutoscalingConfig? Type784 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CustomMetricAutoscalingConfig? Type785 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateDeploymentRequestCapacityType? Type786 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.EnvironmentVariable>? Type787 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EnvironmentVariable? Type788 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateDeploymentRequestGpuType? Type789 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ModelMount>? Type790 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ModelMount? Type791 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.VolumeMount>? Type792 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VolumeMount? Type793 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateSecretRequest? Type794 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateVolumeRequest? Type795 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VolumeContentRequest? Type796 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VolumeType? Type797 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeploymentListResponse? Type798 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeploymentResponseItem>? Type799 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeploymentResponseItem? Type800 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeploymentLogs? Type801 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeploymentResponseItemCapacityType? Type802 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeploymentResponseItemGpuType? Type803 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Together.ReplicaEvent>? Type804 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ReplicaEvent? Type805 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeploymentStatus? Type806 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RevisionDetailResponse? Type807 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RevisionDetailResponseCapacityType? Type808 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RevisionEventItem? Type809 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RevisionEventItemAction? Type810 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RevisionEventListResponse? Type811 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RevisionEventItem>? Type812 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RollbackDeploymentRequest? Type813 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.HTTPAutoscalingConfigMetric? Type814 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QueueAutoscalingConfigMetric? Type815 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CustomMetricAutoscalingConfigMetric? Type816 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.KubernetesEvent? Type817 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ListSecretsResponse? Type818 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.SecretResponseItem>? Type819 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.SecretResponseItem? Type820 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ListVolumesResponse? Type821 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.VolumeResponseItem>? Type822 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VolumeResponseItem? Type823 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.UpdateDeploymentRequest? Type824 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.UpdateDeploymentRequestCapacityType? Type825 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.UpdateDeploymentRequestGpuType? Type826 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.UpdateSecretRequest? Type827 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.UpdateVolumeRequest? Type828 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VolumeContent? Type829 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VolumeStatus? Type830 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Together.VersionHistoryItem>? Type831 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VersionHistoryItem? Type832 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VolumeOrigin? Type833 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VolumeContentRequestType? Type834 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.FileInfo>? Type835 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FileInfo? Type836 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VolumeContentType? Type837 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.S3Origin? Type838 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QueueError? Type839 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QueueMetricsResponse? Type840 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QueueCancelRequest? Type841 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QueueCancelResponse? Type842 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QueueCancelResponseStatus? Type843 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QueueClearRequest? Type844 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QueueClearResponse? Type845 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QueueJobRequest? Type846 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QueueJobResponse? Type847 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QueueJobStatusResponse? Type848 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QueueJobStatusResponseStatus? Type849 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.WhoamiApiKey? Type850 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.WhoamiOrganization? Type851 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.WhoamiProject? Type852 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.WhoamiUser? Type853 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.WhoamiProjectApiKey? Type854 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.WhoamiProjectApiKeyType? Type855 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.WhoamiOrgApiKey? Type856 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.WhoamiOrgApiKeyType? Type857 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.WhoamiUserJwt? Type858 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.WhoamiUserJwtType? Type859 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.WhoamiUserOrgJwt? Type860 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.WhoamiUserOrgJwtType? Type861 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.WhoamiUserOrgProjectJwt? Type862 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.WhoamiUserOrgProjectJwtType? Type863 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.WhoamiResponse? Type864 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.WhoamiResponseDiscriminator? Type865 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.WhoamiResponseDiscriminatorType? Type866 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.Project? Type867 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ListProjectsResponse? Type868 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.Project>? Type869 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.BillingUsageReport? Type870 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.BillingUsageWindow>? Type871 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.BillingUsageWindow? Type872 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.BillingUsageLineItem>? Type873 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.BillingUsageLineItem? Type874 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.UsageBillingLineItem? Type875 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FixedBillingLineItem? Type876 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.BillingUsageLineItemDiscriminator? Type877 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.BillingUsageLineItemDiscriminatorType? Type878 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.UsageBillingLineItemType? Type879 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.UsageBillingLineItemAppliedCredit? Type880 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.UsageBillingLineItemAppliedCreditType? Type881 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FixedBillingLineItemType? Type882 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FixedBillingLineItemAppliedCredit? Type883 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FixedBillingLineItemAppliedCreditType? Type884 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesCreateRequest? Type885 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<string, global::System.Collections.Generic.IList<global::Together.ResponsesInputItem>>? Type886 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ResponsesInputItem>? Type887 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesInputItem? Type888 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ResponsesTool>? Type889 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesTool? Type890 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesToolChoice? Type891 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesTextConfig? Type892 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesReasoningConfig? Type893 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ResponsesCreateRequestIncludeItem>? Type894 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesCreateRequestIncludeItem? Type895 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesCreateRequestTruncation? Type896 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesInputMessage? Type897 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesReasoningItem? Type898 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesFunctionCall? Type899 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesFunctionCallOutput? Type900 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesCustomToolCall? Type901 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesCustomToolCallOutput? Type902 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesToolSearchCall? Type903 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesToolSearchOutput? Type904 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesInputMessageType? Type905 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesInputMessageRole? Type906 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<string, global::System.Collections.Generic.IList<global::Together.ResponsesInputContentPart>>? Type907 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ResponsesInputContentPart>? Type908 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesInputContentPart? Type909 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesInputContentPartVariant1? Type910 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesInputContentPartVariant1Type? Type911 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesInputContentPartVariant2? Type912 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesInputContentPartVariant2Type? Type913 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesInputContentPartVariant2Detail? Type914 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesFunctionTool? Type915 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesCustomTool? Type916 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesToolSearchTool? Type917 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesNamespaceTool? Type918 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesFunctionToolType? Type919 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesCustomToolType? Type920 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.ResponsesCustomToolFormatVariant1, global::Together.ResponsesCustomToolFormatVariant2>? Type921 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesCustomToolFormatVariant1? Type922 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesCustomToolFormatVariant1Type? Type923 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesCustomToolFormatVariant2? Type924 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesCustomToolFormatVariant2Type? Type925 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesCustomToolFormatVariant2Syntax? Type926 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesToolSearchToolType? Type927 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesToolSearchToolExecution? Type928 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesNamespaceToolType? Type929 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ResponsesFunctionTool>? Type930 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesToolChoiceEnum? Type931 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesToolChoiceEnum2? Type932 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesToolChoiceEnumType? Type933 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.ResponsesTextConfigFormatVariant1, global::Together.ResponsesTextConfigFormatVariant2, global::Together.ResponsesTextConfigFormatVariant3>? Type934 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesTextConfigFormatVariant1? Type935 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesTextConfigFormatVariant1Type? Type936 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesTextConfigFormatVariant2? Type937 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesTextConfigFormatVariant2Type? Type938 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesTextConfigFormatVariant3? Type939 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesTextConfigFormatVariant3Type? Type940 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesTextConfigVerbosity? Type941 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesReasoningConfigEffort? Type942 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesReasoningConfigSummary? Type943 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesObject? Type944 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.DateTimeOffset? Type945 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesObjectStatus? Type946 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesObjectError? Type947 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesObjectIncompleteDetails? Type948 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ResponsesOutputItem>? Type949 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesOutputItem? Type950 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesUsage? Type951 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesOutputMessage? Type952 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesOutputMessageType? Type953 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesOutputMessageRole? Type954 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesOutputMessageStatus? Type955 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ResponsesOutputText>? Type956 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesOutputText? Type957 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesOutputTextType? Type958 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesReasoningItemType? Type959 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesReasoningItemStatus? Type960 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ResponsesReasoningItemContentItem>? Type961 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesReasoningItemContentItem? Type962 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesReasoningItemContentItemType? Type963 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesFunctionCallType? Type964 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesFunctionCallStatus? Type965 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesFunctionCallOutputType? Type966 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesCustomToolCallType? Type967 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesCustomToolCallStatus? Type968 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesCustomToolCallOutputType? Type969 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesToolSearchCallType? Type970 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesToolSearchCallExecution? Type971 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesToolSearchCallStatus? Type972 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesToolSearchOutputType? Type973 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesToolSearchOutputExecution? Type974 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesToolSearchOutputStatus? Type975 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.OneOf<global::Together.ResponsesFunctionTool, global::Together.ResponsesNamespaceTool>>? Type976 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.ResponsesFunctionTool, global::Together.ResponsesNamespaceTool>? Type977 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesUsageInputTokensDetails? Type978 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesUsageOutputTokensDetails? Type979 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesStreamEvent? Type980 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesStreamEventType? Type981 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateImagesGenerationsRequest? Type982 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AnyOf<global::Together.CreateImagesGenerationsRequestModel?, string>? Type983 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateImagesGenerationsRequestModel? Type984 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateImagesGenerationsRequestResponseFormat? Type985 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateImagesGenerationsRequestOutputFormat? Type986 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.CreateImagesGenerationsRequestImageLora>? Type987 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateImagesGenerationsRequestImageLora? Type988 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateFilesUploadRequest? Type989 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateFineTunesRequest? Type990 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<int?, global::Together.CreateFineTunesRequestBatchSize?>? Type991 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateFineTunesRequestBatchSize? Type992 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AnyOf<global::Together.FullTrainingType, global::Together.LoRATrainingType>? Type993 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateFineTunesEstimatePriceRequest? Type994 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ConfigServiceListProjectConfigsChannel? Type995 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RolloutServiceListRolloutsFilter? Type996 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EndpointServiceListEndpointEventsMinLevel? Type997 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.EndpointServiceListEndpointEventsSourceKind>? Type998 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EndpointServiceListEndpointEventsSourceKind? Type999 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VolumeServiceListModelsVisibility? Type1000 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.SupportedModelsServiceListSupportedModelsModality? Type1001 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.SupportedModelsServiceListSupportedModelsProduct? Type1002 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.SupportedModelsServiceListSupportedModelsAdapterMode? Type1003 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GetFinetuneDownloadCheckpoint? Type1004 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RealtimeTtsModel? Type1005 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RealtimeTranscriptionInputAudioFormat? Type1006 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ListModelResourcesStatu>? Type1007 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ListModelResourcesStatu? Type1008 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ListTrainingSessionsStatu>? Type1009 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ListTrainingSessionsStatu? Type1010 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ListCheckpointsType? Type1011 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RemediationServiceListRemediationsStateItem>? Type1012 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RemediationServiceListRemediationsStateItem? Type1013 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RemediationServiceListRemediationsTriggerItem>? Type1014 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RemediationServiceListRemediationsTriggerItem? Type1015 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RemediationServiceListRemediationsModeItem>? Type1016 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RemediationServiceListRemediationsModeItem? Type1017 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.HealthCheckServiceListPassiveHealthCheckAlertsStatus? Type1018 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.HealthCheckServiceListPassiveHealthCheckAlertsSeverityFilterItem>? Type1019 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.HealthCheckServiceListPassiveHealthCheckAlertsSeverityFilterItem? Type1020 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.HealthCheckServiceListPassiveHealthCheckAlertsOrderBy? Type1021 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GetBillingUsageGranularity? Type1022 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GetOrganizationBillingUsageGranularity? Type1023 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.CreateFineTunesEstimatePriceResponseVariant1, global::Together.CreateFineTunesEstimatePriceResponseVariant2>? Type1024 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateFineTunesEstimatePriceResponseVariant1? Type1025 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateFineTunesEstimatePriceResponseVariant2? Type1026 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateFineTunesEstimatePriceResponseVariant2UnavailableReason? Type1027 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.FineTunePreviewMessageError, global::Together.FineTunePreviewDetailError>? Type1028 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GetFineTunesMetricsResponse? Type1029 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::System.Collections.Generic.Dictionary<string, double>>? Type1030 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GetFineTunesModelsSupportedResponse? Type1031 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.GetFineTunesModelsSupportedResponseDetailedModel>? Type1032 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GetFineTunesModelsSupportedResponseDetailedModel? Type1033 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GetFineTunesModelsLimitsResponse? Type1034 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.BatchJob>? Type1035 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.EvaluationJob>? Type1036 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GetEvaluationModelListResponse? Type1037 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GetEvaluationStatusResponse? Type1038 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GetEvaluationStatusResponseStatus? Type1039 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.EvaluationClassifyResults, global::Together.EvaluationScoreResults, global::Together.EvaluationCompareResults>? Type1040 { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DePublicEndpoint>? ListType0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeEndpoint>? ListType1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeTrafficSplitEntry>? ListType2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeDeploymentSummary>? ListType3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<string>? ListType4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeABExperimentMember>? ListType5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeListFilesResponseFile>? ListType6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeAccessEntry>? ListType7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeInferenceInstanceType>? ListType8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeRemoteUpload>? ListType9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DePlacementProfile>? ListType10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeRemoteUploadEvent>? ListType11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeDeploymentAdapterStatus>? ListType12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeAdapterEntry>? ListType13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeRollout>? ListType14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeMetricRule>? ListType15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeRolloutStep>? ListType16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DePreviewWarning>? ListType17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeRolloutStepStatus>? ListType18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeRolloutCondition>? ListType19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeMetricResult>? ListType20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeModel>? ListType21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeSupportedModel>? ListType22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeSupportedModelInputModalitie>? ListType23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeSupportedModelOutputModalitie>? ListType24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeSupportedModelProduct>? ListType25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeSupportedModelFeature>? ListType26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeSupportedModelCapabilitie>? ListType27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeSupportedModelUnitPrice>? ListType28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeSupportedModelDeploymentProfile>? ListType29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeEndpointEvent>? ListType30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeListRevisionsResponseRevision>? ListType31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeModelConfig>? ListType32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeDeployment>? ListType33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeABExperiment>? ListType34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeCreateShadowExperimentTargetRequest>? ListType35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeShadowExperiment>? ListType36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeShadowExperimentTarget>? ListType37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeRegion>? ListType38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeComplianceAvailability>? ListType39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeTimeSeriesDataPoint>? ListType40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeDeploymentAnalyticsData>? ListType41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeCertification>? ListType42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeSelector>? ListType43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeModelConfigChannel>? ListType44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeScalingMetric>? ListType45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeRegionStatus>? ListType46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeRevisionValidationError>? ListType47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeDeploymentMetrics>? ListType48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeConfigSelector>? ListType49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeScalingPolicy>? ListType50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeModelDTypeCount>? ListType51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RlModelInput>? ListType52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RlTrainingSample>? ListType53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RlModelInputChunk>? ListType54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RlModelResources>? ListType55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RlSupportedModelComputeConfig>? ListType56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.OneOf<string, int?>>? ListType57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<double>? ListType58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<int>? ListType59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RlSampleResult>? ListType60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RlSampledSequence>? ListType61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RlPromptTopLogprobs>? ListType62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RlPolicyVersionSegment>? ListType63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RlLossFnOutput>? ListType64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RlTargetLogprobGradients>? ListType65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RlInferenceCheckpoint>? ListType66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RlTrainingCheckpoint>? ListType67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RlTrainingSession>? ListType68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RlSupportedModel>? ListType69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RlCheckpoint>? ListType70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RlCheckpointFile>? ListType71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.NodePhaseTransition>? ListType72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.AddOnCreateRequest>? ListType73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.GPUClusterVolume>? ListType74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.GPUClusterControlPlaneNode>? ListType75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.GPUClusterGPUWorkerNode>? ListType76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ClusterPhaseTransition>? ListType77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.AddOnInfo>? ListType78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.GPUClusterNodeLifecycleEvent>? ListType79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.AddOnUpdateRequest>? ListType80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.GPUClusterInfo>? ListType81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.InstanceTypesResponseType>? ListType82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RegionListResponseRegion>? ListType83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ClusterDriverVersionInfo>? ListType84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.Remediation>? ListType85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.PassiveHealthCheckAlert>? ListType86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.GPUClustersSharedVolume>? ListType87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.XidEvent>? ListType88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ModelVoices>? ListType89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ModelVoicesVoice>? ListType90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::System.Collections.Generic.List<object>, global::System.Collections.Generic.List<string>>? ListType91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<object>? ListType92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RerankResponseResult>? ListType93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.PromptPartItem>? ListType94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.CompletionChoicesDataItem>? ListType95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.CompletionChoice>? ListType96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ToolChoice>? ListType97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ChatCompletionChoicesDataItem>? ListType98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ChatCompletionMessageParam>? ListType99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ToolsPart>? ListType100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.InferenceWarning>? ListType101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ChatCompletionChunkChoice>? ListType102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.AudioTranscriptionRequestTimestampGranularities?, global::System.Collections.Generic.List<global::Together.AudioTranscriptionRequestTimestampGranularitie>>? ListType103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.AudioTranscriptionRequestTimestampGranularitie>? ListType104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.AudioTranscriptionSegment>? ListType105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.AudioTranscriptionWord>? ListType106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.AudioTranscriptionSpeakerSegment>? ListType107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.AudioTranslationRequestTimestampGranularities?, global::System.Collections.Generic.List<global::Together.AudioTranslationRequestTimestampGranularitie>>? ListType108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.AudioTranslationRequestTimestampGranularitie>? ListType109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<string, global::System.Collections.Generic.List<string>>? ListType110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.EmbeddingsResponseDataItem>? ListType111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DataItem>? ListType112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.FileResponse>? ListType113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.FineTuneEvent>? ListType114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.FineTunePreviewRow>? ListType115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::System.Collections.Generic.List<int>>? ListType116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.FinetuneResponseTruncated>? ListType117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.FineTuneCheckpoint>? ListType118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.QuantizationEvent>? ListType119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.QuantizationJob>? ListType120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.EvaluationJobStatusUpdate>? ListType121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.VideoFrameImageInput>? ListType122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.VideoRef>? ListType123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.OneOf<string, global::Together.AudioRef>>? ListType124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.EnvironmentVariable>? ListType125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ModelMount>? ListType126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.VolumeMount>? ListType127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeploymentResponseItem>? ListType128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RevisionEventItem>? ListType129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.SecretResponseItem>? ListType130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.VolumeResponseItem>? ListType131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.FileInfo>? ListType132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.Project>? ListType133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.BillingUsageWindow>? ListType134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.BillingUsageLineItem>? ListType135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<string, global::System.Collections.Generic.List<global::Together.ResponsesInputItem>>? ListType136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ResponsesInputItem>? ListType137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ResponsesTool>? ListType138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ResponsesCreateRequestIncludeItem>? ListType139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<string, global::System.Collections.Generic.List<global::Together.ResponsesInputContentPart>>? ListType140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ResponsesInputContentPart>? ListType141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ResponsesFunctionTool>? ListType142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ResponsesOutputItem>? ListType143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ResponsesOutputText>? ListType144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ResponsesReasoningItemContentItem>? ListType145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.OneOf<global::Together.ResponsesFunctionTool, global::Together.ResponsesNamespaceTool>>? ListType146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.CreateImagesGenerationsRequestImageLora>? ListType147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.EndpointServiceListEndpointEventsSourceKind>? ListType148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ListModelResourcesStatu>? ListType149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ListTrainingSessionsStatu>? ListType150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RemediationServiceListRemediationsStateItem>? ListType151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RemediationServiceListRemediationsTriggerItem>? ListType152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RemediationServiceListRemediationsModeItem>? ListType153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.HealthCheckServiceListPassiveHealthCheckAlertsSeverityFilterItem>? ListType154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<string, double>>? ListType155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.GetFineTunesModelsSupportedResponseDetailedModel>? ListType156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.BatchJob>? ListType157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.EvaluationJob>? ListType158 { get; set; }
    }
}