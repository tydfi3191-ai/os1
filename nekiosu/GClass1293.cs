using System;

// Token: 0x020009A0 RID: 2464
public sealed class GClass1293 : GInterface52
{
	// Token: 0x170002E5 RID: 741
	// (get) Token: 0x06004501 RID: 17665 RVA: 0x00031479 File Offset: 0x0002F679
	public string Name
	{
		get
		{
			return "hinamizawa.ai";
		}
	}

	// Token: 0x170002E6 RID: 742
	// (get) Token: 0x06004502 RID: 17666 RVA: 0x00031480 File Offset: 0x0002F680
	public string[] Hosts
	{
		get
		{
			return new string[]
			{
				"mirror.hinamizawa.ai"
			};
		}
	}

	// Token: 0x06004503 RID: 17667 RVA: 0x001C0614 File Offset: 0x001BE814
	public string GetSearchUrl(int int_0, string string_1, int int_1, int int_2)
	{
		return string.Format("{0}/api/v1/aeris/search?r={1}&q={2}&m={3}&p={4}", new object[]
		{
			"https://mirror.hinamizawa.ai",
			int_0,
			Uri.EscapeDataString(string_1 ?? string.Empty),
			int_1,
			int_2
		});
	}

	// Token: 0x06004504 RID: 17668 RVA: 0x0003139C File Offset: 0x0002F59C
	public bool SupportsLookup(char char_0)
	{
		return char_0 == 's' || char_0 == 'b' || char_0 == 'c';
	}

	// Token: 0x06004505 RID: 17669 RVA: 0x00031490 File Offset: 0x0002F690
	public string GetLookupUrl(char char_0, string string_1)
	{
		return string.Format("{0}/api/v1/aeris/search-set?{1}={2}", "https://mirror.hinamizawa.ai", char_0, Uri.EscapeDataString(string_1 ?? string.Empty));
	}

	// Token: 0x06004506 RID: 17670 RVA: 0x000314B6 File Offset: 0x0002F6B6
	public string GetDownloadUrl(int int_0, bool bool_0)
	{
		return string.Format("{0}/api/v1/hinai/d/{1}{2}", "https://mirror.hinamizawa.ai", int_0, bool_0 ? "n" : string.Empty);
	}

	// Token: 0x06004507 RID: 17671 RVA: 0x000314DC File Offset: 0x0002F6DC
	public string GetThumbnailUrl(int int_0)
	{
		return string.Format("{0}/api/media/cover/set/{1}?type=list", "https://mirror.hinamizawa.ai", int_0);
	}

	// Token: 0x06004508 RID: 17672 RVA: 0x000314F3 File Offset: 0x0002F6F3
	public string GetCoverUrl(int int_0)
	{
		return string.Format("{0}/api/media/cover/set/{1}?type=card", "https://mirror.hinamizawa.ai", int_0);
	}

	// Token: 0x06004509 RID: 17673 RVA: 0x0003150A File Offset: 0x0002F70A
	public string GetPreviewUrl(int int_0)
	{
		return string.Format("{0}/v3/osu/music/preview/{1}", "https://mirror.hinamizawa.ai", int_0);
	}

	// Token: 0x0600450A RID: 17674 RVA: 0x00031521 File Offset: 0x0002F721
	public string GetBeatmapInfoUrl(int int_0)
	{
		return string.Format("{0}/api/get_beatmaps?b={1}", "https://mirror.hinamizawa.ai", int_0);
	}

	// Token: 0x0600450B RID: 17675 RVA: 0x00031538 File Offset: 0x0002F738
	public string GetBeatmapInfoByHashUrl(string string_1)
	{
		return "https://mirror.hinamizawa.ai/api/get_beatmaps?h=" + Uri.EscapeDataString(string_1 ?? string.Empty);
	}

	// Token: 0x0600450C RID: 17676 RVA: 0x00031553 File Offset: 0x0002F753
	public string GetBeatmapSetInfoUrl(int int_0)
	{
		return string.Format("{0}/api/get_beatmaps?s={1}", "https://mirror.hinamizawa.ai", int_0);
	}

	// Token: 0x0600450D RID: 17677 RVA: 0x0003156A File Offset: 0x0002F76A
	public string GetReplayUrl(string string_1, long long_0)
	{
		return string.Format("{0}/v3/osu/scores/{1}/{2}/download", "https://mirror.hinamizawa.ai", string_1, long_0);
	}

	// Token: 0x0600450E RID: 17678 RVA: 0x00031582 File Offset: 0x0002F782
	public string GetOsuFileUrl(int int_0)
	{
		return string.Format("{0}/api/osu/{1}", "https://mirror.hinamizawa.ai", int_0);
	}

	// Token: 0x0600450F RID: 17679 RVA: 0x001C0668 File Offset: 0x001BE868
	public string ToDirectSearch(string string_1)
	{
		string text = string_1 ?? string.Empty;
		int num = text.IndexOf('\n');
		int num2;
		if (!int.TryParse((num < 0) ? text.Trim() : text.Substring(0, num).Trim(), out num2))
		{
			return null;
		}
		return text;
	}

	// Token: 0x06004510 RID: 17680 RVA: 0x00031599 File Offset: 0x0002F799
	public string ToDirectSet(string string_1)
	{
		return string_1 ?? string.Empty;
	}

	// Token: 0x06004511 RID: 17681 RVA: 0x000315A5 File Offset: 0x0002F7A5
	public string ToBeatmapRows(string string_1, int int_0, string string_2)
	{
		return Class123.smethod_10(string_1, int_0, string_2);
	}

	// Token: 0x040032B7 RID: 12983
	private const string string_0 = "https://mirror.hinamizawa.ai";
}
