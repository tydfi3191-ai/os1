using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x020009A8 RID: 2472
public sealed class GClass1296 : GInterface52
{
	// Token: 0x170002EB RID: 747
	// (get) Token: 0x0600454F RID: 17743 RVA: 0x000316DC File Offset: 0x0002F8DC
	public string Name
	{
		get
		{
			return "sayobot";
		}
	}

	// Token: 0x170002EC RID: 748
	// (get) Token: 0x06004550 RID: 17744 RVA: 0x000316E3 File Offset: 0x0002F8E3
	public string[] Hosts
	{
		get
		{
			return new string[]
			{
				"api.sayobot.cn",
				"dl.sayobot.cn",
				"tc1.sayobot.cn",
				"a.sayobot.cn"
			};
		}
	}

	// Token: 0x06004551 RID: 17745 RVA: 0x001C1478 File Offset: 0x001BF678
	public string GetSearchUrl(int int_2, string string_4, int int_3, int int_4)
	{
		string str = string.Concat(new string[]
		{
			int_2.ToString(),
			"|",
			int_3.ToString(),
			"|",
			string_4
		});
		int num = 0;
		Dictionary<string, int> obj = this.dictionary_0;
		lock (obj)
		{
			if (int_4 > 0 && !this.dictionary_0.TryGetValue(str + "|" + int_4.ToString(), out num))
			{
				num = int_4 * 100;
			}
			this.string_3 = str;
			this.int_1 = int_4;
		}
		string text;
		if (Class123.smethod_3(string_4, out text) && text != "Newest")
		{
			return string.Format("{0}/beatmaplist?0={1}&1={2}&2=1", "https://api.sayobot.cn", 100, num);
		}
		string stringToEscape = (text != null) ? string.Empty : (string_4 ?? string.Empty);
		string text2 = string.Format("{0}/beatmaplist?0={1}&1={2}&2=4&3={3}", new object[]
		{
			"https://api.sayobot.cn",
			100,
			num,
			Uri.EscapeDataString(stringToEscape)
		});
		if (int_3 >= 0 && int_3 < 4)
		{
			text2 = text2 + "&5=" + (1 << int_3).ToString();
		}
		int num2 = 0;
		foreach (int num3 in Class123.smethod_2(int_2))
		{
			num2 |= ((num3 == 1 || num3 == 2) ? 1 : ((num3 == 3) ? 2 : ((num3 == 4) ? 4 : ((num3 == 0 || num3 == -1) ? 8 : 16))));
		}
		if (num2 <= 0)
		{
			return text2;
		}
		return text2 + "&6=" + num2.ToString();
	}

	// Token: 0x06004552 RID: 17746 RVA: 0x0003170B File Offset: 0x0002F90B
	public bool SupportsLookup(char char_0)
	{
		return char_0 == 's' || char_0 == 'b';
	}

	// Token: 0x06004553 RID: 17747 RVA: 0x001C163C File Offset: 0x001BF83C
	public string GetLookupUrl(char char_0, string string_4)
	{
		string str = Uri.EscapeDataString(string_4 ?? string.Empty);
		if (char_0 != 'b')
		{
			return "https://api.sayobot.cn/v2/beatmapinfo?0=" + str;
		}
		return "https://api.sayobot.cn/v2/beatmapinfo?K=" + str + "&T=1";
	}

	// Token: 0x06004554 RID: 17748 RVA: 0x00031719 File Offset: 0x0002F919
	public string GetDownloadUrl(int int_2, bool bool_0)
	{
		return string.Format("https://dl.sayobot.cn/beatmaps/download/{0}/{1}", bool_0 ? "novideo" : "full", int_2);
	}

	// Token: 0x06004555 RID: 17749 RVA: 0x0003173A File Offset: 0x0002F93A
	public string GetThumbnailUrl(int int_2)
	{
		return string.Format("{0}/beatmaps/{1}/covers/cover.jpg", "https://a.sayobot.cn", int_2);
	}

	// Token: 0x06004556 RID: 17750 RVA: 0x0003173A File Offset: 0x0002F93A
	public string GetCoverUrl(int int_2)
	{
		return string.Format("{0}/beatmaps/{1}/covers/cover.jpg", "https://a.sayobot.cn", int_2);
	}

	// Token: 0x06004557 RID: 17751 RVA: 0x00031751 File Offset: 0x0002F951
	public string GetPreviewUrl(int int_2)
	{
		return string.Format("{0}/preview/{1}.mp3", "https://a.sayobot.cn", int_2);
	}

	// Token: 0x06004558 RID: 17752 RVA: 0x0000798A File Offset: 0x00005B8A
	public string GetBeatmapInfoUrl(int int_2)
	{
		return null;
	}

	// Token: 0x06004559 RID: 17753 RVA: 0x0000798A File Offset: 0x00005B8A
	public string GetBeatmapInfoByHashUrl(string string_4)
	{
		return null;
	}

