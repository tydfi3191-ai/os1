using System;
using System.Linq;

// Token: 0x0200099E RID: 2462
public sealed class GClass1292 : GInterface52
{
	// Token: 0x170002E3 RID: 739
	// (get) Token: 0x060044EC RID: 17644 RVA: 0x00031385 File Offset: 0x0002F585
	public string Name
	{
		get
		{
			return "catboy.best";
		}
	}

	// Token: 0x170002E4 RID: 740
	// (get) Token: 0x060044ED RID: 17645 RVA: 0x0003138C File Offset: 0x0002F58C
	public string[] Hosts
	{
		get
		{
			return new string[]
			{
				"catboy.best"
			};
		}
	}

	// Token: 0x060044EE RID: 17646 RVA: 0x001C04F0 File Offset: 0x001BE6F0
	public string GetSearchUrl(int int_1, string string_1, int int_2, int int_3)
	{
		string text;
		string stringToEscape = Class123.smethod_3(string_1, out text) ? string.Empty : (string_1 ?? string.Empty);
		string str = string.Format("{0}/api/v2/search?query={1}&limit={2}&offset={3}", new object[]
		{
			"https://catboy.best",
			Uri.EscapeDataString(stringToEscape),
			101,
			int_3 * 100
		});
		if (int_2 >= 0)
		{
			str = str + "&mode=" + int_2.ToString();
		}
		return str + string.Concat(from int_0 in Class123.smethod_2(int_1)
		select "&status=" + int_0.ToString());
	}

	// Token: 0x060044EF RID: 17647 RVA: 0x0003139C File Offset: 0x0002F59C
	public bool SupportsLookup(char char_0)
	{
		return char_0 == 's' || char_0 == 'b' || char_0 == 'c';
	}

	// Token: 0x060044F0 RID: 17648 RVA: 0x001C05A0 File Offset: 0x001BE7A0
	public string GetLookupUrl(char char_0, string string_1)
	{
		string str = Uri.EscapeDataString(string_1 ?? string.Empty);
		if (char_0 == 'b')
		{
			return "https://catboy.best/api/v2/b/" + str;
		}
		if (char_0 != 'c')
		{
			return "https://catboy.best/api/v2/s/" + str;
		}
		return "https://catboy.best/api/v2/md5/" + str;
	}

	// Token: 0x060044F1 RID: 17649 RVA: 0x000313AF File Offset: 0x0002F5AF
	public string GetDownloadUrl(int int_1, bool bool_0)
	{
		return string.Format("{0}/d/{1}{2}", "https://catboy.best", int_1, bool_0 ? "n" : string.Empty);
	}

	// Token: 0x060044F2 RID: 17650 RVA: 0x0000798A File Offset: 0x00005B8A
	public string GetThumbnailUrl(int int_1)
	{
		return null;
	}

	// Token: 0x060044F3 RID: 17651 RVA: 0x0000798A File Offset: 0x00005B8A
	public string GetCoverUrl(int int_1)
	{
		return null;
	}

	// Token: 0x060044F4 RID: 17652 RVA: 0x0000798A File Offset: 0x00005B8A
	public string GetPreviewUrl(int int_1)
	{
		return null;
	}

	// Token: 0x060044F5 RID: 17653 RVA: 0x000313D5 File Offset: 0x0002F5D5
	public string GetBeatmapInfoUrl(int int_1)
	{
		return string.Format("{0}/api/v2/b/{1}", "https://catboy.best", int_1);
	}

	// Token: 0x060044F6 RID: 17654 RVA: 0x000313EC File Offset: 0x0002F5EC
	public string GetBeatmapInfoByHashUrl(string string_1)
	{
		return "https://catboy.best/api/v2/md5/" + Uri.EscapeDataString(string_1 ?? string.Empty);
	}

	// Token: 0x060044F7 RID: 17655 RVA: 0x00031407 File Offset: 0x0002F607
	public string GetBeatmapSetInfoUrl(int int_1)
	{
		return string.Format("{0}/api/v2/s/{1}", "https://catboy.best", int_1);
	}

	// Token: 0x060044F8 RID: 17656 RVA: 0x0000798A File Offset: 0x00005B8A
	public string GetReplayUrl(string string_1, long long_0)
	{
		return null;
	}

	// Token: 0x060044F9 RID: 17657 RVA: 0x0003141E File Offset: 0x0002F61E
	public string GetOsuFileUrl(int int_1)
	{
		return string.Format("{0}/osu/{1}", "https://catboy.best", int_1);
	}

	// Token: 0x060044FA RID: 17658 RVA: 0x00031435 File Offset: 0x0002F635
	public string ToDirectSearch(string string_1)
	{
		return Class123.smethod_7(string_1, 101);
	}

	// Token: 0x060044FB RID: 17659 RVA: 0x0003143F File Offset: 0x0002F63F
	public string ToDirectSet(string string_1)
	{
		return Class123.smethod_6(Class123.smethod_8(Class123.smethod_5(string_1))) ?? string.Empty;
	}

	// Token: 0x060044FC RID: 17660 RVA: 0x001C05EC File Offset: 0x001BE7EC
	public string ToBeatmapRows(string string_1, int int_1, string string_2)
	{
		GClass495 gclass = Class123.smethod_5(string_1);
		if (gclass != null)
		{
			return Class123.smethod_9(Class123.smethod_8(gclass), int_1, string_2);
		}
		return null;
	}

	// Token: 0x040032B3 RID: 12979
	private const string string_0 = "https://catboy.best";

	// Token: 0x040032B4 RID: 12980
	private const int int_0 = 101;
}
