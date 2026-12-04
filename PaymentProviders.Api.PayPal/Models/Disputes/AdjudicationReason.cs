namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The reason for the adjudication type.</summary>
public static class AdjudicationReason
{
    /// <summary>Seller submitted proof of correct charge.</summary>
    public const string AmountDifferenceExpectedDueToFees = "AMOUNT_DIFFERENCE_EXPECTED_DUE_TO_FEES";

    /// <summary>Seller had disclosed billing agreement changes upfront.</summary>
    public const string BillingAgreementChangeDisclosed = "BILLING_AGREEMENT_CHANGE_DISCLOSED";

    /// <summary>Seller had not disclosed billing agreement changes upfront.</summary>
    public const string BillingAgreementChangeNotDisclosed = "BILLING_AGREEMENT_CHANGE_NOT_DISCLOSED";

    /// <summary>Seller had shared change in billing agreement date upfront.</summary>
    public const string BillingAgreementDateChangeDisclosed = "BILLING_AGREEMENT_DATE_CHANGE_DISCLOSED";

    /// <summary>Seller had not shared change in billing agreement date upfront.</summary>
    public const string BillingAgreementDateChangeNotDisclosed = "BILLING_AGREEMENT_DATE_CHANGE_NOT_DISCLOSED";

    /// <summary>Buyer has attempted to return the item.</summary>
    public const string BuyerAttemptedReturn = "BUYER_ATTEMPTED_RETURN";

    /// <summary>Buyer was charged only once and did not submit sufficient evidence of duplicate charge.</summary>
    public const string BuyerBilledOnlyOnce = "BUYER_BILLED_ONLY_ONCE";

    /// <summary>Buyer cancelled the case.</summary>
    public const string BuyerCancelledCase = "BUYER_CANCELLED_CASE";

    /// <summary>Buyer cancelled the service or recurring transaction.</summary>
    public const string BuyerCancelledService = "BUYER_CANCELLED_SERVICE";

    /// <summary>Buyer did not describe the issue to justify the refund.</summary>
    public const string BuyerFailedToDescribeIssue = "BUYER_FAILED_TO_DESCRIBE_ISSUE";

    /// <summary>Buyer continues to possess the item or has received the service.</summary>
    public const string BuyerHasPossessionOfTheMerchandiseOrService = "BUYER_HAS_POSSESSION_OF_THE_MERCHANDISE_OR_SERVICE";

    /// <summary>Buyer did not attempt to resolve the issue with the seller.</summary>
    public const string BuyerMadeNoAttemptToResolveWithSeller = "BUYER_MADE_NO_ATTEMPT_TO_RESOLVE_WITH_SELLER";

    /// <summary>Buyer is not in possession of the item to be returned.</summary>
    public const string BuyerNotInPossessionOfItemToReturn = "BUYER_NOT_IN_POSSESSION_OF_ITEM_TO_RETURN";

    /// <summary>Buyer provided credit receipt or relevant documentation.</summary>
    public const string BuyerProvidedCreditReceipt = "BUYER_PROVIDED_CREDIT_RECEIPT";

    /// <summary>Buyer received the refund twice.</summary>
    public const string BuyerReceivedDuplicateRefund = "BUYER_RECEIVED_DUPLICATE_REFUND";

    /// <summary>Billing agreement was cancelled as per agreed terms.</summary>
    public const string CancelledPerTermsOfBillingAgreement = "CANCELLED_PER_TERMS_OF_BILLING_AGREEMENT";

    /// <summary>Buyer in possession of the card which was reported as stolen or lost.</summary>
    public const string CardNotStolen = "CARD_NOT_STOLEN";

    /// <summary>Buyer reported card as lost or stolen after the authorization date.</summary>
    public const string CardNotStolenBeforeAuth = "CARD_NOT_STOLEN_BEFORE_AUTH";

    /// <summary>Buyer recognizes the transaction as valid.</summary>
    public const string CustomerRecognizesTransaction = "CUSTOMER_RECOGNIZES_TRANSACTION";

