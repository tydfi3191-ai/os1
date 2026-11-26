using System;
using System.Collections.Generic;

// Token: 0x0200070F RID: 1807
[Attribute2]
public sealed class GClass971
{
	// Token: 0x0600353E RID: 13630 RVA: 0x00027633 File Offset: 0x00025833
	private GClass971(GClass971.GClass972[] gclass972_1, int int_1, float float_10, float float_11)
	{
		this.gclass972_0 = gclass972_1;
		this.random_0 = new Random(int_1);
		this.float_8 = float_10;
		this.float_9 = float_11;
	}

	// Token: 0x0600353F RID: 13631 RVA: 0x001604E0 File Offset: 0x0015E6E0
	public static GClass971 smethod_0(GClass1095 gclass1095_0, int int_1, float float_10)
	{
		List<GClass1056> list_ = gclass1095_0.list_3;
		int num = 0;
		foreach (GClass1056 gclass in list_)
		{
			num = Math.Max(num, gclass.int_6 + 1);
		}
		float num2 = (float)gclass1095_0.GetNormalizedDifficulty((double)gclass1095_0.method_13(GEnum170.CircleSize, gclass1095_0.gclass1051_0.float_1));
		float num3 = (1f - 0.7f * num2) / 2f * 1.00041f;
		float float_11 = (float)(64.0 * (double)num3);
		bool bool_ = gclass1095_0.gclass1116_0 != null && gclass1095_0.gclass1116_0.FlipsHorizontally;
		bool bool_2 = (gclass1095_0.gclass615_0 & GEnum148.HardRock) > GEnum148.None || (gclass1095_0.gclass1116_0 != null && gclass1095_0.gclass1116_0.FlipsVertically);
		GClass971.GClass972[] array = new GClass971.GClass972[num];
		GClass971 gclass2 = new GClass971(array, int_1, Math.Max(1f, Math.Min(10f, float_10)), float_11);
		List<GClass971.Class87> list = new List<GClass971.Class87>(list_.Count);
		GClass971.Class87 @class = null;
		foreach (GClass1056 gclass3 in list_)
		{
			GClass971.Class87 class2 = new GClass971.Class87
			{
				int_0 = gclass3.int_0,
				gclass972_0 = new GClass971.GClass972
				{
					int_0 = gclass3.int_3
				}
			};
			array[gclass3.int_6] = class2.gclass972_0;
			GClass1058 gclass4 = gclass3 as GClass1058;
			if (gclass4 != null && gclass4.string_0 != null)
			{
				class2.enum10_0 = GClass971.Enum10.Slider;
				class2.gstruct84_0 = gclass4.gstruct84_1;
				class2.class86_0 = Class86.smethod_0(gclass4.string_0, gclass4.int_7, gclass4.int_8, gclass4.double_2, bool_, bool_2);
				class2.int_2 = ((Math.Abs(class2.class86_0.Distance) <= 1E-07) ? 1 : Math.Max(1, gclass4.int_2));
			}
			else if (gclass3.HasObjectType(GEnum165.Spinner))
			{
				class2.enum10_0 = GClass971.Enum10.Spinner;
				class2.gstruct84_0 = GClass971.gstruct84_0;
				class2.gclass972_0.bool_0 = true;
			}
			else
			{
				class2.enum10_0 = GClass971.Enum10.Circle;
				class2.gstruct84_0 = gclass3.gstruct84_1;
			}
			bool bool_3 = gclass3.bool_4;
			class2.bool_0 = ((class2.enum10_0 == GClass971.Enum10.Spinner) ? bool_3 : (bool_3 || @class == null || @class.enum10_0 == GClass971.Enum10.Spinner));
			bool flag = class2.enum10_0 != GClass971.Enum10.Spinner && class2.bool_0;
			class2.int_1 = ((flag || @class == null) ? 0 : (@class.int_1 + 1));
			class2.gclass972_0.gstruct84_0 = class2.gstruct84_0;
			list.Add(class2);
			@class = class2;
		}
		gclass2.method_0(list, gclass1095_0.gclass1051_0);
		gclass2.method_6(list);
		foreach (GClass971.Class87 class3 in list)
		{
			class3.gclass972_0.gstruct84_0 = class3.gstruct84_0;
		}
		return gclass2;
	}

