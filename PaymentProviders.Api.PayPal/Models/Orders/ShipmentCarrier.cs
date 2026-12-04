namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The carrier for the shipment. Some carriers have a global version as well as local subsidiaries. The subsidiaries are repeated over many countries and might also have an entry in the global list. Choose the carrier for your country. If the carrier is not available for your country, choose the global version of the carrier. If your carrier name is not in the list, set <c>carrier</c> to <c>OTHER</c> and set carrier name in <c>carrier_name_other</c>. For allowed values, see Carriers.</summary>
public static class ShipmentCarrier
{
    /// <summary>DPD Russia.</summary>
    public const string DpdRu = "DPD_RU";

    /// <summary>Bulgarian Posts.</summary>
    public const string BgBulgarianPost = "BG_BULGARIAN_POST";

    /// <summary>Koreapost (www.koreapost.go.kr).</summary>
    public const string KrKoreaPost = "KR_KOREA_POST";

    /// <summary>Courier IT.</summary>
    public const string ZaCourierit = "ZA_COURIERIT";

    /// <summary>DPD France (formerly exapaq).</summary>
    public const string FrExapaq = "FR_EXAPAQ";

    /// <summary>Emirates Post.</summary>
    public const string AreEmiratesPost = "ARE_EMIRATES_POST";

    /// <summary>GAC.</summary>
    public const string Gac = "GAC";

    /// <summary>Geis CZ.</summary>
    public const string Geis = "GEIS";

    /// <summary>SF Express.</summary>
    public const string SfEx = "SF_EX";

    /// <summary>Pago Logistics.</summary>
    public const string Pago = "PAGO";

    /// <summary>MyHermes UK.</summary>
    public const string Myhermes = "MYHERMES";

    /// <summary>Diamond Eurogistics Limited.</summary>
    public const string DiamondEurogistics = "DIAMOND_EUROGISTICS";

    /// <summary>Corporate Couriers.</summary>
    public const string CorporatecouriersWebhook = "CORPORATECOURIERS_WEBHOOK";

    /// <summary>Bond courier.</summary>
    public const string Bond = "BOND";

    /// <summary>Omni Parcel.</summary>
    public const string Omniparcel = "OMNIPARCEL";

    /// <summary>Slovenska pošta.</summary>
    public const string SkPosta = "SK_POSTA";

    /// <summary>purolator.</summary>
    public const string Purolator = "PUROLATOR";

    /// <summary>Mena 360 (Fetchr).</summary>
    public const string FetchrWebhook = "FETCHR_WEBHOOK";

    /// <summary>TDG – The Delivery Group.</summary>
    public const string Thedeliverygroup = "THEDELIVERYGROUP";

    /// <summary>Cello Square.</summary>
    public const string CelloSquare = "CELLO_SQUARE";

    /// <summary>TONDA GLOBAL.</summary>
    public const string Tarrive = "TARRIVE";

    /// <summary>MDS Collivery Pty (Ltd).</summary>
    public const string Collivery = "COLLIVERY";

    /// <summary>Mainfreight.</summary>
    public const string Mainfreight = "MAINFREIGHT";

    /// <summary>First Flight Couriers.</summary>
    public const string IndFirstflight = "IND_FIRSTFLIGHT";

    /// <summary>ACS Worldwide Express.</summary>
    public const string Acsworldwide = "ACSWORLDWIDE";

    /// <summary>Amstan Logistics.</summary>
    public const string Amstan = "AMSTAN";

    /// <summary>OkayParcel.</summary>
    public const string Okayparcel = "OKAYPARCEL";

    /// <summary>Envialia Reference.</summary>
    public const string EnvialiaReference = "ENVIALIA_REFERENCE";

    /// <summary>Seur Spain.</summary>
    public const string SeurEs = "SEUR_ES";

    /// <summary>Continental.</summary>
    public const string Continental = "CONTINENTAL";

    /// <summary>FDSEXPRESS.</summary>
    public const string Fdsexpress = "FDSEXPRESS";

    /// <summary>Swiship UK.</summary>
    public const string AmazonFbaSwiship = "AMAZON_FBA_SWISHIP";

    /// <summary>Wyngs.</summary>
    public const string Wyngs = "WYNGS";

    /// <summary>DHL Active Tracing.</summary>
    public const string DhlActiveTracing = "DHL_ACTIVE_TRACING";

    /// <summary>Zyllem.</summary>
    public const string Zyllem = "ZYLLEM";

    /// <summary>Ruston.</summary>
    public const string Ruston = "RUSTON";

    /// <summary>Xpost.ph.</summary>
    public const string Xpost = "XPOST";

    /// <summary>correos Express (www.correos.es).</summary>
    public const string CorreosEs = "CORREOS_ES";

    /// <summary>DHL France (www.dhl.com).</summary>
    public const string DhlFr = "DHL_FR";

    /// <summary>Pan-Asia International.</summary>
    public const string PanAsia = "PAN_ASIA";

    /// <summary>BRT couriers Italy (www.brt.it).</summary>
    public const string BrtIt = "BRT_IT";

    /// <summary>SRE Korea (www.srekorea.co.kr).</summary>
    public const string SreKorea = "SRE_KOREA";

    /// <summary>Spee-Dee Delivery.</summary>
    public const string Speedee = "SPEEDEE";

    /// <summary>TNT UK Limited (www.tnt.com).</summary>
    public const string TntUk = "TNT_UK";

    /// <summary>Venipak.</summary>
    public const string Venipak = "VENIPAK";

    /// <summary>SHREE NANDAN COURIER.</summary>
    public const string Shreenandancourier = "SHREENANDANCOURIER";

    /// <summary>Croshot.</summary>
    public const string Croshot = "CROSHOT";

    /// <summary>NIpost (www.nipost.gov.ng).</summary>
    public const string NipostNg = "NIPOST_NG";

    /// <summary>ePost Global.</summary>
    public const string EpstGlbl = "EPST_GLBL";

    /// <summary>Newgistics.</summary>
    public const string Newgistics = "NEWGISTICS";

    /// <summary>Post of Slovenia.</summary>
    public const string PostSlovenia = "POST_SLOVENIA";

    /// <summary>Jersey Post.</summary>
    public const string JerseyPost = "JERSEY_POST";

    /// <summary>Bombino Express Pvt.</summary>
    public const string Bombinoexp = "BOMBINOEXP";

    /// <summary>WMG Delivery.</summary>
    public const string Wmg = "WMG";

    /// <summary>XQ Express.</summary>
    public const string XqExpress = "XQ_EXPRESS";

    /// <summary>Furdeco.</summary>
    public const string Furdeco = "FURDECO";

    /// <summary>LHT Express.</summary>
    public const string LhtExpress = "LHT_EXPRESS";

    /// <summary>South African Post Office.</summary>
    public const string SouthAfricanPostOffice = "SOUTH_AFRICAN_POST_OFFICE";

    /// <summary>SPOTON Logistics Pvt Ltd.</summary>
    public const string Spoton = "SPOTON";

    /// <summary>Dimerco Express Group.</summary>
    public const string Dimerco = "DIMERCO";

    /// <summary>cyprus post.</summary>
    public const string CyprusPostCyp = "CYPRUS_POST_CYP";

    /// <summary>AB Custom Group.</summary>
    public const string Abcustom = "ABCUSTOM";

    /// <summary>deliverE.</summary>
    public const string IndDelivree = "IND_DELIVREE";

    /// <summary>Best Express.</summary>
    public const string CnBestexpress = "CN_BESTEXPRESS";

    /// <summary>DX (SFTP).</summary>
    public const string DxSftp = "DX_SFTP";

    /// <summary>PICK UPP.</summary>
    public const string PickuppMys = "PICKUPP_MYS";

    /// <summary>FMX.</summary>
    public const string Fmx = "FMX";

    /// <summary>Hellmann Worldwide Logistics.</summary>
    public const string Hellmann = "HELLMANN";

    /// <summary>Ship It Asia.</summary>
    public const string ShipItAsia = "SHIP_IT_ASIA";

    /// <summary>Kerry eCommerce.</summary>
    public const string KerryEcommerce = "KERRY_ECOMMERCE";

    /// <summary>Frete Rapido.</summary>
    public const string Freterapido = "FRETERAPIDO";

    /// <summary>Pitney Bowes.</summary>
    public const string PitneyBowes = "PITNEY_BOWES";

    /// <summary>Xpressen courier.</summary>
    public const string XpressenDk = "XPRESSEN_DK";

    /// <summary>Spanish Seur API.</summary>
    public const string SeurSpApi = "SEUR_SP_API";

    /// <summary>DELIVERYONTIME LOGISTICS PVT LTD.</summary>
    public const string Deliveryontime = "DELIVERYONTIME";

    /// <summary>JINSUNG TRADING.</summary>
    public const string Jinsung = "JINSUNG";

    /// <summary>Trans Kargo Internasional.</summary>
    public const string TransKargo = "TRANS_KARGO";

    /// <summary>Swiship DE.</summary>
    public const string SwishipDe = "SWISHIP_DE";

    /// <summary>Ivoy courier.</summary>
    public const string IvoyWebhook = "IVOY_WEBHOOK";

    /// <summary>Airmee couriers.</summary>
    public const string AirmeeWebhook = "AIRMEE_WEBHOOK";

    /// <summary>dhl benelux.</summary>
    public const string DhlBenelux = "DHL_BENELUX";

    /// <summary>FirstMile.</summary>
    public const string Firstmile = "FIRSTMILE";

    /// <summary>Fastway Ireland.</summary>
    public const string FastwayIr = "FASTWAY_IR";

    /// <summary>Hua Han Logistics.</summary>
    public const string HhExp = "HH_EXP";

    /// <summary>Mypostonline.</summary>
    public const string MysMypostOnline = "MYS_MYPOST_ONLINE";

    /// <summary>THT Netherland.</summary>
    public const string TntNl = "TNT_NL";

    /// <summary>TIPSA courier.</summary>
    public const string Tipsa = "TIPSA";

    /// <summary>TAQBIN Malaysia.</summary>
    public const string TaqbinMy = "TAQBIN_MY";

    /// <summary>KGM Hub.</summary>
    public const string Kgmhub = "KGMHUB";

    /// <summary>Internet Express.</summary>
    public const string Intexpress = "INTEXPRESS";

    /// <summary>Overseas Express.</summary>
    public const string OverseExp = "OVERSE_EXP";

    /// <summary>One click delivery services.</summary>
    public const string Oneclick = "ONECLICK";

    /// <summary>Roadbull Logistics.</summary>
    public const string RoadrunnerFreight = "ROADRUNNER_FREIGHT";

    /// <summary>GLS Croatia.</summary>
    public const string GlsCrotia = "GLS_CROTIA";

    /// <summary>MRW courier.</summary>
    public const string MrwFtp = "MRW_FTP";

    /// <summary>Blue Express.</summary>
    public const string Bluex = "BLUEX";

    /// <summary>Daylight Transport.</summary>
    public const string Dylt = "DYLT";

    /// <summary>DPD Ireland.</summary>
    public const string DpdIr = "DPD_IR";

    /// <summary>Sin Global Express.</summary>
    public const string SinGlbl = "SIN_GLBL";

    /// <summary>Tuffnells Parcels Express- Reference.</summary>
    public const string TuffnellsReference = "TUFFNELLS_REFERENCE";

    /// <summary>CJ Packet.</summary>
    public const string Cjpacket = "CJPACKET";

    /// <summary>Milkman courier.</summary>
    public const string Milkman = "MILKMAN";

    /// <summary>ASIGNA courier.</summary>
    public const string Asigna = "ASIGNA";

    /// <summary>One World Express.</summary>
    public const string Oneworldexpress = "ONEWORLDEXPRESS";

    /// <summary>RoyalShipments.</summary>
    public const string RoyalMail = "ROYAL_MAIL";

    /// <summary>Viaxpress.</summary>
    public const string ViaExpress = "VIA_EXPRESS";

    /// <summary>TIG Freight.</summary>
    public const string Tigfreight = "TIGFREIGHT";

    /// <summary>ZTO Express.</summary>
    public const string ZtoExpress = "ZTO_EXPRESS";

    /// <summary>2GO Courier.</summary>
    public const string TwoGo = "TWO_GO";

    /// <summary>IML courier.</summary>
    public const string Iml = "IML";

    /// <summary>Intel-Valley Supply chain (ShenZhen) Co. Ltd.</summary>
    public const string IntelValley = "INTEL_VALLEY";

    /// <summary>EFS (E-commerce Fulfillment Service).</summary>
    public const string Efs = "EFS";

    /// <summary>UK mail (ukmail.com).</summary>
    public const string UkUkMail = "UK_UK_MAIL";

    /// <summary>RAM courier.</summary>
    public const string Ram = "RAM";

    /// <summary>Allied Express.</summary>
    public const string Alliedexpress = "ALLIEDEXPRESS";

    /// <summary>APC overnight (apc-overnight.com).</summary>
    public const string ApcOvernight = "APC_OVERNIGHT";

    /// <summary>Shippit.</summary>
    public const string Shippit = "SHIPPIT";

    /// <summary>TFM Xpress.</summary>
    public const string Tfm = "TFM";

    /// <summary>M Xpress Sdn Bhd.</summary>
    public const string MXpress = "M_XPRESS";

    /// <summary>Haidaibao (BOX).</summary>
    public const string HdbBox = "HDB_BOX";

    /// <summary>Clevy Links.</summary>
    public const string ClevyLinks = "CLEVY_LINKS";

    /// <summary>Beone Logistics.</summary>
    public const string Ibeone = "IBEONE";

    /// <summary>Fiege Netherlands.</summary>
    public const string FiegeNl = "FIEGE_NL";

    /// <summary>KWE Global.</summary>
    public const string KweGlobal = "KWE_GLOBAL";

    /// <summary>CTC Express.</summary>
    public const string CtcExpress = "CTC_EXPRESS";

    /// <summary>Amazon Shipping.</summary>
    public const string Amazon = "AMAZON";

    /// <summary>Morelink.</summary>
    public const string MoreLink = "MORE_LINK";

    /// <summary>JX courier.</summary>
    public const string Jx = "JX";

    /// <summary>Easy Mail.</summary>
    public const string EasyMail = "EASY_MAIL";

    /// <summary>A Duie Pyle.</summary>
    public const string Aduiepyle = "ADUIEPYLE";

    /// <summary>Panther.</summary>
    public const string GbPanther = "GB_PANTHER";

    /// <summary>Expresssale.</summary>
    public const string Expresssale = "EXPRESSSALE";

    /// <summary>Detrack.</summary>
    public const string SgDetrack = "SG_DETRACK";

    /// <summary>Trunkrs courier.</summary>
    public const string TrunkrsWebhook = "TRUNKRS_WEBHOOK";

    /// <summary>Matdespatch.</summary>
    public const string Matdespatch = "MATDESPATCH";

    /// <summary>GLS Logistic Systems Canada Ltd./Dicom.</summary>
    public const string Dicom = "DICOM";

    /// <summary>MBW Courier Inc..</summary>
    public const string Mbw = "MBW";

    /// <summary>Cambodia Post.</summary>
    public const string KhmCambodiaPost = "KHM_CAMBODIA_POST";

    /// <summary>Sinotrans.</summary>
    public const string Sinotrans = "SINOTRANS";

    /// <summary>BRT Bartolini(Parcel ID).</summary>
    public const string BrtItParcelid = "BRT_IT_PARCELID";

    /// <summary>DHL Supply Chain APAC.</summary>
    public const string DhlSupplyChain = "DHL_SUPPLY_CHAIN";

    /// <summary>DHL Poland.</summary>
    public const string DhlPl = "DHL_PL";

    /// <summary>TopYou.</summary>
    public const string Topyou = "TOPYOU";

    /// <summary>PAL Express Limited.</summary>
    public const string Palexpress = "PALEXPRESS";

    /// <summary>dhl Singapore.</summary>
    public const string DhlSg = "DHL_SG";

    /// <summary>WeDo Logistics.</summary>
    public const string CnWedo = "CN_WEDO";

    /// <summary>Fulfillme.</summary>
    public const string Fulfillme = "FULFILLME";

    /// <summary>DPD delistrack.</summary>
    public const string DpdDelistrack = "DPD_DELISTRACK";

    /// <summary>UPS Reference.</summary>
    public const string UpsReference = "UPS_REFERENCE";

    /// <summary>Caribou.</summary>
    public const string Caribou = "CARIBOU";

    /// <summary>Locus courier.</summary>
    public const string LocusWebhook = "LOCUS_WEBHOOK";

    /// <summary>DSV courier.</summary>
    public const string Dsv = "DSV";

    /// <summary>P2P TrakPak.</summary>
    public const string P2pTrc = "P2P_TRC";

    /// <summary>Direct Parcels.</summary>
    public const string Directparcels = "DIRECTPARCELS";

    /// <summary>Nova Poshta (International).</summary>
    public const string NovaPoshtaInt = "NOVA_POSHTA_INT";

    /// <summary>FedEx® Poland Domestic.</summary>
    public const string FedexPoland = "FEDEX_POLAND";

    /// <summary>JCEX courier.</summary>
    public const string CnJcex = "CN_JCEX";

    /// <summary>FAR international.</summary>
    public const string FarInternational = "FAR_INTERNATIONAL";

    /// <summary>IDEX courier.</summary>
    public const string Idexpress = "IDEXPRESS";

    /// <summary>GANGBAO Supplychain.</summary>
    public const string Gangbao = "GANGBAO";

    /// <summary>Neway Transport.</summary>
    public const string Neway = "NEWAY";

    /// <summary>PostNL International.</summary>
    public const string PostnlInt3S = "POSTNL_INT_3_S";

    /// <summary>RPX Indonesia.</summary>
    public const string RpxId = "RPX_ID";

    /// <summary>Designer Transport.</summary>
    public const string DesignertransportWebhook = "DESIGNERTRANSPORT_WEBHOOK";

    /// <summary>GLS Slovenia.</summary>
    public const string GlsSloven = "GLS_SLOVEN";

    /// <summary>Parcelled.in.</summary>
    public const string ParcelledIn = "PARCELLED_IN";

    /// <summary>GSI EXPRESS.</summary>
    public const string GsiExpress = "GSI_EXPRESS";

    /// <summary>Con-way Freight.</summary>
    public const string ConWay = "CON_WAY";

    /// <summary>Brouwer Transport en Logistiek.</summary>
    public const string BrouwerTransport = "BROUWER_TRANSPORT";

    /// <summary>Captain Express International.</summary>
    public const string Cpex = "CPEX";

    /// <summary>Israel Post.</summary>
    public const string IsraelPost = "ISRAEL_POST";

    /// <summary>DTDC India.</summary>
    public const string DtdcIn = "DTDC_IN";

    /// <summary>PTT Post.</summary>
    public const string PttPost = "PTT_POST";

    /// <summary>Ximex Delivery Express.</summary>
    public const string XdeWebhook = "XDE_WEBHOOK";

    /// <summary>Tolos courier.</summary>
    public const string Tolos = "TOLOS";

    /// <summary>Giao hàng nhanh.</summary>
    public const string GiaoHang = "GIAO_HANG";