    /// <summary>Case decision was made as per available information when specific reasons are not applicable.</summary>
    public const string DecisionBasedOnAvailableInformation = "DECISION_BASED_ON_AVAILABLE_INFORMATION";

    /// <summary>Item or service was delivered after the expected delivery date had passed.</summary>
    public const string DeliveryAfterExpectedDeliveryDate = "DELIVERY_AFTER_EXPECTED_DELIVERY_DATE";

    /// <summary>Delivery of the item or service is due within the expected delivery date.</summary>
    public const string DeliveryDueWithinExpectedDeliveryDate = "DELIVERY_DUE_WITHIN_EXPECTED_DELIVERY_DATE";

    /// <summary>Seller refused delivery or service of the item.</summary>
    public const string DeliveryOrServiceRefused = "DELIVERY_OR_SERVICE_REFUSED";

    /// <summary>Documentation provided supports the amount that was charged.</summary>
    public const string DocumentationMatchesAmountCharged = "DOCUMENTATION_MATCHES_AMOUNT_CHARGED";

    /// <summary>Documentation provided supports the amount charged on buyer's account.</summary>
    public const string DocumentationMatchesAmountInPaypalAccount = "DOCUMENTATION_MATCHES_AMOUNT_IN_PAYPAL_ACCOUNT";

    /// <summary>Buyer submitted sufficient proof of duplicate charge.</summary>
    public const string DuplicateAddFunds = "DUPLICATE_ADD_FUNDS";

    /// <summary>The case is decided based on Protection Policy.</summary>
    public const string EffortlessSellerProtection = "EFFORTLESS_SELLER_PROTECTION";

    /// <summary>Seller delivered the item in person.</summary>
    public const string InPersonDelivery = "IN_PERSON_DELIVERY";

    /// <summary>The pattern identified does not meet buyer protection eligibility.</summary>
    public const string IneligibleBuyerProtectionPolicy = "INELIGIBLE_BUYER_PROTECTION_POLICY";

    /// <summary>The pattern identified does not meet seller protection eligibility.</summary>
    public const string IneligibleSellerProtectionPolicy = "INELIGIBLE_SELLER_PROTECTION_POLICY";

    /// <summary>Seller agreed to replace the item.</summary>
    public const string InquiryOfferItemReplaced = "INQUIRY_OFFER_ITEM_REPLACED";

    /// <summary>Seller agreed to issue a partial refund to the buyer.</summary>
    public const string InquiryOfferPartialRefund = "INQUIRY_OFFER_PARTIAL_REFUND";

    /// <summary>Seller agreed to issue a refund for item return.</summary>
    public const string InquiryOfferRefundWithItemReturn = "INQUIRY_OFFER_REFUND_WITH_ITEM_RETURN";

    /// <summary>Seller agreed to replace the damaged item along with refunds applicable.</summary>
    public const string InquiryOfferRefundWithReplacement = "INQUIRY_OFFER_REFUND_WITH_REPLACEMENT";

    /// <summary>Seller appealed twice for the same reason with invalid reason.</summary>
    public const string InvalidAppealReason = "INVALID_APPEAL_REASON";

    /// <summary>The case is decided as invalid based on external network policy.</summary>
    public const string InvalidChargebackSellerFavour = "INVALID_CHARGEBACK_SELLER_FAVOUR";

    /// <summary>Seller provided invalid proof of delivery.</summary>
    public const string InvalidDeliveryProof = "INVALID_DELIVERY_PROOF";

    /// <summary>Buyer's signature confirmation missing in proof of delivery.</summary>
    public const string InvalidDeliveryProofSignature = "INVALID_DELIVERY_PROOF_SIGNATURE";

    /// <summary>The documentation provided is not valid.</summary>
    public const string InvalidDocumentation = "INVALID_DOCUMENTATION";

    /// <summary>Seller provided invalid proof of shipment.</summary>
    public const string InvalidProofOfShipment = "INVALID_PROOF_OF_SHIPMENT";

    /// <summary>Seller provided invalid proof of refund.</summary>
    public const string InvalidRefundProof = "INVALID_REFUND_PROOF";

