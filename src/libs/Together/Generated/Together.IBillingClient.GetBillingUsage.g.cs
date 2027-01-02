#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace Together
{
    public partial interface IBillingClient
    {
        /// <summary>
        /// Get project billing usage<br/>
        /// Returns billing usage for the project associated with the authentication token. Finalized usage is grouped into line items through the end of yesterday at daily granularity or the last completed hour at hourly granularity (UTC). For organization-wide usage across all projects, use `GET /v1/org/billing/usage`.
        /// </summary>
        /// <param name="month">
        /// Billing month in YYYY-MM format. Defaults to the current month, which returns data through yesterday (daily) or the last completed hour (hourly).
        /// </param>
        /// <param name="organizationId"></param>
        /// <param name="granularity">
        /// Time window size for rows. 'hour' returns ~24x more rows than 'day'.<br/>
        /// Default Value: day
        /// </param>
        /// <param name="limit">
        /// Maximum number of time windows per page (max 1000).<br/>
        /// Default Value: 100
        /// </param>
        /// <param name="after">
        /// Opaque cursor from a previous response's `next_cursor`. Only valid for the month and granularity it was issued for. Current-month data is a moving snapshot: each page reflects data as of its request, so newly completed windows may appear at the end of the sequence.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Together.ApiException"></exception>
        /// <remarks>
        /// from together import Together<br/>
        /// # TOGETHER_API_KEY must be a project API key.<br/>
        /// client = Together()<br/>
        /// windows = client.organization.usage.costs.list(<br/>
        ///     month="2026-12",<br/>
        ///     granularity="day",<br/>
        /// )<br/>
        /// for window in windows:<br/>
        ///     for item in window.line_items:<br/>
        ///         print(window.start_time, item.type, item.product_name, item.cost)
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Together.BillingUsageReport> GetBillingUsageAsync(
            string? month = default,
            string? organizationId = default,
            global::Together.GetBillingUsageGranularity? granularity = default,
            int? limit = default,
            string? after = default,
            global::Together.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get project billing usage<br/>
        /// Returns billing usage for the project associated with the authentication token. Finalized usage is grouped into line items through the end of yesterday at daily granularity or the last completed hour at hourly granularity (UTC). For organization-wide usage across all projects, use `GET /v1/org/billing/usage`.
        /// </summary>
        /// <param name="month">
        /// Billing month in YYYY-MM format. Defaults to the current month, which returns data through yesterday (daily) or the last completed hour (hourly).
        /// </param>
        /// <param name="organizationId"></param>
        /// <param name="granularity">
        /// Time window size for rows. 'hour' returns ~24x more rows than 'day'.<br/>
        /// Default Value: day
        /// </param>
        /// <param name="limit">
        /// Maximum number of time windows per page (max 1000).<br/>
        /// Default Value: 100
        /// </param>
        /// <param name="after">
        /// Opaque cursor from a previous response's `next_cursor`. Only valid for the month and granularity it was issued for. Current-month data is a moving snapshot: each page reflects data as of its request, so newly completed windows may appear at the end of the sequence.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Together.ApiException"></exception>
        /// <remarks>
        /// from together import Together<br/>
        /// # TOGETHER_API_KEY must be a project API key.<br/>
        /// client = Together()<br/>
        /// windows = client.organization.usage.costs.list(<br/>
        ///     month="2026-12",<br/>
        ///     granularity="day",<br/>
        /// )<br/>
        /// for window in windows:<br/>
        ///     for item in window.line_items:<br/>
        ///         print(window.start_time, item.type, item.product_name, item.cost)
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Together.AutoSDKHttpResponse<global::Together.BillingUsageReport>> GetBillingUsageAsResponseAsync(
            string? month = default,
            string? organizationId = default,
            global::Together.GetBillingUsageGranularity? granularity = default,
            int? limit = default,
            string? after = default,
            global::Together.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}