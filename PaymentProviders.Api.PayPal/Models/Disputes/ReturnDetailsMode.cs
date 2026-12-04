namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The method that the customer used to return the product.</summary>
public static class ReturnDetailsMode
{
    /// <summary>The customer shipped the product back to the merchant.</summary>
    public const string Shipped = "SHIPPED";

    /// <summary>The customer returned the item to the merchant in person.</summary>
    public const string InPerson = "IN_PERSON";
}
