namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The evidence type.</summary>
public static class EvidenceType
{
    /// <summary>Proof of fulfillment should be a copy of the actual shipping label on the package that shows the destination address and the shipping company's stamp to verify the shipment date.</summary>
    public const string ProofOfFulfillment = "PROOF_OF_FULFILLMENT";

    /// <summary>Proof of refund issued to the buyer</summary>
    public const string ProofOfRefund = "PROOF_OF_REFUND";

    /// <summary>Proof of delivery signature.</summary>
    public const string ProofOfDeliverySignature = "PROOF_OF_DELIVERY_SIGNATURE";

    /// <summary>Copy of original receipt or invoice.</summary>
    public const string ProofOfReceiptCopy = "PROOF_OF_RECEIPT_COPY";

    /// <summary>Copy of terms and conditions,contract or store return policy</summary>
    public const string ReturnPolicy = "RETURN_POLICY";

    /// <summary>Copy of billing agreement.</summary>
    public const string BillingAgreement = "BILLING_AGREEMENT";

    /// <summary>Proof of reshipment should be a copy of the actual shipping label on the package that shows the destination address and the shipping company's stamp to verify the reshipment date.</summary>
    public const string ProofOfReshipment = "PROOF_OF_RESHIPMENT";

    /// <summary>A copy of the original description of the item or service</summary>
    public const string ItemDescription = "ITEM_DESCRIPTION";

    /// <summary>Copy of the police report filed.</summary>
    public const string PoliceReport = "POLICE_REPORT";

    /// <summary>More information has to be provided about the claim using the affidavit.</summary>
    public const string Affidavit = "AFFIDAVIT";

    /// <summary>Document showing item/service was paid by another payment method.</summary>
    public const string PaidWithOtherMethod = "PAID_WITH_OTHER_METHOD";

    /// <summary>Copy of contract if applicable.</summary>
    public const string CopyOfContract = "COPY_OF_CONTRACT";

    /// <summary>Copy of terminal/ATM receipt.</summary>
    public const string TerminalAtmReceipt = "TERMINAL_ATM_RECEIPT";

    /// <summary>Explanation of what the price difference is related to (increased tip amount, shipping charges, taxes, etc).</summary>
    public const string PriceDifferenceReason = "PRICE_DIFFERENCE_REASON";

    /// <summary>Source of expected conversion rate or fee.</summary>
    public const string SourceConversionRate = "SOURCE_CONVERSION_RATE";

    /// <summary>Bank/Credit statement showing withdrawal transaction.</summary>
    public const string BankStatement = "BANK_STATEMENT";

    /// <summary>The credit due reason.</summary>
    public const string CreditDueReason = "CREDIT_DUE_REASON";

    /// <summary>The request credit receipt.</summary>
    public const string RequestCreditReceipt = "REQUEST_CREDIT_RECEIPT";

    /// <summary>Proof of shipment or postage that shows you returned this item to your seller and should be a copy of the actual shipping label used.</summary>
    public const string ProofOfReturn = "PROOF_OF_RETURN";

    /// <summary>Additional evidence information during case creation.</summary>
    public const string Create = "CREATE";

    /// <summary>The evidence related to the reason change.</summary>
    public const string ChangeReason = "CHANGE_REASON";

    /// <summary>Document should show that the seller issued a refund outside Paypal.</summary>
    public const string ProofOfRefundOutsidePaypal = "PROOF_OF_REFUND_OUTSIDE_PAYPAL";

    /// <summary>Check with buyer if item Delivered (seller provided Proof of Shipping)</summary>
    public const string ReceiptOfMerchandise = "RECEIPT_OF_MERCHANDISE";

    /// <summary>Document confirming that the item has been confiscated.</summary>
    public const string CustomsDocument = "CUSTOMS_DOCUMENT";

    /// <summary>Custom fees receipt paid by the buyer</summary>
    public const string CustomsFeeReceipt = "CUSTOMS_FEE_RECEIPT";

