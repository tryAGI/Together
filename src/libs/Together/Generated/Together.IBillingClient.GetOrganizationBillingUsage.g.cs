#nullable enable

namespace Together
{
    public partial interface IBillingClient
    {
        /// <summary>
        /// Get organization billing usage<br/>
        /// Returns an organization's billing usage for a month as cost-annotated line items grouped into time windows. Finalized windows are returned through the end of yesterday at daily granularity, or the last completed hour at hourly granularity (UTC). The organization is derived from the authenticated credential. Accepts organization-scoped API keys and CLI sessions for organization admins; project-scoped API keys cannot access this report.
        /// </summary>
        /// <param name="month">
        /// Billing month in [ISO 8601](https://www.w3.org/TR/NOTE-datetime) `YYYY-MM` format. Defaults to the current month, which returns data through yesterday (daily) or the last completed hour (hourly).
        /// </param>
        /// <param name="granularity">
        /// Time window size for rows. 'hour' returns ~24x more rows than 'day'.<br/>
        /// Default Value: day
        /// </param>
        /// <param name="limit">
        /// Maximum number of time windows per page (max 100).<br/>
        /// Default Value: 100
        /// </param>
        /// <param name="after">
        /// Opaque cursor from a previous response's `next_cursor`. Only valid for the month and granularity it was issued for. Current-month data is a moving snapshot: each page reflects data as of its request, so newly completed windows may appear at the end of the sequence.
        /// </param>
        /// <param name="prorateFixedSpend">
        /// Spread fixed commitment spend evenly across the windows of its billing period. When false, fixed spend appears in the window it was billed in.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Together.ApiException"></exception>
        /// <remarks>
        /// from together import Together<br/>
        /// # TOGETHER_API_KEY must be an organization-scoped API key.<br/>
        /// client = Together()<br/>
        /// windows = client.organization.billing.list_usage(<br/>
        ///     month="2026-06",<br/>
        ///     granularity="day",<br/>
        ///     prorate_fixed_spend=True,<br/>
        /// )<br/>
        /// for window in windows:<br/>
        ///     for item in window.line_items:<br/>
        ///         print(window.start_time, item.type, item.product_name, item.cost)
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Together.BillingUsageReport> GetOrganizationBillingUsageAsync(
            string? month = default,
            global::Together.GetOrganizationBillingUsageGranularity? granularity = default,
            int? limit = default,
            string? after = default,
            bool? prorateFixedSpend = default,
            global::Together.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get organization billing usage<br/>
        /// Returns an organization's billing usage for a month as cost-annotated line items grouped into time windows. Finalized windows are returned through the end of yesterday at daily granularity, or the last completed hour at hourly granularity (UTC). The organization is derived from the authenticated credential. Accepts organization-scoped API keys and CLI sessions for organization admins; project-scoped API keys cannot access this report.
        /// </summary>
        /// <param name="month">
        /// Billing month in [ISO 8601](https://www.w3.org/TR/NOTE-datetime) `YYYY-MM` format. Defaults to the current month, which returns data through yesterday (daily) or the last completed hour (hourly).
        /// </param>
        /// <param name="granularity">
        /// Time window size for rows. 'hour' returns ~24x more rows than 'day'.<br/>
        /// Default Value: day
        /// </param>
        /// <param name="limit">
        /// Maximum number of time windows per page (max 100).<br/>
        /// Default Value: 100
        /// </param>
        /// <param name="after">
        /// Opaque cursor from a previous response's `next_cursor`. Only valid for the month and granularity it was issued for. Current-month data is a moving snapshot: each page reflects data as of its request, so newly completed windows may appear at the end of the sequence.
        /// </param>
        /// <param name="prorateFixedSpend">
        /// Spread fixed commitment spend evenly across the windows of its billing period. When false, fixed spend appears in the window it was billed in.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Together.ApiException"></exception>
        /// <remarks>
        /// from together import Together<br/>
        /// # TOGETHER_API_KEY must be an organization-scoped API key.<br/>
        /// client = Together()<br/>
        /// windows = client.organization.billing.list_usage(<br/>
        ///     month="2026-06",<br/>
        ///     granularity="day",<br/>
        ///     prorate_fixed_spend=True,<br/>
        /// )<br/>
        /// for window in windows:<br/>
        ///     for item in window.line_items:<br/>
        ///         print(window.start_time, item.type, item.product_name, item.cost)
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Together.AutoSDKHttpResponse<global::Together.BillingUsageReport>> GetOrganizationBillingUsageAsResponseAsync(
            string? month = default,
            global::Together.GetOrganizationBillingUsageGranularity? granularity = default,
            int? limit = default,
            string? after = default,
            bool? prorateFixedSpend = default,
            global::Together.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}