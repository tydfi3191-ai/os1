using System;

// Token: 0x020009A7 RID: 2471
public sealed class GClass1295 : GInterface52
{
	// Token: 0x170002E9 RID: 745
	// (get) Token: 0x0600453D RID: 17725 RVA: 0x00031616 File Offset: 0x0002F816
	public string Name
	{
		get
		{
			return "osu.direct";
		}
	}

	// Token: 0x170002EA RID: 746
	// (get) Token: 0x0600453E RID: 17726 RVA: 0x0003161D File Offset: 0x0002F81D
	public string[] Hosts
	{
		get
		{
			return new string[]
			{
				"osu.direct",
				"storage.osu.direct"
			};
		}
	}

	// Token: 0x0600453F RID: 17727 RVA: 0x001C1344 File Offset: 0x001BF544
	public string GetSearchUrl(int int_1, string string_1, int int_2, int int_3)
	{
		string text = null;
		string stringToEscape = string_1 ?? string.Empty;
		string a;
		if (Class123.smethod_3(string_1, out a))
		{
			stringToEscape = string.Empty;
			text = ((a == "Top Rated") ? "favourite_count:desc" : ((a == "Most Played") ? "play_count:desc" : "last_updated:desc"));
		}
		string text2 = string.Format("{0}/v2/search?q={1}&amount={2}&offset={3}", new object[]
		{
			"https://osu.direct/api",
			Uri.EscapeDataString(stringToEscape),
			100,
			int_3 * 100
		});
		if (text != null)
		{
			text2 = text2 + "&sort=" + text;
		}
		if (int_2 >= 0)
		{
			text2 = text2 + "&mode=" + int_2.ToString();
		}
		int[] array = Class123.smethod_2(int_1);
		if (array.Length != 0)
		{
			text2 = text2 + "&status=" + string.Join<int>(",", array);
		}
		return text2;
	}

	// Token: 0x06004540 RID: 17728 RVA: 0x0003139C File Offset: 0x0002F59C
	public bool SupportsLookup(char char_0)
	{
		return char_0 == 's' || char_0 == 'b' || char_0 == 'c';
	}

	// Token: 0x06004541 RID: 17729 RVA: 0x001C1424 File Offset: 0x001BF624
	public string GetLookupUrl(char char_0, string string_1)
	{
		string str = Uri.EscapeDataString(string_1 ?? string.Empty);
		if (char_0 == 'b')
		{
			return "https://osu.direct/api/v2/b/" + str + "/set";
		}
		if (char_0 != 'c')
		{
			return "https://osu.direct/api/v2/s/" + str;
		}
		return "https://osu.direct/api/v2/md5/" + str + "/set";
	}

	// Token: 0x06004542 RID: 17730 RVA: 0x00031635 File Offset: 0x0002F835
	public string GetDownloadUrl(int int_1, bool bool_0)
	{
		return string.Format("{0}/d/{1}{2}", "https://osu.direct/api", int_1, bool_0 ? "?noVideo=1" : string.Empty);
	}

	// Token: 0x06004543 RID: 17731 RVA: 0x0000798A File Offset: 0x00005B8A
	public string GetThumbnailUrl(int int_1)
	{
		return null;
	}

	// Token: 0x06004544 RID: 17732 RVA: 0x0000798A File Offset: 0x00005B8A
	public string GetCoverUrl(int int_1)
	{
		return null;
	}

	// Token: 0x06004545 RID: 17733 RVA: 0x0003165B File Offset: 0x0002F85B
	public string GetPreviewUrl(int int_1)
	{
		return string.Format("{0}/media/preview/set/{1}", "https://osu.direct/api", int_1);
	}

	// Token: 0x06004546 RID: 17734 RVA: 0x00031672 File Offset: 0x0002F872
	public string GetBeatmapInfoUrl(int int_1)
	{
		return string.Format("{0}/get_beatmaps?b={1}", "https://osu.direct/api", int_1);
	}

	// Token: 0x06004547 RID: 17735 RVA: 0x00031689 File Offset: 0x0002F889
	public string GetBeatmapInfoByHashUrl(string string_1)
	{
		return "https://osu.direct/api/get_beatmaps?h=" + Uri.EscapeDataString(string_1 ?? string.Empty);
	}

	// Token: 0x06004548 RID: 17736 RVA: 0x000316A4 File Offset: 0x0002F8A4
	public string GetBeatmapSetInfoUrl(int int_1)
	{
		return string.Format("{0}/get_beatmaps?s={1}", "https://osu.direct/api", int_1);
	}

	// Token: 0x06004549 RID: 17737 RVA: 0x0000798A File Offset: 0x00005B8A
	public string GetReplayUrl(string string_1, long long_0)
	{
		return null;
	}

	// Token: 0x0600454A RID: 17738 RVA: 0x000316BB File Offset: 0x0002F8BB
	public string GetOsuFileUrl(int int_1)
	{
		return string.Format("{0}/osu/{1}", "https://osu.direct/api", int_1);
	}

	// Token: 0x0600454B RID: 17739 RVA: 0x000316D2 File Offset: 0x0002F8D2
	public string ToDirectSearch(string string_1)
	{
		return Class123.smethod_7(string_1, 100);
	}

	// Token: 0x0600454C RID: 17740 RVA: 0x0003143F File Offset: 0x0002F63F
	public string ToDirectSet(string string_1)
	{
		return Class123.smethod_6(Class123.smethod_8(Class123.smethod_5(string_1))) ?? string.Empty;
	}

	// Token: 0x0600454D RID: 17741 RVA: 0x000315A5 File Offset: 0x0002F7A5
	public string ToBeatmapRows(string string_1, int int_1, string string_2)
	{
		return Class123.smethod_10(string_1, int_1, string_2);
	}

	// Token: 0x040032C4 RID: 12996
	private const string string_0 = "https://osu.direct/api";

	// Token: 0x040032C5 RID: 12997
	private const int int_0 = 100;
}
