using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020009A2 RID: 2466
internal static class Class123
{
	// Token: 0x06004524 RID: 17700 RVA: 0x001C06B0 File Offset: 0x001BE8B0
	public static string smethod_0(int int_0, string string_0, string string_1, string string_2, int int_1, DateTime? nullable_0, bool bool_0, bool bool_1, IEnumerable<string> ienumerable_0)
	{
		string text = (nullable_0 ?? DateTime.UtcNow).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
		return string.Join("|", new string[]
		{
			int_0.ToString() + ".osz",
			Class123.smethod_4(string_0),
			Class123.smethod_4(string_1),
			Class123.smethod_4(string_2),
			int_1.ToString(CultureInfo.InvariantCulture),
			"10.00",
			text,
			int_0.ToString(CultureInfo.InvariantCulture),
			"0",
			bool_0 ? "1" : "0",
			bool_1 ? "1" : "0",
			"0",
			"0",
			string.Join(",", ienumerable_0 ?? Enumerable.Empty<string>())
		});
	}

	// Token: 0x06004525 RID: 17701 RVA: 0x001C07B0 File Offset: 0x001BE9B0
	public static string Difficulty(string string_0, double double_0, int int_0)
	{
		return string.Concat(new string[]
		{
			Class123.smethod_4(string_0).Replace(",", " ").Replace("@", " "),
			" ★",
			double_0.ToString("0.00", CultureInfo.InvariantCulture),
			"@",
			int_0.ToString(CultureInfo.InvariantCulture)
		});
	}

