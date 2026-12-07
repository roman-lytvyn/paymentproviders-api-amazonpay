using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.AmazonPay.Models;
using Refit;

namespace PaymentProviders.Api.AmazonPay.Services.Api;

internal interface IAmazonPayMerchantAccountsApi
{
    [Post("/v2/merchantAccounts")]
    Task<ApiResponse<RegisterAmazonPayAccountResponse>> Register([Body] RegisterAmazonPayAccountRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/v2/merchantAccounts/{merchantAccountId}")]
    Task<ApiResponse<Dictionary<string, dynamic>>> Update(string merchantAccountId, [Body] UpdateAmazonPayAccountRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/merchantAccounts/{merchantAccountId}")]
    Task<ApiResponse<Dictionary<string, dynamic>>> Delete(string merchantAccountId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
