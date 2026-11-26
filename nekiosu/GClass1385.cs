using System;
using System.Collections.Generic;

// Token: 0x02000AA1 RID: 2721
public sealed class GClass1385
{
	// Token: 0x06004B80 RID: 19328 RVA: 0x00034AA4 File Offset: 0x00032CA4
	internal GClass1385()
	{
	}

	// Token: 0x06004B81 RID: 19329 RVA: 0x00034AB7 File Offset: 0x00032CB7
	internal GClass1388 method_0(GClass1388 gclass1388_0)
	{
		this.list_0.Add(gclass1388_0);
		return gclass1388_0;
	}

	// Token: 0x06004B82 RID: 19330 RVA: 0x001E7F7C File Offset: 0x001E617C
	internal GClass1388 method_1(GClass1360 gclass1360_0, GStruct84? nullable_0, bool bool_0)
	{
		GClass1388 gclass = new GClass1388(gclass1360_0, (nullable_0 != null) ? nullable_0.Value : GStruct84.Zero);
		this.method_0(gclass);
		return gclass;
	}

	// Token: 0x06004B83 RID: 19331 RVA: 0x001E7FB0 File Offset: 0x001E61B0
	internal void method_2()
	{
		for (int i = this.list_0.Count - 1; i >= 0; i--)
		{
			GClass1388 gclass = this.list_0[i];
			GClass1360 gclass1360_ = gclass.gclass1360_0;
			bool flag = (gclass1360_.list_0.Count == 0 || gclass1360_.list_0[gclass1360_.list_0.Count - 1].int_1 < GClass1405.smethod_0(gclass1360_)) && (!gclass1360_.bool_3 || gclass1360_.gstruct84_1.Y > 550f);
			bool flag2 = gclass1360_.list_0.Count > 0 && gclass1360_.list_0[0].int_0 > GClass1405.smethod_0(gclass1360_);
			bool flag3 = gclass1360_.genum263_0 == (GEnum263)1 && GClass1519.smethod_9();
			if (flag || flag2 || flag3)
			{
				if (flag)
				{
					this.list_0.RemoveAt(i);
				}
			}
			else
			{
				GClass1388 gclass2 = gclass;
				gclass2.gstruct84_0.Y = gclass2.gstruct84_0.Y + 8f * (float)GClass1187.double_0 * (1f + gclass.float_0 / 100f);
				gclass1360_.gstruct84_1 += gclass.gstruct84_0 * (float)(GClass1187.double_8 / 1000.0);
				if (gclass.bool_0 && gclass1360_.genum196_0 == (GEnum196)6 && ((gclass1360_.gstruct84_1.X < 0f && gclass.gstruct84_0.X < 0f) || (gclass1360_.gstruct84_1.X > (float)GClass1187.gclass1433_0.method_0() && gclass.gstruct84_0.X > 0f)))
				{
					gclass.gstruct84_0.X = 0f - gclass.gstruct84_0.X;
				}
			}
		}
	}

	// Token: 0x04003848 RID: 14408
	private List<GClass1388> list_0 = new List<GClass1388>();
}
