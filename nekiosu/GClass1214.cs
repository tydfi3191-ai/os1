using System;
using System.Collections.Generic;

// Token: 0x020008B8 RID: 2232
public sealed class GClass1214 : GClass1208
{
	// Token: 0x06003FEC RID: 16364 RVA: 0x0002DB1F File Offset: 0x0002BD1F
	public GClass1214(GEnum116 genum116_0, IEnumerable<string> ienumerable_1 = null) : this(GClass1311.smethod_0(genum116_0), ienumerable_1)
	{
		base.method_9(genum116_0.ToString());
	}

	// Token: 0x06003FED RID: 16365 RVA: 0x0019C794 File Offset: 0x0019A994
	public GClass1214(string string_0, IEnumerable<string> ienumerable_1 = null)
	{
		this.gclass1367_0 = new GClass1367(string_0.ToUpper(), 12f, new GStruct84(10f, 0f), 1f, true, GStruct88.White);
		this.gclass1367_0.method_53(true);
		this.gclass1405_0.method_11(this.gclass1367_0);
		base.method_2(new GStruct84(0f, 14f));
		this.gclass1360_1 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(5f, 0f))
		{
			float_2 = 1.6f,
			gstruct84_2 = new GStruct84(2f, 0f),
			bool_0 = true,
			bool_7 = true,
			gstruct88_0 = new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 40)
		};
		this.method_17();
		this.gclass1405_0.method_11(this.gclass1360_1);
		base.method_9(string_0);
		if (ienumerable_1 == null)
		{
			return;
		}
		foreach (string string_ in ienumerable_1)
		{
			base.method_9(string_);
		}
	}

	// Token: 0x06003FEE RID: 16366 RVA: 0x0002DB41 File Offset: 0x0002BD41
	internal override int GetSpacingBefore()
	{
		return 20;
	}

	// Token: 0x06003FEF RID: 16367 RVA: 0x0002DB45 File Offset: 0x0002BD45
	internal override void OnLayoutUpdated()
	{
		base.OnLayoutUpdated();
		this.method_17();
	}

	// Token: 0x06003FF0 RID: 16368 RVA: 0x0019C8D4 File Offset: 0x0019AAD4
	private void method_17()
	{
		float num = base.method_1().Y + 5f;
		if (this.GetChildren() != null)
		{
			foreach (GClass1208 gclass in this.GetChildren())
			{
				if (!gclass.gclass1405_0.bool_0)
				{
					num += gclass.method_1().Y + 10f;
				}
			}
		}
		this.gclass1360_1.gstruct84_2.Y = num;
	}

	// Token: 0x06003FF1 RID: 16369 RVA: 0x0002DB53 File Offset: 0x0002BD53
	internal override IEnumerable<GClass1208> GetChildren()
	{
		return base.GetChildren();
	}

	// Token: 0x06003FF2 RID: 16370 RVA: 0x0002DB5B File Offset: 0x0002BD5B
	internal override void SetChildren(IEnumerable<GClass1208> ienumerable_1)
	{
		base.SetChildren(ienumerable_1);
		this.method_17();
	}

	// Token: 0x06003FF3 RID: 16371 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool IsHeader()
	{
		return true;
	}

	// Token: 0x04002EB5 RID: 11957
	private GClass1360 gclass1360_1;

	// Token: 0x04002EB6 RID: 11958
	public GClass1367 gclass1367_0;
}
