namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The name of the shipment carrier for the transaction for this dispute.</summary>
public static class TrackingInfoCarrierName
{
    /// <summary>United Parcel Service of America, Inc..</summary>
    public const string Ups = "UPS";

    /// <summary>United States Postal Service (USPS).</summary>
    public const string Usps = "USPS";

    /// <summary>Federal Express.</summary>
    public const string Fedex = "FEDEX";

    /// <summary>Airborne Express.</summary>
    public const string AirborneExpress = "AIRBORNE_EXPRESS";

    /// <summary>DHL Express.</summary>
    public const string Dhl = "DHL";

    /// <summary>Airsure.</summary>
    public const string Airsure = "AIRSURE";

    /// <summary>Royal Mail.</summary>
    public const string RoyalMail = "ROYAL_MAIL";

    /// <summary>Parcel Force.</summary>
    public const string Parcelforce = "PARCELFORCE";

    /// <summary>Swift Air.</summary>
    public const string Swiftair = "SWIFTAIR";

    /// <summary>Other.</summary>
    public const string Other = "OTHER";

    /// <summary>Parcelforce UK.</summary>
    public const string UkParcelforce = "UK_PARCELFORCE";

    /// <summary>Royal Mail Special Delivery UK.</summary>
    public const string UkRoyalmailSpecial = "UK_ROYALMAIL_SPECIAL";

    /// <summary>Royal Mail Recorded UK.</summary>
    public const string UkRoyalmailRecorded = "UK_ROYALMAIL_RECORDED";

    /// <summary>Royal Mail International Signed.</summary>
    public const string UkRoyalmailIntSigned = "UK_ROYALMAIL_INT_SIGNED";

    /// <summary>Royal Mail AirSure UK.</summary>
    public const string UkRoyalmailAirsure = "UK_ROYALMAIL_AIRSURE";

    /// <summary>United Parcel Service UK.</summary>
    public const string UkUps = "UK_UPS";

    /// <summary>Federal Express UK.</summary>
    public const string UkFedex = "UK_FEDEX";

    /// <summary>Airborne Express UK.</summary>
    public const string UkAirborneExpress = "UK_AIRBORNE_EXPRESS";

    /// <summary>DHL UK.</summary>
    public const string UkDhl = "UK_DHL";

    /// <summary>Other - UK.</summary>
    public const string UkOther = "UK_OTHER";

    /// <summary>Cannot provide tracking UK.</summary>
    public const string UkCannotProvTrack = "UK_CANNOT_PROV_TRACK";

    /// <summary>Cannot provide tracking - UK.</summary>
    public const string UkCannotProvideTracking = "UK_CANNOT_PROVIDE_TRACKING";

    /// <summary>Canada Post.</summary>
    public const string CaCanadaPost = "CA_CANADA_POST";

    /// <summary>Purolator Canada.</summary>
    public const string CaPurolator = "CA_PUROLATOR";

    /// <summary>Canpar Courier Canada.</summary>
    public const string CaCanpar = "CA_CANPAR";

    /// <summary>Loomis Express Canada.</summary>
    public const string CaLoomis = "CA_LOOMIS";

    /// <summary>TNT Express Canada.</summary>
    public const string CaTnt = "CA_TNT";

    /// <summary>TNT Global.</summary>
    public const string Tnt = "TNT";

    /// <summary>Other - Canada.</summary>
    public const string CaOther = "CA_OTHER";

    /// <summary>Cannot provide tracking Canada.</summary>
    public const string CaCannotProvTrack = "CA_CANNOT_PROV_TRACK";

    /// <summary>DHL Parcel Europe.</summary>
    public const string DeDpDhlWithinEurope = "DE_DP_DHL_WITHIN_EUROPE";

    /// <summary>DHL T and T Express.</summary>
    public const string DeDpDhlTAndTExpress = "DE_DP_DHL_T_AND_T_EXPRESS";

    /// <summary>DHL DP International shipments.</summary>
    public const string DeDhlDpIntlShipments = "DE_DHL_DP_INTL_SHIPMENTS";

    /// <summary>Cannot provide tracking - Canada.</summary>
    public const string CaCannotProvideTracking = "CA_CANNOT_PROVIDE_TRACKING";

    /// <summary>General Logistics Systems (GLS) Germany.</summary>
    public const string DeGls = "DE_GLS";

    /// <summary>DPD Tracking Germany.</summary>
    public const string DeDpdDelistack = "DE_DPD_DELISTACK";

    /// <summary>Hermes Germany.</summary>
    public const string DeHermes = "DE_HERMES";

    /// <summary>United Parcel Service Germany.</summary>
    public const string DeUps = "DE_UPS";

    /// <summary>Federal Express Germany.</summary>
    public const string DeFedex = "DE_FEDEX";

    /// <summary>TNT Germany.</summary>
    public const string DeTnt = "DE_TNT";

    /// <summary>Other - Germany.</summary>
    public const string DeOther = "DE_OTHER";

    /// <summary>Chronopost France.</summary>
    public const string FrChronopost = "FR_CHRONOPOST";

    /// <summary>Coliposte France.</summary>
    public const string FrColiposte = "FR_COLIPOSTE";

    /// <summary>DHL France.</summary>
    public const string FrDhl = "FR_DHL";

    /// <summary>United Parcel Service France.</summary>
    public const string FrUps = "FR_UPS";

    /// <summary>Federal Express France.</summary>
    public const string FrFedex = "FR_FEDEX";

    /// <summary>TNT France.</summary>
    public const string FrTnt = "FR_TNT";

    /// <summary>General Logistics Systems (GLS) France.</summary>
    public const string FrGls = "FR_GLS";

    /// <summary>Other - France.</summary>
    public const string FrOther = "FR_OTHER";

    /// <summary>Poste Italia.</summary>
    public const string ItPosteItalia = "IT_POSTE_ITALIA";

    /// <summary>DHL Italy.</summary>
    public const string ItDhl = "IT_DHL";

    /// <summary>United Parcel Service Italy.</summary>
    public const string ItUps = "IT_UPS";

    /// <summary>Federal Express Italy.</summary>
    public const string ItFedex = "IT_FEDEX";

    /// <summary>TNT Italy.</summary>
    public const string ItTnt = "IT_TNT";

    /// <summary>General Logistics Systems (GLS) Italy.</summary>
    public const string ItGls = "IT_GLS";

    /// <summary>Other Italy.</summary>
    public const string ItOther = "IT_OTHER";

    /// <summary>Australia Post EP Plat.</summary>
    public const string AuAustraliaPostEpPlat = "AU_AUSTRALIA_POST_EP_PLAT";

    /// <summary>Australia Post Eparcel.</summary>
    public const string AuAustraliaPostEparcel = "AU_AUSTRALIA_POST_EPARCEL";

    /// <summary>Australia Post EMS.</summary>
    public const string AuAustraliaPostEms = "AU_AUSTRALIA_POST_EMS";

    /// <summary>DHL Australia.</summary>
    public const string AuDhl = "AU_DHL";

    /// <summary>StarTrack Express Australia.</summary>
    public const string AuStarTrackExpress = "AU_STAR_TRACK_EXPRESS";

    /// <summary>United Parcel Service Australia.</summary>
    public const string AuUps = "AU_UPS";

    /// <summary>Federal Express Australia.</summary>
    public const string AuFedex = "AU_FEDEX";

    /// <summary>TNT Australia.</summary>
    public const string AuTnt = "AU_TNT";

    /// <summary>Toll IPEC Australia.</summary>
    public const string AuTollIpec = "AU_TOLL_IPEC";

    /// <summary>Other - Australia.</summary>
    public const string AuOther = "AU_OTHER";

    /// <summary>Suivi FedEx France.</summary>
    public const string FrSuivi = "FR_SUIVI";

    /// <summary>Poste Italiane SDA.</summary>
    public const string ItEboostSda = "IT_EBOOST_SDA";

    /// <summary>Correos de Espana.</summary>
    public const string EsCorreosDeEspana = "ES_CORREOS_DE_ESPANA";

    /// <summary>DHL Spain.</summary>
    public const string EsDhl = "ES_DHL";

    /// <summary>United Parcel Service Spain.</summary>
    public const string EsUps = "ES_UPS";

    /// <summary>Federal Express Spain.</summary>
    public const string EsFedex = "ES_FEDEX";

    /// <summary>TNT Spain.</summary>
    public const string EsTnt = "ES_TNT";

    /// <summary>Other - Spain.</summary>
    public const string EsOther = "ES_OTHER";

    /// <summary>EMS Express Mail Service Austria.</summary>
    public const string AtAustrianPostEms = "AT_AUSTRIAN_POST_EMS";

    /// <summary>Austrian Post Prime.</summary>
    public const string AtAustrianPostPprime = "AT_AUSTRIAN_POST_PPRIME";

    /// <summary>Chronopost Belgium.</summary>
    public const string BeChronopost = "BE_CHRONOPOST";

    /// <summary>Taxi Post.</summary>
    public const string BeTaxipost = "BE_TAXIPOST";

    /// <summary>Swiss Post Express.</summary>
    public const string ChSwissPostExpres = "CH_SWISS_POST_EXPRES";

    /// <summary>Swiss Post Priority.</summary>
    public const string ChSwissPostPriority = "CH_SWISS_POST_PRIORITY";

    /// <summary>China Post.</summary>
    public const string CnChinaPost = "CN_CHINA_POST";

    /// <summary>Hong Kong Post.</summary>
    public const string HkHongkongPost = "HK_HONGKONG_POST";

    /// <summary>Post SDS EMS Express Mail Service Ireland.</summary>
    public const string IeAnPostSdsEms = "IE_AN_POST_SDS_EMS";

    /// <summary>Post SDS Priority Ireland.</summary>
    public const string IeAnPostSdsPriority = "IE_AN_POST_SDS_PRIORITY";

    /// <summary>Post Registered Ireland.</summary>
    public const string IeAnPostRegistered = "IE_AN_POST_REGISTERED";

    /// <summary>Swift Post Ireland.</summary>
    public const string IeAnPostSwiftpost = "IE_AN_POST_SWIFTPOST";

    /// <summary>India Post.</summary>
    public const string InIndiapost = "IN_INDIAPOST";

    /// <summary>Japan Post.</summary>
    public const string JpJapanpost = "JP_JAPANPOST";

    /// <summary>Korea Post.</summary>
    public const string KrKoreaPost = "KR_KOREA_POST";

    /// <summary>TPG Post Netherlands.</summary>
    public const string NlTpg = "NL_TPG";

    /// <summary>SingPost Singapore.</summary>
    public const string SgSingpost = "SG_SINGPOST";

    /// <summary>Chunghwa POST Taiwan.</summary>
    public const string TwChunghwaPost = "TW_CHUNGHWA_POST";

    /// <summary>China Post EMS Express Mail Service.</summary>
    public const string CnChinaPostEms = "CN_CHINA_POST_EMS";

    /// <summary>Federal Express China.</summary>
    public const string CnFedex = "CN_FEDEX";

    /// <summary>TNT China.</summary>
    public const string CnTnt = "CN_TNT";

    /// <summary>United Parcel Service China.</summary>
    public const string CnUps = "CN_UPS";

    /// <summary>Other - China.</summary>
    public const string CnOther = "CN_OTHER";

    /// <summary>TNT Netherlands.</summary>
    public const string NlTnt = "NL_TNT";

    /// <summary>DHL Netherlands.</summary>
    public const string NlDhl = "NL_DHL";

    /// <summary>United Parcel Service Netherlands.</summary>
    public const string NlUps = "NL_UPS";

    /// <summary>Federal Express Netherlands.</summary>
    public const string NlFedex = "NL_FEDEX";

    /// <summary>KIALA Netherlands.</summary>
    public const string NlKiala = "NL_KIALA";

    /// <summary>Kiala Point Belgium.</summary>
    public const string BeKiala = "BE_KIALA";

    /// <summary>Poczta Polska.</summary>
    public const string PlPocztaPolska = "PL_POCZTA_POLSKA";

    /// <summary>Pocztex.</summary>
    public const string PlPocztex = "PL_POCZTEX";

    /// <summary>General Logistics Systems Poland.</summary>
    public const string PlGls = "PL_GLS";

    /// <summary>Masterlink Poland.</summary>
    public const string PlMasterlink = "PL_MASTERLINK";

    /// <summary>TNT Express Poland.</summary>
    public const string PlTnt = "PL_TNT";

    /// <summary>DHL Portugal.</summary>
    public const string PlDhl = "PL_DHL";

    /// <summary>United Parcel Service Poland.</summary>
    public const string PlUps = "PL_UPS";

    /// <summary>Federal Express Poland.</summary>
    public const string PlFedex = "PL_FEDEX";

    /// <summary>Sagawa Kyuu Bin Japan.</summary>
    public const string JpSagawaKyuuBin = "JP_SAGAWA_KYUU_BIN";

    /// <summary>Nittsu Pelican Bin Japan.</summary>
    public const string JpNittsuPelicanBin = "JP_NITTSU_PELICAN_BIN";

    /// <summary>Kuro Neko Yamato Unyuu Japan.</summary>
    public const string JpKuroNekoYamatoUnyuu = "JP_KURO_NEKO_YAMATO_UNYUU";

    /// <summary>TNT Japan.</summary>
    public const string JpTnt = "JP_TNT";

    /// <summary>DHL Japan.</summary>
    public const string JpDhl = "JP_DHL";

    /// <summary>United Parcel Service Japan.</summary>
    public const string JpUps = "JP_UPS";

    /// <summary>Federal Express Japan.</summary>
    public const string JpFedex = "JP_FEDEX";

    /// <summary>Pickup Netherlands.</summary>
    public const string NlPickup = "NL_PICKUP";

    /// <summary>Intangible Netherlands.</summary>
    public const string NlIntangible = "NL_INTANGIBLE";

    /// <summary>ABC Mail Netherlands.</summary>
    public const string NlAbcMail = "NL_ABC_MAIL";

    /// <summary>4PX Express Hong Kong.</summary>
    public const string HkFourPxExpress = "HK_FOUR_PX_EXPRESS";

    /// <summary>Flyt Express Hong Kong.</summary>
    public const string HkFlytExpress = "HK_FLYT_EXPRESS";

    /// <summary>Ascendia US.</summary>
    public const string UsAscendia = "US_ASCENDIA";

    /// <summary>Ensenda US.</summary>
    public const string UsEnsenda = "US_ENSENDA";

    /// <summary>Globeistics US.</summary>
    public const string UsGlobegistics = "US_GLOBEGISTICS";

    /// <summary>Ontrac US.</summary>
    public const string UsOntrac = "US_ONTRAC";

    /// <summary>RR Donnelley.</summary>
    public const string Rrdonnelley = "RRDONNELLEY";

    /// <summary>Asendia UK.</summary>
    public const string AsendiaUk = "ASENDIA_UK";

    /// <summary>CollectPlus UK.</summary>
    public const string UkCollectplus = "UK_COLLECTPLUS";

    /// <summary>DPD UK.</summary>
    public const string UkDpd = "UK_DPD";

    /// <summary>Hermesworld UK.</summary>
    public const string UkHermesworld = "UK_HERMESWORLD";

    /// <summary>Interlink Express UK.</summary>
    public const string UkInterlinkExpress = "UK_INTERLINK_EXPRESS";

    /// <summary>TNT UK.</summary>
    public const string UkTnt = "UK_TNT";

    /// <summary>UK Mail.</summary>
    public const string UkUkMail = "UK_UK_MAIL";

    /// <summary>Yodel UK.</summary>
    public const string UkYodel = "UK_YODEL";

    /// <summary>Buylogic.</summary>
    public const string Buylogic = "BUYLOGIC";

    /// <summary>EMS China.</summary>
    public const string CnEms = "CN_EMS";

    /// <summary>China Post.</summary>
    public const string ChinaPost = "CHINA_POST";

    /// <summary>CN Express China.</summary>
    public const string Cnexps = "CNEXPS";

    /// <summary>Cpacket.</summary>
    public const string Cpacket = "CPACKET";

    /// <summary>Cuckoo Express.</summary>
    public const string Cuckooexpress = "CUCKOOEXPRESS";

    /// <summary>EC China.</summary>
    public const string CnEc = "CN_EC";

    /// <summary>EMPS China.</summary>
    public const string CnEmps = "CN_EMPS";

    /// <summary>Asendia Germany.</summary>
    public const string DeAsendia = "DE_ASENDIA";

    /// <summary>Deltec UK.</summary>
    public const string UkDeltec = "UK_DELTEC";

    /// <summary>Deutsche Germany.</summary>
    public const string DeDeutsche = "DE_DEUTSCHE";

    /// <summary>DPD Germany.</summary>
    public const string DeDpd = "DE_DPD";

