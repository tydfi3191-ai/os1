using System;

// Token: 0x020009A1 RID: 2465
public interface GInterface52
{
	// Token: 0x170002E7 RID: 743
	// (get) Token: 0x06004513 RID: 17683
	string Name { get; }

	// Token: 0x170002E8 RID: 744
	// (get) Token: 0x06004514 RID: 17684
	string[] Hosts { get; }

	// Token: 0x06004515 RID: 17685
	string GetSearchUrl(int int_0, string string_0, int int_1, int int_2);

	// Token: 0x06004516 RID: 17686
	string GetLookupUrl(char char_0, string string_0);

	// Token: 0x06004517 RID: 17687
	bool SupportsLookup(char char_0);

	// Token: 0x06004518 RID: 17688
	string GetDownloadUrl(int int_0, bool bool_0);

	// Token: 0x06004519 RID: 17689
	string GetThumbnailUrl(int int_0);

	// Token: 0x0600451A RID: 17690
	string GetCoverUrl(int int_0);

	// Token: 0x0600451B RID: 17691
	string GetPreviewUrl(int int_0);

	// Token: 0x0600451C RID: 17692
	string GetBeatmapInfoUrl(int int_0);

	// Token: 0x0600451D RID: 17693
	string GetBeatmapInfoByHashUrl(string string_0);

	// Token: 0x0600451E RID: 17694
	string GetBeatmapSetInfoUrl(int int_0);

	// Token: 0x0600451F RID: 17695
	string GetReplayUrl(string string_0, long long_0);

	// Token: 0x06004520 RID: 17696
	string GetOsuFileUrl(int int_0);

	// Token: 0x06004521 RID: 17697
	string ToDirectSearch(string string_0);

	// Token: 0x06004522 RID: 17698
	string ToDirectSet(string string_0);

	// Token: 0x06004523 RID: 17699
	string ToBeatmapRows(string string_0, int int_0, string string_1);
}
