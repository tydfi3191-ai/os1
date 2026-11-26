using System;
using System.Collections.Generic;

// Token: 0x02000A8F RID: 2703
public class GClass1378 : IDisposable
{
	// Token: 0x06004AE8 RID: 19176 RVA: 0x001E5160 File Offset: 0x001E3360
	internal GClass1378(GClass1405 gclass1405_1, GEnum198 genum198_1, float float_4 = 34f)
	{
		this.gclass1405_0 = gclass1405_1;
		this.genum198_0 = genum198_1;
		GEnum196 genum196_;
		switch (genum198_1)
		{
		case GEnum198.Pie:
			return;
		case GEnum198.BottomRight:
			this.gstruct84_0 = new GStruct84(118f, 460f);
			this.float_3 = 118f;
			genum196_ = (GEnum196)8;
			goto IL_BE;
		case GEnum198.Bottom:
			this.gstruct84_0 = new GStruct84(0f, 477f);
			this.float_3 = (float)GClass1187.gclass1433_0.int_0 / GClass1187.gclass1433_0.method_2();
			genum196_ = (GEnum196)6;
			goto IL_BE;
		}
		this.gstruct84_0 = new GStruct84(178f, float_4 - 2f);
		this.float_3 = 170f;
		genum196_ = (GEnum196)8;
		IL_BE:
		this.genum196_0 = genum196_;
		this.gclass1360_0 = new GClass1360(GClass1187.gclass1380_0, genum196_, GEnum275.TopLeft, (GEnum263)0, this.gstruct84_0, 0.938f, true, new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 20), null);
		this.gclass1360_0.float_2 = 1.6f;
		this.gclass1360_0.gstruct84_2 = new GStruct84(this.float_3, 3f);
		this.gclass1360_0.bool_7 = true;
		this.method_0(this.gclass1360_0);
		this.gclass1360_1 = new GClass1360(GClass1187.gclass1380_0, genum196_, GEnum275.TopLeft, (GEnum263)0, this.gstruct84_0, 0.94f, true, new GStruct88(byte.MaxValue, byte.MaxValue, 128, 128), null);
		this.gclass1360_1.float_2 = 1.6f;
		this.gclass1360_1.gstruct84_2 = new GStruct84(0f, 3f);
		this.gclass1360_1.bool_7 = true;
		this.method_0(this.gclass1360_1);
	}

	// Token: 0x06004AE9 RID: 19177 RVA: 0x00034384 File Offset: 0x00032584
	protected void method_0(GClass1357 gclass1357_0)
	{
		this.gclass1405_0.method_11(gclass1357_0);
		this.list_0.Add(gclass1357_0);
	}

	// Token: 0x06004AEA RID: 19178 RVA: 0x001E5328 File Offset: 0x001E3528
	private GStruct84 method_1()
	{
		float num = (float)GClass1187.gclass1433_0.int_0 / GClass1187.gclass1433_0.method_2();
		if (this.genum196_0 != (GEnum196)8)
		{
			return this.gstruct84_0;
		}
		return new GStruct84(num - this.gstruct84_0.X, this.gstruct84_0.Y);
	}

	// Token: 0x1700030D RID: 781
	// (get) Token: 0x06004AEB RID: 19179 RVA: 0x0003439E File Offset: 0x0003259E
	private bool DecorationsBelow
	{
		get
		{
			return this.genum198_0 == GEnum198.TopRight;
		}
	}

	// Token: 0x06004AEC RID: 19180 RVA: 0x001E537C File Offset: 0x001E357C
	internal void method_2(bool bool_0, bool bool_1, IList<GClass1056> ilist_0, int int_1, int int_2)
	{
		if (this.gclass1360_0 == null)
		{
			return;
		}
		GStruct84 gstruct = this.method_1();
		float num = this.DecorationsBelow ? (gstruct.Y + 4f) : (gstruct.Y - 1f);
		if (bool_0 && ilist_0 != null && ilist_0.Count > 0 && int_2 > int_1)
		{
			int num2 = Math.Max(1, (int)(this.float_3 / 3f));
			int[] array = new int[num2];
			foreach (GClass1056 gclass in ilist_0)
			{
				int num3 = (int)GClass1614.smethod_18((float)(gclass.int_0 - int_1) / (float)(int_2 - int_1) * (float)num2, 0f, (float)(num2 - 1));
				int num4 = (int)GClass1614.smethod_18((float)(gclass.int_1 - int_1) / (float)(int_2 - int_1) * (float)num2, 0f, (float)(num2 - 1));
				for (int i = num3; i <= num4; i++)
				{
					array[i]++;
				}
			}
			int num5 = 1;
			foreach (int val in array)
			{
				num5 = Math.Max(num5, val);
			}
			this.gclass1360_2 = new GClass1360[num2];
			for (int k = 0; k < num2; k++)
			{
				float num6 = Math.Max(1f, 12f * (float)array[k] / (float)num5);
				GClass1360 gclass2 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, this.DecorationsBelow ? GEnum275.TopLeft : GEnum275.BottomLeft, (GEnum263)0, new GStruct84(gstruct.X + (float)k * 3f, num), 0.937f, true, GStruct88.White, null);
				gclass2.float_2 = 1.6f;
				gclass2.gstruct84_2 = new GStruct84(2f, num6);
				gclass2.float_3 = 0.15f;
				this.method_0(gclass2);
				this.gclass1360_2[k] = gclass2;
			}
			num += (this.DecorationsBelow ? 13f : -13f);
		}
		if (bool_1)
		{
			GEnum275 genum275_ = this.DecorationsBelow ? GEnum275.TopLeft : GEnum275.BottomLeft;
			this.gclass1367_0 = new GClass1367("0:00", 7f, new GStruct84(gstruct.X, num), 0.94f, true, GStruct88.White)
			{
				genum275_0 = genum275_
			};
			this.gclass1367_1 = new GClass1367("0:00", 7f, new GStruct84(gstruct.X + this.float_3, num), 0.94f, true, GStruct88.White)
			{
				genum275_0 = (this.DecorationsBelow ? GEnum275.TopRight : GEnum275.BottomRight)
			};
			this.gclass1367_2 = new GClass1367("0%", 7f, new GStruct84(gstruct.X + this.float_3 / 2f, num), 0.94f, true, GStruct88.White)
			{
				genum275_0 = (this.DecorationsBelow ? GEnum275.TopCentre : GEnum275.BottomCentre)
			};
			this.method_0(this.gclass1367_0);
			this.method_0(this.gclass1367_1);
			this.method_0(this.gclass1367_2);
		}
	}

	// Token: 0x06004AED RID: 19181 RVA: 0x001E5690 File Offset: 0x001E3890
	internal virtual void SetProgress(float float_4)
	{
		this.gclass1360_1.gstruct84_2 = new GStruct84(GClass1614.smethod_18(float_4, 0f, 1f) * this.float_3, 3f);
		if (this.gclass1360_2 != null)
		{
			int num = (int)(GClass1614.smethod_18(float_4, 0f, 1f) * (float)this.gclass1360_2.Length);
			if (num != this.int_0)
			{
				this.int_0 = num;
				for (int i = 0; i < this.gclass1360_2.Length; i++)
				{
					this.gclass1360_2[i].float_3 = ((i < num) ? 0.45f : 0.15f);
				}
			}
		}
	}

	// Token: 0x06004AEE RID: 19182 RVA: 0x001E5730 File Offset: 0x001E3930
	internal void method_3(double double_0, double double_1, int int_1)
	{
		if (this.gclass1367_0 == null)
		{
			return;
		}
		this.gclass1367_0.SetText(GClass1378.smethod_0(double_0));
		this.gclass1367_1.SetText("-" + GClass1378.smethod_0(double_1));
		this.gclass1367_2.SetText(int_1.ToString(GClass1187.numberFormatInfo_0) + "%");
	}

	// Token: 0x06004AEF RID: 19183 RVA: 0x001E5794 File Offset: 0x001E3994
	private static string smethod_0(double double_0)
	{
		int num = (int)Math.Floor(Math.Max(0.0, double_0) / 1000.0);
		return (num / 60).ToString(GClass1187.numberFormatInfo_0) + ":" + (num % 60).ToString("00", GClass1187.numberFormatInfo_0);
	}

	// Token: 0x06004AF0 RID: 19184 RVA: 0x001E57F4 File Offset: 0x001E39F4
	internal void method_4()
	{
		foreach (GClass1357 gclass1357_ in this.list_0)
		{
			this.gclass1405_0.Remove(gclass1357_);
		}
		this.list_0.Clear();
	}

	// Token: 0x06004AF1 RID: 19185 RVA: 0x00006E54 File Offset: 0x00005054
	public virtual void Dispose()
	{
	}

	// Token: 0x06004AF2 RID: 19186 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void Draw()
	{
	}

	// Token: 0x040037E0 RID: 14304
	private const float float_0 = 12f;

	// Token: 0x040037E1 RID: 14305
	private const float float_1 = 2f;

	// Token: 0x040037E2 RID: 14306
	private const float float_2 = 7f;

	// Token: 0x040037E3 RID: 14307
	private readonly float float_3;

	// Token: 0x040037E4 RID: 14308
	private readonly GClass1360 gclass1360_0;

	// Token: 0x040037E5 RID: 14309
	private readonly GClass1360 gclass1360_1;

	// Token: 0x040037E6 RID: 14310
	private readonly GEnum196 genum196_0;

	// Token: 0x040037E7 RID: 14311
	private readonly GEnum198 genum198_0;

	// Token: 0x040037E8 RID: 14312
	internal GStruct84 gstruct84_0;

	// Token: 0x040037E9 RID: 14313
	protected readonly GClass1405 gclass1405_0;

	// Token: 0x040037EA RID: 14314
	protected readonly List<GClass1357> list_0 = new List<GClass1357>();

	// Token: 0x040037EB RID: 14315
	private GClass1360[] gclass1360_2;

	// Token: 0x040037EC RID: 14316
	private int int_0 = -1;

	// Token: 0x040037ED RID: 14317
	private GClass1367 gclass1367_0;

	// Token: 0x040037EE RID: 14318
	private GClass1367 gclass1367_1;

	// Token: 0x040037EF RID: 14319
	private GClass1367 gclass1367_2;
}
