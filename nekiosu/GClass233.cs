using System;
using System.Collections.Generic;

// Token: 0x0200012A RID: 298
[GAttribute18(1)]
[GAttribute17(0)]
public sealed class GClass233 : GClass232
{
	// Token: 0x06000A9D RID: 2717 RVA: 0x0000CF7E File Offset: 0x0000B17E
	public GClass233(GEnum45 genum45_0) : base(genum45_0)
	{
		this.SetList2844_3598(new List<GClass232>());
	}

	// Token: 0x06000A9E RID: 2718 RVA: 0x0000CF92 File Offset: 0x0000B192
	public List<GClass232> GetList2844_3597()
	{
		return this.list2;
	}

	// Token: 0x06000A9F RID: 2719 RVA: 0x0000CF9A File Offset: 0x0000B19A
	public void SetList2844_3598(List<GClass232> list_0)
	{
		this.list2 = list_0;
	}

	// Token: 0x06000AA0 RID: 2720 RVA: 0x0005AD50 File Offset: 0x00058F50
	public override bool Method12763(GClass495 gclass495_0, GClass495 gclass495_1, [GAttribute17(2)] GClass166 gclass166_0)
	{
		GEnum45 recoveredType = this._recoveredType19089989;
		if (recoveredType == (GEnum45)8)
		{
			using (List<GClass232>.Enumerator enumerator = this.GetList2844_3597().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!enumerator.Current.Method12763(gclass495_0, gclass495_1, gclass166_0))
					{
						return false;
					}
				}
			}
			return true;
		}
		if (recoveredType != (GEnum45)9)
		{
			throw new ArgumentOutOfRangeException();
		}
		using (List<GClass232>.Enumerator enumerator = this.GetList2844_3597().GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Method12763(gclass495_0, gclass495_1, gclass166_0))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0400053E RID: 1342
	private List<GClass232> list2;
}
