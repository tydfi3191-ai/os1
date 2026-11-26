using System;
using System.Threading;

// Token: 0x02000AAF RID: 2735
public class GClass1366 : GClass1360
{
	// Token: 0x06004BE2 RID: 19426 RVA: 0x000350C0 File Offset: 0x000332C0
	internal GClass1366(GClass1380 gclass1380_1, GEnum196 genum196_1, GEnum275 genum275_1, GEnum263 genum263_1, GStruct84 gstruct84_9) : base(gclass1380_1, genum196_1, genum275_1, genum263_1, gstruct84_9)
	{
	}

	// Token: 0x06004BE3 RID: 19427 RVA: 0x000350CF File Offset: 0x000332CF
	internal GClass1366(GClass1380 gclass1380_1, GEnum275 genum275_1, GStruct84 gstruct84_9, float float_9, bool bool_17, GStruct88 gstruct88_2) : base(gclass1380_1, genum275_1, gstruct84_9, float_9, bool_17, gstruct88_2)
	{
	}

	// Token: 0x06004BE4 RID: 19428 RVA: 0x000350E0 File Offset: 0x000332E0
	internal GClass1366(GClass1380 gclass1380_1, GStruct84 gstruct84_9, float float_9, bool bool_17, GStruct88 gstruct88_2) : base(gclass1380_1, gstruct84_9, float_9, bool_17, gstruct88_2)
	{
	}

	// Token: 0x06004BE5 RID: 19429 RVA: 0x001E9474 File Offset: 0x001E7674
	internal GClass1366(GClass1380 gclass1380_1, GEnum196 genum196_1, GEnum275 genum275_1, GEnum263 genum263_1, GStruct84 gstruct84_9, float float_9, bool bool_17, GStruct88 gstruct88_2) : base(gclass1380_1, genum196_1, genum275_1, genum263_1, gstruct84_9, float_9, bool_17, gstruct88_2, null)
	{
	}

	// Token: 0x06004BE6 RID: 19430 RVA: 0x001E9498 File Offset: 0x001E7698
	internal GClass1366(GClass1380 gclass1380_1, GEnum196 genum196_1, GEnum275 genum275_1, GEnum263 genum263_1, GStruct84 gstruct84_9, float float_9, bool bool_17, GStruct88 gstruct88_2, object object_1) : base(gclass1380_1, genum196_1, genum275_1, genum263_1, gstruct84_9, float_9, bool_17, gstruct88_2, object_1)
	{
	}

	// Token: 0x06004BE7 RID: 19431 RVA: 0x001E94BC File Offset: 0x001E76BC
	internal void method_48(GDelegate130 gdelegate130_2)
	{
		GDelegate130 gdelegate = this.gdelegate130_1;
		GDelegate130 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate130 value = (GDelegate130)Delegate.Combine(gdelegate2, gdelegate130_2);
			gdelegate = Interlocked.CompareExchange<GDelegate130>(ref this.gdelegate130_1, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06004BE8 RID: 19432 RVA: 0x000350EF File Offset: 0x000332EF
	internal bool method_49()
	{
		return this.gclass1380_0 != null && GClass1187.int_2 - this.gclass1380_0.int_0 > 5000 && this.method_50();
	}

	// Token: 0x06004BE9 RID: 19433 RVA: 0x00035119 File Offset: 0x00033319
	internal bool method_50()
	{
		if (this.gclass1380_0 == null)
		{
			return false;
		}
		this.gclass1380_0.Dispose();
		this.gclass1380_0 = null;
		this.genum203_0 = (GEnum203)0;
		if (this.gdelegate130_1 != null)
		{
			this.gdelegate130_1();
		}
		return true;
	}

	// Token: 0x0400387E RID: 14462
	private GDelegate130 gdelegate130_1;

	// Token: 0x0400387F RID: 14463
	internal GEnum203 genum203_0;
}
