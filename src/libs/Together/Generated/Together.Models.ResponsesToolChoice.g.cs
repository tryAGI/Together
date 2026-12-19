#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Together
{
    /// <summary>
    /// Controls whether and which tool the model calls (`auto`, `required`, `none`, or a specific named function).
    /// </summary>
    public readonly partial struct ResponsesToolChoice : global::System.IEquatable<ResponsesToolChoice>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Together.ResponsesToolChoiceEnum? Enum { get; init; }
#else
        public global::Together.ResponsesToolChoiceEnum? Enum { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Enum))]
#endif
        public bool IsEnum => Enum != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickEnum(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Together.ResponsesToolChoiceEnum? value)
        {
            value = Enum;
            return IsEnum;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesToolChoiceEnum PickEnum() => Enum is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Enum' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Together.ResponsesToolChoiceEnum2? Enum2 { get; init; }
#else
        public global::Together.ResponsesToolChoiceEnum2? Enum2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Enum2))]
#endif
        public bool IsEnum2 => Enum2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickEnum2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Together.ResponsesToolChoiceEnum2? value)
        {
            value = Enum2;
            return IsEnum2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesToolChoiceEnum2 PickEnum2() => Enum2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Enum2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResponsesToolChoice(global::Together.ResponsesToolChoiceEnum value) => new ResponsesToolChoice((global::Together.ResponsesToolChoiceEnum?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Together.ResponsesToolChoiceEnum?(ResponsesToolChoice @this) => @this.Enum;

        /// <summary>
        ///
        /// </summary>
        public ResponsesToolChoice(global::Together.ResponsesToolChoiceEnum? value)
        {
            Enum = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResponsesToolChoice FromEnum(global::Together.ResponsesToolChoiceEnum? value) => new ResponsesToolChoice(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResponsesToolChoice(global::Together.ResponsesToolChoiceEnum2 value) => new ResponsesToolChoice((global::Together.ResponsesToolChoiceEnum2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Together.ResponsesToolChoiceEnum2?(ResponsesToolChoice @this) => @this.Enum2;

        /// <summary>
        ///
        /// </summary>
        public ResponsesToolChoice(global::Together.ResponsesToolChoiceEnum2? value)
        {
            Enum2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResponsesToolChoice FromEnum2(global::Together.ResponsesToolChoiceEnum2? value) => new ResponsesToolChoice(value);

        /// <summary>
        ///
        /// </summary>
        public ResponsesToolChoice(
            global::Together.ResponsesToolChoiceEnum? @enum,
            global::Together.ResponsesToolChoiceEnum2? enum2
            )
        {
            Enum = @enum;
            Enum2 = enum2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Enum2 as object ??
            Enum as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Enum?.ToValueString() ??
            Enum2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsEnum && !IsEnum2 || !IsEnum && IsEnum2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Together.ResponsesToolChoiceEnum?, TResult>? @enum = null,
            global::System.Func<global::Together.ResponsesToolChoiceEnum2, TResult>? enum2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Enum is { } __value0 && @enum != null)
            {
                return @enum(__value0);
            }
            else if (Enum2 is { } __value1 && enum2 != null)
            {
                return enum2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Together.ResponsesToolChoiceEnum?>? @enum = null,

            global::System.Action<global::Together.ResponsesToolChoiceEnum2>? enum2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Enum is { } __value0)
            {
                @enum?.Invoke(__value0);
            }
            else if (Enum2 is { } __value1)
            {
                enum2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Together.ResponsesToolChoiceEnum?>? @enum = null,
            global::System.Action<global::Together.ResponsesToolChoiceEnum2>? enum2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Enum is { } __value0)
            {
                @enum?.Invoke(__value0);
            }
            else if (Enum2 is { } __value1)
            {
                enum2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Enum,
                typeof(global::Together.ResponsesToolChoiceEnum),
                Enum2,
                typeof(global::Together.ResponsesToolChoiceEnum2),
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
        public bool Equals(ResponsesToolChoice other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Together.ResponsesToolChoiceEnum?>.Default.Equals(Enum, other.Enum) &&
                global::System.Collections.Generic.EqualityComparer<global::Together.ResponsesToolChoiceEnum2?>.Default.Equals(Enum2, other.Enum2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ResponsesToolChoice obj1, ResponsesToolChoice obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ResponsesToolChoice>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ResponsesToolChoice obj1, ResponsesToolChoice obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ResponsesToolChoice o && Equals(o);
        }
    }
}
