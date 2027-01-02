#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Together
{
    /// <summary>
    /// A tool definition available to the model.
    /// </summary>
    public readonly partial struct ResponsesTool : global::System.IEquatable<ResponsesTool>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Together.ResponsesFunctionTool? Function { get; init; }
#else
        public global::Together.ResponsesFunctionTool? Function { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Function))]
#endif
        public bool IsFunction => Function != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFunction(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Together.ResponsesFunctionTool? value)
        {
            value = Function;
            return IsFunction;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesFunctionTool PickFunction() => Function is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Function' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Together.ResponsesCustomTool? Custom { get; init; }
#else
        public global::Together.ResponsesCustomTool? Custom { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Custom))]
#endif
        public bool IsCustom => Custom != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCustom(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Together.ResponsesCustomTool? value)
        {
            value = Custom;
            return IsCustom;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesCustomTool PickCustom() => Custom is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Custom' but the value was {ToString()}.");

        /// <summary>
        /// Declares a client-executed deferred tool discovery tool. When the model emits a `tool_search_call`, the client resolves matching schemas locally and returns them in a `tool_search_output` item on the next turn.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Together.ResponsesToolSearchTool? Search { get; init; }
#else
        public global::Together.ResponsesToolSearchTool? Search { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Search))]
#endif
        public bool IsSearch => Search != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSearch(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Together.ResponsesToolSearchTool? value)
        {
            value = Search;
            return IsSearch;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesToolSearchTool PickSearch() => Search is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Search' but the value was {ToString()}.");

        /// <summary>
        /// Groups related function tools under a shared namespace (such as an MCP server name). Function calls preserve the `namespace` field on the emitted `function_call` item.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Together.ResponsesNamespaceTool? Namespace { get; init; }
#else
        public global::Together.ResponsesNamespaceTool? Namespace { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Namespace))]