    /// <summary>Seller's signature confirmation missing in proof of return.</summary>
    public const string InvalidReturnDeliveryNoSignatureProof = "INVALID_RETURN_DELIVERY_NO_SIGNATURE_PROOF";

    /// <summary>Buyer provided invalid proof of return.</summary>
    public const string InvalidReturnDeliveryProof = "INVALID_RETURN_DELIVERY_PROOF";

    /// <summary>Seller provided invalid tracking information.</summary>
    public const string InvalidTracking = "INVALID_TRACKING";

    /// <summary>Item was altered or repaired while in buyer's possession.</summary>
    public const string ItemAlteredRepaired = "ITEM_ALTERED_REPAIRED";

    /// <summary>Item or service provided didn’t match as it was advertised.</summary>
    public const string ItemNotAsAdvertised = "ITEM_NOT_AS_ADVERTISED";

    /// <summary>Item or service provided didn’t match as it was described.</summary>
    public const string ItemNotAsDescribed = "ITEM_NOT_AS_DESCRIBED";

    /// <summary>Item or service provided was not damaged or missing any parts.</summary>
    public const string ItemNotDamaged = "ITEM_NOT_DAMAGED";

    /// <summary>Seller did not deliver the item to the buyer.</summary>
    public const string ItemNotDelivered = "ITEM_NOT_DELIVERED";

    /// <summary>Item was not returned to seller.</summary>
    public const string ItemNotReturnedToSeller = "ITEM_NOT_RETURNED_TO_SELLER";

    /// <summary>Seller did not provide verified proof of shipment or delivery.</summary>
    public const string ItemNotShipped = "ITEM_NOT_SHIPPED";

    /// <summary>Item sent to the buyer was of different quality, quantity, color, or size.</summary>
    public const string ItemOfDifferentQualityOrQuantity = "ITEM_OF_DIFFERENT_QUALITY_OR_QUANTITY";

    /// <summary>Item was not delivered as it was no longer in stock.</summary>
    public const string ItemOutOfStockAndNotDelivered = "ITEM_OUT_OF_STOCK_AND_NOT_DELIVERED";

    /// <summary>Buyer returned the item to seller.</summary>
    public const string ItemReturnedToSeller = "ITEM_RETURNED_TO_SELLER";

    /// <summary>Seller's listing misrepresented the item.</summary>
    public const string ItemServiceMisrepresented = "ITEM_SERVICE_MISREPRESENTED";

    /// <summary>Seller's listing accurately represented the item.</summary>
    public const string ItemServiceNotMisrepresented = "ITEM_SERVICE_NOT_MISREPRESENTED";

    /// <summary>Buyer received the item or service from the seller.</summary>
    public const string ItemServiceReceivedByBuyer = "ITEM_SERVICE_RECEIVED_BY_BUYER";

    /// <summary>Item was sold in the condition as described by the seller.</summary>
    public const string ItemSoldAsDescribed = "ITEM_SOLD_AS_DESCRIBED";

    /// <summary>Item value or usability was not affected significantly.</summary>
    public const string ItemValueUnaffected = "ITEM_VALUE_UNAFFECTED";

    /// <summary>Seller appealed multiple times for the same reason without providing any additional evidence.</summary>
    public const string MultipleAppealsWithSameReason = "MULTIPLE_APPEALS_WITH_SAME_REASON";

    /// <summary>No documentation received from buyer.</summary>
    public const string NoDocumentationFromBuyer = "NO_DOCUMENTATION_FROM_BUYER";

    /// <summary>No documentation given to support that credit is due to buyer.</summary>
    public const string NoDocumentationSupportingDueOfCredit = "NO_DOCUMENTATION_SUPPORTING_DUE_OF_CREDIT";

    /// <summary>Seller did not provide proof of delivery.</summary>
    public const string NoProofOfDelivery = "NO_PROOF_OF_DELIVERY";

    /// <summary>Seller did not provide proof of fulfillment for a service or digital good.</summary>
    public const string NoProofOfDeliveryIntangible = "NO_PROOF_OF_DELIVERY_INTANGIBLE";

