namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Processor response code for the non-PayPal payment processor errors.</summary>
public static class ProcessorResponseResponseCode
{
    /// <summary>APPROVED.</summary>
    public const string _0000 = "0000";

    /// <summary>CVV2_FAILURE_POSSIBLE_RETRY_WITH_CVV.</summary>
    public const string _00n7 = "00N7";

    /// <summary>REFERRAL.</summary>
    public const string _0100 = "0100";

    /// <summary>ACCOUNT_NOT_FOUND.</summary>
    public const string _0390 = "0390";

    /// <summary>DO_NOT_HONOR.</summary>
    public const string _0500 = "0500";

    /// <summary>UNAUTHORIZED_TRANSACTION.</summary>
    public const string _0580 = "0580";

    /// <summary>BAD_RESPONSE_REVERSAL_REQUIRED.</summary>
    public const string _0800 = "0800";

    /// <summary>CRYPTOGRAPHIC_FAILURE.</summary>
    public const string _0880 = "0880";

    /// <summary>UNACCEPTABLE_PIN.</summary>
    public const string _0890 = "0890";

    /// <summary>SYSTEM_MALFUNCTION.</summary>
    public const string _0960 = "0960";

    /// <summary>CANCELLED_PAYMENT.</summary>
    public const string _0r00 = "0R00";

    /// <summary>PARTIAL_AUTHORIZATION.</summary>
    public const string _1000 = "1000";

    /// <summary>ISSUER_REJECTED.</summary>
    public const string _10br = "10BR";

    /// <summary>INVALID_DATA_FORMAT.</summary>
    public const string _1300 = "1300";

    /// <summary>INVALID_AMOUNT.</summary>
    public const string _1310 = "1310";

    /// <summary>INVALID_TRANSACTION_CARD_ISSUER_ACQUIRER.</summary>
    public const string _1312 = "1312";

    /// <summary>INVALID_CAPTURE_DATE.</summary>
    public const string _1317 = "1317";

    /// <summary>INVALID_CURRENCY_CODE.</summary>
    public const string _1320 = "1320";

    /// <summary>INVALID_ACCOUNT.</summary>
    public const string _1330 = "1330";

    /// <summary>INVALID_ACCOUNT_RECURRING.</summary>
    public const string _1335 = "1335";

    /// <summary>INVALID_TERMINAL.</summary>
    public const string _1340 = "1340";

    /// <summary>INVALID_MERCHANT.</summary>
    public const string _1350 = "1350";

    /// <summary>RESTRICTED_OR_INACTIVE_ACCOUNT.</summary>
    public const string _1352 = "1352";

    /// <summary>BAD_PROCESSING_CODE.</summary>
    public const string _1360 = "1360";

    /// <summary>INVALID_MCC.</summary>
    public const string _1370 = "1370";

    /// <summary>INVALID_EXPIRATION.</summary>
    public const string _1380 = "1380";

    /// <summary>INVALID_CARD_VERIFICATION_VALUE.</summary>
    public const string _1382 = "1382";

    /// <summary>INVALID_LIFE_CYCLE_OF_TRANSACTION.</summary>
    public const string _1384 = "1384";

    /// <summary>INVALID_ORDER.</summary>
    public const string _1390 = "1390";

    /// <summary>TRANSACTION_CANNOT_BE_COMPLETED.</summary>
    public const string _1393 = "1393";

    /// <summary>GENERIC_DECLINE.</summary>
    public const string _5100 = "5100";

    /// <summary>CVV2_FAILURE.</summary>
    public const string _5110 = "5110";

    /// <summary>INSUFFICIENT_FUNDS.</summary>
    public const string _5120 = "5120";

    /// <summary>INVALID_PIN.</summary>
    public const string _5130 = "5130";

    /// <summary>DECLINED_PIN_TRY_EXCEEDED.</summary>
    public const string _5135 = "5135";

    /// <summary>CARD_CLOSED.</summary>
    public const string _5140 = "5140";

    /// <summary>PICKUP_CARD_SPECIAL_CONDITIONS. Try using another card. Do not retry the same card.</summary>
    public const string _5150 = "5150";

    /// <summary>UNAUTHORIZED_USER.</summary>
    public const string _5160 = "5160";

    /// <summary>AVS_FAILURE.</summary>
    public const string _5170 = "5170";