    /// <summary>Raben Group.</summary>
    public const string RabenGroup = "RABEN_GROUP";

    /// <summary>TNT Global.</summary>
    public const string GlobalTnt = "GLOBAL_TNT";

    /// <summary>ADSone Cumulus.</summary>
    public const string Adsone = "ADSONE";

    /// <summary>Australian Postal Corporation.</summary>
    public const string AuAuPost = "AU_AU_POST";

    /// <summary>Bonds Couriers.</summary>
    public const string Bondscouriers = "BONDSCOURIERS";

    /// <summary>Couriers Please.</summary>
    public const string CouriersPlease = "COURIERS_PLEASE";

    /// <summary>DTDC Australia.</summary>
    public const string DtdcAu = "DTDC_AU";

    /// <summary>Fastway Australia.</summary>
    public const string AuFastway = "AU_FASTWAY";

    /// <summary>Hunter Express.</summary>
    public const string HunterExpress = "HUNTER_EXPRESS";

    /// <summary>Sendle.</summary>
    public const string Sendle = "SENDLE";

    /// <summary>Toll Australia.</summary>
    public const string AusToll = "AUS_TOLL";

    /// <summary>Toll.</summary>
    public const string Toll = "TOLL";

    /// <summary>UBI Logistics.</summary>
    public const string UbiLogistics = "UBI_LOGISTICS";

    /// <summary>Omni Parcel.</summary>
    public const string Omniparcel = "OMNIPARCEL";

    /// <summary>Quantium.</summary>
    public const string Quantium = "QUANTIUM";

    /// <summary>SF Express China.</summary>
    public const string CnSfExpress = "CN_SF_EXPRESS";

    /// <summary>Seko Logistics.</summary>
    public const string Sekologistics = "SEKOLOGISTICS";

    /// <summary>TA-Q-BIN Parcel Hong Kong.</summary>
    public const string HkTaqbin = "HK_TAQBIN";

    /// <summary>APC Overnight UK.</summary>
    public const string GbApc = "GB_APC";

    /// <summary>Canpar Courier Canada.</summary>
    public const string CaCanparCourier = "CA_CANPAR_COURIER";

    /// <summary>Estes Global.</summary>
    public const string GlobalEstes = "GLOBAL_ESTES";

    /// <summary>Greyhound Canada.</summary>
    public const string CaGreyhound = "CA_GREYHOUND";

    /// <summary>Purolator.</summary>
    public const string Purolator = "PUROLATOR";

    /// <summary>RL US.</summary>
    public const string UsRl = "US_RL";

    /// <summary>BRT Corriere Espresso Italy.</summary>
    public const string ItBrt = "IT_BRT";

    /// <summary>DMM Network.</summary>
    public const string DmmNetwork = "DMM_NETWORK";

    /// <summary>Fercam Italy.</summary>
    public const string ItFercam = "IT_FERCAM";

    /// <summary>Hermes Italy.</summary>
    public const string HermesIt = "HERMES_IT";

    /// <summary>Poste Italiane.</summary>
    public const string ItPosteItaliane = "IT_POSTE_ITALIANE";

    /// <summary>SDA Express Courier.</summary>
    public const string ItSda = "IT_SDA";

    /// <summary>SGT Corriere Espresso Italy.</summary>
    public const string ItSgt = "IT_SGT";

    /// <summary>Skynet Global.</summary>
    public const string GlobalSkynet = "GLOBAL_SKYNET";

    /// <summary>Bert France.</summary>
    public const string FrBert = "FR_BERT";

    /// <summary>Colis France.</summary>
    public const string FrColis = "FR_COLIS";

    /// <summary>Geodis France.</summary>
    public const string FrGeodis = "FR_GEODIS";

    /// <summary>Laposte France.</summary>
    public const string FrLaposte = "FR_LAPOSTE";

    /// <summary>Teliway France.</summary>
    public const string FrTeliway = "FR_TELIWAY";

    /// <summary>DPD Poland.</summary>
    public const string DpdPoland = "DPD_POLAND";

    /// <summary>InPost Paczkomaty.</summary>
    public const string InpostPaczkomaty = "INPOST_PACZKOMATY";

    /// <summary>Poczta Poland.</summary>
    public const string PolPoczta = "POL_POCZTA";

    /// <summary>Siodemka Poland.</summary>
    public const string PolSiodemka = "POL_SIODEMKA";

    /// <summary>Sociedad Estatal Correos y Telégrafos.</summary>
    public const string EspCorreos = "ESP_CORREOS";

    /// <summary>Sociedad Estatal Correos y Telégrafos.</summary>
    public const string EsCorreos = "ES_CORREOS";

    /// <summary>Nacex Spain.</summary>
    public const string EspNacex = "ESP_NACEX";

    /// <summary>Parcel Monitor Spain.</summary>
    public const string EspAsm = "ESP_ASM";

    /// <summary>Redur Spain.</summary>
    public const string EspRedur = "ESP_REDUR";

    /// <summary>CBL Logística.</summary>
    public const string CblLogistica = "CBL_LOGISTICA";

    /// <summary>Ekart.</summary>
    public const string Ekart = "EKART";

    /// <summary>Delhivery India.</summary>
    public const string IndDelhivery = "IND_DELHIVERY";

    /// <summary>Blue Dart Express DHL.</summary>
    public const string IndBluedart = "IND_BLUEDART";

    /// <summary>DTDC India.</summary>
    public const string IndDtdc = "IND_DTDC";

    /// <summary>Professional Couriers India.</summary>
    public const string IndProfessionalCouriers = "IND_PROFESSIONAL_COURIERS";

    /// <summary>Red Express India.</summary>
    public const string IndRedexpress = "IND_REDEXPRESS";

    /// <summary>XpressBees India.</summary>
    public const string IndXpressbees = "IND_XPRESSBEES";

    /// <summary>DotZot India.</summary>
    public const string IndDotzot = "IND_DOTZOT";

    /// <summary>Kerry Thailand.</summary>
    public const string ThaKerry = "THA_KERRY";

    /// <summary>SendIt.</summary>
    public const string Sendit = "SENDIT";

    /// <summary>aCommerce.</summary>
    public const string Acommerce = "ACOMMERCE";

    /// <summary>Ninjavan Thailand.</summary>
    public const string NinjavanThai = "NINJAVAN_THAI";

    /// <summary>Nim Express.</summary>
    public const string NimExpress = "NIM_EXPRESS";

    /// <summary>Thailand Post.</summary>
    public const string ThaThailandPost = "THA_THAILAND_POST";

    /// <summary>Dynamic Logistics Thailand.</summary>
    public const string ThaDynamicLogistics = "THA_DYNAMIC_LOGISTICS";

    /// <summary>Alphafast.</summary>
    public const string Alphafast = "ALPHAFAST";

    /// <summary>Fastrak Thailand.</summary>
    public const string FastrakTh = "FASTRAK_TH";

    /// <summary>EParcel Korea.</summary>
    public const string EparcelKr = "EPARCEL_KR";

    /// <summary>CJ Logistics in Thailand.</summary>
    public const string CjKoreaThai = "CJ_KOREA_THAI";

    /// <summary>Rincos.</summary>
    public const string Rincos = "RINCOS";

    /// <summary>Korea Post.</summary>
    public const string KorKoreaPost = "KOR_KOREA_POST";

    /// <summary>CJ Korea.</summary>
    public const string KorCj = "KOR_CJ";

    /// <summary>Ecargo Korea.</summary>
    public const string KorEcargo = "KOR_ECARGO";

    /// <summary>SRE Korea.</summary>
    public const string Srekorea = "SREKOREA";

    /// <summary>Rocket Parcel International.</summary>
    public const string Rocketparcel = "ROCKETPARCEL";

    /// <summary>Bulgarian Post.</summary>
    public const string BgBulgarianPost = "BG_BULGARIAN_POST";

    /// <summary>Japan Post.</summary>
    public const string JpnJapanPost = "JPN_JAPAN_POST";

    /// <summary>Yamato Japan.</summary>
    public const string JpnYamato = "JPN_YAMATO";

    /// <summary>Sagawa Japan.</summary>
    public const string JpnSagawa = "JPN_SAGAWA";

    /// <summary>PTT Turkey.</summary>
    public const string TurPtt = "TUR_PTT";

    /// <summary>Austrian Post.</summary>
    public const string AutAustrianPost = "AUT_AUSTRIAN_POST";

    /// <summary>Austrian Post.</summary>
    public const string AuAustrianPost = "AU_AUSTRIAN_POST";

    /// <summary>Russian Post.</summary>
    public const string RussianPost = "RUSSIAN_POST";

    /// <summary>DHL Belgium.</summary>
    public const string BelDhl = "BEL_DHL";

    /// <summary>Mondial France.</summary>
    public const string FrMondial = "FR_MONDIAL";

    /// <summary>bpost.</summary>
    public const string EuBpost = "EU_BPOST";

    /// <summary>Landmark Global.</summary>
    public const string LandmarkGlobal = "LANDMARK_GLOBAL";

    /// <summary>Indonesia Post.</summary>
    public const string IdnPos = "IDN_POS";

    /// <summary>Indonesia Post International.</summary>
    public const string IdnPosInt = "IDN_POS_INT";

    /// <summary>JNE Indonesia.</summary>
    public const string IdnJne = "IDN_JNE";

    /// <summary>Pandu Indonesia.</summary>
    public const string IdnPandu = "IDN_PANDU";

    /// <summary>RPX International.</summary>
    public const string Rpx = "RPX";

    /// <summary>Tiki Indonesia.</summary>
    public const string IdnTiki = "IDN_TIKI";

    /// <summary>Lion Parcel Indonesia.</summary>
    public const string IdnLionParcel = "IDN_LION_PARCEL";

    /// <summary>Ninjavan Indonesia.</summary>
    public const string NinjavanId = "NINJAVAN_ID";

    /// <summary>Wahana Indonesia.</summary>
    public const string IdnWahana = "IDN_WAHANA";

    /// <summary>First Logistics Indonesia.</summary>
    public const string IdnFirstLogistics = "IDN_FIRST_LOGISTICS";

    /// <summary>AddressPay UK.</summary>
    public const string UkAnPost = "UK_AN_POST";

    /// <summary>DPD Global.</summary>
    public const string Dpd = "DPD";

    /// <summary>Fastway UK.</summary>
    public const string UkFastway = "UK_FASTWAY";

    /// <summary>Nightline UK.</summary>
    public const string UkNightline = "UK_NIGHTLINE";

    /// <summary>Wiseloads.</summary>
    public const string Wiseloads = "WISELOADS";

    /// <summary>Elta Greece.</summary>
    public const string GrElta = "GR_ELTA";

    /// <summary>ACS Greece.</summary>
    public const string GrcAcs = "GRC_ACS";

    /// <summary>Geniki Greece.</summary>
    public const string GrGeniki = "GR_GENIKI";

    /// <summary>Ninja Van Philippines.</summary>
    public const string NinjavanPhilippines = "NINJAVAN_PHILIPPINES";

    /// <summary>Xend Express Philippines.</summary>
    public const string PhlXendExpress = "PHL_XEND_EXPRESS";

    /// <summary>LBC Philippines.</summary>
    public const string PhlLbc = "PHL_LBC";

    /// <summary>JamExpress Philippines.</summary>
    public const string PhlJamexpress = "PHL_JAMEXPRESS";

    /// <summary>Airspeed Philippines.</summary>
    public const string PhlAirspeed = "PHL_AIRSPEED";

    /// <summary>RAF Philippines.</summary>
    public const string PhlRaf = "PHL_RAF";

    /// <summary>Directlog.</summary>
    public const string Directlog = "DIRECTLOG";

    /// <summary>Correios Brazil.</summary>
    public const string BraCorreios = "BRA_CORREIOS";

    /// <summary>DHL Netherlands.</summary>
    public const string NldDhl = "NLD_DHL";

    /// <summary>PostNL Netherlands.</summary>
    public const string NldPostnl = "NLD_POSTNL";

    /// <summary>General Logistics Systems (GLS) Netherlands.</summary>
    public const string NldGls = "NLD_GLS";

    /// <summary>Transmission Netherlands.</summary>
    public const string NldTransmission = "NLD_TRANSMISSION";

    /// <summary>Mex Post Correos de Mexico.</summary>
    public const string CorreosDeMexico = "CORREOS_DE_MEXICO";

    /// <summary>Estafeta Mexico.</summary>
    public const string MexEstafeta = "MEX_ESTAFETA";

    /// <summary>Senda Mexico.</summary>
    public const string MexSenda = "MEX_SENDA";

    /// <summary>Redpack Mexico.</summary>
    public const string MexRedpack = "MEX_REDPACK";

    /// <summary>Aeroflash Mexico.</summary>
    public const string MexAeroflash = "MEX_AEROFLASH";

    /// <summary>Nationwide Malaysia.</summary>
    public const string NationwideMy = "NATIONWIDE_MY";

    /// <summary>Pos Malaysia.</summary>
    public const string MysMysPost = "MYS_MYS_POST";

    /// <summary>TA-Q-BIN Parcel Malaysia.</summary>
    public const string MysTaqbin = "MYS_TAQBIN";

    /// <summary>Skynet Malaysia.</summary>
    public const string MysSkynet = "MYS_SKYNET";

    /// <summary>Citylink Malaysia.</summary>
    public const string MysCitylink = "MYS_CITYLINK";

    /// <summary>Airpak Malaysia.</summary>
    public const string MysAirpak = "MYS_AIRPAK";

    /// <summary>Ninjavan Malaysia.</summary>
    public const string NinjavanMy = "NINJAVAN_MY";

    /// <summary>Kangaroo Express Malaysia.</summary>
    public const string KangarooMy = "KANGAROO_MY";

    /// <summary>Vietnam Post.</summary>
    public const string VnmVietnamPost = "VNM_VIETNAM_POST";

    /// <summary>Post EMS Vietnam.</summary>
    public const string VnpostEms = "VNPOST_EMS";

    /// <summary>Internationational Seur Portugal.</summary>
    public const string PrtIntSeur = "PRT_INT_SEUR";

    /// <summary>CTT Expresso Portugal.</summary>
    public const string PrtCtt = "PRT_CTT";

    /// <summary>Chronopost Portugal.</summary>
    public const string PrtChronopost = "PRT_CHRONOPOST";

    /// <summary>Seur Portugal.</summary>
    public const string PrtSeur = "PRT_SEUR";

    /// <summary>Adicional.</summary>
    public const string Adicional = "ADICIONAL";

    /// <summary>Lietuvos paštas Lithuania.</summary>
    public const string LtuLietuvos = "LTU_LIETUVOS";

    /// <summary>DPEX Worldwide.</summary>
    public const string Dpex = "DPEX";

    /// <summary>LWE Hong Kong.</summary>
    public const string LweHk = "LWE_HK";

    /// <summary>Singapore Post.</summary>
    public const string SgSgPost = "SG_SG_POST";

    /// <summary>TA-Q-BIN Parcel Singapore.</summary>
    public const string SgTaqbin = "SG_TAQBIN";

    /// <summary>Ninjavan Singapore.</summary>
    public const string SgNinjavan = "SG_NINJAVAN";

    /// <summary>Zalora Singapore.</summary>
    public const string SgZalora = "SG_ZALORA";

    /// <summary>Jetship.</summary>
    public const string JetShip = "JET_SHIP";

    /// <summary>Parcel Post Singapore.</summary>
    public const string SgParcelpost = "SG_PARCELPOST";

    /// <summary>Swiss Post.</summary>
    public const string CheSwissPost = "CHE_SWISS_POST";

    /// <summary>Asendia Hong Kong.</summary>
    public const string AsendiaHk = "ASENDIA_HK";

    /// <summary>Magyar Posta.</summary>
    public const string HunMagyar = "HUN_MAGYAR";

    /// <summary>Post Nord Logistics.</summary>
    public const string PostnordLogistics = "POSTNORD_LOGISTICS";

    /// <summary>Direct Link Sweden.</summary>
    public const string SweDirectlink = "SWE_DIRECTLINK";

    /// <summary>PostNord Sverige.</summary>
    public const string SwePostnord = "SWE_POSTNORD";

    /// <summary>DB Schenker Sweden.</summary>
    public const string SweDb = "SWE_DB";

    /// <summary>Česká pošta.</summary>
    public const string CzeCeska = "CZE_CESKA";

    /// <summary>New Zealand Post Limited (NZ).</summary>
    public const string NzNzPost = "NZ_NZ_POST";

    /// <summary>CourierPost New Zealand.</summary>
    public const string NzCourierPost = "NZ_COURIER_POST";

    /// <summary>Fastway New Zealand.</summary>
    public const string FastwayNz = "FASTWAY_NZ";

    /// <summary>Chunghwa Post.</summary>
    public const string TwTaiwanPost = "TW_TAIWAN_POST";

