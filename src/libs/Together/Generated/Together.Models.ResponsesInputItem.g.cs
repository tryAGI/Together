#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Together
{
    /// <summary>
    /// An item in the conversation history passed to `input`.
    /// </summary>
    public readonly partial struct ResponsesInputItem : global::System.IEquatable<ResponsesInputItem>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Together.ResponsesInputMessage? Message { get; init; }
#else
        public global::Together.ResponsesInputMessage? Message { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Message))]
#endif
        public bool IsMessage => Message != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMessage(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Together.ResponsesInputMessage? value)
        {
            value = Message;
            return IsMessage;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesInputMessage PickMessage() => Message is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Message' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Together.ResponsesReasoningItem? Reasoning { get; init; }
#else
        public global::Together.ResponsesReasoningItem? Reasoning { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Reasoning))]
#endif
        public bool IsReasoning => Reasoning != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickReasoning(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Together.ResponsesReasoningItem? value)
        {
            value = Reasoning;
            return IsReasoning;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesReasoningItem PickReasoning() => Reasoning is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Reasoning' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Together.ResponsesFunctionCall? FunctionCall { get; init; }
#else
        public global::Together.ResponsesFunctionCall? FunctionCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(FunctionCall))]
#endif
        public bool IsFunctionCall => FunctionCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFunctionCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Together.ResponsesFunctionCall? value)
        {
            value = FunctionCall;
            return IsFunctionCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesFunctionCall PickFunctionCall() => FunctionCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FunctionCall' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Together.ResponsesFunctionCallOutput? FunctionCallOutput { get; init; }
#else
        public global::Together.ResponsesFunctionCallOutput? FunctionCallOutput { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(FunctionCallOutput))]
#endif
        public bool IsFunctionCallOutput => FunctionCallOutput != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFunctionCallOutput(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Together.ResponsesFunctionCallOutput? value)
        {
            value = FunctionCallOutput;
            return IsFunctionCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesFunctionCallOutput PickFunctionCallOutput() => FunctionCallOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FunctionCallOutput' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Together.ResponsesCustomToolCall? CustomToolCall { get; init; }
#else
        public global::Together.ResponsesCustomToolCall? CustomToolCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CustomToolCall))]
#endif
        public bool IsCustomToolCall => CustomToolCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCustomToolCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Together.ResponsesCustomToolCall? value)
        {
            value = CustomToolCall;
            return IsCustomToolCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesCustomToolCall PickCustomToolCall() => CustomToolCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CustomToolCall' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Together.ResponsesCustomToolCallOutput? CustomToolCallOutput { get; init; }
#else
        public global::Together.ResponsesCustomToolCallOutput? CustomToolCallOutput { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CustomToolCallOutput))]
#endif
        public bool IsCustomToolCallOutput => CustomToolCallOutput != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCustomToolCallOutput(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Together.ResponsesCustomToolCallOutput? value)
        {
            value = CustomToolCallOutput;
            return IsCustomToolCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesCustomToolCallOutput PickCustomToolCallOutput() => CustomToolCallOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CustomToolCallOutput' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Together.ResponsesToolSearchCall? ToolSearchCall { get; init; }
#else
        public global::Together.ResponsesToolSearchCall? ToolSearchCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ToolSearchCall))]
#endif
        public bool IsToolSearchCall => ToolSearchCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickToolSearchCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Together.ResponsesToolSearchCall? value)
        {
            value = ToolSearchCall;
            return IsToolSearchCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesToolSearchCall PickToolSearchCall() => ToolSearchCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ToolSearchCall' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Together.ResponsesToolSearchOutput? ToolSearchOutput { get; init; }
#else
        public global::Together.ResponsesToolSearchOutput? ToolSearchOutput { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ToolSearchOutput))]
