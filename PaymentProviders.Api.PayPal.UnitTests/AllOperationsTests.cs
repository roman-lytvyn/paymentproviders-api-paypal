using System.Reflection;
using PaymentProviders.Api.PayPal.Services;

namespace PaymentProviders.Api.PayPal.UnitTests;

/// <summary>Calls every operation of every service once, against a stub.</summary>
public class AllOperationsTests
{
	private static IEnumerable<TestCaseData> Operations() =>
		from property in typeof(PayPalApiClient).GetProperties()
		where property.PropertyType != typeof(AuthenticationService) // signs in differently, see AuthenticationTests
		from method in property.PropertyType.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
		where typeof(Task).IsAssignableFrom(method.ReturnType)
		select new TestCaseData(property, method).SetName($"{property.Name}.{method.Name}");

	[TestCaseSource(nameof(Operations))]
	public async Task SendsOneRequest(PropertyInfo service, MethodInfo method)
	{
		var stub = new StubHandler();
		var arguments = method.GetParameters().Select(Argument).ToArray();

		var call = (Task)method.Invoke(service.GetValue(stub.Client()), arguments)!;
		await call;

		Assert.That(stub.Requests, Has.Count.EqualTo(1));
		var request = stub.Requests[0];
		var path = Uri.UnescapeDataString(request.RequestUri!.AbsolutePath);
		Assert.That(path, Does.Match("^/v[123]/"));
		Assert.That(path, Does.Not.Contain("{").And.Not.Contain("//"));
		Assert.That(request.Headers.Authorization!.Scheme, Is.EqualTo("Bearer"));
		if (request.Method != HttpMethod.Get && request.Method != HttpMethod.Delete)
		{
			Assert.That(stub.ContentTypes[0], Is.Not.Null);
			Assert.That(stub.Bodies[0], Is.Not.EqualTo("null"));
		}

		var result = (PayPalResponse)call.GetType().GetProperty("Result")!.GetValue(call)!;
		Assert.That((int)result.StatusCode, Is.EqualTo(200));
	}

	private static object? Argument(ParameterInfo parameter)
	{
		var type = parameter.ParameterType;
		if (parameter.HasDefaultValue)
			return type == typeof(CancellationToken) ? CancellationToken.None : null;
		if (parameter.Name == "eventBody")
			return "{}";
		if (type == typeof(string))
			return parameter.Name + "-1";
		if (type == typeof(PayPalWebhookHeaders))
			return new PayPalWebhookHeaders();
		return Activator.CreateInstance(type);
	}
}