    /// <summary>Spreadel.</summary>
    public const string Spreadel = "SPREADEL";

    /// <summary>Emirates Post Group.</summary>
    public const string AreEmiratesPost = "ARE_EMIRATES_POST";

    /// <summary>AXL Express &amp; Logistics.</summary>
    public const string Axl = "AXL";

    /// <summary>Cyprus Post.</summary>
    public const string CypCyprusPost = "CYP_CYPRUS_POST";

    /// <summary>Hrvatska Pošta.</summary>
    public const string HrvHrvatska = "HRV_HRVATSKA";

    /// <summary>Posten Norge.</summary>
    public const string NorPosten = "NOR_POSTEN";

    /// <summary>JP RAM Shipping.</summary>
    public const string Ram = "RAM";

    /// <summary>The Courier Guy.</summary>
    public const string Thecourierguy = "THECOURIERGUY";

    /// <summary>fastway New Zealand</summary>
    public const string ZaFastway = "ZA_FASTWAY";

    /// <summary>DPE Express.</summary>
    public const string DpeExpress = "DPE_EXPRESS";

    /// <summary>Posti.</summary>
    public const string Posti = "POSTI";

    /// <summary>Matkahuoloto.</summary>
    public const string Matkahuolto = "MATKAHUOLTO";

    /// <summary>DHL Global.</summary>
    public const string GlobalDhl = "GLOBAL_DHL";

    /// <summary>Correo Argentino.</summary>
    public const string ArgCorreo = "ARG_CORREO";

    /// <summary>OCA Argentia.</summary>
    public const string ArgOca = "ARG_OCA";

    /// <summary>Post of Serbia.</summary>
    public const string PostSerbia = "POST_SERBIA";

    /// <summary>BH POŠTA.</summary>
    public const string BhPosta = "BH_POSTA";

    /// <summary>CorreosChile.</summary>
    public const string CorreosChile = "CORREOS_CHILE";

    /// <summary>APR 72.</summary>
    public const string Apr72 = "APR_72";

    /// <summary>Correos de Costa Rica.</summary>
    public const string CorreosDeCostaRica = "CORREOS_DE_COSTA_RICA";

    /// <summary>Postur.</summary>
    public const string PosturIs = "POSTUR_IS";

    /// <summary>Speedex Courier.</summary>
    public const string Speedexcourier = "SPEEDEXCOURIER";

    /// <summary>Poșta Română.</summary>
    public const string RouPosta = "ROU_POSTA";

    /// <summary>Nova Poshta.</summary>
    public const string UkrNova = "UKR_NOVA";

    /// <summary>Ukrposhta - Ukraine's National Post.</summary>
    public const string UkrPoshta = "UKR_POSHTA";

    /// <summary>Nigerian Postal Service.</summary>
    public const string NgaNipost = "NGA_NIPOST";

    /// <summary>Courier Plus Nigeria.</summary>
    public const string NgCourierplus = "NG_COURIERPLUS";

    /// <summary>EShopWorld.</summary>
    public const string Eshopworld = "ESHOPWORLD";

    /// <summary>WebInterpret.</summary>
    public const string Webinterpret = "WEBINTERPRET";

    /// <summary>Hermes.</summary>
    public const string Hermes = "HERMES";

    /// <summary>ABC Mail.</summary>
    public const string AbcMail = "ABC_MAIL";

    /// <summary>Aramex.</summary>
    public const string Aramex = "ARAMEX";

    /// <summary>Yanwen Express.</summary>
    public const string Yanwen = "YANWEN";

    /// <summary>International Bridge.</summary>
    public const string InternationalBridge = "INTERNATIONAL_BRIDGE";

    /// <summary>SFC Logistics.</summary>
    public const string SfcLogistics = "SFC_LOGISTICS";

    /// <summary>BQC Express.</summary>
    public const string BqcExpress = "BQC_EXPRESS";

    /// <summary>One World.</summary>
    public const string OneWorld = "ONE_WORLD";

    /// <summary>Registered Mail Italy.</summary>
    public const string ItRegisterMail = "IT_REGISTER_MAIL";

    /// <summary>WinIt.</summary>
    public const string Winit = "WINIT";

    /// <summary>Continental.</summary>
    public const string Continental = "CONTINENTAL";

    /// <summary>Enterprise Freight Systems (EFS).</summary>
    public const string Efs = "EFS";

    /// <summary>Pantos.</summary>
    public const string Pantos = "PANTOS";

    /// <summary>Relais Colis.</summary>
    public const string RelaisColis = "RELAIS_COLIS";

    /// <summary>DHL Express US.</summary>
    public const string UsDhlExpress = "US_DHL_EXPRESS";

    /// <summary>DHL Parcel US.</summary>
    public const string UsDhlParcel = "US_DHL_PARCEL";

    /// <summary>DHL eCommerce US.</summary>
    public const string UsDhlEcommerce = "US_DHL_ECOMMERCE";

    /// <summary>DHL Global Forwarding US.</summary>
    public const string UsDhlGlobalforwarding = "US_DHL_GLOBALFORWARDING";

    /// <summary>DHL Express UK.</summary>
    public const string UkDhlExpress = "UK_DHL_EXPRESS";

    /// <summary>DHL Parcel UK.</summary>
    public const string UkDhlParcel = "UK_DHL_PARCEL";

    /// <summary>DHL Global Forwarding UK.</summary>
    public const string UkDhlGlobalforwarding = "UK_DHL_GLOBALFORWARDING";

    /// <summary>DHL Express Canada.</summary>
    public const string CnDhlExpress = "CN_DHL_EXPRESS";

    /// <summary>DHL eCommerce China.</summary>
    public const string CnDhlEcommerce = "CN_DHL_ECOMMERCE";

    /// <summary>DHL Global Forwarding China.</summary>
    public const string CnDhlGlobalforwarding = "CN_DHL_GLOBALFORWARDING";

    /// <summary>DHL Express Germany.</summary>
    public const string DeDhlExpress = "DE_DHL_EXPRESS";

    /// <summary>DHL Parcel Germany.</summary>
    public const string DeDhlParcel = "DE_DHL_PARCEL";

    /// <summary>DHL Packet Germany.</summary>
    public const string DeDhlPacket = "DE_DHL_PACKET";

    /// <summary>DHL eCommerce Germany.</summary>
    public const string DeDhlEcommerce = "DE_DHL_ECOMMERCE";

    /// <summary>DHL Global Forwarding Germany.</summary>
    public const string DeDhlGlobalforwarding = "DE_DHL_GLOBALFORWARDING";

    /// <summary>DHL Deutschepost Germany.</summary>
    public const string DeDhlDeutschepost = "DE_DHL_DEUTSCHEPOST";

    /// <summary>DHL Express Australia.</summary>
    public const string AuDhlExpress = "AU_DHL_EXPRESS";

    /// <summary>DHL eCommerce Australia.</summary>
    public const string AuDhlEcommerce = "AU_DHL_ECOMMERCE";

    /// <summary>DHL Global Forwarding Australia.</summary>
    public const string AuDhlGlobalforwarding = "AU_DHL_GLOBALFORWARDING";

    /// <summary>DHL Express Hong Kong.</summary>
    public const string HkDhlExpress = "HK_DHL_EXPRESS";

    /// <summary>DHL eCommerce Hong Kong.</summary>
    public const string HkDhlEcommerce = "HK_DHL_ECOMMERCE";

    /// <summary>DHL Global Forwarding Hong Kong.</summary>
    public const string HkDhlGlobalforwarding = "HK_DHL_GLOBALFORWARDING";

    /// <summary>DHL Express Canada.</summary>
    public const string CaDhlExpress = "CA_DHL_EXPRESS";

    /// <summary>DHL eCommerce Canada.</summary>
    public const string CaDhlEcommerce = "CA_DHL_ECOMMERCE";

    /// <summary>DHL Global Forwarding Canada.</summary>
    public const string CaDhlGlobalforwarding = "CA_DHL_GLOBALFORWARDING";

    /// <summary>DHL Express Italy.</summary>
    public const string ItDhlExpress = "IT_DHL_EXPRESS";

    /// <summary>DHL eCommerce Italy.</summary>
    public const string ItDhlEcommerce = "IT_DHL_ECOMMERCE";

    /// <summary>DHL Global Forwarding Italy.</summary>
    public const string ItDhlGlobalforwarding = "IT_DHL_GLOBALFORWARDING";

    /// <summary>DHL Express France.</summary>
    public const string FrDhlExpress = "FR_DHL_EXPRESS";

    /// <summary>DHL Parcel France.</summary>
    public const string FrDhlParcel = "FR_DHL_PARCEL";

    /// <summary>DHL Global Forwarding France.</summary>
    public const string FrDhlGlobalforwarding = "FR_DHL_GLOBALFORWARDING";

    /// <summary>DHL Express Poland.</summary>
    public const string PlDhlExpress = "PL_DHL_EXPRESS";

    /// <summary>DHL Parcel Poland.</summary>
    public const string PlDhlParcel = "PL_DHL_PARCEL";

    /// <summary>DHL Global Forwarding Poland</summary>
    public const string PlDhlGlobalforwarding = "PL_DHL_GLOBALFORWARDING";

    /// <summary>ABC Package Express.</summary>
    public const string AbcPackage = "ABC_PACKAGE";

    /// <summary>An Post Ireland.</summary>
    public const string AnPost = "AN_POST";

    /// <summary>APC Overnight.</summary>
    public const string ApcOvernight = "APC_OVERNIGHT";

    /// <summary>ASM Tracking Spain.</summary>
    public const string AsmEs = "ASM_ES";

    /// <summary>Logistics in China.</summary>
    public const string AupostCn = "AUPOST_CN";

    /// <summary>aCommerce.</summary>
    public const string Acommmerce = "ACOMMMERCE";

    /// <summary>Adicional Logistics Portugal.</summary>
    public const string AdicionalPt = "ADICIONAL_PT";

    /// <summary>Air 21.</summary>
    public const string Air21 = "AIR_21";

    /// <summary>Airborne Express UK.</summary>
    public const string AirborneExpressUk = "AIRBORNE_EXPRESS_UK";

    /// <summary>Airpak Malaysia.</summary>
    public const string AirpakMy = "AIRPAK_MY";

    /// <summary>Airspeed.</summary>
    public const string Airspeed = "AIRSPEED";

    /// <summary>Asendia Germany.</summary>
    public const string AsendiaDe = "ASENDIA_DE";

    /// <summary>Asendia USA.</summary>
    public const string AsendiaUs = "ASENDIA_US";

    /// <summary>Australia Post.</summary>
    public const string AustraliaPost = "AUSTRALIA_POST";

    /// <summary>Toll Australia.</summary>
    public const string TollAu = "TOLL_AU";

    /// <summary>Austrian Post Express.</summary>
    public const string AustrianPostExpress = "AUSTRIAN_POST_EXPRESS";

    /// <summary>Austrian Post Registered.</summary>
    public const string AustrianPost = "AUSTRIAN_POST";

    /// <summary>B2C Europe.</summary>
    public const string BTwoCEurope = "B_TWO_C_EUROPE";

    /// <summary>Groupe Bert.</summary>
    public const string Bert = "BERT";

    /// <summary>BPost.</summary>
    public const string Bpost = "BPOST";

    /// <summary>BRT Bartolini.</summary>
    public const string BrtIt = "BRT_IT";

    /// <summary>Bluedart.</summary>
    public const string Bluedart = "BLUEDART";

    /// <summary>Bonds Couriers.</summary>
    public const string BondsCouriers = "BONDS_COURIERS";

    /// <summary>bpost International.</summary>
    public const string BpostInt = "BPOST_INT";

    /// <summary>Bulgarian Post.</summary>
    public const string BulgarianPost = "BULGARIAN_POST";

    /// <summary>CJ Logistics.</summary>
    public const string CjLogistics = "CJ_LOGISTICS";

    /// <summary>CJ Malaysia International.</summary>
    public const string CjIntMy = "CJ_INT_MY";

    /// <summary>CJ Malaysia.</summary>
    public const string CjMy = "CJ_MY";

    /// <summary>CJ Thailand.</summary>
    public const string CjTh = "CJ_TH";

    /// <summary>Canada Post.</summary>
    public const string CanadaPost = "CANADA_POST";

    /// <summary>Canpar Express.</summary>
    public const string Canpar = "CANPAR";

    /// <summary>Česká Pošta.</summary>
    public const string CeskaCz = "CESKA_CZ";

    /// <summary>Chronopost France.</summary>
    public const string ChronopostFr = "CHRONOPOST_FR";

    /// <summary>Chronopost Portugal.</summary>
    public const string ChronopostPt = "CHRONOPOST_PT";

    /// <summary>Chunghwa Post.</summary>
    public const string ChunghwaPost = "CHUNGHWA_POST";

    /// <summary>CityLink Malaysia.</summary>
    public const string CitylinkMy = "CITYLINK_MY";

    /// <summary>Coliposte.</summary>
    public const string Coliposte = "COLIPOSTE";

    /// <summary>Colis France.</summary>
    public const string Colis = "COLIS";

    /// <summary>CollectPlus.</summary>
    public const string Collectplus = "COLLECTPLUS";

    /// <summary>Correos Argentina.</summary>
    public const string CorreosAg = "CORREOS_AG";

    /// <summary>Correos Brazil.</summary>
    public const string CorreosBr = "CORREOS_BR";

    /// <summary>Correos Chile.</summary>
    public const string CorreosCl = "CORREOS_CL";

    /// <summary>Correos De Costa Rica.</summary>
    public const string CorreosCr = "CORREOS_CR";

    /// <summary>Correos De Mexico.</summary>
    public const string CorreosMx = "CORREOS_MX";

    /// <summary>Correos De Spain.</summary>
    public const string CorreosEs = "CORREOS_ES";

    /// <summary>Correos Express.</summary>
    public const string CorreosExpress = "CORREOS_EXPRESS";

    /// <summary>Courier Plus.</summary>
    public const string Courierplus = "COURIERPLUS";

    /// <summary>Courier Post.</summary>
    public const string CourierPost = "COURIER_POST";

    /// <summary>Cyprus Post.</summary>
    public const string CyprusPostCyp = "CYPRUS_POST_CYP";

    /// <summary>DB Schenker Sweden.</summary>
    public const string DbschenkerSe = "DBSCHENKER_SE";

    /// <summary>DHL Spain.</summary>
    public const string DhlEs = "DHL_ES";

    /// <summary>DHL Active Tracing.</summary>
    public const string DhlActiveTracing = "DHL_ACTIVE_TRACING";

    /// <summary>DHL Australia.</summary>
    public const string DhlAu = "DHL_AU";

    /// <summary>DHL Benelux.</summary>
    public const string DhlBenelux = "DHL_BENELUX";

    /// <summary>DHL Deutsche Post.</summary>
    public const string DhlDeutschePost = "DHL_DEUTSCHE_POST";

    /// <summary>DHL France.</summary>
    public const string DhlFr = "DHL_FR";

    /// <summary>DHL Global eCommerce.</summary>
    public const string DhlGlobalEcommerce = "DHL_GLOBAL_ECOMMERCE";

    /// <summary>DHL HonKong</summary>
    public const string DhlHk = "DHL_HK";

    /// <summary>DHL Italy.</summary>
    public const string DhlIt = "DHL_IT";

    /// <summary>DHL Japan.</summary>
    public const string DhlJp = "DHL_JP";

    /// <summary>DHL Netherlands.</summary>
    public const string DhlNl = "DHL_NL";

    /// <summary>DHL Packet.</summary>
    public const string DhlPacket = "DHL_PACKET";

    /// <summary>DHL Parcel Netherlands.</summary>
    public const string DhlParcelNl = "DHL_PARCEL_NL";

    /// <summary>DHL Parcel Spain.</summary>
    public const string DhlParcelEs = "DHL_PARCEL_ES";

    /// <summary>DHL Poland.</summary>
    public const string DhlPl = "DHL_PL";

    /// <summary>DHL Singapore.</summary>
    public const string DhlSg = "DHL_SG";

    /// <summary>DHL UK.</summary>
    public const string DhlUk = "DHL_UK";

    /// <summary>DHL eCommerce Asia.</summary>
    public const string DhlGlobalMailAsia = "DHL_GLOBAL_MAIL_ASIA";

    /// <summary>DHL eCommerce US.</summary>
    public const string DhlGlobalMail = "DHL_GLOBAL_MAIL";

    /// <summary>DHL Austria.</summary>
    public const string DhlAt = "DHL_AT";

    /// <summary>DPD Delistrack.</summary>
    public const string DpdDelistrack = "DPD_DELISTRACK";

    /// <summary>DPD France.</summary>
    public const string DpdFr = "DPD_FR";

    /// <summary>DPD Germany.</summary>
    public const string DpdDe = "DPD_DE";