    /// <summary>Any resolution reached with the seller should be communicated to PayPal.</summary>
    public const string InformationOnResolution = "INFORMATION_ON_RESOLUTION";

    /// <summary>Any additional information of the item purchased.</summary>
    public const string AdditionalInformationOfItem = "ADDITIONAL_INFORMATION_OF_ITEM";

    /// <summary>Specific details of a purchase made under a particular transaction has to be given.</summary>
    public const string DetailsOfPurchase = "DETAILS_OF_PURCHASE";

    /// <summary>More information required on how the item was damaged or was significantly different from the item advertised.</summary>
    public const string ProofOfSignificantDifference = "PROOF_OF_SIGNIFICANT_DIFFERENCE";

    /// <summary>Any screenshot or download/usage log showing that the software or service was unavailable or non-functional.</summary>
    public const string ProofOfSoftwareOrServiceNotAsDescribed = "PROOF_OF_SOFTWARE_OR_SERVICE_NOT_AS_DESCRIBED";

    /// <summary>Documentation from a third party or organization that evaluated this item that confirms they confiscated it.</summary>
    public const string ProofOfConfiscation = "PROOF_OF_CONFISCATION";

    /// <summary>Documentation supporting the claim that the item is damaged.</summary>
    public const string ProofOfDamage = "PROOF_OF_DAMAGE";

    /// <summary>Report filed with a law enforcement agency or government organization. Examples of such agencies are - Internet Crime Complaint Center (www.ic3.gov), state Consumer Protection office, state police or a Federal law enforcement agency such as the FBI or Postal Inspection Service.</summary>
    public const string CopyOfLawEnforcementAgencyReport = "COPY_OF_LAW_ENFORCEMENT_AGENCY_REPORT";

    /// <summary>Additional proof of shipment such as a packing list, detailed invoice, or shipping manifest to confirm that all items have been shipped. Include carrier name and tracking number if available.</summary>
    public const string AdditionalProofOfShipment = "ADDITIONAL_PROOF_OF_SHIPMENT";

    /// <summary>Documentation from the carrier should confirm the reason why they refuse to ship the item in question and the extent of the original damage.</summary>
    public const string ProofOfDenialByCarrier = "PROOF_OF_DENIAL_BY_CARRIER";

    /// <summary>Proof should be provided by an unbiased third-party, such as a dealer, appraiser or another individual or organisation that's qualified in the area of the item in question (other than yourself), and detail the extent of the damage or clearly explain how the item received significantly differs from the item advertised.</summary>
    public const string ThirdpartyProofForDamageOrSignificantDifference = "THIRDPARTY_PROOF_FOR_DAMAGE_OR_SIGNIFICANT_DIFFERENCE";

    /// <summary>The document you have provided doesn't support your claim that the item is Significantly Not as Described. Please provide a document to clearly show how the item received significantly differs from the item advertised.</summary>
    public const string ValidSupportingDocument = "VALID_SUPPORTING_DOCUMENT";

    /// <summary>The document you have provided is illegible, unclear, or too dark to read. Please provide a document that is legible and clear to read.</summary>
    public const string LegibleSupportingDocument = "LEGIBLE_SUPPORTING_DOCUMENT";

    /// <summary>Online tracking information for remaining items that have to be shipped to the seller.</summary>
    public const string ReturnTrackingInformation = "RETURN_TRACKING_INFORMATION";

    /// <summary>Confirmation that the item has been received.</summary>
    public const string DeliveryReceipt = "DELIVERY_RECEIPT";

    /// <summary>In-store receipt or online verification should clearly show that the buyer picked up the item.</summary>
    public const string ProofOfInstoreReceipt = "PROOF_OF_INSTORE_RECEIPT";