    /// <summary>INVALID_OR_RESTRICTED_CARD. Try using another card. Do not retry the same card.</summary>
    public const string _5180 = "5180";

    /// <summary>SOFT_AVS.</summary>
    public const string _5190 = "5190";

    /// <summary>DUPLICATE_TRANSACTION.</summary>
    public const string _5200 = "5200";

    /// <summary>INVALID_TRANSACTION.</summary>
    public const string _5210 = "5210";

    /// <summary>EXPIRED_CARD.</summary>
    public const string _5400 = "5400";

    /// <summary>INCORRECT_PIN_REENTER.</summary>
    public const string _5500 = "5500";

    /// <summary>DECLINED_SCA_REQUIRED.</summary>
    public const string _5650 = "5650";

    /// <summary>TRANSACTION_NOT_PERMITTED. Outside of scope of accepted business.</summary>
    public const string _5700 = "5700";

    /// <summary>TX_ATTEMPTS_EXCEED_LIMIT.</summary>
    public const string _5710 = "5710";

    /// <summary>REVERSAL_REJECTED.</summary>
    public const string _5800 = "5800";

    /// <summary>INVALID_ISSUE.</summary>
    public const string _5900 = "5900";

    /// <summary>ISSUER_NOT_AVAILABLE_NOT_RETRIABLE.</summary>
    public const string _5910 = "5910";

    /// <summary>ISSUER_NOT_AVAILABLE_RETRIABLE.</summary>
    public const string _5920 = "5920";

    /// <summary>CARD_NOT_ACTIVATED.</summary>
    public const string _5930 = "5930";

    /// <summary>DECLINED_DUE_TO_UPDATED_ACCOUNT. External decline as an updated card has been issued.</summary>
    public const string _5950 = "5950";

    /// <summary>ACCOUNT_NOT_ON_FILE.</summary>
    public const string _6300 = "6300";

    /// <summary>APPROVED_NON_CAPTURE.</summary>
    public const string _7600 = "7600";

    /// <summary>ERROR_3DS.</summary>
    public const string _7700 = "7700";

    /// <summary>AUTHENTICATION_FAILED.</summary>
    public const string _7710 = "7710";

    /// <summary>BIN_ERROR.</summary>
    public const string _7800 = "7800";

    /// <summary>PIN_ERROR.</summary>
    public const string _7900 = "7900";

    /// <summary>PROCESSOR_SYSTEM_ERROR.</summary>
    public const string _8000 = "8000";

    /// <summary>HOST_KEY_ERROR.</summary>
    public const string _8010 = "8010";

    /// <summary>CONFIGURATION_ERROR.</summary>
    public const string _8020 = "8020";

    /// <summary>UNSUPPORTED_OPERATION.</summary>
    public const string _8030 = "8030";

    /// <summary>FATAL_COMMUNICATION_ERROR.</summary>
    public const string _8100 = "8100";

    /// <summary>RETRIABLE_COMMUNICATION_ERROR.</summary>
    public const string _8110 = "8110";

    /// <summary>SYSTEM_UNAVAILABLE.</summary>
    public const string _8220 = "8220";

    /// <summary>DECLINED_PLEASE_RETRY. Retry.</summary>
    public const string _9100 = "9100";

    /// <summary>SUSPECTED_FRAUD. Try using another card. Do not retry the same card.</summary>
    public const string _9500 = "9500";

    /// <summary>SECURITY_VIOLATION.</summary>
    public const string _9510 = "9510";

    /// <summary>LOST_OR_STOLEN. Try using another card. Do not retry the same card.</summary>
    public const string _9520 = "9520";

    /// <summary>HOLD_CALL_CENTER. The merchant must call the number on the back of the card. POS scenario.</summary>
    public const string _9530 = "9530";

    /// <summary>REFUSED_CARD.</summary>
    public const string _9540 = "9540";

    /// <summary>UNRECOGNIZED_RESPONSE_CODE.</summary>
    public const string _9600 = "9600";

    /// <summary>CONTINGENCIES_NOT_RESOLVED.</summary>
    public const string Pcnr = "PCNR";

    /// <summary>CVV_FAILURE.</summary>
    public const string Pcvv = "PCVV";

    /// <summary>ACCOUNT_CLOSED. A previously open account is now closed</summary>
    public const string Pp06 = "PP06";

