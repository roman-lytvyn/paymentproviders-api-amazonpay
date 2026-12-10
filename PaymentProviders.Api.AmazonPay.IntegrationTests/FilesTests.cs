using PaymentProviders.Api.AmazonPay.Models;

namespace PaymentProviders.Api.AmazonPay.IntegrationTests;

public class FilesTests : TestsBase
{
	[Test]
	public async Task Upload_ReturnsAnAddressToSendTheFileTo()
	{
		var file = Ok(await Api.Files.UploadAsync(new UploadFileRequest { Type = "pdf", Purpose = "disputeEvidence" }));

		Assert.That(file.Id, Is.Not.Null.And.Not.Empty);
		Assert.That(file.Url, Does.StartWith("https://"));
	}
}
