using PaymentProviders.Api.PayPal.Models;

namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>Web experience profiles in the sandbox.</summary>
public class WebProfilesTests : TestsBase
{
	[Test]
	public async Task AProfileCanBeCreatedReadChangedAndDeleted()
	{
		var id = Ok(await Client.WebProfiles.CreateAsync(NewProfile())).Value!.Id!;

		try
		{
			Ok(await Client.WebProfiles.PatchAsync(id,
				new List<Patch> { new() { Op = PatchOp.Add, Path = "/presentation/brand_name", Value = "Changed" } }));
			Assert.That(Ok(await Client.WebProfiles.GetAsync(id)).Value!.Presentation!.BrandName, Is.EqualTo("Changed"));
			Ok(await Client.WebProfiles.UpdateAsync(id, NewProfile()));
			Ok(await Client.WebProfiles.ListAsync());
		}
		finally
		{
			Ok(await Client.WebProfiles.DeleteAsync(id));
		}
	}

	private static WebProfile NewProfile() => new() { Name = Unique("profile")[..30], Presentation = new Presentation { BrandName = "Example" } };
}