    /// <summary>Digital goods, services, or other Intangibles not covered under Protection Policies.</summary>
    public const string NoProtectionForDigitalGoodsService = "NO_PROTECTION_FOR_DIGITAL_GOODS_SERVICE";

    /// <summary>No response from buyer.</summary>
    public const string NoResponseFromBuyer = "NO_RESPONSE_FROM_BUYER";

    /// <summary>No response from buyer to the request for additional information.</summary>
    public const string NoResponseFromBuyerForAdditionalInfoRequest = "NO_RESPONSE_FROM_BUYER_FOR_ADDITIONAL_INFO_REQUEST";

    /// <summary>No response from seller.</summary>
    public const string NoSellerResponse = "NO_SELLER_RESPONSE";

    /// <summary>Seller did not respond to a request for additional information.</summary>
    public const string NoSellerResponseForAdditionalInfoRequest = "NO_SELLER_RESPONSE_FOR_ADDITIONAL_INFO_REQUEST";

    /// <summary>Seller did not provide valid proof of shipment.</summary>
    public const string NoValidShipmentProof = "NO_VALID_SHIPMENT_PROOF";

    /// <summary>No evidence of a billing error.</summary>
    public const string NotABillingError = "NOT_A_BILLING_ERROR";

    /// <summary>No evidence of unauthorized account access was found.</summary>
    public const string NotAnUnauthorizedTransaction = "NOT_AN_UNAUTHORIZED_TRANSACTION";

    /// <summary>Funds only added once and no duplication.</summary>
    public const string NotDuplicateFundsAddedOnce = "NOT_DUPLICATE_FUNDS_ADDED_ONCE";

    /// <summary>Funds only withdrawn once and no duplication.</summary>
    public const string NotDuplicateFundsWithdrawnOnce = "NOT_DUPLICATE_FUNDS_WITHDRAWN_ONCE";

    /// <summary>Seller did not ship to correct address.</summary>
    public const string NotShippedToCorrectAddress = "NOT_SHIPPED_TO_CORRECT_ADDRESS";

    /// <summary>Seller issued refund for missing items.</summary>
    public const string PartialRefundIssuedForMissingItems = "PARTIAL_REFUND_ISSUED_FOR_MISSING_ITEMS";

    /// <summary>Buyer accepted the partial refund offer.</summary>
    public const string PartialRefundOfferAccepted = "PARTIAL_REFUND_OFFER_ACCEPTED";

    /// <summary>Payment was previously refunded or reversed.</summary>
    public const string PaymentReversedAlready = "PAYMENT_REVERSED_ALREADY";

    /// <summary>Seller submitted proof of shipment instead of proof of delivery.</summary>
    public const string PosSubmittedInsteadOfPod = "POS_SUBMITTED_INSTEAD_OF_POD";

    /// <summary>Pre-authorized installment or balance is due to seller.</summary>
    public const string PreauthInstallmentDue = "PREAUTH_INSTALLMENT_DUE";

    /// <summary>Buyer submitted proof of being billed after the billing agreement was cancelled.</summary>
    public const string ProofOfBillingAfterCancellationAccepted = "PROOF_OF_BILLING_AFTER_CANCELLATION_ACCEPTED";

    /// <summary>Buyer submitted proof that this was paid by another payment method.</summary>
    public const string ProofOfDuplicateDeniedOrInsufficient = "PROOF_OF_DUPLICATE_DENIED_OR_INSUFFICIENT";

    /// <summary>Bank or Credit does not match withdrawal amount on PayPal.</summary>
    public const string ProofOfIncorrectTransactionAmountAccepted = "PROOF_OF_INCORRECT_TRANSACTION_AMOUNT_ACCEPTED";

    /// <summary>Buyer did not provide sufficient proof of paying by other means.</summary>
    public const string ProofOfPaidByOtherMeansNotSubmitted = "PROOF_OF_PAID_BY_OTHER_MEANS_NOT_SUBMITTED";

    /// <summary>Buyer did not provide sufficient proof of tracking for returns.</summary>
    public const string ProofOfTrackingNotSubmitted = "PROOF_OF_TRACKING_NOT_SUBMITTED";

