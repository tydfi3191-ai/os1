using System;

// Token: 0x0200044F RID: 1103
public sealed class GClass641 : GClass640
{
	// Token: 0x060021FB RID: 8699 RVA: 0x0001B22A File Offset: 0x0001942A
	public GClass641(string string_0)
	{
		if (string_0.Length > 0)
		{
			throw new ArgumentException("Invalid trigger description: " + string_0);
		}
	}

	// Token: 0x060021FC RID: 8700 RVA: 0x0000A9FA File Offset: 0x00008BFA
	internal override GEnum121 GetDefaultGroup()
	{
		return GEnum121.Failing;
	}

	// Token: 0x060021FD RID: 8701 RVA: 0x0001B24C File Offset: 0x0001944C
	internal override void Attach(GClass629 gclass629_0, GClass1424 gclass1424_0, GClass1360 gclass1360_0)
	{
		GClass635.smethod_12(new GDelegate130(new GClass641.GClass625
		{
			gclass641_0 = this,
			gclass629_0 = gclass629_0,
			gclass1424_0 = gclass1424_0,
			gclass1360_0 = gclass1360_0
		}.method_0));
	}

	// Token: 0x02000450 RID: 1104
	public sealed class GClass625
	{
		// Token: 0x060021FE RID: 8702 RVA: 0x0001B27F File Offset: 0x0001947F
		internal void method_0()
		{
			this.gclass641_0.method_2(this.gclass629_0, this.gclass1424_0, this.gclass1360_0, true);
		}

		// Token: 0x04001765 RID: 5989
		public GClass641 gclass641_0;

		// Token: 0x04001766 RID: 5990
		public GClass629 gclass629_0;

		// Token: 0x04001767 RID: 5991
		public GClass1424 gclass1424_0;

		// Token: 0x04001768 RID: 5992
		public GClass1360 gclass1360_0;
	}
}