	// Token: 0x0600455A RID: 17754 RVA: 0x0000798A File Offset: 0x00005B8A
	public string GetBeatmapSetInfoUrl(int int_2)
	{
		return null;
	}

	// Token: 0x0600455B RID: 17755 RVA: 0x0000798A File Offset: 0x00005B8A
	public string GetReplayUrl(string string_4, long long_0)
	{
		return null;
	}

	// Token: 0x0600455C RID: 17756 RVA: 0x0000798A File Offset: 0x00005B8A
	public string GetOsuFileUrl(int int_2)
	{
		return null;
	}

	// Token: 0x0600455D RID: 17757 RVA: 0x001C167C File Offset: 0x001BF87C
	public string ToDirectSearch(string string_4)
	{
		GClass499 gclass = Class123.smethod_5(string_4) as GClass499;
		if (gclass == null)
		{
			return null;
		}
		if (gclass["data"] == null)
		{
			return Class123.smethod_1(new List<string>(), false);
		}
		GClass497 gclass2 = (gclass["data"] as GClass497) ?? new GClass497();
		int valueOrDefault = ((int?)gclass["endid"]).GetValueOrDefault();
		bool flag = valueOrDefault > 0 && gclass2.Count >= 100;
		Dictionary<string, int> obj = this.dictionary_0;
		lock (obj)
		{
			if (flag && this.string_3 != null)
			{
				this.dictionary_0[this.string_3 + "|" + (this.int_1 + 1).ToString()] = valueOrDefault;
			}
		}
		List<string> list = new List<string>();
		foreach (GClass495 gclass3 in gclass2)
		{
			int valueOrDefault2 = ((int?)gclass3["sid"]).GetValueOrDefault();
			if (valueOrDefault2 > 0)
			{
				int modes = ((int?)gclass3["modes"]).GetValueOrDefault(1);
				IEnumerable<string> ienumerable_ = from int_0 in Enumerable.Range(0, 4)
				where (modes & 1 << int_0) != 0
				select GClass1296.string_2[int_0] + "@" + int_0.ToString();
				list.Add(Class123.smethod_0(valueOrDefault2, (string)gclass3["artist"], (string)gclass3["title"], (string)gclass3["creator"], ((int?)gclass3["approved"]).GetValueOrDefault(), Class123.Date(gclass3["lastupdate"]), false, false, ienumerable_));
			}
		}
		return Class123.smethod_1(list, flag);
	}

	// Token: 0x0600455E RID: 17758 RVA: 0x001C18C8 File Offset: 0x001BFAC8
	public string ToDirectSet(string string_4)
	{
		GClass499 gclass = Class123.smethod_5(string_4) as GClass499;
		GClass495 gclass2 = (gclass != null) ? gclass["data"] : null;
		int valueOrDefault = ((int?)((gclass2 != null) ? gclass2["sid"] : null)).GetValueOrDefault();
		if (valueOrDefault <= 0)
		{
			return string.Empty;
		}
		GClass497 gclass3 = gclass2["bid_data"] as GClass497;
		GStruct34<GClass495>? gstruct = (gclass3 != null) ? new GStruct34<GClass495>?(gclass3.Children()) : null;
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
		orderby ((int?)gclass495_0["mode"]).GetValueOrDefault(), ((double?)gclass495_0["star"]).GetValueOrDefault()
		select Class123.Difficulty((string)gclass495_0["version"], ((double?)gclass495_0["star"]).GetValueOrDefault(), ((int?)gclass495_0["mode"]).GetValueOrDefault());
		return Class123.smethod_0(valueOrDefault, (string)gclass2["artist"], (string)gclass2["title"], (string)gclass2["creator"], ((int?)gclass2["approved"]).GetValueOrDefault(), Class123.Date(gclass2["last_update"]), ((int?)gclass2["video"]).GetValueOrDefault() != 0, ((int?)gclass2["storyboard"]).GetValueOrDefault() != 0, ienumerable_);
	}

	// Token: 0x0600455F RID: 17759 RVA: 0x0000798A File Offset: 0x00005B8A
	public string ToBeatmapRows(string string_4, int int_2, string string_5)
	{
		return null;
	}

	// Token: 0x040032C6 RID: 12998
	private const string string_0 = "https://api.sayobot.cn";

	// Token: 0x040032C7 RID: 12999
	private const string string_1 = "https://a.sayobot.cn";

	// Token: 0x040032C8 RID: 13000
	private const int int_0 = 100;

	// Token: 0x040032C9 RID: 13001
	private static readonly string[] string_2 = new string[]
	{
		"osu!",
		"osu!taiko",
		"osu!catch",
		"osu!mania"
	};

	// Token: 0x040032CA RID: 13002
	private readonly Dictionary<string, int> dictionary_0 = new Dictionary<string, int>();

	// Token: 0x040032CB RID: 13003
	private string string_3;

	// Token: 0x040032CC RID: 13004
	private int int_1;
}