    /// <summary>This case is covered under Seller protection program.</summary>
    public const string ProtectedByPaypal = "PROTECTED_BY_PAYPAL";

    /// <summary>Paypal covered the cost of the case as decided by policy.</summary>
    public const string RepresentedByPaypal = "REPRESENTED_BY_PAYPAL";

    /// <summary>Seller received multiple payments for the same purchase.</summary>
    public const string SellerAcceptedMultiplePayments = "SELLER_ACCEPTED_MULTIPLE_PAYMENTS";

    /// <summary>Seller chose to issue a refund without requiring item to be returned.</summary>
    public const string SellerAgreedRefundWithoutReturn = "SELLER_AGREED_REFUND_WITHOUT_RETURN";

    /// <summary>Seller agreed to refund the buyer.</summary>
    public const string SellerAgreedToIssueCredit = "SELLER_AGREED_TO_ISSUE_CREDIT";

    /// <summary>Seller has earlier issued a credit to the buyer for the same transaction.</summary>
    public const string SellerIssuedCreditToBuyer = "SELLER_ISSUED_CREDIT_TO_BUYER";

    /// <summary>Seller has issued a refund.</summary>
    public const string SellerIssuedRefund = "SELLER_ISSUED_REFUND";

    /// <summary>Seller could not be reached to resolve case.</summary>
    public const string SellerNotReachable = "SELLER_NOT_REACHABLE";

    /// <summary>Seller received the payment twice or received payment for a replacement item.</summary>
    public const string SellerReceivedPaymentTwiceOrForReplacement = "SELLER_RECEIVED_PAYMENT_TWICE_OR_FOR_REPLACEMENT";

    /// <summary>Seller declined to issue a refund.</summary>
    public const string SellerRefusedRefund = "SELLER_REFUSED_REFUND";

    /// <summary>Seller declined to accept return of the item.</summary>
    public const string SellerRefusedReturn = "SELLER_REFUSED_RETURN";

    /// <summary>Surcharge was assessed to the buyer.</summary>
    public const string SellerSurchargedBuyer = "SELLER_SURCHARGED_BUYER";

    /// <summary>Service was not completed by seller as per description in the agreement.</summary>
    public const string ServiceNotCompletedAsAgreed = "SERVICE_NOT_COMPLETED_AS_AGREED";

    /// <summary>Shipping company refused to ship the item.</summary>
    public const string ShippingCompanyWontShip = "SHIPPING_COMPANY_WONT_SHIP";

    /// <summary>For an item which was significantly not as described, seller cannot appeal with tracking information.</summary>
    public const string TrackingProofNotEnough = "TRACKING_PROOF_NOT_ENOUGH";

    /// <summary>Card holder authorized the use of card for the transaction.</summary>
    public const string TransactionAuthorizedByCardholder = "TRANSACTION_AUTHORIZED_BY_CARDHOLDER";

    /// <summary>Transaction was cancelled after the authorization date.</summary>
    public const string TransactionCancelledAfterAuthorizationDate = "TRANSACTION_CANCELLED_AFTER_AUTHORIZATION_DATE";

    /// <summary>Transaction was cancelled before the shipment or service date.</summary>
    public const string TransactionCancelledBeforeShipmentServiceDate = "TRANSACTION_CANCELLED_BEFORE_SHIPMENT_SERVICE_DATE";

    /// <summary>Transaction similar to recent spending patterns of buyer.</summary>
    public const string TransactionMatchesBuyerSpendingPattern = "TRANSACTION_MATCHES_BUYER_SPENDING_PATTERN";

    /// <summary>Transaction processed correctly.</summary>
    public const string TransactionProcessedCorrectly = "TRANSACTION_PROCESSED_CORRECTLY";

    /// <summary>Payout to the buyer decided based on their profile and policy.</summary>
    public const string TrustedBuyerPayout = "TRUSTED_BUYER_PAYOUT";

    /// <summary>Shipping label provided was unused.</summary>
    public const string UnusedShippingLabel = "UNUSED_SHIPPING_LABEL";

