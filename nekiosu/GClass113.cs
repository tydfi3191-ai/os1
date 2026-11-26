using System;
using System.Collections.Generic;
using System.Globalization;

// Token: 0x02000116 RID: 278
[GAttribute18(2)]
[GAttribute17(0)]
public abstract class GClass113
{
	// Token: 0x06000A14 RID: 2580
	[GAttribute18(1)]
	public abstract IEnumerable<GClass495> Method12761(GClass495 gclass495_0, IEnumerable<GClass495> ienumerable_0, [GAttribute17(2)] GClass166 gclass166_0);

	// Token: 0x06000A15 RID: 2581 RVA: 0x00058910 File Offset: 0x00056B10
	protected static GClass495 Method1841([GAttribute17(1)] GClass495 gclass495_0, GClass166 gclass166_0, int int_0)
	{
		GClass497 gclass = gclass495_0 as GClass497;
		if (gclass != null)
		{
			if (gclass.Count > int_0)
			{
				return gclass[int_0];
			}
			if (gclass166_0 != null && gclass166_0.GetFlag5433_6846())
			{
				throw new GException0("Index {0} outside the bounds of JArray.".Method6825(CultureInfo.InvariantCulture, int_0));
			}
			return null;
		}
		else
		{
			GClass498 gclass2 = gclass495_0 as GClass498;
			if (gclass2 != null)
			{
				if (gclass2.Count > int_0)
				{
					return gclass2[int_0];
				}
				if (gclass166_0 != null && gclass166_0.GetFlag5433_6846())
				{
					throw new GException0("Index {0} outside the bounds of JConstructor.".Method6825(CultureInfo.InvariantCulture, int_0));
				}
				return null;
			}
			else
			{
				if (gclass166_0 != null && gclass166_0.GetFlag5433_6846())
				{
					throw new GException0("Index {0} not valid on {1}.".Method6825(CultureInfo.InvariantCulture, int_0, gclass495_0.GetType().Name));
				}
				return null;
			}
		}
	}

	// Token: 0x06000A16 RID: 2582 RVA: 0x000589DC File Offset: 0x00056BDC
	protected static GClass495 Method1842([GAttribute17(1)] GClass495 gclass495_0, GClass495 gclass495_1, GClass495 gclass495_2)
	{
		if (gclass495_1 == null || !gclass495_1.HasValues)
		{
			while (gclass495_2 != null && gclass495_2 != gclass495_0)
			{
				if (gclass495_2 != gclass495_2.Parent.Last)
				{
					break;
				}
				gclass495_2 = gclass495_2.Parent;
			}
			if (gclass495_2 != null)
			{
				if (gclass495_2 != gclass495_0)
				{
					return gclass495_2.Next;
				}
			}
			return null;
		}
		gclass495_2 = gclass495_1.First;
		return gclass495_2;
	}
}