    /// <summary>Geodis E-space.</summary>
    public const string GeodisEspace = "GEODIS_ESPACE";

    /// <summary>Magyar Post.</summary>
    public const string MagyarHu = "MAGYAR_HU";

    /// <summary>DoorDash.</summary>
    public const string DoordashWebhook = "DOORDASH_WEBHOOK";

    /// <summary>Tiki shipment.</summary>
    public const string TikiId = "TIKI_ID";

    /// <summary>CJ Logistics International(Hong Kong).</summary>
    public const string CjHkInternational = "CJ_HK_INTERNATIONAL";

    /// <summary>Star Track Express.</summary>
    public const string StarTrackExpress = "STAR_TRACK_EXPRESS";

    /// <summary>Helthjem.</summary>
    public const string Helthjem = "HELTHJEM";

    /// <summary>SF International.</summary>
    public const string Sfb2c = "SFB2C";

    /// <summary>Freightquote by C.H. Robinson.</summary>
    public const string Freightquote = "FREIGHTQUOTE";

    /// <summary>Landmark Global Reference.</summary>
    public const string LandmarkGlobalReference = "LANDMARK_GLOBAL_REFERENCE";

    /// <summary>Parcel2Go.</summary>
    public const string Parcel2go = "PARCEL2GO";

    /// <summary>Delnext.</summary>
    public const string Delnext = "DELNEXT";

    /// <summary>Red Carpet Logistics.</summary>
    public const string Rcl = "RCL";

    /// <summary>CGS Express.</summary>
    public const string CgsExpress = "CGS_EXPRESS";

    /// <summary>Hongkong Post (www.hongkongpost.hk).</summary>
    public const string HkPost = "HK_POST";

    /// <summary>SAP EXPRESS.</summary>
    public const string SapExpress = "SAP_EXPRESS";

    /// <summary>Parcel Post Singapore.</summary>
    public const string ParcelpostSg = "PARCELPOST_SG";

    /// <summary>HermesWorld UK.</summary>
    public const string Hermes = "HERMES";

    /// <summary>Safexpress.</summary>
    public const string IndSafeexpress = "IND_SAFEEXPRESS";

    /// <summary>Tophatter Express.</summary>
    public const string Tophatterexpress = "TOPHATTEREXPRESS";

    /// <summary>PT MGLOBAL LOGISTICS INDONESIA.</summary>
    public const string Mglobal = "MGLOBAL";

    /// <summary>Averitt Express.</summary>
    public const string Averitt = "AVERITT";

    /// <summary>leader.</summary>
    public const string Leader = "LEADER";

    /// <summary>2ebox courier.</summary>
    public const string _2ebox = "_2EBOX";

    /// <summary>Singapore Speedpost.</summary>
    public const string SgSpeedpost = "SG_SPEEDPOST";

    /// <summary>DB Schenker (www.dbschenker.com).</summary>
    public const string DbschenkerSe = "DBSCHENKER_SE";

    /// <summary>Israel Post Domestic.</summary>
    public const string IsrPostDomestic = "ISR_POST_DOMESTIC";

    /// <summary>Best Way Parcel.</summary>
    public const string Bestwayparcel = "BESTWAYPARCEL";

    /// <summary>asendia_de.</summary>
    public const string AsendiaDe = "ASENDIA_DE";

    /// <summary>nightline_uk.</summary>
    public const string NightlineUk = "NIGHTLINE_UK";

    /// <summary>taqbin_sg.</summary>
    public const string TaqbinSg = "TAQBIN_SG";

    /// <summary>TCK Express.</summary>
    public const string TckExpress = "TCK_EXPRESS";

    /// <summary>Endeavour Delivery.</summary>
    public const string EndeavourDelivery = "ENDEAVOUR_DELIVERY";

    /// <summary>Nanjing Woyuan.</summary>
    public const string Nanjingwoyuan = "NANJINGWOYUAN";

    /// <summary>Heppner France.</summary>
    public const string HeppnerFr = "HEPPNER_FR";

    /// <summary>EMPS Express.</summary>
    public const string EmpsCn = "EMPS_CN";

    /// <summary>Fonsen Logistics.</summary>
    public const string Fonsen = "FONSEN";

    /// <summary>Pickrr.</summary>
    public const string Pickrr = "PICKRR";

    /// <summary>APC Overnight Consignment.</summary>
    public const string ApcOvernightConnum = "APC_OVERNIGHT_CONNUM";

    /// <summary>Star Track Next Flight.</summary>
    public const string StarTrackNextFlight = "STAR_TRACK_NEXT_FLIGHT";

    /// <summary>Shanghai Aqrum Chemical Logistics Co.Ltd.</summary>
    public const string Dajin = "DAJIN";

    /// <summary>UPS Freight.</summary>
    public const string UpsFreight = "UPS_FREIGHT";

    /// <summary>Posta Plus.</summary>
    public const string PostaPlus = "POSTA_PLUS";

    /// <summary>CEVA LOGISTICS.</summary>
    public const string Ceva = "CEVA";

    /// <summary>ANSERX courier.</summary>
    public const string Anserx = "ANSERX";

    /// <summary>JS EXPRESS.</summary>
    public const string JsExpress = "JS_EXPRESS";

    /// <summary>padtf.com.</summary>
    public const string Padtf = "PADTF";

    /// <summary>UPS Mail Innovations.</summary>
    public const string UpsMailInnovations = "UPS_MAIL_INNOVATIONS";

    /// <summary>Sunyou Post.</summary>
    public const string Sypost = "SYPOST";

    /// <summary>Amazon Shipping + Amazon MCF.</summary>
    public const string AmazonShipMcf = "AMAZON_SHIP_MCF";

    /// <summary>Yusen Logistics.</summary>
    public const string Yusen = "YUSEN";

    /// <summary>Bring.</summary>
    public const string Bring = "BRING";

    /// <summary>SDA Italy.</summary>
    public const string SdaIt = "SDA_IT";

    /// <summary>GBA Services Ltd.</summary>
    public const string Gba = "GBA";

    /// <summary>Newegg Express.</summary>
    public const string Neweggexpress = "NEWEGGEXPRESS";

    /// <summary>Speed Couriers.</summary>
    public const string SpeedcouriersGr = "SPEEDCOURIERS_GR";

    /// <summary>forrun Pvt Ltd (Arpatech Venture).</summary>
    public const string Forrun = "FORRUN";

    /// <summary>Pickupp.</summary>
    public const string Pickup = "PICKUP";

    /// <summary>ECMS International Logistics Co..</summary>
    public const string Ecms = "ECMS";

    /// <summary>Intelipost (TMS for LATAM).</summary>
    public const string Intelipost = "INTELIPOST";

    /// <summary>Flash Express.</summary>
    public const string Flashexpress = "FLASHEXPRESS";

    /// <summary>STO Express.</summary>
    public const string CnSto = "CN_STO";

    /// <summary>SEKO Worldwide.</summary>
    public const string SekoSftp = "SEKO_SFTP";

    /// <summary>Home Delivery Solutions Ltd.</summary>
    public const string HomeDeliverySolutions = "HOME_DELIVERY_SOLUTIONS";

    /// <summary>DPD Hungary.</summary>
    public const string DpdHgry = "DPD_HGRY";

    /// <summary>Kerry Express (Vietnam) Co Ltd.</summary>
    public const string KerryttcVn = "KERRYTTC_VN";

    /// <summary>Joying Box.</summary>
    public const string JoyingBox = "JOYING_BOX";

    /// <summary>Total Express.</summary>
    public const string TotalExpress = "TOTAL_EXPRESS";

    /// <summary>ZJS International.</summary>
    public const string ZjsExpress = "ZJS_EXPRESS";

    /// <summary>STARKEN couriers.</summary>
    public const string Starken = "STARKEN";

    /// <summary>DemandShip.</summary>
    public const string Demandship = "DEMANDSHIP";

    /// <summary>DPEX.</summary>
    public const string CnDpex = "CN_DPEX";

    /// <summary>AuPost China.</summary>
    public const string AupostCn = "AUPOST_CN";

    /// <summary>Logisters.</summary>
    public const string Logisters = "LOGISTERS";

    /// <summary>Global Post.</summary>
    public const string Goglobalpost = "GOGLOBALPOST";

    /// <summary>GLS Czech Republic.</summary>
    public const string GlsCz = "GLS_CZ";

    /// <summary>Paack courier.</summary>
    public const string PaackWebhook = "PAACK_WEBHOOK";

    /// <summary>Grab courier.</summary>
    public const string GrabWebhook = "GRAB_WEBHOOK";

    /// <summary>Parcelpoint.</summary>
    public const string Parcelpoint = "PARCELPOINT";

    /// <summary>iCumulus.</summary>
    public const string Icumulus = "ICUMULUS";

    /// <summary>DAI Post.</summary>
    public const string Daiglobaltrack = "DAIGLOBALTRACK";

    /// <summary>i-parcel.</summary>
    public const string GlobalIparcel = "GLOBAL_IPARCEL";

    /// <summary>Yurtici Kargo.</summary>
    public const string YurticiKargo = "YURTICI_KARGO";

    /// <summary>PayPal Package.</summary>
    public const string CnPaypalPackage = "CN_PAYPAL_PACKAGE";

    /// <summary>Parcel To Post.</summary>
    public const string Parcel2Post = "PARCEL_2_POST";

    /// <summary>GLS Italy.</summary>
    public const string GlsIt = "GLS_IT";

    /// <summary>PIL Logistics (China) Co..</summary>
    public const string PilLogistics = "PIL_LOGISTICS";

    /// <summary>Heppner Internationale Spedition GmbH &amp; Co..</summary>
    public const string Heppner = "HEPPNER";

    /// <summary>Go!Express and logistics.</summary>
    public const string GeneralOvernight = "GENERAL_OVERNIGHT";

    /// <summary>Happy 2ThePoint.</summary>
    public const string Happy2point = "HAPPY2POINT";

    /// <summary>Chit Chats.</summary>
    public const string Chitchats = "CHITCHATS";

    /// <summary>Smooth Couriers.</summary>
    public const string Smooth = "SMOOTH";

    /// <summary>CL E-Logistics Solutions Limited.</summary>
    public const string CleLogistics = "CLE_LOGISTICS";

    /// <summary>Fiege Logistics.</summary>
    public const string Fiege = "FIEGE";

    /// <summary>M&amp;X cargo.</summary>
    public const string MxCargo = "MX_CARGO";

    /// <summary>Ziing Final Mile Inc.</summary>
    public const string Ziingfinalmile = "ZIINGFINALMILE";

    /// <summary>Dayton Freight.</summary>
    public const string DaytonFreight = "DAYTON_FREIGHT";

    /// <summary>TCS courier.</summary>
    public const string Tcs = "TCS";

    /// <summary>AEX Group.</summary>
    public const string Aex = "AEX";

    /// <summary>Hermes Germany.</summary>
    public const string HermesDe = "HERMES_DE";

    /// <summary>Routific.</summary>
    public const string RoutificWebhook = "ROUTIFIC_WEBHOOK";

    /// <summary>Globavend.</summary>
    public const string Globavend = "GLOBAVEND";

    /// <summary>CJ Logistics International.</summary>
    public const string CjLogistics = "CJ_LOGISTICS";

    /// <summary>The Pallet Network.</summary>
    public const string PalletNetwork = "PALLET_NETWORK";

    /// <summary>RAF Philippines.</summary>
    public const string RafPh = "RAF_PH";

    /// <summary>XDP Express.</summary>
    public const string UkXdp = "UK_XDP";

    /// <summary>Paper Express.</summary>
    public const string PaperExpress = "PAPER_EXPRESS";

    /// <summary>La Poste.</summary>
    public const string LaPosteSuivi = "LA_POSTE_SUIVI";

    /// <summary>Paquetexpress.</summary>
    public const string Paquetexpress = "PAQUETEXPRESS";

    /// <summary>liefery.</summary>
    public const string Liefery = "LIEFERY";

    /// <summary>Streck Transport.</summary>
    public const string StreckTransport = "STRECK_TRANSPORT";

    /// <summary>Pony express.</summary>
    public const string PonyExpress = "PONY_EXPRESS";

    /// <summary>Always Express.</summary>
    public const string AlwaysExpress = "ALWAYS_EXPRESS";

    /// <summary>GBS-Broker.</summary>
    public const string GbsBroker = "GBS_BROKER";

    /// <summary>City-Link Express.</summary>
    public const string CitylinkMy = "CITYLINK_MY";

    /// <summary>ALLJOY SUPPLY CHAIN.</summary>
    public const string Alljoy = "ALLJOY";

    /// <summary>yodel.</summary>
    public const string Yodel = "YODEL";

    /// <summary>Yodel Direct.</summary>
    public const string YodelDir = "YODEL_DIR";

    /// <summary>STONE3PL.</summary>
    public const string Stone3pl = "STONE3PL";

    /// <summary>ParcelPal.</summary>
    public const string ParcelpalWebhook = "PARCELPAL_WEBHOOK";

    /// <summary>DHL eCommerce Asia (API).</summary>
    public const string DhlEcomerceAsa = "DHL_ECOMERCE_ASA";

    /// <summary>J&amp;T Express Singapore.</summary>
    public const string Simplypost = "SIMPLYPOST";

    /// <summary>Kua Yue Express.</summary>
    public const string KyExpress = "KY_EXPRESS";

    /// <summary>shenzhen 1st International Logistics(Group)Co.</summary>
    public const string Shenzhen = "SHENZHEN";

    /// <summary>LaserShip.</summary>
    public const string UsLasership = "US_LASERSHIP";

    /// <summary>ucexpress.</summary>
    public const string UcExpre = "UC_EXPRE";

    /// <summary>DIDADI Logistics tech.</summary>
    public const string Didadi = "DIDADI";

    /// <summary>CJ Korea Express.</summary>
    public const string CjKr = "CJ_KR";

    /// <summary>DB Schenker B2B.</summary>
    public const string DbschenkerB2b = "DBSCHENKER_B2B";

    /// <summary>MXE Express.</summary>
    public const string Mxe = "MXE";

    /// <summary>CAE Delivers.</summary>
    public const string CaeDelivers = "CAE_DELIVERS";

    /// <summary>PFC Express.</summary>
    public const string Pfcexpress = "PFCEXPRESS";

    /// <summary>Whistl.</summary>
    public const string Whistl = "WHISTL";

    /// <summary>WePost Sdn Bhd.</summary>
    public const string Wepost = "WEPOST";

    /// <summary>DHL parcel Spain(www.dhl.com).</summary>
    public const string DhlParcelEs = "DHL_PARCEL_ES";

    /// <summary>DD Express Courier.</summary>
    public const string Ddexpress = "DDEXPRESS";

    /// <summary>Aramex Australia (formerly Fastway AU).</summary>
    public const string AramexAu = "ARAMEX_AU";

    /// <summary>Bneed courier.</summary>
    public const string Bneed = "BNEED";

    /// <summary>Kerry Express Hong Kong.</summary>
    public const string HkTgx = "HK_TGX";

    /// <summary>Latvijas Pasts.</summary>
    public const string LatvijasPasts = "LATVIJAS_PASTS";

    /// <summary>ViaEurope.</summary>
    public const string Viaeurope = "VIAEUROPE";

    /// <summary>Correo Uruguayo.</summary>
    public const string CorreoUy = "CORREO_UY";

    /// <summary>Chronopost france (www.chronopost.fr).</summary>
    public const string ChronopostFr = "CHRONOPOST_FR";

    /// <summary>J-Net.</summary>
    public const string JNet = "J_NET";

    /// <summary>6ls.com.</summary>
    public const string _6ls = "_6LS";

    /// <summary>Belpost.</summary>
    public const string BlrBelpost = "BLR_BELPOST";

    /// <summary>BirdSystem.</summary>
    public const string Birdsystem = "BIRDSYSTEM";

    /// <summary>DobroPost.</summary>
    public const string Dobropost = "DOBROPOST";

    /// <summary>Wahana express (www.wahana.com).</summary>
    public const string WahanaId = "WAHANA_ID";

    /// <summary>Weaship.</summary>
    public const string Weaship = "WEASHIP";

    /// <summary>Sonic Transportation &amp; Logistics.</summary>
    public const string Sonictl = "SONICTL";

    /// <summary>Shenzhen Jinghuada Logistics Co..</summary>
    public const string Kwt = "KWT";

    /// <summary>AFL LOGISTICS.</summary>
    public const string AfllogFtp = "AFLLOG_FTP";

    /// <summary>SkyNet Worldwide Express.</summary>
    public const string SkynetWorldwide = "SKYNET_WORLDWIDE";

    /// <summary>Nova Poshta (novaposhta.ua).</summary>
    public const string NovaPoshta = "NOVA_POSHTA";

    /// <summary>Seino.</summary>
    public const string Seino = "SEINO";

    /// <summary>SZENDEX.</summary>
    public const string Szendex = "SZENDEX";

    /// <summary>Bpost international.</summary>
    public const string BpostInt = "BPOST_INT";

    /// <summary>DB Schenker Sweden.</summary>
    public const string DbschenkerSv = "DBSCHENKER_SV";

    /// <summary>AO Deutschland.</summary>
    public const string AoDeutschland = "AO_DEUTSCHLAND";

    /// <summary>EU Fleet Solutions.</summary>
    public const string EuFleetSolutions = "EU_FLEET_SOLUTIONS";

    /// <summary>PCF Final Mile.</summary>
    public const string Pcfcorp = "PCFCORP";

    /// <summary>Link Bridge(BeiJing)international logistics co..</summary>
    public const string Linkbridge = "LINKBRIDGE";

    /// <summary>PT Prima Multi Cipta.</summary>
    public const string Primamulticipta = "PRIMAMULTICIPTA";

    /// <summary>Urbanfox.</summary>
    public const string Courex = "COUREX";

    /// <summary>Zajil Express Company.</summary>
    public const string ZajilExpress = "ZAJIL_EXPRESS";

    /// <summary>CollectCo.</summary>
    public const string Collectco = "COLLECTCO";

    /// <summary>J&amp;T EXPRESS MALAYSIA.</summary>
    public const string Jtexpress = "JTEXPRESS";

    /// <summary>FedEx® UK.</summary>
    public const string FedexUk = "FEDEX_UK";

    /// <summary>uShip courier.</summary>
    public const string Uship = "USHIP";

    /// <summary>PIXSELL LOGISTICS.</summary>
    public const string Pixsell = "PIXSELL";

    /// <summary>Shiptor.</summary>
    public const string Shiptor = "SHIPTOR";

    /// <summary>CDEK courier.</summary>
    public const string Cdek = "CDEK";

    /// <summary>ViettelPost.</summary>
    public const string VnmViettelpost = "VNM_VIETTELPOST";

    /// <summary>CJ Century.</summary>
    public const string CjCentury = "CJ_CENTURY";

    /// <summary>GSO(GLS-USA).</summary>
    public const string Gso = "GSO";

    /// <summary>VIWO IoT.</summary>
    public const string Viwo = "VIWO";

    /// <summary>SKYBOX.</summary>
    public const string Skybox = "SKYBOX";

    /// <summary>Kerry TJ Logistics.</summary>
    public const string Kerrytj = "KERRYTJ";

