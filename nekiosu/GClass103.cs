using System;
using System.Collections;
using System.Globalization;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters;

// Token: 0x0200010C RID: 268
[GAttribute17(0)]
[GAttribute18(1)]
public sealed class GClass103 : GClass102
{
	// Token: 0x17000080 RID: 128
	// (get) Token: 0x06000968 RID: 2408 RVA: 0x0000BDA1 File Offset: 0x00009FA1
	// (set) Token: 0x06000969 RID: 2409 RVA: 0x0000BDAE File Offset: 0x00009FAE
	[GAttribute17(2)]
	public override GInterface11 RecoveredType12331204
	{
		[GAttribute18(2)]
		get
		{
			return this.jsonSerializer.RecoveredType12331204;
		}
		[GAttribute18(2)]
		set
		{
			this.jsonSerializer.RecoveredType12331204 = value;
		}
	}

	// Token: 0x17000081 RID: 129
	// (get) Token: 0x0600096A RID: 2410 RVA: 0x0000BDBC File Offset: 0x00009FBC
	// (set) Token: 0x0600096B RID: 2411 RVA: 0x0000BDC9 File Offset: 0x00009FC9
	[GAttribute17(2)]
	public override GInterface16 RecoveredType17751205
	{
		[GAttribute18(2)]
		get
		{
			return this.jsonSerializer.RecoveredType17751205;
		}
		[GAttribute18(2)]
		set
		{
			this.jsonSerializer.RecoveredType17751205 = value;
		}
	}

	// Token: 0x17000082 RID: 130
	// (get) Token: 0x0600096C RID: 2412 RVA: 0x0000BDD7 File Offset: 0x00009FD7
	// (set) Token: 0x0600096D RID: 2413 RVA: 0x0000BDE4 File Offset: 0x00009FE4
	[GAttribute17(2)]
	public override IEqualityComparer IEqualityComparer1206
	{
		[GAttribute18(2)]
		get
		{
			return this.jsonSerializer.IEqualityComparer1206;
		}
		[GAttribute18(2)]
		set
		{
			this.jsonSerializer.IEqualityComparer1206 = value;
		}
	}

	// Token: 0x14000004 RID: 4
	// (add) Token: 0x0600096E RID: 2414 RVA: 0x0000BDF2 File Offset: 0x00009FF2
	// (remove) Token: 0x0600096F RID: 2415 RVA: 0x0000BE00 File Offset: 0x0000A000
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	public override event EventHandler<GEventArgs1> EventHandler1207
	{
		add
		{
			this.jsonSerializer.EventHandler1207 += value;
		}
		remove
		{
			this.jsonSerializer.EventHandler1207 -= value;
		}
	}

	// Token: 0x06000970 RID: 2416 RVA: 0x0000BE0E File Offset: 0x0000A00E
	public GClass103(GClass105 gclass105_0)
	{
		GClass228.Method12216(gclass105_0, "serializerReader");
		this.jsonSerializerInternalReader2 = gclass105_0;
		this.jsonSerializer = gclass105_0.jsonSerializer2;
	}

	// Token: 0x06000971 RID: 2417 RVA: 0x0000BE34 File Offset: 0x0000A034
	public GClass103(GClass106 gclass106_0)
	{
		GClass228.Method12216(gclass106_0, "serializerWriter");
		this.jsonSerializerInternalWriter2 = gclass106_0;
		this.jsonSerializer = gclass106_0.jsonSerializer2;
	}

	// Token: 0x06000972 RID: 2418 RVA: 0x0000BE5A File Offset: 0x0000A05A
	public override GClass101 Method1756()
	{
		return this.jsonSerializer.Method1756();
	}

	// Token: 0x06000973 RID: 2419 RVA: 0x0000BE67 File Offset: 0x0000A067
	public override GEnum17 Method1757()
	{
		return this.jsonSerializer.Method1757();
	}

	// Token: 0x06000974 RID: 2420 RVA: 0x0000BE74 File Offset: 0x0000A074
	public override void Method1758(GEnum17 genum17_0)
	{
		this.jsonSerializer.Method1758(genum17_0);
	}

	// Token: 0x06000975 RID: 2421 RVA: 0x0000BE82 File Offset: 0x0000A082
	public override GInterface20 Method1759()
	{
		return this.jsonSerializer.Method1759();
	}

	// Token: 0x06000976 RID: 2422 RVA: 0x0000BE8F File Offset: 0x0000A08F
	public override void Method1760(GInterface20 ginterface20_0)
	{
		this.jsonSerializer.Method1760(ginterface20_0);
	}

