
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
        public global::Together.RlScoreCenteringImportanceWeighting? Type321 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlScoreCenteringKLEstimator? Type322 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlScoreCenteringLossParams? Type323 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlLossFnOutput? Type324 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Together.RlTensorData>? Type325 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlTensorData? Type326 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<double>? Type327 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlTensorDataDtype? Type328 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<int>? Type329 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RlStabilityInfoSegment>? Type330 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlStabilityInfoSegment? Type331 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlPolicyVersionSegment? Type332 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlPromptTopLogprobs? Type333 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlOptimStepOperation? Type334 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlTrainingOperationStatus? Type335 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlOptimStepResult? Type336 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlTrainingOperationError? Type337 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlWeightsSyncOperation? Type338 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlWeightsSyncResult? Type339 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlSampleOperation? Type340 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlSampleBatchResult? Type341 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RlSampleResult>? Type342 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlSampleResult? Type343 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RlSampledSequence>? Type344 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlSampledSequence? Type345 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RlPromptTopLogprobs>? Type346 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RlPolicyVersionSegment>? Type347 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlStopReason? Type348 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlForwardBackwardOperation? Type349 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlForwardBackwardResult? Type350 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RlLossFnOutput>? Type351 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlCustomForwardBackwardBody? Type352 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RlTargetLogprobGradients>? Type353 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlTargetLogprobGradients? Type354 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlCustomForwardBackwardOperation? Type355 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlCustomForwardBackwardResult? Type356 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlTrainingOperationErrorCode? Type357 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlStartTrainingSessionRequest? Type358 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlLoraConfig? Type359 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlTrainingSessionMetadata? Type360 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlUpdateTrainingSessionRequest? Type361 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlTrainingSessionStatus? Type362 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlTrainingSessionError? Type363 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlTrainingSessionErrorCode? Type364 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlWandbMetadata? Type365 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlSessionPolicyState? Type366 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlTrainingSession? Type367 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RlInferenceCheckpoint>? Type368 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlInferenceCheckpoint? Type369 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RlTrainingCheckpoint>? Type370 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlTrainingCheckpoint? Type371 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlTrainingSessionsListResponse? Type372 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RlTrainingSession>? Type373 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlSupportedModelsListResponse? Type374 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RlSupportedModel>? Type375 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlAdamConfig? Type376 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlMuonConfig? Type377 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlMuonScalingStrategy? Type378 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlInferenceCheckpointOperation? Type379 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlInferenceCheckpointResult? Type380 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlInferenceCheckpointRegistration? Type381 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlModelRegistryArtifact? Type382 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlTrainingCheckpointResult? Type383 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlTrainingCheckpointOperation? Type384 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlCheckpointsListResponse? Type385 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RlCheckpoint>? Type386 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlCheckpoint? Type387 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlCheckpointType? Type388 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlCheckpointVariant? Type389 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlCheckpointFile? Type390 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<string, long?>? Type391 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RlCheckpointDownloadResponse? Type392 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RlCheckpointFile>? Type393 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ErrorResponse? Type394 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterControlPlaneNode? Type395 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.NodePhaseTransition>? Type396 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.NodePhaseTransition? Type397 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterCreateRequest? Type398 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterCreateRequestNvidiaVersion? Type399 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterCreateRequestLegacyNvidia? Type400 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterCreateRequestCommon? Type401 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterCreateRequestCommonClusterType? Type402 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterCreateRequestCommonGpuType? Type403 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClustersSharedVolumeCreateRequest? Type404 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterCreateRequestCommonBillingType? Type405 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OIDCConfig? Type406 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AcceptanceTestsParams? Type407 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.InstanceClusterConfig? Type408 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.AddOnCreateRequest>? Type409 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AddOnCreateRequest? Type410 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterGPUWorkerNode? Type411 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.Remediation? Type412 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterInfo? Type413 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterInfoClusterType? Type414 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterInfoGpuType? Type415 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.GPUClusterVolume>? Type416 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterVolume? Type417 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterInfoStatus? Type418 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.GPUClusterControlPlaneNode>? Type419 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.GPUClusterGPUWorkerNode>? Type420 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ClusterPhaseTransition>? Type421 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ClusterPhaseTransition? Type422 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterInfoBillingType? Type423 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.AddOnInfo>? Type424 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AddOnInfo? Type425 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.GPUClusterNodeLifecycleEvent>? Type426 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterNodeLifecycleEvent? Type427 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterUpdateRequest? Type428 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterUpdateRequestClusterType? Type429 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.AddOnUpdateRequest>? Type430 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AddOnUpdateRequest? Type431 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusters? Type432 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.GPUClusterInfo>? Type433 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.InstanceTypesResponse? Type434 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.InstanceTypesResponseType>? Type435 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.InstanceTypesResponseType? Type436 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterCapacity? Type437 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RegionListResponse? Type438 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RegionListResponseRegion>? Type439 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RegionListResponseRegion? Type440 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ClusterDriverVersionInfo>? Type441 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ClusterDriverVersionInfo? Type442 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AcceptanceTestsParamsDcgmDiagLevel? Type443 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AddOnConfig? Type444 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DashboardConfig? Type445 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.IngressConfig? Type446 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.SlurmWebConfig? Type447 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.HeadlampConfig? Type448 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AddOnState? Type449 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DashboardState? Type450 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.IngressState? Type451 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.SlurmWebState? Type452 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.HeadlampState? Type453 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CommentBody? Type454 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ApproveRemediationRequest? Type455 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ApproveRemediationRequestMode? Type456 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ClusterAddOnCreateRequest? Type457 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ClusterAddOnDeleteResponse? Type458 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ClusterAddOnUpdateRequest? Type459 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ClusterAddOnsListResponse? Type460 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ClusterIngressConfig? Type461 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ClusterPhaseTransitionPhase? Type462 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClusterDeleteResponse? Type463 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.InstanceClusterConfigLoadBalancer? Type464 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.SlurmStartupScripts? Type465 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ObservabilityConfig? Type466 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ListRemediationsResponse? Type467 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.Remediation>? Type468 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.NodePhaseTransitionPhase? Type469 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ListPassiveHealthCheckAlertsResponse? Type470 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.PassiveHealthCheckAlert>? Type471 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.PassiveHealthCheckAlert? Type472 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.PHCAnnotation? Type473 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.XidDetail? Type474 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.SlurmNodeUnavailableDetail? Type475 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.PassiveHealthCheckAlertSeverity? Type476 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RemediationMode? Type477 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RemediationTrigger? Type478 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RemediationState? Type479 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClustersSharedVolumeDeleteResponse? Type480 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClustersSharedVolume? Type481 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClustersSharedVolumeStatus? Type482 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClustersSharedVolumeUpdateRequest? Type483 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GPUClustersSharedVolumes? Type484 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.GPUClustersSharedVolume>? Type485 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.XidEvent>? Type486 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.XidEvent? Type487 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ListVoicesResponse? Type488 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ModelVoices>? Type489 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ModelVoices? Type490 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ModelVoicesVoice>? Type491 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ModelVoicesVoice? Type492 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RerankRequest? Type493 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AnyOf<global::Together.RerankRequestModel?, string>? Type494 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RerankRequestModel? Type495 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::System.Collections.Generic.IList<object>, global::System.Collections.Generic.IList<string>>? Type496 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<object>? Type497 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RerankResponse? Type498 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RerankResponseResult>? Type499 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RerankResponseResult? Type500 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RerankResponseResultDocument? Type501 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.UsageData? Type502 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ErrorData? Type503 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ErrorDataError? Type504 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FinishReason? Type505 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.LogprobsPart? Type506 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.PromptPartItem>? Type507 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.PromptPartItem? Type508 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.InferenceWarning? Type509 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.CompletionChoicesDataItem>? Type510 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CompletionChoicesDataItem? Type511 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CompletionRequest? Type512 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AnyOf<global::Together.CompletionRequestModel?, string>? Type513 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CompletionRequestModel? Type514 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AnyOf<global::Together.CompletionRequestSafetyModel?, string>? Type515 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CompletionRequestSafetyModel? Type516 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CompletionResponse? Type517 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CompletionStream? Type518 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CompletionEvent? Type519 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.StreamSentinel? Type520 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CompletionChunk? Type521 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CompletionToken? Type522 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.CompletionChoice>? Type523 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CompletionChoice? Type524 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AllOf<global::Together.UsageData, object>? Type525 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AllOf<global::Together.FinishReason?, object>? Type526 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CompletionChoiceDelta? Type527 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CompletionChoiceDeltaRole? Type528 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ToolChoice>? Type529 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ToolChoice? Type530 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ChatCompletionChoicesDataItem>? Type531 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionChoicesDataItem? Type532 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionMessage? Type533 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AllOf<object, global::Together.LogprobsPart>? Type534 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionMessageRole? Type535 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionTool? Type536 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionToolType? Type537 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionToolFunction? Type538 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionRequest? Type539 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ChatCompletionMessageParam>? Type540 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionMessageParam? Type541 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionRequestContextLengthExceededBehavior? Type542 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.ChatCompletionRequestFunctionCallEnum?, global::Together.ChatCompletionRequestFunctionCallEnum2>? Type543 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionRequestFunctionCallEnum? Type544 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionRequestFunctionCallEnum2? Type545 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponseFormat? Type546 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponseFormatText? Type547 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponseFormatJsonSchema? Type548 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponseFormatJsonObject? Type549 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionRequestResponseFormatDiscriminator? Type550 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionRequestResponseFormatDiscriminatorType? Type551 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ToolsPart>? Type552 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ToolsPart? Type553 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<string, global::Together.ToolChoice>? Type554 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionRequestReasoningEffort? Type555 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionRequestReasoning? Type556 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponseFormatTextType? Type557 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponseFormatJsonObjectType? Type558 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponseFormatJsonSchemaType? Type559 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponseFormatJsonSchemaJsonSchema? Type560 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponseFormatJsonSchemaSchema? Type561 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionSystemMessageParam? Type562 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageParam? Type563 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionAssistantMessageParam? Type564 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionToolMessageParam? Type565 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionSystemMessageParamRole? Type566 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageContent? Type567 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageParamRole? Type568 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageContentMultimodalItemVariant1? Type569 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageContentMultimodalItemVariant1Type? Type570 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageContentMultimodalItemVariant2? Type571 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageContentMultimodalItemVariant2Type? Type572 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageContentMultimodalItemVariant2ImageUrl? Type573 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageContentMultimodalItemVideo? Type574 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageContentMultimodalItemVideoType? Type575 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageContentMultimodalItemVideoVideoUrl? Type576 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageContentMultimodalItemAudio? Type577 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageContentMultimodalItemAudioType? Type578 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageContentMultimodalItemAudioAudioUrl? Type579 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageContentMultimodalItemInputAudio? Type580 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageContentMultimodalItemInputAudioType? Type581 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageContentMultimodalItemInputAudioInputAudio? Type582 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionUserMessageContentMultimodalItemInputAudioInputAudioFormat? Type583 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionAssistantMessageParamRole? Type584 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionToolMessageParamRole? Type585 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionResponse? Type586 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.InferenceWarning>? Type587 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionStream? Type588 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionEvent? Type589 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionChunk? Type590 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ChatCompletionChunkChoice>? Type591 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionChunkChoice? Type592 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionChunkChoiceDelta? Type593 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionChunkChoiceDeltaRole? Type594 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioSpeechRequest? Type595 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AnyOf<global::Together.AudioSpeechRequestModel?, string>? Type596 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioSpeechRequestModel? Type597 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioSpeechRequestResponseFormat? Type598 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioSpeechRequestResponseEncoding? Type599 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioSpeechRequestExtraParams? Type600 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranscriptionRequest? Type601 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<byte[], string>? Type602 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public byte[]? Type603 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranscriptionRequestModel? Type604 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranscriptionRequestResponseFormat? Type605 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.AudioTranscriptionRequestTimestampGranularities?, global::System.Collections.Generic.IList<global::Together.AudioTranscriptionRequestTimestampGranularitie>>? Type606 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranscriptionRequestTimestampGranularities? Type607 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.AudioTranscriptionRequestTimestampGranularitie>? Type608 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranscriptionRequestTimestampGranularitie? Type609 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranscriptionResponse? Type610 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranscriptionJsonResponse? Type611 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranscriptionVerboseJsonResponse? Type612 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.AudioTranscriptionSegment>? Type613 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranscriptionSegment? Type614 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.AudioTranscriptionWord>? Type615 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranscriptionWord? Type616 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.AudioTranscriptionSpeakerSegment>? Type617 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranscriptionSpeakerSegment? Type618 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranslationRequest? Type619 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranslationRequestModel? Type620 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranslationRequestResponseFormat? Type621 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.AudioTranslationRequestTimestampGranularities?, global::System.Collections.Generic.IList<global::Together.AudioTranslationRequestTimestampGranularitie>>? Type622 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranslationRequestTimestampGranularities? Type623 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.AudioTranslationRequestTimestampGranularitie>? Type624 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranslationRequestTimestampGranularitie? Type625 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranslationResponse? Type626 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranslationJsonResponse? Type627 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioTranslationVerboseJsonResponse? Type628 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioSpeechStreamResponse? Type629 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioSpeechStreamEvent? Type630 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioSpeechStreamChunk? Type631 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.StreamSentinelData? Type632 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionToken? Type633 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionChoice? Type634 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionChoiceDelta? Type635 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ChatCompletionChoiceDeltaRole? Type636 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EmbeddingsRequest? Type637 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AnyOf<global::Together.EmbeddingsRequestModel?, string>? Type638 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EmbeddingsRequestModel? Type639 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<string, global::System.Collections.Generic.IList<string>>? Type640 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EmbeddingsResponse? Type641 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.EmbeddingsResponseDataItem>? Type642 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EmbeddingsResponseDataItem? Type643 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ImageResponse? Type644 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DataItem>? Type645 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DataItem? Type646 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ImageResponseDataB64? Type647 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ImageResponseDataUrl? Type648 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ImageResponseDataItemDiscriminator? Type649 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ImageResponseDataItemDiscriminatorType? Type650 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ImageResponseDataB64Type? Type651 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ImageResponseDataUrlType? Type652 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ToolsPartFunction? Type653 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ToolChoiceType? Type654 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ToolChoiceFunction? Type655 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FileResponse? Type656 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FilePurpose? Type657 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FileType? Type658 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FileProcessingStatus? Type659 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FileValidationReport? Type660 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.DateTimeOffset? Type661 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FileResponseDeletionReason? Type662 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FileValidationReportErrorType? Type663 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FileList? Type664 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.FileResponse>? Type665 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FileDeleteResponse? Type666 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FinetuneResponse? Type667 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Guid? Type668 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<int?, global::Together.FinetuneResponseBatchSize?>? Type669 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FinetuneResponseBatchSize? Type670 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.LRScheduler? Type671 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<bool?, global::Together.FinetuneResponseTrainOnInputs?>? Type672 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FinetuneResponseTrainOnInputs? Type673 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.TrainingMethodSFT, global::Together.TrainingMethodDPO>? Type674 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.TrainingMethodSFT? Type675 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.TrainingMethodDPO? Type676 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.FullTrainingType, global::Together.LoRATrainingType>? Type677 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FullTrainingType? Type678 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.LoRATrainingType? Type679 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.MultimodalParams? Type680 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FinetuneJobStatus? Type681 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.FineTuneEvent>? Type682 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FineTuneEvent? Type683 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FineTuneProgress? Type684 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FinetuneResponseTruncated? Type685 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FinetuneDeleteResponse? Type686 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FineTunePreviewRequest? Type687 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FineTunePreviewRequestTrainingMethod? Type688 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FineTunePreviewResponse? Type689 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FineTunePreviewResponseDatasetFormat? Type690 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.FineTunePreviewRow>? Type691 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FineTunePreviewRow? Type692 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<int>>? Type693 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FineTunePreviewMessageError? Type694 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FineTunePreviewDetailError? Type695 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FineTuneModelLimits? Type696 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FineTuneModelLimitsFullTraining? Type697 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FineTuneModelLimitsLoraTraining? Type698 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FinetuneEventLevels? Type699 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FinetuneEventType? Type700 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FinetuneTruncatedList? Type701 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.FinetuneResponseTruncated>? Type702 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FinetuneListEvents? Type703 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FineTuneTokenizedDatasetRetrieveResponse? Type704 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FinetuneListCheckpoints? Type705 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.FineTuneCheckpoint>? Type706 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FineTuneCheckpoint? Type707 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FineTuneCheckpointCheckpoint? Type708 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ShapingJobType? Type709 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ShapingJobStatus? Type710 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EventLevel? Type711 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.BaseShapingJob? Type712 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QuantizationRequest? Type713 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QuantizationPipelineInputs? Type714 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QuantizationEstimate? Type715 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QuantizationPipelineConfiguration? Type716 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QuantizationPipelineSpec? Type717 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QuantizationResults? Type718 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QuantizationJob? Type719 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QuantizationJobVariant2? Type720 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.QuantizationEvent>? Type721 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QuantizationEvent? Type722 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.BaseShapingEvent? Type723 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QuantizationEventVariant2? Type724 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QuantizationEventVariant2Type? Type725 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EventsList? Type726 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ShapingJobsList? Type727 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.QuantizationJob>? Type728 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FullTrainingTypeType? Type729 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.LoRATrainingTypeType? Type730 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.TrainingMethodSFTMethod? Type731 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<bool?, global::Together.TrainingMethodSFTTrainOnInputs?>? Type732 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.TrainingMethodSFTTrainOnInputs? Type733 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.TrainingMethodDPOMethod? Type734 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.LRSchedulerLrSchedulerType? Type735 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.LinearLRSchedulerArgs, global::Together.CosineLRSchedulerArgs>? Type736 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.LinearLRSchedulerArgs? Type737 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CosineLRSchedulerArgs? Type738 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateBatchRequest? Type739 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateBatchRequestEndpoint? Type740 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.BatchErrorResponse? Type741 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.BatchJobWithWarning? Type742 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.BatchJob? Type743 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.BatchJobStatus? Type744 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationTypedRequest? Type745 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationTypedRequestType? Type746 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.EvaluationClassifyParameters, global::Together.EvaluationScoreParameters, global::Together.EvaluationCompareParameters>? Type747 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationClassifyParameters? Type748 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationScoreParameters? Type749 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationCompareParameters? Type750 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationJudgeModelConfig? Type751 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationModelOrString? Type752 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.EvaluationModelRequest, string>? Type753 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationModelRequest? Type754 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationJudgeModelConfigModelSource? Type755 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationModelRequestModelSource? Type756 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationResponse? Type757 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationResponseStatus? Type758 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationJob? Type759 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationJobType? Type760 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationJobStatus? Type761 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.EvaluationJobStatusUpdate>? Type762 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationJobStatusUpdate? Type763 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.EvaluationClassifyResults, global::Together.EvaluationScoreResults, global::Together.EvaluationCompareResults, global::Together.EvaluationJobResults>? Type764 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationClassifyResults? Type765 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationScoreResults? Type766 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationCompareResults? Type767 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationJobResults? Type768 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EvaluationScoreResultsAggregatedScores? Type769 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateVideoBody? Type770 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VideoOutputFormat? Type771 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VideoMedia? Type772 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VideoStatus? Type773 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VideoFrameImageInput? Type774 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AnyOf<double?, global::Together.VideoFrameImageInputFrame?>? Type775 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VideoFrameImageInputFrame? Type776 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.VideoFrameImageInput>? Type777 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.VideoRef>? Type778 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VideoRef? Type779 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<string, global::Together.VideoRef>? Type780 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.OneOf<string, global::Together.AudioRef>>? Type781 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<string, global::Together.AudioRef>? Type782 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AudioRef? Type783 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VideoJob? Type784 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VideoJobError? Type785 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VideoJobOutputs? Type786 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ContainerStatus? Type787 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.SignedURLResponse? Type788 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateDeploymentRequest? Type789 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.HTTPAutoscalingConfig, global::Together.QueueAutoscalingConfig, global::Together.CustomMetricAutoscalingConfig>? Type790 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.HTTPAutoscalingConfig? Type791 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QueueAutoscalingConfig? Type792 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CustomMetricAutoscalingConfig? Type793 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateDeploymentRequestCapacityType? Type794 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.EnvironmentVariable>? Type795 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EnvironmentVariable? Type796 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateDeploymentRequestGpuType? Type797 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ModelMount>? Type798 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ModelMount? Type799 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.VolumeMount>? Type800 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VolumeMount? Type801 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateSecretRequest? Type802 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateVolumeRequest? Type803 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VolumeContentRequest? Type804 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VolumeType? Type805 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeploymentListResponse? Type806 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.DeploymentResponseItem>? Type807 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeploymentResponseItem? Type808 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeploymentLogs? Type809 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeploymentResponseItemCapacityType? Type810 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeploymentResponseItemGpuType? Type811 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Together.ReplicaEvent>? Type812 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ReplicaEvent? Type813 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.DeploymentStatus? Type814 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RevisionDetailResponse? Type815 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RevisionDetailResponseCapacityType? Type816 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RevisionEventItem? Type817 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RevisionEventItemAction? Type818 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RevisionEventListResponse? Type819 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RevisionEventItem>? Type820 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RollbackDeploymentRequest? Type821 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.HTTPAutoscalingConfigMetric? Type822 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QueueAutoscalingConfigMetric? Type823 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CustomMetricAutoscalingConfigMetric? Type824 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.KubernetesEvent? Type825 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ListSecretsResponse? Type826 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.SecretResponseItem>? Type827 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.SecretResponseItem? Type828 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ListVolumesResponse? Type829 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.VolumeResponseItem>? Type830 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VolumeResponseItem? Type831 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.UpdateDeploymentRequest? Type832 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.UpdateDeploymentRequestCapacityType? Type833 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.UpdateDeploymentRequestGpuType? Type834 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.UpdateSecretRequest? Type835 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.UpdateVolumeRequest? Type836 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VolumeContent? Type837 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VolumeStatus? Type838 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Together.VersionHistoryItem>? Type839 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VersionHistoryItem? Type840 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VolumeOrigin? Type841 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VolumeContentRequestType? Type842 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.FileInfo>? Type843 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FileInfo? Type844 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VolumeContentType? Type845 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.S3Origin? Type846 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QueueError? Type847 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QueueMetricsResponse? Type848 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QueueCancelRequest? Type849 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QueueCancelResponse? Type850 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QueueCancelResponseStatus? Type851 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QueueClearRequest? Type852 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QueueClearResponse? Type853 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QueueJobRequest? Type854 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QueueJobResponse? Type855 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QueueJobStatusResponse? Type856 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.QueueJobStatusResponseStatus? Type857 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.WhoamiApiKey? Type858 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.WhoamiOrganization? Type859 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.WhoamiProject? Type860 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.WhoamiUser? Type861 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.WhoamiProjectApiKey? Type862 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.WhoamiProjectApiKeyType? Type863 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.WhoamiOrgApiKey? Type864 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.WhoamiOrgApiKeyType? Type865 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.WhoamiUserJwt? Type866 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.WhoamiUserJwtType? Type867 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.WhoamiUserOrgJwt? Type868 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.WhoamiUserOrgJwtType? Type869 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.WhoamiUserOrgProjectJwt? Type870 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.WhoamiUserOrgProjectJwtType? Type871 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.WhoamiResponse? Type872 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.WhoamiResponseDiscriminator? Type873 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.WhoamiResponseDiscriminatorType? Type874 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.Project? Type875 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ListProjectsResponse? Type876 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.Project>? Type877 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.BillingUsageReport? Type878 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.BillingUsageWindow>? Type879 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.BillingUsageWindow? Type880 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.BillingUsageLineItem>? Type881 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.BillingUsageLineItem? Type882 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.UsageBillingLineItem? Type883 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FixedBillingLineItem? Type884 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.BillingUsageLineItemDiscriminator? Type885 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.BillingUsageLineItemDiscriminatorType? Type886 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.UsageBillingLineItemType? Type887 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.UsageBillingLineItemAppliedCredit? Type888 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.UsageBillingLineItemAppliedCreditType? Type889 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FixedBillingLineItemType? Type890 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FixedBillingLineItemAppliedCredit? Type891 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.FixedBillingLineItemAppliedCreditType? Type892 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesCreateRequest? Type893 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<string, global::System.Collections.Generic.IList<global::Together.ResponsesInputItem>>? Type894 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ResponsesInputItem>? Type895 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesInputItem? Type896 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ResponsesTool>? Type897 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesTool? Type898 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesToolChoice? Type899 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesTextConfig? Type900 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesReasoningConfig? Type901 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ResponsesCreateRequestIncludeItem>? Type902 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesCreateRequestIncludeItem? Type903 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesCreateRequestTruncation? Type904 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesInputMessage? Type905 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesReasoningItem? Type906 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesFunctionCall? Type907 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesFunctionCallOutput? Type908 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesCustomToolCall? Type909 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesCustomToolCallOutput? Type910 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesToolSearchCall? Type911 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesToolSearchOutput? Type912 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesInputMessageType? Type913 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesInputMessageRole? Type914 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<string, global::System.Collections.Generic.IList<global::Together.ResponsesInputContentPart>>? Type915 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ResponsesInputContentPart>? Type916 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesInputContentPart? Type917 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesInputContentPartVariant1? Type918 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesInputContentPartVariant1Type? Type919 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesInputContentPartVariant2? Type920 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesInputContentPartVariant2Type? Type921 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesInputContentPartVariant2Detail? Type922 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesFunctionTool? Type923 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesCustomTool? Type924 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesToolSearchTool? Type925 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesNamespaceTool? Type926 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesFunctionToolType? Type927 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesCustomToolType? Type928 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.ResponsesCustomToolFormatVariant1, global::Together.ResponsesCustomToolFormatVariant2>? Type929 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesCustomToolFormatVariant1? Type930 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesCustomToolFormatVariant1Type? Type931 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesCustomToolFormatVariant2? Type932 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesCustomToolFormatVariant2Type? Type933 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesCustomToolFormatVariant2Syntax? Type934 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesToolSearchToolType? Type935 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesToolSearchToolExecution? Type936 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesNamespaceToolType? Type937 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ResponsesFunctionTool>? Type938 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesToolChoiceEnum? Type939 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesToolChoiceEnum2? Type940 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesToolChoiceEnumType? Type941 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.ResponsesTextConfigFormatVariant1, global::Together.ResponsesTextConfigFormatVariant2, global::Together.ResponsesTextConfigFormatVariant3>? Type942 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesTextConfigFormatVariant1? Type943 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesTextConfigFormatVariant1Type? Type944 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesTextConfigFormatVariant2? Type945 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesTextConfigFormatVariant2Type? Type946 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesTextConfigFormatVariant3? Type947 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesTextConfigFormatVariant3Type? Type948 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesTextConfigVerbosity? Type949 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesReasoningConfigEffort? Type950 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesReasoningConfigSummary? Type951 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesObject? Type952 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesObjectStatus? Type953 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesObjectError? Type954 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesObjectIncompleteDetails? Type955 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ResponsesOutputItem>? Type956 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesOutputItem? Type957 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesUsage? Type958 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesOutputMessage? Type959 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesOutputMessageType? Type960 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesOutputMessageRole? Type961 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesOutputMessageStatus? Type962 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ResponsesOutputText>? Type963 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesOutputText? Type964 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesOutputTextType? Type965 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesReasoningItemType? Type966 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesReasoningItemStatus? Type967 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ResponsesReasoningItemContentItem>? Type968 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesReasoningItemContentItem? Type969 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesReasoningItemContentItemType? Type970 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesFunctionCallType? Type971 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesFunctionCallStatus? Type972 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesFunctionCallOutputType? Type973 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesCustomToolCallType? Type974 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesCustomToolCallStatus? Type975 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesCustomToolCallOutputType? Type976 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesToolSearchCallType? Type977 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesToolSearchCallExecution? Type978 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesToolSearchCallStatus? Type979 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesToolSearchOutputType? Type980 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesToolSearchOutputExecution? Type981 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesToolSearchOutputStatus? Type982 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.OneOf<global::Together.ResponsesFunctionTool, global::Together.ResponsesNamespaceTool>>? Type983 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.ResponsesFunctionTool, global::Together.ResponsesNamespaceTool>? Type984 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesUsageInputTokensDetails? Type985 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesUsageOutputTokensDetails? Type986 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesStreamEvent? Type987 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesStreamEventType? Type988 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateImagesGenerationsRequest? Type989 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AnyOf<global::Together.CreateImagesGenerationsRequestModel?, string>? Type990 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateImagesGenerationsRequestModel? Type991 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateImagesGenerationsRequestResponseFormat? Type992 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateImagesGenerationsRequestOutputFormat? Type993 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.CreateImagesGenerationsRequestImageLora>? Type994 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateImagesGenerationsRequestImageLora? Type995 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateFilesUploadRequest? Type996 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateFineTunesRequest? Type997 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<int?, global::Together.CreateFineTunesRequestBatchSize?>? Type998 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateFineTunesRequestBatchSize? Type999 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.AnyOf<global::Together.FullTrainingType, global::Together.LoRATrainingType>? Type1000 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateFineTunesEstimatePriceRequest? Type1001 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ConfigServiceListProjectConfigsChannel? Type1002 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RolloutServiceListRolloutsFilter? Type1003 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EndpointServiceListEndpointEventsMinLevel? Type1004 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.EndpointServiceListEndpointEventsSourceKind>? Type1005 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.EndpointServiceListEndpointEventsSourceKind? Type1006 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.VolumeServiceListModelsVisibility? Type1007 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.SupportedModelsServiceListSupportedModelsModality? Type1008 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.SupportedModelsServiceListSupportedModelsProduct? Type1009 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.SupportedModelsServiceListSupportedModelsAdapterMode? Type1010 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GetFinetuneDownloadCheckpoint? Type1011 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RealtimeTtsModel? Type1012 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RealtimeTranscriptionInputAudioFormat? Type1013 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ListModelResourcesStatu>? Type1014 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ListModelResourcesStatu? Type1015 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.ListTrainingSessionsStatu>? Type1016 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ListTrainingSessionsStatu? Type1017 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ListTrainingSessionsOrderBy? Type1018 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.ListCheckpointsType? Type1019 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RemediationServiceListRemediationsStateItem>? Type1020 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RemediationServiceListRemediationsStateItem? Type1021 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RemediationServiceListRemediationsTriggerItem>? Type1022 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RemediationServiceListRemediationsTriggerItem? Type1023 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.RemediationServiceListRemediationsModeItem>? Type1024 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.RemediationServiceListRemediationsModeItem? Type1025 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.HealthCheckServiceListPassiveHealthCheckAlertsStatus? Type1026 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.HealthCheckServiceListPassiveHealthCheckAlertsSeverityFilterItem>? Type1027 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.HealthCheckServiceListPassiveHealthCheckAlertsSeverityFilterItem? Type1028 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.HealthCheckServiceListPassiveHealthCheckAlertsOrderBy? Type1029 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GetBillingUsageGranularity? Type1030 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GetOrganizationBillingUsageGranularity? Type1031 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.CreateFineTunesEstimatePriceResponseVariant1, global::Together.CreateFineTunesEstimatePriceResponseVariant2>? Type1032 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateFineTunesEstimatePriceResponseVariant1? Type1033 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateFineTunesEstimatePriceResponseVariant2? Type1034 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.CreateFineTunesEstimatePriceResponseVariant2UnavailableReason? Type1035 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.FineTunePreviewMessageError, global::Together.FineTunePreviewDetailError>? Type1036 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GetFineTunesMetricsResponse? Type1037 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::System.Collections.Generic.Dictionary<string, double>>? Type1038 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GetFineTunesModelsSupportedResponse? Type1039 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.GetFineTunesModelsSupportedResponseDetailedModel>? Type1040 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GetFineTunesModelsSupportedResponseDetailedModel? Type1041 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GetFineTunesModelsLimitsResponse? Type1042 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.BatchJob>? Type1043 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Together.EvaluationJob>? Type1044 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GetEvaluationModelListResponse? Type1045 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GetEvaluationStatusResponse? Type1046 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.GetEvaluationStatusResponseStatus? Type1047 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.EvaluationClassifyResults, global::Together.EvaluationScoreResults, global::Together.EvaluationCompareResults>? Type1048 { get; set; }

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
        public global::System.Collections.Generic.List<global::Together.RlStabilityInfoSegment>? ListType60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RlSampleResult>? ListType61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RlSampledSequence>? ListType62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RlPromptTopLogprobs>? ListType63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RlPolicyVersionSegment>? ListType64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RlLossFnOutput>? ListType65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RlTargetLogprobGradients>? ListType66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RlInferenceCheckpoint>? ListType67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RlTrainingCheckpoint>? ListType68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RlTrainingSession>? ListType69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RlSupportedModel>? ListType70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RlCheckpoint>? ListType71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RlCheckpointFile>? ListType72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.NodePhaseTransition>? ListType73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.AddOnCreateRequest>? ListType74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.GPUClusterVolume>? ListType75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.GPUClusterControlPlaneNode>? ListType76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.GPUClusterGPUWorkerNode>? ListType77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ClusterPhaseTransition>? ListType78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.AddOnInfo>? ListType79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.GPUClusterNodeLifecycleEvent>? ListType80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.AddOnUpdateRequest>? ListType81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.GPUClusterInfo>? ListType82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.InstanceTypesResponseType>? ListType83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RegionListResponseRegion>? ListType84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ClusterDriverVersionInfo>? ListType85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.Remediation>? ListType86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.PassiveHealthCheckAlert>? ListType87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.GPUClustersSharedVolume>? ListType88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.XidEvent>? ListType89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ModelVoices>? ListType90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ModelVoicesVoice>? ListType91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::System.Collections.Generic.List<object>, global::System.Collections.Generic.List<string>>? ListType92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<object>? ListType93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RerankResponseResult>? ListType94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.PromptPartItem>? ListType95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.CompletionChoicesDataItem>? ListType96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.CompletionChoice>? ListType97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ToolChoice>? ListType98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ChatCompletionChoicesDataItem>? ListType99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ChatCompletionMessageParam>? ListType100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ToolsPart>? ListType101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.InferenceWarning>? ListType102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ChatCompletionChunkChoice>? ListType103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.AudioTranscriptionRequestTimestampGranularities?, global::System.Collections.Generic.List<global::Together.AudioTranscriptionRequestTimestampGranularitie>>? ListType104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.AudioTranscriptionRequestTimestampGranularitie>? ListType105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.AudioTranscriptionSegment>? ListType106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.AudioTranscriptionWord>? ListType107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.AudioTranscriptionSpeakerSegment>? ListType108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<global::Together.AudioTranslationRequestTimestampGranularities?, global::System.Collections.Generic.List<global::Together.AudioTranslationRequestTimestampGranularitie>>? ListType109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.AudioTranslationRequestTimestampGranularitie>? ListType110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<string, global::System.Collections.Generic.List<string>>? ListType111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.EmbeddingsResponseDataItem>? ListType112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DataItem>? ListType113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.FileResponse>? ListType114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.FineTuneEvent>? ListType115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.FineTunePreviewRow>? ListType116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::System.Collections.Generic.List<int>>? ListType117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.FinetuneResponseTruncated>? ListType118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.FineTuneCheckpoint>? ListType119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.QuantizationEvent>? ListType120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.QuantizationJob>? ListType121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.EvaluationJobStatusUpdate>? ListType122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.VideoFrameImageInput>? ListType123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.VideoRef>? ListType124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.OneOf<string, global::Together.AudioRef>>? ListType125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.EnvironmentVariable>? ListType126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ModelMount>? ListType127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.VolumeMount>? ListType128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.DeploymentResponseItem>? ListType129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RevisionEventItem>? ListType130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.SecretResponseItem>? ListType131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.VolumeResponseItem>? ListType132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.FileInfo>? ListType133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.Project>? ListType134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.BillingUsageWindow>? ListType135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.BillingUsageLineItem>? ListType136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<string, global::System.Collections.Generic.List<global::Together.ResponsesInputItem>>? ListType137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ResponsesInputItem>? ListType138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ResponsesTool>? ListType139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ResponsesCreateRequestIncludeItem>? ListType140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Together.OneOf<string, global::System.Collections.Generic.List<global::Together.ResponsesInputContentPart>>? ListType141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ResponsesInputContentPart>? ListType142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ResponsesFunctionTool>? ListType143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ResponsesOutputItem>? ListType144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ResponsesOutputText>? ListType145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ResponsesReasoningItemContentItem>? ListType146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.OneOf<global::Together.ResponsesFunctionTool, global::Together.ResponsesNamespaceTool>>? ListType147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.CreateImagesGenerationsRequestImageLora>? ListType148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.EndpointServiceListEndpointEventsSourceKind>? ListType149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ListModelResourcesStatu>? ListType150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.ListTrainingSessionsStatu>? ListType151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RemediationServiceListRemediationsStateItem>? ListType152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RemediationServiceListRemediationsTriggerItem>? ListType153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.RemediationServiceListRemediationsModeItem>? ListType154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.HealthCheckServiceListPassiveHealthCheckAlertsSeverityFilterItem>? ListType155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<string, double>>? ListType156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.GetFineTunesModelsSupportedResponseDetailedModel>? ListType157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.BatchJob>? ListType158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Together.EvaluationJob>? ListType159 { get; set; }
    }
}