	// Token: 0x06003540 RID: 13632 RVA: 0x00160864 File Offset: 0x0015EA64
	private static GStruct84 smethod_1(GClass971.Class87 class87_0)
	{
		double distance = class87_0.class86_0.Distance;
		if (distance <= 50.0)
		{
			return class87_0.class86_0.method_3(1.0) / 2f;
		}
		int num = 0;
		GStruct84 gstruct = GStruct84.Zero;
		for (double num2 = 0.0; num2 < distance; num2 += 50.0)
		{
			gstruct += class87_0.class86_0.method_3(num2 / distance);
			num++;
		}
		return gstruct / (float)num;
	}

	// Token: 0x06003541 RID: 13633 RVA: 0x001608F0 File Offset: 0x0015EAF0
	private void method_0(List<GClass971.Class87> list_0, GClass1051 gclass1051_0)
	{
		GClass971.smethod_3(list_0);
		float num = GClass971.smethod_15(new GStruct84(512f, 384f));
		float num2 = 0f;
		bool flag = false;
		for (int i = 0; i < list_0.Count; i++)
		{
			GClass971.Class87 @class = list_0[i];
			if (this.method_4(gclass1051_0, list_0, i))
			{
				num2 = this.method_1(0.0008f);
				flag = !flag;
			}
			if (@class.enum10_0 == GClass971.Enum10.Slider && this.random_0.NextDouble() < 0.5)
			{
				@class.class86_0.method_0();
				@class.gclass972_0.list_0.Add(float.NaN);
			}
			if (i == 0)
			{
				@class.float_1 = (float)(this.random_0.NextDouble() * 384.0 / 2.0);
				@class.float_0 = (float)(this.random_0.NextDouble() * 2.0 * 3.141592653589793 - 3.141592653589793);
			}
			else
			{
				float num3 = 0f;
				float num4 = this.method_1(0.002f);
				if (this.method_5(list_0, i))
				{
					num3 = this.method_1(0.002f);
					flag = !flag;
				}
				float float_ = (num2 + num4) * @class.float_1 + num3 * (num - @class.float_1);
				@class.float_0 = this.method_3(@class.float_1, float_, flag);
			}
		}
	}

	// Token: 0x06003542 RID: 13634 RVA: 0x00160A60 File Offset: 0x0015EC60
	private float method_1(float float_10)
	{
		float num = (15f - this.float_8) / 8f;
		return this.method_2(0f, float_10 * num);
	}

	// Token: 0x06003543 RID: 13635 RVA: 0x00160A90 File Offset: 0x0015EC90
	private float method_2(float float_10, float float_11)
	{
		double d = 1.0 - this.random_0.NextDouble();
		double num = 1.0 - this.random_0.NextDouble();
		double num2 = Math.Sqrt(-2.0 * Math.Log(d)) * Math.Sin(6.283185307179586 * num);
		return float_10 + float_11 * (float)num2;
	}

	// Token: 0x06003544 RID: 13636 RVA: 0x00160AF8 File Offset: 0x0015ECF8
	private float method_3(float float_10, float float_11, bool bool_0)
	{
		float num = this.float_8 / 10f;
		float num2 = 1f - num;
		float num3 = num * 100f - 70f;
		float num4 = num2 * 0.25f - 0.075f;
		float_10 += num3;
		float num5 = (float)(2.16 / (1.0 + 200.0 * Math.Exp(0.036 * (double)(float_10 - 310f + num3))) + 0.5);
		num5 += float_11 + num4;
		float num6 = 3.1415927f - num5;
		if (!bool_0)
		{
			return num6;
		}
		return -num6;
	}

