#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Together
{
    /// <summary>
    /// A text or image part inside a message or tool output.
    /// </summary>
    public readonly partial struct ResponsesInputContentPart : global::System.IEquatable<ResponsesInputContentPart>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Together.ResponsesInputContentPartVariant1? ResponsesInputContentPartVariant1 { get; init; }
#else
        public global::Together.ResponsesInputContentPartVariant1? ResponsesInputContentPartVariant1 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ResponsesInputContentPartVariant1))]
#endif
        public bool IsResponsesInputContentPartVariant1 => ResponsesInputContentPartVariant1 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickResponsesInputContentPartVariant1(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Together.ResponsesInputContentPartVariant1? value)
        {
            value = ResponsesInputContentPartVariant1;
            return IsResponsesInputContentPartVariant1;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesInputContentPartVariant1 PickResponsesInputContentPartVariant1() => ResponsesInputContentPartVariant1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ResponsesInputContentPartVariant1' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Together.ResponsesInputContentPartVariant2? ResponsesInputContentPartVariant2 { get; init; }
#else
        public global::Together.ResponsesInputContentPartVariant2? ResponsesInputContentPartVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ResponsesInputContentPartVariant2))]
#endif
        public bool IsResponsesInputContentPartVariant2 => ResponsesInputContentPartVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickResponsesInputContentPartVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Together.ResponsesInputContentPartVariant2? value)
        {
            value = ResponsesInputContentPartVariant2;
            return IsResponsesInputContentPartVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesInputContentPartVariant2 PickResponsesInputContentPartVariant2() => ResponsesInputContentPartVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ResponsesInputContentPartVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResponsesInputContentPart(global::Together.ResponsesInputContentPartVariant1 value) => new ResponsesInputContentPart((global::Together.ResponsesInputContentPartVariant1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Together.ResponsesInputContentPartVariant1?(ResponsesInputContentPart @this) => @this.ResponsesInputContentPartVariant1;

        /// <summary>
        ///
        /// </summary>
        public ResponsesInputContentPart(global::Together.ResponsesInputContentPartVariant1? value)
        {
            ResponsesInputContentPartVariant1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResponsesInputContentPart FromResponsesInputContentPartVariant1(global::Together.ResponsesInputContentPartVariant1? value) => new ResponsesInputContentPart(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResponsesInputContentPart(global::Together.ResponsesInputContentPartVariant2 value) => new ResponsesInputContentPart((global::Together.ResponsesInputContentPartVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Together.ResponsesInputContentPartVariant2?(ResponsesInputContentPart @this) => @this.ResponsesInputContentPartVariant2;

        /// <summary>
        ///
        /// </summary>
        public ResponsesInputContentPart(global::Together.ResponsesInputContentPartVariant2? value)
        {
            ResponsesInputContentPartVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResponsesInputContentPart FromResponsesInputContentPartVariant2(global::Together.ResponsesInputContentPartVariant2? value) => new ResponsesInputContentPart(value);

        /// <summary>
        ///
        /// </summary>
        public ResponsesInputContentPart(
            global::Together.ResponsesInputContentPartVariant1? responsesInputContentPartVariant1,
            global::Together.ResponsesInputContentPartVariant2? responsesInputContentPartVariant2
            )
        {
            ResponsesInputContentPartVariant1 = responsesInputContentPartVariant1;
            ResponsesInputContentPartVariant2 = responsesInputContentPartVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            ResponsesInputContentPartVariant2 as object ??
            ResponsesInputContentPartVariant1 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            ResponsesInputContentPartVariant1?.ToString() ??
            ResponsesInputContentPartVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsResponsesInputContentPartVariant1 && !IsResponsesInputContentPartVariant2 || !IsResponsesInputContentPartVariant1 && IsResponsesInputContentPartVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Together.ResponsesInputContentPartVariant1, TResult>? responsesInputContentPartVariant1 = null,
            global::System.Func<global::Together.ResponsesInputContentPartVariant2, TResult>? responsesInputContentPartVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ResponsesInputContentPartVariant1 is { } __value0 && responsesInputContentPartVariant1 != null)
            {
                return responsesInputContentPartVariant1(__value0);
            }
            else if (ResponsesInputContentPartVariant2 is { } __value1 && responsesInputContentPartVariant2 != null)
            {
                return responsesInputContentPartVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Together.ResponsesInputContentPartVariant1>? responsesInputContentPartVariant1 = null,

            global::System.Action<global::Together.ResponsesInputContentPartVariant2>? responsesInputContentPartVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ResponsesInputContentPartVariant1 is { } __value0)
            {
                responsesInputContentPartVariant1?.Invoke(__value0);
            }
            else if (ResponsesInputContentPartVariant2 is { } __value1)
            {
                responsesInputContentPartVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Together.ResponsesInputContentPartVariant1>? responsesInputContentPartVariant1 = null,
            global::System.Action<global::Together.ResponsesInputContentPartVariant2>? responsesInputContentPartVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ResponsesInputContentPartVariant1 is { } __value0)
            {
                responsesInputContentPartVariant1?.Invoke(__value0);
            }
            else if (ResponsesInputContentPartVariant2 is { } __value1)
            {
                responsesInputContentPartVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                ResponsesInputContentPartVariant1,
                typeof(global::Together.ResponsesInputContentPartVariant1),
                ResponsesInputContentPartVariant2,
                typeof(global::Together.ResponsesInputContentPartVariant2),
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
        public bool Equals(ResponsesInputContentPart other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Together.ResponsesInputContentPartVariant1?>.Default.Equals(ResponsesInputContentPartVariant1, other.ResponsesInputContentPartVariant1) &&
                global::System.Collections.Generic.EqualityComparer<global::Together.ResponsesInputContentPartVariant2?>.Default.Equals(ResponsesInputContentPartVariant2, other.ResponsesInputContentPartVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ResponsesInputContentPart obj1, ResponsesInputContentPart obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ResponsesInputContentPart>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ResponsesInputContentPart obj1, ResponsesInputContentPart obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ResponsesInputContentPart o && Equals(o);
        }
    }
}