    /// <summary>Seller provided valid proof of delivery.</summary>
    public const string ValidProofOfDelivery = "VALID_PROOF_OF_DELIVERY";

    /// <summary>Seller provided valid proof of delivery with signature confirmation.</summary>
    public const string ValidProofOfDeliveryWithSignature = "VALID_PROOF_OF_DELIVERY_WITH_SIGNATURE";

    /// <summary>Seller provided valid proof of refund.</summary>
    public const string ValidProofOfRefund = "VALID_PROOF_OF_REFUND";

    /// <summary>Valid proof was provided by buyer that supports the claim.</summary>
    public const string ValidProofSupportingClaim = "VALID_PROOF_SUPPORTING_CLAIM";

    /// <summary>Buyer provided valid proof of return delivery.</summary>
    public const string ValidReturnDeliveryProof = "VALID_RETURN_DELIVERY_PROOF";

    /// <summary>Buyer provided valid proof of return delivery with signature confirmation.</summary>
    public const string ValidReturnDeliveryProofWithSignature = "VALID_RETURN_DELIVERY_PROOF_WITH_SIGNATURE";

    /// <summary>Seller provided valid proof of shipment.</summary>
    public const string ValidShipmentProof = "VALID_SHIPMENT_PROOF";

    /// <summary>The value of item or usability was affected significantly.</summary>
    public const string ValueAffectedSignificantly = "VALUE_AFFECTED_SIGNIFICANTLY";

    /// <summary>The case is decided based on Protection Policy.</summary>
    public const string ProtectionPolicyApplies = "PROTECTION_POLICY_APPLIES";

    /// <summary>The reason as to why the buyer is filing dispute after given specified days.</summary>
    public const string SnadDelayedFiling = "SNAD_DELAYED_FILING";

    /// <summary>Funds were not transferred to the correct recipient.</summary>
    public const string FundsTransferredToIncorrectRecipient = "FUNDS_TRANSFERRED_TO_INCORRECT_RECIPIENT";

    /// <summary>Seller provided invalid proof of shipment, delivery shows the item was in transit beyond the allowed timeframe.</summary>
    public const string InTransitBeyondTimeframeInvalidProofOfShipmentOrDelivery = "IN_TRANSIT_BEYOND_TIMEFRAME_INVALID_PROOF_OF_SHIPMENT_OR_DELIVERY";

    /// <summary>Seller provided invalid evidence, categorized as <c>OTHER</c>.</summary>
    public const string InvalidEvidence = "INVALID_EVIDENCE";

    /// <summary>Seller provided invalid proof of shipment, delivery shows the item was delivered to an unspecified location.</summary>
    public const string InvalidProofDeliveredToUnspecifiedLocation = "INVALID_PROOF_DELIVERED_TO_UNSPECIFIED_LOCATION";

    /// <summary>Seller provided invalid proof of shipment, delivery shows the item was delivered to an incorrect address.</summary>
    public const string InvalidProofDeliveredToIncorrectAddress = "INVALID_PROOF_DELIVERED_TO_INCORRECT_ADDRESS";

    /// <summary>Seller provided invalid proof of shipment. The shipment could not be tracked with the information provided.</summary>
    public const string InvalidProofUnableToTrack = "INVALID_PROOF_UNABLE_TO_TRACK";

    /// <summary>Seller provided invalid proof of shipment since it lacks the correct shipping address.</summary>
    public const string ShippingAddressNotPresentInProofOfShipmentOrDelivery = "SHIPPING_ADDRESS_NOT_PRESENT_IN_PROOF_OF_SHIPMENT_OR_DELIVERY";

    /// <summary>Seller provided invalid proof of shipment which shows the item was returned back to the sender.</summary>
    public const string InvalidProofItemReturnedToSender = "INVALID_PROOF_ITEM_RETURNED_TO_SENDER";

    /// <summary>Proof of delivery provided by the seller is invalid since it is missing the required signature.</summary>
    public const string DeliveredWithoutRequiredSignatureInProofOfDelivery = "DELIVERED_WITHOUT_REQUIRED_SIGNATURE_IN_PROOF_OF_DELIVERY";