    /// <summary>Nhat Tin Logistics.</summary>
    public const string NtlogisticsVn = "NTLOGISTICS_VN";

    /// <summary>lightning monkey.</summary>
    public const string SdhScm = "SDH_SCM";

    /// <summary>Zinc courier.</summary>
    public const string Zinc = "ZINC";

    /// <summary>DPE South Africa.</summary>
    public const string DpeSouthAfrc = "DPE_SOUTH_AFRC";

    /// <summary>Czech Post.</summary>
    public const string CeskaCz = "CESKA_CZ";

    /// <summary>ACS Courier.</summary>
    public const string AcsGr = "ACS_GR";

    /// <summary>DealerSend.</summary>
    public const string Dealersend = "DEALERSEND";

    /// <summary>Jocom.</summary>
    public const string Jocom = "JOCOM";

    /// <summary>CSE courier.</summary>
    public const string Cse = "CSE";

    /// <summary>TForce Final Mile.</summary>
    public const string TforceFinalmile = "TFORCE_FINALMILE";

    /// <summary>ShipGate.</summary>
    public const string ShipGate = "SHIP_GATE";

    /// <summary>SHIPTER.</summary>
    public const string Shipter = "SHIPTER";

    /// <summary>National Sameday.</summary>
    public const string NationalSameday = "NATIONAL_SAMEDAY";

    /// <summary>YunExpress.</summary>
    public const string Yunexpress = "YUNEXPRESS";

    /// <summary>AliExpress Standard Shipping.</summary>
    public const string Cainiao = "CAINIAO";

    /// <summary>DMSMatrix.</summary>
    public const string DmsMatrix = "DMS_MATRIX";

    /// <summary>Directlog (www.directlog.com.br).</summary>
    public const string Directlog = "DIRECTLOG";

    /// <summary>Asendia USA.</summary>
    public const string AsendiaUs = "ASENDIA_US";

    /// <summary>3JMS Logistics.</summary>
    public const string _3jmslogistics = "_3JMSLOGISTICS";

    /// <summary>LICCARDI EXPRESS COURIER.</summary>
    public const string LiccardiExpress = "LICCARDI_EXPRESS";

    /// <summary>SkyPostal.</summary>
    public const string SkyPostal = "SKY_POSTAL";

    /// <summary>cnwangtong.</summary>
    public const string Cnwangtong = "CNWANGTONG";

    /// <summary>ostnord denmark.</summary>
    public const string PostnordLogisticsDk = "POSTNORD_LOGISTICS_DK";

    /// <summary>Logistika.</summary>
    public const string Logistika = "LOGISTIKA";

    /// <summary>Celeritas Transporte.</summary>
    public const string Celeritas = "CELERITAS";

    /// <summary>Pressio.</summary>
    public const string Pressiode = "PRESSIODE";

    /// <summary>Shree Maruti Courier Services Pvt Ltd.</summary>
    public const string ShreeMaruti = "SHREE_MARUTI";

    /// <summary>Logistic Worldwide Express (LWE Honkong).</summary>
    public const string LogisticsworldwideHk = "LOGISTICSWORLDWIDE_HK";

    /// <summary>eFEx (E-Commerce Fulfillment &amp; Express).</summary>
    public const string Efex = "EFEX";

    /// <summary>Lotte Global Logistics.</summary>
    public const string Lotte = "LOTTE";

    /// <summary>Lone Star Overnight.</summary>
    public const string Lonestar = "LONESTAR";

    /// <summary>Aprisa Express.</summary>
    public const string Aprisaexpress = "APRISAEXPRESS";

    /// <summary>BEL North Russia.</summary>
    public const string BelRs = "BEL_RS";

    /// <summary>OSM Worldwide.</summary>
    public const string OsmWorldwide = "OSM_WORLDWIDE";

    /// <summary>Westgate Global.</summary>
    public const string WestgateGl = "WESTGATE_GL";

    /// <summary>Fasttrack.</summary>
    public const string Fastrack = "FASTRACK";

    /// <summary>DTD Express.</summary>
    public const string DtdExpr = "DTD_EXPR";

    /// <summary>AlfaTrex.</summary>
    public const string Alfatrex = "ALFATREX";

    /// <summary>ProMed Delivery.</summary>
    public const string Promeddelivery = "PROMEDDELIVERY";

    /// <summary>Thabit Logistics.</summary>
    public const string ThabitLogistics = "THABIT_LOGISTICS";

    /// <summary>HCT LOGISTICS CO.LTD..</summary>
    public const string HctLogistics = "HCT_LOGISTICS";

    /// <summary>Carry-Flap Co..</summary>
    public const string CarryFlap = "CARRY_FLAP";

    /// <summary>Old Dominion Freight Line.</summary>
    public const string UsOldDominion = "US_OLD_DOMINION";

    /// <summary>ANICAM BOX EXPRESS.</summary>
    public const string AnicamBox = "ANICAM_BOX";

    /// <summary>WanbExpress.</summary>
    public const string Wanbexpress = "WANBEXPRESS";

    /// <summary>An Post.</summary>
    public const string AnPost = "AN_POST";

    /// <summary>DPD Local.</summary>
    public const string DpdLocal = "DPD_LOCAL";

    /// <summary>Stallion Express.</summary>
    public const string Stallionexpress = "STALLIONEXPRESS";

    /// <summary>RaidereX.</summary>
    public const string Raiderex = "RAIDEREX";

    /// <summary>ShopfansRU LLC.</summary>
    public const string Shopfans = "SHOPFANS";

    /// <summary>Kyungdong Parcel.</summary>
    public const string KyungdongParcel = "KYUNGDONG_PARCEL";

    /// <summary>Champion Logistics.</summary>
    public const string ChampionLogistics = "CHAMPION_LOGISTICS";

    /// <summary>PICK UPP (Singapore).</summary>
    public const string PickuppSgp = "PICKUPP_SGP";

    /// <summary>Morning Express.</summary>
    public const string MorningExpress = "MORNING_EXPRESS";

    /// <summary>NACEX.</summary>
    public const string Nacex = "NACEX";

    /// <summary>SortHub courier.</summary>
    public const string ThenileWebhook = "THENILE_WEBHOOK";

    /// <summary>Holisol.</summary>
    public const string Holisol = "HOLISOL";

    /// <summary>LBC EXPRESS INC..</summary>
    public const string LbcexpressFtp = "LBCEXPRESS_FTP";

    /// <summary>KURASI.</summary>
    public const string Kurasi = "KURASI";

    /// <summary>USF Reddaway.</summary>
    public const string UsfReddaway = "USF_REDDAWAY";

    /// <summary>APG eCommerce Solutions.</summary>
    public const string Apg = "APG";

    /// <summary>BoxC courier.</summary>
    public const string CnBoxc = "CN_BOXC";

    /// <summary>ECOSCOOTING.</summary>
    public const string Ecoscooting = "ECOSCOOTING";

    /// <summary>Mainway.</summary>
    public const string Mainway = "MAINWAY";

    /// <summary>Paperfly Private Limited.</summary>
    public const string Paperfly = "PAPERFLY";

    /// <summary>Hound Express.</summary>
    public const string Houndexpress = "HOUNDEXPRESS";

    /// <summary>Boxberry courier.</summary>
    public const string BoxBerry = "BOX_BERRY";

    /// <summary>EP-Box courier.</summary>
    public const string EpBox = "EP_BOX";

    /// <summary>Plus UK Logistics.</summary>
    public const string PlusLogUk = "PLUS_LOG_UK";

    /// <summary>Fulfilla.</summary>
    public const string Fulfilla = "FULFILLA";

    /// <summary>ASE KARGO.</summary>
    public const string Ase = "ASE";

    /// <summary>MailPlus.</summary>
    public const string MailPlus = "MAIL_PLUS";

    /// <summary>XPO logistics.</summary>
    public const string XpoLogistics = "XPO_LOGISTICS";

    /// <summary>wnDirect.</summary>
    public const string Wndirect = "WNDIRECT";

    /// <summary>Cloudwish Asia.</summary>
    public const string CloudwishAsia = "CLOUDWISH_ASIA";

    /// <summary>Zeleris.</summary>
    public const string Zeleris = "ZELERIS";

    /// <summary>Gio Express.</summary>
    public const string GioExpress = "GIO_EXPRESS";

    /// <summary>OCS WORLDWIDE.</summary>
    public const string OcsWorldwide = "OCS_WORLDWIDE";

    /// <summary>ARK Logistics.</summary>
    public const string ArkLogistics = "ARK_LOGISTICS";

    /// <summary>Aquiline.</summary>
    public const string Aquiline = "AQUILINE";

    /// <summary>Pilot Freight Services.</summary>
    public const string PilotFreight = "PILOT_FREIGHT";

    /// <summary>Qwintry Logistics.</summary>
    public const string Qwintry = "QWINTRY";

    /// <summary>Danske Fragtaend.</summary>
    public const string DanskeFragt = "DANSKE_FRAGT";

    /// <summary>Carriers courier.</summary>
    public const string Carriers = "CARRIERS";

    /// <summary>Rivo (Air canada).</summary>
    public const string AirCanadaGlobal = "AIR_CANADA_GLOBAL";

    /// <summary>PRESIDENT TRANSNET CORP.</summary>
    public const string PresidentTrans = "PRESIDENT_TRANS";

    /// <summary>STEP FORWARD FREIGHT SERVICE CO LTD.</summary>
    public const string Stepforwardfs = "STEPFORWARDFS";

    /// <summary>Skynet UK.</summary>
    public const string SkynetUk = "SKYNET_UK";

    /// <summary>PITT OHIO.</summary>
    public const string Pittohio = "PITTOHIO";

    /// <summary>Correos Express.</summary>
    public const string CorreosExpress = "CORREOS_EXPRESS";

    /// <summary>RL Carriers.</summary>
    public const string RlUs = "RL_US";

    /// <summary>Destiny Transportation.</summary>
    public const string Destiny = "DESTINY";

    /// <summary>Yodel (www.yodel.co.uk).</summary>
    public const string UkYodel = "UK_YODEL";

    /// <summary>CometTech.</summary>
    public const string CometTech = "COMET_TECH";

    /// <summary>DHL Parcel Russia.</summary>
    public const string DhlParcelRu = "DHL_PARCEL_RU";

    /// <summary>TNT Reference.</summary>
    public const string TntRefr = "TNT_REFR";

    /// <summary>Shree Anjani Courier.</summary>
    public const string ShreeAnjaniCourier = "SHREE_ANJANI_COURIER";

    /// <summary>Mikropakket Belgium.</summary>
    public const string MikropakketBe = "MIKROPAKKET_BE";

    /// <summary>RETS express.</summary>
    public const string EtsExpress = "ETS_EXPRESS";

    /// <summary>Colis Privé.</summary>
    public const string ColisPrive = "COLIS_PRIVE";

    /// <summary>Yunda Express.</summary>
    public const string CnYunda = "CN_YUNDA";

    /// <summary>AAA Cooper.</summary>
    public const string AaaCooper = "AAA_COOPER";

    /// <summary>Rocket Parcel International.</summary>
    public const string RocketParcel = "ROCKET_PARCEL";

    /// <summary>360 Lion Express.</summary>
    public const string _360lion = "_360LION";

    /// <summary>PANDU.</summary>
    public const string Pandu = "PANDU";

    /// <summary>PROFESSIONAL COURIERS.</summary>
    public const string ProfessionalCouriers = "PROFESSIONAL_COURIERS";

    /// <summary>FLYTEXPRESS.</summary>
    public const string Flytexpress = "FLYTEXPRESS";

    /// <summary>LOGISTICSWORLDWIDE MY.</summary>
    public const string LogisticsworldwideMy = "LOGISTICSWORLDWIDE_MY";

    /// <summary>CORREOS DE ESPANA.</summary>
    public const string CorreosDeEspana = "CORREOS_DE_ESPANA";

    /// <summary>IMX.</summary>
    public const string Imx = "IMX";

    /// <summary>FOUR PX EXPRESS.</summary>
    public const string FourPxExpress = "FOUR_PX_EXPRESS";

    /// <summary>XPRESSBEES.</summary>
    public const string Xpressbees = "XPRESSBEES";

    /// <summary>pickupp_vnm.</summary>
    public const string PickuppVnm = "PICKUPP_VNM";

    /// <summary>startrack_express.</summary>
    public const string StartrackExpress = "STARTRACK_EXPRESS";

    /// <summary>fr_colissimo.</summary>
    public const string FrColissimo = "FR_COLISSIMO";

    /// <summary>nacex_spain_reference.</summary>
    public const string NacexSpainReference = "NACEX_SPAIN_REFERENCE";

    /// <summary>dhl_supply_chain_au.</summary>
    public const string DhlSupplyChainAu = "DHL_SUPPLY_CHAIN_AU";

    /// <summary>Eshipping.</summary>
    public const string Eshipping = "ESHIPPING";

    /// <summary>SHREE TIRUPATI COURIER SERVICES PVT. LTD..</summary>
    public const string Shreetirupati = "SHREETIRUPATI";

    /// <summary>HX Express.</summary>
    public const string HxExpress = "HX_EXPRESS";

    /// <summary>INDOPAKET.</summary>
    public const string Indopaket = "INDOPAKET";

    /// <summary>17 Post Service.</summary>
    public const string Cn17post = "CN_17POST";

    /// <summary>K1 Express.</summary>
    public const string K1Express = "K1_EXPRESS";

    /// <summary>CJ GLS.</summary>
    public const string CjGls = "CJ_GLS";

    /// <summary>GDEX courier.</summary>
    public const string MysGdex = "MYS_GDEX";

    /// <summary>Nationex courier.</summary>
    public const string Nationex = "NATIONEX";

    /// <summary>Anjun couriers.</summary>
    public const string Anjun = "ANJUN";

    /// <summary>FarGood.</summary>
    public const string Fargood = "FARGOOD";

    /// <summary>SMG Direct.</summary>
    public const string SmgExpress = "SMG_EXPRESS";

    /// <summary>RZY Express.</summary>
    public const string Rzyexpress = "RZYEXPRESS";

    /// <summary>Southeastern Freight Lines.</summary>
    public const string Sefl = "SEFL";

    /// <summary>TNT-Click Italy.</summary>
    public const string TntClickIt = "TNT_CLICK_IT";

    /// <summary>Haidaibao.</summary>
    public const string Hdb = "HDB";

    /// <summary>Hipshipper.</summary>
    public const string Hipshipper = "HIPSHIPPER";

    /// <summary>RPX Logistics.</summary>
    public const string Rpxlogistics = "RPXLOGISTICS";

    /// <summary>Kuehne + Nagel.</summary>
    public const string Kuehne = "KUEHNE";

    /// <summary>Nexive (TNT Post Italy).</summary>
    public const string ItNexive = "IT_NEXIVE";

    /// <summary>PTS courier.</summary>
    public const string Pts = "PTS";

    /// <summary>Swiss Post FTP.</summary>
    public const string SwissPostFtp = "SWISS_POST_FTP";

    /// <summary>Fastrak Services.</summary>
    public const string FastrkServ = "FASTRK_SERV";

    /// <summary>4-72 Entregando.</summary>
    public const string _472 = "_4_72";

    /// <summary>YRC courier.</summary>
    public const string UsYrc = "US_YRC";

    /// <summary>PostNL International 3S.</summary>
    public const string PostnlIntl3s = "POSTNL_INTL_3S";

    /// <summary>Yilian (Elian) Supply Chain.</summary>
    public const string ElianPost = "ELIAN_POST";

    /// <summary>Cubyn.</summary>
    public const string Cubyn = "CUBYN";

    /// <summary>Saudi Post.</summary>
    public const string SauSaudiPost = "SAU_SAUDI_POST";

    /// <summary>ABX Express.</summary>
    public const string AbxexpressMy = "ABXEXPRESS_MY";

    /// <summary>HUAHANG EXPRESS.</summary>
    public const string HuahanExpress = "HUAHAN_EXPRESS";

    /// <summary>Eshun international Logistic.</summary>
    public const string ZesExpress = "ZES_EXPRESS";

    /// <summary>ZeptoExpress.</summary>
    public const string ZeptoExpress = "ZEPTO_EXPRESS";

    /// <summary>Skynet World Wide Express South Africa.</summary>
    public const string SkynetZa = "SKYNET_ZA";

    /// <summary>Zeek2Door.</summary>
    public const string Zeek2Door = "ZEEK_2_DOOR";

    /// <summary>Blink.</summary>
    public const string Blinklastmile = "BLINKLASTMILE";

    /// <summary>UkrPoshta.</summary>
    public const string PostaUkr = "POSTA_UKR";

    /// <summary>C.H. Robinson Worldwide.</summary>
    public const string Chrobinson = "CHROBINSON";

    /// <summary>Post56.</summary>
    public const string CnPost56 = "CN_POST56";

    /// <summary>Courant Plus.</summary>
    public const string CourantPlus = "COURANT_PLUS";

    /// <summary>Scudex Express.</summary>
    public const string ScudexExpress = "SCUDEX_EXPRESS";

    /// <summary>ShipEntegra.</summary>
    public const string Shipentegra = "SHIPENTEGRA";

    /// <summary>B2C courier Europe.</summary>
    public const string BTwoCEurope = "B_TWO_C_EUROPE";

    /// <summary>Cope Sensitive Freight.</summary>
    public const string Cope = "COPE";

    /// <summary>Gati-KWE.</summary>
    public const string IndGati = "IND_GATI";

    /// <summary>WishPost.</summary>
    public const string CnWishpost = "CN_WISHPOST";

    /// <summary>NACEX Spain.</summary>
    public const string NacexEs = "NACEX_ES";

    /// <summary>TAQBIN Hong Kong.</summary>
    public const string TaqbinHk = "TAQBIN_HK";

    /// <summary>GlobalTranz.</summary>
    public const string Globaltranz = "GLOBALTRANZ";

    /// <summary>Qingdao HKD International Logistics.</summary>
    public const string Hkd = "HKD";

    /// <summary>BJS Distribution courier.</summary>
    public const string Bjshomedelivery = "BJSHOMEDELIVERY";

    /// <summary>Omniva.</summary>
    public const string Omniva = "OMNIVA";

    /// <summary>Sutton Transport.</summary>
    public const string Sutton = "SUTTON";

    /// <summary>Panther Reference.</summary>
    public const string PantherReference = "PANTHER_REFERENCE";

    /// <summary>SFC Service.</summary>
    public const string Sfcservice = "SFCSERVICE";

    /// <summary>LTL COURIER.</summary>
    public const string Ltl = "LTL";

    /// <summary>Park N Parcel.</summary>
    public const string Parknparcel = "PARKNPARCEL";

    /// <summary>Spring GDS.</summary>
    public const string SpringGds = "SPRING_GDS";

    /// <summary>ECexpress.</summary>
    public const string Ecexpress = "ECEXPRESS";

    /// <summary>Interparcel Australia.</summary>
    public const string InterparcelAu = "INTERPARCEL_AU";

    /// <summary>Agility.</summary>
    public const string Agility = "AGILITY";

    /// <summary>XL Express.</summary>
    public const string XlExpress = "XL_EXPRESS";

