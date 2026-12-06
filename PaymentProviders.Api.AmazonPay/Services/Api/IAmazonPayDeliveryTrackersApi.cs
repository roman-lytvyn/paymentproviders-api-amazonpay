using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.AmazonPay.Models;
using Refit;

namespace PaymentProviders.Api.AmazonPay.Services.Api;

internal interface IAmazonPayDeliveryTrackersApi
{
    [Post("/v2/deliveryTrackers")]
    Task<ApiResponse<DeliveryTrackerResponse>> Create([Body] DeliveryTrackerRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