	// Token: 0x06003545 RID: 13637 RVA: 0x00160B94 File Offset: 0x0015ED94
	private bool method_4(GClass1051 gclass1051_0, List<GClass971.Class87> list_0, int int_1)
	{
		if (int_1 == 0)
		{
			return true;
		}
		bool flag = list_0[Math.Max(0, int_1 - 2)].int_1 > 1 && list_0[int_1 - 1].bool_0;
		bool flag2 = GClass971.smethod_2(gclass1051_0, list_0[int_1 - 1], true);
		bool flag3 = GClass971.smethod_2(gclass1051_0, list_0[int_1 - 1], false);
		return (flag && this.random_0.NextDouble() < 0.6000000238418579) || flag2 || (flag3 && this.random_0.NextDouble() < 0.4000000059604645);
	}

	// Token: 0x06003546 RID: 13638 RVA: 0x00160C2C File Offset: 0x0015EE2C
	private bool method_5(List<GClass971.Class87> list_0, int int_1)
	{
		return list_0[Math.Max(0, int_1 - 2)].int_1 > 1 && list_0[int_1 - 1].bool_0 && this.random_0.NextDouble() < 0.6000000238418579;
	}

	// Token: 0x06003547 RID: 13639 RVA: 0x00160C7C File Offset: 0x0015EE7C
	private static bool smethod_2(GClass1051 gclass1051_0, GClass971.Class87 class87_0, bool bool_0)
	{
		GClass1539 gclass = null;
		GClass1539 gclass2 = null;
		if (gclass1051_0.list_2 != null)
		{
			foreach (GClass1539 gclass3 in gclass1051_0.list_2)
			{
				if (gclass3.method_0())
				{
					if (gclass == null || gclass3.double_1 < gclass.double_1)
					{
						gclass = gclass3;
					}
					if (gclass3.double_1 <= (double)class87_0.int_0 && (gclass2 == null || gclass3.double_1 >= gclass2.double_1))
					{
						gclass2 = gclass3;
					}
				}
			}
		}
		GClass1539 gclass4 = gclass2 ?? gclass;
		if (gclass4 == null)
		{
			return false;
		}
		double num = (double)class87_0.int_0 - gclass4.double_1;
		double num2 = Math.Max(6.0, Math.Min(60000.0, gclass4.double_0));
		if (bool_0)
		{
			int genum226_ = (int)gclass4.genum226_0;
			num2 *= (double)((genum226_ > 0) ? genum226_ : 4);
		}
		return Math.Abs(num + 1.0) % num2 < 2.0;
	}

	// Token: 0x06003548 RID: 13640 RVA: 0x00160D8C File Offset: 0x0015EF8C
	private static void smethod_3(List<GClass971.Class87> list_0)
	{
		GStruct84 endPosition = GClass971.gstruct84_0;
		float num = 0f;
		foreach (GClass971.Class87 @class in list_0)
		{
			GStruct84 gstruct = @class.gstruct84_0 - endPosition;
			float num2 = GClass971.smethod_12(gstruct.Y, gstruct.X);
			@class.float_0 = num2 - num;
			@class.float_1 = gstruct.Length();
			if (@class.enum10_0 == GClass971.Enum10.Slider)
			{
				float sliderRotation = @class.SliderRotation;
				@class.float_2 = sliderRotation - num2;
				num2 = sliderRotation;
			}
			endPosition = @class.EndPosition;
			num = num2;
		}
	}

	// Token: 0x06003549 RID: 13641 RVA: 0x00160E44 File Offset: 0x0015F044
	private void method_6(List<GClass971.Class87> list_0)
	{
		foreach (GClass971.Class87 @class in list_0)
		{
			@class.float_3 = ((@class.enum10_0 == GClass971.Enum10.Slider) ? @class.SliderRotation : 0f);
			@class.gstruct84_1 = @class.gstruct84_0;
			@class.gstruct84_2 = @class.EndPosition;
		}
		GClass971.Class87 class87_ = null;
		for (int i = 0; i < list_0.Count; i++)
		{
			GClass971.Class87 class2 = list_0[i];
			if (class2.enum10_0 == GClass971.Enum10.Spinner)
			{
				class87_ = class2;
			}
			else
			{
				GClass971.smethod_4(class2, class87_, (i > 1) ? list_0[i - 2] : null);
				GStruct84 gstruct84_ = (class2.enum10_0 == GClass971.Enum10.Slider) ? this.method_8(class2) : this.method_7(class2);
				if (gstruct84_ != GStruct84.Zero)
				{
					List<GClass971.Class87> list = new List<GClass971.Class87>();
					int num = i - 1;
					while (num >= i - 10 && num >= 0 && list_0[num].enum10_0 == GClass971.Enum10.Circle)
					{
						list.Add(list_0[num]);
						num--;
					}
					if (list.Count > 0)
					{
						this.method_9(list, gstruct84_);
					}
				}
				class87_ = class2;
			}
		}
	}