    /// <summary>Ader couriers.</summary>
    public const string Aderonline = "ADERONLINE";

    /// <summary>Direct Couriers.</summary>
    public const string Directcouriers = "DIRECTCOURIERS";

    /// <summary>Planzer Group.</summary>
    public const string Planzer = "PLANZER";

    /// <summary>Sending Transporte Urgente y Comunicacion.</summary>
    public const string Sending = "SENDING";

    /// <summary>Ninjavan Webhook.</summary>
    public const string NinjavanWb = "NINJAVAN_WB";

    /// <summary>Nationwide Express Courier Services Bhd (www.nationwide.com.my).</summary>
    public const string NationwideMy = "NATIONWIDE_MY";

    /// <summary>Sendit.</summary>
    public const string Sendit = "SENDIT";

    /// <summary>Arrow XL.</summary>
    public const string GbArrow = "GB_ARROW";

    /// <summary>GoJavas.</summary>
    public const string IndGojavas = "IND_GOJAVAS";

    /// <summary>Korea Post.</summary>
    public const string Kpost = "KPOST";

    /// <summary>DHL Freight.</summary>
    public const string DhlFreight = "DHL_FREIGHT";

    /// <summary>Bluecare Express Ltd.</summary>
    public const string Bluecare = "BLUECARE";

    /// <summary>jindouyun courier.</summary>
    public const string Jindouyun = "JINDOUYUN";

    /// <summary>Trackon Couriers Pvt. Ltd.</summary>
    public const string Trackon = "TRACKON";

    /// <summary>Tuffnells Parcels Express.</summary>
    public const string GbTuffnells = "GB_TUFFNELLS";

    /// <summary>TRUMPCARD LLC.</summary>
    public const string Trumpcard = "TRUMPCARD";

    /// <summary>eTotal Solution Limited.</summary>
    public const string Etotal = "ETOTAL";

    /// <summary>Zeek courier.</summary>
    public const string SfplusWebhook = "SFPLUS_WEBHOOK";

    /// <summary>SEKO Logistics.</summary>
    public const string Sekologistics = "SEKOLOGISTICS";

    /// <summary>Hermes Einrichtungs Service GmbH &amp; Co. KG.</summary>
    public const string Hermes2mannHandling = "HERMES_2MANN_HANDLING";

    /// <summary>DPD Local reference.</summary>
    public const string DpdLocalRef = "DPD_LOCAL_REF";

    /// <summary>United Delivery Service.</summary>
    public const string Uds = "UDS";

    /// <summary>Specialised Freight.</summary>
    public const string ZaSpecialisedFreight = "ZA_SPECIALISED_FREIGHT";

    /// <summary>Kerry Express Thailand.</summary>
    public const string ThaKerry = "THA_KERRY";

    /// <summary>SEUR International.</summary>
    public const string PrtIntSeur = "PRT_INT_SEUR";

    /// <summary>Correios Brazil.</summary>
    public const string BraCorreios = "BRA_CORREIOS";

    /// <summary>New Zealand Post.</summary>
    public const string NzNzPost = "NZ_NZ_POST";

    /// <summary>Equick China.</summary>
    public const string CnEquick = "CN_EQUICK";

    /// <summary>Malaysia Post EMS / Pos Laju.</summary>
    public const string MysEms = "MYS_EMS";

    /// <summary>Norsk Global.</summary>
    public const string GbNorsk = "GB_NORSK";

    /// <summary>MRW spain.</summary>
    public const string EspMrw = "ESP_MRW";

    /// <summary>Packlink.</summary>
    public const string EspPacklink = "ESP_PACKLINK";

    /// <summary>Kangaroo Worldwide Express.</summary>
    public const string KangarooMy = "KANGAROO_MY";

    /// <summary>RPX Online.</summary>
    public const string Rpx = "RPX";

    /// <summary>XDP Express Reference.</summary>
    public const string XdpUkReference = "XDP_UK_REFERENCE";

    /// <summary>ninja van (www.ninjavan.co).</summary>
    public const string NinjavanMy = "NINJAVAN_MY";

    /// <summary>Adicional Logistics.</summary>
    public const string Adicional = "ADICIONAL";

    /// <summary>Red Carpet Logistics.</summary>
    public const string Roadbull = "ROADBULL";

    /// <summary>Yakit courier.</summary>
    public const string Yakit = "YAKIT";

    /// <summary>MailAmericas.</summary>
    public const string Mailamericas = "MAILAMERICAS";

    /// <summary>Mikropakket.</summary>
    public const string Mikropakket = "MIKROPAKKET";

    /// <summary>Dynamic Logistics.</summary>
    public const string Dynalogic = "DYNALOGIC";

    /// <summary>DHL Spain(www.dhl.com).</summary>
    public const string DhlEs = "DHL_ES";

    /// <summary>DHL Parcel NL.</summary>
    public const string DhlParcelNl = "DHL_PARCEL_NL";

    /// <summary>DHL Global Mail Asia (www.dhl.com).</summary>
    public const string DhlGlobalMailAsia = "DHL_GLOBAL_MAIL_ASIA";

    /// <summary>Dawn Wing.</summary>
    public const string DawnWing = "DAWN_WING";

    /// <summary>Geniki Taxydromiki.</summary>
    public const string GenikiGr = "GENIKI_GR";

    /// <summary>hermesworld_uk.</summary>
    public const string HermesworldUk = "HERMESWORLD_UK";

    /// <summary>Alphafast (www.alphafast.com).</summary>
    public const string Alphafast = "ALPHAFAST";

    /// <summary>buylogic.</summary>
    public const string Buylogic = "BUYLOGIC";

    /// <summary>Ekart logistics (ekartlogistics.com).</summary>
    public const string Ekart = "EKART";

    /// <summary>mexico senda express.</summary>
    public const string MexSenda = "MEX_SENDA";

    /// <summary>SFC.</summary>
    public const string SfcLogistics = "SFC_LOGISTICS";

    /// <summary>Posta Serbia.</summary>
    public const string PostSerbia = "POST_SERBIA";

    /// <summary>Delhivery India.</summary>
    public const string IndDelhivery = "IND_DELHIVERY";

    /// <summary>DPD Germany.</summary>
    public const string DeDpdDelistrack = "DE_DPD_DELISTRACK";

    /// <summary>RPD2man Deliveries.</summary>
    public const string Rpd2man = "RPD2MAN";

    /// <summary>SF Express (www.sf-express.com).</summary>
    public const string CnSfExpress = "CN_SF_EXPRESS";

    /// <summary>Yanwen Logistics.</summary>
    public const string Yanwen = "YANWEN";

    /// <summary>Skynet Malaysia.</summary>
    public const string MysSkynet = "MYS_SKYNET";

    /// <summary>correos mexico.</summary>
    public const string CorreosDeMexico = "CORREOS_DE_MEXICO";

    /// <summary>CBL Logistica.</summary>
    public const string CblLogistica = "CBL_LOGISTICA";

    /// <summary>Estafeta (www.estafeta.com).</summary>
    public const string MexEstafeta = "MEX_ESTAFETA";

    /// <summary>Austrian Post (Registered).</summary>
    public const string AuAustrianPost = "AU_AUSTRIAN_POST";

    /// <summary>Rincos.</summary>
    public const string Rincos = "RINCOS";

    /// <summary>DHL Netherland.</summary>
    public const string NldDhl = "NLD_DHL";

    /// <summary>Russian post.</summary>
    public const string RussianPost = "RUSSIAN_POST";

    /// <summary>CouriersPlease (couriersplease.com.au).</summary>
    public const string CouriersPlease = "COURIERS_PLEASE";

    /// <summary>PostNord Logistics.</summary>
    public const string PostnordLogistics = "POSTNORD_LOGISTICS";

    /// <summary>Fedex.</summary>
    public const string Fedex = "FEDEX";

    /// <summary>DPE Express.</summary>
    public const string DpeExpress = "DPE_EXPRESS";

    /// <summary>DPD.</summary>
    public const string Dpd = "DPD";

    /// <summary>ADSone.</summary>
    public const string Adsone = "ADSONE";

    /// <summary>JNE Express (Jalur Nugraha Ekakurir).</summary>
    public const string IdnJne = "IDN_JNE";

    /// <summary>The Courier Guy.</summary>
    public const string Thecourierguy = "THECOURIERGUY";

    /// <summary>CNE Express.</summary>
    public const string Cnexps = "CNEXPS";

    /// <summary>Chronopost Portugal.</summary>
    public const string PrtChronopost = "PRT_CHRONOPOST";

    /// <summary>Landmark Global.</summary>
    public const string LandmarkGlobal = "LANDMARK_GLOBAL";

    /// <summary>DHL International.</summary>
    public const string ItDhlEcommerce = "IT_DHL_ECOMMERCE";

    /// <summary>NACEX Spain.</summary>
    public const string EspNacex = "ESP_NACEX";

    /// <summary>CTT Portugal.</summary>
    public const string PrtCtt = "PRT_CTT";

    /// <summary>Kiala.</summary>
    public const string BeKiala = "BE_KIALA";

    /// <summary>Asendia UK.</summary>
    public const string AsendiaUk = "ASENDIA_UK";

    /// <summary>TNT global.</summary>
    public const string GlobalTnt = "GLOBAL_TNT";

    /// <summary>Iceland Post.</summary>
    public const string PosturIs = "POSTUR_IS";

    /// <summary>eParcel Korea.</summary>
    public const string EparcelKr = "EPARCEL_KR";

    /// <summary>InPost Paczkomaty.</summary>
    public const string InpostPaczkomaty = "INPOST_PACZKOMATY";

    /// <summary>Poste italiane (www.poste.it).</summary>
    public const string ItPosteItalia = "IT_POSTE_ITALIA";

    /// <summary>Bpost (www.bpost.be).</summary>
    public const string BeBpost = "BE_BPOST";

    /// <summary>Poczta Polska (www.poczta-polska.pl).</summary>
    public const string PlPocztaPolska = "PL_POCZTA_POLSKA";

    /// <summary>Malaysia Post.</summary>
    public const string MysMysPost = "MYS_MYS_POST";

    /// <summary>Singapore Post.</summary>
    public const string SgSgPost = "SG_SG_POST";

    /// <summary>Thailand Post (www.thailandpost.co.th).</summary>
    public const string ThaThailandPost = "THA_THAILAND_POST";

    /// <summary>LexShip.</summary>
    public const string Lexship = "LEXSHIP";

    /// <summary>Fastway New Zealand.</summary>
    public const string FastwayNz = "FASTWAY_NZ";

    /// <summary>DHL Supply Chain Australia.</summary>
    public const string DhlAu = "DHL_AU";

    /// <summary>Cosmetics Now.</summary>
    public const string Costmeticsnow = "COSTMETICSNOW";

    /// <summary>PFL.</summary>
    public const string Pflogistics = "PFLOGISTICS";

    /// <summary>Loomis Express.</summary>
    public const string LoomisExpress = "LOOMIS_EXPRESS";

    /// <summary>GLS Italy.</summary>
    public const string GlsItaly = "GLS_ITALY";

    /// <summary>Line Clear Express &amp; Logistics Sdn Bhd.</summary>
    public const string Line = "LINE";

    /// <summary>Gel Express Logistik.</summary>
    public const string GelExpress = "GEL_EXPRESS";

    /// <summary>Huodull.</summary>
    public const string Huodull = "HUODULL";

    /// <summary>Ninja van Singapore.</summary>
    public const string NinjavanSg = "NINJAVAN_SG";

    /// <summary>Janio Asia.</summary>
    public const string Janio = "JANIO";

    /// <summary>AO Logistics.</summary>
    public const string AoCourier = "AO_COURIER";

    /// <summary>BRT Bartolini(Sender Reference).</summary>
    public const string BrtItSenderRef = "BRT_IT_SENDER_REF";

    /// <summary>SAILPOST.</summary>
    public const string Sailpost = "SAILPOST";

    /// <summary>Lalamove.</summary>
    public const string Lalamove = "LALAMOVE";

    /// <summary>NEW ZEALAND COURIERS.</summary>
    public const string NewzealandCouriers = "NEWZEALAND_COURIERS";

    /// <summary>Etomars.</summary>
    public const string Etomars = "ETOMARS";

    /// <summary>VIR Transport.</summary>
    public const string Virtransport = "VIRTRANSPORT";

    /// <summary>Wizmo.</summary>
    public const string Wizmo = "WIZMO";

    /// <summary>Palletways.</summary>
    public const string Palletways = "PALLETWAYS";

    /// <summary>i-dika.</summary>
    public const string IDika = "I_DIKA";

    /// <summary>CFL Logistics.</summary>
    public const string CflLogistics = "CFL_LOGISTICS";

    /// <summary>GEM Worldwide.</summary>
    public const string Gemworldwide = "GEMWORLDWIDE";

    /// <summary>Tai Wan Global Business.</summary>
    public const string GlobalExpress = "GLOBAL_EXPRESS";

    /// <summary>Transgroup courier.</summary>
    public const string LogistyxTransgroup = "LOGISTYX_TRANSGROUP";

    /// <summary>West Bank Courier.</summary>
    public const string WestbankCourier = "WESTBANK_COURIER";

    /// <summary>Arco Spedizioni SP.</summary>
    public const string ArcoSpedizioni = "ARCO_SPEDIZIONI";

    /// <summary>YDH express.</summary>
    public const string YdhExpress = "YDH_EXPRESS";

    /// <summary>Parcelink Logistics.</summary>
    public const string Parcelinklogistics = "PARCELINKLOGISTICS";

    /// <summary>CND Express.</summary>
    public const string Cndexpress = "CNDEXPRESS";

    /// <summary>NOX NightTimeExpress.</summary>
    public const string NoxNightTimeExpress = "NOX_NIGHT_TIME_EXPRESS";

    /// <summary>Aeronet couriers.</summary>
    public const string Aeronet = "AERONET";

    /// <summary>LTIAN EXP.</summary>
    public const string Ltianexp = "LTIANEXP";

    /// <summary>Integra2.</summary>
    public const string Integra2Ftp = "INTEGRA2_FTP";

    /// <summary>PARCEL ONE.</summary>
    public const string Parcelone = "PARCELONE";

    /// <summary>Innight Express Germany GmbH (nox NachtExpress).</summary>
    public const string NoxNachtexpress = "NOX_NACHTEXPRESS";

    /// <summary>China Post.</summary>
    public const string CnChinaPostEms = "CN_CHINA_POST_EMS";

    /// <summary>Chukou1.</summary>
    public const string Chukou1 = "CHUKOU1";

    /// <summary>GLS General Logistics Systems Slovakia s.r.o..</summary>
    public const string GlsSlov = "GLS_SLOV";

    /// <summary>OrangeDS (Orange Distribution Solutions Inc).</summary>
    public const string OrangeDs = "ORANGE_DS";

    /// <summary>Joom Logistics.</summary>
    public const string JoomLogis = "JOOM_LOGIS";

    /// <summary>StarTrack (startrack.com.au).</summary>
    public const string AusStartrack = "AUS_STARTRACK";

    /// <summary>dhl Global.</summary>
    public const string Dhl = "DHL";

    /// <summary>APC postal logistics germany.</summary>
    public const string GbApc = "GB_APC";

    /// <summary>Bonds Courier Service (bondscouriers.com.au).</summary>
    public const string Bondscouriers = "BONDSCOURIERS";

    /// <summary>Japan Post.</summary>
    public const string JpnJapanPost = "JPN_JAPAN_POST";

    /// <summary>United States Postal Service.</summary>
    public const string Usps = "USPS";

    /// <summary>WinIt.</summary>
    public const string Winit = "WINIT";

    /// <summary>OCA Argentina.</summary>
    public const string ArgOca = "ARG_OCA";

    /// <summary>Taiwan Post.</summary>
    public const string TwTaiwanPost = "TW_TAIWAN_POST";

    /// <summary>DMM Network.</summary>
    public const string DmmNetwork = "DMM_NETWORK";

    /// <summary>TNT Express.</summary>
    public const string Tnt = "TNT";

    /// <summary>BH Posta (www.posta.ba).</summary>
    public const string BhPosta = "BH_POSTA";

    /// <summary>Postnord sweden.</summary>
    public const string SwePostnord = "SWE_POSTNORD";

    /// <summary>Canada Post.</summary>
    public const string CaCanadaPost = "CA_CANADA_POST";

    /// <summary>Wiseloads.</summary>
    public const string Wiseloads = "WISELOADS";

    /// <summary>Asendia HonKong.</summary>
    public const string AsendiaHk = "ASENDIA_HK";

    /// <summary>GLS Netherland.</summary>
    public const string NldGls = "NLD_GLS";

    /// <summary>Redpack.</summary>
    public const string MexRedpack = "MEX_REDPACK";

    /// <summary>Jet-Ship Worldwide.</summary>
    public const string JetShip = "JET_SHIP";

    /// <summary>DHL Express.</summary>
    public const string DeDhlExpress = "DE_DHL_EXPRESS";

    /// <summary>Ninja van Thai.</summary>
    public const string NinjavanThai = "NINJAVAN_THAI";

    /// <summary>Raben Group.</summary>
    public const string RabenGroup = "RABEN_GROUP";

    /// <summary>ASM(GLS Spain).</summary>
    public const string EspAsm = "ESP_ASM";

    /// <summary>Hrvatska posta.</summary>
    public const string HrvHrvatska = "HRV_HRVATSKA";

    /// <summary>Estes Express Lines.</summary>
    public const string GlobalEstes = "GLOBAL_ESTES";

    /// <summary>Lietuvos pastas.</summary>
    public const string LtuLietuvos = "LTU_LIETUVOS";

    /// <summary>DHL Benelux.</summary>
    public const string BelDhl = "BEL_DHL";

    /// <summary>Australia Post.</summary>
    public const string AuAuPost = "AU_AU_POST";

    /// <summary>SPEEDEX couriers.</summary>
    public const string Speedexcourier = "SPEEDEXCOURIER";

    /// <summary>Colissimo.</summary>
    public const string FrColis = "FR_COLIS";

    /// <summary>Aramex.</summary>
    public const string Aramex = "ARAMEX";

    /// <summary>DPEX (www.dpex.com).</summary>
    public const string Dpex = "DPEX";

    /// <summary>Airpak Express.</summary>
    public const string MysAirpak = "MYS_AIRPAK";

    /// <summary>Cuckoo Express.</summary>
    public const string Cuckooexpress = "CUCKOOEXPRESS";

    /// <summary>DPD Poland.</summary>
    public const string DpdPoland = "DPD_POLAND";

    /// <summary>PostNL International.</summary>
    public const string NldPostnl = "NLD_POSTNL";

    /// <summary>Nim Express.</summary>
    public const string NimExpress = "NIM_EXPRESS";

    /// <summary>Quantium.</summary>
    public const string Quantium = "QUANTIUM";

    /// <summary>Sendle.</summary>
    public const string Sendle = "SENDLE";

    /// <summary>Redur Spain.</summary>
    public const string EspRedur = "ESP_REDUR";

    /// <summary>Matkahuolto.</summary>
    public const string Matkahuolto = "MATKAHUOLTO";

