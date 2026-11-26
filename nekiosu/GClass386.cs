using System;
using System.Collections.Generic;

// Token: 0x020002A9 RID: 681
public sealed class GClass386
{
	// Token: 0x060014A1 RID: 5281 RVA: 0x00073AD0 File Offset: 0x00071CD0
	internal GClass382 Method0879(GClass389 gclass389_0)
	{
		if (gclass389_0 == null)
		{
			throw new ArgumentNullException();
		}
		object obj = this.value2;
		GClass382 result;
		lock (obj)
		{
			if (this.dictionary == null)
			{
				this.dictionary = new Dictionary<GClass389, GClass382>();
			}
			GClass382 gclass;
			if (!this.dictionary.TryGetValue(gclass389_0, out gclass))
			{
				gclass = new GClass382(gclass389_0);
				this.dictionary[gclass389_0] = gclass;
			}
			result = gclass;
		}
		return result;
	}

	// Token: 0x040009B3 RID: 2483
	private object value2 = new object();

	// Token: 0x040009B4 RID: 2484
	private Dictionary<GClass389, GClass382> dictionary;
}
