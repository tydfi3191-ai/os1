using System;
using System.Collections.Generic;

// Token: 0x020004BE RID: 1214
public sealed class GClass1358 : GClass1357
{
	// Token: 0x060024CC RID: 9420 RVA: 0x000C9268 File Offset: 0x000C7468
	internal GClass1358(int int_4, int int_5, GClass934 gclass934_1, GStruct182 gstruct182_1) : base(true)
	{
		this.float_0 = 0.85f;
		this.gclass934_0 = gclass934_1;
		this.int_2 = int_4;
		this.int_3 = int_5;
		this.gstruct182_0 = gstruct182_1;
		if (gclass934_1.list_0 != null && gclass934_1.list_0.Count > 0)
		{
			float x = gclass934_1.list_0[0].X;
			float x2 = gclass934_1.list_0[gclass934_1.list_0.Count - 1].X;
			float num = gstruct182_1.Width / (x2 - x);
			List<GStruct84> list = new List<GStruct84>();
			list.AddRange(gclass934_1.list_0);
			while (list.Count > 100)
			{
				int num2 = list.Count - 1;
				while (num2 >= 0 && num2 < list.Count)
				{
					list.RemoveAt(num2);
					num2 -= 2;
				}
			}
			GStruct84[] array = list.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].X = GClass1187.gclass1433_0.method_2() * ((array[i].X - x) * num + gstruct182_1.X);
				bool flag = (double)array[i].Y > 0.5;
				array[i].Y = GClass1187.gclass1433_0.method_2() * ((1f - array[i].Y) * gstruct182_1.Height + gstruct182_1.Y);
				if (i > 0)
				{
					GClass1613 gclass = new GClass1613(array[i - 1], array[i], flag ? GStruct88.YellowGreen : GStruct88.Red);
					this.list_2.Add(gclass);
					this.double_0 += (double)gclass.method_0();
				}
			}
			return;
		}
	}

	// Token: 0x060024CD RID: 9421 RVA: 0x0001D1DF File Offset: 0x0001B3DF
	public override GEnum273 Update()
	{
		return base.Update();
	}

	// Token: 0x060024CE RID: 9422 RVA: 0x000C945C File Offset: 0x000C765C
	public override bool Draw()
	{
		if (!base.Draw())
		{
			return false;
		}
		int num = GClass1187.int_2 - this.int_2;
		GStruct84 gstruct = (GClass1405.gclass1405_0.gstruct84_1 - GClass1405.gclass1405_0.gstruct84_0) * GClass1187.gclass1433_0.method_2();
		if (this.list_2.Count > 0 && (num <= this.int_3 || gstruct != this.gstruct84_3))
		{
			this.list_3.Clear();
			double num2 = this.double_0 * (double)Math.Min((float)this.int_3, (float)num / (float)this.int_3);
			foreach (GClass1613 gclass in this.list_2)
			{
				if ((double)gclass.method_0() >= num2)
				{
					this.list_3.Add(new GClass1613(gclass.gstruct84_0 + gstruct, gclass.gstruct84_0 + GStruct84.Normalize(gclass.gstruct84_1 - gclass.gstruct84_0) * (float)num2 + gstruct, gclass.gstruct88_0));
					break;
				}
				GClass1613 gclass2 = gclass.Clone() as GClass1613;
				gclass2.gstruct84_0 += gstruct;
				gclass2.gstruct84_1 += gstruct;
				this.list_3.Add(gclass2);
				num2 -= (double)gclass.method_0();
			}
			this.gstruct84_3 = gstruct;
		}
		if (this.list_3.Count > 0)
		{
			GClass1187.gclass1383_0.method_3(this.list_3, (float)(GClass1187.bool_6 ? 1 : 2), GStruct88.Green, 0f, "StandardNoGradient", true, true, 15);
		}
		return true;
	}

	// Token: 0x040019CB RID: 6603
	private List<GClass1613> list_2 = new List<GClass1613>();

	// Token: 0x040019CC RID: 6604
	private List<GClass1612> list_3 = new List<GClass1612>();

	// Token: 0x040019CD RID: 6605
	private GClass934 gclass934_0;

	// Token: 0x040019CE RID: 6606
	private int int_2;

	// Token: 0x040019CF RID: 6607
	private int int_3;

	// Token: 0x040019D0 RID: 6608
	private double double_0;

	// Token: 0x040019D1 RID: 6609
	private GStruct84 gstruct84_3;

	// Token: 0x040019D2 RID: 6610
	internal GStruct182 gstruct182_0;
}
