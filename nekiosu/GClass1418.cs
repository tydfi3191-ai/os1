using System;
using System.Collections.Generic;

// Token: 0x02000ADC RID: 2780
public sealed class GClass1418
{
	// Token: 0x06004D75 RID: 19829 RVA: 0x000360E0 File Offset: 0x000342E0
	public GClass1418(int int_3, int int_4)
	{
		this.int_0 = int_3;
		this.int_1 = int_4;
	}

	// Token: 0x06004D76 RID: 19830 RVA: 0x00036101 File Offset: 0x00034301
	public void Reset()
	{
		this.list_0.Clear();
		this.int_2 = 0;
		this.gclass1420_0 = new GClass1420(this.int_0, this.int_1);
	}

	// Token: 0x06004D77 RID: 19831 RVA: 0x001F33AC File Offset: 0x001F15AC
	private GStruct82 method_0(int int_3, int int_4)
	{
		GStruct82 gstruct = new GStruct82(0, this.int_2);
		if (this.int_2 + int_4 > this.int_1)
		{
			this.Reset();
			return new GStruct82(0, 0);
		}
		int num = this.int_2;
		foreach (GStruct83 gstruct2 in this.list_0)
		{
			gstruct.X = Math.Max(gstruct.X, gstruct2.GetRight() + 1);
			num = Math.Max(num, gstruct2.GetBottom());
		}
		if (gstruct.X + int_3 > this.int_0)
		{
			this.int_2 = num + 1;
			this.list_0.Clear();
			return this.method_0(int_3, int_4);
		}
		return gstruct;
	}

	// Token: 0x06004D78 RID: 19832 RVA: 0x001F3484 File Offset: 0x001F1684
	public GClass1380 method_1(int int_3, int int_4)
	{
		GClass1380 result;
		lock (this)
		{
			if (this.gclass1420_0 == null)
			{
				this.Reset();
			}
			GStruct82 gstruct = this.method_0(int_3, int_4);
			GStruct83 gstruct2 = new GStruct83(gstruct.X, gstruct.Y, int_3, int_4);
			this.list_0.Add(gstruct2);
			result = new GClass1380(new GClass1421(gstruct2, this.gclass1420_0), this);
		}
		return result;
	}

	// Token: 0x040039B9 RID: 14777
	private List<GStruct83> list_0 = new List<GStruct83>();

	// Token: 0x040039BA RID: 14778
	private GClass1420 gclass1420_0;

	// Token: 0x040039BB RID: 14779
	private int int_0;

	// Token: 0x040039BC RID: 14780
	private int int_1;

	// Token: 0x040039BD RID: 14781
	private int int_2;
}