#endif
        public bool IsNamespace => Namespace != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickNamespace(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Together.ResponsesNamespaceTool? value)
        {
            value = Namespace;
            return IsNamespace;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Together.ResponsesNamespaceTool PickNamespace() => Namespace is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Namespace' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResponsesTool(global::Together.ResponsesFunctionTool value) => new ResponsesTool((global::Together.ResponsesFunctionTool?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Together.ResponsesFunctionTool?(ResponsesTool @this) => @this.Function;

        /// <summary>
        ///
        /// </summary>
        public ResponsesTool(global::Together.ResponsesFunctionTool? value)
        {
            Function = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResponsesTool FromFunction(global::Together.ResponsesFunctionTool? value) => new ResponsesTool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResponsesTool(global::Together.ResponsesCustomTool value) => new ResponsesTool((global::Together.ResponsesCustomTool?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Together.ResponsesCustomTool?(ResponsesTool @this) => @this.Custom;

        /// <summary>
        ///
        /// </summary>
        public ResponsesTool(global::Together.ResponsesCustomTool? value)
        {
            Custom = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResponsesTool FromCustom(global::Together.ResponsesCustomTool? value) => new ResponsesTool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResponsesTool(global::Together.ResponsesToolSearchTool value) => new ResponsesTool((global::Together.ResponsesToolSearchTool?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Together.ResponsesToolSearchTool?(ResponsesTool @this) => @this.Search;

        /// <summary>
        ///
        /// </summary>
        public ResponsesTool(global::Together.ResponsesToolSearchTool? value)
        {
            Search = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResponsesTool FromSearch(global::Together.ResponsesToolSearchTool? value) => new ResponsesTool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResponsesTool(global::Together.ResponsesNamespaceTool value) => new ResponsesTool((global::Together.ResponsesNamespaceTool?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Together.ResponsesNamespaceTool?(ResponsesTool @this) => @this.Namespace;

        /// <summary>
        ///
        /// </summary>
        public ResponsesTool(global::Together.ResponsesNamespaceTool? value)
        {
            Namespace = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResponsesTool FromNamespace(global::Together.ResponsesNamespaceTool? value) => new ResponsesTool(value);

        /// <summary>
        ///
        /// </summary>
        public ResponsesTool(
            global::Together.ResponsesFunctionTool? function,
            global::Together.ResponsesCustomTool? custom,
            global::Together.ResponsesToolSearchTool? search,
            global::Together.ResponsesNamespaceTool? @namespace
            )
        {
            Function = function;
            Custom = custom;
            Search = search;
            Namespace = @namespace;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Namespace as object ??
            Search as object ??
            Custom as object ??
            Function as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Function?.ToString() ??
            Custom?.ToString() ??
            Search?.ToString() ??
            Namespace?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsFunction && !IsCustom && !IsSearch && !IsNamespace || !IsFunction && IsCustom && !IsSearch && !IsNamespace || !IsFunction && !IsCustom && IsSearch && !IsNamespace || !IsFunction && !IsCustom && !IsSearch && IsNamespace;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Together.ResponsesFunctionTool, TResult>? function = null,
            global::System.Func<global::Together.ResponsesCustomTool, TResult>? custom = null,
            global::System.Func<global::Together.ResponsesToolSearchTool, TResult>? search = null,
            global::System.Func<global::Together.ResponsesNamespaceTool, TResult>? @namespace = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Function is { } __value0 && function != null)
            {
                return function(__value0);
            }
            else if (Custom is { } __value1 && custom != null)
            {
                return custom(__value1);
            }
            else if (Search is { } __value2 && search != null)
            {
                return search(__value2);
            }
            else if (Namespace is { } __value3 && @namespace != null)
            {
                return @namespace(__value3);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Together.ResponsesFunctionTool>? function = null,

            global::System.Action<global::Together.ResponsesCustomTool>? custom = null,

            global::System.Action<global::Together.ResponsesToolSearchTool>? search = null,

            global::System.Action<global::Together.ResponsesNamespaceTool>? @namespace = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Function is { } __value0)
            {
                function?.Invoke(__value0);
            }
            else if (Custom is { } __value1)
            {
                custom?.Invoke(__value1);
            }
            else if (Search is { } __value2)
            {
                search?.Invoke(__value2);
            }
            else if (Namespace is { } __value3)
            {
                @namespace?.Invoke(__value3);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Together.ResponsesFunctionTool>? function = null,
            global::System.Action<global::Together.ResponsesCustomTool>? custom = null,
            global::System.Action<global::Together.ResponsesToolSearchTool>? search = null,
            global::System.Action<global::Together.ResponsesNamespaceTool>? @namespace = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Function is { } __value0)
            {
                function?.Invoke(__value0);
            }
            else if (Custom is { } __value1)
            {
                custom?.Invoke(__value1);
            }
            else if (Search is { } __value2)
            {
                search?.Invoke(__value2);
            }
            else if (Namespace is { } __value3)
            {
                @namespace?.Invoke(__value3);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Function,
                typeof(global::Together.ResponsesFunctionTool),
                Custom,
                typeof(global::Together.ResponsesCustomTool),
                Search,
                typeof(global::Together.ResponsesToolSearchTool),
                Namespace,
                typeof(global::Together.ResponsesNamespaceTool),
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
        public bool Equals(ResponsesTool other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Together.ResponsesFunctionTool?>.Default.Equals(Function, other.Function) &&
                global::System.Collections.Generic.EqualityComparer<global::Together.ResponsesCustomTool?>.Default.Equals(Custom, other.Custom) &&
                global::System.Collections.Generic.EqualityComparer<global::Together.ResponsesToolSearchTool?>.Default.Equals(Search, other.Search) &&
                global::System.Collections.Generic.EqualityComparer<global::Together.ResponsesNamespaceTool?>.Default.Equals(Namespace, other.Namespace)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ResponsesTool obj1, ResponsesTool obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ResponsesTool>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ResponsesTool obj1, ResponsesTool obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ResponsesTool o && Equals(o);
        }
    }
}
