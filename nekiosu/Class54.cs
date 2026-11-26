using System;

// Token: 0x0200054E RID: 1358
[Attribute2]
internal sealed class Class54
{
	// Token: 0x1700026D RID: 621
	// (get) Token: 0x060029AD RID: 10669 RVA: 0x000200AC File Offset: 0x0001E2AC
	// (set) Token: 0x060029AE RID: 10670 RVA: 0x000200B4 File Offset: 0x0001E2B4
	internal string Text { get; private set; } = "0";

	// Token: 0x060029AF RID: 10671 RVA: 0x000200BD File Offset: 0x0001E2BD
	internal Class54(GClass567 gclass567_1)
	{
		this.gclass567_0 = gclass567_1;
	}

	// Token: 0x060029B0 RID: 10672 RVA: 0x000F73D4 File Offset: 0x000F55D4
	internal static GClass1368 smethod_0(string string_0, GEnum196 genum196_0, GEnum275 genum275_0, GStruct84 gstruct84_0)
	{
		return new GClass1368(string_0, "score", 0f, genum196_0, genum275_0, (GEnum263)0, gstruct84_0, 0.95f, true, GStruct88.White, true, (GEnum199)1);
	}

	// Token: 0x060029B1 RID: 10673 RVA: 0x000F7404 File Offset: 0x000F5604
	internal void method_0(GClass934 gclass934_0)
	{
		if (gclass934_0 != null && Class58.IsSupported)
		{
			bool isReady = Class58.IsReady;
			long num = (long)(((((((ulong)gclass934_0.ushort_1 * 31UL + (ulong)gclass934_0.ushort_0) * 31UL + (ulong)gclass934_0.ushort_2) * 31UL + (ulong)gclass934_0.ushort_5) * 31UL + (ulong)gclass934_0.ushort_3) * 31UL + (ulong)gclass934_0.ushort_4) * 1000003UL + (ulong)((long)gclass934_0.int_0 * 7919L) + (ulong)((long)gclass934_0.GetScore()));
			if (num != this.long_0 || isReady != this.bool_0)
			{
				this.long_0 = num;
				this.bool_0 = isReady;
				double? num2 = Class58.smethod_4(gclass934_0, this.method_1());
				if (num2 != null)
				{
					this.double_1 = num2.Value;
				}
			}
			if (Math.Abs(this.double_0 - this.double_1) < 0.5)
			{
				this.double_0 = this.double_1;
			}
			else if (GClass1187.double_0 > 0.0)
			{
				this.double_0 = this.double_1 + (this.double_0 - this.double_1) * Math.Pow(0.85, GClass1187.double_0);
			}
			int num3 = (int)Math.Round(this.double_0, MidpointRounding.AwayFromZero);
			if (num3 != this.int_0)
			{
				this.int_0 = num3;
				this.Text = num3.ToString(GClass1187.numberFormatInfo_0) + "";
			}
			return;
		}
	}

	// Token: 0x060029B2 RID: 10674 RVA: 0x000200ED File Offset: 0x0001E2ED
	private double method_1()
	{
		return Class54.smethod_1(this.gclass567_0);
	}

	// Token: 0x060029B3 RID: 10675 RVA: 0x000F7594 File Offset: 0x000F5794
	internal static double smethod_1(GClass567 gclass567_1)
	{
		GClass1056 gclass = (gclass567_1 != null) ? gclass567_1.gclass1056_1 : null;
		if (gclass == null)
		{
			return double.MinValue;
		}
		if (gclass is GClass1058 && GClass1519.int_4 < gclass.int_1)
		{
			return (double)Math.Max(gclass.int_0, GClass1519.int_4);
		}
		return (double)gclass.int_1;
	}

	// Token: 0x04001E4A RID: 7754
	internal const char char_0 = '';

	// Token: 0x04001E4B RID: 7755
	private readonly GClass567 gclass567_0;

	// Token: 0x04001E4C RID: 7756
	private double double_0;

	// Token: 0x04001E4D RID: 7757
	private double double_1;

	// Token: 0x04001E4E RID: 7758
	private long long_0 = long.MinValue;

	// Token: 0x04001E4F RID: 7759
	private bool bool_0;

	// Token: 0x04001E50 RID: 7760
	private int int_0 = -1;
}
