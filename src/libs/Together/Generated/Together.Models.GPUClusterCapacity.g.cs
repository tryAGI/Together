
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GPUClusterCapacity
    {
        /// <summary>
        /// Whether a cluster matching the request fits on available capacity.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("has_capacity")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool HasCapacity { get; set; }

        /// <summary>
        /// Most GPUs available to a single cluster.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gpu_capacity")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int GpuCapacity { get; set; }

        /// <summary>
        /// Most shared storage available to a single cluster, in GiB.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("shared_storage_capacity")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int SharedStorageCapacity { get; set; }

        /// <summary>
        /// Whether a cluster matching the request fits in one of your organization's capacity pools.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("has_capacity_pool_capacity")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool HasCapacityPoolCapacity { get; set; }

        /// <summary>
        /// IDs of the capacity pools a cluster matching the request fits in.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("capacity_pool_ids")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> CapacityPoolIds { get; set; }

        /// <summary>
        /// Most GPUs available in a single capacity pool.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("capacity_pool_gpu_capacity")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int CapacityPoolGpuCapacity { get; set; }

        /// <summary>
        /// Most shared storage available in a single capacity pool, in GiB.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("capacity_pool_shared_storage_capacity")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int CapacityPoolSharedStorageCapacity { get; set; }

        /// <summary>
        /// Whether preemptible GPUs are offered for the requested region and GPU type.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("preemptible_eligible")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool PreemptibleEligible { get; set; }

        /// <summary>
        /// Most preemptible GPUs a single cluster can add on top of its other GPUs.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("preemptible_gpu_capacity")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int PreemptibleGpuCapacity { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GPUClusterCapacity" /> class.
        /// </summary>
        /// <param name="hasCapacity">
        /// Whether a cluster matching the request fits on available capacity.
        /// </param>
        /// <param name="gpuCapacity">
        /// Most GPUs available to a single cluster.
        /// </param>
        /// <param name="sharedStorageCapacity">
        /// Most shared storage available to a single cluster, in GiB.
        /// </param>
        /// <param name="hasCapacityPoolCapacity">
        /// Whether a cluster matching the request fits in one of your organization's capacity pools.
        /// </param>
        /// <param name="capacityPoolIds">
        /// IDs of the capacity pools a cluster matching the request fits in.
        /// </param>
        /// <param name="capacityPoolGpuCapacity">
        /// Most GPUs available in a single capacity pool.
        /// </param>
        /// <param name="capacityPoolSharedStorageCapacity">
        /// Most shared storage available in a single capacity pool, in GiB.
        /// </param>
        /// <param name="preemptibleEligible">
        /// Whether preemptible GPUs are offered for the requested region and GPU type.
        /// </param>
        /// <param name="preemptibleGpuCapacity">
        /// Most preemptible GPUs a single cluster can add on top of its other GPUs.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GPUClusterCapacity(
            bool hasCapacity,
            int gpuCapacity,
            int sharedStorageCapacity,
            bool hasCapacityPoolCapacity,
            global::System.Collections.Generic.IList<string> capacityPoolIds,
            int capacityPoolGpuCapacity,
            int capacityPoolSharedStorageCapacity,
            bool preemptibleEligible,
            int preemptibleGpuCapacity)
        {
            this.HasCapacity = hasCapacity;
            this.GpuCapacity = gpuCapacity;
            this.SharedStorageCapacity = sharedStorageCapacity;
            this.HasCapacityPoolCapacity = hasCapacityPoolCapacity;
            this.CapacityPoolIds = capacityPoolIds ?? throw new global::System.ArgumentNullException(nameof(capacityPoolIds));
            this.CapacityPoolGpuCapacity = capacityPoolGpuCapacity;
            this.CapacityPoolSharedStorageCapacity = capacityPoolSharedStorageCapacity;
            this.PreemptibleEligible = preemptibleEligible;
            this.PreemptibleGpuCapacity = preemptibleGpuCapacity;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GPUClusterCapacity" /> class.
        /// </summary>
        public GPUClusterCapacity()
        {
        }

    }
}