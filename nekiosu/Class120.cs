using System;

// Token: 0x020008DD RID: 2269
internal sealed class Class120
{
	// Token: 0x060040D1 RID: 16593 RVA: 0x001A28FC File Offset: 0x001A0AFC
	private Class120(GClass1367[] gclass1367_2, GClass1405 gclass1405_0)
	{
		this.gclass1367_0 = gclass1367_2;
		this.gclass1367_1 = new GClass1367[gclass1367_2.Length];
		for (int i = 0; i < gclass1367_2.Length; i++)
		{
			GClass1367 gclass = gclass1367_2[i];
			GClass1367 gclass2 = new GClass1367(gclass.GetText(), gclass.method_64(), gclass.gstruct84_1, GStruct84.Zero, 0.93f, true, gclass.gstruct88_0, false);
			gclass2.method_53(gclass.method_52());
			gclass2.method_61(gclass.method_60());
			this.gclass1367_1[i] = gclass2;
			gclass1405_0.method_11(gclass2);
		}
	}

	// Token: 0x060040D2 RID: 16594 RVA: 0x001A2988 File Offset: 0x001A0B88
	internal static Class120 Create(GClass1405 gclass1405_0)
	{
		GClass565 gclass = GClass1187.gclass563_0 as GClass565;
		if (gclass == null)
		{
			return null;
		}
		return new Class120(gclass.method_34(), gclass1405_0);
	}

	// Token: 0x060040D3 RID: 16595 RVA: 0x001A29B4 File Offset: 0x001A0BB4
	internal void method_0()
	{
		for (int i = 0; i < this.gclass1367_1.Length; i++)
		{
			this.gclass1367_1[i].SetText(this.gclass1367_0[i].GetText());
			this.gclass1367_1[i].method_61(this.gclass1367_0[i].method_60());
			this.gclass1367_1[i].gstruct84_1.Y = this.gclass1367_0[i].gstruct84_1.Y;
		}
	}

	// Token: 0x04002F63 RID: 12131
	internal const float float_0 = 30f;

	// Token: 0x04002F64 RID: 12132
	private readonly GClass1367[] gclass1367_0;

	// Token: 0x04002F65 RID: 12133
	private readonly GClass1367[] gclass1367_1;
}