    /// <summary>Cpacket couriers.</summary>
    public const string Cpacket = "CPACKET";

    /// <summary>Posti courier.</summary>
    public const string Posti = "POSTI";

    /// <summary>Hunter Express.</summary>
    public const string HunterExpress = "HUNTER_EXPRESS";

    /// <summary>Choir Express Indonesia.</summary>
    public const string ChoirExp = "CHOIR_EXP";

    /// <summary>Legion Express.</summary>
    public const string LegionExpress = "LEGION_EXPRESS";

    /// <summary>austrian post.</summary>
    public const string AustrianPostExpress = "AUSTRIAN_POST_EXPRESS";

    /// <summary>Grupo ampm.</summary>
    public const string Grupo = "GRUPO";

    /// <summary>Post Roman (www.posta-romana.ro).</summary>
    public const string PostaRo = "POSTA_RO";

    /// <summary>Interparcel UK.</summary>
    public const string InterparcelUk = "INTERPARCEL_UK";

    /// <summary>ABF Freight.</summary>
    public const string GlobalAbf = "GLOBAL_ABF";

    /// <summary>Posten Norge (www.posten.no).</summary>
    public const string PostenNorge = "POSTEN_NORGE";

    /// <summary>Xpert Delivery.</summary>
    public const string XpertDelivery = "XPERT_DELIVERY";

    /// <summary>DHl (Reference number).</summary>
    public const string DhlRefr = "DHL_REFR";

    /// <summary>DHL HonKong.</summary>
    public const string DhlHk = "DHL_HK";

    /// <summary>SKYNET UAE.</summary>
    public const string SkynetUae = "SKYNET_UAE";

    /// <summary>Gojek.</summary>
    public const string Gojek = "GOJEK";

    /// <summary>Yodel International.</summary>
    public const string YodelIntnl = "YODEL_INTNL";

    /// <summary>Janco Ecommerce.</summary>
    public const string Janco = "JANCO";

    /// <summary>YTO Express.</summary>
    public const string Yto = "YTO";

    /// <summary>Wise Express.</summary>
    public const string WiseExpress = "WISE_EXPRESS";

    /// <summary>J&amp;T Express Vietnam.</summary>
    public const string JtexpressVn = "JTEXPRESS_VN";

    /// <summary>FedEx International MailService.</summary>
    public const string FedexIntlMlserv = "FEDEX_INTL_MLSERV";

    /// <summary>VAMOX.</summary>
    public const string Vamox = "VAMOX";

    /// <summary>AMS Group.</summary>
    public const string AmsGrp = "AMS_GRP";

    /// <summary>DHL Japan.</summary>
    public const string DhlJp = "DHL_JP";

    /// <summary>HR Parcel.</summary>
    public const string Hrparcel = "HRPARCEL";

    /// <summary>GESWL Express.</summary>
    public const string Geswl = "GESWL";

    /// <summary>Blue Star.</summary>
    public const string Bluestar = "BLUESTAR";

    /// <summary>CDEK TR.</summary>
    public const string CdekTr = "CDEK_TR";

    /// <summary>Innovel courier.</summary>
    public const string Descartes = "DESCARTES";

    /// <summary>Deltec Courier.</summary>
    public const string DeltecUk = "DELTEC_UK";

    /// <summary>DTDC express.</summary>
    public const string DtdcExpress = "DTDC_EXPRESS";

    /// <summary>tourline.</summary>
    public const string Tourline = "TOURLINE";

    /// <summary>B&amp;H Worldwide.</summary>
    public const string BhWorldwide = "BH_WORLDWIDE";

    /// <summary>OCS ANA Group.</summary>
    public const string Ocs = "OCS";

    /// <summary>Yingnuo logistics.</summary>
    public const string YingnuoLogistics = "YINGNUO_LOGISTICS";

    /// <summary>United Parcel Service.</summary>
    public const string Ups = "UPS";

    /// <summary>Toll IPEC.</summary>
    public const string Toll = "TOLL";

    /// <summary>SEUR portugal.</summary>
    public const string PrtSeur = "PRT_SEUR";

    /// <summary>DTDC Australia.</summary>
    public const string DtdcAu = "DTDC_AU";

    /// <summary>Dynamic Logistics.</summary>
    public const string ThaDynamicLogistics = "THA_DYNAMIC_LOGISTICS";

    /// <summary>UBI Smart Parcel.</summary>
    public const string UbiLogistics = "UBI_LOGISTICS";

    /// <summary>FedEx Cross Border.</summary>
    public const string FedexCrossborder = "FEDEX_CROSSBORDER";

    /// <summary>A1Post.</summary>
    public const string A1post = "A1POST";

    /// <summary>Tazmanian Freight Systems.</summary>
    public const string TazmanianFreight = "TAZMANIAN_FREIGHT";

    /// <summary>CJ International malaysia.</summary>
    public const string CjIntMy = "CJ_INT_MY";

    /// <summary>Saia LTL Freight.</summary>
    public const string SaiaFreight = "SAIA_FREIGHT";

    /// <summary>Qxpress.</summary>
    public const string SgQxpress = "SG_QXPRESS";

    /// <summary>Nhans Solutions.</summary>
    public const string NhansSolutions = "NHANS_SOLUTIONS";

    /// <summary>DPD France.</summary>
    public const string DpdFr = "DPD_FR";

    /// <summary>Coordinadora.</summary>
    public const string Coordinadora = "COORDINADORA";

    /// <summary>Grupo logistico Andreani.</summary>
    public const string Andreani = "ANDREANI";

    /// <summary>Doora Logistics.</summary>
    public const string Doora = "DOORA";

    /// <summary>Interparcel New Zealand.</summary>
    public const string InterparcelNz = "INTERPARCEL_NZ";

    /// <summary>Jam Express Philippines.</summary>
    public const string PhlJamexpress = "PHL_JAMEXPRESS";

    /// <summary>bel_belgium_post.</summary>
    public const string BelBelgiumPost = "BEL_BELGIUM_POST";

    /// <summary>us_apc.</summary>
    public const string UsApc = "US_APC";

    /// <summary>idn_pos.</summary>
    public const string IdnPos = "IDN_POS";

    /// <summary>fr_mondial.</summary>
    public const string FrMondial = "FR_MONDIAL";

    /// <summary>DE DHL.</summary>
    public const string DeDhl = "DE_DHL";

    /// <summary>hk_rpx.</summary>
    public const string HkRpx = "HK_RPX";

    /// <summary>dhl_pieceid.</summary>
    public const string DhlPieceid = "DHL_PIECEID";

    /// <summary>vnpost_ems.</summary>
    public const string VnpostEms = "VNPOST_EMS";

    /// <summary>rrdonnelley.</summary>
    public const string Rrdonnelley = "RRDONNELLEY";

    /// <summary>dpd_de.</summary>
    public const string DpdDe = "DPD_DE";

    /// <summary>delcart_in.</summary>
    public const string DelcartIn = "DELCART_IN";

    /// <summary>imexglobalsolutions.</summary>
    public const string Imexglobalsolutions = "IMEXGLOBALSOLUTIONS";

    /// <summary>ACOMMERCE.</summary>
    public const string Acommerce = "ACOMMERCE";

    /// <summary>eurodis.</summary>
    public const string Eurodis = "EURODIS";

    /// <summary>CANPAR.</summary>
    public const string Canpar = "CANPAR";

    /// <summary>GLS.</summary>
    public const string Gls = "GLS";

    /// <summary>Ecom Express.</summary>
    public const string IndEcom = "IND_ECOM";

    /// <summary>Envialia.</summary>
    public const string EspEnvialia = "ESP_ENVIALIA";

    /// <summary>dhl UK.</summary>
    public const string DhlUk = "DHL_UK";

    /// <summary>SMSA Express.</summary>
    public const string SmsaExpress = "SMSA_EXPRESS";

    /// <summary>TNT France.</summary>
    public const string TntFr = "TNT_FR";

    /// <summary>DEX-I courier.</summary>
    public const string DexI = "DEX_I";

    /// <summary>Budbee courier.</summary>
    public const string BudbeeWebhook = "BUDBEE_WEBHOOK";

    /// <summary>Copa Airlines Courier.</summary>
    public const string CopaCourier = "COPA_COURIER";

    /// <summary>Vietnam Post.</summary>
    public const string VnmVietnamPost = "VNM_VIETNAM_POST";

    /// <summary>DPD HongKong.</summary>
    public const string DpdHk = "DPD_HK";

    /// <summary>Toll New Zealand.</summary>
    public const string TollNz = "TOLL_NZ";

    /// <summary>Echo courier.</summary>
    public const string Echo = "ECHO";

    /// <summary>FedEx® Freight.</summary>
    public const string FedexFr = "FEDEX_FR";

    /// <summary>Border Express.</summary>
    public const string Borderexpress = "BORDEREXPRESS";

    /// <summary>MailPlus (Japan).</summary>
    public const string MailplusJpn = "MAILPLUS_JPN";

    /// <summary>TNT UK Reference.</summary>
    public const string TntUkRefr = "TNT_UK_REFR";

    /// <summary>KEC courier.</summary>
    public const string Kec = "KEC";

    /// <summary>DPD Romania.</summary>
    public const string DpdRo = "DPD_RO";

    /// <summary>TNT_JP.</summary>
    public const string TntJp = "TNT_JP";

    /// <summary>TH_CJ.</summary>
    public const string ThCj = "TH_CJ";

    /// <summary>EC_CN.</summary>
    public const string EcCn = "EC_CN";

    /// <summary>FASTWAY_UK.</summary>
    public const string FastwayUk = "FASTWAY_UK";

    /// <summary>FASTWAY_US.</summary>
    public const string FastwayUs = "FASTWAY_US";

    /// <summary>GLS_DE.</summary>
    public const string GlsDe = "GLS_DE";

    /// <summary>GLS_ES.</summary>
    public const string GlsEs = "GLS_ES";

    /// <summary>GLS_FR.</summary>
    public const string GlsFr = "GLS_FR";

    /// <summary>MONDIAL_BE.</summary>
    public const string MondialBe = "MONDIAL_BE";

    /// <summary>SGT_IT.</summary>
    public const string SgtIt = "SGT_IT";

    /// <summary>TNT_CN.</summary>
    public const string TntCn = "TNT_CN";

    /// <summary>TNT_DE.</summary>
    public const string TntDe = "TNT_DE";

    /// <summary>TNT_ES.</summary>
    public const string TntEs = "TNT_ES";

    /// <summary>TNT_PL.</summary>
    public const string TntPl = "TNT_PL";

    /// <summary>PARCELFORCE.</summary>
    public const string Parcelforce = "PARCELFORCE";

    /// <summary>SWISS POST.</summary>
    public const string SwissPost = "SWISS_POST";

    /// <summary>TOLL IPEC.</summary>
    public const string TollIpec = "TOLL_IPEC";

    /// <summary>AIR 21.</summary>
    public const string Air21 = "AIR_21";

    /// <summary>AIRSPEED.</summary>
    public const string Airspeed = "AIRSPEED";

    /// <summary>BERT.</summary>
    public const string Bert = "BERT";

    /// <summary>BLUEDART.</summary>
    public const string Bluedart = "BLUEDART";

    /// <summary>COLLECTPLUS.</summary>
    public const string Collectplus = "COLLECTPLUS";

    /// <summary>COURIERPLUS.</summary>
    public const string Courierplus = "COURIERPLUS";

    /// <summary>COURIER POST.</summary>
    public const string CourierPost = "COURIER_POST";

    /// <summary>dhl_global_mail.</summary>
    public const string DhlGlobalMail = "DHL_GLOBAL_MAIL";

    /// <summary>dpd_uk.</summary>
    public const string DpdUk = "DPD_UK";

    /// <summary>DELTEC DE.</summary>
    public const string DeltecDe = "DELTEC_DE";

    /// <summary>deutsche_de.</summary>
    public const string DeutscheDe = "DEUTSCHE_DE";

    /// <summary>DOTZOT.</summary>
    public const string Dotzot = "DOTZOT";

    /// <summary>elta_gr.</summary>
    public const string EltaGr = "ELTA_GR";

    /// <summary>ems_cn.</summary>
    public const string EmsCn = "EMS_CN";

    /// <summary>ECARGO.</summary>
    public const string Ecargo = "ECARGO";

    /// <summary>ENSENDA.</summary>
    public const string Ensenda = "ENSENDA";

    /// <summary>fercam_it.</summary>
    public const string FercamIt = "FERCAM_IT";

    /// <summary>fastway_za.</summary>
    public const string FastwayZa = "FASTWAY_ZA";

    /// <summary>fastway_au.</summary>
    public const string FastwayAu = "FASTWAY_AU";

    /// <summary>first_logisitcs.</summary>
    public const string FirstLogisitcs = "FIRST_LOGISITCS";

    /// <summary>GEODIS.</summary>
    public const string Geodis = "GEODIS";

    /// <summary>GLOBEGISTICS.</summary>
    public const string Globegistics = "GLOBEGISTICS";

    /// <summary>GREYHOUND.</summary>
    public const string Greyhound = "GREYHOUND";

    /// <summary>jetship_my.</summary>
    public const string JetshipMy = "JETSHIP_MY";

    /// <summary>LION PARCEL.</summary>
    public const string LionParcel = "LION_PARCEL";

    /// <summary>AEROFLASH.</summary>
    public const string Aeroflash = "AEROFLASH";

    /// <summary>ONTRAC.</summary>
    public const string Ontrac = "ONTRAC";

    /// <summary>SAGAWA.</summary>
    public const string Sagawa = "SAGAWA";

    /// <summary>SIODEMKA.</summary>
    public const string Siodemka = "SIODEMKA";

    /// <summary>startrack.</summary>
    public const string Startrack = "STARTRACK";

    /// <summary>tnt_au.</summary>
    public const string TntAu = "TNT_AU";

    /// <summary>tnt_it.</summary>
    public const string TntIt = "TNT_IT";

    /// <summary>TRANSMISSION.</summary>
    public const string Transmission = "TRANSMISSION";

    /// <summary>YAMATO.</summary>
    public const string Yamato = "YAMATO";

    /// <summary>dhl_it.</summary>
    public const string DhlIt = "DHL_IT";

    /// <summary>dhl_at.</summary>
    public const string DhlAt = "DHL_AT";

    /// <summary>LOGISTICSWORLDWIDE KR.</summary>
    public const string LogisticsworldwideKr = "LOGISTICSWORLDWIDE_KR";

    /// <summary>gls_spain.</summary>
    public const string GlsSpain = "GLS_SPAIN";

    /// <summary>amazon_uk_api.</summary>
    public const string AmazonUkApi = "AMAZON_UK_API";

    /// <summary>dpd_fr_reference.</summary>
    public const string DpdFrReference = "DPD_FR_REFERENCE";

    /// <summary>dhlparcel_uk.</summary>
    public const string DhlparcelUk = "DHLPARCEL_UK";

    /// <summary>megasave.</summary>
    public const string Megasave = "MEGASAVE";

    /// <summary>qualitypost.</summary>
    public const string Qualitypost = "QUALITYPOST";

    /// <summary>ids_logistics.</summary>
    public const string IdsLogistics = "IDS_LOGISTICS";

    /// <summary>joyingbox.</summary>
    public const string Joyingbox = "JOYINGBOX";

    /// <summary>panther_order_number.</summary>
    public const string PantherOrderNumber = "PANTHER_ORDER_NUMBER";

    /// <summary>watkins_shepard.</summary>
    public const string WatkinsShepard = "WATKINS_SHEPARD";

    /// <summary>fasttrack.</summary>
    public const string Fasttrack = "FASTTRACK";

    /// <summary>up_express.</summary>
    public const string UpExpress = "UP_EXPRESS";

    /// <summary>elogistica.</summary>
    public const string Elogistica = "ELOGISTICA";

    /// <summary>ecourier.</summary>
    public const string Ecourier = "ECOURIER";

    /// <summary>cj_philippines.</summary>
    public const string CjPhilippines = "CJ_PHILIPPINES";

    /// <summary>speedex.</summary>
    public const string Speedex = "SPEEDEX";

    /// <summary>orangeconnex.</summary>
    public const string Orangeconnex = "ORANGECONNEX";

    /// <summary>tecor.</summary>
    public const string Tecor = "TECOR";

    /// <summary>saee.</summary>
    public const string Saee = "SAEE";

    /// <summary>gls_italy_ftp.</summary>
    public const string GlsItalyFtp = "GLS_ITALY_FTP";

    /// <summary>delivere.</summary>
    public const string Delivere = "DELIVERE";

    /// <summary>yycom.</summary>
    public const string Yycom = "YYCOM";

    /// <summary>Adicional Logistics.</summary>
    public const string AdicionalPt = "ADICIONAL_PT";

    /// <summary>DKSH.</summary>
    public const string Dksh = "DKSH";

    /// <summary>Nippon Express.</summary>
    public const string NipponExpressFtp = "NIPPON_EXPRESS_FTP";

    /// <summary>GO Logistics &amp; Storage.</summary>
    public const string Gols = "GOLS";

    /// <summary>FUJIE EXPRESS.</summary>
    public const string Fujexp = "FUJEXP";

    /// <summary>QTrack.</summary>
    public const string Qtrack = "QTRACK";

    /// <summary>OM LOGISTICS LTD.</summary>
    public const string OmlogisticsApi = "OMLOGISTICS_API";

    /// <summary>GDPharm Logistics.</summary>
    public const string Gdpharm = "GDPHARM";

    /// <summary>MISUMI Group Inc..</summary>
    public const string MisumiCn = "MISUMI_CN";

    /// <summary>Rivo.</summary>
    public const string AirCanada = "AIR_CANADA";

    /// <summary>City Express.</summary>
    public const string City56Webhook = "CITY56_WEBHOOK";

    /// <summary>Sagawa.</summary>
    public const string SagawaApi = "SAGAWA_API";

    /// <summary>KedaEX.</summary>
    public const string Kedaex = "KEDAEX";

    /// <summary>Pgeon.</summary>
    public const string PgeonApi = "PGEON_API";

    /// <summary>We World Express.</summary>
    public const string Weworldexpress = "WEWORLDEXPRESS";

    /// <summary>J&amp;T International logistics.</summary>
    public const string JtLogistics = "JT_LOGISTICS";

    /// <summary>Trusk France.</summary>
    public const string Trusk = "TRUSK";

    /// <summary>ViaXpress.</summary>
    public const string Viaxpress = "VIAXPRESS";

    /// <summary>DHL Supply Chain Indonesia.</summary>
    public const string DhlSupplychainId = "DHL_SUPPLYCHAIN_ID";

    /// <summary>Zuellig Pharma Korea.</summary>
    public const string ZuelligpharmaSftp = "ZUELLIGPHARMA_SFTP";

    /// <summary>Meest.</summary>
    public const string Meest = "MEEST";

    /// <summary>Toll Priority.</summary>
    public const string TollPriority = "TOLL_PRIORITY";

    /// <summary>Mothership.</summary>
    public const string MothershipApi = "MOTHERSHIP_API";

    /// <summary>Capital Transport.</summary>
    public const string Capital = "CAPITAL";