    /// <summary>DPD Hong Kong.</summary>
    public const string DpdHk = "DPD_HK";

    /// <summary>DPD Ireland.</summary>
    public const string DpdIr = "DPD_IR";

    /// <summary>DPD Local Reference.</summary>
    public const string DpdLocalRef = "DPD_LOCAL_REF";

    /// <summary>DPD Local.</summary>
    public const string DpdLocal = "DPD_LOCAL";

    /// <summary>DPD Poland.</summary>
    public const string DpdPl = "DPD_PL";

    /// <summary>DPD Romania.</summary>
    public const string DpdRo = "DPD_RO";

    /// <summary>DPD Russia.</summary>
    public const string DpdRu = "DPD_RU";

    /// <summary>DPD UK.</summary>
    public const string DpdUk = "DPD_UK";

    /// <summary>DTDC Express Global.</summary>
    public const string DtdcExpress = "DTDC_EXPRESS";

    /// <summary>DTDC India.</summary>
    public const string DtdcIn = "DTDC_IN";

    /// <summary>Dawn Wing.</summary>
    public const string DawnWing = "DAWN_WING";

    /// <summary>Delhivery India.</summary>
    public const string DelhiveryIn = "DELHIVERY_IN";

    /// <summary>Deltec Germany.</summary>
    public const string DeltecDe = "DELTEC_DE";

    /// <summary>Deltec UK.</summary>
    public const string DeltecUk = "DELTEC_UK";

    /// <summary>Deutsche Post.</summary>
    public const string DeutscheDe = "DEUTSCHE_DE";

    /// <summary>Direct Link Sweden.</summary>
    public const string DirectlinkSe = "DIRECTLINK_SE";

    /// <summary>Directlog.</summary>
    public const string DirectlogBr = "DIRECTLOG_BR";

    /// <summary>Dotzot.</summary>
    public const string Dotzot = "DOTZOT";

    /// <summary>EC China.</summary>
    public const string EcCn = "EC_CN";

    /// <summary>ELTA Greece.</summary>
    public const string EltaGr = "ELTA_GR";

    /// <summary>EMPS China.</summary>
    public const string EmpsCn = "EMPS_CN";

    /// <summary>EMS China.</summary>
    public const string EmsCn = "EMS_CN";

    /// <summary>Ecargo.</summary>
    public const string Ecargo = "ECARGO";

    /// <summary>Emirates Post.</summary>
    public const string EmiratesPost = "EMIRATES_POST";

    /// <summary>Ensenda USA.</summary>
    public const string Ensenda = "ENSENDA";

    /// <summary>Estafeta.</summary>
    public const string Estafeta = "ESTAFETA";

    /// <summary>Estes.</summary>
    public const string Estes = "ESTES";

    /// <summary>FERCAM Logistics &amp; Transport.</summary>
    public const string FercamIt = "FERCAM_IT";

    /// <summary>FLYT Express.</summary>
    public const string FlytExpress = "FLYT_EXPRESS";

    /// <summary>FastTrack Thailand.</summary>
    public const string Fastrack = "FASTRACK";

    /// <summary>Fastway USA.</summary>
    public const string FastwayUs = "FASTWAY_US";

    /// <summary>Fastway South Africa.</summary>
    public const string FastwayZa = "FASTWAY_ZA";

    /// <summary>Fastway UK.</summary>
    public const string FastwayUk = "FASTWAY_UK";

    /// <summary>Fastway Australia.</summary>
    public const string FastwayAu = "FASTWAY_AU";

    /// <summary>First Logistics.</summary>
    public const string FirstLogisitcs = "FIRST_LOGISITCS";

    /// <summary>4PX Express.</summary>
    public const string FourPxExpress = "FOUR_PX_EXPRESS";

    /// <summary>GEODIS - Distribution &amp; Express.</summary>
    public const string Geodis = "GEODIS";

    /// <summary>GLS Czech Republic.</summary>
    public const string GlsCz = "GLS_CZ";

    /// <summary>GLS France.</summary>
    public const string GlsFr = "GLS_FR";

    /// <summary>GLS Germany.</summary>
    public const string GlsDe = "GLS_DE";

    /// <summary>GLS Italy.</summary>
    public const string GlsIt = "GLS_IT";

    /// <summary>GLS Netherlands.</summary>
    public const string GlsNl = "GLS_NL";

    /// <summary>GLS Spain.</summary>
    public const string GlsEs = "GLS_ES";

    /// <summary>GLS.</summary>
    public const string Gls = "GLS";

    /// <summary>Parcel Monitor Greece.</summary>
    public const string AcsGr = "ACS_GR";

    /// <summary>Geniki Greece.</summary>
    public const string GenikiGr = "GENIKI_GR";

    /// <summary>Globegistics USA.</summary>
    public const string Globegistics = "GLOBEGISTICS";

    /// <summary>Greyhound.</summary>
    public const string Greyhound = "GREYHOUND";

    /// <summary>Hermes Germany.</summary>
    public const string HermesDe = "HERMES_DE";

    /// <summary>HermesWorld UK.</summary>
    public const string HermesworldUk = "HERMESWORLD_UK";

    /// <summary>Hong Kong Post.</summary>
    public const string HkPost = "HK_POST";

    /// <summary>Hrvatska Pošta.</summary>
    public const string HrvatskaHr = "HRVATSKA_HR";

    /// <summary>Huahan Express.</summary>
    public const string HuahanExpress = "HUAHAN_EXPRESS";

    /// <summary>IMX France.</summary>
    public const string Imx = "IMX";

    /// <summary>ITIS International Courier Tracking.</summary>
    public const string Itis = "ITIS";

    /// <summary>India Post.</summary>
    public const string IndiaPost = "INDIA_POST";

    /// <summary>Interlink Express.</summary>
    public const string Interlink = "INTERLINK";

    /// <summary>International Seur.</summary>
    public const string IntSeur = "INT_SEUR";

    /// <summary>International Seur.</summary>
    public const string IntSuer = "INT_SUER";

    /// <summary>Israel Post.</summary>
    public const string IsraelPost = "ISRAEL_POST";

    /// <summary>JNE Indonesia.</summary>
    public const string JneIdn = "JNE_IDN";

    /// <summary>Jam Express.</summary>
    public const string JamexpressPh = "JAMEXPRESS_PH";

    /// <summary>Japan Post.</summary>
    public const string JapanPost = "JAPAN_POST";

    /// <summary>Japan Post.</summary>
    public const string JpPost = "JP_POST";

    /// <summary>Jet Ship Malaysia.</summary>
    public const string JetshipMy = "JETSHIP_MY";

    /// <summary>JetShip Singapore.</summary>
    public const string JetshipSg = "JETSHIP_SG";

    /// <summary>Kerry Express Vietnam.</summary>
    public const string KerryExpressVn = "KERRY_EXPRESS_VN";

    /// <summary>Kerry Express Hong Kong.</summary>
    public const string KerryExpressHk = "KERRY_EXPRESS_HK";

    /// <summary>Kerry Express Thailand.</summary>
    public const string KerryExpressTh = "KERRY_EXPRESS_TH";

    /// <summary>Kiala.</summary>
    public const string Kiala = "KIALA";

    /// <summary>Korea Post.</summary>
    public const string KoreaPost = "KOREA_POST";

    /// <summary>CJ Logistics Korea.</summary>
    public const string CjKr = "CJ_KR";

    /// <summary>LA Poste.</summary>
    public const string Laposte = "LAPOSTE";

    /// <summary>LBC Express.</summary>
    public const string LbcPh = "LBC_PH";

    /// <summary>Lietuvos Pastas.</summary>
    public const string LietuvosLt = "LIETUVOS_LT";

    /// <summary>Lion Parcel.</summary>
    public const string LionParcel = "LION_PARCEL";

    /// <summary>Logistics Worldwide Hong Kong.</summary>
    public const string LogisticsworldwideHk = "LOGISTICSWORLDWIDE_HK";

    /// <summary>Logistics Worldwide Korea.</summary>
    public const string LogisticsworldwideKr = "LOGISTICSWORLDWIDE_KR";

    /// <summary>Logistics Worldwide Malaysia.</summary>
    public const string LogisticsworldwideMy = "LOGISTICSWORLDWIDE_MY";

    /// <summary>Loomis.</summary>
    public const string Loomis = "LOOMIS";

    /// <summary>Mondial Relay.</summary>
    public const string Mondial = "MONDIAL";

    /// <summary>Magyar Posta.</summary>
    public const string MagyarHu = "MAGYAR_HU";

    /// <summary>Pos Malaysia Berhad.</summary>
    public const string MalaysiaPost = "MALAYSIA_POST";

    /// <summary>Masterlink.</summary>
    public const string Masterlink = "MASTERLINK";

    /// <summary>Mexico Aeroflash.</summary>
    public const string Aeroflash = "AEROFLASH";

    /// <summary>Mexico Redpack.</summary>
    public const string Redpack = "REDPACK";

    /// <summary>Mexico Senda Express.</summary>
    public const string SendaMx = "SENDA_MX";

    /// <summary>Mondial Belgium.</summary>
    public const string MondialBe = "MONDIAL_BE";

    /// <summary>MyHermes UK.</summary>
    public const string Myhermes = "MYHERMES";

    /// <summary>Nacex Spain.</summary>
    public const string NacexEs = "NACEX_ES";

    /// <summary>Nationwide Carrier and Logistics Services.</summary>
    public const string Nationwide = "NATIONWIDE";

    /// <summary>New Zealand Post.</summary>
    public const string NzPost = "NZ_POST";

    /// <summary>Nigerian Postal Service.</summary>
    public const string NipostNg = "NIPOST_NG";

    /// <summary>Nightline UK.</summary>
    public const string NightlineUk = "NIGHTLINE_UK";

    /// <summary>Ninjavan Philippines.</summary>
    public const string NinjavanPh = "NINJAVAN_PH";

    /// <summary>Ninjavan Singapore.</summary>
    public const string NinjavanSg = "NINJAVAN_SG";

    /// <summary>Nova Poshta International.</summary>
    public const string NovaPoshtaInt = "NOVA_POSHTA_INT";

    /// <summary>Nova Poshta.</summary>
    public const string NovaPoshta = "NOVA_POSHTA";

    /// <summary>OCA Argentina.</summary>
    public const string OcaAr = "OCA_AR";

    /// <summary>OnTrac.</summary>
    public const string Ontrac = "ONTRAC";

    /// <summary>PTT Posta.</summary>
    public const string PttPost = "PTT_POST";

    /// <summary>Pandu Logistics.</summary>
    public const string Pandu = "PANDU";

    /// <summary>Parcel Post Singapore.</summary>
    public const string ParcelpostSg = "PARCELPOST_SG";

    /// <summary>Poczta Polska.</summary>
    public const string PocztaPolska = "POCZTA_POLSKA";

    /// <summary>Pocztex.</summary>
    public const string Pocztex = "POCZTEX";

    /// <summary>CTT Expresso Portugal.</summary>
    public const string CttPt = "CTT_PT";

    /// <summary>Seur Portugal.</summary>
    public const string SeurPt = "SEUR_PT";

    /// <summary>Pos Indonesia Domestic.</summary>
    public const string PosId = "POS_ID";

    /// <summary>Pos Indonesia International.</summary>
    public const string PosInt = "POS_INT";

    /// <summary>Koninklijke PostNL.</summary>
    public const string PostnlInt3S = "POSTNL_INT_3_S";

    /// <summary>PostNL.</summary>
    public const string Postnl = "POSTNL";

    /// <summary>PostNl International.</summary>
    public const string PostnlInt = "POSTNL_INT";

    /// <summary>PostNord Logistics Denmark.</summary>
    public const string PostnordLogisticsDk = "POSTNORD_LOGISTICS_DK";

    /// <summary>PostNord Logistics Sweden.</summary>
    public const string PostnordLogisticsSe = "POSTNORD_LOGISTICS_SE";

    /// <summary>PostNord Logistics.</summary>
    public const string PostnordLogisticsGlobal = "POSTNORD_LOGISTICS_GLOBAL";

    /// <summary>Posta Romana.</summary>
    public const string PostaRo = "POSTA_RO";

    /// <summary>Poste Italiane.</summary>
    public const string PosteItaliane = "POSTE_ITALIANE";

    /// <summary>Posten Norge.</summary>
    public const string PostenNorge = "POSTEN_NORGE";

    /// <summary>Professional Couriers.</summary>
    public const string ProfessionalCouriers = "PROFESSIONAL_COURIERS";

    /// <summary>RAF Philippines.</summary>
    public const string RafPh = "RAF_PH";

    /// <summary>RL Carriers.</summary>
    public const string RlUs = "RL_US";

    /// <summary>RPD2man Deliveries.</summary>
    public const string Rpd2Man = "RPD_2_MAN";

    /// <summary>RPX Indonesia.</summary>
    public const string RpxId = "RPX_ID";

    /// <summary>Red Express.</summary>
    public const string Redexpress = "REDEXPRESS";

    /// <summary>Redur Spain.</summary>
    public const string RedurEs = "REDUR_ES";

    /// <summary>Registered Mail Italy.</summary>
    public const string RegisterMailIt = "REGISTER_MAIL_IT";

    /// <summary>Relais Colis.</summary>
    public const string RelaisColisFr = "RELAIS_COLIS_FR";

    /// <summary>Rocket Parcel International.</summary>
    public const string RocketParcel = "ROCKET_PARCEL";

    /// <summary>SDA Italy.</summary>
    public const string SdaIt = "SDA_IT";

    /// <summary>SF Express.</summary>
    public const string SfExpress = "SF_EXPRESS";

    /// <summary>SFC Express.</summary>
    public const string SfcExpress = "SFC_EXPRESS";

    /// <summary>SGT Corriere Espresso.</summary>
    public const string SgtIt = "SGT_IT";

    /// <summary>SRE Korea.</summary>
    public const string SreKorea = "SRE_KOREA";

    /// <summary>Sagawa.</summary>
    public const string Sagawa = "SAGAWA";

    /// <summary>Sagawa.</summary>
    public const string SagawaJp = "SAGAWA_JP";

    /// <summary>Serbia Post.</summary>
    public const string PostSerbiaCs = "POST_SERBIA_CS";

    /// <summary>Singapore Post.</summary>
    public const string Singpost = "SINGPOST";

    /// <summary>Siodemka.</summary>
    public const string Siodemka = "SIODEMKA";

    /// <summary>SkyNet Worldwide Express.</summary>
    public const string SkynetWorldwide = "SKYNET_WORLDWIDE";

    /// <summary>Skynet Malaysia.</summary>
    public const string SkynetMy = "SKYNET_MY";

    /// <summary>SkyNet Worldwide Express Dubai, UAE.</summary>
    public const string SkynetUae = "SKYNET_UAE";

    /// <summary>SkyNet Worldwide Express UK.</summary>
    public const string SkynetUk = "SKYNET_UK";

    /// <summary>Seur Spain.</summary>
    public const string SeurEs = "SEUR_ES";

    /// <summary>Star Track Express.</summary>
    public const string StartrackExpress = "STARTRACK_EXPRESS";

    /// <summary>Star Track.</summary>
    public const string Startrack = "STARTRACK";

    /// <summary>Swiss Post.</summary>
    public const string SwissPost = "SWISS_POST";

    /// <summary>TNT Australia.</summary>
    public const string TntAu = "TNT_AU";

    /// <summary>TNT China.</summary>
    public const string TntCn = "TNT_CN";

    /// <summary>TNT Click Italy.</summary>
    public const string TntClickIt = "TNT_CLICK_IT";

    /// <summary>TNT France.</summary>
    public const string TntFr = "TNT_FR";

    /// <summary>TNT Germany.</summary>
    public const string TntDe = "TNT_DE";

    /// <summary>TNT Italy.</summary>
    public const string TntIt = "TNT_IT";

    /// <summary>TNT Japan.</summary>
    public const string TntJp = "TNT_JP";

    /// <summary>TNT Netherlands.</summary>
    public const string TntNl = "TNT_NL";

    /// <summary>TNT Poland.</summary>
    public const string TntPl = "TNT_PL";

    /// <summary>TNT Spain.</summary>
    public const string TntEs = "TNT_ES";

    /// <summary>TNT UK.</summary>
    public const string TntUk = "TNT_UK";

    /// <summary>TPG International &amp; Domestic Express.</summary>
    public const string Tpg = "TPG";

    /// <summary>Taiwan Post.</summary>
    public const string TaiwanPostTw = "TAIWAN_POST_TW";

    /// <summary>TA-Q-BIN Parcel Hong Kong.</summary>
    public const string TaqbinHk = "TAQBIN_HK";

    /// <summary>TA-Q-BIN Parcel Malaysia.</summary>
    public const string TaqbinMy = "TAQBIN_MY";

