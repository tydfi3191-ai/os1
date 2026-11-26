using System;

// Token: 0x02000456 RID: 1110
public sealed class GClass644 : GClass640
{
	// Token: 0x0600220F RID: 8719 RVA: 0x0001B22A File Offset: 0x0001942A
	public GClass644(string string_0)
	{
		if (string_0.Length > 0)
		{
			throw new ArgumentException("Invalid trigger description: " + string_0);
		}
	}

	// Token: 0x06002210 RID: 8720 RVA: 0x0000A863 File Offset: 0x00008A63
	internal override GEnum121 GetDefaultGroup()
	{
		return GEnum121.Passing;
	}

	// Token: 0x06002211 RID: 8721 RVA: 0x0001B32E File Offset: 0x0001952E
	internal override void Attach(GClass629 gclass629_0, GClass1424 gclass1424_0, GClass1360 gclass1360_0)
	{
		GClass635.smethod_10(new GDelegate130(new GClass644.GClass628
		{
			gclass644_0 = this,
			gclass629_0 = gclass629_0,
			gclass1424_0 = gclass1424_0,
			gclass1360_0 = gclass1360_0
		}.method_0));
	}

	// Token: 0x02000457 RID: 1111
	public sealed class GClass628
	{
		// Token: 0x06002212 RID: 8722 RVA: 0x0001B361 File Offset: 0x00019561
		internal void method_0()
		{
			this.gclass644_0.method_2(this.gclass629_0, this.gclass1424_0, this.gclass1360_0, true);
		}

		// Token: 0x04001778 RID: 6008
		public GClass644 gclass644_0;

		// Token: 0x04001779 RID: 6009
		public GClass629 gclass629_0;

		// Token: 0x0400177A RID: 6010
		public GClass1424 gclass1424_0;

		// Token: 0x0400177B RID: 6011
		public GClass1360 gclass1360_0;
	}
}
