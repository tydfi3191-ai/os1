using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters;

// Token: 0x020000A9 RID: 169
[ComVisible(false)]
[GAttribute17(0)]
[GAttribute18(2)]
public sealed class GClass68
{
	// Token: 0x17000024 RID: 36
	// (get) Token: 0x060003FE RID: 1022 RVA: 0x0000801E File Offset: 0x0000621E
	// (set) Token: 0x060003FF RID: 1023 RVA: 0x00008026 File Offset: 0x00006226
	[GAttribute17(1)]
	public IList<GClass470> Converters
	{
		[GAttribute18(1)]
		get
		{
			return this.iList;
		}
		[GAttribute18(1)]
		set
		{
			this.iList = value;
		}
	}

	// Token: 0x17000025 RID: 37
	// (get) Token: 0x06000400 RID: 1024 RVA: 0x0000802F File Offset: 0x0000622F
	// (set) Token: 0x06000401 RID: 1025 RVA: 0x00008037 File Offset: 0x00006237
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	public EventHandler<GEventArgs1> Error
	{
		[return: GAttribute17(new byte[]
		{
			2,
			1
		})]
		get
		{
			return this.eventHandler;
		}
		[param: GAttribute17(new byte[]
		{
			2,
			1
		})]
		set
		{
			this.eventHandler = value;
		}
	}

	// Token: 0x17000026 RID: 38
	// (get) Token: 0x06000402 RID: 1026 RVA: 0x00008040 File Offset: 0x00006240
	// (set) Token: 0x06000403 RID: 1027 RVA: 0x00008051 File Offset: 0x00006251
	[GAttribute17(1)]
	public string DateFormatString
	{
		[GAttribute18(1)]
		get
		{
			return this.text ?? "yyyy'-'MM'-'dd'T'HH':'mm':'ss.FFFFFFFK";
		}
		[GAttribute18(1)]
		set
		{
			this.text = value;
			this.dateFormatStringSet = true;
		}
	}

	// Token: 0x17000027 RID: 39
	// (get) Token: 0x06000404 RID: 1028 RVA: 0x00008061 File Offset: 0x00006261
	// (set) Token: 0x06000405 RID: 1029 RVA: 0x00008072 File Offset: 0x00006272
	[GAttribute17(1)]
	public CultureInfo Culture
	{
		[GAttribute18(1)]
		get
		{
			return this.userCulture ?? GClass68.cultureInfo;
		}
		[GAttribute18(1)]
		set
		{
			this.userCulture = value;
		}
	}

	// Token: 0x06000407 RID: 1031 RVA: 0x00008092 File Offset: 0x00006292
	[DebuggerStepThrough]
	public GClass68()
	{
		this.Converters = new List<GClass470>();
	}

