using PaymentProviders.Api.AmazonPay.Models;

namespace PaymentProviders.Api.AmazonPay.IntegrationTests;

public class ReportsTests : TestsBase
{
	private static readonly TimeSpan Processing = TimeSpan.FromMinutes(2);

	[Test]
	public async Task CreateListGet_AndReadTheDocumentOfAFinishedReport()
	{
		var (start, end) = RecentWindow();
		var created = Ok(await Api.Reports.CreateAsync(new CreateReportRequest
		{
			ReportType = ReportTypes.GetFlatFileOffamazonpaymentsAuthorizationData,
			StartTime = start,
			EndTime = end
		}));
		Assert.That(created.ReportId, Is.Not.Null.And.Not.Empty);

		var listed = Ok(await Api.Reports.ListAsync(new ReportsListOptions
		{
			ReportTypes = new[] { ReportTypes.GetFlatFileOffamazonpaymentsAuthorizationData },
			PageSize = 10
		}));
		Assert.That(listed.Reports, Is.Not.Null);

		var deadline = DateTime.UtcNow + Processing;
		Report report;
		while (true)
		{
			report = Ok(await Api.Reports.GetAsync(created.ReportId!));
			Assert.That(report.ReportId, Is.EqualTo(created.ReportId));
			Assert.That(report.ReportType, Is.EqualTo(ReportTypes.GetFlatFileOffamazonpaymentsAuthorizationData));
			if (report.ProcessingStatus != ProcessingStatus.InProgress && report.ProcessingStatus != null || DateTime.UtcNow > deadline)
				break;
			await Task.Delay(TimeSpan.FromSeconds(5));
		}

		Assert.That(report.ProcessingStatus, Is.EqualTo(ProcessingStatus.Completed), $"The report did not finish within {Processing.TotalSeconds:0} s.");
		Assert.That(report.ReportDocumentId, Is.Not.Null.And.Not.Empty);

		var document = Ok(await Api.ReportDocuments.GetAsync(report.ReportDocumentId!));
		Assert.That(document.ReportDocumentId, Is.EqualTo(report.ReportDocumentId));
		Assert.That(document.Url, Does.StartWith("https://"));
	}

	[Test]
	public async Task Get_OfAnUnknownReport_IsRefused() =>
		Refused(await Api.Reports.GetAsync("0"));

	[Test]
	public async Task Create_WithAnUnknownType_IsRefused() =>
		Refused(await Api.Reports.CreateAsync(new CreateReportRequest { ReportType = "_UNKNOWN_", StartTime = RecentWindow().Start, EndTime = RecentWindow().End }));
}

public class ReportSchedulesTests : TestsBase
{
	[Test]
	public async Task CreateListGetCancel_FollowTheLifeOfASchedule()
	{
		var created = Ok(await Api.ReportSchedules.CreateAsync(new CreateReportScheduleRequest
		{
			ReportType = ReportTypes.GetFlatFileOffamazonpaymentsAuthorizationData,
			ScheduleFrequency = ScheduleFrequency.P7d,
			NextReportCreationTime = DateTime.UtcNow.AddDays(1).ToString("yyyy-MM-dd'T'HH:mm:ss'Z'"),
			DeleteExistingSchedule = true
		}));
		Assert.That(created.ReportScheduleId, Is.Not.Null.And.Not.Empty);

		try
		{
			var listed = Ok(await Api.ReportSchedules.ListAsync(new ReportSchedulesListOptions
			{
				ReportTypes = new[] { ReportTypes.GetFlatFileOffamazonpaymentsAuthorizationData }
			}));
			Assert.That(listed.ReportSchedules!.Select(schedule => schedule.ReportScheduleId), Contains.Item(created.ReportScheduleId));

			var read = Ok(await Api.ReportSchedules.GetAsync(created.ReportScheduleId!));
			Assert.That(read.ReportType, Is.EqualTo(ReportTypes.GetFlatFileOffamazonpaymentsAuthorizationData));
			Assert.That(read.ScheduleFrequency, Is.EqualTo(ScheduleFrequency.P7d));
		}
		finally
		{
			var cancelled = await Api.ReportSchedules.CancelAsync(created.ReportScheduleId!, new Dictionary<string, dynamic>());
			Assert.That(cancelled.IsSuccess, Is.True, Describe(cancelled));
		}
	}

	[Test]
	public async Task Get_OfAnUnknownSchedule_IsRefused() =>
		Refused(await Api.ReportSchedules.GetAsync("0"));
}
