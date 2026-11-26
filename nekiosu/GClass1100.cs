using System;

// Token: 0x020007D2 RID: 2002
public sealed class GClass1100 : GClass1095
{
	// Token: 0x06003A36 RID: 14902 RVA: 0x00182E48 File Offset: 0x00181048
	internal GClass1100(bool bool_4 = true) : base(bool_4)
	{
		if (this.gclass1405_0 != null)
		{
			this.gclass1405_0.method_5(true, null);
		}
	}

	// Token: 0x06003A37 RID: 14903 RVA: 0x0002A248 File Offset: 0x00028448
	internal override GClass1083 CreateHitObjectFactory()
	{
		return new GClass1087(this);
	}

	// Token: 0x06003A38 RID: 14904 RVA: 0x00182E80 File Offset: 0x00181080
	protected internal override void AddSlider(GClass1057 gclass1057_0)
	{
		((GClass1061)gclass1057_0).RebuildPathAndTiming(false);
		foreach (GClass1072 gclass in ((GClass1061)gclass1057_0).list_13)
		{
			gclass.int_15 = gclass1057_0.int_0;
			gclass.int_16 = gclass1057_0.int_1;
			this.AddHitObject(gclass, false, true);
		}
	}

	// Token: 0x06003A39 RID: 14905 RVA: 0x00182F00 File Offset: 0x00181100
	protected internal override void AddSpinner(GClass1062 gclass1062_0)
	{
		foreach (GClass1073 gclass in ((GClass1066)gclass1062_0).list_3)
		{
			gclass.int_15 = gclass1062_0.int_0;
			gclass.int_16 = gclass1062_0.int_1;
			this.AddHitObject(gclass, false, true);
		}
	}

	// Token: 0x06003A3A RID: 14906 RVA: 0x00006E54 File Offset: 0x00005054
	protected internal override void PrepareHitObjects()
	{
	}

	// Token: 0x06003A3B RID: 14907 RVA: 0x00182F74 File Offset: 0x00181174
	internal override void ResetConversionState()
	{
		base.ResetConversionState();
		this.random_2 = null;
		this.random_3 = null;
		this.bool_3 = false;
		this.float_4 = 0f;
		this.float_5 = 0f;
		this.int_20 = 1;
		this.class106_0 = null;
	}

	// Token: 0x170002A0 RID: 672
	// (get) Token: 0x06003A3C RID: 14908 RVA: 0x0002A250 File Offset: 0x00028450
	private bool IsRandomActive
	{
		get
		{
			return this.gclass1116_0 != null && this.gclass1116_0.gclass1115_0 != null;
		}
	}

	// Token: 0x06003A3D RID: 14909 RVA: 0x0002A26A File Offset: 0x0002846A
	internal void method_58(float float_6)
	{
		this.class106_0 = (this.IsRandomActive ? this.method_62(float_6, float_6, float_6, float_6) : null);
	}

	// Token: 0x06003A3E RID: 14910 RVA: 0x00182FC0 File Offset: 0x001811C0
	internal void method_59(GClass1061 gclass1061_0)
	{
		if (!this.IsRandomActive)
		{
			this.class106_0 = null;
			return;
		}
		if (gclass1061_0.class106_0 == null)
		{
			float x = gclass1061_0.gstruct84_0.X;
			float x2 = gclass1061_0.GetEndPosition().X;
			float num = Math.Min(x, x2);
			float num2 = Math.Max(x, x2);
			if (gclass1061_0.list_6 != null)
			{
				foreach (GClass1612 gclass in gclass1061_0.list_6)
				{
					num = Math.Min(num, Math.Min(gclass.gstruct84_0.X, gclass.gstruct84_1.X));
					num2 = Math.Max(num2, Math.Max(gclass.gstruct84_0.X, gclass.gstruct84_1.X));
				}
			}
			gclass1061_0.class106_0 = this.method_62(x, x2, num, num2);
		}
		this.class106_0 = gclass1061_0.class106_0;
	}

	// Token: 0x06003A3F RID: 14911 RVA: 0x0002A287 File Offset: 0x00028487
	internal void method_60()
	{
		this.class106_0 = null;
	}

	// Token: 0x06003A40 RID: 14912 RVA: 0x0002A290 File Offset: 0x00028490
	internal float method_61(float float_6)
	{
		if (this.class106_0 != null)
		{
			return this.class106_0.method_0(float_6);
		}
		return float_6;
	}

	// Token: 0x06003A41 RID: 14913 RVA: 0x001830C0 File Offset: 0x001812C0
	private GClass1100.Class106 method_62(float float_6, float float_7, float float_8, float float_9)
	{
		GClass1115 gclass1115_ = this.gclass1116_0.gclass1115_0;
		if (this.random_2 == null)
		{
			this.random_2 = new Random(gclass1115_.int_0);
			this.random_3 = new Random(gclass1115_.int_0 * 31 + 17);
		}
		bool flag = this.random_2.Next(2) != 0;
		bool flag2 = gclass1115_.HasDefaultStrength || this.random_3.Next(100) < gclass1115_.int_4;
		GClass1100.Class106 @class = new GClass1100.Class106
		{
			float_0 = float_6,
			float_1 = float_6,
			int_0 = this.int_20
		};
		if (this.bool_3)
		{
			int num = (flag && flag2) ? (-this.int_20) : this.int_20;
			float num2 = float_6 - this.float_4;
			if (!this.method_63(@class, num, num2, float_6, float_8, float_9) && !this.method_63(@class, -num, num2, float_6, float_8, float_9))
			{
				@class.int_0 = num;
				@class.float_1 = this.float_5 + (float)num * num2;
				float num3 = Math.Min(@class.method_0(float_8), @class.method_0(float_9));
				float num4 = Math.Max(@class.method_0(float_8), @class.method_0(float_9));
				if (num3 < 0f)
				{
					@class.float_1 -= num3;
				}
				else if (num4 > 512f)
				{
					@class.float_1 -= num4 - 512f;
				}
			}
		}
		this.int_20 = @class.int_0;
		this.bool_3 = true;
		this.float_4 = float_7;
		this.float_5 = @class.method_0(float_7);
		return @class;
	}

