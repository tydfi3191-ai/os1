using System;

// Token: 0x02000451 RID: 1105
public sealed class GClass642 : GClass640
{
	// Token: 0x06002200 RID: 8704 RVA: 0x0001B22A File Offset: 0x0001942A
	public GClass642(string string_0)
	{
		if (string_0.Length > 0)
		{
			throw new ArgumentException("Invalid trigger description: " + string_0);
		}
	}

	// Token: 0x06002201 RID: 8705 RVA: 0x0000835D File Offset: 0x0000655D
	internal override GEnum121 GetDefaultGroup()
	{
		return GEnum121.HitObjectHit;
	}

	// Token: 0x06002202 RID: 8706 RVA: 0x0001B29F File Offset: 0x0001949F
	internal override void Attach(GClass629 gclass629_0, GClass1424 gclass1424_0, GClass1360 gclass1360_0)
	{
		GClass635.smethod_8(new GDelegate86(new GClass642.GClass626
		{
			gclass642_0 = this,
			gclass629_0 = gclass629_0,
			gclass1424_0 = gclass1424_0,
			gclass1360_0 = gclass1360_0
		}.method_0));
	}

	// Token: 0x02000452 RID: 1106
	public sealed class GClass626
	{
		// Token: 0x06002203 RID: 8707 RVA: 0x0001B2D2 File Offset: 0x000194D2
		internal void method_0(GClass1056 gclass1056_0)
		{
			if (gclass1056_0.int_14 > 0)
			{
				this.gclass642_0.method_2(this.gclass629_0, this.gclass1424_0, this.gclass1360_0, false);
			}
		}

		// Token: 0x04001769 RID: 5993
		public GClass642 gclass642_0;

		// Token: 0x0400176A RID: 5994
		public GClass629 gclass629_0;

		// Token: 0x0400176B RID: 5995
		public GClass1424 gclass1424_0;

		// Token: 0x0400176C RID: 5996
		public GClass1360 gclass1360_0;
	}
}