    /// <summary>TA-Q-BIN Parcel Singapore.</summary>
    public const string TaqbinSg = "TAQBIN_SG";

    /// <summary>TaxiPost.</summary>
    public const string Taxipost = "TAXIPOST";

    /// <summary>Teliway.</summary>
    public const string Teliway = "TELIWAY";

    /// <summary>Thailand Post.</summary>
    public const string ThailandPost = "THAILAND_POST";

    /// <summary>The Courier Guy.</summary>
    public const string TheCourierGuy = "THE_COURIER_GUY";

    /// <summary>Tiki.</summary>
    public const string TikiId = "TIKI_ID";

    /// <summary>Toll IPEC.</summary>
    public const string TollIpec = "TOLL_IPEC";

    /// <summary>2GO.</summary>
    public const string TwoGo = "TWO_GO";

    /// <summary>Transmission Netherlands.</summary>
    public const string Transmission = "TRANSMISSION";

    /// <summary>UK Mail.</summary>
    public const string UkMail = "UK_MAIL";

    /// <summary>UPS Mail Innovations.</summary>
    public const string UpsMi = "UPS_MI";

    /// <summary>Vietnam Post.</summary>
    public const string VietnamPost = "VIETNAM_POST";

    /// <summary>Wahana Express Indonesia.</summary>
    public const string WahanaId = "WAHANA_ID";

    /// <summary>Xend Express.</summary>
    public const string XendExpressPh = "XEND_EXPRESS_PH";

    /// <summary>Xpress Bees.</summary>
    public const string Xpressbees = "XPRESSBEES";

    /// <summary>Yamato Japan.</summary>
    public const string Yamato = "YAMATO";

    /// <summary>Yanwen China.</summary>
    public const string YanwenCn = "YANWEN_CN";

    /// <summary>Yodel.</summary>
    public const string Yodel = "YODEL";

    /// <summary>UPS Canada.</summary>
    public const string UpsCanada = "UPS_CANADA";

    /// <summary>UPS Mail Innovations.</summary>
    public const string UpsMailInnovations = "UPS_MAIL_INNOVATIONS";

    /// <summary>Deltec Germany.</summary>
    public const string DeDeltec = "DE_DELTEC";

    /// <summary>International Seur Germany.</summary>
    public const string DeInternationalseur = "DE_INTERNATIONALSEUR";

    /// <summary>DPD France.</summary>
    public const string FrDpd = "FR_DPD";

    /// <summary>IMX France.</summary>
    public const string FrImx = "FR_IMX";

    /// <summary>IMX Italy.</summary>
    public const string ItImx = "IT_IMX";

    /// <summary>DTDC Australia.</summary>
    public const string AuDtdc = "AU_DTDC";

    /// <summary>Sendle Australia.</summary>
    public const string AuSendle = "AU_SENDLE";

    /// <summary>Skynet Australia.</summary>
    public const string AuSkynet = "AU_SKYNET";

    /// <summary>General Logistics Systems (GLS) Spain.</summary>
    public const string EsGls = "ES_GLS";

    /// <summary>Seur International Spain.</summary>
    public const string EsInternationalseur = "ES_INTERNATIONALSEUR";

    /// <summary>IMX Spain.</summary>
    public const string EsImx = "ES_IMX";

    /// <summary>Huahan Express China.</summary>
    public const string CnHuahanexpress = "CN_HUAHANEXPRESS";

    /// <summary>Local Pickup.</summary>
    public const string LocalPickup = "LOCAL_PICKUP";

    /// <summary>DPEX Worldwide Hong Kong.</summary>
    public const string HkDpex = "HK_DPEX";

    /// <summary>Kerry Express Hong Kong.</summary>
    public const string HkKerryexpress = "HK_KERRYEXPRESS";

    /// <summary>Logistics Worldwide Express Hong Kong.</summary>
    public const string HkLogisticsworldwideexpress = "HK_LOGISTICSWORLDWIDEEXPRESS";

    /// <summary>RPX Hong Kong.</summary>
    public const string HkRpx = "HK_RPX";

    /// <summary>Spreadel Hong Kong.</summary>
    public const string HkSpreadel = "HK_SPREADEL";

    /// <summary>Spreadel IN.</summary>
    public const string InSpreadel = "IN_SPREADEL";

    /// <summary>CJ Thailand.</summary>
    public const string ThCj = "TH_CJ";

    /// <summary>Logistics Worldwide Korea.</summary>
    public const string KrLogisticsworldwide = "KR_LOGISTICSWORLDWIDE";

    /// <summary>DHL Austria.</summary>
    public const string AtDhl = "AT_DHL";

    /// <summary>IMX Belgium.</summary>
    public const string BeImx = "BE_IMX";

    /// <summary>Logistics Worldwide Malaysia.</summary>
    public const string MyLogisticsworldwide = "MY_LOGISTICSWORLDWIDE";

    /// <summary>Jetship Malaysia.</summary>
    public const string MyJetship = "MY_JETSHIP";

    /// <summary>DHL Singapore.</summary>
    public const string SgDhl = "SG_DHL";

    /// <summary>Spreadel Singapore.</summary>
    public const string SgSpreadel = "SG_SPREADEL";

    /// <summary>Romanian Post.</summary>
    public const string Postaromana = "POSTAROMANA";

    /// <summary>Purolator US.</summary>
    public const string UsPurolator = "US_PUROLATOR";

    /// <summary>Fastway US.</summary>
    public const string UsFastway = "US_FASTWAY";

    /// <summary>Chronopost.</summary>
    public const string Chronopost = "CHRONOPOST";

    /// <summary>Correos de Espana.</summary>
    public const string CorreosDeEspana = "CORREOS_DE_ESPANA";

    /// <summary>Deutsche Post DHL.</summary>
    public const string DeutschePostDhl = "DEUTSCHE_POST_DHL";

    /// <summary>Posteitaliane.</summary>
    public const string EboostSda = "EBOOST_SDA";

    /// <summary>Hong Kong Post.</summary>
    public const string HongkongPost = "HONGKONG_POST";

    /// <summary>Intangible Digital Services.</summary>
    public const string IntangibleDigitalServices = "INTANGIBLE_DIGITAL_SERVICES";

    /// <summary>La Poste.</summary>
    public const string LaPoste = "LA_POSTE";

    /// <summary>La Poste Suivi.</summary>
    public const string LaPosteSuivi = "LA_POSTE_SUIVI";

    /// <summary>Yamato Transport Co..</summary>
    public const string NekoYamatoUnyuu = "NEKO_YAMATO_UNYUU";

    /// <summary>Nippon Express.</summary>
    public const string NittsuPelicanBin = "NITTSU_PELICAN_BIN";

    /// <summary>Posteitaliane.</summary>
    public const string PosteItalia = "POSTE_ITALIA";

    /// <summary>Sagawa Express Co..</summary>
    public const string SagawaKyuuBin = "SAGAWA_KYUU_BIN";

    /// <summary>Star Track Express.</summary>
    public const string StarTrackExpress = "STAR_TRACK_EXPRESS";

    /// <summary>DTDC US.</summary>
    public const string UsDtdc = "US_DTDC";

    /// <summary>Star Track US.</summary>
    public const string UsStartrack = "US_STARTRACK";

    /// <summary>Israel Post.</summary>
    public const string IsrIsraelPost = "ISR_ISRAEL_POST";

    /// <summary>Mondial Belgium.</summary>
    public const string BeMondial = "BE_MONDIAL";

    /// <summary>B2C Europe.</summary>
    public const string B2Ceurope = "B_2_CEUROPE";

    /// <summary>2GO Shipping Philippines.</summary>
    public const string Phl2Go = "PHL_2_GO";

    /// <summary>Air 21 Philippines.</summary>
    public const string PhlAir21 = "PHL_AIR_21";

    /// <summary>Internationational Seur Spanish Portugal.</summary>
    public const string PtSpanishSeur = "PT_SPANISH_SEUR";

    /// <summary>Seur Spain.</summary>
    public const string EsSpanishSeur = "ES_SPANISH_SEUR";

    /// <summary>DPEX Worldwide Singapore.</summary>
    public const string SgDpex = "SG_DPEX";

    /// <summary>IMX Switzerland.</summary>
    public const string ChImx = "CH_IMX";

    /// <summary>DHLG.</summary>
    public const string Dhlg = "DHLG";

    /// <summary>Ruston</summary>
    public const string Ruston = "RUSTON";

    /// <summary>Mikropakket</summary>
    public const string Mikropakket = "MIKROPAKKET";

    /// <summary>Xpost.ph</summary>
    public const string Xpost = "XPOST";

    /// <summary>Pan-Asia International</summary>
    public const string PanAsia = "PAN_ASIA";

    /// <summary>PARCEL ONE</summary>
    public const string Parcelone = "PARCELONE";

    /// <summary>Spee-Dee Delivery</summary>
    public const string Speedee = "SPEEDEE";

    /// <summary>Venipak</summary>
    public const string Venipak = "VENIPAK";

    /// <summary>Croshot</summary>
    public const string Croshot = "CROSHOT";

    /// <summary>SHREE NANDAN COURIER</summary>
    public const string Shreenandancourier = "SHREENANDANCOURIER";

    /// <summary>ePost Global</summary>
    public const string EpstGlbl = "EPST_GLBL";

    /// <summary>Newgistics</summary>
    public const string Newgistics = "NEWGISTICS";

    /// <summary>Post of Slovenia</summary>
    public const string PostSlovenia = "POST_SLOVENIA";

    /// <summary>Jersey Post</summary>
    public const string JerseyPost = "JERSEY_POST";

    /// <summary>WMG Delivery</summary>
    public const string Wmg = "WMG";

    /// <summary>Bombino Express Pvt</summary>
    public const string Bombinoexp = "BOMBINOEXP";

    /// <summary>XQ Express</summary>
    public const string XqExpress = "XQ_EXPRESS";

    /// <summary>Furdeco</summary>
    public const string Furdeco = "FURDECO";

    /// <summary>Legion Express</summary>
    public const string LegionExpress = "LEGION_EXPRESS";

    /// <summary>YDH express</summary>
    public const string YdhExpress = "YDH_EXPRESS";

    /// <summary>LHT Express</summary>
    public const string LhtExpress = "LHT_EXPRESS";

    /// <summary>South African Post Office</summary>
    public const string SouthAfricanPostOffice = "SOUTH_AFRICAN_POST_OFFICE";

    /// <summary>Grupo ampm</summary>
    public const string Grupo = "GRUPO";

    /// <summary>SPOTON Logistics Pvt Ltd</summary>
    public const string Spoton = "SPOTON";

    /// <summary>Dimerco Express Group</summary>
    public const string Dimerco = "DIMERCO";

    /// <summary>Interparcel UK</summary>
    public const string InterparcelUk = "INTERPARCEL_UK";

    /// <summary>AB Custom Group</summary>
    public const string Abcustom = "ABCUSTOM";

    /// <summary>deliverE</summary>
    public const string IndDelivree = "IND_DELIVREE";

    /// <summary>ABF Freight</summary>
    public const string GlobalAbf = "GLOBAL_ABF";

    /// <summary>Best Express</summary>
    public const string CnBestexpress = "CN_BESTEXPRESS";

    /// <summary>DX (SFTP)</summary>
    public const string DxSftp = "DX_SFTP";

    /// <summary>PICK UPP</summary>
    public const string PickuppMys = "PICKUPP_MYS";

    /// <summary>Xpert Delivery</summary>
    public const string XpertDelivery = "XPERT_DELIVERY";

    /// <summary>FMX</summary>
    public const string Fmx = "FMX";

    /// <summary>Hellmann Worldwide Logistics</summary>
    public const string Hellmann = "HELLMANN";

    /// <summary>DHl (Reference number)</summary>
    public const string DhlRefr = "DHL_REFR";

    /// <summary>Ship It Asia</summary>
    public const string ShipItAsia = "SHIP_IT_ASIA";

    /// <summary>Kerry eCommerce</summary>
    public const string KerryEcommerce = "KERRY_ECOMMERCE";

    /// <summary>Gojek</summary>
    public const string Gojek = "GOJEK";

    /// <summary>Frete Rapido</summary>
    public const string Freterapido = "FRETERAPIDO";

    /// <summary>Yodel International</summary>
    public const string YodelIntnl = "YODEL_INTNL";

    /// <summary>CFL Logistics</summary>
    public const string CflLogistics = "CFL_LOGISTICS";

    /// <summary>Pitney Bowes</summary>
    public const string PitneyBowes = "PITNEY_BOWES";

    /// <summary>Specialised Freight</summary>
    public const string ZaSpecialisedFreight = "ZA_SPECIALISED_FREIGHT";

    /// <summary>Janco Ecommerce</summary>
    public const string Janco = "JANCO";

    /// <summary>Xpressen courier</summary>
    public const string XpressenDk = "XPRESSEN_DK";

    /// <summary>YTO Express</summary>
    public const string Yto = "YTO";

    /// <summary>RPD2man Deliveries</summary>
    public const string Rpd2man = "RPD2MAN";

    /// <summary>Spanish Seur API</summary>
    public const string SeurSpApi = "SEUR_SP_API";

    /// <summary>DELIVERYONTIME LOGISTICS PVT LTD</summary>
    public const string Deliveryontime = "DELIVERYONTIME";

    /// <summary>Wise Express</summary>
    public const string WiseExpress = "WISE_EXPRESS";

    /// <summary>JINSUNG TRADING</summary>
    public const string Jinsung = "JINSUNG";

    /// <summary>J&amp;T Express Vietnam</summary>
    public const string JtexpressVn = "JTEXPRESS_VN";

    /// <summary>Chukou1</summary>
    public const string Chukou1 = "CHUKOU1";

    /// <summary>Trans Kargo Internasional</summary>
    public const string TransKargo = "TRANS_KARGO";

    /// <summary>FedEx International MailService</summary>
    public const string FedexIntlMlserv = "FEDEX_INTL_MLSERV";

    /// <summary>Swiship DE</summary>
    public const string SwishipDe = "SWISHIP_DE";

    /// <summary>Ivoy courier</summary>
    public const string IvoyWebhook = "IVOY_WEBHOOK";

    /// <summary>Airmee couriers</summary>
    public const string AirmeeWebhook = "AIRMEE_WEBHOOK";

    /// <summary>VAMOX</summary>
    public const string Vamox = "VAMOX";

    /// <summary>FirstMile</summary>
    public const string Firstmile = "FIRSTMILE";

    /// <summary>AMS Group</summary>
    public const string AmsGrp = "AMS_GRP";

    /// <summary>Fastway Ireland</summary>
    public const string FastwayIr = "FASTWAY_IR";

    /// <summary>Hua Han Logistics</summary>
    public const string HhExp = "HH_EXP";

    /// <summary>HR Parcel</summary>
    public const string Hrparcel = "HRPARCEL";

    /// <summary>Mypostonline</summary>
    public const string MysMypostOnline = "MYS_MYPOST_ONLINE";

    /// <summary>GESWL Express</summary>
    public const string Geswl = "GESWL";

    /// <summary>Blue Star</summary>
    public const string Bluestar = "BLUESTAR";

    /// <summary>TIPSA courier</summary>
    public const string Tipsa = "TIPSA";

    /// <summary>CDEK TR</summary>
    public const string CdekTr = "CDEK_TR";

    /// <summary>KGM Hub</summary>
    public const string Kgmhub = "KGMHUB";

    /// <summary>Internet Express</summary>
    public const string Intexpress = "INTEXPRESS";

    /// <summary>Innovel courier</summary>
    public const string Descartes = "DESCARTES";

    /// <summary>Overseas Express</summary>
    public const string OverseExp = "OVERSE_EXP";

    /// <summary>One click delivery services</summary>
    public const string Oneclick = "ONECLICK";

    /// <summary>Roadbull Logistics</summary>
    public const string RoadrunnerFreight = "ROADRUNNER_FREIGHT";

    /// <summary>GLS Croatia</summary>
    public const string GlsCrotia = "GLS_CROTIA";

    /// <summary>tourline</summary>
    public const string Tourline = "TOURLINE";

    /// <summary>MRW courier</summary>
    public const string MrwFtp = "MRW_FTP";

    /// <summary>B&amp;H Worldwide</summary>
    public const string BhWorldwide = "BH_WORLDWIDE";

    /// <summary>Blue Express</summary>
    public const string Bluex = "BLUEX";

    /// <summary>Daylight Transport</summary>
    public const string Dylt = "DYLT";

    /// <summary>OCS ANA Group</summary>
    public const string Ocs = "OCS";

    /// <summary>yingnuo logistics</summary>
    public const string YingnuoLogistics = "YINGNUO_LOGISTICS";

    /// <summary>Sin Global Express</summary>
    public const string SinGlbl = "SIN_GLBL";