	// Token: 0x06004526 RID: 17702 RVA: 0x001C0824 File Offset: 0x001BEA24
	public static string smethod_1(IList<string> ilist_0, bool bool_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(bool_0 ? Math.Max(101, ilist_0.Count) : Math.Min(100, ilist_0.Count)).Append('\n');
		foreach (string value in ilist_0.Take(100))
		{
			stringBuilder.Append(value).Append('\n');
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06004527 RID: 17703 RVA: 0x001C08B8 File Offset: 0x001BEAB8
	public static int[] smethod_2(int int_0)
	{
		switch (int_0)
		{
		case 0:
		case 7:
			return new int[]
			{
				1,
				2
			};
		case 2:
			return new int[]
			{
				0,
				-1
			};
		case 3:
			return new int[]
			{
				3
			};
		case 5:
			return new int[]
			{
				-2
			};
		case 8:
			return new int[]
			{
				4
			};
		}
		return new int[0];
	}

	// Token: 0x06004528 RID: 17704 RVA: 0x000315AF File Offset: 0x0002F7AF
	public static bool smethod_3(string string_0, out string string_1)
	{
		string_1 = ((string_0 == "Newest" || string_0 == "Top Rated" || string_0 == "Most Played") ? string_0 : null);
		return string_1 != null;
	}

	// Token: 0x06004529 RID: 17705 RVA: 0x000315E3 File Offset: 0x0002F7E3
	private static string smethod_4(string string_0)
	{
		return (string_0 ?? string.Empty).Replace('|', '/').Replace('\r', ' ').Replace('\n', ' ');
	}

	// Token: 0x0600452A RID: 17706 RVA: 0x001C0934 File Offset: 0x001BEB34
	public static GClass495 smethod_5(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return null;
		}
		GClass495 result;
		try
		{
			result = GClass495.Parse(string_0);
		}
		catch (Exception)
		{
			result = null;
		}
		return result;
	}

	// Token: 0x0600452B RID: 17707 RVA: 0x001C096C File Offset: 0x001BEB6C
	public static int Approved(GClass495 gclass495_0)
	{
		int? num = (int?)((gclass495_0 != null) ? gclass495_0["ranked"] : null);
		if (num != null)
		{
			return num.Value;
		}
		string a = (string)((gclass495_0 != null) ? gclass495_0["status"] : null);
		if (a == "graveyard")
		{
			return -2;
		}
		if (a == "wip")
		{
			return -1;
		}
		if (a == "ranked")
		{
			return 1;
		}
		if (a == "approved")
		{
			return 2;
		}
		if (a == "qualified")
		{
			return 3;
		}
		if (!(a == "loved"))
		{
			return 0;
		}
		return 4;
	}

	// Token: 0x0600452C RID: 17708 RVA: 0x001C0A14 File Offset: 0x001BEC14
	public static DateTime? Date(GClass495 gclass495_0)
	{
		if (gclass495_0 != null)
		{
			if (gclass495_0.Type != GEnum49.Null)
			{
				if (gclass495_0.Type == GEnum49.Date)
				{
					return new DateTime?(((DateTime)gclass495_0).ToUniversalTime());
				}
				if (gclass495_0.Type == GEnum49.Integer)
				{
					return new DateTime?(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds((double)((long)gclass495_0)));
				}
				DateTime value;
				if (!DateTime.TryParse((string)gclass495_0, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out value))
				{
					return null;
				}
				return new DateTime?(value);
			}
		}
		return null;
	}

	// Token: 0x0600452D RID: 17709 RVA: 0x001C0AAC File Offset: 0x001BECAC
	public static string smethod_6(GClass495 gclass495_0)
	{
		int valueOrDefault = ((int?)((gclass495_ != null) ? gclass495_["id"] : null)).GetValueOrDefault();
		if (valueOrDefault <= 0)
		{
			return null;
		}
		GClass497 gclass = gclass495_["beatmaps"] as GClass497;
		GStruct34<GClass495>? gstruct = (gclass != null) ? new GStruct34<GClass495>?(gclass.Children()) : null;
		IEnumerable<GClass495> source;
		if (gstruct == null)
		{
			source = Enumerable.Empty<GClass495>();
		}
		else
		{
			IEnumerable<GClass495> enumerable = gstruct.GetValueOrDefault();
			source = enumerable;
		}
		IEnumerable<string> ienumerable_ = from gclass495_0 in source
		orderby ((int?)gclass495_0["mode_int"]).GetValueOrDefault(), ((double?)gclass495_0["difficulty_rating"]).GetValueOrDefault()
		select Class123.Difficulty((string)gclass495_0["version"], ((double?)gclass495_0["difficulty_rating"]).GetValueOrDefault(), ((int?)gclass495_0["mode_int"]).GetValueOrDefault());
		return Class123.smethod_0(valueOrDefault, (string)gclass495_["artist"], (string)gclass495_["title"], (string)gclass495_["creator"], Class123.Approved(gclass495_), Class123.Date(gclass495_["last_updated"]), ((bool?)gclass495_["video"]).GetValueOrDefault(), ((bool?)gclass495_["storyboard"]).GetValueOrDefault(), ienumerable_);
	}

	// Token: 0x0600452E RID: 17710 RVA: 0x001C0C18 File Offset: 0x001BEE18
	public static string smethod_7(string string_0, int int_0)
	{
		GClass497 gclass = Class123.smethod_5(string_) as GClass497;
		if (gclass == null)
		{
			return null;
		}
		IEnumerable<GClass495> source = gclass;
		Func<GClass495, string> selector;
		if ((selector = Class123.<>O.<0>__V2SetLine) == null)
		{
			selector = (Class123.<>O.<0>__V2SetLine = new Func<GClass495, string>(Class123.smethod_6));
		}
		return Class123.smethod_1((from string_0 in source.Select(selector)
		where string_0 != null
		select string_0).ToList<string>(), gclass.Count >= int_0);
	}

	// Token: 0x0600452F RID: 17711 RVA: 0x001C0C94 File Offset: 0x001BEE94
	public static GClass495 smethod_8(GClass495 gclass495_0)
	{
		if (gclass495_0 is GClass499 && gclass495_0["beatmaps"] is GClass497)
		{
			return gclass495_0;
		}
		GClass499 gclass = ((gclass495_0 != null) ? gclass495_0["set"] : null) as GClass499;
		if (gclass != null && gclass["beatmaps"] is GClass497)
		{
			return gclass;
		}
		return null;
	}

	// Token: 0x06004530 RID: 17712 RVA: 0x001C0CEC File Offset: 0x001BEEEC
	public static string smethod_9(GClass495 gclass495_0, int int_0, string string_0)
	{
		GClass497 gclass = new GClass497();
		GClass497 gclass2 = ((gclass495_0 != null) ? gclass495_0["beatmaps"] : null) as GClass497;
		GStruct34<GClass495>? gstruct = (gclass2 != null) ? new GStruct34<GClass495>?(gclass2.Children()) : null;
		IEnumerable<GClass495> enumerable;
		if (gstruct == null)
		{
			enumerable = Enumerable.Empty<GClass495>();
		}
		else
		{
			IEnumerable<GClass495> enumerable2 = gstruct.GetValueOrDefault();
			enumerable = enumerable2;
		}
		foreach (GClass495 gclass3 in enumerable)
		{
			int valueOrDefault = ((int?)gclass3["id"]).GetValueOrDefault();
			string text = (string)gclass3["checksum"];
			if ((int_0 <= 0 || valueOrDefault == int_0) && (string.IsNullOrEmpty(string_0) || string.Equals(text, string_0, StringComparison.OrdinalIgnoreCase)))
			{
				int int_ = (gclass3["ranked"] != null || gclass3["status"] != null) ? Class123.Approved(gclass3) : Class123.Approved(gclass495_0);
				GClass497 gclass4 = gclass;
				GClass499 gclass5 = new GClass499();
				gclass5["beatmapset_id"] = ((int?)gclass495_0["id"]).GetValueOrDefault();
				gclass5["beatmap_id"] = valueOrDefault;
				gclass5["approved"] = int_;
				gclass5["file_md5"] = text;
				gclass5["version"] = (string)gclass3["version"];
				gclass5["mode"] = ((int?)gclass3["mode_int"]).GetValueOrDefault();
				gclass5["difficultyrating"] = ((double?)gclass3["difficulty_rating"]).GetValueOrDefault();
				gclass5["artist"] = (string)gclass495_0["artist"];
				gclass5["title"] = (string)gclass495_0["title"];
				gclass5["creator"] = (string)gclass495_0["creator"];
				gclass5["last_update"] = (string)gclass3["last_updated"];
				DateTime? dateTime;
				gclass5["approved_date"] = ((Class123.Date(gclass495_0["ranked_date"]) != null) ? dateTime.GetValueOrDefault().ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) : null);
				gclass4.Add(gclass5);
			}
		}
		return gclass.ToString((GEnum20)0, Array.Empty<GClass470>());
	}

	// Token: 0x06004531 RID: 17713 RVA: 0x001C0FC8 File Offset: 0x001BF1C8
	public static string smethod_10(string string_0, int int_0, string string_1)
	{
		GClass497 gclass = Class123.smethod_5(string_0) as GClass497;
		if (gclass == null)
		{
			return null;
		}
		if (int_0 <= 0 && string.IsNullOrEmpty(string_1))
		{
			return string_0;
		}
		return new GClass497(gclass.Where(delegate(GClass495 gclass495_0)
		{
			if (int_0 > 0)
			{
				if (((int?)gclass495_0["beatmap_id"]).GetValueOrDefault() != int_0)
				{
					return false;
				}
			}
			return string.IsNullOrEmpty(string_1) || string.Equals((string)gclass495_0["file_md5"], string_1, StringComparison.OrdinalIgnoreCase);
		})).ToString((GEnum20)0, Array.Empty<GClass470>());
	}

	// Token: 0x020009A3 RID: 2467
	[CompilerGenerated]
	private static class <>O
	{
		// Token: 0x040032B8 RID: 12984
		public static Func<GClass495, string> <0>__V2SetLine;
	}
}
