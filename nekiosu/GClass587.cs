using System;
using System.Collections.Generic;

// Token: 0x0200055F RID: 1375
public sealed class GClass587 : GClass585
{
	// Token: 0x06002A31 RID: 10801 RVA: 0x000206DC File Offset: 0x0001E8DC
	internal float method_0()
	{
		return this.float_2;
	}

	// Token: 0x06002A32 RID: 10802 RVA: 0x000FC05C File Offset: 0x000FA25C
	internal void method_1(float float_7)
	{
		if (float_7 != this.float_2)
		{
			this.float_2 = float_7;
			for (int i = 0; i < 1024; i++)
			{
				float float_8 = this.float_6[i];
				GClass1360 gclass = this.list_0[i];
				gclass.gstruct84_1 = this.gstruct84_0 + this.method_0() * this.gstruct84_1[i];
				gclass.float_1 = float_8;
			}
		}
	}

	// Token: 0x06002A33 RID: 10803 RVA: 0x000FC0CC File Offset: 0x000FA2CC
	public override void Initialize()
	{
		base.Initialize();
		this.bool_0 = true;
		for (int i = 0; i < 1024; i++)
		{
			float num = 6.2831855f * (0.4f + (float)i / 1024f * (this.float_5 * 0.5f));
			this.float_6[i] = num;
			this.gstruct84_1[i] = new GStruct84((float)Math.Cos((double)num), (float)Math.Sin((double)num));
			GClass1360 gclass = new GClass1360(GClass1422.smethod_1("menu-vis", (GEnum199)1, null), (GEnum196)6, GEnum275.CentreLeft, (GEnum263)0, new GStruct84(0f, 0.5f * (float)i))
			{
				float_3 = 0.2f,
				bool_7 = true,
				gstruct84_2 = new GStruct84(0f, 0.5f),
				bool_0 = true,
				gstruct88_0 = GClass587.gstruct88_0
			};
			this.gclass1405_0.method_11(gclass);
			this.list_0.Add(gclass);
		}
	}

	// Token: 0x06002A34 RID: 10804 RVA: 0x000206E4 File Offset: 0x0001E8E4
	protected override void Dispose(bool bool_1)
	{
		this.gclass1405_0.Dispose();
		base.Dispose(bool_1);
	}

	// Token: 0x06002A35 RID: 10805 RVA: 0x000206F8 File Offset: 0x0001E8F8
	public override void Draw()
	{
		this.gclass1405_0.method_21();
		base.Draw();
	}

	// Token: 0x06002A36 RID: 10806 RVA: 0x0002070C File Offset: 0x0001E90C
	public override void Update()
	{
		base.Update();
		this.method_2(GClass1187.double_8);
	}

	// Token: 0x06002A37 RID: 10807 RVA: 0x000FC1C0 File Offset: 0x000FA3C0
	private void method_2(double double_2)
	{
		if (double_2 > 1000.0)
		{
			return;
		}
		while (double_2 > 0.0)
		{
			this.double_1 += double_2;
			double num = Math.Max(0.0, this.double_1 - 10.0);
			double_2 -= num;
			this.method_3(double_2);
			if (num == 0.0)
			{
				break;
			}
			this.double_1 = 0.0;
			this.double_0 = (this.double_0 + 50.0) % (double)this.float_1.Length;
			double_2 = num;
		}
	}

	// Token: 0x06002A38 RID: 10808 RVA: 0x000FC260 File Offset: 0x000FA460
	private void method_3(double double_2)
	{
		double num = Math.Pow(0.949999988079071, double_2 / 16.666666666666668);
		for (int i = 1023; i >= 0; i--)
		{
			GClass1360 gclass = this.list_0[this.float_1.Length - i - 1];
			gclass.gstruct84_2.X = (float)((double)Math.Max(gclass.gstruct84_2.X, this.float_1[(int)(((double)i + this.double_0) % (double)this.float_1.Length)] * 3f) * num);
			if (gclass.gstruct84_2.X < 0.01f)
			{
				gclass.gstruct84_2.X = 0f;
				gclass.float_3 = 0f;
			}
			else
			{
				gclass.float_3 = Math.Max(0f, this.float_3 * this.float_4 * Math.Min(1f, (gclass.gstruct84_2.X - 0.04f) / 0.08f));
			}
		}
	}

	// Token: 0x06002A39 RID: 10809 RVA: 0x000FC364 File Offset: 0x000FA564
	internal void method_4(GStruct88 gstruct88_2, bool bool_1)
	{
		GClass587.GClass752 gclass = new GClass587.GClass752();
		gclass.gstruct88_0 = gstruct88_2;
		gclass.bool_0 = bool_1;
		if (!Class156.bool_0 || GClass651.smethod_19())
		{
			gclass.gstruct88_0 = GClass587.gstruct88_1;
		}
		this.list_0.ForEach(new Action<GClass1360>(gclass.method_0));
	}

	// Token: 0x04001EE4 RID: 7908
	private GClass1405 gclass1405_0 = new GClass1405(true)
	{
		bool_6 = false
	};

	// Token: 0x04001EE5 RID: 7909
	private List<GClass1360> list_0 = new List<GClass1360>();

	// Token: 0x04001EE6 RID: 7910
	private float float_2;

	// Token: 0x04001EE7 RID: 7911
	internal GStruct84 gstruct84_0;

	// Token: 0x04001EE8 RID: 7912
	internal float float_3 = 1f;

	// Token: 0x04001EE9 RID: 7913
	internal float float_4 = 0.4f;

	// Token: 0x04001EEA RID: 7914
	internal float float_5 = 8f;

	// Token: 0x04001EEB RID: 7915
	private static GStruct88 gstruct88_0 = new GStruct88(0, 114, byte.MaxValue);

	// Token: 0x04001EEC RID: 7916
	private static GStruct88 gstruct88_1 = new GStruct88(128, 128, 160);

	// Token: 0x04001EED RID: 7917
	private float[] float_6 = new float[1024];

	// Token: 0x04001EEE RID: 7918
	private GStruct84[] gstruct84_1 = new GStruct84[1024];

	// Token: 0x04001EEF RID: 7919
	private double double_0;

	// Token: 0x04001EF0 RID: 7920
	private double double_1;

	// Token: 0x02000560 RID: 1376
	public sealed class GClass752
	{
		// Token: 0x06002A3C RID: 10812 RVA: 0x0002074C File Offset: 0x0001E94C
		internal void method_0(GClass1360 gclass1360_0)
		{
			gclass1360_0.method_38(this.gstruct88_0, (!this.bool_0) ? 200 : 0, false, (GEnum264)0);
		}

		// Token: 0x04001EF1 RID: 7921
		public GStruct88 gstruct88_0;

		// Token: 0x04001EF2 RID: 7922
		public bool bool_0;
	}
}