    /// <summary>Tuffnells Parcels Express- Reference</summary>
    public const string TuffnellsReference = "TUFFNELLS_REFERENCE";

    /// <summary>CJ Packet</summary>
    public const string Cjpacket = "CJPACKET";

    /// <summary>Milkman courier</summary>
    public const string Milkman = "MILKMAN";

    /// <summary>Fiege Netherlands</summary>
    public const string FiegeNl = "FIEGE_NL";

    /// <summary>ASIGNA courier</summary>
    public const string Asigna = "ASIGNA";

    /// <summary>One World Express</summary>
    public const string Oneworldexpress = "ONEWORLDEXPRESS";

    /// <summary>LTIAN EXP</summary>
    public const string Ltianexp = "LTIANEXP";

    /// <summary>KWE Global</summary>
    public const string KweGlobal = "KWE_GLOBAL";

    /// <summary>CTC Express</summary>
    public const string CtcExpress = "CTC_EXPRESS";

    /// <summary>Lao Post</summary>
    public const string LaoPost = "LAO_POST";

    /// <summary>IMX Mail</summary>
    public const string EuImx = "EU_IMX";

    /// <summary>GLS General Logistics Systems Slovakia s.r.o.</summary>
    public const string GlsSlov = "GLS_SLOV";

    /// <summary>Amazon Shipping</summary>
    public const string Amazon = "AMAZON";

    /// <summary>Morelink</summary>
    public const string MoreLink = "MORE_LINK";

    /// <summary>JX courier</summary>
    public const string Jx = "JX";

    /// <summary>Malaysia Post EMS / Pos Laju</summary>
    public const string MysEms = "MYS_EMS";

    /// <summary>Easy Mail</summary>
    public const string EasyMail = "EASY_MAIL";

    /// <summary>A Duie Pyle</summary>
    public const string Aduiepyle = "ADUIEPYLE";

    /// <summary>Panther</summary>
    public const string GbPanther = "GB_PANTHER";

    /// <summary>Detrack</summary>
    public const string SgDetrack = "SG_DETRACK";

    /// <summary>Expresssale</summary>
    public const string Expresssale = "EXPRESSSALE";

    /// <summary>GLS Logistic Systems Canada Ltd./Dicom</summary>
    public const string Dicom = "DICOM";

    /// <summary>Matdespatch</summary>
    public const string Matdespatch = "MATDESPATCH";

    /// <summary>Trunkrs courier</summary>
    public const string TrunkrsWebhook = "TRUNKRS_WEBHOOK";

    /// <summary>West Bank Courier</summary>
    public const string WestbankCourier = "WESTBANK_COURIER";

    /// <summary>MBW Courier Inc.</summary>
    public const string Mbw = "MBW";

    /// <summary>Cambodia Post</summary>
    public const string KhmCambodiaPost = "KHM_CAMBODIA_POST";

    /// <summary>FedEx Cross Border</summary>
    public const string FedexCrossborder = "FEDEX_CROSSBORDER";

    /// <summary>Janio Asia</summary>
    public const string Janio = "JANIO";

    /// <summary>Sinotrans</summary>
    public const string Sinotrans = "SINOTRANS";

    /// <summary>BRT Bartolini(Parcel ID)</summary>
    public const string BrtItParcelid = "BRT_IT_PARCELID";

    /// <summary>A1Post</summary>
    public const string A1post = "A1POST";

    /// <summary>DHL Supply Chain APAC</summary>
    public const string DhlSupplyChain = "DHL_SUPPLY_CHAIN";

    /// <summary>Tazmanian Freight Systems</summary>
    public const string TazmanianFreight = "TAZMANIAN_FREIGHT";

    /// <summary>TopYou</summary>
    public const string Topyou = "TOPYOU";

    /// <summary>PAL Express Limited</summary>
    public const string Palexpress = "PALEXPRESS";

    /// <summary>Saia LTL Freight</summary>
    public const string SaiaFreight = "SAIA_FREIGHT";

    /// <summary>WeDo Logistics</summary>
    public const string CnWedo = "CN_WEDO";

    /// <summary>Fulfillme</summary>
    public const string Fulfillme = "FULFILLME";

    /// <summary>Qxpress</summary>
    public const string SgQxpress = "SG_QXPRESS";

    /// <summary>UPS Reference</summary>
    public const string UpsReference = "UPS_REFERENCE";

    /// <summary>Nhans Solutions</summary>
    public const string NhansSolutions = "NHANS_SOLUTIONS";

    /// <summary>Caribou</summary>
    public const string Caribou = "CARIBOU";

    /// <summary>Locus courier</summary>
    public const string LocusWebhook = "LOCUS_WEBHOOK";

    /// <summary>DSV courier</summary>
    public const string Dsv = "DSV";

    /// <summary>GoFly</summary>
    public const string CnGofly = "CN_GOFLY";

    /// <summary>Coordinadora</summary>
    public const string Coordinadora = "COORDINADORA";

    /// <summary>P2P TrakPak</summary>
    public const string P2pTrc = "P2P_TRC";

    /// <summary>Grupo logistico Andreani</summary>
    public const string Andreani = "ANDREANI";

    /// <summary>Direct Parcels</summary>
    public const string Directparcels = "DIRECTPARCELS";

    /// <summary>Doora Logistics</summary>
    public const string Doora = "DOORA";

    /// <summary>FedEx® Poland Domestic</summary>
    public const string FedexPoland = "FEDEX_POLAND";

    /// <summary>Interparcel New Zealand</summary>
    public const string InterparcelNz = "INTERPARCEL_NZ";

    /// <summary>XDP Express Reference</summary>
    public const string XdpUkReference = "XDP_UK_REFERENCE";

    /// <summary>Etomars</summary>
    public const string Etomars = "ETOMARS";

    /// <summary>JCEX courier</summary>
    public const string CnJcex = "CN_JCEX";

    /// <summary>Ecom Express</summary>
    public const string IndEcom = "IND_ECOM";

    /// <summary>FAR international</summary>
    public const string FarInternational = "FAR_INTERNATIONAL";

    /// <summary>Envialia</summary>
    public const string EspEnvialia = "ESP_ENVIALIA";

    /// <summary>IDEX courier</summary>
    public const string Idexpress = "IDEXPRESS";

    /// <summary>GANGBAO Supplychain</summary>
    public const string Gangbao = "GANGBAO";

    /// <summary>SMSA Express</summary>
    public const string SmsaExpress = "SMSA_EXPRESS";

    /// <summary>Neway Transport</summary>
    public const string Neway = "NEWAY";

    /// <summary>DEX-I courier</summary>
    public const string DexI = "DEX_I";

    /// <summary>Designer Transport</summary>
    public const string DesignertransportWebhook = "DESIGNERTRANSPORT_WEBHOOK";

    /// <summary>Budbee courier</summary>
    public const string BudbeeWebhook = "BUDBEE_WEBHOOK";

    /// <summary>GLS Slovenia</summary>
    public const string GlsSloven = "GLS_SLOVEN";

    /// <summary>Parcelled.in</summary>
    public const string ParcelledIn = "PARCELLED_IN";

    /// <summary>Copa Airlines Courier</summary>
    public const string CopaCourier = "COPA_COURIER";

    /// <summary>GSI EXPRESS</summary>
    public const string GsiExpress = "GSI_EXPRESS";

    /// <summary>Con-way Freight</summary>
    public const string ConWay = "CON_WAY";

    /// <summary>Brouwer Transport en Logistiek</summary>
    public const string BrouwerTransport = "BROUWER_TRANSPORT";

    /// <summary>Toll New Zealand</summary>
    public const string TollNz = "TOLL_NZ";

    /// <summary>Captain Express International</summary>
    public const string Cpex = "CPEX";

    /// <summary>Echo courier</summary>
    public const string Echo = "ECHO";

    /// <summary>FedEx® Freight</summary>
    public const string FedexFr = "FEDEX_FR";

    /// <summary>Ximex Delivery Express</summary>
    public const string XdeWebhook = "XDE_WEBHOOK";

    /// <summary>Tolos courier</summary>
    public const string Tolos = "TOLOS";

    /// <summary>Border Express</summary>
    public const string Borderexpress = "BORDEREXPRESS";

    /// <summary>Giao hàng nhanh</summary>
    public const string GiaoHang = "GIAO_HANG";

    /// <summary>MailPlus (Japan)</summary>
    public const string MailplusJpn = "MAILPLUS_JPN";

    /// <summary>Geodis E-space</summary>
    public const string GeodisEspace = "GEODIS_ESPACE";

    /// <summary>TNT UK Reference</summary>
    public const string TntUkRefr = "TNT_UK_REFR";

    /// <summary>DoorDash</summary>
    public const string DoordashWebhook = "DOORDASH_WEBHOOK";

    /// <summary>KEC courier</summary>
    public const string Kec = "KEC";

    /// <summary>CJ Logistics International(Hong Kong)</summary>
    public const string CjHkInternational = "CJ_HK_INTERNATIONAL";

    /// <summary>Helthjem</summary>
    public const string Helthjem = "HELTHJEM";

    /// <summary>Courier IT</summary>
    public const string ZaCourierit = "ZA_COURIERIT";

    /// <summary>SF International</summary>
    public const string Sfb2c = "SFB2C";

    /// <summary>Freightquote by C.H. Robinson</summary>
    public const string Freightquote = "FREIGHTQUOTE";

    /// <summary>DPD France (formerly exapaq)</summary>
    public const string FrExapaq = "FR_EXAPAQ";

    /// <summary>Landmark Global Reference</summary>
    public const string LandmarkGlobalReference = "LANDMARK_GLOBAL_REFERENCE";

    /// <summary>Parcel2Go</summary>
    public const string Parcel2go = "PARCEL2GO";

    /// <summary>Delnext</summary>
    public const string Delnext = "DELNEXT";

    /// <summary>TCK Express</summary>
    public const string TckExpress = "TCK_EXPRESS";

    /// <summary>Endeavour Delivery</summary>
    public const string EndeavourDelivery = "ENDEAVOUR_DELIVERY";

    /// <summary>Nanjing Woyuan</summary>
    public const string Nanjingwoyuan = "NANJINGWOYUAN";

    /// <summary>Heppner France</summary>
    public const string HeppnerFr = "HEPPNER_FR";

    /// <summary>Pickrr</summary>
    public const string Pickrr = "PICKRR";

    /// <summary>Fonsen Logistics</summary>
    public const string Fonsen = "FONSEN";

    /// <summary>APC Overnight Consignment</summary>
    public const string ApcOvernightConnum = "APC_OVERNIGHT_CONNUM";

    /// <summary>Star Track Next Flight</summary>
    public const string StarTrackNextFlight = "STAR_TRACK_NEXT_FLIGHT";

    /// <summary>UPS Freight</summary>
    public const string UpsFreight = "UPS_FREIGHT";

    /// <summary>Shanghai Aqrum Chemical Logistics Co.Ltd</summary>
    public const string Dajin = "DAJIN";

    /// <summary>Posta Plus</summary>
    public const string PostaPlus = "POSTA_PLUS";

    /// <summary>CEVA LOGISTICS</summary>
    public const string Ceva = "CEVA";

    /// <summary>OrangeDS (Orange Distribution Solutions Inc)</summary>
    public const string OrangeDs = "ORANGE_DS";

    /// <summary>ANSERX courier</summary>
    public const string Anserx = "ANSERX";

    /// <summary>JS EXPRESS</summary>
    public const string JsExpress = "JS_EXPRESS";

    /// <summary>padtf.com</summary>
    public const string Padtf = "PADTF";

    /// <summary>GAC</summary>
    public const string Gac = "GAC";

    /// <summary>EZship</summary>
    public const string Ezship = "EZSHIP";

    /// <summary>Geis CZ</summary>
    public const string Geis = "GEIS";

    /// <summary>Sunyou Post</summary>
    public const string Sypost = "SYPOST";

    /// <summary>Amazon Shipping + Amazon MCF</summary>
    public const string AmazonShipMcf = "AMAZON_SHIP_MCF";

    /// <summary>SF Express</summary>
    public const string SfEx = "SF_EX";

    /// <summary>Yusen Logistics</summary>
    public const string Yusen = "YUSEN";

    /// <summary>MRW spain</summary>
    public const string EspMrw = "ESP_MRW";

    /// <summary>Bring</summary>
    public const string Bring = "BRING";

    /// <summary>Pago Logistics</summary>
    public const string Pago = "PAGO";

    /// <summary>AO Logistics</summary>
    public const string AoCourier = "AO_COURIER";

    /// <summary>GBA Services Ltd</summary>
    public const string Gba = "GBA";

    /// <summary>Diamond Eurogistics Limited</summary>
    public const string DiamondEurogistics = "DIAMOND_EUROGISTICS";

    /// <summary>Newegg Express</summary>
    public const string Neweggexpress = "NEWEGGEXPRESS";

    /// <summary>Lalamove</summary>
    public const string Lalamove = "LALAMOVE";

    /// <summary>Speed Couriers</summary>
    public const string SpeedcouriersGr = "SPEEDCOURIERS_GR";

    /// <summary>Corporate Couriers</summary>
    public const string CorporatecouriersWebhook = "CORPORATECOURIERS_WEBHOOK";

    /// <summary>forrun Pvt Ltd (Arpatech Venture)</summary>
    public const string Forrun = "FORRUN";

    /// <summary>Pickupp</summary>
    public const string Pickup = "PICKUP";

    /// <summary>Bond courier</summary>
    public const string Bond = "BOND";

    /// <summary>ECMS International Logistics Co.</summary>
    public const string Ecms = "ECMS";

    /// <summary>Intelipost (TMS for LATAM)</summary>
    public const string Intelipost = "INTELIPOST";

    /// <summary>Slovenska pošta</summary>
    public const string SkPosta = "SK_POSTA";

    /// <summary>Flash Express</summary>
    public const string Flashexpress = "FLASHEXPRESS";

    /// <summary>Mena 360 (Fetchr)</summary>
    public const string FetchrWebhook = "FETCHR_WEBHOOK";

    /// <summary>STO Express</summary>
    public const string CnSto = "CN_STO";

    /// <summary>SEKO Worldwide</summary>
    public const string SekoSftp = "SEKO_SFTP";

    /// <summary>TDG – The Delivery Group</summary>
    public const string Thedeliverygroup = "THEDELIVERYGROUP";

    /// <summary>Cello Square</summary>
    public const string CelloSquare = "CELLO_SQUARE";

    /// <summary>Home Delivery Solutions Ltd</summary>
    public const string HomeDeliverySolutions = "HOME_DELIVERY_SOLUTIONS";

    /// <summary>DPD Hungary</summary>
    public const string DpdHgry = "DPD_HGRY";

    /// <summary>Kerry Express (Vietnam) Co Ltd</summary>
    public const string KerryttcVn = "KERRYTTC_VN";

    /// <summary>TONDA GLOBAL</summary>
    public const string Tarrive = "TARRIVE";

    /// <summary>Joying Box</summary>
    public const string JoyingBox = "JOYING_BOX";

    /// <summary>MDS Collivery Pty (Ltd)</summary>
    public const string Collivery = "COLLIVERY";

    /// <summary>Total Express</summary>
    public const string TotalExpress = "TOTAL_EXPRESS";

    /// <summary>ZJS International</summary>
    public const string ZjsExpress = "ZJS_EXPRESS";

    /// <summary>STARKEN couriers</summary>
    public const string Starken = "STARKEN";

    /// <summary>Mainfreight</summary>
    public const string Mainfreight = "MAINFREIGHT";

    /// <summary>First Flight Couriers</summary>
    public const string IndFirstflight = "IND_FIRSTFLIGHT";

    /// <summary>Bpost (www.bpost.be)</summary>
    public const string BeBpost = "BE_BPOST";

    /// <summary>DemandShip</summary>
    public const string Demandship = "DEMANDSHIP";

    /// <summary>DPEX</summary>
    public const string CnDpex = "CN_DPEX";

    /// <summary>ACS Worldwide Express</summary>
    public const string Acsworldwide = "ACSWORLDWIDE";

    /// <summary>Logisters</summary>
    public const string Logisters = "LOGISTERS";

    /// <summary>Global Post</summary>
    public const string Goglobalpost = "GOGLOBALPOST";

    /// <summary>Amstan Logistics</summary>
    public const string Amstan = "AMSTAN";

    /// <summary>OkayParcel</summary>
    public const string Okayparcel = "OKAYPARCEL";

    /// <summary>i-dika</summary>
    public const string IDika = "I_DIKA";

    /// <summary>Envialia Reference</summary>
    public const string EnvialiaReference = "ENVIALIA_REFERENCE";

    /// <summary>Paack courier</summary>
    public const string PaackWebhook = "PAACK_WEBHOOK";