	// Token: 0x0600354A RID: 13642 RVA: 0x00160F90 File Offset: 0x0015F190
	private static void smethod_4(GClass971.Class87 class87_0, GClass971.Class87 class87_1, GClass971.Class87 class87_2)
	{
		float num = 0f;
		if (class87_1 != null)
		{
			if (class87_1.enum10_0 == GClass971.Enum10.Slider)
			{
				num = class87_1.SliderRotation;
			}
			else
			{
				GStruct84 gstruct84_ = (class87_2 != null) ? class87_2.EndPosition : GClass971.gstruct84_0;
				GStruct84 gstruct = class87_1.gstruct84_0 - gstruct84_;
				num = GClass971.smethod_12(gstruct.Y, gstruct.X);
			}
		}
		float num2 = num + class87_0.float_0;
		GStruct84 gstruct2 = new GStruct84(class87_0.float_1 * GClass971.smethod_13(num2), class87_0.float_1 * GClass971.smethod_14(num2));
		GStruct84 gstruct84_2 = (class87_1 != null) ? class87_1.gstruct84_2 : GClass971.gstruct84_0;
		gstruct2 = GClass971.smethod_6(gstruct84_2, gstruct2, 0.5f);
		class87_0.gstruct84_1 = gstruct84_2 + gstruct2;
		if (class87_0.enum10_0 != GClass971.Enum10.Slider)
		{
			return;
		}
		num2 = GClass971.smethod_12(gstruct2.Y, gstruct2.X);
		GStruct84 gstruct3 = GClass971.smethod_1(class87_0);
		GStruct84 gstruct4 = GClass971.smethod_9(gstruct3, class87_0.float_2 + num2 - class87_0.SliderRotation);
		gstruct4 = GClass971.smethod_6(class87_0.gstruct84_1, gstruct4, 0.5f);
		float num3 = GClass971.smethod_12(gstruct4.Y, gstruct4.X) - GClass971.smethod_12(gstruct3.Y, gstruct3.X);
		if (Math.Abs(num3) > 0.001f)
		{
			GClass971.smethod_8(class87_0, num3);
		}
	}

	// Token: 0x0600354B RID: 13643 RVA: 0x001610D4 File Offset: 0x0015F2D4
	private GStruct84 method_7(GClass971.Class87 class87_0)
	{
		GStruct84 gstruct84_ = class87_0.gstruct84_1;
		class87_0.gstruct84_2 = (class87_0.gstruct84_1 = GClass971.smethod_5(class87_0.gstruct84_1, this.float_9));
		class87_0.gstruct84_0 = class87_0.gstruct84_1;
		return class87_0.gstruct84_1 - gstruct84_;
	}