	// Token: 0x06000408 RID: 1032 RVA: 0x00043C74 File Offset: 0x00041E74
	[GAttribute18(1)]
	public GClass68(GClass68 gclass68_0)
	{
		this.floatParseHandlingSetting = gclass68_0.floatParseHandlingSetting;
		this.floatFormatHandlingSetting = gclass68_0.floatFormatHandlingSetting;
		this.dateParseHandlingSetting = gclass68_0.dateParseHandlingSetting;
		this.dateTimeZoneHandlingSetting = gclass68_0.dateTimeZoneHandlingSetting;
		this.dateFormatHandlingSetting = gclass68_0.dateFormatHandlingSetting;
		this.formattingSetting = gclass68_0.formattingSetting;
		this.maxDepthSetting = gclass68_0.maxDepthSetting;
		this.maxDepthSet = gclass68_0.maxDepthSet;
		this.text = gclass68_0.text;
		this.dateFormatStringSet = gclass68_0.dateFormatStringSet;
		this.contextSetting = gclass68_0.contextSetting;
		this.Error = gclass68_0.Error;
		this.SetBinder(gclass68_0.GetBinder());
		this.SetTraceWriter(gclass68_0.GetTraceWriter());
		this.userCulture = gclass68_0.userCulture;
		this.SetReferenceResolverProvider(gclass68_0.GetReferenceResolverProvider());
		this.SetEqualityComparer(gclass68_0.GetEqualityComparer());
		this.SetContractResolver(gclass68_0.GetContractResolver());
		this.metadataPropertyHandlingSetting = gclass68_0.metadataPropertyHandlingSetting;
		this.typeNameAssemblyFormatSetting = gclass68_0.typeNameAssemblyFormatSetting;
		this.nullable21 = gclass68_0.nullable21;
		this.typeNameHandlingSetting = gclass68_0.typeNameHandlingSetting;
		this.missingMemberHandlingSetting = gclass68_0.missingMemberHandlingSetting;
		this.Converters = gclass68_0.Converters.ToList<GClass470>();
		this.defaultValueHandlingSetting = gclass68_0.defaultValueHandlingSetting;
		this.nullValueHandlingSetting = gclass68_0.nullValueHandlingSetting;
		this.objectCreationHandlingSetting = gclass68_0.objectCreationHandlingSetting;
		this.preserveReferencesHandlingSetting = gclass68_0.preserveReferencesHandlingSetting;
		this.referenceLoopHandlingSetting = gclass68_0.referenceLoopHandlingSetting;
		this.checkAdditionalContentSetting = gclass68_0.checkAdditionalContentSetting;
		this.stringEscapeHandlingSetting = gclass68_0.stringEscapeHandlingSetting;
	}

	// Token: 0x06000409 RID: 1033 RVA: 0x000080A5 File Offset: 0x000062A5
	public GEnum26 GetReferenceLoopHandling()
	{
		return this.referenceLoopHandlingSetting.GetValueOrDefault();
	}

	// Token: 0x0600040A RID: 1034 RVA: 0x000080B2 File Offset: 0x000062B2
	public void SetReferenceLoopHandling(GEnum26 genum26_0)
	{
		this.referenceLoopHandlingSetting = new GEnum26?(genum26_0);
	}

	// Token: 0x0600040B RID: 1035 RVA: 0x000080C0 File Offset: 0x000062C0
	public GEnum35 GetPreserveReferencesHandling()
	{
		return this.preserveReferencesHandlingSetting.GetValueOrDefault();
	}

	// Token: 0x0600040C RID: 1036 RVA: 0x000080CD File Offset: 0x000062CD
	public void SetPreserveReferencesHandling(GEnum35 genum35_0)
	{
		this.preserveReferencesHandlingSetting = new GEnum35?(genum35_0);
	}

	// Token: 0x0600040D RID: 1037 RVA: 0x000080DB File Offset: 0x000062DB
	public GEnum25 GetObjectCreationHandling()
	{
		return this.objectCreationHandlingSetting.GetValueOrDefault();
	}

	// Token: 0x0600040E RID: 1038 RVA: 0x000080E8 File Offset: 0x000062E8
	public void SetObjectCreationHandling(GEnum25 genum25_0)
	{
		this.objectCreationHandlingSetting = new GEnum25?(genum25_0);
	}

	// Token: 0x0600040F RID: 1039 RVA: 0x000080F6 File Offset: 0x000062F6
	public GEnum24 GetNullValueHandling()
	{
		return this.nullValueHandlingSetting.GetValueOrDefault();
	}

	// Token: 0x06000410 RID: 1040 RVA: 0x00008103 File Offset: 0x00006303
	public void SetNullValueHandling(GEnum24 genum24_0)
	{
		this.nullValueHandlingSetting = new GEnum24?(genum24_0);
	}

	// Token: 0x06000411 RID: 1041 RVA: 0x00008111 File Offset: 0x00006311
	public GEnum17 GetDefaultValueHandling()
	{
		return this.defaultValueHandlingSetting.GetValueOrDefault();
	}

	// Token: 0x06000412 RID: 1042 RVA: 0x0000811E File Offset: 0x0000631E
	public void SetDefaultValueHandling(GEnum17 genum17_0)
	{
		this.defaultValueHandlingSetting = new GEnum17?(genum17_0);
	}

