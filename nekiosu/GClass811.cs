using System;
using System.Collections.Generic;

// Token: 0x020005C7 RID: 1479
public sealed class GClass811 : GClass808
{
	// Token: 0x06002DBD RID: 11709 RVA: 0x000214E0 File Offset: 0x0001F6E0
	public GClass811(GClass572 gclass572_1) : base(gclass572_1)
	{
	}

	// Token: 0x06002DBE RID: 11710 RVA: 0x0011E3A0 File Offset: 0x0011C5A0
	internal override void Update()
	{
		GClass811.GClass825 gclass = new GClass811.GClass825();
		base.Update();
		gclass.list_0 = new List<GClass1067>();
		gclass.list_1 = new List<GClass1057>();
		this.gclass572_0.gclass1405_4.list_2.ForEach(new Action<GClass1357>(gclass.method_0));
		foreach (GClass1067 gclass2 in gclass.list_0)
		{
			if (!gclass2.HasWhistle() && !gclass2.HasClap())
			{
				gclass2.SetComboColour(new GStruct88(235, 69, 44));
			}
			else
			{
				gclass2.SetComboColour(new GStruct88(67, 142, 172));
			}
		}
		foreach (GClass1057 gclass3 in gclass.list_1)
		{
			gclass3.SetComboColour(new GStruct88(252, 184, 6));
		}
	}

	// Token: 0x06002DBF RID: 11711 RVA: 0x00022933 File Offset: 0x00020B33
	protected override float MeasureDistance(GStruct84 gstruct84_6, GStruct84 gstruct84_7)
	{
		return 0f;
	}

	// Token: 0x020005C8 RID: 1480
	public sealed class GClass825
	{
		// Token: 0x06002DC0 RID: 11712 RVA: 0x0011E4C0 File Offset: 0x0011C6C0
		internal void method_0(GClass1357 gclass1357_0)
		{
			GClass1067 gclass = gclass1357_0.object_0 as GClass1067;
			if (gclass != null)
			{
				this.list_0.Add(gclass);
				return;
			}
			GClass1057 gclass2 = gclass1357_0.object_0 as GClass1057;
			if (gclass2 != null)
			{
				this.list_1.Add(gclass2);
			}
		}

		// Token: 0x04002194 RID: 8596
		public List<GClass1067> list_0;

		// Token: 0x04002195 RID: 8597
		public List<GClass1057> list_1;
	}
}
