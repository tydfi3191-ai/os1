using System;

// Token: 0x02000C5E RID: 3166
public sealed class GClass1608
{
	// Token: 0x060054C1 RID: 21697 RVA: 0x0003A254 File Offset: 0x00038454
	internal GClass1608()
	{
		this.bool_0 = false;
	}

	// Token: 0x060054C2 RID: 21698 RVA: 0x00213C54 File Offset: 0x00211E54
	internal GClass1608(params GStruct84[] gstruct84_0) : this()
	{
		foreach (GStruct84 gstruct84_ in gstruct84_0)
		{
			this.method_2(gstruct84_);
		}
	}

	// Token: 0x060054C3 RID: 21699 RVA: 0x0003A263 File Offset: 0x00038463
	internal void Reset()
	{
		this.bool_0 = false;
	}

	// Token: 0x060054C4 RID: 21700 RVA: 0x00213C88 File Offset: 0x00211E88
	internal float? method_0()
	{
		if (!this.bool_0)
		{
			return null;
		}
		return new float?(this.float_1 - this.float_0);
	}

	// Token: 0x060054C5 RID: 21701 RVA: 0x00213CBC File Offset: 0x00211EBC
	internal float? method_1()
	{
		if (!this.bool_0)
		{
			return null;
		}
		return new float?(this.float_3 - this.float_2);
	}

	// Token: 0x060054C6 RID: 21702 RVA: 0x00213CF0 File Offset: 0x00211EF0
	internal void method_2(GStruct84 gstruct84_0)
	{
		if (this.bool_0)
		{
			this.float_0 = Math.Min(this.float_0, gstruct84_0.X);
			this.float_1 = Math.Max(this.float_1, gstruct84_0.X);
			this.float_2 = Math.Min(this.float_2, gstruct84_0.Y);
			this.float_3 = Math.Max(this.float_3, gstruct84_0.Y);
			return;
		}
		this.float_0 = gstruct84_0.X;
		this.float_1 = gstruct84_0.X;
		this.float_2 = gstruct84_0.Y;
		this.float_3 = gstruct84_0.Y;
		this.bool_0 = true;
	}

	// Token: 0x040042FA RID: 17146
	private bool bool_0;

	// Token: 0x040042FB RID: 17147
	private float float_0;

	// Token: 0x040042FC RID: 17148
	private float float_1;

	// Token: 0x040042FD RID: 17149
	private float float_2;

	// Token: 0x040042FE RID: 17150
	private float float_3;
}