	// Token: 0x06000977 RID: 2423 RVA: 0x0000BE9D File Offset: 0x0000A09D
	public override GEnum35 Method1761()
	{
		return this.jsonSerializer.Method1761();
	}

	// Token: 0x06000978 RID: 2424 RVA: 0x0000BEAA File Offset: 0x0000A0AA
	public override void Method1762(GEnum35 genum35_0)
	{
		this.jsonSerializer.Method1762(genum35_0);
	}

	// Token: 0x06000979 RID: 2425 RVA: 0x0000BEB8 File Offset: 0x0000A0B8
	public override GEnum24 Method1763()
	{
		return this.jsonSerializer.Method1763();
	}

	// Token: 0x0600097A RID: 2426 RVA: 0x0000BEC5 File Offset: 0x0000A0C5
	public override void Method1764(GEnum24 genum24_0)
	{
		this.jsonSerializer.Method1764(genum24_0);
	}

	// Token: 0x0600097B RID: 2427 RVA: 0x0000BED3 File Offset: 0x0000A0D3
	public override GEnum25 Method1765()
	{
		return this.jsonSerializer.Method1765();
	}

	// Token: 0x0600097C RID: 2428 RVA: 0x0000BEE0 File Offset: 0x0000A0E0
	public override void Method1766(GEnum25 genum25_0)
	{
		this.jsonSerializer.Method1766(genum25_0);
	}

	// Token: 0x0600097D RID: 2429 RVA: 0x0000BEEE File Offset: 0x0000A0EE
	public override GEnum26 Method1767()
	{
		return this.jsonSerializer.Method1767();
	}

	// Token: 0x0600097E RID: 2430 RVA: 0x0000BEFB File Offset: 0x0000A0FB
	public override void Method1768(GEnum26 genum26_0)
	{
		this.jsonSerializer.Method1768(genum26_0);
	}

	// Token: 0x0600097F RID: 2431 RVA: 0x0000BF09 File Offset: 0x0000A109
	public override GEnum40 Method1769()
	{
		return this.jsonSerializer.Method1769();
	}

	// Token: 0x06000980 RID: 2432 RVA: 0x0000BF16 File Offset: 0x0000A116
	public override void Method1770(GEnum40 genum40_0)
	{
		this.jsonSerializer.Method1770(genum40_0);
	}

	// Token: 0x06000981 RID: 2433 RVA: 0x0000BF24 File Offset: 0x0000A124
	public override GEnum30 Method1771()
	{
		return this.jsonSerializer.Method1771();
	}

	// Token: 0x06000982 RID: 2434 RVA: 0x0000BF31 File Offset: 0x0000A131
	public override void Method1772(GEnum30 genum30_0)
	{
		this.jsonSerializer.Method1772(genum30_0);
	}

	// Token: 0x06000983 RID: 2435 RVA: 0x0000BF3F File Offset: 0x0000A13F
	public override GEnum36 Method1773()
	{
		return this.jsonSerializer.Method1773();
	}

	// Token: 0x06000984 RID: 2436 RVA: 0x0000BF4C File Offset: 0x0000A14C
	public override void Method1774(GEnum36 genum36_0)
	{
		this.jsonSerializer.Method1774(genum36_0);
	}

	// Token: 0x06000985 RID: 2437 RVA: 0x0000BF5A File Offset: 0x0000A15A
	public override FormatterAssemblyStyle Method1775()
	{
		return this.jsonSerializer.Method1775();
	}

	// Token: 0x06000986 RID: 2438 RVA: 0x0000BF67 File Offset: 0x0000A167
	public override void Method1776(FormatterAssemblyStyle formatterAssemblyStyle_0)
	{
		this.jsonSerializer.Method1776(formatterAssemblyStyle_0);
	}

	// Token: 0x06000987 RID: 2439 RVA: 0x0000BF75 File Offset: 0x0000A175
	public override GEnum47 Method1777()
	{
		return this.jsonSerializer.Method1777();
	}

	// Token: 0x06000988 RID: 2440 RVA: 0x0000BF82 File Offset: 0x0000A182
	public override void Method1778(GEnum47 genum47_0)
	{
		this.jsonSerializer.Method1778(genum47_0);
	}

	// Token: 0x06000989 RID: 2441 RVA: 0x0000BF90 File Offset: 0x0000A190
	public override GEnum41 Method1779()
	{
		return this.jsonSerializer.Method1779();
	}