	// Token: 0x0600354C RID: 13644 RVA: 0x00161120 File Offset: 0x0015F320
	private GStruct84 method_8(GClass971.Class87 class87_0)
	{
		float num;
		float num2;
		float num3;
		float num4;
		this.method_10(class87_0, out num, out num2, out num3, out num4);
		if (num3 < 0f || num4 < 0f)
		{
			float sliderRotation = class87_0.SliderRotation;
			float num5 = GClass971.smethod_10(class87_0.float_3, sliderRotation);
			float num6 = GClass971.smethod_10(class87_0.float_3 + 3.1415927f, sliderRotation);
			if (num5 < num6)
			{
				GClass971.smethod_8(class87_0, class87_0.float_3 - class87_0.SliderRotation);
			}
			else
			{
				GClass971.smethod_8(class87_0, class87_0.float_3 + 3.1415927f - class87_0.SliderRotation);
			}
			this.method_10(class87_0, out num, out num2, out num3, out num4);
		}
		GStruct84 gstruct84_ = class87_0.gstruct84_1;
		float num7 = (num3 < 0f) ? GClass971.smethod_11(num, 0f, 512f) : GClass971.smethod_11(gstruct84_.X, num, num + num3);
		float num8 = (num4 < 0f) ? GClass971.smethod_11(num2, 0f, 384f) : GClass971.smethod_11(gstruct84_.Y, num2, num2 + num4);
		class87_0.gstruct84_0 = (class87_0.gstruct84_1 = new GStruct84(num7, num8));
		class87_0.gstruct84_2 = class87_0.EndPosition;
		return class87_0.gstruct84_1 - gstruct84_;
	}

	// Token: 0x0600354D RID: 13645 RVA: 0x0016124C File Offset: 0x0015F44C
	private void method_9(List<GClass971.Class87> list_0, GStruct84 gstruct84_1)
	{
		for (int i = 0; i < list_0.Count; i++)
		{
			GClass971.Class87 @class = list_0[i];
			GStruct84 gstruct84_2 = @class.gstruct84_0 + gstruct84_1 * ((float)(list_0.Count - i) / (float)(list_0.Count + 1));
			@class.gstruct84_0 = GClass971.smethod_5(gstruct84_2, this.float_9);
		}
	}

	// Token: 0x0600354E RID: 13646 RVA: 0x001612A8 File Offset: 0x0015F4A8
	private void method_10(GClass971.Class87 class87_0, out float float_10, out float float_11, out float float_12, out float float_13)
	{
		float num = float.PositiveInfinity;
		float num2 = float.NegativeInfinity;
		float num3 = float.PositiveInfinity;
		float num4 = float.NegativeInfinity;
		foreach (GStruct84 gstruct in class87_0.class86_0.CalculatedPath)
		{
			num = Math.Min(num, gstruct.X);
			num2 = Math.Max(num2, gstruct.X);
			num3 = Math.Min(num3, gstruct.Y);
			num4 = Math.Max(num4, gstruct.Y);
		}
		num -= this.float_9;
		num3 -= this.float_9;
		num2 += this.float_9;
		num4 += this.float_9;
		float_10 = -num;
		float num5 = 512f - num2;
		float_11 = -num3;
		float num6 = 384f - num4;
		float_12 = num5 - float_10;
		float_13 = num6 - float_11;
	}

	// Token: 0x0600354F RID: 13647 RVA: 0x0002765D File Offset: 0x0002585D
	private static GStruct84 smethod_5(GStruct84 gstruct84_1, float float_10)
	{
		return new GStruct84(GClass971.smethod_11(gstruct84_1.X, float_10, 512f - float_10), GClass971.smethod_11(gstruct84_1.Y, float_10, 384f - float_10));
	}

	// Token: 0x06003550 RID: 13648 RVA: 0x0016139C File Offset: 0x0015F59C
	private static GStruct84 smethod_6(GStruct84 gstruct84_1, GStruct84 gstruct84_2, float float_10)
	{
		float num = 0f;
		if (gstruct84_1.X < GClass971.gstruct84_0.X)
		{
			num = Math.Max((192f - gstruct84_1.X) / 192f, num);
		}
		else
		{
			num = Math.Max((gstruct84_1.X - 320f) / 192f, num);
		}
		if (gstruct84_1.Y < GClass971.gstruct84_0.Y)
		{
			num = Math.Max((144f - gstruct84_1.Y) / 144f, num);
		}
		else
		{
			num = Math.Max((gstruct84_1.Y - 240f) / 144f, num);
		}
		return GClass971.smethod_7(gstruct84_2, GClass971.gstruct84_0 - gstruct84_1, Math.Min(1f, num * float_10));
	}