	// Token: 0x06000413 RID: 1043 RVA: 0x0000812C File Offset: 0x0000632C
	public GEnum40 GetMissingMemberHandling()
	{
		return this.missingMemberHandlingSetting.GetValueOrDefault();
	}

	// Token: 0x06000414 RID: 1044 RVA: 0x00008139 File Offset: 0x00006339
	public void SetMissingMemberHandling(GEnum40 genum40_0)
	{
		this.missingMemberHandlingSetting = new GEnum40?(genum40_0);
	}

	// Token: 0x06000415 RID: 1045 RVA: 0x00008147 File Offset: 0x00006347
	public GEnum30 GetTypeNameHandling()
	{
		return this.typeNameHandlingSetting.GetValueOrDefault();
	}

	// Token: 0x06000416 RID: 1046 RVA: 0x00008154 File Offset: 0x00006354
	public void SetTypeNameHandling(GEnum30 genum30_0)
	{
		this.typeNameHandlingSetting = new GEnum30?(genum30_0);
	}

	// Token: 0x06000417 RID: 1047 RVA: 0x00008162 File Offset: 0x00006362
	public GEnum36 Method11470()
	{
		return this.nullable21.GetValueOrDefault();
	}

	// Token: 0x06000418 RID: 1048 RVA: 0x0000816F File Offset: 0x0000636F
	public void SetNullable9154_11471(GEnum36 genum36_0)
	{
		this.nullable21 = new GEnum36?(genum36_0);
	}

	// Token: 0x06000419 RID: 1049 RVA: 0x0000817D File Offset: 0x0000637D
	public FormatterAssemblyStyle GetTypeNameAssemblyFormat()
	{
		return (FormatterAssemblyStyle)this.GetTypeNameAssemblyFormatValue();
	}

	// Token: 0x0600041A RID: 1050 RVA: 0x00008185 File Offset: 0x00006385
	public void SetTypeNameAssemblyFormat(FormatterAssemblyStyle formatterAssemblyStyle_0)
	{
		this.SetTypeNameAssemblyFormatValue((GEnum47)formatterAssemblyStyle_0);
	}

	// Token: 0x0600041B RID: 1051 RVA: 0x0000818E File Offset: 0x0000638E
	public GEnum47 GetTypeNameAssemblyFormatValue()
	{
		return this.typeNameAssemblyFormatSetting.GetValueOrDefault();
	}

	// Token: 0x0600041C RID: 1052 RVA: 0x0000819B File Offset: 0x0000639B
	public void SetTypeNameAssemblyFormatValue(GEnum47 genum47_0)
	{
		this.typeNameAssemblyFormatSetting = new GEnum47?(genum47_0);
	}

	// Token: 0x0600041D RID: 1053 RVA: 0x000081A9 File Offset: 0x000063A9
	public GEnum41 GetMetadataPropertyHandling()
	{
		return this.metadataPropertyHandlingSetting.GetValueOrDefault();
	}

	// Token: 0x0600041E RID: 1054 RVA: 0x000081B6 File Offset: 0x000063B6
	public void SetMetadataPropertyHandling(GEnum41 genum41_0)
	{
		this.metadataPropertyHandlingSetting = new GEnum41?(genum41_0);
	}

	// Token: 0x0600041F RID: 1055 RVA: 0x000081C4 File Offset: 0x000063C4
	public GInterface20 GetContractResolver()
	{
		return this.contractResolver;
	}

	// Token: 0x06000420 RID: 1056 RVA: 0x000081CC File Offset: 0x000063CC
	public void SetContractResolver(GInterface20 ginterface20_0)
	{
		this.contractResolver = ginterface20_0;
	}

	// Token: 0x06000421 RID: 1057 RVA: 0x000081D5 File Offset: 0x000063D5
	public IEqualityComparer GetEqualityComparer()
	{
		return this.equalityComparer;
	}

	// Token: 0x06000422 RID: 1058 RVA: 0x000081DD File Offset: 0x000063DD
	public void SetEqualityComparer(IEqualityComparer iequalityComparer_0)
	{
		this.equalityComparer = iequalityComparer_0;
	}

