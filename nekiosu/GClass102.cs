using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters;

// Token: 0x02000102 RID: 258
[ComVisible(false)]
[GAttribute17(0)]
[GAttribute18(1)]
public class GClass102
{
	// Token: 0x1700007D RID: 125
	// (get) Token: 0x060008A1 RID: 2209 RVA: 0x0000B6DA File Offset: 0x000098DA
	// (set) Token: 0x060008A2 RID: 2210 RVA: 0x0000B6E2 File Offset: 0x000098E2
	[GAttribute17(2)]
	public virtual GInterface11 RecoveredType12331204
	{
		[GAttribute18(2)]
		get
		{
			return this.Method3854();
		}
		[GAttribute18(2)]
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value", "Reference resolver cannot be null.");
			}
			this._recoveredType12332973 = value;
		}
	}

	// Token: 0x1700007E RID: 126
	// (get) Token: 0x060008A3 RID: 2211 RVA: 0x0000B6FE File Offset: 0x000098FE
	// (set) Token: 0x060008A4 RID: 2212 RVA: 0x0000B706 File Offset: 0x00009906
	[GAttribute17(2)]
	public virtual GInterface16 RecoveredType17751205
	{
		[GAttribute18(2)]
		get
		{
			return this._recoveredType17752969;
		}
		[GAttribute18(2)]
		set
		{
			this._recoveredType17752969 = value;
		}
	}

	// Token: 0x1700007F RID: 127
	// (get) Token: 0x060008A5 RID: 2213 RVA: 0x0000B70F File Offset: 0x0000990F
	// (set) Token: 0x060008A6 RID: 2214 RVA: 0x0000B717 File Offset: 0x00009917
	[GAttribute17(2)]
	public virtual IEqualityComparer IEqualityComparer1206
	{
		[GAttribute18(2)]
		get
		{
			return this.iEqualityComparer;
		}
		[GAttribute18(2)]
		set
		{
			this.iEqualityComparer = value;
		}
	}

	// Token: 0x14000003 RID: 3
	// (add) Token: 0x060008A7 RID: 2215 RVA: 0x000512B4 File Offset: 0x0004F4B4
	// (remove) Token: 0x060008A8 RID: 2216 RVA: 0x000512EC File Offset: 0x0004F4EC
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	[method: GAttribute17(new byte[]
	{
		2,
		1
	})]
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	public virtual event EventHandler<GEventArgs1> EventHandler1207;

	// Token: 0x060008A9 RID: 2217 RVA: 0x00051324 File Offset: 0x0004F524
	public GClass102()
	{
		this.referenceLoopHandling2 = (GEnum26)0;
		this._recoveredType09352961 = (GEnum35)0;
		this.nullValueHandling2 = (GEnum24)0;
		this.defaultValueHandling2 = (GEnum17)0;
		this.objectCreationHandling2 = (GEnum25)0;
		this._recoveredType13962959 = (GEnum40)0;
		this._recoveredType14152965 = (GEnum41)0;
		this.typeNameHandling2 = (GEnum30)0;
		this._recoveredType10032966 = (GEnum36)0;
		this.streamingContext2 = GClass68.defaultContext;
		this._recoveredType20112971 = GClass169._recoveredType12935828;
		this.cultureInfo2 = GClass68.cultureInfo;
		this._recoveredType21142968 = GClass54.GetInstance();
	}

	// Token: 0x060008AA RID: 2218 RVA: 0x000513A4 File Offset: 0x0004F5A4
	public virtual SerializationBinder Method1781()
	{
		SerializationBinder serializationBinder = this._recoveredType20112971 as SerializationBinder;
		if (serializationBinder != null)
		{
			return serializationBinder;
		}
		GClass167 gclass = this._recoveredType20112971 as GClass167;
		if (gclass == null)
		{
			throw new InvalidOperationException("Cannot get SerializationBinder because an ISerializationBinder was previously set.");
		}
		return gclass.serializationBinder2;
	}

	// Token: 0x060008AB RID: 2219 RVA: 0x0000B720 File Offset: 0x00009920
	public virtual void Method1782(SerializationBinder serializationBinder_0)
	{
		if (serializationBinder_0 == null)
		{
			throw new ArgumentNullException("#=zUkSU2UA=", "Serialization binder cannot be null.");
		}
		this._recoveredType20112971 = ((serializationBinder_0 as GInterface19) ?? new GClass167(serializationBinder_0));
	}

	// Token: 0x060008AC RID: 2220 RVA: 0x0000B74B File Offset: 0x0000994B
	public virtual GInterface19 Method1783()
	{
		return this._recoveredType20112971;
	}

	// Token: 0x060008AD RID: 2221 RVA: 0x0000B753 File Offset: 0x00009953
	public virtual void Method1784(GInterface19 ginterface19_0)
	{
		if (ginterface19_0 == null)
		{
			throw new ArgumentNullException("value", "Serialization binder cannot be null.");
		}
		this._recoveredType20112971 = ginterface19_0;
	}

	// Token: 0x060008AE RID: 2222 RVA: 0x0000B76F File Offset: 0x0000996F
	public virtual GEnum30 Method1771()
	{
		return this.typeNameHandling2;
	}

	// Token: 0x060008AF RID: 2223 RVA: 0x0000B777 File Offset: 0x00009977
	public virtual void Method1772(GEnum30 genum30_0)
	{
		if (genum30_0 < (GEnum30)0 || genum30_0 > (GEnum30)4)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		this.typeNameHandling2 = genum30_0;
	}

	// Token: 0x060008B0 RID: 2224 RVA: 0x0000B793 File Offset: 0x00009993
	public virtual FormatterAssemblyStyle Method1775()
	{
		return (FormatterAssemblyStyle)this._recoveredType19652958;
	}

	// Token: 0x060008B1 RID: 2225 RVA: 0x0000B79B File Offset: 0x0000999B
	public virtual void Method1776(FormatterAssemblyStyle formatterAssemblyStyle_0)
	{
		if (formatterAssemblyStyle_0 < FormatterAssemblyStyle.Simple || formatterAssemblyStyle_0 > FormatterAssemblyStyle.Full)
		{
			throw new ArgumentOutOfRangeException("#=zUkSU2UA=");
		}
		this._recoveredType19652958 = (GEnum47)formatterAssemblyStyle_0;
	}

	// Token: 0x060008B2 RID: 2226 RVA: 0x0000B793 File Offset: 0x00009993
	public virtual GEnum47 Method1777()
	{
		return this._recoveredType19652958;
	}

	// Token: 0x060008B3 RID: 2227 RVA: 0x0000B7B7 File Offset: 0x000099B7
	public virtual void Method1778(GEnum47 genum47_0)
	{
		if (genum47_0 < (GEnum47)0 || genum47_0 > (GEnum47)1)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		this._recoveredType19652958 = genum47_0;
	}

	// Token: 0x060008B4 RID: 2228 RVA: 0x0000B7D3 File Offset: 0x000099D3
	public virtual GEnum40 Method1769()
	{
		return this._recoveredType13962959;
	}

	// Token: 0x060008B5 RID: 2229 RVA: 0x0000B7DB File Offset: 0x000099DB
	public virtual void Method1770(GEnum40 genum40_0)
	{
		if (genum40_0 < (GEnum40)0 || genum40_0 > (GEnum40)3)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		this._recoveredType13962959 = genum40_0;
	}

	// Token: 0x060008B6 RID: 2230 RVA: 0x0000B7F7 File Offset: 0x000099F7
	public virtual GEnum26 Method1767()
	{
		return this.referenceLoopHandling2;
	}

	// Token: 0x060008B7 RID: 2231 RVA: 0x0000B7FF File Offset: 0x000099FF
	public virtual void Method1768(GEnum26 genum26_0)
	{
		if (genum26_0 < (GEnum26)0 || genum26_0 > (GEnum26)2)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		this.referenceLoopHandling2 = genum26_0;
	}

	// Token: 0x060008B8 RID: 2232 RVA: 0x0000B81B File Offset: 0x00009A1B
	public virtual GEnum35 Method1761()
	{
		return this._recoveredType09352961;
	}

	// Token: 0x060008B9 RID: 2233 RVA: 0x0000B823 File Offset: 0x00009A23
	public virtual void Method1762(GEnum35 genum35_0)
	{
		if (genum35_0 < (GEnum35)0 || genum35_0 > (GEnum35)1)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		this._recoveredType09352961 = genum35_0;
	}

	// Token: 0x060008BA RID: 2234 RVA: 0x0000B83F File Offset: 0x00009A3F
	public virtual GEnum24 Method1763()
	{
		return this.nullValueHandling2;
	}

	// Token: 0x060008BB RID: 2235 RVA: 0x0000B847 File Offset: 0x00009A47
	public virtual void Method1764(GEnum24 genum24_0)
	{
		if (genum24_0 < (GEnum24)0 || genum24_0 > (GEnum24)1)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		this.nullValueHandling2 = genum24_0;
	}

	// Token: 0x060008BC RID: 2236 RVA: 0x0000B863 File Offset: 0x00009A63
	public virtual GEnum17 Method1757()
	{
		return this.defaultValueHandling2;
	}

	// Token: 0x060008BD RID: 2237 RVA: 0x0000B86B File Offset: 0x00009A6B
	public virtual void Method1758(GEnum17 genum17_0)
	{
		if (genum17_0 < (GEnum17)0 || genum17_0 > (GEnum17)3)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		this.defaultValueHandling2 = genum17_0;
	}

	// Token: 0x060008BE RID: 2238 RVA: 0x0000B887 File Offset: 0x00009A87
	public virtual GEnum25 Method1765()
	{
		return this.objectCreationHandling2;
	}

	// Token: 0x060008BF RID: 2239 RVA: 0x0000B88F File Offset: 0x00009A8F
	public virtual void Method1766(GEnum25 genum25_0)
	{
		if (genum25_0 < (GEnum25)0 || genum25_0 > (GEnum25)2)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		this.objectCreationHandling2 = genum25_0;
	}

	// Token: 0x060008C0 RID: 2240 RVA: 0x0000B8AB File Offset: 0x00009AAB
	public virtual GEnum41 Method1779()
	{
		return this._recoveredType14152965;
	}

	// Token: 0x060008C1 RID: 2241 RVA: 0x0000B8B3 File Offset: 0x00009AB3
	public virtual void Method1780(GEnum41 genum41_0)
	{
		if (genum41_0 < (GEnum41)0 || genum41_0 > (GEnum41)1)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		this._recoveredType14152965 = genum41_0;
	}

	// Token: 0x060008C2 RID: 2242 RVA: 0x0000B8CF File Offset: 0x00009ACF
	public virtual GEnum36 Method1773()
	{
		return this._recoveredType10032966;
	}

	// Token: 0x060008C3 RID: 2243 RVA: 0x0000B8D7 File Offset: 0x00009AD7
	public virtual void Method1774(GEnum36 genum36_0)
	{
		if (genum36_0 < (GEnum36)0 || genum36_0 > (GEnum36)2)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		this._recoveredType10032966 = genum36_0;
	}

	// Token: 0x060008C4 RID: 2244 RVA: 0x0000B8F3 File Offset: 0x00009AF3
	public virtual GClass101 Method1756()
	{
		if (this.jsonConverterCollection == null)
		{
			this.jsonConverterCollection = new GClass101();
		}
		return this.jsonConverterCollection;
	}

	// Token: 0x060008C5 RID: 2245 RVA: 0x0000B90E File Offset: 0x00009B0E
	public virtual GInterface20 Method1759()
	{
		return this._recoveredType21142968;
	}

	// Token: 0x060008C6 RID: 2246 RVA: 0x0000B916 File Offset: 0x00009B16
	public virtual void Method1760(GInterface20 ginterface20_0)
	{
		this._recoveredType21142968 = (ginterface20_0 ?? GClass54.GetInstance());
	}

	// Token: 0x060008C7 RID: 2247 RVA: 0x0000B928 File Offset: 0x00009B28
	public virtual StreamingContext Method1785()
	{
		return this.streamingContext2;
	}

	// Token: 0x060008C8 RID: 2248 RVA: 0x0000B930 File Offset: 0x00009B30
	public virtual void Method1786(StreamingContext streamingContext_0)
	{
		this.streamingContext2 = streamingContext_0;
	}

	// Token: 0x060008C9 RID: 2249 RVA: 0x0000B939 File Offset: 0x00009B39
	public virtual GEnum20 Method1787()
	{
		return this.nullable6.GetValueOrDefault();
	}

	// Token: 0x060008CA RID: 2250 RVA: 0x0000B946 File Offset: 0x00009B46
	public virtual void Method1788(GEnum20 genum20_0)
	{
		this.nullable6 = new GEnum20?(genum20_0);
	}

	// Token: 0x060008CB RID: 2251 RVA: 0x0000B954 File Offset: 0x00009B54
	public virtual GEnum14 Method1789()
	{
		return this.nullable7.GetValueOrDefault();
	}

	// Token: 0x060008CC RID: 2252 RVA: 0x0000B961 File Offset: 0x00009B61
	public virtual void Method1790(GEnum14 genum14_0)
	{
		this.nullable7 = new GEnum14?(genum14_0);
	}

	// Token: 0x060008CD RID: 2253 RVA: 0x0000B96F File Offset: 0x00009B6F
	public virtual GEnum16 Method1791()
	{
		return this.nullable8.GetValueOrDefault((GEnum16)3);
	}

	// Token: 0x060008CE RID: 2254 RVA: 0x0000B97D File Offset: 0x00009B7D
	public virtual void Method1792(GEnum16 genum16_0)
	{
		this.nullable8 = new GEnum16?(genum16_0);
	}

	// Token: 0x060008CF RID: 2255 RVA: 0x0000B98B File Offset: 0x00009B8B
	public virtual GEnum15 Method1793()
	{
		return this.nullable9.GetValueOrDefault((GEnum15)1);
	}

	// Token: 0x060008D0 RID: 2256 RVA: 0x0000B999 File Offset: 0x00009B99
	public virtual void Method1794(GEnum15 genum15_0)
	{
		this.nullable9 = new GEnum15?(genum15_0);
	}

	// Token: 0x060008D1 RID: 2257 RVA: 0x0000B9A7 File Offset: 0x00009BA7
	public virtual GEnum19 Method1797()
	{
		return this.nullable11.GetValueOrDefault();
	}

	// Token: 0x060008D2 RID: 2258 RVA: 0x0000B9B4 File Offset: 0x00009BB4
	public virtual void Method1798(GEnum19 genum19_0)
	{
		this.nullable11 = new GEnum19?(genum19_0);
	}

	// Token: 0x060008D3 RID: 2259 RVA: 0x0000B9C2 File Offset: 0x00009BC2
	public virtual GEnum18 Method1795()
	{
		return this.nullable10.GetValueOrDefault();
	}

	// Token: 0x060008D4 RID: 2260 RVA: 0x0000B9CF File Offset: 0x00009BCF
	public virtual void Method1796(GEnum18 genum18_0)
	{
		this.nullable10 = new GEnum18?(genum18_0);
	}

	// Token: 0x060008D5 RID: 2261 RVA: 0x0000B9DD File Offset: 0x00009BDD
	public virtual GEnum29 Method1799()
	{
		return this.nullable12.GetValueOrDefault();
	}

	// Token: 0x060008D6 RID: 2262 RVA: 0x0000B9EA File Offset: 0x00009BEA
	public virtual void Method1800(GEnum29 genum29_0)
	{
		this.nullable12 = new GEnum29?(genum29_0);
	}

	// Token: 0x060008D7 RID: 2263 RVA: 0x0000B9F8 File Offset: 0x00009BF8
	public virtual string Method1801()
	{
		return this.text2 ?? "yyyy'-'MM'-'dd'T'HH':'mm':'ss.FFFFFFFK";
	}

	// Token: 0x060008D8 RID: 2264 RVA: 0x0000BA09 File Offset: 0x00009C09
	public virtual void Method1802(string string_0)
	{
		this.text2 = string_0;
		this.flag3 = true;
	}

	// Token: 0x060008D9 RID: 2265 RVA: 0x0000BA19 File Offset: 0x00009C19
	public virtual CultureInfo Method1803()
	{
		return this.cultureInfo2 ?? GClass68.cultureInfo;
	}

	// Token: 0x060008DA RID: 2266 RVA: 0x0000BA2A File Offset: 0x00009C2A
	public virtual void Method1804(CultureInfo cultureInfo_0)
	{
		this.cultureInfo2 = cultureInfo_0;
	}

	// Token: 0x060008DB RID: 2267 RVA: 0x0000BA33 File Offset: 0x00009C33
	public virtual int? Method1805()
	{
		return this.nullable13;
	}

	// Token: 0x060008DC RID: 2268 RVA: 0x000513E4 File Offset: 0x0004F5E4
	public virtual void Method1806(int? nullable_0)
	{
		int? num = nullable_0;
		if (num.GetValueOrDefault() <= 0 & num != null)
		{
			throw new ArgumentException("Value must be positive.", "#=zUkSU2UA=");
		}
		this.nullable13 = nullable_0;
		this.flag2 = true;
	}

	// Token: 0x060008DD RID: 2269 RVA: 0x0000BA3B File Offset: 0x00009C3B
	public virtual bool Method1807()
	{
		return this.nullable14.GetValueOrDefault();
	}

	// Token: 0x060008DE RID: 2270 RVA: 0x0000BA48 File Offset: 0x00009C48
	public virtual void Method1808(bool bool_0)
	{
		this.nullable14 = new bool?(bool_0);
	}

	// Token: 0x060008DF RID: 2271 RVA: 0x0000BA56 File Offset: 0x00009C56
	internal bool Method3832()
	{
		return this.nullable14 != null;
	}

	// Token: 0x060008E0 RID: 2272 RVA: 0x0000BA63 File Offset: 0x00009C63
	public static GClass102 Method3833()
	{
		return new GClass102();
	}

	// Token: 0x060008E1 RID: 2273 RVA: 0x00051428 File Offset: 0x0004F628
	public static GClass102 Method3833([GAttribute17(2)] GClass68 gclass68_0)
	{
		GClass102 gclass = GClass102.Method3833();
		if (gclass68_0 != null)
		{
			GClass102.Method3837(gclass, gclass68_0);
		}
		return gclass;
	}

	// Token: 0x060008E2 RID: 2274 RVA: 0x0000BA6A File Offset: 0x00009C6A
	public static GClass102 Method3835()
	{
		Func<GClass68> defaultSettings = GClass67.DefaultSettings;
		return GClass102.Method3833((defaultSettings != null) ? defaultSettings() : null);
	}

	// Token: 0x060008E3 RID: 2275 RVA: 0x00051448 File Offset: 0x0004F648
	public static GClass102 Method3835([GAttribute17(2)] GClass68 gclass68_0)
	{
		GClass102 gclass = GClass102.Method3835();
		if (gclass68_0 != null)
		{
			GClass102.Method3837(gclass, gclass68_0);
		}
		return gclass;
	}

	// Token: 0x060008E4 RID: 2276 RVA: 0x00051468 File Offset: 0x0004F668
	private static void Method3837(GClass102 gclass102_0, GClass68 gclass68_0)
	{
		if (!GClass131.Method3165<GClass470>(gclass68_0.Converters))
		{
			for (int i = 0; i < gclass68_0.Converters.Count; i++)
			{
				gclass102_0.Method1756().Insert(i, gclass68_0.Converters[i]);
			}
		}
		if (gclass68_0.typeNameHandlingSetting != null)
		{
			gclass102_0.Method1772(gclass68_0.GetTypeNameHandling());
		}
		if (gclass68_0.nullable21 != null)
		{
			gclass102_0.Method1774(gclass68_0.Method11470());
		}
		if (gclass68_0.typeNameAssemblyFormatSetting != null)
		{
			gclass102_0.Method1778(gclass68_0.GetTypeNameAssemblyFormatValue());
		}
		if (gclass68_0.missingMemberHandlingSetting != null)
		{
			gclass102_0.Method1770(gclass68_0.GetMissingMemberHandling());
		}
		if (gclass68_0.referenceLoopHandlingSetting != null)
		{
			gclass102_0.Method1768(gclass68_0.GetReferenceLoopHandling());
		}
		if (gclass68_0.preserveReferencesHandlingSetting != null)
		{
			gclass102_0.Method1762(gclass68_0.GetPreserveReferencesHandling());
		}
		if (gclass68_0.objectCreationHandlingSetting != null)
		{
			gclass102_0.Method1766(gclass68_0.GetObjectCreationHandling());
		}
		if (gclass68_0.nullValueHandlingSetting != null)
		{
			gclass102_0.Method1764(gclass68_0.GetNullValueHandling());
		}
		if (gclass68_0.defaultValueHandlingSetting != null)
		{
			gclass102_0.Method1758(gclass68_0.GetDefaultValueHandling());
		}
		if (gclass68_0.metadataPropertyHandlingSetting != null)
		{
			gclass102_0.Method1780(gclass68_0.GetMetadataPropertyHandling());
		}
		if (gclass68_0.contextSetting != null)
		{
			gclass102_0.Method1786(gclass68_0.GetContext());
		}
		if (gclass68_0.checkAdditionalContentSetting != null)
		{
			gclass102_0.nullable14 = gclass68_0.checkAdditionalContentSetting;
		}
		if (gclass68_0.Error != null)
		{
			gclass102_0.EventHandler1207 += gclass68_0.Error;
		}
		if (gclass68_0.GetContractResolver() != null)
		{
			gclass102_0.Method1760(gclass68_0.GetContractResolver());
		}
		if (gclass68_0.GetReferenceResolverProvider() != null)
		{
			gclass102_0.RecoveredType12331204 = gclass68_0.GetReferenceResolverProvider()();
		}
		if (gclass68_0.GetTraceWriter() != null)
		{
			gclass102_0.RecoveredType17751205 = gclass68_0.GetTraceWriter();
		}
		if (gclass68_0.GetEqualityComparer() != null)
		{
			gclass102_0.IEqualityComparer1206 = gclass68_0.GetEqualityComparer();
		}
		if (gclass68_0.GetBinder() != null)
		{
			gclass102_0.Method1784(gclass68_0.GetBinder());
		}
		if (gclass68_0.formattingSetting != null)
		{
			gclass102_0.nullable6 = gclass68_0.formattingSetting;
		}
		if (gclass68_0.dateFormatHandlingSetting != null)
		{
			gclass102_0.nullable7 = gclass68_0.dateFormatHandlingSetting;
		}
		if (gclass68_0.dateTimeZoneHandlingSetting != null)
		{
			gclass102_0.nullable8 = gclass68_0.dateTimeZoneHandlingSetting;
		}
		if (gclass68_0.dateParseHandlingSetting != null)
		{
			gclass102_0.nullable9 = gclass68_0.dateParseHandlingSetting;
		}
		if (gclass68_0.dateFormatStringSet)
		{
			gclass102_0.text2 = gclass68_0.text;
			gclass102_0.flag3 = gclass68_0.dateFormatStringSet;
		}
		if (gclass68_0.floatFormatHandlingSetting != null)
		{
			gclass102_0.nullable10 = gclass68_0.floatFormatHandlingSetting;
		}
		if (gclass68_0.floatParseHandlingSetting != null)
		{
			gclass102_0.nullable11 = gclass68_0.floatParseHandlingSetting;
		}
		if (gclass68_0.stringEscapeHandlingSetting != null)
		{
			gclass102_0.nullable12 = gclass68_0.stringEscapeHandlingSetting;
		}
		if (gclass68_0.userCulture != null)
		{
			gclass102_0.cultureInfo2 = gclass68_0.userCulture;
		}
		if (gclass68_0.maxDepthSet)
		{
			gclass102_0.nullable13 = gclass68_0.maxDepthSetting;
			gclass102_0.flag2 = gclass68_0.maxDepthSet;
		}
	}

	// Token: 0x060008E5 RID: 2277 RVA: 0x0000BA82 File Offset: 0x00009C82
	[DebuggerStepThrough]
	public void Method3838(TextReader textReader_0, object object_0)
	{
		this.Method3838(new GClass88(textReader_0), object_0);
	}

	// Token: 0x060008E6 RID: 2278 RVA: 0x0000BA91 File Offset: 0x00009C91
	[DebuggerStepThrough]
	public void Method3838(GClass86 gclass86_0, object object_0)
	{
		this.Method1811(gclass86_0, object_0);
	}

	// Token: 0x060008E7 RID: 2279 RVA: 0x0005175C File Offset: 0x0004F95C
	internal virtual void Method1811(GClass86 gclass86_0, object object_0)
	{
		GClass228.Method12216(gclass86_0, "reader");
		GClass228.Method12216(object_0, "target");
		CultureInfo cultureInfo_;
		GEnum16? nullable_;
		GEnum15? nullable_2;
		GEnum19? nullable_3;
		int? nullable_4;
		string string_;
		this.Method3846(gclass86_0, out cultureInfo_, out nullable_, out nullable_2, out nullable_3, out nullable_4, out string_);
		GClass90 gclass = (this.RecoveredType17751205 == null || this.RecoveredType17751205.GetLevelFilter() < TraceLevel.Verbose) ? null : this.Method3852(gclass86_0);
		new GClass105(this).Method11644(gclass ?? gclass86_0, object_0);
		if (gclass != null)
		{
			this.RecoveredType17751205.WriteTrace(TraceLevel.Verbose, gclass.Method1186(), null);
		}
		this.Method3847(gclass86_0, cultureInfo_, nullable_, nullable_2, nullable_3, nullable_4, string_);
	}

	// Token: 0x060008E8 RID: 2280 RVA: 0x0000BA9B File Offset: 0x00009C9B
	[DebuggerStepThrough]
	[return: GAttribute17(2)]
	public object Method3841(GClass86 gclass86_0)
	{
		return this.Method3841(gclass86_0, null);
	}

	// Token: 0x060008E9 RID: 2281 RVA: 0x0000BAA5 File Offset: 0x00009CA5
	[DebuggerStepThrough]
	[return: GAttribute17(2)]
	public object Method3841(TextReader textReader_0, Type type_0)
	{
		return this.Method3841(new GClass88(textReader_0), type_0);
	}

	// Token: 0x060008EA RID: 2282 RVA: 0x0000BAB4 File Offset: 0x00009CB4
	[GAttribute18(2)]
	[DebuggerStepThrough]
	public T Method3841<T>([GAttribute17(1)] GClass86 gclass86_0)
	{
		return (T)((object)this.Method3841(gclass86_0, typeof(T)));
	}

	// Token: 0x060008EB RID: 2283 RVA: 0x0000BACC File Offset: 0x00009CCC
	[DebuggerStepThrough]
	[GAttribute18(2)]
	public object Method3841([GAttribute17(1)] GClass86 gclass86_0, Type type_0)
	{
		return this.Method1810(gclass86_0, type_0);
	}

	// Token: 0x060008EC RID: 2284 RVA: 0x000517F0 File Offset: 0x0004F9F0
	[GAttribute18(2)]
	internal virtual object Method1810([GAttribute17(1)] GClass86 gclass86_0, Type type_0)
	{
		GClass228.Method12216(gclass86_0, "reader");
		CultureInfo cultureInfo_;
		GEnum16? nullable_;
		GEnum15? nullable_2;
		GEnum19? nullable_3;
		int? nullable_4;
		string string_;
		this.Method3846(gclass86_0, out cultureInfo_, out nullable_, out nullable_2, out nullable_3, out nullable_4, out string_);
		GClass90 gclass = (this.RecoveredType17751205 == null || this.RecoveredType17751205.GetLevelFilter() < TraceLevel.Verbose) ? null : this.Method3852(gclass86_0);
		object result = new GClass105(this).Method11647(gclass ?? gclass86_0, type_0, this.Method1807());
		if (gclass != null)
		{
			this.RecoveredType17751205.WriteTrace(TraceLevel.Verbose, gclass.Method1186(), null);
		}
		this.Method3847(gclass86_0, cultureInfo_, nullable_, nullable_2, nullable_3, nullable_4, string_);
		return result;
	}

	// Token: 0x060008ED RID: 2285 RVA: 0x00051880 File Offset: 0x0004FA80
	[GAttribute18(2)]
	internal void Method3846([GAttribute17(1)] GClass86 gclass86_0, out CultureInfo cultureInfo_0, out GEnum16? nullable_0, out GEnum15? nullable_1, out GEnum19? nullable_2, out int? nullable_3, out string string_0)
	{
		if (this.cultureInfo2 != null && !this.cultureInfo2.Equals(gclass86_0.Culture))
		{
			cultureInfo_0 = gclass86_0.Culture;
			gclass86_0.Culture = this.cultureInfo2;
		}
		else
		{
			cultureInfo_0 = null;
		}
		if (this.nullable8 != null)
		{
			GEnum16 dateTimeZoneHandling = gclass86_0.GetDateTimeZoneHandling();
			GEnum16? genum = this.nullable8;
			if (!(dateTimeZoneHandling == genum.GetValueOrDefault() & genum != null))
			{
				nullable_0 = new GEnum16?(gclass86_0.GetDateTimeZoneHandling());
				gclass86_0.SetDateTimeZoneHandling(this.nullable8.GetValueOrDefault());
				goto IL_8C;
			}
		}
		nullable_0 = null;
		IL_8C:
		if (this.nullable9 != null)
		{
			GEnum15 dateParseHandling = gclass86_0.GetDateParseHandling();
			GEnum15? genum2 = this.nullable9;
			if (!(dateParseHandling == genum2.GetValueOrDefault() & genum2 != null))
			{
				nullable_1 = new GEnum15?(gclass86_0.GetDateParseHandling());
				gclass86_0.SetDateParseHandling(this.nullable9.GetValueOrDefault());
				goto IL_E6;
			}
		}
		nullable_1 = null;
		IL_E6:
		if (this.nullable11 != null)
		{
			GEnum19 floatParseHandling = gclass86_0.GetFloatParseHandling();
			GEnum19? genum3 = this.nullable11;
			if (!(floatParseHandling == genum3.GetValueOrDefault() & genum3 != null))
			{
				nullable_2 = new GEnum19?(gclass86_0.GetFloatParseHandling());
				gclass86_0.SetFloatParseHandling(this.nullable11.GetValueOrDefault());
				goto IL_141;
			}
		}
		nullable_2 = null;
		IL_141:
		if (this.flag2)
		{
			int? maxDepth = gclass86_0.GetMaxDepth();
			int? num = this.nullable13;
			if (!(maxDepth.GetValueOrDefault() == num.GetValueOrDefault() & maxDepth != null == (num != null)))
			{
				nullable_3 = gclass86_0.GetMaxDepth();
				gclass86_0.SetMaxDepth(this.nullable13);
				goto IL_19F;
			}
		}
		nullable_3 = null;
		IL_19F:
		if (this.flag3 && gclass86_0.GetDateFormatString() != this.text2)
		{
			string_0 = gclass86_0.GetDateFormatString();
			gclass86_0.SetDateFormatString(this.text2);
		}
		else
		{
			string_0 = null;
		}
		GClass88 gclass = gclass86_0 as GClass88;
		if (gclass != null && gclass.RecoveredType04919177 == null)
		{
			GClass54 gclass2 = this._recoveredType21142968 as GClass54;
			if (gclass2 != null)
			{
				gclass.RecoveredType04919177 = gclass2.GetNameTable();
			}
		}
	}

	// Token: 0x060008EE RID: 2286 RVA: 0x00051A90 File Offset: 0x0004FC90
	[GAttribute18(2)]
	private void Method3847([GAttribute17(1)] GClass86 gclass86_0, CultureInfo cultureInfo_0, GEnum16? nullable_0, GEnum15? nullable_1, GEnum19? nullable_2, int? nullable_3, string string_0)
	{
		if (cultureInfo_0 != null)
		{
			gclass86_0.Culture = cultureInfo_0;
		}
		if (nullable_0 != null)
		{
			gclass86_0.SetDateTimeZoneHandling(nullable_0.GetValueOrDefault());
		}
		if (nullable_1 != null)
		{
			gclass86_0.SetDateParseHandling(nullable_1.GetValueOrDefault());
		}
		if (nullable_2 != null)
		{
			gclass86_0.SetFloatParseHandling(nullable_2.GetValueOrDefault());
		}
		if (this.flag2)
		{
			gclass86_0.SetMaxDepth(nullable_3);
		}
		if (this.flag3)
		{
			gclass86_0.SetDateFormatString(string_0);
		}
		GClass88 gclass = gclass86_0 as GClass88;
		if (gclass != null && gclass.RecoveredType04919177 != null)
		{
			GClass54 gclass2 = this._recoveredType21142968 as GClass54;
			if (gclass2 != null && gclass.RecoveredType04919177 == gclass2.GetNameTable())
			{
				gclass.RecoveredType04919177 = null;
			}
		}
	}

	// Token: 0x060008EF RID: 2287 RVA: 0x0000BAD6 File Offset: 0x00009CD6
	public void Method3848(TextWriter textWriter_0, [GAttribute17(2)] object object_0)
	{
		this.Method3848(new GClass94(textWriter_0), object_0);
	}

	// Token: 0x060008F0 RID: 2288 RVA: 0x0000BAE5 File Offset: 0x00009CE5
	[GAttribute18(2)]
	public void Method3848([GAttribute17(1)] GClass92 gclass92_0, object object_0, Type type_0)
	{
		this.Method1812(gclass92_0, object_0, type_0);
	}

	// Token: 0x060008F1 RID: 2289 RVA: 0x0000BAF0 File Offset: 0x00009CF0
	public void Method3848(TextWriter textWriter_0, [GAttribute17(2)] object object_0, Type type_0)
	{
		this.Method3848(new GClass94(textWriter_0), object_0, type_0);
	}

	// Token: 0x060008F2 RID: 2290 RVA: 0x0000BB00 File Offset: 0x00009D00
	public void Method3848(GClass92 gclass92_0, [GAttribute17(2)] object object_0)
	{
		this.Method1812(gclass92_0, object_0, null);
	}

	// Token: 0x060008F3 RID: 2291 RVA: 0x00051B40 File Offset: 0x0004FD40
	private GClass90 Method3852(GClass86 gclass86_0)
	{
		GClass90 gclass = new GClass90(gclass86_0);
		if (gclass86_0.GetTokenType() != GEnum108.None)
		{
			gclass.Method1196();
		}
		return gclass;
	}

	// Token: 0x060008F4 RID: 2292 RVA: 0x00051B64 File Offset: 0x0004FD64
	[GAttribute18(2)]
	internal virtual void Method1812([GAttribute17(1)] GClass92 gclass92_0, object object_0, Type type_0)
	{
		GClass228.Method12216(gclass92_0, "jsonWriter");
		GEnum20? genum = null;
		if (this.nullable6 != null)
		{
			GEnum20 formatting = gclass92_0.GetFormatting();
			GEnum20? genum2 = this.nullable6;
			if (!(formatting == genum2.GetValueOrDefault() & genum2 != null))
			{
				genum = new GEnum20?(gclass92_0.GetFormatting());
				gclass92_0.SetFormatting(this.nullable6.GetValueOrDefault());
			}
		}
		GEnum14? genum3 = null;
		if (this.nullable7 != null)
		{
			GEnum14 dateFormatHandling = gclass92_0.GetDateFormatHandling();
			GEnum14? genum4 = this.nullable7;
			if (!(dateFormatHandling == genum4.GetValueOrDefault() & genum4 != null))
			{
				genum3 = new GEnum14?(gclass92_0.GetDateFormatHandling());
				gclass92_0.SetDateFormatHandling(this.nullable7.GetValueOrDefault());
			}
		}
		GEnum16? genum5 = null;
		if (this.nullable8 != null)
		{
			GEnum16 dateTimeZoneHandling = gclass92_0.GetDateTimeZoneHandling();
			GEnum16? genum6 = this.nullable8;
			if (!(dateTimeZoneHandling == genum6.GetValueOrDefault() & genum6 != null))
			{
				genum5 = new GEnum16?(gclass92_0.GetDateTimeZoneHandling());
				gclass92_0.SetDateTimeZoneHandling(this.nullable8.GetValueOrDefault());
			}
		}
		GEnum18? genum7 = null;
		if (this.nullable10 != null)
		{
			GEnum18 floatFormatHandling = gclass92_0.GetFloatFormatHandling();
			GEnum18? genum8 = this.nullable10;
			if (!(floatFormatHandling == genum8.GetValueOrDefault() & genum8 != null))
			{
				genum7 = new GEnum18?(gclass92_0.GetFloatFormatHandling());
				gclass92_0.SetFloatFormatHandling(this.nullable10.GetValueOrDefault());
			}
		}
		GEnum29? genum9 = null;
		if (this.nullable12 != null)
		{
			GEnum29 stringEscapeHandling = gclass92_0.GetStringEscapeHandling();
			GEnum29? genum10 = this.nullable12;
			if (!(stringEscapeHandling == genum10.GetValueOrDefault() & genum10 != null))
			{
				genum9 = new GEnum29?(gclass92_0.GetStringEscapeHandling());
				gclass92_0.SetStringEscapeHandling(this.nullable12.GetValueOrDefault());
			}
		}
		CultureInfo cultureInfo = null;
		if (this.cultureInfo2 != null && !this.cultureInfo2.Equals(gclass92_0.GetCulture()))
		{
			cultureInfo = gclass92_0.GetCulture();
			gclass92_0.SetCulture(this.cultureInfo2);
		}
		string dateFormatString = null;
		if (this.flag3 && gclass92_0.DateFormatString != this.text2)
		{
			dateFormatString = gclass92_0.DateFormatString;
			gclass92_0.DateFormatString = this.text2;
		}
		GClass96 gclass = (this.RecoveredType17751205 == null || this.RecoveredType17751205.GetLevelFilter() < TraceLevel.Verbose) ? null : new GClass96(gclass92_0);
		new GClass106(this).Method12834(gclass ?? gclass92_0, object_0, type_0);
		if (gclass != null)
		{
			this.RecoveredType17751205.WriteTrace(TraceLevel.Verbose, gclass.Method12021(), null);
		}
		if (genum != null)
		{
			gclass92_0.SetFormatting(genum.GetValueOrDefault());
		}
		if (genum3 != null)
		{
			gclass92_0.SetDateFormatHandling(genum3.GetValueOrDefault());
		}
		if (genum5 != null)
		{
			gclass92_0.SetDateTimeZoneHandling(genum5.GetValueOrDefault());
		}
		if (genum7 != null)
		{
			gclass92_0.SetFloatFormatHandling(genum7.GetValueOrDefault());
		}
		if (genum9 != null)
		{
			gclass92_0.SetStringEscapeHandling(genum9.GetValueOrDefault());
		}
		if (this.flag3)
		{
			gclass92_0.DateFormatString = dateFormatString;
		}
		if (cultureInfo != null)
		{
			gclass92_0.SetCulture(cultureInfo);
		}
	}

	// Token: 0x060008F5 RID: 2293 RVA: 0x0000BB0B File Offset: 0x00009D0B
	internal GInterface11 Method3854()
	{
		if (this._recoveredType12332973 == null)
		{
			this._recoveredType12332973 = new GClass222();
		}
		return this._recoveredType12332973;
	}

	// Token: 0x060008F6 RID: 2294 RVA: 0x0000BB26 File Offset: 0x00009D26
	[return: GAttribute17(2)]
	internal GClass470 Method3855(Type type_0)
	{
		return GClass102.Method3855(this.jsonConverterCollection, type_0);
	}

	// Token: 0x060008F7 RID: 2295 RVA: 0x00051E5C File Offset: 0x0005005C
	[return: GAttribute17(2)]
	internal static GClass470 Method3855([GAttribute17(new byte[]
	{
		2,
		1
	})] IList<GClass470> ilist_0, Type type_0)
	{
		if (ilist_0 != null)
		{
			for (int i = 0; i < ilist_0.Count; i++)
			{
				GClass470 gclass = ilist_0[i];
				if (gclass.CanConvert(type_0))
				{
					return gclass;
				}
			}
		}
		return null;
	}

	// Token: 0x060008F8 RID: 2296 RVA: 0x0000BB34 File Offset: 0x00009D34
	internal void Method3857(GEventArgs1 geventArgs1_0)
	{
		EventHandler<GEventArgs1> eventHandler = this.EventHandler1207;
		if (eventHandler == null)
		{
			return;
		}
		eventHandler(this, geventArgs1_0);
	}

	// Token: 0x040004C9 RID: 1225
	internal GEnum30 typeNameHandling2;

	// Token: 0x040004CA RID: 1226
	internal GEnum47 _recoveredType19652958;

	// Token: 0x040004CB RID: 1227
	internal GEnum40 _recoveredType13962959;

	// Token: 0x040004CC RID: 1228
	internal GEnum26 referenceLoopHandling2;

	// Token: 0x040004CD RID: 1229
	internal GEnum35 _recoveredType09352961;

	// Token: 0x040004CE RID: 1230
	internal GEnum25 objectCreationHandling2;

	// Token: 0x040004CF RID: 1231
	internal GEnum24 nullValueHandling2;

	// Token: 0x040004D0 RID: 1232
	internal GEnum17 defaultValueHandling2;

	// Token: 0x040004D1 RID: 1233
	internal GEnum41 _recoveredType14152965;

	// Token: 0x040004D2 RID: 1234
	internal GEnum36 _recoveredType10032966;

	// Token: 0x040004D3 RID: 1235
	[GAttribute17(2)]
	internal GClass101 jsonConverterCollection;

	// Token: 0x040004D4 RID: 1236
	internal GInterface20 _recoveredType21142968;

	// Token: 0x040004D5 RID: 1237
	[GAttribute17(2)]
	internal GInterface16 _recoveredType17752969;

	// Token: 0x040004D6 RID: 1238
	[GAttribute17(2)]
	internal IEqualityComparer iEqualityComparer;

	// Token: 0x040004D7 RID: 1239
	internal GInterface19 _recoveredType20112971;

	// Token: 0x040004D8 RID: 1240
	internal StreamingContext streamingContext2;

	// Token: 0x040004D9 RID: 1241
	[GAttribute17(2)]
	private GInterface11 _recoveredType12332973;

	// Token: 0x040004DA RID: 1242
	private GEnum20? nullable6;

	// Token: 0x040004DB RID: 1243
	private GEnum14? nullable7;

	// Token: 0x040004DC RID: 1244
	private GEnum16? nullable8;

	// Token: 0x040004DD RID: 1245
	private GEnum15? nullable9;

	// Token: 0x040004DE RID: 1246
	private GEnum18? nullable10;

	// Token: 0x040004DF RID: 1247
	private GEnum19? nullable11;

	// Token: 0x040004E0 RID: 1248
	private GEnum29? nullable12;

	// Token: 0x040004E1 RID: 1249
	private CultureInfo cultureInfo2;

	// Token: 0x040004E2 RID: 1250
	private int? nullable13;

	// Token: 0x040004E3 RID: 1251
	private bool flag2;

	// Token: 0x040004E4 RID: 1252
	private bool? nullable14;

	// Token: 0x040004E5 RID: 1253
	[GAttribute17(2)]
	private string text2;

	// Token: 0x040004E6 RID: 1254
	private bool flag3;
}
