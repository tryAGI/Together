#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Together
{
    /// <summary>
    /// A billing usage line item. The `type` field indicates which fields are present.
    /// </summary>
    public readonly partial struct BillingUsageLineItem : global::System.IEquatable<BillingUsageLineItem>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Together.BillingUsageLineItemDiscriminatorType? Type { get; }

        /// <summary>
        /// Metered spend in a billing window.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Together.UsageBillingLineItem? Usage { get; init; }
#else
        public global::Together.UsageBillingLineItem? Usage { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Usage))]
#endif
        public bool IsUsage => Usage != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUsage(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Together.UsageBillingLineItem? value)
        {
            value = Usage;
            return IsUsage;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Together.UsageBillingLineItem PickUsage() => Usage is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Usage' but the value was {ToString()}.");

        /// <summary>
        /// A fixed commitment charge in a billing window, such as a reservation.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Together.FixedBillingLineItem? Fixed { get; init; }
#else
        public global::Together.FixedBillingLineItem? Fixed { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Fixed))]
#endif
        public bool IsFixed => Fixed != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFixed(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Together.FixedBillingLineItem? value)
        {
            value = Fixed;
            return IsFixed;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Together.FixedBillingLineItem PickFixed() => Fixed is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Fixed' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BillingUsageLineItem(global::Together.UsageBillingLineItem value) => new BillingUsageLineItem((global::Together.UsageBillingLineItem?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Together.UsageBillingLineItem?(BillingUsageLineItem @this) => @this.Usage;

        /// <summary>
        ///
        /// </summary>
        public BillingUsageLineItem(global::Together.UsageBillingLineItem? value)
        {
            Usage = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BillingUsageLineItem FromUsage(global::Together.UsageBillingLineItem? value) => new BillingUsageLineItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BillingUsageLineItem(global::Together.FixedBillingLineItem value) => new BillingUsageLineItem((global::Together.FixedBillingLineItem?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Together.FixedBillingLineItem?(BillingUsageLineItem @this) => @this.Fixed;

        /// <summary>
        ///
        /// </summary>
        public BillingUsageLineItem(global::Together.FixedBillingLineItem? value)
        {
            Fixed = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BillingUsageLineItem FromFixed(global::Together.FixedBillingLineItem? value) => new BillingUsageLineItem(value);

        /// <summary>
        ///
        /// </summary>
        public BillingUsageLineItem(
            global::Together.BillingUsageLineItemDiscriminatorType? type,
            global::Together.UsageBillingLineItem? usage,
            global::Together.FixedBillingLineItem? @fixed
            )
        {
            Type = type;

            Usage = usage;
            Fixed = @fixed;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Fixed as object ??
            Usage as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Usage?.ToString() ??
            Fixed?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsUsage && !IsFixed || !IsUsage && IsFixed;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Together.UsageBillingLineItem, TResult>? usage = null,
            global::System.Func<global::Together.FixedBillingLineItem, TResult>? @fixed = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Usage is { } __value0 && usage != null)
            {
                return usage(__value0);
            }
            else if (Fixed is { } __value1 && @fixed != null)
            {
                return @fixed(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Together.UsageBillingLineItem>? usage = null,

            global::System.Action<global::Together.FixedBillingLineItem>? @fixed = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Usage is { } __value0)
            {
                usage?.Invoke(__value0);
            }
            else if (Fixed is { } __value1)
            {
                @fixed?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Together.UsageBillingLineItem>? usage = null,
            global::System.Action<global::Together.FixedBillingLineItem>? @fixed = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Usage is { } __value0)
            {
                usage?.Invoke(__value0);
            }
            else if (Fixed is { } __value1)
            {
                @fixed?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Usage,
                typeof(global::Together.UsageBillingLineItem),
                Fixed,
                typeof(global::Together.FixedBillingLineItem),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(BillingUsageLineItem other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Together.UsageBillingLineItem?>.Default.Equals(Usage, other.Usage) &&
                global::System.Collections.Generic.EqualityComparer<global::Together.FixedBillingLineItem?>.Default.Equals(Fixed, other.Fixed)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BillingUsageLineItem obj1, BillingUsageLineItem obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BillingUsageLineItem>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BillingUsageLineItem obj1, BillingUsageLineItem obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BillingUsageLineItem o && Equals(o);
        }
    }
}