	// Token: 0x06003551 RID: 13649 RVA: 0x0016145C File Offset: 0x0015F65C
	private static GStruct84 smethod_7(GStruct84 gstruct84_1, GStruct84 gstruct84_2, float float_10)
	{
		float num = GClass971.smethod_12(gstruct84_1.Y, gstruct84_1.X);
		float num2;
		for (num2 = GClass971.smethod_12(gstruct84_2.Y, gstruct84_2.X) - num; num2 < -3.1415927f; num2 += 6.2831855f)
		{
		}
		while (num2 > 3.1415927f)
		{
			num2 -= 6.2831855f;
		}
		float float_11 = num + float_10 * num2;
		float num3 = gstruct84_1.Length();
		return new GStruct84(num3 * GClass971.smethod_13(float_11), num3 * GClass971.smethod_14(float_11));
	}

	// Token: 0x06003552 RID: 13650 RVA: 0x0002768A File Offset: 0x0002588A
	private static void smethod_8(GClass971.Class87 class87_0, float float_10)
	{
		class87_0.class86_0.method_1(float_10);
		class87_0.gclass972_0.list_0.Add(float_10);
	}

	// Token: 0x06003553 RID: 13651 RVA: 0x001614D8 File Offset: 0x0015F6D8
	private static GStruct84 smethod_9(GStruct84 gstruct84_1, float float_10)
	{
		float float_11 = GClass971.smethod_12(gstruct84_1.Y, gstruct84_1.X) + float_10;
		float num = gstruct84_1.Length();
		return new GStruct84(num * GClass971.smethod_13(float_11), num * GClass971.smethod_14(float_11));
	}

	// Token: 0x06003554 RID: 13652 RVA: 0x00161518 File Offset: 0x0015F718
	private static float smethod_10(float float_10, float float_11)
	{
		float num = Math.Abs(float_10 - float_11) % 6.2831855f;
		return Math.Min(num, 6.2831855f - num);
	}

	// Token: 0x06003555 RID: 13653 RVA: 0x000276A9 File Offset: 0x000258A9
	private static float smethod_11(float float_10, float float_11, float float_12)
	{
		if (float_10 < float_11)
		{
			return float_11;
		}
		if (float_10 <= float_12)
		{
			return float_10;
		}
		return float_12;
	}

	// Token: 0x06003556 RID: 13654 RVA: 0x000276B8 File Offset: 0x000258B8
	private static float smethod_12(float float_10, float float_11)
	{
		return (float)Math.Atan2((double)float_10, (double)float_11);
	}

	// Token: 0x06003557 RID: 13655 RVA: 0x000276C4 File Offset: 0x000258C4
	private static float smethod_13(float float_10)
	{
		return (float)Math.Cos((double)float_10);
	}

	// Token: 0x06003558 RID: 13656 RVA: 0x000276CE File Offset: 0x000258CE
	private static float smethod_14(float float_10)
	{
		return (float)Math.Sin((double)float_10);
	}

	// Token: 0x06003559 RID: 13657 RVA: 0x00161544 File Offset: 0x0015F744
	private static float smethod_15(GStruct84 gstruct84_1)
	{
		float num = gstruct84_1.X * gstruct84_1.X + gstruct84_1.Y * gstruct84_1.Y;
		float num2 = 0.5f * num;
		int num3 = BitConverter.ToInt32(BitConverter.GetBytes(num), 0);
		num3 = 1597463174 - (num3 >> 1);
		num = BitConverter.ToSingle(BitConverter.GetBytes(num3), 0);
		num *= 1.5f - num2 * num * num;
		return 1f / num;
	}

	// Token: 0x04002780 RID: 10112
	private const float float_0 = 512f;

	// Token: 0x04002781 RID: 10113
	private const float float_1 = 384f;

	// Token: 0x04002782 RID: 10114
	private const float float_2 = 0.375f;

	// Token: 0x04002783 RID: 10115
	private const float float_3 = 192f;

	// Token: 0x04002784 RID: 10116
	private const float float_4 = 144f;

	// Token: 0x04002785 RID: 10117
	private const int int_0 = 10;

	// Token: 0x04002786 RID: 10118
	private const float float_5 = 3.1415927f;

