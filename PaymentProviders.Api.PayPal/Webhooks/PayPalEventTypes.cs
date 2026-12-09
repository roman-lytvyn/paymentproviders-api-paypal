namespace PaymentProviders.Api.PayPal;

/// <summary>Webhook event types PayPal sends, for <c>event_type</c> and webhook subscriptions.</summary>
public static class PayPalEventTypes
{
	/// <summary><c>CUSTOMER.ACCOUNT-ENTITIES.CAPABILITY-UPDATED</c>.</summary>
	public const string CustomerAccountEntitiesCapabilityUpdated = "CUSTOMER.ACCOUNT-ENTITIES.CAPABILITY-UPDATED";
	/// <summary><c>CUSTOMER.ACCOUNT-ENTITIES.REQUIREMENTS-UPDATED</c>.</summary>
	public const string CustomerAccountEntitiesRequirementsUpdated = "CUSTOMER.ACCOUNT-ENTITIES.REQUIREMENTS-UPDATED";
	/// <summary><c>CUSTOMER.ACCOUNT-ENTITIES.STAKEHOLDERS.CREATED</c>.</summary>
	public const string CustomerAccountEntitiesStakeholdersCreated = "CUSTOMER.ACCOUNT-ENTITIES.STAKEHOLDERS.CREATED";
	/// <summary><c>CUSTOMER.ACCOUNT-ENTITIES.STAKEHOLDERS.REMOVED</c>.</summary>
	public const string CustomerAccountEntitiesStakeholdersRemoved = "CUSTOMER.ACCOUNT-ENTITIES.STAKEHOLDERS.REMOVED";
	/// <summary><c>CUSTOMER.ACCOUNT-ENTITIES.STAKEHOLDERS.UPDATED</c>.</summary>
	public const string CustomerAccountEntitiesStakeholdersUpdated = "CUSTOMER.ACCOUNT-ENTITIES.STAKEHOLDERS.UPDATED";
	/// <summary><c>CUSTOMER.DISPUTE.CREATED</c>.</summary>
	public const string CustomerDisputeCreated = "CUSTOMER.DISPUTE.CREATED";
	/// <summary><c>CUSTOMER.DISPUTE.RESOLVED</c>.</summary>
	public const string CustomerDisputeResolved = "CUSTOMER.DISPUTE.RESOLVED";
	/// <summary><c>CUSTOMER.DISPUTE.UPDATED</c>.</summary>
	public const string CustomerDisputeUpdated = "CUSTOMER.DISPUTE.UPDATED";
	/// <summary><c>CUSTOMER.FUNDS-RESERVE.RELEASED</c>.</summary>
	public const string CustomerFundsReserveReleased = "CUSTOMER.FUNDS-RESERVE.RELEASED";
	/// <summary><c>BILLING.PLAN.ACTIVATED</c>.</summary>
	public const string BillingPlanActivated = "BILLING.PLAN.ACTIVATED";
	/// <summary><c>BILLING.PLAN.CREATED</c>.</summary>
	public const string BillingPlanCreated = "BILLING.PLAN.CREATED";
	/// <summary><c>BILLING.PLAN.DEACTIVATED</c>.</summary>
	public const string BillingPlanDeactivated = "BILLING.PLAN.DEACTIVATED";
	/// <summary><c>BILLING.PLAN.PRICING-CHANGE.ACTIVATED</c>.</summary>
	public const string BillingPlanPricingChangeActivated = "BILLING.PLAN.PRICING-CHANGE.ACTIVATED";
	/// <summary><c>BILLING.PLAN.PRICING-CHANGE.INPROGRESS</c>.</summary>
	public const string BillingPlanPricingChangeInprogress = "BILLING.PLAN.PRICING-CHANGE.INPROGRESS";
	/// <summary><c>BILLING.PLAN.UPDATED</c>.</summary>
	public const string BillingPlanUpdated = "BILLING.PLAN.UPDATED";
	/// <summary><c>BILLING.SMART-DUNNING.RETRY-NOW</c>.</summary>
	public const string BillingSmartDunningRetryNow = "BILLING.SMART-DUNNING.RETRY-NOW";
	/// <summary><c>BILLING.SUBSCRIPTION.ACTIVATED</c>.</summary>
	public const string BillingSubscriptionActivated = "BILLING.SUBSCRIPTION.ACTIVATED";
	/// <summary><c>BILLING.SUBSCRIPTION.CANCELLED</c>.</summary>
	public const string BillingSubscriptionCancelled = "BILLING.SUBSCRIPTION.CANCELLED";
	/// <summary><c>BILLING.SUBSCRIPTION.CREATED</c>.</summary>
	public const string BillingSubscriptionCreated = "BILLING.SUBSCRIPTION.CREATED";
	/// <summary><c>BILLING.SUBSCRIPTION.EXPIRED</c>.</summary>
	public const string BillingSubscriptionExpired = "BILLING.SUBSCRIPTION.EXPIRED";
	/// <summary><c>BILLING.SUBSCRIPTION.PAYMENT.FAILED</c>.</summary>
	public const string BillingSubscriptionPaymentFailed = "BILLING.SUBSCRIPTION.PAYMENT.FAILED";
	/// <summary><c>BILLING.SUBSCRIPTION.RE-ACTIVATED</c>.</summary>
	public const string BillingSubscriptionReActivated = "BILLING.SUBSCRIPTION.RE-ACTIVATED";
	/// <summary><c>BILLING.SUBSCRIPTION.RENEWED</c>.</summary>
	public const string BillingSubscriptionRenewed = "BILLING.SUBSCRIPTION.RENEWED";
	/// <summary><c>BILLING.SUBSCRIPTION.SUSPENDED</c>.</summary>
	public const string BillingSubscriptionSuspended = "BILLING.SUBSCRIPTION.SUSPENDED";
	/// <summary><c>BILLING.SUBSCRIPTION.UPDATED</c>.</summary>
	public const string BillingSubscriptionUpdated = "BILLING.SUBSCRIPTION.UPDATED";
	/// <summary><c>CATALOG.PRODUCT.CREATED</c>.</summary>
	public const string CatalogProductCreated = "CATALOG.PRODUCT.CREATED";
	/// <summary><c>CATALOG.PRODUCT.UPDATED</c>.</summary>
	public const string CatalogProductUpdated = "CATALOG.PRODUCT.UPDATED";
	/// <summary><c>CHECKOUT.CHECKOUT.BUYER-APPROVED</c>.</summary>
	public const string CheckoutCheckoutBuyerApproved = "CHECKOUT.CHECKOUT.BUYER-APPROVED";
	/// <summary><c>CHECKOUT.ORDER.APPROVED</c>.</summary>
	public const string CheckoutOrderApproved = "CHECKOUT.ORDER.APPROVED";
	/// <summary><c>CHECKOUT.ORDER.COMPLETED</c>.</summary>
	public const string CheckoutOrderCompleted = "CHECKOUT.ORDER.COMPLETED";
	/// <summary><c>CHECKOUT.ORDER.DECLINED</c>.</summary>
	public const string CheckoutOrderDeclined = "CHECKOUT.ORDER.DECLINED";
	/// <summary><c>CHECKOUT.ORDER.SAVED</c>.</summary>
	public const string CheckoutOrderSaved = "CHECKOUT.ORDER.SAVED";
	/// <summary><c>CHECKOUT.ORDER.VOIDED</c>.</summary>
	public const string CheckoutOrderVoided = "CHECKOUT.ORDER.VOIDED";
	/// <summary><c>CHECKOUT.PAYMENT-RESOURCE.CREATED</c>.</summary>
	public const string CheckoutPaymentResourceCreated = "CHECKOUT.PAYMENT-RESOURCE.CREATED";
	/// <summary><c>CHECKOUT.PAYMENT-RESOURCE.DELETED</c>.</summary>
	public const string CheckoutPaymentResourceDeleted = "CHECKOUT.PAYMENT-RESOURCE.DELETED";
	/// <summary><c>CHECKOUT.PAYMENT-RESOURCE.PAYMENT-COMPLETED</c>.</summary>
	public const string CheckoutPaymentResourcePaymentCompleted = "CHECKOUT.PAYMENT-RESOURCE.PAYMENT-COMPLETED";
	/// <summary><c>CHECKOUT.PAYMENT-RESOURCE.PAYMENT-ON-HOLD</c>.</summary>
	public const string CheckoutPaymentResourcePaymentOnHold = "CHECKOUT.PAYMENT-RESOURCE.PAYMENT-ON-HOLD";
	/// <summary><c>USAGE-BILLING.SUBSCRIPTION.TRAIL.ENDED</c>.</summary>
	public const string UsageBillingSubscriptionTrailEnded = "USAGE-BILLING.SUBSCRIPTION.TRAIL.ENDED";
	/// <summary><c>USAGE-BILLING.SUBSCRIPTION.UPDATED</c>.</summary>
	public const string UsageBillingSubscriptionUpdated = "USAGE-BILLING.SUBSCRIPTION.UPDATED";
	/// <summary><c>CUSTOMER.MERCHANT-INTEGRATION.CAPABILITY-UPDATED</c>.</summary>
	public const string CustomerMerchantIntegrationCapabilityUpdated = "CUSTOMER.MERCHANT-INTEGRATION.CAPABILITY-UPDATED";
	/// <summary><c>CUSTOMER.MERCHANT-INTEGRATION.PRODUCT-SUBSCRIPTION-UPDATED</c>.</summary>
	public const string CustomerMerchantIntegrationProductSubscriptionUpdated = "CUSTOMER.MERCHANT-INTEGRATION.PRODUCT-SUBSCRIPTION-UPDATED";
	/// <summary><c>CUSTOMER.MERCHANT-INTEGRATION.SELLER-ALREADY-INTEGRATED</c>.</summary>
	public const string CustomerMerchantIntegrationSellerAlreadyIntegrated = "CUSTOMER.MERCHANT-INTEGRATION.SELLER-ALREADY-INTEGRATED";
	/// <summary><c>CUSTOMER.MERCHANT-INTEGRATION.SELLER-CONSENT-GRANTED</c>.</summary>
	public const string CustomerMerchantIntegrationSellerConsentGranted = "CUSTOMER.MERCHANT-INTEGRATION.SELLER-CONSENT-GRANTED";
	/// <summary><c>CUSTOMER.MERCHANT-INTEGRATION.SELLER-EMAIL-CONFIRMED</c>.</summary>
	public const string CustomerMerchantIntegrationSellerEmailConfirmed = "CUSTOMER.MERCHANT-INTEGRATION.SELLER-EMAIL-CONFIRMED";
	/// <summary><c>CUSTOMER.MERCHANT-INTEGRATION.SELLER-ERROR-BAD-REQUEST</c>.</summary>
	public const string CustomerMerchantIntegrationSellerErrorBadRequest = "CUSTOMER.MERCHANT-INTEGRATION.SELLER-ERROR-BAD-REQUEST";
	/// <summary><c>CUSTOMER.MERCHANT-INTEGRATION.SELLER-ERROR-INTERNAL-SERVER-ERROR</c>.</summary>
	public const string CustomerMerchantIntegrationSellerErrorInternalServerError = "CUSTOMER.MERCHANT-INTEGRATION.SELLER-ERROR-INTERNAL-SERVER-ERROR";
	/// <summary><c>CUSTOMER.MERCHANT-INTEGRATION.SELLER-ONBOARDING-INITIATED</c>.</summary>
	public const string CustomerMerchantIntegrationSellerOnboardingInitiated = "CUSTOMER.MERCHANT-INTEGRATION.SELLER-ONBOARDING-INITIATED";
	/// <summary><c>CUSTOMER.MERCHANT-INTEGRATION.SELLER-ONBOARDING-STARTED</c>.</summary>
	public const string CustomerMerchantIntegrationSellerOnboardingStarted = "CUSTOMER.MERCHANT-INTEGRATION.SELLER-ONBOARDING-STARTED";
	/// <summary><c>CUSTOMER.MERCHANT-MIGRATION.BILLING-AGREEMENT-MIGRATION.ACCEPTED</c>.</summary>
	public const string CustomerMerchantMigrationBillingAgreementMigrationAccepted = "CUSTOMER.MERCHANT-MIGRATION.BILLING-AGREEMENT-MIGRATION.ACCEPTED";
	/// <summary><c>CHECKOUT.PAYMENT-RESOURCE.UPDATED</c>.</summary>
	public const string CheckoutPaymentResourceUpdated = "CHECKOUT.PAYMENT-RESOURCE.UPDATED";
	/// <summary><c>COLLECTION.ACTIVITY.EXECUTED</c>.</summary>
	public const string CollectionActivityExecuted = "COLLECTION.ACTIVITY.EXECUTED";
	/// <summary><c>COMMERCE.APPROVAL-TOKEN.ORDER.APPROVAL-FAILED</c>.</summary>
	public const string CommerceApprovalTokenOrderApprovalFailed = "COMMERCE.APPROVAL-TOKEN.ORDER.APPROVAL-FAILED";
	/// <summary><c>COMMERCE.APPROVAL-TOKEN.ORDER.APPROVED</c>.</summary>
	public const string CommerceApprovalTokenOrderApproved = "COMMERCE.APPROVAL-TOKEN.ORDER.APPROVED";
	/// <summary><c>COMMERCE.APPROVAL-TOKEN.ORDER.COMPLETED</c>.</summary>
	public const string CommerceApprovalTokenOrderCompleted = "COMMERCE.APPROVAL-TOKEN.ORDER.COMPLETED";
	/// <summary><c>COMMERCE.APPROVAL-TOKEN.PAYMENT-CAPTURE.COMPLETED</c>.</summary>
	public const string CommerceApprovalTokenPaymentCaptureCompleted = "COMMERCE.APPROVAL-TOKEN.PAYMENT-CAPTURE.COMPLETED";
	/// <summary><c>COMMERCE.APPROVAL-TOKEN.SHIPMENT.DELIVERED</c>.</summary>
	public const string CommerceApprovalTokenShipmentDelivered = "COMMERCE.APPROVAL-TOKEN.SHIPMENT.DELIVERED";
	/// <summary><c>COMMERCE.APPROVAL-TOKEN.SHIPMENT.SHIPPED</c>.</summary>
	public const string CommerceApprovalTokenShipmentShipped = "COMMERCE.APPROVAL-TOKEN.SHIPMENT.SHIPPED";
	/// <summary><c>COMMERCE.BILLING.SUBSCRIPTION.TERMINATED</c>.</summary>
	public const string CommerceBillingSubscriptionTerminated = "COMMERCE.BILLING.SUBSCRIPTION.TERMINATED";
	/// <summary><c>PAYMENT.INSTRUMENT.UPDATED</c>.</summary>
	public const string PaymentInstrumentUpdated = "PAYMENT.INSTRUMENT.UPDATED";
	/// <summary><c>PAYMENT.NON-REFERENCED-CREDIT.COMPLETED</c>.</summary>
	public const string PaymentNonReferencedCreditCompleted = "PAYMENT.NON-REFERENCED-CREDIT.COMPLETED";
	/// <summary><c>PAYMENT.NON-REFERENCED-CREDIT.FAILED</c>.</summary>
	public const string PaymentNonReferencedCreditFailed = "PAYMENT.NON-REFERENCED-CREDIT.FAILED";
	/// <summary><c>PAYMENT.ORDER.CANCELLED</c>.</summary>
	public const string PaymentOrderCancelled = "PAYMENT.ORDER.CANCELLED";
	/// <summary><c>PAYMENT.ORDER.CREATED</c>.</summary>
	public const string PaymentOrderCreated = "PAYMENT.ORDER.CREATED";
	/// <summary><c>PAYMENT.PAYOUTS-ITEM.BLOCKED</c>.</summary>
	public const string PaymentPayoutsItemBlocked = "PAYMENT.PAYOUTS-ITEM.BLOCKED";
	/// <summary><c>PAYMENT.PAYOUTS-ITEM.CANCELED</c>.</summary>
	public const string PaymentPayoutsItemCanceled = "PAYMENT.PAYOUTS-ITEM.CANCELED";
	/// <summary><c>PAYMENT.PAYOUTS-ITEM.FAILED</c>.</summary>
	public const string PaymentPayoutsItemFailed = "PAYMENT.PAYOUTS-ITEM.FAILED";
	/// <summary><c>PAYMENT.PAYOUTS-ITEM.HELD</c>.</summary>
	public const string PaymentPayoutsItemHeld = "PAYMENT.PAYOUTS-ITEM.HELD";
	/// <summary><c>PAYMENT.PAYOUTS-ITEM.REFUNDED</c>.</summary>
	public const string PaymentPayoutsItemRefunded = "PAYMENT.PAYOUTS-ITEM.REFUNDED";
	/// <summary><c>PAYMENT.PAYOUTS-ITEM.RETURNED</c>.</summary>
	public const string PaymentPayoutsItemReturned = "PAYMENT.PAYOUTS-ITEM.RETURNED";
	/// <summary><c>PAYMENT.PAYOUTS-ITEM.SUCCEEDED</c>.</summary>
	public const string PaymentPayoutsItemSucceeded = "PAYMENT.PAYOUTS-ITEM.SUCCEEDED";
	/// <summary><c>PAYMENT.PAYOUTS-ITEM.UNCLAIMED</c>.</summary>
	public const string PaymentPayoutsItemUnclaimed = "PAYMENT.PAYOUTS-ITEM.UNCLAIMED";
	/// <summary><c>PAYMENT.PAYOUTSBATCH.DENIED</c>.</summary>
	public const string PaymentPayoutsbatchDenied = "PAYMENT.PAYOUTSBATCH.DENIED";
	/// <summary><c>PAYMENT.PAYOUTSBATCH.PROCESSING</c>.</summary>
	public const string PaymentPayoutsbatchProcessing = "PAYMENT.PAYOUTSBATCH.PROCESSING";
	/// <summary><c>PAYMENT.PAYOUTSBATCH.SUCCESS</c>.</summary>
	public const string PaymentPayoutsbatchSuccess = "PAYMENT.PAYOUTSBATCH.SUCCESS";
	/// <summary><c>PAYMENT.REFUND.CANCELLED</c>.</summary>
	public const string PaymentRefundCancelled = "PAYMENT.REFUND.CANCELLED";
	/// <summary><c>PAYMENT.REFUND.COMPLETED</c>.</summary>
	public const string PaymentRefundCompleted = "PAYMENT.REFUND.COMPLETED";
	/// <summary><c>PAYMENT.REFUND.DENIED</c>.</summary>
	public const string PaymentRefundDenied = "PAYMENT.REFUND.DENIED";
	/// <summary><c>PAYMENT.REFUND.FAILED</c>.</summary>
	public const string PaymentRefundFailed = "PAYMENT.REFUND.FAILED";
	/// <summary><c>PAYMENT.REFUND.PENDING</c>.</summary>
	public const string PaymentRefundPending = "PAYMENT.REFUND.PENDING";
	/// <summary><c>PAYMENT.SALE.COMPLETED</c>.</summary>
	public const string PaymentSaleCompleted = "PAYMENT.SALE.COMPLETED";
	/// <summary><c>PAYMENTS.PAYMENT.CREATED</c>.</summary>
	public const string PaymentsPaymentCreated = "PAYMENTS.PAYMENT.CREATED";
	/// <summary><c>PAYMENT_NETWORKS.INSTRUMENT.LINKED-ACCOUNT-FAILED</c>.</summary>
	public const string PaymentNetworksInstrumentLinkedAccountFailed = "PAYMENT_NETWORKS.INSTRUMENT.LINKED-ACCOUNT-FAILED";
	/// <summary><c>PAYMENT_NETWORKS.INSTRUMENT.LINKED-ACCOUNT-UPDATED</c>.</summary>
	public const string PaymentNetworksInstrumentLinkedAccountUpdated = "PAYMENT_NETWORKS.INSTRUMENT.LINKED-ACCOUNT-UPDATED";
	/// <summary><c>PRICING.COMMISSION-CONFIG.CREATED</c>.</summary>
	public const string PricingCommissionConfigCreated = "PRICING.COMMISSION-CONFIG.CREATED";
	/// <summary><c>PRICING.COMMISSION-CONFIG.PROVISIONED</c>.</summary>
	public const string PricingCommissionConfigProvisioned = "PRICING.COMMISSION-CONFIG.PROVISIONED";
	/// <summary><c>PRICING.COMMISSION-CONFIG.UPDATED</c>.</summary>
	public const string PricingCommissionConfigUpdated = "PRICING.COMMISSION-CONFIG.UPDATED";
	/// <summary><c>REPORTING.REPORT.AVAILABLE</c>.</summary>
	public const string ReportingReportAvailable = "REPORTING.REPORT.AVAILABLE";
	/// <summary><c>RISK.DISPUTE.CREATED</c>.</summary>
	public const string RiskDisputeCreated = "RISK.DISPUTE.CREATED";
	/// <summary><c>TAXES.REPORTS.DELIVERED</c>.</summary>
	public const string TaxesReportsDelivered = "TAXES.REPORTS.DELIVERED";
	/// <summary><c>TAXES.REPORTS.GENERATED</c>.</summary>
	public const string TaxesReportsGenerated = "TAXES.REPORTS.GENERATED";
	/// <summary><c>USAGE-BILLING.CREDIT-NOTE.CREATED</c>.</summary>
	public const string UsageBillingCreditNoteCreated = "USAGE-BILLING.CREDIT-NOTE.CREATED";
	/// <summary><c>USAGE-BILLING.CREDIT-NOTE.REFUND.FAILED</c>.</summary>
	public const string UsageBillingCreditNoteRefundFailed = "USAGE-BILLING.CREDIT-NOTE.REFUND.FAILED";
	/// <summary><c>USAGE-BILLING.INVOICE.CREATED</c>.</summary>
	public const string UsageBillingInvoiceCreated = "USAGE-BILLING.INVOICE.CREATED";
	/// <summary><c>USAGE-BILLING.INVOICE.PAYMENT.FAILED</c>.</summary>
	public const string UsageBillingInvoicePaymentFailed = "USAGE-BILLING.INVOICE.PAYMENT.FAILED";
	/// <summary><c>USAGE-BILLING.INVOICE.PAYMENT.OVERDUE</c>.</summary>
	public const string UsageBillingInvoicePaymentOverdue = "USAGE-BILLING.INVOICE.PAYMENT.OVERDUE";
	/// <summary><c>USAGE-BILLING.INVOICE.PAYMENT.SUCCEEDED</c>.</summary>
	public const string UsageBillingInvoicePaymentSucceeded = "USAGE-BILLING.INVOICE.PAYMENT.SUCCEEDED";
	/// <summary><c>USAGE-BILLING.SUBSCRIPTION-ALERT.TRIGGERED</c>.</summary>
	public const string UsageBillingSubscriptionAlertTriggered = "USAGE-BILLING.SUBSCRIPTION-ALERT.TRIGGERED";
	/// <summary><c>VAULT.CREDIT-CARD.CREATED</c>.</summary>
	public const string VaultCreditCardCreated = "VAULT.CREDIT-CARD.CREATED";
	/// <summary><c>VAULT.CREDIT-CARD.DELETED</c>.</summary>
	public const string VaultCreditCardDeleted = "VAULT.CREDIT-CARD.DELETED";
	/// <summary><c>VAULT.CREDIT-CARD.UPDATED</c>.</summary>
	public const string VaultCreditCardUpdated = "VAULT.CREDIT-CARD.UPDATED";
	/// <summary><c>VAULT.PAYMENT-TOKEN.CREATED</c>.</summary>
	public const string VaultPaymentTokenCreated = "VAULT.PAYMENT-TOKEN.CREATED";
	/// <summary><c>VAULT.PAYMENT-TOKEN.DELETED</c>.</summary>
	public const string VaultPaymentTokenDeleted = "VAULT.PAYMENT-TOKEN.DELETED";
	/// <summary><c>VAULT.PAYMENT-TOKEN.DELETION-INITIATED</c>.</summary>
	public const string VaultPaymentTokenDeletionInitiated = "VAULT.PAYMENT-TOKEN.DELETION-INITIATED";
	/// <summary><c>VAULT.PAYMENT-TOKEN.UPDATED</c>.</summary>
	public const string VaultPaymentTokenUpdated = "VAULT.PAYMENT-TOKEN.UPDATED";
	/// <summary><c>USAGE-BILLING.WALLET-TRANSACTION.CREATED</c>.</summary>
	public const string UsageBillingWalletTransactionCreated = "USAGE-BILLING.WALLET-TRANSACTION.CREATED";
	/// <summary><c>USAGE-BILLING.WALLET-TRANSACTION.UPDATED</c>.</summary>
	public const string UsageBillingWalletTransactionUpdated = "USAGE-BILLING.WALLET-TRANSACTION.UPDATED";
	/// <summary><c>USAGE-BILLING.WALLET.CREATED</c>.</summary>
	public const string UsageBillingWalletCreated = "USAGE-BILLING.WALLET.CREATED";
	/// <summary><c>USAGE-BILLING.WALLET.NET-BALANCE-DEPLETED</c>.</summary>
	public const string UsageBillingWalletNetBalanceDepleted = "USAGE-BILLING.WALLET.NET-BALANCE-DEPLETED";
	/// <summary><c>USAGE-BILLING.WALLET.TERMINATED</c>.</summary>
	public const string UsageBillingWalletTerminated = "USAGE-BILLING.WALLET.TERMINATED";
	/// <summary><c>USAGE-BILLING.WALLET.UPDATED</c>.</summary>
	public const string UsageBillingWalletUpdated = "USAGE-BILLING.WALLET.UPDATED";
	/// <summary><c>PAYMENT-NETWORKS.ALTERNATIVE-PAYMENT.COMPLETED</c>.</summary>
	public const string PaymentNetworksAlternativePaymentCompleted = "PAYMENT-NETWORKS.ALTERNATIVE-PAYMENT.COMPLETED";
	/// <summary><c>PAYMENT-TOKENIZATION.BATCH-REQUEST.STATUS-CHANGED</c>.</summary>
	public const string PaymentTokenizationBatchRequestStatusChanged = "PAYMENT-TOKENIZATION.BATCH-REQUEST.STATUS-CHANGED";
	/// <summary><c>PAYMENT-TOKENIZATION.ENROLLMENT.CREATED</c>.</summary>
	public const string PaymentTokenizationEnrollmentCreated = "PAYMENT-TOKENIZATION.ENROLLMENT.CREATED";
	/// <summary><c>PAYMENT-TOKENIZATION.METADATA.CHANGED</c>.</summary>
	public const string PaymentTokenizationMetadataChanged = "PAYMENT-TOKENIZATION.METADATA.CHANGED";
	/// <summary><c>PAYMENT-TOKENIZATION.PAYMENT-CREDENTIAL.CREATED</c>.</summary>
	public const string PaymentTokenizationPaymentCredentialCreated = "PAYMENT-TOKENIZATION.PAYMENT-CREDENTIAL.CREATED";
	/// <summary><c>PAYMENT-TOKENIZATION.PAYMENT-CREDENTIAL.UPDATED</c>.</summary>
	public const string PaymentTokenizationPaymentCredentialUpdated = "PAYMENT-TOKENIZATION.PAYMENT-CREDENTIAL.UPDATED";
	/// <summary><c>PAYMENT-TOKENIZATION.TOKEN-REQUESTOR.UPDATED</c>.</summary>
	public const string PaymentTokenizationTokenRequestorUpdated = "PAYMENT-TOKENIZATION.TOKEN-REQUESTOR.UPDATED";
	/// <summary><c>PAYMENT-TOKENIZATION.TOKEN-STATUS.CHANGED</c>.</summary>
	public const string PaymentTokenizationTokenStatusChanged = "PAYMENT-TOKENIZATION.TOKEN-STATUS.CHANGED";
	/// <summary><c>PAYMENT-TOKENIZATION.TRANSACTION.CREATED</c>.</summary>
	public const string PaymentTokenizationTransactionCreated = "PAYMENT-TOKENIZATION.TRANSACTION.CREATED";
	/// <summary><c>PAYMENT.AUTHORIZATION.CREATED</c>.</summary>
	public const string PaymentAuthorizationCreated = "PAYMENT.AUTHORIZATION.CREATED";
	/// <summary><c>PAYMENT.AUTHORIZATION.VOIDED</c>.</summary>
	public const string PaymentAuthorizationVoided = "PAYMENT.AUTHORIZATION.VOIDED";
	/// <summary><c>PAYMENT.CAPTURE.COMPLETED</c>.</summary>
	public const string PaymentCaptureCompleted = "PAYMENT.CAPTURE.COMPLETED";
	/// <summary><c>PAYMENT.CAPTURE.DECLINED</c>.</summary>
	public const string PaymentCaptureDeclined = "PAYMENT.CAPTURE.DECLINED";
	/// <summary><c>PAYMENT.CAPTURE.DENIED</c>.</summary>
	public const string PaymentCaptureDenied = "PAYMENT.CAPTURE.DENIED";
	/// <summary><c>PAYMENT.CAPTURE.PENDING</c>.</summary>
	public const string PaymentCapturePending = "PAYMENT.CAPTURE.PENDING";
	/// <summary><c>PAYMENT.CAPTURE.REFUNDED</c>.</summary>
	public const string PaymentCaptureRefunded = "PAYMENT.CAPTURE.REFUNDED";
	/// <summary><c>PAYMENT.CAPTURE.REVERSED</c>.</summary>
	public const string PaymentCaptureReversed = "PAYMENT.CAPTURE.REVERSED";
	/// <summary><c>PAYMENT.INSTRUMENT.REPLACED</c>.</summary>
	public const string PaymentInstrumentReplaced = "PAYMENT.INSTRUMENT.REPLACED";
	/// <summary><c>CUSTOMER.MERCHANT-MIGRATION.BILLING-AGREEMENT-MIGRATION.COMPLETED</c>.</summary>
	public const string CustomerMerchantMigrationBillingAgreementMigrationCompleted = "CUSTOMER.MERCHANT-MIGRATION.BILLING-AGREEMENT-MIGRATION.COMPLETED";
	/// <summary><c>CUSTOMER.MERCHANT-MIGRATION.BILLING-AGREEMENT-MIGRATION.FAILED</c>.</summary>
	public const string CustomerMerchantMigrationBillingAgreementMigrationFailed = "CUSTOMER.MERCHANT-MIGRATION.BILLING-AGREEMENT-MIGRATION.FAILED";
	/// <summary><c>CUSTOMER.MERCHANT-MIGRATION.BILLING-AGREEMENT-MIGRATION.IN-PROGRESS</c>.</summary>
	public const string CustomerMerchantMigrationBillingAgreementMigrationInProgress = "CUSTOMER.MERCHANT-MIGRATION.BILLING-AGREEMENT-MIGRATION.IN-PROGRESS";
	/// <summary><c>CUSTOMER.NEGATIVE-BALANCE.ACTIVE</c>.</summary>
	public const string CustomerNegativeBalanceActive = "CUSTOMER.NEGATIVE-BALANCE.ACTIVE";
	/// <summary><c>CUSTOMER.NEGATIVE-BALANCE.CLEARED</c>.</summary>
	public const string CustomerNegativeBalanceCleared = "CUSTOMER.NEGATIVE-BALANCE.CLEARED";
	/// <summary><c>CUSTOMER.NEGATIVE-BALANCE.CREATED</c>.</summary>
	public const string CustomerNegativeBalanceCreated = "CUSTOMER.NEGATIVE-BALANCE.CREATED";
	/// <summary><c>CUSTOMER.NEGATIVE-BALANCE.RECOUPMENT-COMPLETED</c>.</summary>
	public const string CustomerNegativeBalanceRecoupmentCompleted = "CUSTOMER.NEGATIVE-BALANCE.RECOUPMENT-COMPLETED";
	/// <summary><c>CUSTOMER.NEGATIVE-BALANCE.REVERSE-RECOUPMENT-COMPLETED</c>.</summary>
	public const string CustomerNegativeBalanceReverseRecoupmentCompleted = "CUSTOMER.NEGATIVE-BALANCE.REVERSE-RECOUPMENT-COMPLETED";
	/// <summary><c>CUSTOMER.PARTNER-BALANCE.CHANGED</c>.</summary>
	public const string CustomerPartnerBalanceChanged = "CUSTOMER.PARTNER-BALANCE.CHANGED";
	/// <summary><c>CUSTOMER.PARTNER-FINANCIAL-ACCOUNT.DEBITED</c>.</summary>
	public const string CustomerPartnerFinancialAccountDebited = "CUSTOMER.PARTNER-FINANCIAL-ACCOUNT.DEBITED";
	/// <summary><c>CUSTOMER.PAYOUT.COMPLETED</c>.</summary>
	public const string CustomerPayoutCompleted = "CUSTOMER.PAYOUT.COMPLETED";
	/// <summary><c>CUSTOMER.PAYOUT.FAILED</c>.</summary>
	public const string CustomerPayoutFailed = "CUSTOMER.PAYOUT.FAILED";
	/// <summary><c>CUSTOMER.PAYPAL-ACCOUNT.CHANGED</c>.</summary>
	public const string CustomerPaypalAccountChanged = "CUSTOMER.PAYPAL-ACCOUNT.CHANGED";
	/// <summary><c>CUSTOMER.PROFILE.ACCOUNT-CLOSED</c>.</summary>
	public const string CustomerProfileAccountClosed = "CUSTOMER.PROFILE.ACCOUNT-CLOSED";
	/// <summary><c>CUSTOMER.USER-PROFILE.PASSWORD-CHANGED</c>.</summary>
	public const string CustomerUserProfilePasswordChanged = "CUSTOMER.USER-PROFILE.PASSWORD-CHANGED";
	/// <summary><c>CUSTOMER.VALUE-ADDED-SERVICES.CANCELED</c>.</summary>
	public const string CustomerValueAddedServicesCanceled = "CUSTOMER.VALUE-ADDED-SERVICES.CANCELED";
	/// <summary><c>CUSTOMER.VALUE-ADDED-SERVICES.ENROLLED</c>.</summary>
	public const string CustomerValueAddedServicesEnrolled = "CUSTOMER.VALUE-ADDED-SERVICES.ENROLLED";
	/// <summary><c>CUSTOMER.VALUE-ADDED-SERVICES.SUSPENDED</c>.</summary>
	public const string CustomerValueAddedServicesSuspended = "CUSTOMER.VALUE-ADDED-SERVICES.SUSPENDED";
	/// <summary><c>IDENTITY.AUTHORIZATION-CONSENT.GRANTED</c>.</summary>
	public const string IdentityAuthorizationConsentGranted = "IDENTITY.AUTHORIZATION-CONSENT.GRANTED";
	/// <summary><c>AGGREGATED.TAXES.REPORTABLE.ACCOUNTS.READY</c>.</summary>
	public const string AggregatedTaxesReportableAccountsReady = "AGGREGATED.TAXES.REPORTABLE.ACCOUNTS.READY";
	/// <summary><c>AGGREGATED.TAXES.REPORTS.CORRECTION</c>.</summary>
	public const string AggregatedTaxesReportsCorrection = "AGGREGATED.TAXES.REPORTS.CORRECTION";
	/// <summary><c>AGGREGATED.TAXES.REPORTS.FILED</c>.</summary>
	public const string AggregatedTaxesReportsFiled = "AGGREGATED.TAXES.REPORTS.FILED";
	/// <summary><c>AGGREGATED.TAXES.REPORTS.GENERATED</c>.</summary>
	public const string AggregatedTaxesReportsGenerated = "AGGREGATED.TAXES.REPORTS.GENERATED";
	/// <summary><c>AGGREGATED.TAXES.TIN.VERIFICATION.RESULTS</c>.</summary>
	public const string AggregatedTaxesTinVerificationResults = "AGGREGATED.TAXES.TIN.VERIFICATION.RESULTS";
	/// <summary><c>CUSTOMER.FUNDS-RESERVE.WITHHELD</c>.</summary>
	public const string CustomerFundsReserveWithheld = "CUSTOMER.FUNDS-RESERVE.WITHHELD";
	/// <summary><c>CUSTOMER.GRANTOR-PERMISSION.CHANGED</c>.</summary>
	public const string CustomerGrantorPermissionChanged = "CUSTOMER.GRANTOR-PERMISSION.CHANGED";
	/// <summary><c>CUSTOMER.MANAGED-ACCOUNT.ACCOUNT-CREATED</c>.</summary>
	public const string CustomerManagedAccountAccountCreated = "CUSTOMER.MANAGED-ACCOUNT.ACCOUNT-CREATED";
	/// <summary><c>CUSTOMER.MANAGED-ACCOUNT.ACCOUNT-LIMIT-APPROACHED</c>.</summary>
	public const string CustomerManagedAccountAccountLimitApproached = "CUSTOMER.MANAGED-ACCOUNT.ACCOUNT-LIMIT-APPROACHED";
	/// <summary><c>CUSTOMER.MANAGED-ACCOUNT.ACCOUNT-PROACTIVE-NOTIFICATION</c>.</summary>
	public const string CustomerManagedAccountAccountProactiveNotification = "CUSTOMER.MANAGED-ACCOUNT.ACCOUNT-PROACTIVE-NOTIFICATION";
	/// <summary><c>CUSTOMER.MANAGED-ACCOUNT.ACCOUNT-STATUS-CHANGED</c>.</summary>
	public const string CustomerManagedAccountAccountStatusChanged = "CUSTOMER.MANAGED-ACCOUNT.ACCOUNT-STATUS-CHANGED";
	/// <summary><c>CUSTOMER.MANAGED-ACCOUNT.ACCOUNT-UPDATED</c>.</summary>
	public const string CustomerManagedAccountAccountUpdated = "CUSTOMER.MANAGED-ACCOUNT.ACCOUNT-UPDATED";
	/// <summary><c>CUSTOMER.MANAGED-ACCOUNT.CONFIGURATIONS-UPDATED</c>.</summary>
	public const string CustomerManagedAccountConfigurationsUpdated = "CUSTOMER.MANAGED-ACCOUNT.CONFIGURATIONS-UPDATED";
	/// <summary><c>CUSTOMER.MANAGED-ACCOUNT.CREATED</c>.</summary>
	public const string CustomerManagedAccountCreated = "CUSTOMER.MANAGED-ACCOUNT.CREATED";
	/// <summary><c>CUSTOMER.MANAGED-ACCOUNT.RISK-ASSESSED</c>.</summary>
	public const string CustomerManagedAccountRiskAssessed = "CUSTOMER.MANAGED-ACCOUNT.RISK-ASSESSED";
	/// <summary><c>CUSTOMER.MANAGED-ACCOUNT.UPDATED</c>.</summary>
	public const string CustomerManagedAccountUpdated = "CUSTOMER.MANAGED-ACCOUNT.UPDATED";
	/// <summary><c>CUSTOMER.MERCHANT-BALANCE.CHANGED</c>.</summary>
	public const string CustomerMerchantBalanceChanged = "CUSTOMER.MERCHANT-BALANCE.CHANGED";
	/// <summary><c>IDENTITY.AUTHORIZATION-CONSENT.REVOKED</c>.</summary>
	public const string IdentityAuthorizationConsentRevoked = "IDENTITY.AUTHORIZATION-CONSENT.REVOKED";
	/// <summary><c>INVOICING.INVOICE.AUTOMATIC-REMINDER-SENT</c>.</summary>
	public const string InvoicingInvoiceAutomaticReminderSent = "INVOICING.INVOICE.AUTOMATIC-REMINDER-SENT";
	/// <summary><c>INVOICING.INVOICE.CANCELLED</c>.</summary>
	public const string InvoicingInvoiceCancelled = "INVOICING.INVOICE.CANCELLED";
	/// <summary><c>INVOICING.INVOICE.CREATED</c>.</summary>
	public const string InvoicingInvoiceCreated = "INVOICING.INVOICE.CREATED";
	/// <summary><c>INVOICING.INVOICE.PAID</c>.</summary>
	public const string InvoicingInvoicePaid = "INVOICING.INVOICE.PAID";
	/// <summary><c>INVOICING.INVOICE.REFUNDED</c>.</summary>
	public const string InvoicingInvoiceRefunded = "INVOICING.INVOICE.REFUNDED";
	/// <summary><c>INVOICING.INVOICE.SCHEDULED</c>.</summary>
	public const string InvoicingInvoiceScheduled = "INVOICING.INVOICE.SCHEDULED";
	/// <summary><c>INVOICING.INVOICE.SENT</c>.</summary>
	public const string InvoicingInvoiceSent = "INVOICING.INVOICE.SENT";
	/// <summary><c>INVOICING.INVOICE.UNPAID</c>.</summary>
	public const string InvoicingInvoiceUnpaid = "INVOICING.INVOICE.UNPAID";
	/// <summary><c>INVOICING.INVOICE.UPDATED</c>.</summary>
	public const string InvoicingInvoiceUpdated = "INVOICING.INVOICE.UPDATED";
	/// <summary><c>INVOICING.RECURRING-INVOICES.EXPIRED</c>.</summary>
	public const string InvoicingRecurringInvoicesExpired = "INVOICING.RECURRING-INVOICES.EXPIRED";
	/// <summary><c>LOYALTY.REWARDS-PAYOUT.COMPLETED</c>.</summary>
	public const string LoyaltyRewardsPayoutCompleted = "LOYALTY.REWARDS-PAYOUT.COMPLETED";
	/// <summary><c>MERCHANT.ONBOARDING.COMPLETED</c>.</summary>
	public const string MerchantOnboardingCompleted = "MERCHANT.ONBOARDING.COMPLETED";
	/// <summary><c>MERCHANT.PARTNER-CONSENT.REVOKED</c>.</summary>
	public const string MerchantPartnerConsentRevoked = "MERCHANT.PARTNER-CONSENT.REVOKED";
	/// <summary><c>PAYMENT.SALE.DENIED</c>.</summary>
	public const string PaymentSaleDenied = "PAYMENT.SALE.DENIED";
	/// <summary><c>PAYMENT.SALE.PENDING</c>.</summary>
	public const string PaymentSalePending = "PAYMENT.SALE.PENDING";
	/// <summary><c>PAYMENT.SALE.REFUNDED</c>.</summary>
	public const string PaymentSaleRefunded = "PAYMENT.SALE.REFUNDED";
	/// <summary><c>PAYMENT.SALE.REVERSED</c>.</summary>
	public const string PaymentSaleReversed = "PAYMENT.SALE.REVERSED";
	/// <summary><c>PAYMENT.VERIFICATION.FAILED</c>.</summary>
	public const string PaymentVerificationFailed = "PAYMENT.VERIFICATION.FAILED";
	/// <summary><c>PAYMENT.VERIFICATION.VERIFIED</c>.</summary>
	public const string PaymentVerificationVerified = "PAYMENT.VERIFICATION.VERIFIED";
	/// <summary><c>PAYMENTS.CUSTOMER-PAYOUTS.CANCELED</c>.</summary>
	public const string PaymentsCustomerPayoutsCanceled = "PAYMENTS.CUSTOMER-PAYOUTS.CANCELED";
	/// <summary><c>PAYMENTS.CUSTOMER-PAYOUTS.COMPLETED</c>.</summary>
	public const string PaymentsCustomerPayoutsCompleted = "PAYMENTS.CUSTOMER-PAYOUTS.COMPLETED";
	/// <summary><c>PAYMENTS.CUSTOMER-PAYOUTS.CREATED</c>.</summary>
	public const string PaymentsCustomerPayoutsCreated = "PAYMENTS.CUSTOMER-PAYOUTS.CREATED";
	/// <summary><c>PAYMENTS.CUSTOMER-PAYOUTS.FAILED</c>.</summary>
	public const string PaymentsCustomerPayoutsFailed = "PAYMENTS.CUSTOMER-PAYOUTS.FAILED";
	/// <summary><c>PAYMENTS.CUSTOMER-PAYOUTS.PENDING</c>.</summary>
	public const string PaymentsCustomerPayoutsPending = "PAYMENTS.CUSTOMER-PAYOUTS.PENDING";
	/// <summary><c>PAYMENTS.CUSTOMER-PAYOUTS.REVERSED</c>.</summary>
	public const string PaymentsCustomerPayoutsReversed = "PAYMENTS.CUSTOMER-PAYOUTS.REVERSED";
	/// <summary><c>COMPLIANCE.PROCESS.AGENT-ACTION-INITIATED</c>.</summary>
	public const string ComplianceProcessAgentActionInitiated = "COMPLIANCE.PROCESS.AGENT-ACTION-INITIATED";
	/// <summary><c>COMPLIANCE.PROCESS.COMPLETED</c>.</summary>
	public const string ComplianceProcessCompleted = "COMPLIANCE.PROCESS.COMPLETED";
	/// <summary><c>COMPLIANCE.PROCESS.END-USER-ACTION-REQUIRED</c>.</summary>
	public const string ComplianceProcessEndUserActionRequired = "COMPLIANCE.PROCESS.END-USER-ACTION-REQUIRED";
	/// <summary><c>COMPLIANCE.PROCESS.EXEMPTED</c>.</summary>
	public const string ComplianceProcessExempted = "COMPLIANCE.PROCESS.EXEMPTED";
	/// <summary><c>COMPLIANCE.PROCESS.FAILED</c>.</summary>
	public const string ComplianceProcessFailed = "COMPLIANCE.PROCESS.FAILED";
	/// <summary><c>COMPLIANCE.PROCESS.NOT-APPLIED</c>.</summary>
	public const string ComplianceProcessNotApplied = "COMPLIANCE.PROCESS.NOT-APPLIED";
	/// <summary><c>COMPLIANCE.PROCESS.SYSTEM-ACTION-INITIATED</c>.</summary>
	public const string ComplianceProcessSystemActionInitiated = "COMPLIANCE.PROCESS.SYSTEM-ACTION-INITIATED";
	/// <summary><c>CUSTOMER-SUPPORT.CHARGEBACK.DECISION-RESPONDED</c>.</summary>
	public const string CustomerSupportChargebackDecisionResponded = "CUSTOMER-SUPPORT.CHARGEBACK.DECISION-RESPONDED";
	/// <summary><c>CUSTOMER.ACCOUNT-ENTITIES.ACCOUNT-CREATED</c>.</summary>
	public const string CustomerAccountEntitiesAccountCreated = "CUSTOMER.ACCOUNT-ENTITIES.ACCOUNT-CREATED";
	/// <summary><c>CUSTOMER.ACCOUNT-ENTITIES.ACCOUNT-LIMITS</c>.</summary>
	public const string CustomerAccountEntitiesAccountLimits = "CUSTOMER.ACCOUNT-ENTITIES.ACCOUNT-LIMITS";
	/// <summary><c>CUSTOMER.ACCOUNT-ENTITIES.ACCOUNT-SETTINGS-UPDATED</c>.</summary>
	public const string CustomerAccountEntitiesAccountSettingsUpdated = "CUSTOMER.ACCOUNT-ENTITIES.ACCOUNT-SETTINGS-UPDATED";
	/// <summary><c>CUSTOMER.ACCOUNT-ENTITIES.ACCOUNT-UPDATED</c>.</summary>
	public const string CustomerAccountEntitiesAccountUpdated = "CUSTOMER.ACCOUNT-ENTITIES.ACCOUNT-UPDATED";
	/// <summary><c>CUSTOMER.ACCOUNT-ENTITIES.BANK-ACCOUNTS.CREATED</c>.</summary>
	public const string CustomerAccountEntitiesBankAccountsCreated = "CUSTOMER.ACCOUNT-ENTITIES.BANK-ACCOUNTS.CREATED";
	/// <summary><c>CUSTOMER.ACCOUNT-ENTITIES.BANK-ACCOUNTS.REMOVED</c>.</summary>
	public const string CustomerAccountEntitiesBankAccountsRemoved = "CUSTOMER.ACCOUNT-ENTITIES.BANK-ACCOUNTS.REMOVED";
	/// <summary><c>CUSTOMER.ACCOUNT-ENTITIES.BANK-ACCOUNTS.UPDATED</c>.</summary>
	public const string CustomerAccountEntitiesBankAccountsUpdated = "CUSTOMER.ACCOUNT-ENTITIES.BANK-ACCOUNTS.UPDATED";
}
