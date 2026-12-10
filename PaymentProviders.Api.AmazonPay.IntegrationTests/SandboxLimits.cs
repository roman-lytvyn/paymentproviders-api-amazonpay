namespace PaymentProviders.Api.AmazonPay.IntegrationTests;

/// <summary>Endpoints no test can call successfully in the sandbox as it is set up, each with the reason.</summary>
public static class SandboxLimits
{
	private const string NeedsBuyer = "Takes a token that only a sandbox buyer signing in with Amazon in a browser produces.";

	private const string NeedsCheckoutApproval = "Takes a Charge Permission, which exists only after a sandbox buyer approved a checkout in a browser; set AMAZONPAY_CHARGE_PERMISSION_ID.";

	private const string NeedsCharge = "Disputes are filed for a captured Charge of a Charge Permission that a sandbox buyer approved in a browser.";

	private const string PartnerOnly = "Only an Amazon Pay solution provider (partner) account may manage merchant accounts for other merchants.";

	private const string InStoreOnly = "Needs a merchant account enabled for in-store payments and a scan code of a buyer's Amazon Pay app.";

	public static IReadOnlyDictionary<string, string> Reasons { get; } = Build();

	private static Dictionary<string, string> Build()
	{
		var reasons = new Dictionary<string, string>
		{
			["GET /v2/buyers/{buyerToken}"] = NeedsBuyer,
			["GET /v2/authorizationTokens/{mwsAuthToken}"] = "Takes an MWS authorization token that a merchant of the legacy Amazon Pay API granted.",
			["POST /v2/checkoutSessions/{checkoutSessionId}/complete"] = "Completes a checkout session the buyer already reviewed and confirmed in a browser.",
			["POST /v2/checkoutSessions/{checkoutSessionId}/finalize"] = "Finalizes a checkout session the buyer already reviewed and confirmed in a browser.",
			["DELETE /v2/chargePermissions/{chargePermissionId}/close"] = "Closing consumes the Charge Permission, which only a sandbox buyer can create again.",
			["PATCH /v2/charges/{chargeId}"] = "Only payment service providers may change the status of a Charge.",
			["POST /v2/disputes"] = NeedsCharge,
			["GET /v2/disputes/{disputeId}"] = NeedsCharge,
			["PATCH /v2/disputes/{disputeId}"] = NeedsCharge,
			["POST /v2/disputes/{disputeId}/contest"] = NeedsCharge,
			["POST /v2/merchantAccounts"] = PartnerOnly,
			["PATCH /v2/merchantAccounts/{merchantAccountId}"] = PartnerOnly,
			["DELETE /v2/merchantAccounts/{merchantAccountId}"] = PartnerOnly,
			["POST /v2/in-store/merchantScan"] = InStoreOnly,
			["POST /v2/in-store/charge"] = InStoreOnly,
			["POST /v2/in-store/refund"] = InStoreOnly
		};

		if (AmazonPayTestConfig.ChargePermissionId == null)
			foreach (var endpoint in new[]
			{
				"GET /v2/chargePermissions/{chargePermissionId}",
				"PATCH /v2/chargePermissions/{chargePermissionId}",
				"POST /v2/charges",
				"GET /v2/charges/{chargeId}",
				"POST /v2/charges/{chargeId}/capture",
				"DELETE /v2/charges/{chargeId}/cancel",
				"POST /v2/refunds",
				"GET /v2/refunds/{refundId}",
				"POST /v2/deliveryTrackers"
			})
				reasons[endpoint] = NeedsCheckoutApproval;

		return reasons;
	}
}