#endif
        public bool IsToolSearchOutput => ToolSearchOutput != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickToolSearchOutput(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Together.ResponsesToolSearchOutput? value)
        {
            value = ToolSearchOutput;
            return IsToolSearchOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesToolSearchOutput PickToolSearchOutput() => ToolSearchOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ToolSearchOutput' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResponsesInputItem(global::Together.ResponsesInputMessage value) => new ResponsesInputItem((global::Together.ResponsesInputMessage?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Together.ResponsesInputMessage?(ResponsesInputItem @this) => @this.Message;

        /// <summary>
        ///
        /// </summary>
        public ResponsesInputItem(global::Together.ResponsesInputMessage? value)
        {
            Message = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResponsesInputItem FromMessage(global::Together.ResponsesInputMessage? value) => new ResponsesInputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResponsesInputItem(global::Together.ResponsesReasoningItem value) => new ResponsesInputItem((global::Together.ResponsesReasoningItem?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Together.ResponsesReasoningItem?(ResponsesInputItem @this) => @this.Reasoning;

        /// <summary>
        ///
        /// </summary>
        public ResponsesInputItem(global::Together.ResponsesReasoningItem? value)
        {
            Reasoning = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResponsesInputItem FromReasoning(global::Together.ResponsesReasoningItem? value) => new ResponsesInputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResponsesInputItem(global::Together.ResponsesFunctionCall value) => new ResponsesInputItem((global::Together.ResponsesFunctionCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Together.ResponsesFunctionCall?(ResponsesInputItem @this) => @this.FunctionCall;

        /// <summary>
        ///
        /// </summary>
        public ResponsesInputItem(global::Together.ResponsesFunctionCall? value)
        {
            FunctionCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResponsesInputItem FromFunctionCall(global::Together.ResponsesFunctionCall? value) => new ResponsesInputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResponsesInputItem(global::Together.ResponsesFunctionCallOutput value) => new ResponsesInputItem((global::Together.ResponsesFunctionCallOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Together.ResponsesFunctionCallOutput?(ResponsesInputItem @this) => @this.FunctionCallOutput;

        /// <summary>
        ///
        /// </summary>
        public ResponsesInputItem(global::Together.ResponsesFunctionCallOutput? value)
        {
            FunctionCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResponsesInputItem FromFunctionCallOutput(global::Together.ResponsesFunctionCallOutput? value) => new ResponsesInputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResponsesInputItem(global::Together.ResponsesCustomToolCall value) => new ResponsesInputItem((global::Together.ResponsesCustomToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Together.ResponsesCustomToolCall?(ResponsesInputItem @this) => @this.CustomToolCall;

        /// <summary>
        ///
        /// </summary>
        public ResponsesInputItem(global::Together.ResponsesCustomToolCall? value)
        {
            CustomToolCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResponsesInputItem FromCustomToolCall(global::Together.ResponsesCustomToolCall? value) => new ResponsesInputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResponsesInputItem(global::Together.ResponsesCustomToolCallOutput value) => new ResponsesInputItem((global::Together.ResponsesCustomToolCallOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Together.ResponsesCustomToolCallOutput?(ResponsesInputItem @this) => @this.CustomToolCallOutput;

        /// <summary>
        ///
        /// </summary>
        public ResponsesInputItem(global::Together.ResponsesCustomToolCallOutput? value)
        {
            CustomToolCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResponsesInputItem FromCustomToolCallOutput(global::Together.ResponsesCustomToolCallOutput? value) => new ResponsesInputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResponsesInputItem(global::Together.ResponsesToolSearchCall value) => new ResponsesInputItem((global::Together.ResponsesToolSearchCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Together.ResponsesToolSearchCall?(ResponsesInputItem @this) => @this.ToolSearchCall;

        /// <summary>
        ///
        /// </summary>
        public ResponsesInputItem(global::Together.ResponsesToolSearchCall? value)
        {
            ToolSearchCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResponsesInputItem FromToolSearchCall(global::Together.ResponsesToolSearchCall? value) => new ResponsesInputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResponsesInputItem(global::Together.ResponsesToolSearchOutput value) => new ResponsesInputItem((global::Together.ResponsesToolSearchOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Together.ResponsesToolSearchOutput?(ResponsesInputItem @this) => @this.ToolSearchOutput;

        /// <summary>
        ///
        /// </summary>
        public ResponsesInputItem(global::Together.ResponsesToolSearchOutput? value)
        {
            ToolSearchOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResponsesInputItem FromToolSearchOutput(global::Together.ResponsesToolSearchOutput? value) => new ResponsesInputItem(value);

        /// <summary>
        ///
        /// </summary>
        public ResponsesInputItem(
            global::Together.ResponsesInputMessage? message,
            global::Together.ResponsesReasoningItem? reasoning,
            global::Together.ResponsesFunctionCall? functionCall,
            global::Together.ResponsesFunctionCallOutput? functionCallOutput,
            global::Together.ResponsesCustomToolCall? customToolCall,
            global::Together.ResponsesCustomToolCallOutput? customToolCallOutput,
            global::Together.ResponsesToolSearchCall? toolSearchCall,
            global::Together.ResponsesToolSearchOutput? toolSearchOutput
            )
        {
            Message = message;
            Reasoning = reasoning;
            FunctionCall = functionCall;
            FunctionCallOutput = functionCallOutput;
            CustomToolCall = customToolCall;
            CustomToolCallOutput = customToolCallOutput;
            ToolSearchCall = toolSearchCall;
            ToolSearchOutput = toolSearchOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            ToolSearchOutput as object ??
            ToolSearchCall as object ??
            CustomToolCallOutput as object ??
            CustomToolCall as object ??
            FunctionCallOutput as object ??
            FunctionCall as object ??
            Reasoning as object ??
            Message as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Message?.ToString() ??
            Reasoning?.ToString() ??
            FunctionCall?.ToString() ??
            FunctionCallOutput?.ToString() ??
            CustomToolCall?.ToString() ??
            CustomToolCallOutput?.ToString() ??
            ToolSearchCall?.ToString() ??
            ToolSearchOutput?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsMessage && !IsReasoning && !IsFunctionCall && !IsFunctionCallOutput && !IsCustomToolCall && !IsCustomToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput || !IsMessage && IsReasoning && !IsFunctionCall && !IsFunctionCallOutput && !IsCustomToolCall && !IsCustomToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput || !IsMessage && !IsReasoning && IsFunctionCall && !IsFunctionCallOutput && !IsCustomToolCall && !IsCustomToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput || !IsMessage && !IsReasoning && !IsFunctionCall && IsFunctionCallOutput && !IsCustomToolCall && !IsCustomToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput || !IsMessage && !IsReasoning && !IsFunctionCall && !IsFunctionCallOutput && IsCustomToolCall && !IsCustomToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput || !IsMessage && !IsReasoning && !IsFunctionCall && !IsFunctionCallOutput && !IsCustomToolCall && IsCustomToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput || !IsMessage && !IsReasoning && !IsFunctionCall && !IsFunctionCallOutput && !IsCustomToolCall && !IsCustomToolCallOutput && IsToolSearchCall && !IsToolSearchOutput || !IsMessage && !IsReasoning && !IsFunctionCall && !IsFunctionCallOutput && !IsCustomToolCall && !IsCustomToolCallOutput && !IsToolSearchCall && IsToolSearchOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Together.ResponsesInputMessage, TResult>? message = null,
            global::System.Func<global::Together.ResponsesReasoningItem, TResult>? reasoning = null,
            global::System.Func<global::Together.ResponsesFunctionCall, TResult>? functionCall = null,
            global::System.Func<global::Together.ResponsesFunctionCallOutput, TResult>? functionCallOutput = null,
            global::System.Func<global::Together.ResponsesCustomToolCall, TResult>? customToolCall = null,
            global::System.Func<global::Together.ResponsesCustomToolCallOutput, TResult>? customToolCallOutput = null,
            global::System.Func<global::Together.ResponsesToolSearchCall, TResult>? toolSearchCall = null,
            global::System.Func<global::Together.ResponsesToolSearchOutput, TResult>? toolSearchOutput = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Message is { } __value0 && message != null)
            {
                return message(__value0);
            }
            else if (Reasoning is { } __value1 && reasoning != null)
            {
                return reasoning(__value1);
            }
            else if (FunctionCall is { } __value2 && functionCall != null)
            {
                return functionCall(__value2);
            }
            else if (FunctionCallOutput is { } __value3 && functionCallOutput != null)
            {
                return functionCallOutput(__value3);
            }
            else if (CustomToolCall is { } __value4 && customToolCall != null)
            {
                return customToolCall(__value4);
            }
            else if (CustomToolCallOutput is { } __value5 && customToolCallOutput != null)
            {
                return customToolCallOutput(__value5);
            }
            else if (ToolSearchCall is { } __value6 && toolSearchCall != null)
            {
                return toolSearchCall(__value6);
            }
            else if (ToolSearchOutput is { } __value7 && toolSearchOutput != null)
            {
                return toolSearchOutput(__value7);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Together.ResponsesInputMessage>? message = null,

            global::System.Action<global::Together.ResponsesReasoningItem>? reasoning = null,

            global::System.Action<global::Together.ResponsesFunctionCall>? functionCall = null,

            global::System.Action<global::Together.ResponsesFunctionCallOutput>? functionCallOutput = null,

            global::System.Action<global::Together.ResponsesCustomToolCall>? customToolCall = null,

            global::System.Action<global::Together.ResponsesCustomToolCallOutput>? customToolCallOutput = null,

            global::System.Action<global::Together.ResponsesToolSearchCall>? toolSearchCall = null,

            global::System.Action<global::Together.ResponsesToolSearchOutput>? toolSearchOutput = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Message is { } __value0)
            {
                message?.Invoke(__value0);
            }
            else if (Reasoning is { } __value1)
            {
                reasoning?.Invoke(__value1);
            }
            else if (FunctionCall is { } __value2)
            {
                functionCall?.Invoke(__value2);
            }
            else if (FunctionCallOutput is { } __value3)
            {
                functionCallOutput?.Invoke(__value3);
            }
            else if (CustomToolCall is { } __value4)
            {
                customToolCall?.Invoke(__value4);
            }
            else if (CustomToolCallOutput is { } __value5)
            {
                customToolCallOutput?.Invoke(__value5);
            }
            else if (ToolSearchCall is { } __value6)
            {
                toolSearchCall?.Invoke(__value6);
            }
            else if (ToolSearchOutput is { } __value7)
            {
                toolSearchOutput?.Invoke(__value7);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Together.ResponsesInputMessage>? message = null,
            global::System.Action<global::Together.ResponsesReasoningItem>? reasoning = null,
            global::System.Action<global::Together.ResponsesFunctionCall>? functionCall = null,
            global::System.Action<global::Together.ResponsesFunctionCallOutput>? functionCallOutput = null,
            global::System.Action<global::Together.ResponsesCustomToolCall>? customToolCall = null,
            global::System.Action<global::Together.ResponsesCustomToolCallOutput>? customToolCallOutput = null,
            global::System.Action<global::Together.ResponsesToolSearchCall>? toolSearchCall = null,
            global::System.Action<global::Together.ResponsesToolSearchOutput>? toolSearchOutput = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Message is { } __value0)
            {
                message?.Invoke(__value0);
            }
            else if (Reasoning is { } __value1)
            {
                reasoning?.Invoke(__value1);
            }
            else if (FunctionCall is { } __value2)
            {
                functionCall?.Invoke(__value2);
            }
            else if (FunctionCallOutput is { } __value3)
            {
                functionCallOutput?.Invoke(__value3);
            }
            else if (CustomToolCall is { } __value4)
            {
                customToolCall?.Invoke(__value4);
            }
            else if (CustomToolCallOutput is { } __value5)
            {
                customToolCallOutput?.Invoke(__value5);
            }
            else if (ToolSearchCall is { } __value6)
            {
                toolSearchCall?.Invoke(__value6);
            }
            else if (ToolSearchOutput is { } __value7)
            {
                toolSearchOutput?.Invoke(__value7);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Message,
                typeof(global::Together.ResponsesInputMessage),
                Reasoning,
                typeof(global::Together.ResponsesReasoningItem),
                FunctionCall,
                typeof(global::Together.ResponsesFunctionCall),
                FunctionCallOutput,
                typeof(global::Together.ResponsesFunctionCallOutput),
                CustomToolCall,
                typeof(global::Together.ResponsesCustomToolCall),
                CustomToolCallOutput,
                typeof(global::Together.ResponsesCustomToolCallOutput),
                ToolSearchCall,
                typeof(global::Together.ResponsesToolSearchCall),
                ToolSearchOutput,
                typeof(global::Together.ResponsesToolSearchOutput),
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
        public bool Equals(ResponsesInputItem other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Together.ResponsesInputMessage?>.Default.Equals(Message, other.Message) &&
                global::System.Collections.Generic.EqualityComparer<global::Together.ResponsesReasoningItem?>.Default.Equals(Reasoning, other.Reasoning) &&
                global::System.Collections.Generic.EqualityComparer<global::Together.ResponsesFunctionCall?>.Default.Equals(FunctionCall, other.FunctionCall) &&
                global::System.Collections.Generic.EqualityComparer<global::Together.ResponsesFunctionCallOutput?>.Default.Equals(FunctionCallOutput, other.FunctionCallOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::Together.ResponsesCustomToolCall?>.Default.Equals(CustomToolCall, other.CustomToolCall) &&
                global::System.Collections.Generic.EqualityComparer<global::Together.ResponsesCustomToolCallOutput?>.Default.Equals(CustomToolCallOutput, other.CustomToolCallOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::Together.ResponsesToolSearchCall?>.Default.Equals(ToolSearchCall, other.ToolSearchCall) &&
                global::System.Collections.Generic.EqualityComparer<global::Together.ResponsesToolSearchOutput?>.Default.Equals(ToolSearchOutput, other.ToolSearchOutput)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ResponsesInputItem obj1, ResponsesInputItem obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ResponsesInputItem>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ResponsesInputItem obj1, ResponsesInputItem obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ResponsesInputItem o && Equals(o);
        }
    }
}