	// Token: 0x06000423 RID: 1059 RVA: 0x000081E6 File Offset: 0x000063E6
	public GInterface11 GetReferenceResolver()
	{
		Func<GInterface11> func = this.GetReferenceResolverProvider();
		if (func == null)
		{
			return null;
		}
		return func();
	}

	// Token: 0x06000424 RID: 1060 RVA: 0x00043E00 File Offset: 0x00042000
	public void SetReferenceResolver(GInterface11 ginterface11_0)
	{
		GClass68.GClass69 gclass = new GClass68.GClass69();
		gclass._recoveredType12339128 = ginterface11_0;
		this.SetReferenceResolverProvider((gclass._recoveredType12339128 != null) ? new Func<GInterface11>(gclass.GetRecoveredType12339128_11455) : null);
	}

	// Token: 0x06000425 RID: 1061 RVA: 0x000081F9 File Offset: 0x000063F9
	public Func<GInterface11> GetReferenceResolverProvider()
	{
		return this.referenceResolverProvider;
	}

	// Token: 0x06000426 RID: 1062 RVA: 0x00008201 File Offset: 0x00006401
	public void SetReferenceResolverProvider(Func<GInterface11> func_0)
	{
		this.referenceResolverProvider = func_0;
	}

	// Token: 0x06000427 RID: 1063 RVA: 0x0000820A File Offset: 0x0000640A
	public GInterface16 GetTraceWriter()
	{
		return this.traceWriter;
	}

	// Token: 0x06000428 RID: 1064 RVA: 0x00008212 File Offset: 0x00006412
	public void SetTraceWriter(GInterface16 ginterface16_0)
	{
		this.traceWriter = ginterface16_0;
	}

	// Token: 0x06000429 RID: 1065 RVA: 0x00043E38 File Offset: 0x00042038
	public SerializationBinder GetSerializationBinder()
	{
		if (this.GetBinder() == null)
		{
			return null;
		}
		GClass167 gclass = this.GetBinder() as GClass167;
		if (gclass == null)
		{
			throw new InvalidOperationException("Cannot get SerializationBinder because an ISerializationBinder was previously set.");
		}
		return gclass.serializationBinder2;
	}

	// Token: 0x0600042A RID: 1066 RVA: 0x0000821B File Offset: 0x0000641B
	public void SetSerializationBinder(SerializationBinder serializationBinder_0)
	{
		this.SetBinder((serializationBinder_0 == null) ? null : new GClass167(serializationBinder_0));
	}

	// Token: 0x0600042B RID: 1067 RVA: 0x0000822F File Offset: 0x0000642F
	public GInterface19 GetBinder()
	{
		return this.binder;
	}

	// Token: 0x0600042C RID: 1068 RVA: 0x00008237 File Offset: 0x00006437
	public void SetBinder(GInterface19 ginterface19_0)
	{
		this.binder = ginterface19_0;
	}

	// Token: 0x0600042D RID: 1069 RVA: 0x00043E70 File Offset: 0x00042070
	public StreamingContext GetContext()
	{
		StreamingContext? streamingContext = this.contextSetting;
		if (streamingContext == null)
		{
			return GClass68.defaultContext;
		}
		return streamingContext.GetValueOrDefault();
	}

	// Token: 0x0600042E RID: 1070 RVA: 0x00008240 File Offset: 0x00006440
	public void SetContext(StreamingContext streamingContext_0)
	{
		this.contextSetting = new StreamingContext?(streamingContext_0);
	}

	// Token: 0x0600042F RID: 1071 RVA: 0x0000824E File Offset: 0x0000644E
	public int? GetMaxDepth()
	{
		if (!this.maxDepthSet)
		{
			return new int?(64);
		}
		return this.maxDepthSetting;
	}