    /// <summary>Grab courier</summary>
    public const string GrabWebhook = "GRAB_WEBHOOK";

    /// <summary>Parcelpoint</summary>
    public const string Parcelpoint = "PARCELPOINT";

    /// <summary>iCumulus</summary>
    public const string Icumulus = "ICUMULUS";

    /// <summary>FDSEXPRESS</summary>
    public const string Fdsexpress = "FDSEXPRESS";

    /// <summary>DAI Post</summary>
    public const string Daiglobaltrack = "DAIGLOBALTRACK";

    /// <summary>CND Express</summary>
    public const string Cndexpress = "CNDEXPRESS";

    /// <summary>i-parcel</summary>
    public const string GlobalIparcel = "GLOBAL_IPARCEL";

    /// <summary>Swiship UK</summary>
    public const string AmazonFbaSwiship = "AMAZON_FBA_SWISHIP";

    /// <summary>Wyngs</summary>
    public const string Wyngs = "WYNGS";

    /// <summary>Yurtici Kargo</summary>
    public const string YurticiKargo = "YURTICI_KARGO";

    /// <summary>PayPal Package</summary>
    public const string CnPaypalPackage = "CN_PAYPAL_PACKAGE";

    /// <summary>Parcel To Post</summary>
    public const string Parcel2Post = "PARCEL_2_POST";

    /// <summary>Zyllem</summary>
    public const string Zyllem = "ZYLLEM";

    /// <summary>Viaxpress</summary>
    public const string ViaExpress = "VIA_EXPRESS";

    /// <summary>Wizmo</summary>
    public const string Wizmo = "WIZMO";

    /// <summary>TIG Freight</summary>
    public const string Tigfreight = "TIGFREIGHT";

    /// <summary>PIL Logistics (China) Co.</summary>
    public const string PilLogistics = "PIL_LOGISTICS";

    /// <summary>ZTO Express</summary>
    public const string ZtoExpress = "ZTO_EXPRESS";

    /// <summary>Heppner Internationale Spedition GmbH &amp; Co.</summary>
    public const string Heppner = "HEPPNER";

    /// <summary>Go!Express and logistics</summary>
    public const string GeneralOvernight = "GENERAL_OVERNIGHT";

    /// <summary>Happy 2ThePoint</summary>
    public const string Happy2point = "HAPPY2POINT";

    /// <summary>Arco Spedizioni SP</summary>
    public const string ArcoSpedizioni = "ARCO_SPEDIZIONI";

    /// <summary>Chit Chats</summary>
    public const string Chitchats = "CHITCHATS";

    /// <summary>IML courier</summary>
    public const string Iml = "IML";

    /// <summary>Smooth Couriers</summary>
    public const string Smooth = "SMOOTH";

    /// <summary>Intel-Valley Supply chain (ShenZhen) Co. Ltd</summary>
    public const string IntelValley = "INTEL_VALLEY";

    /// <summary>CL E-Logistics Solutions Limited</summary>
    public const string CleLogistics = "CLE_LOGISTICS";

    /// <summary>Fiege Logistics</summary>
    public const string Fiege = "FIEGE";

    /// <summary>M&amp;X cargo</summary>
    public const string MxCargo = "MX_CARGO";

    /// <summary>Ziing Final Mile Inc</summary>
    public const string Ziingfinalmile = "ZIINGFINALMILE";

    /// <summary>TCS courier</summary>
    public const string Tcs = "TCS";

    /// <summary>Dayton Freight</summary>
    public const string DaytonFreight = "DAYTON_FREIGHT";

    /// <summary>Red Carpet Logistics</summary>
    public const string Roadbull = "ROADBULL";

    /// <summary>Yodel Direct</summary>
    public const string YodelDir = "YODEL_DIR";

    /// <summary>STONE3PL</summary>
    public const string Stone3pl = "STONE3PL";

    /// <summary>ParcelPal</summary>
    public const string ParcelpalWebhook = "PARCELPAL_WEBHOOK";

    /// <summary>DHL eCommerce Asia (API)</summary>
    public const string DhlEcomerceAsa = "DHL_ECOMERCE_ASA";

    /// <summary>J&amp;T Express Singapore</summary>
    public const string Simplypost = "SIMPLYPOST";

    /// <summary>Kua Yue Express</summary>
    public const string KyExpress = "KY_EXPRESS";

    /// <summary>shenzhen 1st International Logistics(Group)Co</summary>
    public const string Shenzhen = "SHENZHEN";

    /// <summary>ucexpress</summary>
    public const string UcExpre = "UC_EXPRE";

    /// <summary>LaserShip</summary>
    public const string UsLasership = "US_LASERSHIP";

    /// <summary>DIDADI Logistics tech</summary>
    public const string Didadi = "DIDADI";

    /// <summary>Dynamic Logistics</summary>
    public const string Dynalogic = "DYNALOGIC";

    /// <summary>DB Schenker B2B</summary>
    public const string DbschenkerB2b = "DBSCHENKER_B2B";

    /// <summary>MXE Express</summary>
    public const string Mxe = "MXE";

    /// <summary>PFC Express</summary>
    public const string Pfcexpress = "PFCEXPRESS";

    /// <summary>Whistl</summary>
    public const string Whistl = "WHISTL";

    /// <summary>CAE Delivers</summary>
    public const string CaeDelivers = "CAE_DELIVERS";

    /// <summary>WePost Sdn Bhd</summary>
    public const string Wepost = "WEPOST";

    /// <summary>Allied Express</summary>
    public const string Alliedexpress = "ALLIEDEXPRESS";

    /// <summary>Shippit</summary>
    public const string Shippit = "SHIPPIT";

    /// <summary>DD Express Courier</summary>
    public const string Ddexpress = "DDEXPRESS";

    /// <summary>Aramex Australia (formerly Fastway AU)</summary>
    public const string AramexAu = "ARAMEX_AU";

    /// <summary>TFM Xpress</summary>
    public const string Tfm = "TFM";

    /// <summary>Bneed courier</summary>
    public const string Bneed = "BNEED";

    /// <summary>M Xpress Sdn Bhd</summary>
    public const string MXpress = "M_XPRESS";

    /// <summary>Kerry Express Hong Kong</summary>
    public const string HkTgx = "HK_TGX";

    /// <summary>Latvijas Pasts</summary>
    public const string LatvijasPasts = "LATVIJAS_PASTS";

    /// <summary>Haidaibao (BOX)</summary>
    public const string HdbBox = "HDB_BOX";

    /// <summary>ViaEurope</summary>
    public const string Viaeurope = "VIAEUROPE";

    /// <summary>Correo Uruguayo</summary>
    public const string CorreoUy = "CORREO_UY";

    /// <summary>Clevy Links</summary>
    public const string ClevyLinks = "CLEVY_LINKS";

    /// <summary>Beone Logistics</summary>
    public const string Ibeone = "IBEONE";

    /// <summary>J-Net</summary>
    public const string JNet = "J_NET";

    /// <summary>Red Carpet Logistics</summary>
    public const string Rcl = "RCL";

    /// <summary>6ls.com</summary>
    public const string _6ls = "6LS";

    /// <summary>CGS Express</summary>
    public const string CgsExpress = "CGS_EXPRESS";

    /// <summary>Belpost</summary>
    public const string BlrBelpost = "BLR_BELPOST";

    /// <summary>BirdSystem</summary>
    public const string Birdsystem = "BIRDSYSTEM";

    /// <summary>DobroPost</summary>
    public const string Dobropost = "DOBROPOST";

    /// <summary>SAP EXPRESS</summary>
    public const string SapExpress = "SAP_EXPRESS";

    /// <summary>Weaship</summary>
    public const string Weaship = "WEASHIP";

    /// <summary>Sonic Transportation &amp; Logistics</summary>
    public const string Sonictl = "SONICTL";

    /// <summary>Shenzhen Jinghuada Logistics Co.</summary>
    public const string Kwt = "KWT";

    /// <summary>AFL LOGISTICS</summary>
    public const string AfllogFtp = "AFLLOG_FTP";

    /// <summary>Safexpress</summary>
    public const string IndSafeexpress = "IND_SAFEEXPRESS";

    /// <summary>Tophatter Express</summary>
    public const string Tophatterexpress = "TOPHATTEREXPRESS";

    /// <summary>Seino</summary>
    public const string Seino = "SEINO";

    /// <summary>PT MGLOBAL LOGISTICS INDONESIA</summary>
    public const string Mglobal = "MGLOBAL";

    /// <summary>SZENDEX</summary>
    public const string Szendex = "SZENDEX";

    /// <summary>Averitt Express</summary>
    public const string Averitt = "AVERITT";

    /// <summary>DB Schenker Sweden</summary>
    public const string DbschenkerSv = "DBSCHENKER_SV";

    /// <summary>leader</summary>
    public const string Leader = "LEADER";

    /// <summary>AO Deutschland</summary>
    public const string AoDeutschland = "AO_DEUTSCHLAND";

    /// <summary>2ebox courier</summary>
    public const string _2ebox = "2EBOX";

    /// <summary>EU Fleet Solutions</summary>
    public const string EuFleetSolutions = "EU_FLEET_SOLUTIONS";

    /// <summary>Singapore Speedpost</summary>
    public const string SgSpeedpost = "SG_SPEEDPOST";

    /// <summary>PCF Final Mile</summary>
    public const string Pcfcorp = "PCFCORP";

    /// <summary>Aeronet couriers</summary>
    public const string Aeronet = "AERONET";

    /// <summary>Link Bridge(BeiJing)international logistics co.</summary>
    public const string Linkbridge = "LINKBRIDGE";

    /// <summary>Deutsche Post DHL</summary>
    public const string DeDeutschePostDhlWithinEuropeTracknet = "DE_DEUTSCHE_POST_DHL_WITHIN_EUROPE_TRACKNET";

    /// <summary>PT Prima Multi Cipta</summary>
    public const string Primamulticipta = "PRIMAMULTICIPTA";

    /// <summary>Israel Post Domestic</summary>
    public const string IsrPostDomestic = "ISR_POST_DOMESTIC";

    /// <summary>Urbanfox</summary>
    public const string Courex = "COUREX";

    /// <summary>Zajil Express Company</summary>
    public const string ZajilExpress = "ZAJIL_EXPRESS";

    /// <summary>Best Way Parcel</summary>
    public const string Bestwayparcel = "BESTWAYPARCEL";

    /// <summary>CollectCo</summary>
    public const string Collectco = "COLLECTCO";

    /// <summary>AEX Group</summary>
    public const string Aex = "AEX";

    /// <summary>J&amp;T EXPRESS MALAYSIA</summary>
    public const string Jtexpress = "JTEXPRESS";

    /// <summary>FedEx® UK</summary>
    public const string FedexUk = "FEDEX_UK";

    /// <summary>uShip courier</summary>
    public const string Uship = "USHIP";

    /// <summary>Routific</summary>
    public const string RoutificWebhook = "ROUTIFIC_WEBHOOK";

    /// <summary>Tai Wan Global Business</summary>
    public const string GlobalExpress = "GLOBAL_EXPRESS";

    /// <summary>BRT Bartolini(Sender Reference)</summary>
    public const string BrtItSenderRef = "BRT_IT_SENDER_REF";

    /// <summary>Globavend</summary>
    public const string Globavend = "GLOBAVEND";

    /// <summary>PIXSELL LOGISTICS</summary>
    public const string Pixsell = "PIXSELL";

    /// <summary>Shiptor</summary>
    public const string Shiptor = "SHIPTOR";

    /// <summary>CDEK courier</summary>
    public const string Cdek = "CDEK";

    /// <summary>ViettelPost</summary>
    public const string VnmViettelpost = "VNM_VIETTELPOST";

    /// <summary>AIR21 courier</summary>
    public const string PhlAir21Value = "PHL_AIR21";

    /// <summary>The Pallet Network</summary>
    public const string PalletNetwork = "PALLET_NETWORK";

    /// <summary>CJ Century</summary>
    public const string CjCentury = "CJ_CENTURY";

    /// <summary>XDP Express</summary>
    public const string UkXdp = "UK_XDP";

    /// <summary>GSO(GLS-USA)</summary>
    public const string Gso = "GSO";

    /// <summary>VIWO IoT</summary>
    public const string Viwo = "VIWO";

    /// <summary>SKYBOX</summary>
    public const string Skybox = "SKYBOX";

    /// <summary>Paper Express</summary>
    public const string PaperExpress = "PAPER_EXPRESS";

    /// <summary>Kerry TJ Logistics</summary>
    public const string Kerrytj = "KERRYTJ";

    /// <summary>Nhat Tin Logistics</summary>
    public const string NtlogisticsVn = "NTLOGISTICS_VN";

    /// <summary>lightning monkey</summary>
    public const string SdhScm = "SDH_SCM";

    /// <summary>Palletways</summary>
    public const string Palletways = "PALLETWAYS";

    /// <summary>Innight Express Germany GmbH (nox NachtExpress)</summary>
    public const string NoxNachtexpress = "NOX_NACHTEXPRESS";

    /// <summary>Zinc courier</summary>
    public const string Zinc = "ZINC";

    /// <summary>DPE South Africa</summary>
    public const string DpeSouthAfrc = "DPE_SOUTH_AFRC";

    /// <summary>Logistika</summary>
    public const string Logistika = "LOGISTIKA";

    /// <summary>Celeritas Transporte</summary>
    public const string Celeritas = "CELERITAS";

    /// <summary>Pressio</summary>
    public const string Pressiode = "PRESSIODE";

    /// <summary>Shree Maruti Courier Services Pvt Ltd</summary>
    public const string ShreeMaruti = "SHREE_MARUTI";

    /// <summary>Parcelink Logistics</summary>
    public const string Parcelinklogistics = "PARCELINKLOGISTICS";

    /// <summary>eFEx (E-Commerce Fulfillment &amp; Express)</summary>
    public const string Efex = "EFEX";

    /// <summary>Lotte Global Logistics</summary>
    public const string Lotte = "LOTTE";

    /// <summary>Lone Star Overnight</summary>
    public const string Lonestar = "LONESTAR";

    /// <summary>Norsk Global</summary>
    public const string GbNorsk = "GB_NORSK";

    /// <summary>Aprisa Express</summary>
    public const string Aprisaexpress = "APRISAEXPRESS";

    /// <summary>BEL North Russia</summary>
    public const string BelRs = "BEL_RS";

    /// <summary>OSM Worldwide</summary>
    public const string OsmWorldwide = "OSM_WORLDWIDE";

    /// <summary>SAILPOST</summary>
    public const string Sailpost = "SAILPOST";

    /// <summary>MailAmericas</summary>
    public const string Mailamericas = "MAILAMERICAS";

    /// <summary>Westgate Global</summary>
    public const string WestgateGl = "WESTGATE_GL";

    /// <summary>DTD Express</summary>
    public const string DtdExpr = "DTD_EXPR";

    /// <summary>AlfaTrex</summary>
    public const string Alfatrex = "ALFATREX";

    /// <summary>Thabit Logistics</summary>
    public const string ThabitLogistics = "THABIT_LOGISTICS";

    /// <summary>ProMed Delivery</summary>
    public const string Promeddelivery = "PROMEDDELIVERY";

    /// <summary>Paquetexpress</summary>
    public const string Paquetexpress = "PAQUETEXPRESS";

    /// <summary>NEW ZEALAND COURIERS</summary>
    public const string NewzealandCouriers = "NEWZEALAND_COURIERS";

    /// <summary>liefery</summary>
    public const string Liefery = "LIEFERY";

    /// <summary>Joom Logistics</summary>
    public const string JoomLogis = "JOOM_LOGIS";

    /// <summary>Streck Transport</summary>
    public const string StreckTransport = "STRECK_TRANSPORT";

    /// <summary>HCT LOGISTICS CO.LTD.</summary>
    public const string HctLogistics = "HCT_LOGISTICS";

    /// <summary>Carry-Flap Co.</summary>
    public const string CarryFlap = "CARRY_FLAP";

    /// <summary>Pony express</summary>
    public const string PonyExpress = "PONY_EXPRESS";

    /// <summary>Old Dominion Freight Line</summary>
    public const string UsOldDominion = "US_OLD_DOMINION";

    /// <summary>ANICAM BOX EXPRESS</summary>
    public const string AnicamBox = "ANICAM_BOX";

    /// <summary>Always Express</summary>
    public const string AlwaysExpress = "ALWAYS_EXPRESS";

    /// <summary>WanbExpress</summary>
    public const string Wanbexpress = "WANBEXPRESS";

    /// <summary>StarTrack (startrack.com.au)</summary>
    public const string AusStartrack = "AUS_STARTRACK";

    /// <summary>GBS-Broker</summary>
    public const string GbsBroker = "GBS_BROKER";

    /// <summary>Stallion Express</summary>
    public const string Stallionexpress = "STALLIONEXPRESS";

