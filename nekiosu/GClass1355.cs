using System;
using System.Collections.Generic;

// Token: 0x02000A85 RID: 2693
public sealed class GClass1355
{
	// Token: 0x06004A83 RID: 19075 RVA: 0x001E3008 File Offset: 0x001E1208
	internal GClass1355()
	{
		this.gclass1429_0 = new GClass1430<GStruct142>(2048, 35048);
		this.float_1 = new float[2048];
		this.bool_0 = new bool[2048];
	}

	// Token: 0x06004A84 RID: 19076 RVA: 0x000340C1 File Offset: 0x000322C1
	internal void method_0(GStruct84 gstruct84_0)
	{
		this.queue_0.Enqueue(gstruct84_0);
	}

	// Token: 0x06004A85 RID: 19077 RVA: 0x001E3074 File Offset: 0x001E1274
	private void method_1(GStruct84 gstruct84_0)
	{
		GClass1380 gclass1380_ = GClass651.gclass1380_0;
		if (gclass1380_ != null)
		{
			float num = (float)gclass1380_.method_2() * GClass1187.gclass1433_0.method_8() * GClass1328.gclass1360_0.float_2 * GClass1328.gclass1360_0.gstruct84_2.X;
			GStruct182 gstruct = new GStruct182(0f, 0f, (float)gclass1380_.method_0() / (float)GClass1419.smethod_0(gclass1380_.method_0()), (float)gclass1380_.method_1() / (float)GClass1419.smethod_0(gclass1380_.method_1()));
			int num2 = this.int_5 * 4;
			float num3 = this.float_0 + 1f;
			this.gclass1429_0.gparam_0[num2].Position = gstruct84_0 + new GStruct84((0f - num) / 2f, (0f - num) / 2f);
			this.gclass1429_0.gparam_0[num2].TexturePosition = new GStruct84(0f, 0f);
			this.gclass1429_0.gparam_0[num2].Colour = GStruct88.White;
			this.gclass1429_0.gparam_0[num2].Time = num3;
			this.gclass1429_0.gparam_0[num2 + 1].Position = gstruct84_0 + new GStruct84((0f - num) / 2f, num / 2f);
			this.gclass1429_0.gparam_0[num2 + 1].TexturePosition = new GStruct84(0f, gstruct.Height);
			this.gclass1429_0.gparam_0[num2 + 1].Colour = GStruct88.White;
			this.gclass1429_0.gparam_0[num2 + 1].Time = num3;
			this.gclass1429_0.gparam_0[num2 + 2].Position = gstruct84_0 + new GStruct84(num / 2f, num / 2f);
			this.gclass1429_0.gparam_0[num2 + 2].TexturePosition = new GStruct84(gstruct.Width, gstruct.Height);
			this.gclass1429_0.gparam_0[num2 + 2].Colour = GStruct88.White;
			this.gclass1429_0.gparam_0[num2 + 2].Time = num3;
			this.gclass1429_0.gparam_0[num2 + 3].Position = gstruct84_0 + new GStruct84(num / 2f, (0f - num) / 2f);
			this.gclass1429_0.gparam_0[num2 + 3].TexturePosition = new GStruct84(gstruct.Width, 0f);
			this.gclass1429_0.gparam_0[num2 + 3].Colour = GStruct88.White;
			this.gclass1429_0.gparam_0[num2 + 3].Time = num3;
			this.float_1[this.int_5] = num3;
			this.bool_0[this.int_5] = true;
			this.int_5 = (this.int_5 + 1) % 2048;
		}
	}

	// Token: 0x06004A86 RID: 19078 RVA: 0x001E338C File Offset: 0x001E158C
	private int method_2(int[] int_6, float float_2)
	{
		int num = 0;
		for (int i = 0; i < 2048; i++)
		{
			if (this.float_1[i] - this.float_0 < float_2 && !this.bool_0[i])
			{
				if (num % 2 == 1)
				{
					int_6[num] = i;
					num++;
				}
			}
			else if (num % 2 == 0)
			{
				int_6[num] = i;
				num++;
			}
		}
		if (num % 2 == 1)
		{
			int_6[num] = 2048;
			num++;
		}
		return num;
	}