    /// <summary>Tracking information should include the carrier name, online tracking number and the website where the shipment can be tracked.</summary>
    public const string AdditionalTrackingInformation = "ADDITIONAL_TRACKING_INFORMATION";

    /// <summary>Proof of shipment or postage should be a copy of the actual shipping label on the package that shows the destination address and the carrier's stamp to verify the shipment date.</summary>
    public const string ProofOfShipmentPostage = "PROOF_OF_SHIPMENT_POSTAGE";

    /// <summary>Online tracking information to confirm delivery of item.</summary>
    public const string OnlineTrackingInformation = "ONLINE_TRACKING_INFORMATION";

    /// <summary>Proof should be an in-store refund receipt or company documentation that clearly shows a completed refund for the transaction.</summary>
    public const string ProofOfInstoreRefund = "PROOF_OF_INSTORE_REFUND";

    /// <summary>Proof should be compelling evidence to prove that the item or service was as described and was delivered to the buyer. Include information such as transaction ID, invoice ID, name or email to associate the evidence with the buyer along with date and time of the delivery.</summary>
    public const string ProofForSoftwareOrServiceDelivered = "PROOF_FOR_SOFTWARE_OR_SERVICE_DELIVERED";

    /// <summary>Return address is required for the buyer to ship the merchandise back to the seller.</summary>
    public const string ReturnAddressForShipping = "RETURN_ADDRESS_FOR_SHIPPING";

    /// <summary>To validate a claim, a copy of the eparcel manifest showing the buyer's address from Australia Post is required.</summary>
    public const string CopyOfTheEparcelManifest = "COPY_OF_THE_EPARCEL_MANIFEST";

    /// <summary>The shipping manifest must show the buyer's address and can be obtained from the carrier.</summary>
    public const string CopyOfShippingManifest = "COPY_OF_SHIPPING_MANIFEST";

    /// <summary>Appeal affidavit is needed to make an appeal for any case outcome.</summary>
    public const string AppealAffidavit = "APPEAL_AFFIDAVIT";

    /// <summary>Check with buyer if the replacement of the item sent by the seller was received</summary>
    public const string ReceiptOfReplacement = "RECEIPT_OF_REPLACEMENT";

    /// <summary>Need Copy of Drivers license.</summary>
    public const string CopyOfDriversLicense = "COPY_OF_DRIVERS_LICENSE";

    /// <summary>Additional Details about how account was accessed/what was changed.</summary>
    public const string AccountChangeInformation = "ACCOUNT_CHANGE_INFORMATION";

    /// <summary>Address where item was supposed to be delivered.</summary>
    public const string DeliveryAddress = "DELIVERY_ADDRESS";

    /// <summary>Confirmation that item was received and issue resolved.</summary>
    public const string ConfirmationOfResolution = "CONFIRMATION_OF_RESOLUTION";

    /// <summary>Copy of merchant's response when the resolution was attempted.</summary>
    public const string MerchantResponse = "MERCHANT_RESPONSE";

    /// <summary>A Detailed description about the account or card level permission given to another person.</summary>
    public const string PermissionDescription = "PERMISSION_DESCRIPTION";

    /// <summary>Details of the merchandise's current location.</summary>
    public const string StatusOfMerchandise = "STATUS_OF_MERCHANDISE";

    /// <summary>Details of where and when the card was lost/stolen?.</summary>
    public const string LostCardDetails = "LOST_CARD_DETAILS";

    /// <summary>Details of the last valid transaction made on the card.</summary>
    public const string LastValidTransactionDetails = "LAST_VALID_TRANSACTION_DETAILS";

    /// <summary>Document to confirm that the item to be returned to the seller has been shipped.</summary>
    public const string AdditionalProofOfReturn = "ADDITIONAL_PROOF_OF_RETURN";

    /// <summary>Signed declaration about the information provided.</summary>
    public const string Declaration = "DECLARATION";

    /// <summary>Image of open box with returned items and shipping label clearly visible.</summary>
    public const string ProofOfMissingItems = "PROOF_OF_MISSING_ITEMS";