    /// <summary>REATTEMPT_NOT_PERMITTED.</summary>
    public const string Pprn = "PPRN";

    /// <summary>BILLING_ADDRESS.</summary>
    public const string Ppad = "PPAD";

    /// <summary>ACCOUNT_BLOCKED_BY_ISSUER.</summary>
    public const string Ppab = "PPAB";

    /// <summary>AMEX_DISABLED.</summary>
    public const string Ppae = "PPAE";

    /// <summary>ADULT_GAMING_UNSUPPORTED.</summary>
    public const string Ppag = "PPAG";

    /// <summary>AMOUNT_INCOMPATIBLE.</summary>
    public const string Ppai = "PPAI";

    /// <summary>AUTH_RESULT.</summary>
    public const string Ppar = "PPAR";

    /// <summary>MCC_CODE.</summary>
    public const string Ppau = "PPAU";

    /// <summary>ARC_AVS.</summary>
    public const string Ppav = "PPAV";

    /// <summary>AMOUNT_EXCEEDED.</summary>
    public const string Ppax = "PPAX";

    /// <summary>BAD_GAMING.</summary>
    public const string Ppbg = "PPBG";

    /// <summary>ARC_CVV.</summary>
    public const string Ppc2 = "PPC2";

    /// <summary>CE_REGISTRATION_INCOMPLETE.</summary>
    public const string Ppce = "PPCE";

    /// <summary>COUNTRY.</summary>
    public const string Ppco = "PPCO";

    /// <summary>CREDIT_ERROR.</summary>
    public const string Ppcr = "PPCR";

    /// <summary>CARD_TYPE_UNSUPPORTED.</summary>
    public const string Ppct = "PPCT";

    /// <summary>CURRENCY_USED_INVALID.</summary>
    public const string Ppcu = "PPCU";

    /// <summary>SECURE_ERROR_3DS.</summary>
    public const string Ppd3 = "PPD3";

    /// <summary>DCC_UNSUPPORTED.</summary>
    public const string Ppdc = "PPDC";

    /// <summary>DINERS_REJECT.</summary>
    public const string Ppdi = "PPDI";

    /// <summary>AUTH_MESSAGE.</summary>
    public const string Ppdv = "PPDV";

    /// <summary>DECLINE_THRESHOLD_BREACH.</summary>
    public const string Ppdt = "PPDT";

    /// <summary>EXPIRED_FUNDING_INSTRUMENT.</summary>
    public const string Ppef = "PPEF";

    /// <summary>EXCEEDS_FREQUENCY_LIMIT.</summary>
    public const string Ppel = "PPEL";

    /// <summary>INTERNAL_SYSTEM_ERROR.</summary>
    public const string Pper = "PPER";

    /// <summary>EXPIRY_DATE.</summary>
    public const string Ppex = "PPEX";

    /// <summary>FUNDING_SOURCE_ALREADY_EXISTS.</summary>
    public const string Ppfe = "PPFE";

    /// <summary>INVALID_FUNDING_INSTRUMENT.</summary>
    public const string Ppfi = "PPFI";

    /// <summary>RESTRICTED_FUNDING_INSTRUMENT.</summary>
    public const string Ppfr = "PPFR";

    /// <summary>FIELD_VALIDATION_FAILED.</summary>
    public const string Ppfv = "PPFV";

    /// <summary>GAMING_REFUND_ERROR.</summary>
    public const string Ppgr = "PPGR";

    /// <summary>H1_ERROR.</summary>
    public const string Pph1 = "PPH1";

    /// <summary>IDEMPOTENCY_FAILURE.</summary>
    public const string Ppif = "PPIF";

    /// <summary>INVALID_INPUT_FAILURE.</summary>
    public const string Ppii = "PPII";

    /// <summary>ID_MISMATCH.</summary>
    public const string Ppim = "PPIM";

    /// <summary>INVALID_TRACE_ID.</summary>
    public const string Ppit = "PPIT";

    /// <summary>LATE_REVERSAL.</summary>
    public const string Pplr = "PPLR";

    /// <summary>LARGE_STATUS_CODE.</summary>
    public const string Ppls = "PPLS";

    /// <summary>MISSING_BUSINESS_RULE_OR_DATA.</summary>
    public const string Ppmb = "PPMB";

    /// <summary>BLOCKED_Mastercard.</summary>
    public const string Ppmc = "PPMC";