    /// <summary>Proof of delivery provided by the seller is invalid since since no shipment tracking is provided.</summary>
    public const string NoShipmentTrackingProvidedInProofOfDelivery = "NO_SHIPMENT_TRACKING_PROVIDED_IN_PROOF_OF_DELIVERY";

    /// <summary>Seller provided invalid proof of shipment or delivery.</summary>
    public const string OtherIssueWithProofOfShipmentOrDelivery = "OTHER_ISSUE_WITH_PROOF_OF_SHIPMENT_OR_DELIVERY";

    /// <summary>Seller did not provide any sufficient evidence.</summary>
    public const string InsufficientEvidenceProvided = "INSUFFICIENT_EVIDENCE_PROVIDED";

    /// <summary>Evidence provided by the seller is invalid since it could not be linked to the transaction.</summary>
    public const string EvidenceCannotBeLinkedToTransaction = "EVIDENCE_CANNOT_BE_LINKED_TO_TRANSACTION";

    /// <summary>Evidence provided by the seller does not demonstrate fulfillment or customer benefit.</summary>
    public const string EvidenceDoesNotShowFulfillmentOrCustomerBenefit = "EVIDENCE_DOES_NOT_SHOW_FULFILLMENT_OR_CUSTOMER_BENEFIT";

    /// <summary>Order was shipped two days after the dispute was filed, making the evidence invalid.</summary>
    public const string SellerShippedOrFulfilledBeyondAllowedPeriod = "SELLER_SHIPPED_OR_FULFILLED_BEYOND_ALLOWED_PERIOD";

    /// <summary>Item does not meet the requirements for seller protection.</summary>
    public const string ItemIneligibleForSellerProtection = "ITEM_INELIGIBLE_FOR_SELLER_PROTECTION";

    /// <summary>The evidence provided by the seller does not show that the service was completed as per the service agreement.</summary>
    public const string EvidenceDoesNotShowServiceCompleted = "EVIDENCE_DOES_NOT_SHOW_SERVICE_COMPLETED";

    /// <summary>Buyer provided evidence that the item was shipped back for return.</summary>
    public const string ValidReturnShipmentProof = "VALID_RETURN_SHIPMENT_PROOF";

    /// <summary>The item sent to the buyer was an empty box.</summary>
    public const string ItemEmptyBox = "ITEM_EMPTY_BOX";

    /// <summary>The item sent to the buyer was unusable.</summary>
    public const string ItemUnusable = "ITEM_UNUSABLE";

    /// <summary>The item sent to the buyer was missing in quality or quantity.</summary>
    public const string ItemMissingQuantityOrQuality = "ITEM_MISSING_QUANTITY_OR_QUALITY";

    /// <summary>The refund amount promised does not match the actual refunded amount.</summary>
    public const string RefundAmountMismatch = "REFUND_AMOUNT_MISMATCH";

    /// <summary>Multiple payments were processed for the same transaction.</summary>
    public const string DuplicatePayment = "DUPLICATE_PAYMENT";

    /// <summary>The evidence indicates seller promised refund to the buyer but did not issue it.</summary>
    public const string SellerPromisedRefundNotIssued = "SELLER_PROMISED_REFUND_NOT_ISSUED";

    /// <summary>The evidence indicates customer was charged an incorrect amount.</summary>
    public const string CustomerChargedIncorrectAmount = "CUSTOMER_CHARGED_INCORRECT_AMOUNT";

    /// <summary>The evidence indicates that the customer was charged multiple times for the same order through different payment methods.</summary>
    public const string DuplicatePaymentByOtherMeans = "DUPLICATE_PAYMENT_BY_OTHER_MEANS";

    /// <summary>Seller did not provide enough evidence. Since the account is in good standing, it will not be debited for the disputed amount this time. The seller has been advised to review the previous adjudication under adjudications returned as part of the dispute details API response for a detailed explanation of why the evidence did not meet requirements.</summary>
    public const string GoodwillPayout = "GOODWILL_PAYOUT";
}