    /// <summary>Image of empty box or returned items that are different from what were expected and shipping label clearly visible.</summary>
    public const string ProofOfEmptyPackageOrDifferentItem = "PROOF_OF_EMPTY_PACKAGE_OR_DIFFERENT_ITEM";

    /// <summary>Any proof about the non receipt of the item, such as screenshot of tracking info.</summary>
    public const string ProofOfItemNotReceived = "PROOF_OF_ITEM_NOT_RECEIVED";

    /// <summary>Order details or photos of the item/service/booking/digital download available on the website.</summary>
    public const string OrderDetails = "ORDER_DETAILS";

    /// <summary>The website URLs of the item/service/booking/digital download.</summary>
    public const string ListingUrl = "LISTING_URL";

    /// <summary>Insurance information of the shipped item.</summary>
    public const string ShippingInsurance = "SHIPPING_INSURANCE";

    /// <summary>Copy of the buyer response or any other document showing buyer's understanding of the item/service/booking/digital download purchased.</summary>
    public const string BuyerResponse = "BUYER_RESPONSE";

    /// <summary>Photos of the item that were shipped to the buyer.</summary>
    public const string PhotosOfShippedItem = "PHOTOS_OF_SHIPPED_ITEM";

    /// <summary>Other.</summary>
    public const string Other = "OTHER";

    /// <summary>Cancellation details information, for example- cancellation date, cancellation number.</summary>
    public const string CancellationDetails = "CANCELLATION_DETAILS";

    /// <summary>Merchant contacted details information, for example- merchant contacted time, mode of contacting.</summary>
    public const string MerchantContactDetails = "MERCHANT_CONTACT_DETAILS";

    /// <summary>Item related details information, for example- expected delivery date.</summary>
    public const string ItemDetails = "ITEM_DETAILS";

    /// <summary>Proof of the correct recipient name, email or phone.</summary>
    public const string CorrectRecipientInformation = "CORRECT_RECIPIENT_INFORMATION";

    /// <summary>Details on why the funds were not delivered to the correct recipient.</summary>
    public const string ExplanationOfFundsNotDelivered = "EXPLANATION_OF_FUNDS_NOT_DELIVERED";

    /// <summary>Details of the recall confirmation from the customer.</summary>
    public const string ConfirmationOfRecall = "CONFIRMATION_OF_RECALL";

    /// <summary>Messages or conversations exchanged with the sender.</summary>
    public const string CommunicationWithTheSender = "COMMUNICATION_WITH_THE_SENDER";

    /// <summary>The reason or intent behind making the payment.</summary>
    public const string PaymentReason = "PAYMENT_REASON";

    /// <summary>Any correspondence or documentation that provides the buyer with a proof of the anticipated date when a purchased item will be delivered.</summary>
    public const string ProofOfExpectedDeliveryDate = "PROOF_OF_EXPECTED_DELIVERY_DATE";

    /// <summary>Any notification sent to the customer informing them that the expected delivery of an item has been delayed.</summary>
    public const string DeliveryDelayCommunication = "DELIVERY_DELAY_COMMUNICATION";

    /// <summary>Any other details that suggest suspicious or fraudulent activity.</summary>
    public const string AdditionalScamDetails = "ADDITIONAL_SCAM_DETAILS";

    /// <summary>Explanation for delayed reporting or response to the issue.</summary>
    public const string ReasonForLateOpening = "REASON_FOR_LATE_OPENING";

    /// <summary>Messages or conversations exchanged with the recipient.</summary>
    public const string CommunicationWithTheRecipient = "COMMUNICATION_WITH_THE_RECIPIENT";

    /// <summary>Steps taken to confirm the recipient’s identity or legitimacy.</summary>
    public const string EffortsToVerifyRecipient = "EFFORTS_TO_VERIFY_RECIPIENT";
}
