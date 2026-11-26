using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;

// Token: 0x0200098C RID: 2444
public static class GClass1290
{
	// Token: 0x060044A0 RID: 17568 RVA: 0x001BEB88 File Offset: 0x001BCD88
	static GClass1290()
	{
		foreach (GInterface52 ginterface in GClass1290.list_0)
		{
			string[] hosts = ginterface.Hosts;
			for (int i = 0; i < hosts.Length; i++)
			{
				GClass517.smethod_0(hosts[i]);
			}
		}
	}

	// Token: 0x170002DD RID: 733
	// (get) Token: 0x060044A1 RID: 17569 RVA: 0x00031153 File Offset: 0x0002F353
	public static IReadOnlyList<GInterface52> All
	{
		get
		{
			return GClass1290.list_0;
		}
	}

	// Token: 0x170002DE RID: 734
	// (get) Token: 0x060044A2 RID: 17570 RVA: 0x0003115A File Offset: 0x0002F35A
	public static string DefaultName
	{
		get
		{
			return GClass1290.list_0[0].Name;
		}
	}

	// Token: 0x170002DF RID: 735
	// (get) Token: 0x060044A3 RID: 17571 RVA: 0x001BEC28 File Offset: 0x001BCE28
	public static GInterface52 Current
	{
		get
		{
			GClass1290.<>c__DisplayClass7_0 CS$<>8__locals1 = new GClass1290.<>c__DisplayClass7_0();
			GClass1290.<>c__DisplayClass7_0 CS$<>8__locals2 = CS$<>8__locals1;
			GClass1494<string> gclass1494_ = GClass1486.gclass1494_2;
			CS$<>8__locals2.name = ((gclass1494_ != null) ? gclass1494_.GetValue() : null);
			return GClass1290.list_0.FirstOrDefault((GInterface52 ginterface52_0) => ginterface52_0.Name == CS$<>8__locals1.name) ?? GClass1290.list_0[0];
		}
	}

	// Token: 0x060044A4 RID: 17572 RVA: 0x0003116C File Offset: 0x0002F36C
	public static IEnumerable<GInterface52> smethod_0()
	{
		return new GClass1290.<InPreferenceOrder>d__8(-2);
	}

	// Token: 0x060044A5 RID: 17573 RVA: 0x001BEC78 File Offset: 0x001BCE78
	public static string smethod_1(GInterface52 ginterface52_0, Func<GInterface52, string> func_0)
	{
		string result;
		if (ginterface52_0 != null)
		{
			if ((result = func_0(ginterface52_0)) != null)
			{
				return result;
			}
		}
		result = GClass1290.smethod_0().Select(func_0).FirstOrDefault((string string_0) => string_0 != null);
		return result;
	}

	// Token: 0x060044A6 RID: 17574 RVA: 0x001BECC8 File Offset: 0x001BCEC8
	public static bool smethod_2(Exception exception_0)
	{
		WebException ex = exception_0 as WebException;
		if (ex == null)
		{
			return false;
		}
		bool result;
		try
		{
			HttpWebResponse httpWebResponse = ex.Response as HttpWebResponse;
			result = (httpWebResponse != null && httpWebResponse.StatusCode == HttpStatusCode.NotFound);
		}
		catch (ObjectDisposedException)
		{
			result = ex.Message.Contains("(404)");
		}
		return result;
	}

	// Token: 0x060044A7 RID: 17575 RVA: 0x001BED28 File Offset: 0x001BCF28
	public static bool smethod_3(char char_0)
	{
		return !GClass516.FullyOffline && GClass1290.list_0.Any((GInterface52 ginterface52_0) => ginterface52_0.SupportsLookup(char_0));
	}

	// Token: 0x060044A8 RID: 17576 RVA: 0x001BED64 File Offset: 0x001BCF64
	public static GInterface52 Next(GInterface52 ginterface52_0, Func<GInterface52, bool> func_0 = null)
	{
		GInterface52 ginterface = GClass1290.smethod_0().SkipWhile((GInterface52 ginterface52_0) => ginterface52_0 != ginterface52_).Skip(1).FirstOrDefault((GInterface52 ginterface52_0) => func_0 == null || func_0(ginterface52_0));
		if (ginterface != null)
		{
			string str = "Beatmap mirror ";
			GInterface52 failed = ginterface52_;
			GClass1479.smethod_4(str + ((failed != null) ? failed.Name : null) + " failed, trying " + ginterface.Name, GEnum206.Runtime, (GEnum245)2);
		}
		return ginterface;
	}

	// Token: 0x0400327C RID: 12924
	private static readonly List<GInterface52> list_0 = new List<GInterface52>
	{
		new GClass1293(),
		new GClass1292(),
		new GClass1295(),
		new GClass1296()
	};
}