	// Token: 0x0600098A RID: 2442 RVA: 0x0000BF9D File Offset: 0x0000A19D
	public override void Method1780(GEnum41 genum41_0)
	{
		this.jsonSerializer.Method1780(genum41_0);
	}

	// Token: 0x0600098B RID: 2443 RVA: 0x0000BFAB File Offset: 0x0000A1AB
	public override SerializationBinder Method1781()
	{
		return this.jsonSerializer.Method1781();
	}

	// Token: 0x0600098C RID: 2444 RVA: 0x0000BFB8 File Offset: 0x0000A1B8
	public override void Method1782(SerializationBinder serializationBinder_0)
	{
		this.jsonSerializer.Method1782(serializationBinder_0);
	}

	// Token: 0x0600098D RID: 2445 RVA: 0x0000BFC6 File Offset: 0x0000A1C6
	public override GInterface19 Method1783()
	{
		return this.jsonSerializer.Method1783();
	}

	// Token: 0x0600098E RID: 2446 RVA: 0x0000BFD3 File Offset: 0x0000A1D3
	public override void Method1784(GInterface19 ginterface19_0)
	{
		this.jsonSerializer.Method1784(ginterface19_0);
	}

	// Token: 0x0600098F RID: 2447 RVA: 0x0000BFE1 File Offset: 0x0000A1E1
	public override StreamingContext Method1785()
	{
		return this.jsonSerializer.Method1785();
	}

	// Token: 0x06000990 RID: 2448 RVA: 0x0000BFEE File Offset: 0x0000A1EE
	public override void Method1786(StreamingContext streamingContext_0)
	{
		this.jsonSerializer.Method1786(streamingContext_0);
	}

	// Token: 0x06000991 RID: 2449 RVA: 0x0000BFFC File Offset: 0x0000A1FC
	public override GEnum20 Method1787()
	{
		return this.jsonSerializer.Method1787();
	}

	// Token: 0x06000992 RID: 2450 RVA: 0x0000C009 File Offset: 0x0000A209
	public override void Method1788(GEnum20 genum20_0)
	{
		this.jsonSerializer.Method1788(genum20_0);
	}

	// Token: 0x06000993 RID: 2451 RVA: 0x0000C017 File Offset: 0x0000A217
	public override GEnum14 Method1789()
	{
		return this.jsonSerializer.Method1789();
	}

	// Token: 0x06000994 RID: 2452 RVA: 0x0000C024 File Offset: 0x0000A224
	public override void Method1790(GEnum14 genum14_0)
	{
		this.jsonSerializer.Method1790(genum14_0);
	}

	// Token: 0x06000995 RID: 2453 RVA: 0x0000C032 File Offset: 0x0000A232
	public override GEnum16 Method1791()
	{
		return this.jsonSerializer.Method1791();
	}

	// Token: 0x06000996 RID: 2454 RVA: 0x0000C03F File Offset: 0x0000A23F
	public override void Method1792(GEnum16 genum16_0)
	{
		this.jsonSerializer.Method1792(genum16_0);
	}

	// Token: 0x06000997 RID: 2455 RVA: 0x0000C04D File Offset: 0x0000A24D
	public override GEnum15 Method1793()
	{
		return this.jsonSerializer.Method1793();
	}

	// Token: 0x06000998 RID: 2456 RVA: 0x0000C05A File Offset: 0x0000A25A
	public override void Method1794(GEnum15 genum15_0)
	{
		this.jsonSerializer.Method1794(genum15_0);
	}

	// Token: 0x06000999 RID: 2457 RVA: 0x0000C068 File Offset: 0x0000A268
	public override GEnum18 Method1795()
	{
		return this.jsonSerializer.Method1795();
	}

	// Token: 0x0600099A RID: 2458 RVA: 0x0000C075 File Offset: 0x0000A275
	public override void Method1796(GEnum18 genum18_0)
	{
		this.jsonSerializer.Method1796(genum18_0);
	}

	// Token: 0x0600099B RID: 2459 RVA: 0x0000C083 File Offset: 0x0000A283
	public override GEnum19 Method1797()
	{
		return this.jsonSerializer.Method1797();
	}

	// Token: 0x0600099C RID: 2460 RVA: 0x0000C090 File Offset: 0x0000A290
	public override void Method1798(GEnum19 genum19_0)
	{
		this.jsonSerializer.Method1798(genum19_0);
	}

