using System;

// Token: 0x0200082E RID: 2094
public sealed class GClass1115
{
	// Token: 0x06003CBA RID: 15546 RVA: 0x00193E40 File Offset: 0x00192040
	public GClass1115(int int_5, float float_4, int int_6 = 100)
	{
		this.int_0 = int_5;
		this.float_3 = Math.Max(1f, Math.Min(10f, (float)Math.Round((double)float_4, 1)));
		this.int_4 = Math.Max(1, Math.Min(100, int_6));
	}

	// Token: 0x170002B2 RID: 690
	// (get) Token: 0x06003CBB RID: 15547 RVA: 0x0002B785 File Offset: 0x00029985
	public bool HasDefaultSharpness
	{
		get
		{
			return Math.Abs(this.float_3 - 7f) < 0.05f;
		}
	}

	// Token: 0x170002B3 RID: 691
	// (get) Token: 0x06003CBC RID: 15548 RVA: 0x0002B79F File Offset: 0x0002999F
	public bool HasDefaultStrength
	{
		get
		{
			return this.int_4 == 100;
		}
	}

	// Token: 0x04002CD8 RID: 11480
	public const float float_0 = 7f;

	// Token: 0x04002CD9 RID: 11481
	public const float float_1 = 1f;

	// Token: 0x04002CDA RID: 11482
	public const float float_2 = 10f;

	// Token: 0x04002CDB RID: 11483
	public readonly int int_0;

	// Token: 0x04002CDC RID: 11484
	public readonly float float_3;

	// Token: 0x04002CDD RID: 11485
	public const int int_1 = 1;

	// Token: 0x04002CDE RID: 11486
	public const int int_2 = 100;

	// Token: 0x04002CDF RID: 11487
	public const int int_3 = 100;

	// Token: 0x04002CE0 RID: 11488
	public readonly int int_4;
}