	// Token: 0x04002787 RID: 10119
	private const float float_6 = 10f;

	// Token: 0x04002788 RID: 10120
	private const float float_7 = 7f;

	// Token: 0x04002789 RID: 10121
	private static readonly GStruct84 gstruct84_0 = new GStruct84(256f, 192f);

	// Token: 0x0400278A RID: 10122
	public readonly GClass971.GClass972[] gclass972_0;

	// Token: 0x0400278B RID: 10123
	private readonly Random random_0;

	// Token: 0x0400278C RID: 10124
	private readonly float float_8;

	// Token: 0x0400278D RID: 10125
	private readonly float float_9;

	// Token: 0x02000710 RID: 1808
	[Attribute2]
	public sealed class GClass972
	{
		// Token: 0x0600355B RID: 13659 RVA: 0x001615B0 File Offset: 0x0015F7B0
		public GStruct84 method_0(GStruct84 gstruct84_1)
		{
			foreach (float num in this.list_0)
			{
				gstruct84_1 = (float.IsNaN(num) ? new GStruct84(-gstruct84_1.X, gstruct84_1.Y) : Class86.smethod_5(gstruct84_1, num));
			}
			return gstruct84_1;
		}

		// Token: 0x0400278E RID: 10126
		public GStruct84 gstruct84_0;

		// Token: 0x0400278F RID: 10127
		public readonly List<float> list_0 = new List<float>();

		// Token: 0x04002790 RID: 10128
		public int int_0;

		// Token: 0x04002791 RID: 10129
		public bool bool_0;
	}

	// Token: 0x02000711 RID: 1809
	[Attribute2]
	private enum Enum10
	{
		// Token: 0x04002793 RID: 10131
		Circle,
		// Token: 0x04002794 RID: 10132
		Slider,
		// Token: 0x04002795 RID: 10133
		Spinner
	}

	// Token: 0x02000712 RID: 1810
	[Attribute2]
	private sealed class Class87
	{
		// Token: 0x1700028A RID: 650
		// (get) Token: 0x0600355D RID: 13661 RVA: 0x00027701 File Offset: 0x00025901
		public GStruct84 CurrentEndVector
		{
			get
			{
				return this.class86_0.method_3(1.0);
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x0600355E RID: 13662 RVA: 0x00161624 File Offset: 0x0015F824
		public float SliderRotation
		{
			get
			{
				GStruct84 currentEndVector = this.CurrentEndVector;
				return GClass971.smethod_12(currentEndVector.Y, currentEndVector.X);
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x0600355F RID: 13663 RVA: 0x00027717 File Offset: 0x00025917
		public GStruct84 EndPosition
		{
			get
			{
				if (this.enum10_0 == GClass971.Enum10.Slider)
				{
					if (this.int_2 % 2 == 1)
					{
						return this.gstruct84_0 + this.CurrentEndVector;
					}
				}
				return this.gstruct84_0;
			}
		}

		// Token: 0x04002796 RID: 10134
		public GClass971.Enum10 enum10_0;

		// Token: 0x04002797 RID: 10135
		public int int_0;

		// Token: 0x04002798 RID: 10136
		public bool bool_0;

		// Token: 0x04002799 RID: 10137
		public int int_1;

		// Token: 0x0400279A RID: 10138
		public GClass971.GClass972 gclass972_0;

		// Token: 0x0400279B RID: 10139
		public GStruct84 gstruct84_0;

		// Token: 0x0400279C RID: 10140
		public Class86 class86_0;

		// Token: 0x0400279D RID: 10141
		public int int_2;

		// Token: 0x0400279E RID: 10142
		public float float_0;

		// Token: 0x0400279F RID: 10143
		public float float_1;

		// Token: 0x040027A0 RID: 10144
		public float float_2;

		// Token: 0x040027A1 RID: 10145
		public float float_3;

		// Token: 0x040027A2 RID: 10146
		public GStruct84 gstruct84_1;

		// Token: 0x040027A3 RID: 10147
		public GStruct84 gstruct84_2;
	}
}
