using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

// Token: 0x020001BF RID: 447
public sealed class GClass229
{
	// Token: 0x06000E45 RID: 3653 RVA: 0x00060348 File Offset: 0x0005E548
	public GClass229(GClass154 gclass154_0)
	{
		this.readOnlyCollection = new ReadOnlyCollection<GClass154>(new GClass154[]
		{
			gclass154_0
		});
		this.dictionary = new Dictionary<string, GClass229>();
		this.dictionary2 = new Dictionary<string, GClass229>();
		this.list = new List<GClass229>();
		this.text2 = GClass229.Method12370(this.GetReadOnlyCollection9657_12361());
	}

	// Token: 0x06000E46 RID: 3654 RVA: 0x000603A4 File Offset: 0x0005E5A4
	private GClass229(GClass229 gclass229_0, GClass154 gclass154_0)
	{
		this.readOnlyCollection = new ReadOnlyCollection<GClass154>(gclass229_0.GetReadOnlyCollection9657_12361().Union(new GClass154[]
		{
			gclass154_0
		}).ToList<GClass154>());
		this.dictionary = new Dictionary<string, GClass229>(gclass229_0.GetDictionary9658_12362());
		this.dictionary2 = new Dictionary<string, GClass229>(gclass229_0.GetDictionary9659_12363());
		this.list = new List<GClass229>(gclass229_0.GetList9660_12364());
		this.SetRecoveredType22679661_12366(gclass229_0.GetRecoveredType22679661_12365());
		this.SetRecoveredType22679662_12368(gclass229_0.GetRecoveredType22679662_12367());
		this.text2 = GClass229.Method12370(this.GetReadOnlyCollection9657_12361());
	}

	// Token: 0x06000E47 RID: 3655 RVA: 0x0000F707 File Offset: 0x0000D907
	public string GetText9656_12360()
	{
		return this.text2;
	}

	// Token: 0x06000E48 RID: 3656 RVA: 0x0000F70F File Offset: 0x0000D90F
	public ReadOnlyCollection<GClass154> GetReadOnlyCollection9657_12361()
	{
		return this.readOnlyCollection;
	}

	// Token: 0x06000E49 RID: 3657 RVA: 0x0000F717 File Offset: 0x0000D917
	public Dictionary<string, GClass229> GetDictionary9658_12362()
	{
		return this.dictionary;
	}

	// Token: 0x06000E4A RID: 3658 RVA: 0x0000F71F File Offset: 0x0000D91F
	public Dictionary<string, GClass229> GetDictionary9659_12363()
	{
		return this.dictionary2;
	}

	// Token: 0x06000E4B RID: 3659 RVA: 0x0000F727 File Offset: 0x0000D927
	public List<GClass229> GetList9660_12364()
	{
		return this.list;
	}

	// Token: 0x06000E4C RID: 3660 RVA: 0x0000F72F File Offset: 0x0000D92F
	public GClass229 GetRecoveredType22679661_12365()
	{
		return this._recoveredType22679661;
	}

	// Token: 0x06000E4D RID: 3661 RVA: 0x0000F737 File Offset: 0x0000D937
	public void SetRecoveredType22679661_12366(GClass229 gclass229_0)
	{
		this._recoveredType22679661 = gclass229_0;
	}

	// Token: 0x06000E4E RID: 3662 RVA: 0x0000F740 File Offset: 0x0000D940
	public GClass229 GetRecoveredType22679662_12367()
	{
		return this._recoveredType22679662;
	}

	// Token: 0x06000E4F RID: 3663 RVA: 0x0000F748 File Offset: 0x0000D948
	public void SetRecoveredType22679662_12368(GClass229 gclass229_0)
	{
		this._recoveredType22679662 = gclass229_0;
	}

	// Token: 0x06000E50 RID: 3664 RVA: 0x0000F751 File Offset: 0x0000D951
	public GClass229 Method12369(GClass154 gclass154_0)
	{
		return new GClass229(this, gclass154_0);
	}

	// Token: 0x06000E51 RID: 3665 RVA: 0x0000F75A File Offset: 0x0000D95A
	public static string Method12370(IEnumerable<GClass154> ienumerable_0)
	{
		return string.Join("-", ienumerable_0.Select(new Func<GClass154, string>(GClass229.GClass230.instance.Method12358)).OrderBy(new Func<string, string>(GClass229.GClass230.instance.Method12359), StringComparer.Ordinal));
	}

	// Token: 0x040006F9 RID: 1785
	private readonly string text2;

	// Token: 0x040006FA RID: 1786
	private readonly ReadOnlyCollection<GClass154> readOnlyCollection;

	// Token: 0x040006FB RID: 1787
	private readonly Dictionary<string, GClass229> dictionary;

	// Token: 0x040006FC RID: 1788
	private readonly Dictionary<string, GClass229> dictionary2;

	// Token: 0x040006FD RID: 1789
	private readonly List<GClass229> list;

	// Token: 0x040006FE RID: 1790
	private GClass229 _recoveredType22679661;

	// Token: 0x040006FF RID: 1791
	private GClass229 _recoveredType22679662;

	// Token: 0x020001C0 RID: 448
	[Serializable]
	public sealed class GClass230
	{
		// Token: 0x06000E52 RID: 3666 RVA: 0x0000F796 File Offset: 0x0000D996
		internal string Method12358(GClass154 gclass154_0)
		{
			return gclass154_0.GetText5125_6438();
		}

		// Token: 0x06000E53 RID: 3667 RVA: 0x0000BCE6 File Offset: 0x00009EE6
		internal string Method12359(string string_0)
		{
			return string_0;
		}

		// Token: 0x04000700 RID: 1792
		public static readonly GClass229.GClass230 instance = new GClass229.GClass230();

		// Token: 0x04000701 RID: 1793
		public static Func<GClass154, string> func;

		// Token: 0x04000702 RID: 1794
		public static Func<string, string> func2;
	}
}
