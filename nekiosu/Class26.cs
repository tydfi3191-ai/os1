using System;

// Token: 0x02000508 RID: 1288
[Attribute2]
internal sealed class Class26 : Class22
{
	// Token: 0x0600277A RID: 10106 RVA: 0x0001EB0B File Offset: 0x0001CD0B
	internal Class26(Class34 class34_1, Class49 class49_1) : base(class34_1, class49_1)
	{
	}

	// Token: 0x0600277B RID: 10107 RVA: 0x000E5228 File Offset: 0x000E3428
	internal override void Build()
	{
		this.genum146_0 = Class26.smethod_3();
		this.gclass1360_0 = base.method_0<GClass1360>(new GClass1360(Class26.smethod_2(this.genum146_0), (GEnum196)6, GEnum275.Centre, (GEnum263)0, base.Pivot, 0.95f, true, GStruct88.White, null), true);
	}

	// Token: 0x0600277C RID: 10108 RVA: 0x0001EB1D File Offset: 0x0001CD1D
	private static GClass1380 smethod_2(GEnum146 genum146_1)
	{
		return GClass1422.smethod_1("ranking-" + genum146_1.ToString() + "-small", (GEnum199)7, null);
	}

	// Token: 0x0600277D RID: 10109 RVA: 0x000E5274 File Offset: 0x000E3474
	private static GEnum146 smethod_3()
	{
		GClass934 gclass934_ = GClass567.gclass934_0;
		if (gclass934_ == null)
		{
			return GEnum146.X;
		}
		bool flag = (gclass934_.gclass615_0 & (GEnum148.Hidden | GEnum148.Flashlight)) > GEnum148.None;
		int num = (int)(gclass934_.ushort_1 + gclass934_.ushort_0 + gclass934_.ushort_2 + gclass934_.ushort_5);
		if (num == 0)
		{
			if (!flag)
			{
				return GEnum146.X;
			}
			return GEnum146.XH;
		}
		else
		{
			float num2 = (float)gclass934_.ushort_1 / (float)num;
			float num3 = (float)gclass934_.ushort_2 / (float)num;
			if (num2 == 1f)
			{
				if (!flag)
				{
					return GEnum146.X;
				}
				return GEnum146.XH;
			}
			else if (num2 > 0.9f && num3 <= 0.01f && gclass934_.ushort_5 == 0)
			{
				if (!flag)
				{
					return GEnum146.S;
				}
				return GEnum146.SH;
			}
			else
			{
				if ((num2 > 0.8f && gclass934_.ushort_5 == 0) || num2 > 0.9f)
				{
					return GEnum146.A;
				}
				if ((num2 > 0.7f && gclass934_.ushort_5 == 0) || num2 > 0.8f)
				{
					return GEnum146.B;
				}
				if (num2 <= 0.6f)
				{
					return GEnum146.D;
				}
				return GEnum146.C;
			}
		}
	}

	// Token: 0x0600277E RID: 10110 RVA: 0x000E534C File Offset: 0x000E354C
	internal override void Update()
	{
		GEnum146 genum = Class26.smethod_3();
		if (genum != this.genum146_0 && this.gclass1360_0 != null)
		{
			this.genum146_0 = genum;
			this.gclass1360_0.SetTexture(Class26.smethod_2(genum));
			this.gclass1360_0.list_0.Clear();
			this.gclass1360_0.list_0.Add(new GClass1413(GEnum201.Scale, 1.4f, 1f, GClass1187.int_2, GClass1187.int_2 + 300, (GEnum264)0)
			{
				genum264_0 = (GEnum264)1
			});
			this.class49_0.method_17();
			return;
		}
	}

	// Token: 0x04001C7F RID: 7295
	private GClass1360 gclass1360_0;

	// Token: 0x04001C80 RID: 7296
	private GEnum146 genum146_0 = GEnum146.N;
}
