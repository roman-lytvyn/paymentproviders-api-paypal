namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The initial state of the plan. Allowed input values are CREATED and ACTIVE.</summary>
public static class PlanCreateRequestStatus
{
    /// <summary>The plan was created. You cannot create subscriptions for a plan in this state.</summary>
    public const string Created = "CREATED";

    /// <summary>The plan is inactive.</summary>
    public const string Inactive = "INACTIVE";

    /// <summary>The plan is active. You can only create subscriptions for a plan in this state.</summary>
    public const string Active = "ACTIVE";
}