    /// <summary>Europacket+.</summary>
    public const string EuropaketApi = "EUROPAKET_API";

    /// <summary>HFD.</summary>
    public const string Hfd = "HFD";

    /// <summary>Tourline Express.</summary>
    public const string TourlineReference = "TOURLINE_REFERENCE";

    /// <summary>GIO Express Inc.</summary>
    public const string GioEcourier = "GIO_ECOURIER";

    /// <summary>CN Logistics.</summary>
    public const string CnLogistics = "CN_LOGISTICS";

    /// <summary>Pandion.</summary>
    public const string Pandion = "PANDION";

    /// <summary>Bpost API.</summary>
    public const string BpostApi = "BPOST_API";

    /// <summary>Passport Shipping.</summary>
    public const string Passportshipping = "PASSPORTSHIPPING";

    /// <summary>Pakajo World.</summary>
    public const string Pakajo = "PAKAJO";

    /// <summary>DACHSER.</summary>
    public const string Dachser = "DACHSER";

    /// <summary>Yusen Logistics.</summary>
    public const string YusenSftp = "YUSEN_SFTP";

    /// <summary>Shypmax.</summary>
    public const string Shyplite = "SHYPLITE";

    /// <summary>Xingyunyi Logistics.</summary>
    public const string Xyy = "XYY";

    /// <summary>Metropolitan Warehouse &amp; Delivery.</summary>
    public const string Mwd = "MWD";

    /// <summary>Faxe Cargo.</summary>
    public const string Faxecargo = "FAXECARGO";

    /// <summary>Groupe Mazet.</summary>
    public const string Mazet = "MAZET";

    /// <summary>First Logistics.</summary>
    public const string FirstLogisticsApi = "FIRST_LOGISTICS_API";

    /// <summary>SPRINT PACK.</summary>
    public const string SprintPack = "SPRINT_PACK";

    /// <summary>Hermes Germany.</summary>
    public const string HermesDeFtp = "HERMES_DE_FTP";

    /// <summary>Concise.</summary>
    public const string Concise = "CONCISE";

    /// <summary>Kerry Express TaiWan.</summary>
    public const string KerryExpressTwApi = "KERRY_EXPRESS_TW_API";

    /// <summary>EWE Global Express.</summary>
    public const string Ewe = "EWE";

    /// <summary>Fast Despatch Logistics Limited.</summary>
    public const string Fastdespatch = "FASTDESPATCH";

    /// <summary>AB Custom Group.</summary>
    public const string AbcustomSftp = "ABCUSTOM_SFTP";

    /// <summary>Chazki.</summary>
    public const string Chazki = "CHAZKI";

    /// <summary>Shippie.</summary>
    public const string Shippie = "SHIPPIE";

    /// <summary>GEODIS - Distribution &amp; Express.</summary>
    public const string GeodisApi = "GEODIS_API";

    /// <summary>Naqel Express.</summary>
    public const string NaqelExpress = "NAQEL_EXPRESS";

    /// <summary>Papa.</summary>
    public const string PapaWebhook = "PAPA_WEBHOOK";

    /// <summary>Forward Air.</summary>
    public const string Forwardair = "FORWARDAIR";

    /// <summary>Dialogo Logistica.</summary>
    public const string DialogoLogisticaApi = "DIALOGO_LOGISTICA_API";

    /// <summary>Lalamove.</summary>
    public const string LalamoveApi = "LALAMOVE_API";

    /// <summary>Tomydoor.</summary>
    public const string Tomydoor = "TOMYDOOR";

    /// <summary>Kronos Express.</summary>
    public const string KronosWebhook = "KRONOS_WEBHOOK";

    /// <summary>J&amp;T CARGO.</summary>
    public const string Jtcargo = "JTCARGO";

    /// <summary>T-cat.</summary>
    public const string TCat = "T_CAT";

    /// <summary>Concise.</summary>
    public const string ConciseWebhook = "CONCISE_WEBHOOK";

    /// <summary>Teleport.</summary>
    public const string TeleportWebhook = "TELEPORT_WEBHOOK";

    /// <summary>The Custom Companies.</summary>
    public const string CustomcoApi = "CUSTOMCO_API";

    /// <summary>Shopee Xpress.</summary>
    public const string SpxTh = "SPX_TH";

    /// <summary>Bollore Logistics.</summary>
    public const string BolloreLogistics = "BOLLORE_LOGISTICS";

    /// <summary>ClickLink.</summary>
    public const string ClicklinkSftp = "CLICKLINK_SFTP";

    /// <summary>M3 Logistics.</summary>
    public const string M3logistics = "M3LOGISTICS";

    /// <summary>Vietnam Post.</summary>
    public const string VnpostApi = "VNPOST_API";

    /// <summary>Axlehire.</summary>
    public const string AxlehireFtp = "AXLEHIRE_FTP";

    /// <summary>Shadowfax.</summary>
    public const string Shadowfax = "SHADOWFAX";

    /// <summary>EVRi.</summary>
    public const string MyhermesUkApi = "MYHERMES_UK_API";

    /// <summary>Daiichi Freight System Inc.</summary>
    public const string Daiichi = "DAIICHI";

    /// <summary>Mensajeros Urbanos.</summary>
    public const string MensajerosurbanosApi = "MENSAJEROSURBANOS_API";

    /// <summary>PolarSpeed Inc.</summary>
    public const string Polarspeed = "POLARSPEED";

    /// <summary>iDexpress Indonesia.</summary>
    public const string IdexpressId = "IDEXPRESS_ID";

    /// <summary>Payo.</summary>
    public const string Payo = "PAYO";

    /// <summary>Whistl.</summary>
    public const string WhistlSftp = "WHISTL_SFTP";

    /// <summary>INTEX Paketdienst GmbH.</summary>
    public const string IntexDe = "INTEX_DE";

    /// <summary>Trans2u.</summary>
    public const string Trans2u = "TRANS2U";

    /// <summary>Product Care Services Limited.</summary>
    public const string ProductcaregroupSftp = "PRODUCTCAREGROUP_SFTP";

    /// <summary>Big Smart.</summary>
    public const string Bigsmart = "BIGSMART";

    /// <summary>Expeditors API Reference.</summary>
    public const string ExpeditorsApiRef = "EXPEDITORS_API_REF";

    /// <summary>AIT.</summary>
    public const string AitworldwideApi = "AITWORLDWIDE_API";

    /// <summary>World Courier.</summary>
    public const string Worldcourier = "WORLDCOURIER";

    /// <summary>Quiqup.</summary>
    public const string Quiqup = "QUIQUP";

    /// <summary>Agediss.</summary>
    public const string AgedissSftp = "AGEDISS_SFTP";

    /// <summary>Andreani.</summary>
    public const string AndreaniApi = "ANDREANI_API";

    /// <summary>CRL Express.</summary>
    public const string Crlexpress = "CRLEXPRESS";

    /// <summary>SMARTCAT.</summary>
    public const string Smartcat = "SMARTCAT";

    /// <summary>Crossflight Limited.</summary>
    public const string Crossflight = "CROSSFLIGHT";

    /// <summary>Pro Carrier.</summary>
    public const string Procarrier = "PROCARRIER";

    /// <summary>DHL (Reference number).</summary>
    public const string DhlReferenceApi = "DHL_REFERENCE_API";

    /// <summary>Seino.</summary>
    public const string SeinoApi = "SEINO_API";

    /// <summary>WSP Express.</summary>
    public const string Wspexpress = "WSPEXPRESS";

    /// <summary>Kronos Express.</summary>
    public const string Kronos = "KRONOS";

    /// <summary>Total Express.</summary>
    public const string TotalExpressApi = "TOTAL_EXPRESS_API";

    /// <summary>PARCLL.</summary>
    public const string Parcll = "PARCLL";

    /// <summary>Xpedigo.</summary>
    public const string Xpedigo = "XPEDIGO";

    /// <summary>StarTrack.</summary>
    public const string StarTrackWebhook = "STAR_TRACK_WEBHOOK";

    /// <summary>Georgian Post.</summary>
    public const string Gpost = "GPOST";

    /// <summary>UCS.</summary>
    public const string Ucs = "UCS";

    /// <summary>DMF.</summary>
    public const string Dmfgroup = "DMFGROUP";

    /// <summary>Coordinadora.</summary>
    public const string CoordinadoraApi = "COORDINADORA_API";

    /// <summary>Marken.</summary>
    public const string Marken = "MARKEN";

    /// <summary>NTL logistics.</summary>
    public const string Ntl = "NTL";

    /// <summary>Red je Pakketje.</summary>
    public const string Redjepakketje = "REDJEPAKKETJE";

    /// <summary>Allied Express (FTP).</summary>
    public const string AlliedExpressFtp = "ALLIED_EXPRESS_FTP";

    /// <summary>Mondial Relay Spain(Punto Pack).</summary>
    public const string MondialrelayEs = "MONDIALRELAY_ES";

    /// <summary>Naeko Logistics.</summary>
    public const string NaekoFtp = "NAEKO_FTP";

    /// <summary>Mhi.</summary>
    public const string Mhi = "MHI";

    /// <summary>Shippify, Inc.</summary>
    public const string Shippify = "SHIPPIFY";

    /// <summary>Malca Amit.</summary>
    public const string MalcaAmitApi = "MALCA_AMIT_API";

    /// <summary>J&amp;T Express Singapore.</summary>
    public const string JtexpressSgApi = "JTEXPRESS_SG_API";

    /// <summary>DACHSER.</summary>
    public const string DachserWeb = "DACHSER_WEB";

    /// <summary>Flight Logistics Group.</summary>
    public const string Flightlg = "FLIGHTLG";

    /// <summary>Cago.</summary>
    public const string Cago = "CAGO";

    /// <summary>ComOne Express.</summary>
    public const string Com1express = "COM1EXPRESS";

    /// <summary>Tonami.</summary>
    public const string TonamiFtp = "TONAMI_FTP";

    /// <summary>PACKFLEET.</summary>
    public const string Packfleet = "PACKFLEET";

    /// <summary>Purolator International.</summary>
    public const string PurolatorInternational = "PUROLATOR_INTERNATIONAL";

    /// <summary>Wineshipping.</summary>
    public const string WineshippingWebhook = "WINESHIPPING_WEBHOOK";

    /// <summary>DHL Spain Domestic.</summary>
    public const string DhlEsSftp = "DHL_ES_SFTP";

    /// <summary>網家速配股份有限公司.</summary>
    public const string PchomeApi = "PCHOME_API";

    /// <summary>Czech Post.</summary>
    public const string CeskapostaApi = "CESKAPOSTA_API";

    /// <summary>Go Rush.</summary>
    public const string Gorush = "GORUSH";

    /// <summary>HomeRunner.</summary>
    public const string Homerunner = "HOMERUNNER";

    /// <summary>Amazon order.</summary>
    public const string AmazonOrder = "AMAZON_ORDER";

    /// <summary>Estes Forwarding Worldwide.</summary>
    public const string EfwnowApi = "EFWNOW_API";

    /// <summary>CBL Logistica (API).</summary>
    public const string CblLogisticaApi = "CBL_LOGISTICA_API";

    /// <summary>NimbusPost.</summary>
    public const string Nimbuspost = "NIMBUSPOST";

    /// <summary>Logwin Logistics.</summary>
    public const string LogwinLogistics = "LOGWIN_LOGISTICS";

    /// <summary>Sequoialog.</summary>
    public const string NowlogApi = "NOWLOG_API";

    /// <summary>DPD Netherlands.</summary>
    public const string DpdNl = "DPD_NL";

    /// <summary>Dependable Supply Chain Services.</summary>
    public const string Godependable = "GODEPENDABLE";

    /// <summary>Top Ideal Express.</summary>
    public const string Esdex = "ESDEX";

    /// <summary>Kiitäjät.</summary>
    public const string LogisystemsSftp = "LOGISYSTEMS_SFTP";

    /// <summary>Expeditors.</summary>
    public const string Expeditors = "EXPEDITORS";

    /// <summary>Snt Global Etrax.</summary>
    public const string SntglobalApi = "SNTGLOBAL_API";

    /// <summary>ShipX.</summary>
    public const string Shipx = "SHIPX";

    /// <summary>Quickstat Courier LLC.</summary>
    public const string QintlApi = "QINTL_API";

    /// <summary>Packs.</summary>
    public const string Packs = "PACKS";

    /// <summary>PostNL International.</summary>
    public const string PostnlInternational = "POSTNL_INTERNATIONAL";

    /// <summary>Amazon.</summary>
    public const string AmazonEmailPush = "AMAZON_EMAIL_PUSH";

    /// <summary>DHL.</summary>
    public const string DhlApi = "DHL_API";

    /// <summary>Shopee Express.</summary>
    public const string Spx = "SPX";

    /// <summary>AxleHire.</summary>
    public const string Axlehire = "AXLEHIRE";

    /// <summary>ICS COURIER.</summary>
    public const string Icscourier = "ICSCOURIER";

    /// <summary>Dialogo Logistica.</summary>
    public const string DialogoLogistica = "DIALOGO_LOGISTICA";

    /// <summary>ShunBang Express.</summary>
    public const string ShunbangExpress = "SHUNBANG_EXPRESS";

    /// <summary>TCS.</summary>
    public const string TcsApi = "TCS_API";

    /// <summary>SF Express China.</summary>
    public const string SfExpressCn = "SF_EXPRESS_CN";

    /// <summary>Packeta.</summary>
    public const string Packeta = "PACKETA";

    /// <summary>Teliway SIC Express.</summary>
    public const string SicTeliway = "SIC_TELIWAY";

    /// <summary>Mondial Relay France.</summary>
    public const string MondialrelayFr = "MONDIALRELAY_FR";

    /// <summary>InTime.</summary>
    public const string IntimeFtp = "INTIME_FTP";

    /// <summary>京东物流.</summary>
    public const string JdExpress = "JD_EXPRESS";

    /// <summary>Fastbox.</summary>
    public const string Fastbox = "FASTBOX";

    /// <summary>Patheon Logistics.</summary>
    public const string Patheon = "PATHEON";

    /// <summary>India Post Domestic.</summary>
    public const string IndiaPost = "INDIA_POST";

    /// <summary>Tipsa Reference.</summary>
    public const string TipsaRef = "TIPSA_REF";

    /// <summary>Eco Freight.</summary>
    public const string Ecofreight = "ECOFREIGHT";

    /// <summary>VOX SOLUCION EMPRESARIAL SRL.</summary>
    public const string Vox = "VOX";

    /// <summary>Direct Freight Express.</summary>
    public const string DirectfreightAuRef = "DIRECTFREIGHT_AU_REF";

    /// <summary>Best Transport.</summary>
    public const string BesttransportSftp = "BESTTRANSPORT_SFTP";

    /// <summary>Australia Post.</summary>
    public const string AustraliaPostApi = "AUSTRALIA_POST_API";

    /// <summary>FragilePAK.</summary>
    public const string FragilepakSftp = "FRAGILEPAK_SFTP";

    /// <summary>FlipXpress.</summary>
    public const string Flipxp = "FLIPXP";

    /// <summary>Value Logistics.</summary>
    public const string ValueWebhook = "VALUE_WEBHOOK";

    /// <summary>Daeshin.</summary>
    public const string Daeshin = "DAESHIN";

    /// <summary>Sherpa.</summary>
    public const string Sherpa = "SHERPA";

    /// <summary>Metropolitan Warehouse &amp; Delivery.</summary>
    public const string MwdApi = "MWD_API";

    /// <summary>SmartKargo.</summary>
    public const string Smartkargo = "SMARTKARGO";

    /// <summary>DNJ Express.</summary>
    public const string DnjExpress = "DNJ_EXPRESS";

    /// <summary>Go People.</summary>
    public const string Gopeople = "GOPEOPLE";

    /// <summary>mySendle.</summary>
    public const string MysendleApi = "MYSENDLE_API";

    /// <summary>Aramex.</summary>
    public const string AramexApi = "ARAMEX_API";

    /// <summary>Pidge.</summary>
    public const string Pidge = "PIDGE";

    /// <summary>TP Logistic.</summary>
    public const string Thaiparcels = "THAIPARCELS";

    /// <summary>Panther Reference.</summary>
    public const string PantherReferenceApi = "PANTHER_REFERENCE_API";

    /// <summary>Posta Plus.</summary>
    public const string Postaplus = "POSTAPLUS";

    /// <summary>BUFFALO.</summary>
    public const string Buffalo = "BUFFALO";

    /// <summary>U-ENVIOS.</summary>
    public const string UEnvios = "U_ENVIOS";

    /// <summary>Elite Express.</summary>
    public const string EliteCo = "ELITE_CO";

    /// <summary>Roche Internal Courier.</summary>
    public const string RocheInternalSftp = "ROCHE_INTERNAL_SFTP";

    /// <summary>DB Schenker Iceland.</summary>
    public const string DbschenkerIceland = "DBSCHENKER_ICELAND";

    /// <summary>TNT France Reference.</summary>
    public const string TntFrReference = "TNT_FR_REFERENCE";

    /// <summary>Newgistics API.</summary>
    public const string Newgisticsapi = "NEWGISTICSAPI";

    /// <summary>Glovo.</summary>
    public const string Glovo = "GLOVO";

    /// <summary>G.I.G.</summary>
    public const string GwlogisApi = "GWLOGIS_API";

    /// <summary>Spreetail.</summary>
    public const string SpreetailApi = "SPREETAIL_API";

    /// <summary>Moova.</summary>
    public const string Moova = "MOOVA";

    /// <summary>Plycon Transportation Group.</summary>
    public const string Plycongroup = "PLYCONGROUP";

    /// <summary>USPS Informed Visibility - Webhook.</summary>
    public const string UspsWebhook = "USPS_WEBHOOK";

    /// <summary>maergo.</summary>
    public const string Reimaginedelivery = "REIMAGINEDELIVERY";

    /// <summary>Eurodifarm.</summary>
    public const string EdfFtp = "EDF_FTP";

    /// <summary>DAO365.</summary>
    public const string Dao365 = "DAO365";

    /// <summary>BioCair.</summary>
    public const string BiocairFtp = "BIOCAIR_FTP";

    /// <summary>Ransa.</summary>
    public const string RansaWebhook = "RANSA_WEBHOOK";

    /// <summary>SHIPXPRESS.</summary>
    public const string Shipxpres = "SHIPXPRES";

    /// <summary>Courant Plus.</summary>
    public const string CourantPlusApi = "COURANT_PLUS_API";

    /// <summary>SHIPA.</summary>
    public const string Shipa = "SHIPA";

    /// <summary>Home Logistics.</summary>
    public const string Homelogistics = "HOMELOGISTICS";

    /// <summary>DX.</summary>
    public const string Dx = "DX";

    /// <summary>Poste Italiane Paccocelere.</summary>
    public const string PosteItalianePaccocelere = "POSTE_ITALIANE_PACCOCELERE";

    /// <summary>Toll Group.</summary>
    public const string TollWebhook = "TOLL_WEBHOOK";

    /// <summary>LCT do Brasil.</summary>
    public const string LctbrApi = "LCTBR_API";

    /// <summary>DX Freight.</summary>
    public const string DxFreight = "DX_FREIGHT";