	// Token: 0x06003A42 RID: 14914 RVA: 0x00183254 File Offset: 0x00181454
	private bool method_63(GClass1100.Class106 class106_1, int int_21, float float_6, float float_7, float float_8, float float_9)
	{
		float num = this.float_5 + (float)int_21 * float_6;
		float val = num + (float)int_21 * (float_8 - float_7);
		float val2 = num + (float)int_21 * (float_9 - float_7);
		if (Math.Min(val, val2) >= 0f && Math.Max(val, val2) <= 512f)
		{
			class106_1.float_1 = num;
			class106_1.int_0 = int_21;
			return true;
		}
		return false;
	}

	// Token: 0x06003A43 RID: 14915 RVA: 0x001832B0 File Offset: 0x001814B0
	internal override int GetReplayOpenUntil(GClass1056 gclass1056_2)
	{
		GClass1072 gclass = gclass1056_2 as GClass1072;
		if (gclass != null && gclass.method_8())
		{
			return Math.Max(gclass.int_1, gclass.gclass1056_0.int_0);
		}
		return gclass1056_2.int_1;
	}

	// Token: 0x06003A44 RID: 14916 RVA: 0x001832EC File Offset: 0x001814EC
	internal void method_64(float float_6)
	{
		int num = 0;
		float num2 = float_6 / 2f;
		float num3 = num2;
		for (int i = 0; i < this.int_18 - 1; i++)
		{
			GClass1072 gclass = this.list_3[i] as GClass1072;
			if (!(gclass is GClass1073) && !(gclass is GClass1075))
			{
				GClass1056 gclass2 = this.list_3[i + 1];
				for (;;)
				{
					if (!(gclass2 is GClass1073))
					{
						if (!(gclass2 is GClass1075))
						{
							break;
						}
					}
					if (++i == this.int_18 - 1)
					{
						break;
					}
					gclass2 = this.list_3[i + 1];
				}
				IL_89:
				int num4 = (gclass2.gstruct84_0.X > gclass.gstruct84_0.X) ? 1 : -1;
				float num5 = (float)(gclass2.int_0 - gclass.int_1) - 4.1666665f;
				float num6 = Math.Abs(gclass2.gstruct84_0.X - gclass.gstruct84_0.X) - ((num == num4) ? num3 : num2);
				if (num5 < num6)
				{
					gclass.method_9(gclass2);
					num3 = num2;
				}
				else
				{
					gclass.float_0 = num5 - num6;
					num3 = GClass1614.smethod_18(num5 - num6, 0f, num2);
				}
				num = num4;
				goto IL_11E;
				goto IL_89;
			}
			IL_11E:;
		}
	}

	// Token: 0x06003A45 RID: 14917 RVA: 0x0018342C File Offset: 0x0018162C
	internal override GEnum162 JudgeHitObject(GClass1056 gclass1056_2)
	{
		if (gclass1056_2.bool_1)
		{
			return (GEnum162)0;
		}
		this.gclass1056_0 = gclass1056_2;
		GEnum162 genum = gclass1056_2.GetOrCalculateJudgement();
		if (GClass567.gclass934_0 != null && (this.gclass615_0 & GEnum148.Perfect) > GEnum148.None && (genum & (GEnum162)32) > (GEnum162)0)
		{
			genum = (GEnum162)(-131072);
		}
		if (genum == (GEnum162)(-131072))
		{
			this.int_15++;
		}
		int num = this.list_3.BinarySearch(gclass1056_2);
		this.int_17 = ((num < 0) ? (~num) : num);
		string string_ = string.Empty;
		if (this.int_17 == this.int_18 - 1 || this.list_3[this.int_17 + 1].IsNewCombo())
		{
			string_ = ((this.int_15 == 0) ? "g" : "b");
			if (genum == (GEnum162)1024 && this.int_15 == 0)
			{
				genum |= (GEnum162)4;
			}
			this.int_15 = 0;
		}
		base.method_22(genum, string_, gclass1056_2);
		return genum;
	}

	// Token: 0x04002AEC RID: 10988
	private Random random_2;

	// Token: 0x04002AED RID: 10989
	private Random random_3;

	// Token: 0x04002AEE RID: 10990
	private bool bool_3;

	// Token: 0x04002AEF RID: 10991
	private float float_4;

	// Token: 0x04002AF0 RID: 10992
	private float float_5;

	// Token: 0x04002AF1 RID: 10993
	private int int_20 = 1;

	// Token: 0x04002AF2 RID: 10994
	private GClass1100.Class106 class106_0;

	// Token: 0x020007D3 RID: 2003
	internal sealed class Class106
	{
		// Token: 0x06003A46 RID: 14918 RVA: 0x0002A2A8 File Offset: 0x000284A8
		public float method_0(float float_2)
		{
			return this.float_1 + (float)this.int_0 * (float_2 - this.float_0);
		}

		// Token: 0x04002AF3 RID: 10995
		public float float_0;

		// Token: 0x04002AF4 RID: 10996
		public float float_1;

		// Token: 0x04002AF5 RID: 10997
		public int int_0 = 1;
	}
}