	// Token: 0x06004A87 RID: 19079 RVA: 0x001E33F8 File Offset: 0x001E15F8
	public void method_3()
	{
		if (!GClass1486.gclass1491_151)
		{
			while (this.queue_0.Count > 0)
			{
				this.method_1(this.queue_0.Dequeue());
			}
			this.float_0 = (float)((double)(GClass1187.int_2 - this.int_0) / 500.0);
			int num = (GClass1187.smethod_70() > 60000 || !GClass1187.gclass1187_0.method_1()) ? 10000 : 1000000;
			if (this.float_0 > (float)num)
			{
				this.method_4();
			}
			this.int_3 = this.method_2(this.int_1, 1f);
			this.int_4 = this.method_2(this.int_2, 0f);
		}
	}

	// Token: 0x06004A88 RID: 19080 RVA: 0x001E34B8 File Offset: 0x001E16B8
	private void method_4()
	{
		int num = GClass1187.int_2;
		this.int_0 = num;
		for (int i = 0; i < 2048; i++)
		{
			this.float_1[i] -= this.float_0;
			this.bool_0[i] = true;
			int num2 = i * 4;
			GStruct142[] gparam_ = this.gclass1429_0.gparam_0;
			int num3 = num2;
			gparam_[num3].Time = gparam_[num3].Time - this.float_0;
			GStruct142[] gparam_2 = this.gclass1429_0.gparam_0;
			int num4 = num2 + 1;
			gparam_2[num4].Time = gparam_2[num4].Time - this.float_0;
			GStruct142[] gparam_3 = this.gclass1429_0.gparam_0;
			int num5 = num2 + 2;
			gparam_3[num5].Time = gparam_3[num5].Time - this.float_0;
			GStruct142[] gparam_4 = this.gclass1429_0.gparam_0;
			int num6 = num2 + 3;
			gparam_4[num6].Time = gparam_4[num6].Time - this.float_0;
		}
		this.float_0 = 0f;
	}

	// Token: 0x06004A89 RID: 19081 RVA: 0x001E359C File Offset: 0x001E179C
	public void method_5()
	{
		if (GClass1486.gclass1491_151)
		{
			return;
		}
		GClass1380 gclass1380_ = GClass651.gclass1380_0;
		if (this.int_4 != 0 && ((gclass1380_ != null) ? gclass1380_.gpuTexture : null) != null && !gclass1380_.method_4() && gclass1380_.gpuTexture.TryBind())
		{
			GClass1355.gclass1399_0.gclass608_0["g_FadeClock"] = this.float_0;
			GClass1355.gclass1399_0.method_2();
			GControl1.smethod_22(770, 1);
			for (int i = 0; i < this.int_3; i += 2)
			{
				for (int j = this.int_1[i]; j < this.int_1[i + 1]; j++)
				{
					this.bool_0[j] = false;
				}
				this.gclass1429_0.method_6(this.int_1[i] * 4, this.int_1[i + 1] * 4);
			}
			for (int k = 0; k < this.int_4; k += 2)
			{
				this.gclass1429_0.method_4(this.int_2[k] * 4, this.int_2[k + 1] * 4);
			}
			GClass1355.gclass1399_0.method_3();
			return;
		}
	}

	// Token: 0x0400378A RID: 14218
	private GClass1429<GStruct142> gclass1429_0;

	// Token: 0x0400378B RID: 14219
	private float float_0;

	// Token: 0x0400378C RID: 14220
	private int int_0;

	// Token: 0x0400378D RID: 14221
	private float[] float_1;

	// Token: 0x0400378E RID: 14222
	private bool[] bool_0;

	// Token: 0x0400378F RID: 14223
	private int[] int_1 = new int[4];

	// Token: 0x04003790 RID: 14224
	private int[] int_2 = new int[4];

	// Token: 0x04003791 RID: 14225
	private int int_3;

	// Token: 0x04003792 RID: 14226
	private int int_4;

	// Token: 0x04003793 RID: 14227
	private static readonly GClass1399 gclass1399_0 = GClass1398.smethod_5(GEnum202.CursorTrail, GEnum266.Texture, false);

	// Token: 0x04003794 RID: 14228
	private int int_5;

	// Token: 0x04003795 RID: 14229
	private Queue<GStruct84> queue_0 = new Queue<GStruct84>();
}