    /// <summary>DEPRECATED The PPMD value has been deprecated.</summary>
    public const string Ppmd = "PPMD";

    /// <summary>NOT_SUPPORTED_NRC.</summary>
    public const string Ppnc = "PPNC";

    /// <summary>EXCEEDS_NETWORK_FREQUENCY_LIMIT.</summary>
    public const string Ppnl = "PPNL";

    /// <summary>NO_MID_FOUND.</summary>
    public const string Ppnm = "PPNM";

    /// <summary>NETWORK_ERROR.</summary>
    public const string Ppnt = "PPNT";

    /// <summary>NO_PHONE_FOR_DCC_TRANSACTION.</summary>
    public const string Ppph = "PPPH";

    /// <summary>INVALID_PRODUCT.</summary>
    public const string Pppi = "PPPI";

    /// <summary>INVALID_PAYMENT_METHOD.</summary>
    public const string Pppm = "PPPM";

    /// <summary>QUASI_CASH_UNSUPPORTED.</summary>
    public const string Ppqc = "PPQC";

    /// <summary>UNSUPPORT_REFUND_ON_PENDING_BC.</summary>
    public const string Ppre = "PPRE";

    /// <summary>INVALID_PARENT_TRANSACTION_STATUS.</summary>
    public const string Pprf = "PPRF";

    /// <summary>MERCHANT_NOT_REGISTERED.</summary>
    public const string Pprr = "PPRR";

    /// <summary>BANKAUTH_ROW_MISMATCH.</summary>
    public const string Pps0 = "PPS0";

    /// <summary>BANKAUTH_ROW_SETTLED.</summary>
    public const string Pps1 = "PPS1";

    /// <summary>BANKAUTH_ROW_VOIDED.</summary>
    public const string Pps2 = "PPS2";

    /// <summary>BANKAUTH_EXPIRED.</summary>
    public const string Pps3 = "PPS3";

    /// <summary>CURRENCY_MISMATCH.</summary>
    public const string Pps4 = "PPS4";

    /// <summary>CREDITCARD_MISMATCH.</summary>
    public const string Pps5 = "PPS5";

    /// <summary>AMOUNT_MISMATCH.</summary>
    public const string Pps6 = "PPS6";

    /// <summary>ARC_SCORE.</summary>
    public const string Ppsc = "PPSC";

    /// <summary>STATUS_DESCRIPTION.</summary>
    public const string Ppsd = "PPSD";

    /// <summary>AMEX_DENIED.</summary>
    public const string Ppse = "PPSE";

    /// <summary>VERIFICATION_TOKEN_EXPIRED.</summary>
    public const string Ppte = "PPTE";

    /// <summary>INVALID_TRACE_REFERENCE.</summary>
    public const string Pptf = "PPTF";

    /// <summary>INVALID_TRANSACTION_ID.</summary>
    public const string Ppti = "PPTI";

    /// <summary>VERIFICATION_TOKEN_REVOKED.</summary>
    public const string Pptr = "PPTR";

    /// <summary>TRANSACTION_TYPE_UNSUPPORTED.</summary>
    public const string Pptt = "PPTT";

    /// <summary>INVALID_VERIFICATION_TOKEN.</summary>
    public const string Pptv = "PPTV";

    /// <summary>USER_NOT_AUTHORIZED.</summary>
    public const string Ppua = "PPUA";

    /// <summary>CURRENCY_CODE_UNSUPPORTED.</summary>
    public const string Ppuc = "PPUC";

    /// <summary>UNSUPPORT_ENTITY.</summary>
    public const string Ppue = "PPUE";

    /// <summary>UNSUPPORT_INSTALLMENT.</summary>
    public const string Ppui = "PPUI";

    /// <summary>UNSUPPORT_POS_FLAG.</summary>
    public const string Ppup = "PPUP";

    /// <summary>UNSUPPORTED_REVERSAL.</summary>
    public const string Ppur = "PPUR";

    /// <summary>VALIDATE_CURRENCY.</summary>
    public const string Ppvc = "PPVC";

    /// <summary>VALIDATION_ERROR.</summary>
    public const string Ppve = "PPVE";

    /// <summary>VIRTUAL_TERMINAL_UNSUPPORTED.</summary>
    public const string Ppvt = "PPVT";
}
