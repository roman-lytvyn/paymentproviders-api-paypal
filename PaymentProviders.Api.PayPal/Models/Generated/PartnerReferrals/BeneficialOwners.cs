using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Beneficial owners of the entity.</summary>
public class BeneficialOwners
{
    /// <summary>Individual beneficial owners.</summary>
    [JsonProperty("individual_beneficial_owners")]
    public List<IndividualBeneficialOwner>? IndividualBeneficialOwners { get; set; }

    /// <summary>Business beneficial owners.</summary>
    [JsonProperty("business_beneficial_owners")]
    public List<BusinessBeneficialOwner>? BusinessBeneficialOwners { get; set; }
}