	// Token: 0x06000430 RID: 1072 RVA: 0x00043E9C File Offset: 0x0004209C
	public void SetMaxDepth(int? nullable_0)
	{
		int? num = nullable_0;
		if (num.GetValueOrDefault() <= 0 & num != null)
		{
			throw new ArgumentException("Value must be positive.", "#=zUkSU2UA=");
		}
		this.maxDepthSetting = nullable_0;
		this.maxDepthSet = true;
	}

	// Token: 0x06000431 RID: 1073 RVA: 0x00008266 File Offset: 0x00006466
	public GEnum20 GetFormatting()
	{
		return this.formattingSetting.GetValueOrDefault();
	}

	// Token: 0x06000432 RID: 1074 RVA: 0x00008273 File Offset: 0x00006473
	public void SetFormatting(GEnum20 genum20_0)
	{
		this.formattingSetting = new GEnum20?(genum20_0);
	}

	// Token: 0x06000433 RID: 1075 RVA: 0x00008281 File Offset: 0x00006481
	public GEnum14 GetDateFormatHandling()
	{
		return this.dateFormatHandlingSetting.GetValueOrDefault();
	}

	// Token: 0x06000434 RID: 1076 RVA: 0x0000828E File Offset: 0x0000648E
	public void SetDateFormatHandling(GEnum14 genum14_0)
	{
		this.dateFormatHandlingSetting = new GEnum14?(genum14_0);
	}

	// Token: 0x06000435 RID: 1077 RVA: 0x0000829C File Offset: 0x0000649C
	public GEnum16 GetDateTimeZoneHandling()
	{
		return this.dateTimeZoneHandlingSetting.GetValueOrDefault((GEnum16)3);
	}

	// Token: 0x06000436 RID: 1078 RVA: 0x000082AA File Offset: 0x000064AA
	public void SetDateTimeZoneHandling(GEnum16 genum16_0)
	{
		this.dateTimeZoneHandlingSetting = new GEnum16?(genum16_0);
	}

	// Token: 0x06000437 RID: 1079 RVA: 0x000082B8 File Offset: 0x000064B8
	public GEnum15 GetDateParseHandling()
	{
		return this.dateParseHandlingSetting.GetValueOrDefault((GEnum15)1);
	}

	// Token: 0x06000438 RID: 1080 RVA: 0x000082C6 File Offset: 0x000064C6
	public void SetDateParseHandling(GEnum15 genum15_0)
	{
		this.dateParseHandlingSetting = new GEnum15?(genum15_0);
	}

	// Token: 0x06000439 RID: 1081 RVA: 0x000082D4 File Offset: 0x000064D4
	public GEnum18 GetFloatFormatHandling()
	{
		return this.floatFormatHandlingSetting.GetValueOrDefault();
	}

	// Token: 0x0600043A RID: 1082 RVA: 0x000082E1 File Offset: 0x000064E1
	public void SetFloatFormatHandling(GEnum18 genum18_0)
	{
		this.floatFormatHandlingSetting = new GEnum18?(genum18_0);
	}

	// Token: 0x0600043B RID: 1083 RVA: 0x000082EF File Offset: 0x000064EF
	public GEnum19 GetFloatParseHandling()
	{
		return this.floatParseHandlingSetting.GetValueOrDefault();
	}

	// Token: 0x0600043C RID: 1084 RVA: 0x000082FC File Offset: 0x000064FC
	public void SetFloatParseHandling(GEnum19 genum19_0)
	{
		this.floatParseHandlingSetting = new GEnum19?(genum19_0);
	}

	// Token: 0x0600043D RID: 1085 RVA: 0x0000830A File Offset: 0x0000650A
	public GEnum29 GetStringEscapeHandling()
	{
		return this.stringEscapeHandlingSetting.GetValueOrDefault();
	}

	// Token: 0x0600043E RID: 1086 RVA: 0x00008317 File Offset: 0x00006517
	public void SetStringEscapeHandling(GEnum29 genum29_0)
	{
		this.stringEscapeHandlingSetting = new GEnum29?(genum29_0);
	}

	// Token: 0x0600043F RID: 1087 RVA: 0x00008325 File Offset: 0x00006525
	public bool GetCheckAdditionalContent()
	{
		return this.checkAdditionalContentSetting.GetValueOrDefault();
	}