    /// <summary>DHL Express.</summary>
    public const string DhlSftp = "DHL_SFTP";

    /// <summary>Shiprocket X.</summary>
    public const string Shiprocket = "SHIPROCKET";

    /// <summary>Uber.</summary>
    public const string UberWebhook = "UBER_WEBHOOK";

    /// <summary>Stat Overnight.</summary>
    public const string Statovernight = "STATOVERNIGHT";

    /// <summary>Burd Delivery.</summary>
    public const string Burd = "BURD";

    /// <summary>Fastship Express.</summary>
    public const string Fastship = "FASTSHIP";

    /// <summary>IB Venture.</summary>
    public const string IbventureWebhook = "IBVENTURE_WEBHOOK";

    /// <summary>Gati-KWE.</summary>
    public const string GatiKweApi = "GATI_KWE_API";

    /// <summary>CryoPDP.</summary>
    public const string CryopdpFtp = "CRYOPDP_FTP";

    /// <summary>HUBBED.</summary>
    public const string Hubbed = "HUBBED";

    /// <summary>Tipsa API.</summary>
    public const string TipsaApi = "TIPSA_API";

    /// <summary>Aras Cargo.</summary>
    public const string Araskargo = "ARASKARGO";

    /// <summary>Thijs Logistiek.</summary>
    public const string ThijsNl = "THIJS_NL";

    /// <summary>ATS Healthcare.</summary>
    public const string AtshealthcareReference = "ATSHEALTHCARE_REFERENCE";

    /// <summary>99minutos.</summary>
    public const string _99minutos = "99MINUTOS";

    /// <summary>Hellenic (Greece) Post.</summary>
    public const string HellenicPost = "HELLENIC_POST";

    /// <summary>HSM Global.</summary>
    public const string HsmGlobal = "HSM_GLOBAL";

    /// <summary>MNX.</summary>
    public const string Mnx = "MNX";

    /// <summary>N&amp;M Transfer Co., Inc..</summary>
    public const string Nmtransfer = "NMTRANSFER";

    /// <summary>Logysto.</summary>
    public const string Logysto = "LOGYSTO";

    /// <summary>India Post International.</summary>
    public const string IndiaPostInt = "INDIA_POST_INT";

    /// <summary>Swiship IN.</summary>
    public const string AmazonFbaSwishipIn = "AMAZON_FBA_SWISHIP_IN";

    /// <summary>SRT Transport.</summary>
    public const string SrtTransport = "SRT_TRANSPORT";

    /// <summary>Bomi Group.</summary>
    public const string Bomi = "BOMI";

    /// <summary>Deliverr.</summary>
    public const string DeliverrSftp = "DELIVERR_SFTP";

    /// <summary>HSDEXPRESS.</summary>
    public const string Hsdexpress = "HSDEXPRESS";

    /// <summary>SimpleTire.</summary>
    public const string SimpletireWebhook = "SIMPLETIRE_WEBHOOK";

    /// <summary>Hunter Express.</summary>
    public const string HunterExpressSftp = "HUNTER_EXPRESS_SFTP";

    /// <summary>UPS.</summary>
    public const string UpsApi = "UPS_API";

    /// <summary>WOO YOUNG LOGISTICS CO.,LTD..</summary>
    public const string WooyoungLogisticsSftp = "WOOYOUNG_LOGISTICS_SFTP";

    /// <summary>PHSE.</summary>
    public const string PhseApi = "PHSE_API";

    /// <summary>Wish.</summary>
    public const string WishEmailPush = "WISH_EMAIL_PUSH";

    /// <summary>Northline.</summary>
    public const string Northline = "NORTHLINE";

    /// <summary>Med Africa Logistics.</summary>
    public const string Medafrica = "MEDAFRICA";

    /// <summary>DPD Austria.</summary>
    public const string DpdAtSftp = "DPD_AT_SFTP";

    /// <summary>Anteraja.</summary>
    public const string Anteraja = "ANTERAJA";

    /// <summary>DHL Global Forwarding API.</summary>
    public const string DhlGlobalForwardingApi = "DHL_GLOBAL_FORWARDING_API";

    /// <summary>LBC EXPRESS INC..</summary>
    public const string LbcexpressApi = "LBCEXPRESS_API";

    /// <summary>Sims Global.</summary>
    public const string Simsglobal = "SIMSGLOBAL";

    /// <summary>CDL Last Mile.</summary>
    public const string Cdldelivers = "CDLDELIVERS";

    /// <summary>TYP.</summary>
    public const string Typ = "TYP";

    /// <summary>Testing Courier.</summary>
    public const string TestingCourierWebhook = "TESTING_COURIER_WEBHOOK";

    /// <summary>Pandago.</summary>
    public const string PandagoApi = "PANDAGO_API";

    /// <summary>Royal Mail.</summary>
    public const string RoyalMailFtp = "ROYAL_MAIL_FTP";

    /// <summary>Thunder Express Australia.</summary>
    public const string Thunderexpress = "THUNDEREXPRESS";

    /// <summary>Secretlab.</summary>
    public const string SecretlabWebhook = "SECRETLAB_WEBHOOK";

    /// <summary>Setel Express.</summary>
    public const string Setel = "SETEL";

    /// <summary>JD Worldwide.</summary>
    public const string JdWorldwide = "JD_WORLDWIDE";

    /// <summary>DPD Russia.</summary>
    public const string DpdRuApi = "DPD_RU_API";

    /// <summary>Argents Express Group.</summary>
    public const string ArgentsWebhook = "ARGENTS_WEBHOOK";

    /// <summary>Post ONE.</summary>
    public const string Postone = "POSTONE";

    /// <summary>Tusk Logistics.</summary>
    public const string Tusklogistics = "TUSKLOGISTICS";

    /// <summary>Rhenus Logistics UK.</summary>
    public const string RhenusUkApi = "RHENUS_UK_API";

    /// <summary>Yamato Singapore.</summary>
    public const string TaqbinSgApi = "TAQBIN_SG_API";

    /// <summary>Inntralog GmbH.</summary>
    public const string InntralogSftp = "INNTRALOG_SFTP";

    /// <summary>Day &amp; Ross.</summary>
    public const string Dayross = "DAYROSS";

    /// <summary>Correos Express (API).</summary>
    public const string CorreosexpressApi = "CORREOSEXPRESS_API";

    /// <summary>International Seur API.</summary>
    public const string InternationalSeurApi = "INTERNATIONAL_SEUR_API";

    /// <summary>Yodel API.</summary>
    public const string YodelApi = "YODEL_API";

    /// <summary>Hero Express.</summary>
    public const string Heroexpress = "HEROEXPRESS";

    /// <summary>DHL supply chain India.</summary>
    public const string DhlSupplychainIn = "DHL_SUPPLYCHAIN_IN";

    /// <summary>Urgent Cargus.</summary>
    public const string UrgentCargus = "URGENT_CARGUS";

    /// <summary>FRONTdoor Collective.</summary>
    public const string Frontdoorcorp = "FRONTDOORCORP";

    /// <summary>J&amp;T Express Philippines.</summary>
    public const string JtexpressPh = "JTEXPRESS_PH";

    /// <summary>Parcelstars.</summary>
    public const string ParcelstarsWebhook = "PARCELSTARS_WEBHOOK";

    /// <summary>DPD Slovakia.</summary>
    public const string DpdSkSftp = "DPD_SK_SFTP";

    /// <summary>Movianto.</summary>
    public const string Movianto = "MOVIANTO";

    /// <summary>Ozeparts Shipping.</summary>
    public const string OzepartsShipping = "OZEPARTS_SHIPPING";

    /// <summary>KargomKolay (CargoMini).</summary>
    public const string Kargomkolay = "KARGOMKOLAY";

    /// <summary>Trunkrs.</summary>
    public const string Trunkrs = "TRUNKRS";

    /// <summary>Omni Returns.</summary>
    public const string OmnirpsWebhook = "OMNIRPS_WEBHOOK";

    /// <summary>Chile Express.</summary>
    public const string Chilexpress = "CHILEXPRESS";

    /// <summary>Testing Courier.</summary>
    public const string TestingCourier = "TESTING_COURIER";

    /// <summary>JNE (API).</summary>
    public const string JneApi = "JNE_API";

    /// <summary>BJS Distribution, Storage &amp; Couriers - FTP.</summary>
    public const string BjshomedeliveryFtp = "BJSHOMEDELIVERY_FTP";

    /// <summary>D Express.</summary>
    public const string DexpressWebhook = "DEXPRESS_WEBHOOK";

    /// <summary>USPS API.</summary>
    public const string UspsApi = "USPS_API";

    /// <summary>TransVirtual.</summary>
    public const string Transvirtual = "TRANSVIRTUAL";

    /// <summary>solistica.</summary>
    public const string SolisticaApi = "SOLISTICA_API";

    /// <summary>Chienventure.</summary>
    public const string ChienventureWebhook = "CHIENVENTURE_WEBHOOK";

    /// <summary>DPD UK.</summary>
    public const string DpdUkSftp = "DPD_UK_SFTP";

    /// <summary>InPost.</summary>
    public const string InpostUk = "INPOST_UK";

    /// <summary>Javit.</summary>
    public const string Javit = "JAVIT";

    /// <summary>ZTO Express China.</summary>
    public const string ZtoDomestic = "ZTO_DOMESTIC";

    /// <summary>DHL Global Forwarding Guatemala.</summary>
    public const string DhlGtApi = "DHL_GT_API";

    /// <summary>CEVA Package.</summary>
    public const string CevaTracking = "CEVA_TRACKING";

    /// <summary>Komon Express.</summary>
    public const string KomonExpress = "KOMON_EXPRESS";

    /// <summary>East West Courier Pte Ltd.</summary>
    public const string EastwestcourierFtp = "EASTWESTCOURIER_FTP";

    /// <summary>Danniao.</summary>
    public const string Danniao = "DANNIAO";

    /// <summary>Spectran.</summary>
    public const string Spectran = "SPECTRAN";

    /// <summary>Deliver-iT.</summary>
    public const string DeliverIt = "DELIVER_IT";

    /// <summary>Relais Colis.</summary>
    public const string Relaiscolis = "RELAISCOLIS";

    /// <summary>GLS Spain.</summary>
    public const string GlsSpainApi = "GLS_SPAIN_API";

    /// <summary>PostPlus.</summary>
    public const string Postplus = "POSTPLUS";

    /// <summary>Airterra.</summary>
    public const string Airterra = "AIRTERRA";

    /// <summary>GIO Express Ecourier.</summary>
    public const string GioEcourierApi = "GIO_ECOURIER_API";

    /// <summary>DPD Switzerland.</summary>
    public const string DpdChSftp = "DPD_CH_SFTP";

    /// <summary>FedEx®.</summary>
    public const string FedexApi = "FEDEX_API";

    /// <summary>INTERSMARTTRANS &amp; SOLUTIONS SL.</summary>
    public const string Intersmarttrans = "INTERSMARTTRANS";

    /// <summary>Hermes UK.</summary>
    public const string HermesUkSftp = "HERMES_UK_SFTP";

    /// <summary>Exelot Ltd..</summary>
    public const string ExelotFtp = "EXELOT_FTP";

    /// <summary>DHL GLOBAL FORWARDING PANAMÁ.</summary>
    public const string DhlPaApi = "DHL_PA_API";

    /// <summary>Vir Transport.</summary>
    public const string VirtransportSftp = "VIRTRANSPORT_SFTP";

    /// <summary>Worldnet Logistics.</summary>
    public const string Worldnet = "WORLDNET";

    /// <summary>Instabox.</summary>
    public const string InstaboxWebhook = "INSTABOX_WEBHOOK";

    /// <summary>Keuhne + Nagel Global.</summary>
    public const string Kng = "KNG";

    /// <summary>Flash Express.</summary>
    public const string FlashexpressWebhook = "FLASHEXPRESS_WEBHOOK";

    /// <summary>Magyar Posta.</summary>
    public const string MagyarPostaApi = "MAGYAR_POSTA_API";

    /// <summary>WeShip.</summary>
    public const string WeshipApi = "WESHIP_API";

    /// <summary>Ohi.</summary>
    public const string OhiWebhook = "OHI_WEBHOOK";

    /// <summary>MUDITA.</summary>
    public const string Mudita = "MUDITA";

    /// <summary>Bluedart.</summary>
    public const string BluedartApi = "BLUEDART_API";

    /// <summary>T-cat.</summary>
    public const string TCatApi = "T_CAT_API";

    /// <summary>ADS Express.</summary>
    public const string Ads = "ADS";

    /// <summary>HR Parcel.</summary>
    public const string HermesIt = "HERMES_IT";

    /// <summary>FitzMark.</summary>
    public const string FitzmarkApi = "FITZMARK_API";

    /// <summary>Posti API.</summary>
    public const string PostiApi = "POSTI_API";

    /// <summary>SMSA Express.</summary>
    public const string SmsaExpressWebhook = "SMSA_EXPRESS_WEBHOOK";

    /// <summary>Tamer Logistics.</summary>
    public const string TamergroupWebhook = "TAMERGROUP_WEBHOOK";

    /// <summary>Livrapide.</summary>
    public const string Livrapide = "LIVRAPIDE";

    /// <summary>Nippon Express.</summary>
    public const string NipponExpress = "NIPPON_EXPRESS";

    /// <summary>Better Trucks.</summary>
    public const string Bettertrucks = "BETTERTRUCKS";

    /// <summary>FAN COURIER EXPRESS.</summary>
    public const string Fan = "FAN";

    /// <summary>USPS Flats (Pitney Bowes).</summary>
    public const string PbUspsflatsFtp = "PB_USPSFLATS_FTP";

    /// <summary>Parcel Right.</summary>
    public const string Parcelright = "PARCELRIGHT";

    /// <summary>iThink Logistics.</summary>
    public const string Ithinklogistics = "ITHINKLOGISTICS";

    /// <summary>Kerry Logistics.</summary>
    public const string KerryExpressThWebhook = "KERRY_EXPRESS_TH_WEBHOOK";

    /// <summary>eCoutier.</summary>
    public const string Ecoutier = "ECOUTIER";

    /// <summary>SENHONG INTERNATIONAL LOGISTICS.</summary>
    public const string Showl = "SHOWL";

    /// <summary>BRT Bartolini API.</summary>
    public const string BrtItApi = "BRT_IT_API";

    /// <summary>Rixon Logistics.</summary>
    public const string RixonhkApi = "RIXONHK_API";

    /// <summary>DB Schenker.</summary>
    public const string DbschenkerApi = "DBSCHENKER_API";

    /// <summary>Ilyang logistics.</summary>
    public const string Ilyanglogis = "ILYANGLOGIS";

    /// <summary>Mail Boxes Etc..</summary>
    public const string MailBoxEtc = "MAIL_BOX_ETC";

    /// <summary>WeShip.</summary>
    public const string Weship = "WESHIP";

    /// <summary>DHL eCommerce Solutions.</summary>
    public const string DhlGlobalMailApi = "DHL_GLOBAL_MAIL_API";

    /// <summary>Activos24.</summary>
    public const string Activos24Api = "ACTIVOS24_API";

    /// <summary>ATS Healthcare.</summary>
    public const string Atshealthcare = "ATSHEALTHCARE";

    /// <summary>Luwjistik.</summary>
    public const string Luwjistik = "LUWJISTIK";

    /// <summary>Gebrüder Weiss.</summary>
    public const string GwWorld = "GW_WORLD";

    /// <summary>fairsenden.</summary>
    public const string FairsendenApi = "FAIRSENDEN_API";

    /// <summary>SerVIP.</summary>
    public const string ServipWebhook = "SERVIP_WEBHOOK";

    /// <summary>Swiship.</summary>
    public const string Swiship = "SWISHIP";

    /// <summary>Transport Ambientales.</summary>
    public const string Tanet = "TANET";

    /// <summary>SHENZHEN HOTSIN CARGO INT'L FORWARDING CO.,LTD.</summary>
    public const string HotsinCargo = "HOTSIN_CARGO";

    /// <summary>Direx.</summary>
    public const string Direx = "DIREX";

    /// <summary>HuanTong.</summary>
    public const string Huantong = "HUANTONG";

    /// <summary>iMile.</summary>
    public const string ImileApi = "IMILE_API";

    /// <summary>Au Express.</summary>
    public const string Auexpress = "AUEXPRESS";

    /// <summary>NYT SUPPLY CHAIN LOGISTICS Co.,LTD.</summary>
    public const string Nytlogistics = "NYTLOGISTICS";

    /// <summary>DSV Futurewave.</summary>
    public const string DsvReference = "DSV_REFERENCE";

    /// <summary>Novofarma.</summary>
    public const string NovofarmaWebhook = "NOVOFARMA_WEBHOOK";

    /// <summary>AIT.</summary>
    public const string AitworldwideSftp = "AITWORLDWIDE_SFTP";

    /// <summary>Olive.</summary>
    public const string Shopolive = "SHOPOLIVE";

    /// <summary>Fast &amp; Furious.</summary>
    public const string FnfZa = "FNF_ZA";

    /// <summary>DHL eCommerce Greater China.</summary>
    public const string DhlEcommerceGc = "DHL_ECOMMERCE_GC";

    /// <summary>Fetchr.</summary>
    public const string Fetchr = "FETCHR";

    /// <summary>Starlinks Global.</summary>
    public const string StarlinksApi = "STARLINKS_API";

    /// <summary>YYEXPRESS.</summary>
    public const string Yyexpress = "YYEXPRESS";

    /// <summary>Servientrega.</summary>
    public const string Servientrega = "SERVIENTREGA";

    /// <summary>HanJin.</summary>
    public const string Hanjin = "HANJIN";

    /// <summary>Spanish Seur.</summary>
    public const string SpanishSeurFtp = "SPANISH_SEUR_FTP";

    /// <summary>DX (B2B).</summary>
    public const string DxB2bConnum = "DX_B2B_CONNUM";

    /// <summary>Helthjem.</summary>
    public const string HelthjemApi = "HELTHJEM_API";

    /// <summary>Inexpost.</summary>
    public const string Inexpost = "INEXPOST";

    /// <summary>A2B Express Logistics.</summary>
    public const string A2bBa = "A2B_BA";

    /// <summary>Rhenus Logistics.</summary>
    public const string RhenusGroup = "RHENUS_GROUP";

    /// <summary>Sber Logistics.</summary>
    public const string SberlogisticsRu = "SBERLOGISTICS_RU";

    /// <summary>Malca-Amit.</summary>
    public const string MalcaAmit = "MALCA_AMIT";

    /// <summary>Professional Parcel Logistics.</summary>
    public const string Ppl = "PPL";

    /// <summary>OSM Worldwide.</summary>
    public const string OsmWorldwideSftp = "OSM_WORLDWIDE_SFTP";

    /// <summary>ACI Logistix.</summary>
    public const string Acilogistix = "ACILOGISTIX";

    /// <summary>Optima Courier.</summary>
    public const string Optimacourier = "OPTIMACOURIER";

    /// <summary>Nova Poshta API.</summary>
    public const string NovaPoshtaApi = "NOVA_POSHTA_API";