	// Token: 0x0600099D RID: 2461 RVA: 0x0000C09E File Offset: 0x0000A29E
	public override GEnum29 Method1799()
	{
		return this.jsonSerializer.Method1799();
	}

	// Token: 0x0600099E RID: 2462 RVA: 0x0000C0AB File Offset: 0x0000A2AB
	public override void Method1800(GEnum29 genum29_0)
	{
		this.jsonSerializer.Method1800(genum29_0);
	}

	// Token: 0x0600099F RID: 2463 RVA: 0x0000C0B9 File Offset: 0x0000A2B9
	public override string Method1801()
	{
		return this.jsonSerializer.Method1801();
	}

	// Token: 0x060009A0 RID: 2464 RVA: 0x0000C0C6 File Offset: 0x0000A2C6
	public override void Method1802(string string_0)
	{
		this.jsonSerializer.Method1802(string_0);
	}

	// Token: 0x060009A1 RID: 2465 RVA: 0x0000C0D4 File Offset: 0x0000A2D4
	public override CultureInfo Method1803()
	{
		return this.jsonSerializer.Method1803();
	}

	// Token: 0x060009A2 RID: 2466 RVA: 0x0000C0E1 File Offset: 0x0000A2E1
	public override void Method1804(CultureInfo cultureInfo_0)
	{
		this.jsonSerializer.Method1804(cultureInfo_0);
	}

	// Token: 0x060009A3 RID: 2467 RVA: 0x0000C0EF File Offset: 0x0000A2EF
	public override int? Method1805()
	{
		return this.jsonSerializer.Method1805();
	}

	// Token: 0x060009A4 RID: 2468 RVA: 0x0000C0FC File Offset: 0x0000A2FC
	public override void Method1806(int? nullable_0)
	{
		this.jsonSerializer.Method1806(nullable_0);
	}

	// Token: 0x060009A5 RID: 2469 RVA: 0x0000C10A File Offset: 0x0000A30A
	public override bool Method1807()
	{
		return this.jsonSerializer.Method1807();
	}

	// Token: 0x060009A6 RID: 2470 RVA: 0x0000C117 File Offset: 0x0000A317
	public override void Method1808(bool bool_0)
	{
		this.jsonSerializer.Method1808(bool_0);
	}

	// Token: 0x060009A7 RID: 2471 RVA: 0x0000C125 File Offset: 0x0000A325
	internal GClass104 Method1809()
	{
		if (this.jsonSerializerInternalReader2 != null)
		{
			return this.jsonSerializerInternalReader2;
		}
		return this.jsonSerializerInternalWriter2;
	}

	// Token: 0x060009A8 RID: 2472 RVA: 0x0000C13C File Offset: 0x0000A33C
	[GAttribute18(2)]
	internal override object Method1810([GAttribute17(1)] GClass86 gclass86_0, Type type_0)
	{
		if (this.jsonSerializerInternalReader2 != null)
		{
			return this.jsonSerializerInternalReader2.Method11647(gclass86_0, type_0, false);
		}
		return this.jsonSerializer.Method3841(gclass86_0, type_0);
	}

	// Token: 0x060009A9 RID: 2473 RVA: 0x0000C162 File Offset: 0x0000A362
	internal override void Method1811(GClass86 gclass86_0, object object_0)
	{
		if (this.jsonSerializerInternalReader2 != null)
		{
			this.jsonSerializerInternalReader2.Method11644(gclass86_0, object_0);
			return;
		}
		this.jsonSerializer.Method3838(gclass86_0, object_0);
	}

	// Token: 0x060009AA RID: 2474 RVA: 0x0000C187 File Offset: 0x0000A387
	[GAttribute18(2)]
	internal override void Method1812([GAttribute17(1)] GClass92 gclass92_0, object object_0, Type type_0)
	{
		if (this.jsonSerializerInternalWriter2 != null)
		{
			this.jsonSerializerInternalWriter2.Method12834(gclass92_0, object_0, type_0);
			return;
		}
		this.jsonSerializer.Method3848(gclass92_0, object_0);
	}

	// Token: 0x040004FF RID: 1279
	[GAttribute17(2)]
	private readonly GClass105 jsonSerializerInternalReader2;

	// Token: 0x04000500 RID: 1280
	[GAttribute17(2)]
	private readonly GClass106 jsonSerializerInternalWriter2;

	// Token: 0x04000501 RID: 1281
	internal readonly GClass102 jsonSerializer;
}