	// Token: 0x06000440 RID: 1088 RVA: 0x00008332 File Offset: 0x00006532
	public void SetCheckAdditionalContent(bool bool_0)
	{
		this.checkAdditionalContentSetting = new bool?(bool_0);
	}

	// Token: 0x04000397 RID: 919
	internal static readonly StreamingContext defaultContext = default(StreamingContext);

	// Token: 0x04000398 RID: 920
	[GAttribute17(1)]
	internal static readonly CultureInfo cultureInfo = CultureInfo.InvariantCulture;

	// Token: 0x04000399 RID: 921
	internal GEnum20? formattingSetting;

	// Token: 0x0400039A RID: 922
	internal GEnum14? dateFormatHandlingSetting;

	// Token: 0x0400039B RID: 923
	internal GEnum16? dateTimeZoneHandlingSetting;

	// Token: 0x0400039C RID: 924
	internal GEnum15? dateParseHandlingSetting;

	// Token: 0x0400039D RID: 925
	internal GEnum18? floatFormatHandlingSetting;

	// Token: 0x0400039E RID: 926
	internal GEnum19? floatParseHandlingSetting;

	// Token: 0x0400039F RID: 927
	internal GEnum29? stringEscapeHandlingSetting;

	// Token: 0x040003A0 RID: 928
	internal CultureInfo userCulture;

	// Token: 0x040003A1 RID: 929
	internal bool? checkAdditionalContentSetting;

	// Token: 0x040003A2 RID: 930
	internal int? maxDepthSetting;

	// Token: 0x040003A3 RID: 931
	internal bool maxDepthSet;

	// Token: 0x040003A4 RID: 932
	internal string text;

	// Token: 0x040003A5 RID: 933
	internal bool dateFormatStringSet;

	// Token: 0x040003A6 RID: 934
	internal GEnum47? typeNameAssemblyFormatSetting;

	// Token: 0x040003A7 RID: 935
	internal GEnum17? defaultValueHandlingSetting;

	// Token: 0x040003A8 RID: 936
	internal GEnum40? missingMemberHandlingSetting;

	// Token: 0x040003A9 RID: 937
	internal GEnum24? nullValueHandlingSetting;

	// Token: 0x040003AA RID: 938
	internal GEnum25? objectCreationHandlingSetting;

	// Token: 0x040003AB RID: 939
	internal GEnum35? preserveReferencesHandlingSetting;

	// Token: 0x040003AC RID: 940
	internal GEnum26? referenceLoopHandlingSetting;

	// Token: 0x040003AD RID: 941
	internal StreamingContext? contextSetting;

	// Token: 0x040003AE RID: 942
	internal GEnum41? metadataPropertyHandlingSetting;

	// Token: 0x040003AF RID: 943
	internal GEnum30? typeNameHandlingSetting;

	// Token: 0x040003B0 RID: 944
	internal GEnum36? nullable21;

	// Token: 0x040003B1 RID: 945
	[GAttribute17(1)]
	private IList<GClass470> iList;

	// Token: 0x040003B2 RID: 946
	private GInterface20 contractResolver;

	// Token: 0x040003B3 RID: 947
	private IEqualityComparer equalityComparer;

	// Token: 0x040003B4 RID: 948
	private Func<GInterface11> referenceResolverProvider;

	// Token: 0x040003B5 RID: 949
	private GInterface16 traceWriter;

	// Token: 0x040003B6 RID: 950
	private GInterface19 binder;

	// Token: 0x040003B7 RID: 951
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	private EventHandler<GEventArgs1> eventHandler;

	// Token: 0x020000AA RID: 170
	public sealed class GClass69
	{
		// Token: 0x06000441 RID: 1089 RVA: 0x00008340 File Offset: 0x00006540
		internal GInterface11 GetRecoveredType12339128_11455()
		{
			return this._recoveredType12339128;
		}

		// Token: 0x040003B8 RID: 952
		[GAttribute17(0)]
		public GInterface11 _recoveredType12339128;
	}
}