    /// <summary>Loggi.</summary>
    public const string Loggi = "LOGGI";

    /// <summary>YiFan Express.</summary>
    public const string Yifan = "YIFAN";

    /// <summary>My DynaLogic.</summary>
    public const string Mydynalogic = "MYDYNALOGIC";

    /// <summary>Morning Global.</summary>
    public const string Morninglobal = "MORNINGLOBAL";

    /// <summary>Concise.</summary>
    public const string ConciseApi = "CONCISE_API";

    /// <summary>Falcon Express.</summary>
    public const string Fxtran = "FXTRAN";

    /// <summary>Deliver Your Parcel.</summary>
    public const string DeliveryourparcelZa = "DELIVERYOURPARCEL_ZA";

    /// <summary>uParcel.</summary>
    public const string Uparcel = "UPARCEL";

    /// <summary>Mobi Logistica.</summary>
    public const string MobiBr = "MOBI_BR";

    /// <summary>T&amp;W Delivery.</summary>
    public const string LoginextWebhook = "LOGINEXT_WEBHOOK";

    /// <summary>EMS.</summary>
    public const string Ems = "EMS";

    /// <summary>Speedy.</summary>
    public const string Speedy = "SPEEDY";

    /// <summary>Zoom.</summary>
    public const string ZoomRed = "ZOOM_RED";

    /// <summary>Navlungo.</summary>
    public const string Navlungo = "NAVLUNGO";

    /// <summary>Castle Parcels.</summary>
    public const string Castleparcels = "CASTLEPARCELS";

    /// <summary>Weee.</summary>
    public const string Weee = "WEEE";

    /// <summary>Packaly.</summary>
    public const string Packaly = "PACKALY";

    /// <summary>Yunhuipost.</summary>
    public const string Yunhuipost = "YUNHUIPOST";

    /// <summary>YouParcel.</summary>
    public const string Youparcel = "YOUPARCEL";

    /// <summary>Leman.</summary>
    public const string Leman = "LEMAN";

    /// <summary>Moovin.</summary>
    public const string Moovin = "MOOVIN";

    /// <summary>Urb-it.</summary>
    public const string UrbIt = "URB_IT";

    /// <summary>Multientrega.</summary>
    public const string Multientregapanama = "MULTIENTREGAPANAMA";

    /// <summary>Jusdasr.</summary>
    public const string Jusdasr = "JUSDASR";

    /// <summary>Discount Post.</summary>
    public const string Discountpost = "DISCOUNTPOST";

    /// <summary>Rhenus Logistics UK.</summary>
    public const string RhenusUk = "RHENUS_UK";

    /// <summary>Swiship JP.</summary>
    public const string SwishipJp = "SWISHIP_JP";

    /// <summary>GLS USA.</summary>
    public const string GlsUs = "GLS_US";

    /// <summary>Southwestern Motor Transport. Inc.</summary>
    public const string Smtl = "SMTL";

    /// <summary>Discount Post Emega.</summary>
    public const string Emega = "EMEGA";

    /// <summary>EXPRESSONE Slovenia.</summary>
    public const string ExpressoneSv = "EXPRESSONE_SV";

    /// <summary>hepsiJET.</summary>
    public const string Hepsijet = "HEPSIJET";

    /// <summary>Welivery.</summary>
    public const string Welivery = "WELIVERY";

    /// <summary>Bringer Parcel Services.</summary>
    public const string Bringer = "BRINGER";

    /// <summary>EasyRoutes.</summary>
    public const string Easyroutes = "EASYROUTES";

    /// <summary>MRW.</summary>
    public const string Mrw = "MRW";

    /// <summary>RPM.</summary>
    public const string Rpm = "RPM";

    /// <summary>DPD Portugal.</summary>
    public const string DpdPrt = "DPD_PRT";

    /// <summary>GLS Romania.</summary>
    public const string GlsRomania = "GLS_ROMANIA";

    /// <summary>LM Parcel.</summary>
    public const string Lmparcel = "LMPARCEL";

    /// <summary>GTA GSM.</summary>
    public const string Gtagsm = "GTAGSM";

    /// <summary>DOMINO.</summary>
    public const string Domino = "DOMINO";

    /// <summary>eShipper.</summary>
    public const string Eshipper = "ESHIPPER";

    /// <summary>Transpak Inc..</summary>
    public const string Transpak = "TRANSPAK";

    /// <summary>Xindus.</summary>
    public const string Xindus = "XINDUS";

    /// <summary>Aoyue.</summary>
    public const string Aoyue = "AOYUE";

    /// <summary>Easyparcel.</summary>
    public const string Easyparcel = "EASYPARCEL";

    /// <summary>EXPRESSONE.</summary>
    public const string Expressone = "EXPRESSONE";

    /// <summary>Sendeo Kargo.</summary>
    public const string SendeoKargo = "SENDEO_KARGO";

    /// <summary>Speedaf Express.</summary>
    public const string Speedaf = "SPEEDAF";

    /// <summary>eTower.</summary>
    public const string Etower = "ETOWER";

    /// <summary>GC Express.</summary>
    public const string Gcx = "GCX";

    /// <summary>Ninjavan Vietnam.</summary>
    public const string NinjavanVn = "NINJAVAN_VN";

    /// <summary>Allegro.</summary>
    public const string Allegro = "ALLEGRO";

    /// <summary>Jumppoint.</summary>
    public const string Jumppoint = "JUMPPOINT";

    /// <summary>ShipGlobal.</summary>
    public const string ShipglobalUs = "SHIPGLOBAL_US";

    /// <summary>Kinisi Transport Pty Ltd.</summary>
    public const string Kinisi = "KINISI";

    /// <summary>Oakh Harbour Freight Lines.</summary>
    public const string Oakh = "OAKH";

    /// <summary>American West.</summary>
    public const string Awest = "AWEST";

    /// <summary>Barsan Global Lojistik.</summary>
    public const string Barsan = "BARSAN";

    /// <summary>Energo Logistic.</summary>
    public const string Energologistic = "ENERGOLOGISTIC";

    /// <summary>Madrooex.</summary>
    public const string Madrooex = "MADROOEX";

    /// <summary>GoBolt.</summary>
    public const string Gobolt = "GOBOLT";

    /// <summary>Swiss Universal Express.</summary>
    public const string SwissUniversalExpress = "SWISS_UNIVERSAL_EXPRESS";

    /// <summary>IOR Direct Solutions.</summary>
    public const string Iordirect = "IORDIRECT";

    /// <summary>xmszm.</summary>
    public const string Xmszm = "XMSZM";

    /// <summary>GLS Hungary.</summary>
    public const string GlsHun = "GLS_HUN";

    /// <summary>Sendy Express.</summary>
    public const string Sendy = "SENDY";

    /// <summary>Brauns Express.</summary>
    public const string Braunsexpress = "BRAUNSEXPRESS";

    /// <summary>Grand Slam Express.</summary>
    public const string Grandslamexpress = "GRANDSLAMEXPRESS";

    /// <summary>XGS.</summary>
    public const string Xgs = "XGS";

    /// <summary>OTS.</summary>
    public const string Otschile = "OTSCHILE";

    /// <summary>Pack-Up.</summary>
    public const string PackUp = "PACK_UP";

    /// <summary>Parcelstars.</summary>
    public const string Parcelstars = "PARCELSTARS";

    /// <summary>Team Express Service LLC.</summary>
    public const string Teamexpressllc = "TEAMEXPRESSLLC";

    /// <summary>Asyad Express.</summary>
    public const string Asyadexpress = "ASYADEXPRESS";

    /// <summary>TDN.</summary>
    public const string Tdn = "TDN";

    /// <summary>Early Bird.</summary>
    public const string Earlybird = "EARLYBIRD";

    /// <summary>Cacesa.</summary>
    public const string Cacesa = "CACESA";

    /// <summary>Parceljet.</summary>
    public const string Parceljet = "PARCELJET";

    /// <summary>MNG Kargo.</summary>
    public const string MngKargo = "MNG_KARGO";

    /// <summary>Super Pac Line.</summary>
    public const string Superpackline = "SUPERPACKLINE";

    /// <summary>SpeedX.</summary>
    public const string Speedx = "SPEEDX";

    /// <summary>Vesyl.</summary>
    public const string Vesyl = "VESYL";

    /// <summary>Sky King.</summary>
    public const string Skyking = "SKYKING";

    /// <summary>DIR.</summary>
    public const string Dirmensajeria = "DIRMENSAJERIA";

    /// <summary>Netlogix.</summary>
    public const string Netlogixgroup = "NETLOGIXGROUP";

    /// <summary>ZYEX.</summary>
    public const string Zyou = "ZYOU";

    /// <summary>Jawar.</summary>
    public const string Jawar = "JAWAR";

    /// <summary>Associate Global Systems.</summary>
    public const string Agsystems = "AGSYSTEMS";

    /// <summary>GPS.</summary>
    public const string Gps = "GPS";

    /// <summary>PTT Kargo.</summary>
    public const string PttKargo = "PTT_KARGO";

    /// <summary>Maergo.</summary>
    public const string Maergo = "MAERGO";

    /// <summary>AICS.</summary>
    public const string Arihantcourier = "ARIHANTCOURIER";

    /// <summary>VicTas Freight Express.</summary>
    public const string Vtfe = "VTFE";

    /// <summary>Yunant.</summary>
    public const string Yunant = "YUNANT";

    /// <summary>Urbify.</summary>
    public const string Urbify = "URBIFY";

    /// <summary>pack-man.</summary>
    public const string PackMan = "PACK_MAN";

    /// <summary>LIEFERGRUN.</summary>
    public const string Liefergrun = "LIEFERGRUN";

    /// <summary>Obibox.</summary>
    public const string Obibox = "OBIBOX";

    /// <summary>Paikeda.</summary>
    public const string Paikeda = "PAIKEDA";

    /// <summary>Scotty.</summary>
    public const string Scotty = "SCOTTY";

    /// <summary>Intelcom.</summary>
    public const string IntelcomCa = "INTELCOM_CA";

    /// <summary>swe.</summary>
    public const string Swe = "SWE";

    /// <summary>Asendia Global.</summary>
    public const string Asendia = "ASENDIA";

    /// <summary>DPD Austria.</summary>
    public const string DpdAt = "DPD_AT";

    /// <summary>Relay.</summary>
    public const string Relay = "RELAY";

    /// <summary>ATA.</summary>
    public const string Ata = "ATA";

    /// <summary>SkyExpress Internationals.</summary>
    public const string SkyexpressInternational = "SKYEXPRESS_INTERNATIONAL";

    /// <summary>Surat Kargo.</summary>
    public const string SuratKargo = "SURAT_KARGO";

    /// <summary>SG LINK.</summary>
    public const string Sglink = "SGLINK";

    /// <summary>FleetOptics.</summary>
    public const string Fleetopticsinc = "FLEETOPTICSINC";

    /// <summary>shopline.</summary>
    public const string Shopline = "SHOPLINE";

    /// <summary>PIGGYSHIP.</summary>
    public const string Piggyship = "PIGGYSHIP";

    /// <summary>LogoiX.</summary>
    public const string Logoix = "LOGOIX";

    /// <summary>Kolay Gelsin.</summary>
    public const string KolayGelsin = "KOLAY_GELSIN";

    /// <summary>Associated Couriers.</summary>
    public const string AssociatedCouriers = "ASSOCIATED_COURIERS";

    /// <summary>ups-checker.</summary>
    public const string UpsChecker = "UPS_CHECKER";

    /// <summary>Wineshipping.</summary>
    public const string Wineshipping = "WINESHIPPING";

    /// <summary>Spedisci online.</summary>
    public const string Spedisci = "SPEDISCI";

    /// <summary>Fourkites.</summary>
    public const string Fourkites = "FOURKITES";

    /// <summary>Etonas.</summary>
    public const string Etonas = "ETONAS";

    /// <summary>Fin Mile.</summary>
    public const string Finmile = "FINMILE";

    /// <summary>Uniuni.</summary>
    public const string Uniuni = "UNIUNI";

    /// <summary>Rodonaves.</summary>
    public const string Rodonaves = "RODONAVES";

    /// <summary>Inpost Italy.</summary>
    public const string InpostIt = "INPOST_IT";

    /// <summary>Tforce Freight.</summary>
    public const string TforceFreight = "TFORCE_FREIGHT";

    /// <summary>Rich Mom.</summary>
    public const string Richmom = "RICHMOM";

    /// <summary>Corriere Franco.</summary>
    public const string Franco = "FRANCO";

    /// <summary>Ecparcel.</summary>
    public const string Ecparcel = "ECPARCEL";

    /// <summary>Fedex China.</summary>
    public const string FedexChina = "FEDEX_CHINA";

    /// <summary>Gofo Express.</summary>
    public const string GofoExpress = "GOFO_EXPRESS";

    /// <summary>Shipbob.</summary>
    public const string Shipbob = "SHIPBOB";

    /// <summary>Jersey Post Group.</summary>
    public const string JerseypostAtlas = "JERSEYPOST_ATLAS";

    /// <summary>Coretrails.</summary>
    public const string Coretrails = "CORETRAILS";

    /// <summary>Rhenus Logistics Italy.</summary>
    public const string RhenusItaly = "RHENUS_ITALY";

    /// <summary>Jadlog.</summary>
    public const string Jadlog = "JADLOG";

    /// <summary>Jitsu.</summary>
    public const string Jitsu = "JITSU";

    /// <summary>Yanwen Express.</summary>
    public const string YanwenExpress = "YANWEN_EXPRESS";

    /// <summary>Dashlink.</summary>
    public const string Dashlink = "DASHLINK";

    /// <summary>Seino Super Express.</summary>
    public const string SeinoSuperExpress = "SEINO_SUPER_EXPRESS";

    /// <summary>Floship.</summary>
    public const string Floship = "FLOSHIP";

    /// <summary>Metro Supply Chain.</summary>
    public const string Metroscg = "METROSCG";

    /// <summary>Sendparcel.</summary>
    public const string Sendparcel = "SENDPARCEL";

    /// <summary>P2p.</summary>
    public const string P2p = "P2P";

    /// <summary>Cn Express.</summary>
    public const string CnExpress = "CN_EXPRESS";

    /// <summary>Cirro Track.</summary>
    public const string Cirrotrack = "CIRROTRACK";

    /// <summary>Land Logistics.</summary>
    public const string LandLogistics = "LAND_LOGISTICS";

    /// <summary>Veho.</summary>
    public const string Veho = "VEHO";

    /// <summary>Medline.</summary>
    public const string Medline = "MEDLINE";

    /// <summary>Vdtrack.</summary>
    public const string Vdtrack = "VDTRACK";

    /// <summary>Sino Scm.</summary>
    public const string SinoScm = "SINO_SCM";

    /// <summary>3pe Express.</summary>
    public const string _3peExpress = "3PE_EXPRESS";

    /// <summary>Swiftx.</summary>
    public const string Swiftx = "SWIFTX";

    /// <summary>Sfyd Express.</summary>
    public const string Sfydexpress = "SFYDEXPRESS";

    /// <summary>Toptrans.</summary>
    public const string Toptrans = "TOPTRANS";

    /// <summary>PIN AG.</summary>
    public const string Pinag = "PINAG";

    /// <summary>Ontime.</summary>
    public const string Ontime = "ONTIME";

    /// <summary>Mobel Services.</summary>
    public const string Mobelservices = "MOBELSERVICES";

    /// <summary>Paack.</summary>
    public const string Paack = "PAACK";

    /// <summary>Urvaam.</summary>
    public const string Urvaam = "URVAAM";

    /// <summary>Shopee Express (Philippines).</summary>
    public const string SpxPh = "SPX_PH";

    /// <summary>Shopee Express (Vietnam) .</summary>
    public const string SpxVn = "SPX_VN";

    /// <summary>Stream.</summary>
    public const string Stream = "STREAM";

    /// <summary>First Logistics.</summary>
    public const string Firstlogistics = "FIRSTLOGISTICS";

    /// <summary>WMG Group.</summary>
    public const string Wmgdelivery = "WMGDELIVERY";

    /// <summary>Emile.</summary>
    public const string Emile = "EMILE";

    /// <summary>BFE Express.</summary>
    public const string BfeExpress = "BFE_EXPRESS";

    /// <summary>Castlers Software Company Limited.</summary>
    public const string Castlers = "CASTLERS";

    /// <summary>Emiro.</summary>
    public const string Emiro = "EMIRO";

    /// <summary>Amazon Spain.</summary>
    public const string AmazonEs = "AMAZON_ES";

    /// <summary>SkyNet Worldwide Express India.</summary>
    public const string SkynetworldwideIn = "SKYNETWORLDWIDE_IN";

    /// <summary>GOFO Italy.</summary>
    public const string GofoexpressIt = "GOFOEXPRESS_IT";

    /// <summary>RFL Runforint Logistics.</summary>
    public const string Runforint = "RUNFORINT";

    /// <summary>GOFO France.</summary>
    public const string GofoexpressFr = "GOFOEXPRESS_FR";

    /// <summary>Easy Express.</summary>
    public const string EasyExpress = "EASY_EXPRESS";

    /// <summary>Amazon MCF.</summary>
    public const string AmazonMcf = "AMAZON_MCF";

    /// <summary>SortHub.</summary>
    public const string Thenile = "THENILE";

    /// <summary>MG Cargo.</summary>
    public const string Mgcargo = "MGCARGO";

    /// <summary>Too Express.</summary>
    public const string Tooexpress = "TOOEXPRESS";

    /// <summary>Espoirer.</summary>
    public const string Espoirer = "ESPOIRER";

    /// <summary>Max Optra.</summary>
    public const string Maxoptra = "MAXOPTRA";

    /// <summary>Champagne Logistics.</summary>
    public const string ChampagneLogistics = "CHAMPAGNE_LOGISTICS";

    /// <summary>Dragon Star Curier.</summary>
    public const string Dragonstarcurier = "DRAGONSTARCURIER";

    /// <summary>GOFO Netherlands.</summary>
    public const string GofoexpressNl = "GOFOEXPRESS_NL";

    /// <summary>Peri Logistics.</summary>
    public const string PeriLogistics = "PERI_LOGISTICS";

    /// <summary>Sameday.</summary>
    public const string Sameday = "SAMEDAY";

    /// <summary>Vert Chez Vous (Labatut Group).</summary>
    public const string Vertchezvous = "VERTCHEZVOUS";

    /// <summary>ORLEN Paczka.</summary>
    public const string Orlenpaczka = "ORLENPACZKA";

    /// <summary>Rhenus.</summary>
    public const string RhenusCh = "RHENUS_CH";

    /// <summary>Bestfulfillpacket.</summary>
    public const string Bestfulfillpacket = "BESTFULFILLPACKET";

    /// <summary>Pro Carrier Returns.</summary>
    public const string ProcarrierReturns = "PROCARRIER_RETURNS";

    /// <summary>Basic Shipping.</summary>
    public const string BasicShipping = "BASIC_SHIPPING";

    /// <summary>Precision Deliveries.</summary>
    public const string PrecisionDeliveries = "PRECISION_DELIVERIES";

    /// <summary>Other.</summary>
    public const string Other = "OTHER";
}