    /// <summary>RaidereX</summary>
    public const string Raiderex = "RAIDEREX";

    /// <summary>ALLJOY SUPPLY CHAIN</summary>
    public const string Alljoy = "ALLJOY";

    /// <summary>ShopfansRU LLC</summary>
    public const string Shopfans = "SHOPFANS";

    /// <summary>Kyungdong Parcel</summary>
    public const string KyungdongParcel = "KYUNGDONG_PARCEL";

    /// <summary>Champion Logistics</summary>
    public const string ChampionLogistics = "CHAMPION_LOGISTICS";

    /// <summary>PICK UPP (Singapore)</summary>
    public const string PickuppSgp = "PICKUPP_SGP";

    /// <summary>DealerSend</summary>
    public const string Dealersend = "DEALERSEND";

    /// <summary>Morning Express</summary>
    public const string MorningExpress = "MORNING_EXPRESS";

    /// <summary>NACEX</summary>
    public const string Nacex = "NACEX";

    /// <summary>SortHub courier</summary>
    public const string ThenileWebhook = "THENILE_WEBHOOK";

    /// <summary>Jocom</summary>
    public const string Jocom = "JOCOM";

    /// <summary>Holisol</summary>
    public const string Holisol = "HOLISOL";

    /// <summary>LBC EXPRESS INC.</summary>
    public const string LbcexpressFtp = "LBCEXPRESS_FTP";

    /// <summary>CSE courier</summary>
    public const string Cse = "CSE";

    /// <summary>TForce Final Mile</summary>
    public const string TforceFinalmile = "TFORCE_FINALMILE";

    /// <summary>KURASI</summary>
    public const string Kurasi = "KURASI";

    /// <summary>GEM Worldwide</summary>
    public const string Gemworldwide = "GEMWORLDWIDE";

    /// <summary>ShipGate</summary>
    public const string ShipGate = "SHIP_GATE";

    /// <summary>USF Reddaway</summary>
    public const string UsfReddaway = "USF_REDDAWAY";

    /// <summary>SHIPTER</summary>
    public const string Shipter = "SHIPTER";

    /// <summary>National Sameday</summary>
    public const string NationalSameday = "NATIONAL_SAMEDAY";

    /// <summary>APG eCommerce Solutions</summary>
    public const string Apg = "APG";

    /// <summary>BoxC courier</summary>
    public const string CnBoxc = "CN_BOXC";

    /// <summary>YunExpress</summary>
    public const string Yunexpress = "YUNEXPRESS";

    /// <summary>Integra2</summary>
    public const string Integra2Ftp = "INTEGRA2_FTP";

    /// <summary>AliExpress Standard Shipping</summary>
    public const string Cainiao = "CAINIAO";

    /// <summary>ECOSCOOTING</summary>
    public const string Ecoscooting = "ECOSCOOTING";

    /// <summary>DMSMatrix</summary>
    public const string DmsMatrix = "DMS_MATRIX";

    /// <summary>Mainway</summary>
    public const string Mainway = "MAINWAY";

    /// <summary>Asendia USA</summary>
    public const string AsendiaUsa = "ASENDIA_USA";

    /// <summary>Paperfly Private Limited</summary>
    public const string Paperfly = "PAPERFLY";

    /// <summary>Hound Express</summary>
    public const string Houndexpress = "HOUNDEXPRESS";

    /// <summary>3JMS Logistics</summary>
    public const string _3jmslogistics = "3JMSLOGISTICS";

    /// <summary>EP-Box courier</summary>
    public const string EpBox = "EP_BOX";

    /// <summary>Boxberry courier</summary>
    public const string BoxBerry = "BOX_BERRY";

    /// <summary>LICCARDI EXPRESS COURIER</summary>
    public const string LiccardiExpress = "LICCARDI_EXPRESS";

    /// <summary>Plus UK Logistics</summary>
    public const string PlusLogUk = "PLUS_LOG_UK";

    /// <summary>Fulfilla</summary>
    public const string Fulfilla = "FULFILLA";

    /// <summary>SkyPostal</summary>
    public const string SkyPostal = "SKY_POSTAL";

    /// <summary>ASE KARGO</summary>
    public const string Ase = "ASE";

    /// <summary>cnwangtong</summary>
    public const string Cnwangtong = "CNWANGTONG";

    /// <summary>PITT OHIO</summary>
    public const string Pittohio = "PITTOHIO";

    /// <summary>MailPlus</summary>
    public const string MailPlus = "MAIL_PLUS";

    /// <summary>XPO logistics</summary>
    public const string XpoLogistics = "XPO_LOGISTICS";

    /// <summary>wnDirect</summary>
    public const string Wndirect = "WNDIRECT";

    /// <summary>Cloudwish Asia</summary>
    public const string CloudwishAsia = "CLOUDWISH_ASIA";

    /// <summary>Zeleris</summary>
    public const string Zeleris = "ZELERIS";

    /// <summary>Mara Xpress</summary>
    public const string MaraXpress = "MARA_XPRESS";

    /// <summary>Gio Express</summary>
    public const string GioExpress = "GIO_EXPRESS";

    /// <summary>OCS WORLDWIDE</summary>
    public const string OcsWorldwide = "OCS_WORLDWIDE";

    /// <summary>Destiny Transportation</summary>
    public const string Destiny = "DESTINY";

    /// <summary>ARK Logistics</summary>
    public const string ArkLogistics = "ARK_LOGISTICS";

    /// <summary>DPD Germany</summary>
    public const string DeDpdDelistrack = "DE_DPD_DELISTRACK";

    /// <summary>CometTech</summary>
    public const string CometTech = "COMET_TECH";

    /// <summary>DHL Parcel Russia</summary>
    public const string DhlParcelRu = "DHL_PARCEL_RU";

    /// <summary>Aquiline</summary>
    public const string Aquiline = "AQUILINE";

    /// <summary>Pilot Freight Services</summary>
    public const string PilotFreight = "PILOT_FREIGHT";

    /// <summary>TNT Reference</summary>
    public const string TntRefr = "TNT_REFR";

    /// <summary>Qwintry Logistics</summary>
    public const string Qwintry = "QWINTRY";

    /// <summary>Danske Fragtaend</summary>
    public const string DanskeFragt = "DANSKE_FRAGT";

    /// <summary>Shree Anjani Courier</summary>
    public const string ShreeAnjaniCourier = "SHREE_ANJANI_COURIER";

    /// <summary>Carriers courier</summary>
    public const string Carriers = "CARRIERS";

    /// <summary>Rivo (Air canada)</summary>
    public const string AirCanadaGlobal = "AIR_CANADA_GLOBAL";

    /// <summary>PRESIDENT TRANSNET CORP</summary>
    public const string PresidentTrans = "PRESIDENT_TRANS";

    /// <summary>STEP FORWARD FREIGHT SERVICE CO LTD</summary>
    public const string Stepforwardfs = "STEPFORWARDFS";

    /// <summary>Eshipping</summary>
    public const string Eshipping = "ESHIPPING";

    /// <summary>SHREE TIRUPATI COURIER SERVICES PVT. LTD.</summary>
    public const string Shreetirupati = "SHREETIRUPATI";

    /// <summary>HX Express</summary>
    public const string HxExpress = "HX_EXPRESS";

    /// <summary>INDOPAKET</summary>
    public const string Indopaket = "INDOPAKET";

    /// <summary>17 Post Service</summary>
    public const string Cn17post = "CN_17POST";

    /// <summary>K1 Express</summary>
    public const string K1Express = "K1_EXPRESS";

    /// <summary>CJ GLS</summary>
    public const string CjGls = "CJ_GLS";

    /// <summary>GDEX courier</summary>
    public const string MysGdex = "MYS_GDEX";

    /// <summary>Nationex courier</summary>
    public const string Nationex = "NATIONEX";

    /// <summary>Equick China</summary>
    public const string CnEquick = "CN_EQUICK";

    /// <summary>Anjun couriers</summary>
    public const string Anjun = "ANJUN";

    /// <summary>VIR Transport</summary>
    public const string Virtransport = "VIRTRANSPORT";

    /// <summary>FarGood</summary>
    public const string Fargood = "FARGOOD";

    /// <summary>SMG Direct</summary>
    public const string SmgExpress = "SMG_EXPRESS";

    /// <summary>RZY Express</summary>
    public const string Rzyexpress = "RZYEXPRESS";

    /// <summary>Southeastern Freight Lines</summary>
    public const string Sefl = "SEFL";

    /// <summary>Hipshipper</summary>
    public const string Hipshipper = "HIPSHIPPER";

    /// <summary>Haidaibao</summary>
    public const string Hdb = "HDB";

    /// <summary>RPX Logistics</summary>
    public const string Rpxlogistics = "RPXLOGISTICS";

    /// <summary>Mikropakket Belgium</summary>
    public const string MikropakketBe = "MIKROPAKKET_BE";

    /// <summary>Kuehne + Nagel</summary>
    public const string Kuehne = "KUEHNE";

    /// <summary>Nexive (TNT Post Italy)</summary>
    public const string ItNexive = "IT_NEXIVE";

    /// <summary>PTS courier</summary>
    public const string Pts = "PTS";

    /// <summary>RETS express</summary>
    public const string EtsExpress = "ETS_EXPRESS";

    /// <summary>Swiss Post FTP</summary>
    public const string SwissPostFtp = "SWISS_POST_FTP";

    /// <summary>Colis Privé</summary>
    public const string ColisPrive = "COLIS_PRIVE";

    /// <summary>Fastrak Services</summary>
    public const string FastrkServ = "FASTRK_SERV";

    /// <summary>4-72 Entregando</summary>
    public const string _472 = "4_72";

    /// <summary>YRC courier</summary>
    public const string UsYrc = "US_YRC";

    /// <summary>Yunda Express</summary>
    public const string CnYunda = "CN_YUNDA";

    /// <summary>PostNL International 3S</summary>
    public const string PostnlIntl3s = "POSTNL_INTL_3S";

    /// <summary>AAA Cooper</summary>
    public const string AaaCooper = "AAA_COOPER";

    /// <summary>Yilian (Elian) Supply Chain</summary>
    public const string ElianPost = "ELIAN_POST";

    /// <summary>Cubyn</summary>
    public const string Cubyn = "CUBYN";

    /// <summary>Saudi Post</summary>
    public const string SauSaudiPost = "SAU_SAUDI_POST";

    /// <summary>360 Lion Express</summary>
    public const string _360lion = "360LION";

    /// <summary>ABX Express</summary>
    public const string AbxexpressMy = "ABXEXPRESS_MY";

    /// <summary>Ninjavan Webhook</summary>
    public const string NinjavanWb = "NINJAVAN_WB";

    /// <summary>Packlink</summary>
    public const string EspPacklink = "ESP_PACKLINK";

    /// <summary>Jayon Express (JEX)</summary>
    public const string IndJayonexpress = "IND_JAYONEXPRESS";

    /// <summary>Arrow XL</summary>
    public const string GbArrow = "GB_ARROW";

    /// <summary>Eshun international Logistic</summary>
    public const string ZesExpress = "ZES_EXPRESS";

    /// <summary>GoJavas</summary>
    public const string IndGojavas = "IND_GOJAVAS";

    /// <summary>ZeptoExpress</summary>
    public const string ZeptoExpress = "ZEPTO_EXPRESS";

    /// <summary>Skynet World Wide Express South Africa</summary>
    public const string SkynetZa = "SKYNET_ZA";

    /// <summary>Korea Post</summary>
    public const string Kpost = "KPOST";

    /// <summary>Zeek2Door</summary>
    public const string Zeek2Door = "ZEEK_2_DOOR";

    /// <summary>DHL Freight</summary>
    public const string DhlFreight = "DHL_FREIGHT";

    /// <summary>Bluecare Express Ltd</summary>
    public const string Bluecare = "BLUECARE";

    /// <summary>Blink</summary>
    public const string Blinklastmile = "BLINKLASTMILE";

    /// <summary>UkrPoshta</summary>
    public const string PostaUkr = "POSTA_UKR";

    /// <summary>Transgroup courier</summary>
    public const string LogistyxTransgroup = "LOGISTYX_TRANSGROUP";

    /// <summary>jindouyun courier</summary>
    public const string Jindouyun = "JINDOUYUN";

    /// <summary>C.H. Robinson Worldwide</summary>
    public const string Chrobinson = "CHROBINSON";

    /// <summary>Trackon Couriers Pvt. Ltd</summary>
    public const string Trackon = "TRACKON";

    /// <summary>Post56</summary>
    public const string CnPost56 = "CN_POST56";

    /// <summary>Tuffnells Parcels Express</summary>
    public const string GbTuffnells = "GB_TUFFNELLS";

    /// <summary>Courant Plus</summary>
    public const string CourantPlus = "COURANT_PLUS";

    /// <summary>Scudex Express</summary>
    public const string ScudexExpress = "SCUDEX_EXPRESS";

    /// <summary>ShipEntegra</summary>
    public const string Shipentegra = "SHIPENTEGRA";

    /// <summary>TRUMPCARD LLC</summary>
    public const string Trumpcard = "TRUMPCARD";

    /// <summary>Choir Express Indonesia</summary>
    public const string ChoirExp = "CHOIR_EXP";

    /// <summary>eTotal Solution Limited</summary>
    public const string Etotal = "ETOTAL";

    /// <summary>Cope Sensitive Freight</summary>
    public const string Cope = "COPE";

    /// <summary>Zeek courier</summary>
    public const string SfplusWebhook = "SFPLUS_WEBHOOK";

    /// <summary>Gati-KWE</summary>
    public const string IndGati = "IND_GATI";

    /// <summary>Hermes Einrichtungs Service GmbH &amp; Co. KG</summary>
    public const string Hermes2mannHandling = "HERMES_2MANN_HANDLING";

    /// <summary>WishPost</summary>
    public const string CnWishpost = "CN_WISHPOST";

    /// <summary>GlobalTranz</summary>
    public const string Globaltranz = "GLOBALTRANZ";

    /// <summary>Qingdao HKD International Logistics</summary>
    public const string Hkd = "HKD";

    /// <summary>United Delivery Service</summary>
    public const string Uds = "UDS";

    /// <summary>BJS Distribution courier</summary>
    public const string Bjshomedelivery = "BJSHOMEDELIVERY";

    /// <summary>Yakit courier</summary>
    public const string Yakit = "YAKIT";

    /// <summary>LexShip</summary>
    public const string Lexship = "LEXSHIP";

    /// <summary>Omniva</summary>
    public const string Omniva = "OMNIVA";

    /// <summary>Sutton Transport</summary>
    public const string Sutton = "SUTTON";

    /// <summary>Cosmetics Now</summary>
    public const string Costmeticsnow = "COSTMETICSNOW";

    /// <summary>Panther Reference</summary>
    public const string PantherReference = "PANTHER_REFERENCE";

    /// <summary>SFC Service</summary>
    public const string Sfcservice = "SFCSERVICE";

    /// <summary>PFL</summary>
    public const string Pflogistics = "PFLOGISTICS";

    /// <summary>LTL COURIER</summary>
    public const string Ltl = "LTL";

    /// <summary>Loomis Express</summary>
    public const string LoomisExpress = "LOOMIS_EXPRESS";

    /// <summary>Park N Parcel</summary>
    public const string Parknparcel = "PARKNPARCEL";

    /// <summary>Spring GDS</summary>
    public const string SpringGds = "SPRING_GDS";

    /// <summary>GLS Italy</summary>
    public const string GlsItaly = "GLS_ITALY";

    /// <summary>ECexpress</summary>
    public const string Ecexpress = "ECEXPRESS";

    /// <summary>Line Clear Express &amp; Logistics Sdn Bhd</summary>
    public const string Line = "LINE";

    /// <summary>Interparcel Australia</summary>
    public const string InterparcelAu = "INTERPARCEL_AU";

    /// <summary>Gel Express Logistik</summary>
    public const string GelExpress = "GEL_EXPRESS";

    /// <summary>Agility</summary>
    public const string Agility = "AGILITY";

    /// <summary>XL Express</summary>
    public const string XlExpress = "XL_EXPRESS";

    /// <summary>Ader couriers</summary>
    public const string Aderonline = "ADERONLINE";

    /// <summary>Direct Couriers</summary>
    public const string Directcouriers = "DIRECTCOURIERS";

    /// <summary>Planzer Group</summary>
    public const string Planzer = "PLANZER";

    /// <summary>NOX NightTimeExpress</summary>
    public const string NoxNightTimeExpress = "NOX_NIGHT_TIME_EXPRESS";

    /// <summary>Sending Transporte Urgente y Comunicacion</summary>
    public const string Sending = "SENDING";

    /// <summary>Huodull</summary>
    public const string Huodull = "HUODULL";
}
