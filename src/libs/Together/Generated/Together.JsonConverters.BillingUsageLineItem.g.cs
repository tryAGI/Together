#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Together.JsonConverters
{
    /// <inheritdoc />
    public class BillingUsageLineItemJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Together.BillingUsageLineItem>
    {
        /// <inheritdoc />
        public override global::Together.BillingUsageLineItem Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Together.BillingUsageLineItemDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Together.BillingUsageLineItemDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Together.BillingUsageLineItemDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Together.UsageBillingLineItem? usage = default;
            if (discriminator?.Type == global::Together.BillingUsageLineItemDiscriminatorType.Usage)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Together.UsageBillingLineItem), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Together.UsageBillingLineItem> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Together.UsageBillingLineItem)}");
                usage = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Together.FixedBillingLineItem? @fixed = default;
            if (discriminator?.Type == global::Together.BillingUsageLineItemDiscriminatorType.Fixed)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Together.FixedBillingLineItem), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Together.FixedBillingLineItem> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Together.FixedBillingLineItem)}");
                @fixed = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Together.BillingUsageLineItem(
                discriminator?.Type,
                usage,

                @fixed
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Together.BillingUsageLineItem value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsUsage)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Together.UsageBillingLineItem), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Together.UsageBillingLineItem?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Together.UsageBillingLineItem).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickUsage(), typeInfo);
            }
            else if (value.IsFixed)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Together.FixedBillingLineItem), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Together.FixedBillingLineItem?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Together.FixedBillingLineItem).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickFixed(), typeInfo);
            }
        }
    }
}