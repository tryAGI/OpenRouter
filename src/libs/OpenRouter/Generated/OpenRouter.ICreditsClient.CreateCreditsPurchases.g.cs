#nullable enable

namespace OpenRouter
{
    public partial interface ICreditsClient
    {
        /// <summary>
        /// Buy credits with a machine payment<br/>
        /// Starts an agent credit purchase paid with a Machine Payments Protocol (MPP) credential. Open USD (OUSD) is the default token on Tempo when available. Bridged USDC (USDC.e) is an alternative, and card is available when offered. Discover currencies in `x-payment-info.offers`; select a runtime challenge by its `request.currency` contract address, not a purchase-body field. The first call answers `402` with one `WWW-Authenticate: Payment ...` challenge per payment option; pay one of them and retry the same request, same `Idempotency-Key`, with the signed credential in `Payment-Authorization: Payment ...` (or in `Authorization: Payment ...` when the management key is sent as `X-Api-Key`). A paid request answers `202`: the transfer was broadcast or the card was charged, and the payment is still being confirmed, so credits arrive asynchronously. Poll the URL in the `Location` header, `GET /api/v1/credits/purchases/{id}`, until `status` is `credited` or `failed`.
        /// </summary>
        /// <param name="idempotencyKey">
        /// Identifies the purchase. Send the same value on the unpaid request and on the paid retry; use a new value for a new purchase.<br/>
        /// Example: 6f1f7f0e-2b1a-4f57-9a43-3c1f6f3e8b0d
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.CreditPurchaseResponse> CreateCreditsPurchasesAsync(

            global::OpenRouter.CreateCreditPurchaseRequest request,
            string? idempotencyKey = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Buy credits with a machine payment<br/>
        /// Starts an agent credit purchase paid with a Machine Payments Protocol (MPP) credential. Open USD (OUSD) is the default token on Tempo when available. Bridged USDC (USDC.e) is an alternative, and card is available when offered. Discover currencies in `x-payment-info.offers`; select a runtime challenge by its `request.currency` contract address, not a purchase-body field. The first call answers `402` with one `WWW-Authenticate: Payment ...` challenge per payment option; pay one of them and retry the same request, same `Idempotency-Key`, with the signed credential in `Payment-Authorization: Payment ...` (or in `Authorization: Payment ...` when the management key is sent as `X-Api-Key`). A paid request answers `202`: the transfer was broadcast or the card was charged, and the payment is still being confirmed, so credits arrive asynchronously. Poll the URL in the `Location` header, `GET /api/v1/credits/purchases/{id}`, until `status` is `credited` or `failed`.
        /// </summary>
        /// <param name="idempotencyKey">
        /// Identifies the purchase. Send the same value on the unpaid request and on the paid retry; use a new value for a new purchase.<br/>
        /// Example: 6f1f7f0e-2b1a-4f57-9a43-3c1f6f3e8b0d
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.CreditPurchaseResponse>> CreateCreditsPurchasesAsResponseAsync(

            global::OpenRouter.CreateCreditPurchaseRequest request,
            string? idempotencyKey = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Buy credits with a machine payment<br/>
        /// Starts an agent credit purchase paid with a Machine Payments Protocol (MPP) credential. Open USD (OUSD) is the default token on Tempo when available. Bridged USDC (USDC.e) is an alternative, and card is available when offered. Discover currencies in `x-payment-info.offers`; select a runtime challenge by its `request.currency` contract address, not a purchase-body field. The first call answers `402` with one `WWW-Authenticate: Payment ...` challenge per payment option; pay one of them and retry the same request, same `Idempotency-Key`, with the signed credential in `Payment-Authorization: Payment ...` (or in `Authorization: Payment ...` when the management key is sent as `X-Api-Key`). A paid request answers `202`: the transfer was broadcast or the card was charged, and the payment is still being confirmed, so credits arrive asynchronously. Poll the URL in the `Location` header, `GET /api/v1/credits/purchases/{id}`, until `status` is `credited` or `failed`.
        /// </summary>
        /// <param name="idempotencyKey">
        /// Identifies the purchase. Send the same value on the unpaid request and on the paid retry; use a new value for a new purchase.<br/>
        /// Example: 6f1f7f0e-2b1a-4f57-9a43-3c1f6f3e8b0d
        /// </param>
        /// <param name="creditAmountUsd">
        /// Credits to buy, in USD with at most two decimals. The platform fee is added on top and shown in the challenge and the receipt.<br/>
        /// Example: 25.00
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.CreditPurchaseResponse> CreateCreditsPurchasesAsync(
            string creditAmountUsd,
            string? idempotencyKey = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}