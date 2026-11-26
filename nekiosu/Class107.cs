using System;
using System.Collections.Generic;
using System.Globalization;

// Token: 0x020007DA RID: 2010
internal sealed class Class107
{
	// Token: 0x06003A5C RID: 14940 RVA: 0x0002A350 File Offset: 0x00028550
	private Class107(Class107.Struct10[] struct10_1, double? nullable_1)
	{
		this.struct10_0 = struct10_1;
		this.nullable_0 = nullable_1;
	}

	// Token: 0x06003A5D RID: 14941 RVA: 0x0002A366 File Offset: 0x00028566
	public static Class107 smethod_0(string string_0, int int_1, int int_2, double double_1, bool bool_0, bool bool_1)
	{
		return Class107.smethod_1(string_0, new GStruct84((float)int_1, (float)int_2), double_1, bool_0, bool_1);
	}

	// Token: 0x06003A5E RID: 14942 RVA: 0x00183DA8 File Offset: 0x00181FA8
	public static Class107 smethod_1(string string_0, GStruct84 gstruct84_0, double double_1, bool bool_0, bool bool_1)
	{
		string[] array = string_0.Split(new char[]
		{
			'|'
		});
		List<GStruct84> list = new List<GStruct84>(array.Length);
		List<KeyValuePair<Class107.Enum14, int>> list2 = new List<KeyValuePair<Class107.Enum14, int>>();
		List<int> list3 = new List<int>();
		foreach (string text in array)
		{
			if (text.Length != 0)
			{
				if (char.IsLetter(text[0]))
				{
					int item;
					list2.Add(new KeyValuePair<Class107.Enum14, int>(Class107.smethod_3(text, out item), list.Count));
					list3.Add(item);
					if (list.Count == 0)
					{
						list.Add(GStruct84.Zero);
					}
				}
				else
				{
					string[] array3 = text.Split(new char[]
					{
						':'
					});
					GStruct84 gstruct84_ = new GStruct84((float)((int)Class107.smethod_2(array3[0])), (float)((int)Class107.smethod_2(array3[1])));
					list.Add(Class107.smethod_7(gstruct84_, gstruct84_0));
				}
			}
		}
		List<Class107.Struct10> list4 = new List<Class107.Struct10>();
		for (int j = 0; j < list2.Count; j++)
		{
			int value = list2[j].Value;
			int num = (j < list2.Count - 1) ? list2[j + 1].Value : list.Count;
			GStruct84? nullable_ = (j >= list2.Count - 1 || num >= list.Count) ? null : new GStruct84?(list[num]);
			Class107.smethod_4(list2[j].Key, list3[j], list.GetRange(value, num - value), nullable_, list4);
		}
		Class107.Struct10[] array4 = list4.ToArray();
		for (int k = 0; k < array4.Length; k++)
		{
			if (bool_0)
			{
				array4[k].gstruct84_0.X = -array4[k].gstruct84_0.X;
			}
			if (bool_1)
			{
				array4[k].gstruct84_0.Y = -array4[k].gstruct84_0.Y;
			}
		}
		double? nullable_2 = (double_1 > 0.0) ? new double?(Math.Max(0.0, double_1)) : null;
		return new Class107(array4, nullable_2);
	}

	// Token: 0x06003A5F RID: 14943 RVA: 0x0002759A File Offset: 0x0002579A
	private static float smethod_2(string string_0)
	{
		return float.Parse(string_0.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture);
	}

	// Token: 0x06003A60 RID: 14944 RVA: 0x0015F374 File Offset: 0x0015D574
	private static Class107.Enum14 smethod_3(string string_0, out int int_1)
	{
		int_1 = 0;
		char c = string_0[0];
		if (c == 'B')
		{
			int num;
			if (string_0.Length > 1 && int.TryParse(string_0.Substring(1), out num) && num > 0)
			{
				int_1 = num;
			}
			return Class107.Enum14.BSpline;
		}
		if (c == 'L')
		{
			return Class107.Enum14.Linear;
		}
		if (c != 'P')
		{
			return Class107.Enum14.Catmull;
		}
		return Class107.Enum14.PerfectCurve;
	}

	// Token: 0x06003A61 RID: 14945 RVA: 0x00183FF4 File Offset: 0x001821F4
	private static void smethod_4(Class107.Enum14 enum14_0, int int_1, List<GStruct84> list_2, GStruct84? nullable_1, List<Class107.Struct10> list_3)
	{
		if (list_2.Count == 0)
		{
			return;
		}
		Class107.Struct10[] array = new Class107.Struct10[list_2.Count];
		for (int i = 0; i < list_2.Count; i++)
		{
			array[i].gstruct84_0 = list_2[i];
		}
		if (enum14_0 == Class107.Enum14.PerfectCurve)
		{
			int num = ((nullable_1 != null) > false) ? 1 : 0;
			if (array.Length + num != 3)
			{
				enum14_0 = Class107.Enum14.BSpline;
				int_1 = 0;
			}
			else if (Class107.smethod_5(list_2[0], list_2[1], nullable_1 ?? list_2[2]))
			{
				enum14_0 = Class107.Enum14.Linear;
			}
		}
		array[0].enum14_0 = enum14_0;
		array[0].int_0 = int_1;
		int num2 = 0;
		int num3 = 0;
		while (++num3 < array.Length)
		{
			if (!(array[num3].gstruct84_0 != array[num3 - 1].gstruct84_0) && (enum14_0 != Class107.Enum14.Catmull || num3 <= 1) && num3 != array.Length - 1)
			{
				array[num3 - 1].enum14_0 = enum14_0;
				array[num3 - 1].int_0 = int_1;
				for (int j = num2; j < num3; j++)
				{
					list_3.Add(array[j]);
				}
				num2 = num3 + 1;
			}
		}
		for (int k = num2; k < num3; k++)
		{
			list_3.Add(array[k]);
		}
	}

	// Token: 0x06003A62 RID: 14946 RVA: 0x0002A37C File Offset: 0x0002857C
	private static bool smethod_5(GStruct84 gstruct84_0, GStruct84 gstruct84_1, GStruct84 gstruct84_2)
	{
		return Math.Abs(Class107.smethod_12(gstruct84_0, gstruct84_1, gstruct84_2)) <= 0.001f;
	}

	// Token: 0x06003A63 RID: 14947 RVA: 0x0002A395 File Offset: 0x00028595
	private static GStruct84 smethod_6(GStruct84 gstruct84_0, GStruct84 gstruct84_1)
	{
		return new GStruct84(gstruct84_0.X + gstruct84_1.X, gstruct84_0.Y + gstruct84_1.Y);
	}

	// Token: 0x06003A64 RID: 14948 RVA: 0x0002A3B8 File Offset: 0x000285B8
	private static GStruct84 smethod_7(GStruct84 gstruct84_0, GStruct84 gstruct84_1)
	{
		return new GStruct84(gstruct84_0.X - gstruct84_1.X, gstruct84_0.Y - gstruct84_1.Y);
	}

	// Token: 0x06003A65 RID: 14949 RVA: 0x0002A3DB File Offset: 0x000285DB
	private static GStruct84 smethod_8(GStruct84 gstruct84_0, float float_3)
	{
		return new GStruct84(gstruct84_0.X * float_3, gstruct84_0.Y * float_3);
	}

	// Token: 0x06003A66 RID: 14950 RVA: 0x0002A3F4 File Offset: 0x000285F4
	private static GStruct84 smethod_9(GStruct84 gstruct84_0, float float_3)
	{
		return new GStruct84(gstruct84_0.X / float_3, gstruct84_0.Y / float_3);
	}

	// Token: 0x06003A67 RID: 14951 RVA: 0x0002A40D File Offset: 0x0002860D
	private static float smethod_10(GStruct84 gstruct84_0)
	{
		return gstruct84_0.X * gstruct84_0.X + gstruct84_0.Y * gstruct84_0.Y;
	}

	// Token: 0x06003A68 RID: 14952 RVA: 0x0002A42D File Offset: 0x0002862D
	private static float Length(GStruct84 gstruct84_0)
	{
		return (float)Math.Sqrt((double)Class107.smethod_10(gstruct84_0));
	}

	// Token: 0x06003A69 RID: 14953 RVA: 0x0002A43C File Offset: 0x0002863C
	private static float smethod_11(GStruct84 gstruct84_0, GStruct84 gstruct84_1)
	{
		return gstruct84_0.X * gstruct84_1.X + gstruct84_0.Y * gstruct84_1.Y;
	}

	// Token: 0x06003A6A RID: 14954 RVA: 0x0002A45C File Offset: 0x0002865C
	private static float smethod_12(GStruct84 gstruct84_0, GStruct84 gstruct84_1, GStruct84 gstruct84_2)
	{
		return (gstruct84_1.Y - gstruct84_0.Y) * (gstruct84_2.X - gstruct84_0.X) - (gstruct84_1.X - gstruct84_0.X) * (gstruct84_2.Y - gstruct84_0.Y);
	}

	// Token: 0x06003A6B RID: 14955 RVA: 0x0018414C File Offset: 0x0018234C
	public void method_0()
	{
		for (int i = 0; i < this.struct10_0.Length; i++)
		{
			this.struct10_0[i].gstruct84_0 = new GStruct84(-this.struct10_0[i].gstruct84_0.X, this.struct10_0[i].gstruct84_0.Y);
		}
		this.method_2();
	}

	// Token: 0x06003A6C RID: 14956 RVA: 0x001841B8 File Offset: 0x001823B8
	public void method_1(float float_3)
	{
		for (int i = 0; i < this.struct10_0.Length; i++)
		{
			this.struct10_0[i].gstruct84_0 = Class107.smethod_13(this.struct10_0[i].gstruct84_0, float_3);
		}
		this.method_2();
	}

	// Token: 0x06003A6D RID: 14957 RVA: 0x00184208 File Offset: 0x00182408
	public static GStruct84 smethod_13(GStruct84 gstruct84_0, float float_3)
	{
		float num = (float)Math.Atan2((double)gstruct84_0.Y, (double)gstruct84_0.X) + float_3;
		float num2 = Class107.Length(gstruct84_0);
		return new GStruct84(num2 * (float)Math.Cos((double)num), num2 * (float)Math.Sin((double)num));
	}

	// Token: 0x06003A6E RID: 14958 RVA: 0x0002A49C File Offset: 0x0002869C
	private void method_2()
	{
		this.list_0 = null;
		this.list_1 = null;
	}

	// Token: 0x170002A1 RID: 673
	// (get) Token: 0x06003A6F RID: 14959 RVA: 0x0002A4AC File Offset: 0x000286AC
	public List<GStruct84> CalculatedPath
	{
		get
		{
			this.method_4();
			return this.list_0;
		}
	}

	// Token: 0x170002A2 RID: 674
	// (get) Token: 0x06003A70 RID: 14960 RVA: 0x0002A4BA File Offset: 0x000286BA
	public double Distance
	{
		get
		{
			this.method_4();
			if (this.list_1.Count != 0)
			{
				return this.list_1[this.list_1.Count - 1];
			}
			return 0.0;
		}
	}

	// Token: 0x170002A3 RID: 675
	// (get) Token: 0x06003A71 RID: 14961 RVA: 0x0002A4F1 File Offset: 0x000286F1
	public float LastControlPointX
	{
		get
		{
			if (this.struct10_0.Length != 0)
			{
				return this.struct10_0[this.struct10_0.Length - 1].gstruct84_0.X;
			}
			return 0f;
		}
	}

	// Token: 0x06003A72 RID: 14962 RVA: 0x00184250 File Offset: 0x00182450
	public GStruct84 method_3(double double_1)
	{
		this.method_4();
		double double_2 = Math.Max(0.0, Math.Min(1.0, double_1)) * this.Distance;
		return this.method_8(this.method_7(double_2), double_2);
	}

	// Token: 0x06003A73 RID: 14963 RVA: 0x0002A521 File Offset: 0x00028721
	private void method_4()
	{
		if (this.list_0 != null)
		{
			return;
		}
		this.list_0 = new List<GStruct84>();
		this.list_1 = new List<double>();
		this.method_5();
		this.method_6();
	}

	// Token: 0x06003A74 RID: 14964 RVA: 0x00184298 File Offset: 0x00182498
	private void method_5()
	{
		if (this.struct10_0.Length == 0)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < this.struct10_0.Length; i++)
		{
			if (this.struct10_0[i].enum14_0 != Class107.Enum14.None || i >= this.struct10_0.Length - 1)
			{
				int num2 = i - num + 1;
				GStruct84[] array = new GStruct84[num2];
				for (int j = 0; j < num2; j++)
				{
					array[j] = this.struct10_0[num + j].gstruct84_0;
				}
				Class107.Enum14 enum14_ = (this.struct10_0[num].enum14_0 == Class107.Enum14.None) ? Class107.Enum14.Linear : this.struct10_0[num].enum14_0;
				if (array.Length == 1)
				{
					this.list_0.Add(array[0]);
				}
				else if (array.Length > 1)
				{
					List<GStruct84> list = Class107.smethod_14(array, enum14_, this.struct10_0[num].int_0);
					for (int k = ((this.list_0.Count > 0 && list.Count > 0 && this.list_0[this.list_0.Count - 1] == list[0]) > false) ? 1 : 0; k < list.Count; k++)
					{
						this.list_0.Add(list[k]);
					}
				}
				num = i;
			}
		}
	}

	// Token: 0x06003A75 RID: 14965 RVA: 0x00184400 File Offset: 0x00182600
	private static List<GStruct84> smethod_14(GStruct84[] gstruct84_0, Class107.Enum14 enum14_0, int int_1)
	{
		switch (enum14_0)
		{
		case Class107.Enum14.Linear:
			return new List<GStruct84>(gstruct84_0);
		case Class107.Enum14.PerfectCurve:
		{
			double num;
			double num2;
			double num3;
			float num4;
			GStruct84 gstruct;
			if (gstruct84_0.Length == 3 && Class107.smethod_24(gstruct84_0, out num, out num2, out num3, out num4, out gstruct) && ((2f * num4 <= 0.1f) ? 2 : Math.Max(2, (int)Math.Ceiling(num2 / (2.0 * Math.Acos((double)(1f - 0.1f / num4)))))) < 1000)
			{
				List<GStruct84> list = Class107.smethod_23(gstruct84_0);
				if (list.Count > 0)
				{
					return list;
				}
			}
			break;
		}
		case Class107.Enum14.Catmull:
			return Class107.smethod_20(gstruct84_0);
		}
		return Class107.smethod_15(gstruct84_0, (int_1 > 0) ? int_1 : gstruct84_0.Length);
	}

	// Token: 0x06003A76 RID: 14966 RVA: 0x001844B4 File Offset: 0x001826B4
	private void method_6()
	{
		double num = 0.0;
		this.list_1.Add(0.0);
		for (int i = 0; i < this.list_0.Count - 1; i++)
		{
			GStruct84 gstruct84_ = Class107.smethod_7(this.list_0[i + 1], this.list_0[i]);
			num += (double)Class107.Length(gstruct84_);
			this.list_1.Add(num);
		}
		if (this.nullable_0 != null && num != this.nullable_0.Value)
		{
			double value = this.nullable_0.Value;
			if (this.list_0.Count >= 2 && this.list_0[this.list_0.Count - 1] == this.list_0[this.list_0.Count - 2] && value > num)
			{
				this.list_1.Add(num);
				return;
			}
			this.list_1.RemoveAt(this.list_1.Count - 1);
			int num2 = this.list_0.Count - 1;
			if (num > value)
			{
				while (this.list_1.Count > 0 && this.list_1[this.list_1.Count - 1] >= value)
				{
					this.list_1.RemoveAt(this.list_1.Count - 1);
					this.list_0.RemoveAt(num2--);
				}
			}
			if (num2 <= 0)
			{
				this.list_1.Add(0.0);
				return;
			}
			GStruct84 gstruct84_2 = Class107.smethod_7(this.list_0[num2], this.list_0[num2 - 1]);
			gstruct84_2 = Class107.smethod_8(gstruct84_2, 1f / Class107.Length(gstruct84_2));
			this.list_0[num2] = Class107.smethod_6(this.list_0[num2 - 1], Class107.smethod_8(gstruct84_2, (float)(value - this.list_1[this.list_1.Count - 1])));
			this.list_1.Add(value);
		}
	}

	// Token: 0x06003A77 RID: 14967 RVA: 0x001846D4 File Offset: 0x001828D4
	private int method_7(double double_1)
	{
		int num = this.list_1.BinarySearch(double_1);
		if (num >= 0)
		{
			return num;
		}
		return ~num;
	}

	// Token: 0x06003A78 RID: 14968 RVA: 0x001846F8 File Offset: 0x001828F8
	private GStruct84 method_8(int int_1, double double_1)
	{
		if (this.list_0.Count == 0)
		{
			return GStruct84.Zero;
		}
		if (int_1 <= 0)
		{
			return this.list_0[0];
		}
		if (int_1 >= this.list_0.Count)
		{
			return this.list_0[this.list_0.Count - 1];
		}
		GStruct84 gstruct = this.list_0[int_1 - 1];
		GStruct84 gstruct84_ = this.list_0[int_1];
		double num = this.list_1[int_1 - 1];
		double num2 = this.list_1[int_1];
		if (Math.Abs(num - num2) <= 1E-07)
		{
			return gstruct;
		}
		double num3 = (double_1 - num) / (num2 - num);
		return Class107.smethod_6(gstruct, Class107.smethod_8(Class107.smethod_7(gstruct84_, gstruct), (float)num3));
	}

	// Token: 0x06003A79 RID: 14969 RVA: 0x001847BC File Offset: 0x001829BC
	private static List<GStruct84> smethod_15(GStruct84[] gstruct84_0, int int_1)
	{
		if (gstruct84_0.Length >= 2)
		{
			int_1 = Math.Min(int_1, gstruct84_0.Length - 1);
			List<GStruct84> list = new List<GStruct84>();
			int num = gstruct84_0.Length - 1;
			Stack<GStruct84[]> stack = Class107.smethod_16(gstruct84_0, ref int_1);
			Stack<GStruct84[]> stack2 = new Stack<GStruct84[]>();
			GStruct84[] array = new GStruct84[int_1 + 1];
			GStruct84[] array2 = new GStruct84[int_1 * 2 + 1];
			GStruct84[] array3 = array2;
			while (stack.Count > 0)
			{
				GStruct84[] array4 = stack.Pop();
				if (Class107.smethod_17(array4))
				{
					Class107.smethod_19(array4, list, array, array2, int_1 + 1);
					stack2.Push(array4);
				}
				else
				{
					GStruct84[] array5 = (stack2.Count > 0) ? stack2.Pop() : new GStruct84[int_1 + 1];
					Class107.smethod_18(array4, array3, array5, array, int_1 + 1);
					for (int i = 0; i < int_1 + 1; i++)
					{
						array4[i] = array3[i];
					}
					stack.Push(array5);
					stack.Push(array4);
				}
			}
			list.Add(gstruct84_0[num]);
			return list;
		}
		if (gstruct84_0.Length != 0)
		{
			return new List<GStruct84>
			{
				gstruct84_0[0]
			};
		}
		return new List<GStruct84>();
	}

	// Token: 0x06003A7A RID: 14970 RVA: 0x001848D8 File Offset: 0x00182AD8
	private static Stack<GStruct84[]> smethod_16(GStruct84[] gstruct84_0, ref int int_1)
	{
		Stack<GStruct84[]> stack = new Stack<GStruct84[]>();
		int_1 = Math.Min(int_1, gstruct84_0.Length - 1);
		int num = gstruct84_0.Length - 1;
		GStruct84[] array = (GStruct84[])gstruct84_0.Clone();
		if (int_1 == num)
		{
			stack.Push(array);
			return stack;
		}
		for (int i = 0; i < num - int_1; i++)
		{
			GStruct84[] array2 = new GStruct84[int_1 + 1];
			array2[0] = array[i];
			for (int j = 0; j < int_1 - 1; j++)
			{
				array2[j + 1] = array[i + 1];
				for (int k = 1; k < int_1 - j; k++)
				{
					int num2 = Math.Min(k, num - int_1 - i);
					array[i + k] = Class107.smethod_9(Class107.smethod_6(Class107.smethod_8(array[i + k], (float)num2), array[i + k + 1]), (float)(num2 + 1));
				}
			}
			array2[int_1] = array[i + 1];
			stack.Push(array2);
		}
		GStruct84[] array3 = new GStruct84[array.Length - (num - int_1)];
		Array.Copy(array, num - int_1, array3, 0, array3.Length);
		stack.Push(array3);
		return new Stack<GStruct84[]>(stack);
	}

	// Token: 0x06003A7B RID: 14971 RVA: 0x00184A1C File Offset: 0x00182C1C
	private static bool smethod_17(GStruct84[] gstruct84_0)
	{
		for (int i = 1; i < gstruct84_0.Length - 1; i++)
		{
			if (Class107.smethod_10(Class107.smethod_6(Class107.smethod_7(gstruct84_0[i - 1], Class107.smethod_8(gstruct84_0[i], 2f)), gstruct84_0[i + 1])) > 0.25f)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06003A7C RID: 14972 RVA: 0x00184A78 File Offset: 0x00182C78
	private static void smethod_18(GStruct84[] gstruct84_0, GStruct84[] gstruct84_1, GStruct84[] gstruct84_2, GStruct84[] gstruct84_3, int int_1)
	{
		for (int i = 0; i < int_1; i++)
		{
			gstruct84_3[i] = gstruct84_0[i];
		}
		for (int j = 0; j < int_1; j++)
		{
			gstruct84_1[j] = gstruct84_3[0];
			gstruct84_2[int_1 - j - 1] = gstruct84_3[int_1 - j - 1];
			for (int k = 0; k < int_1 - j - 1; k++)
			{
				gstruct84_3[k] = Class107.smethod_9(Class107.smethod_6(gstruct84_3[k], gstruct84_3[k + 1]), 2f);
			}
		}
	}

	// Token: 0x06003A7D RID: 14973 RVA: 0x00184B0C File Offset: 0x00182D0C
	private static void smethod_19(GStruct84[] gstruct84_0, List<GStruct84> list_2, GStruct84[] gstruct84_1, GStruct84[] gstruct84_2, int int_1)
	{
		Class107.smethod_18(gstruct84_0, gstruct84_2, gstruct84_1, gstruct84_1, int_1);
		for (int i = 0; i < int_1 - 1; i++)
		{
			gstruct84_2[int_1 + i] = gstruct84_1[i + 1];
		}
		list_2.Add(gstruct84_0[0]);
		for (int j = 1; j < int_1 - 1; j++)
		{
			int num = 2 * j;
			GStruct84 item = Class107.smethod_8(Class107.smethod_6(Class107.smethod_6(gstruct84_2[num - 1], Class107.smethod_8(gstruct84_2[num], 2f)), gstruct84_2[num + 1]), 0.25f);
			list_2.Add(item);
		}
	}

	// Token: 0x06003A7E RID: 14974 RVA: 0x00184BB0 File Offset: 0x00182DB0
	private static List<GStruct84> smethod_20(GStruct84[] gstruct84_0)
	{
		List<GStruct84> list = new List<GStruct84>((gstruct84_0.Length - 1) * 50 * 2);
		for (int i = 0; i < gstruct84_0.Length - 1; i++)
		{
			GStruct84 gstruct = (i > 0) ? gstruct84_0[i - 1] : gstruct84_0[i];
			GStruct84 gstruct2 = gstruct84_0[i];
			GStruct84 gstruct3 = (i < gstruct84_0.Length - 1) ? gstruct84_0[i + 1] : Class107.smethod_7(Class107.smethod_6(gstruct2, gstruct2), gstruct);
			GStruct84 gstruct84_ = (i < gstruct84_0.Length - 2) ? gstruct84_0[i + 2] : Class107.smethod_7(Class107.smethod_6(gstruct3, gstruct3), gstruct2);
			for (int j = 0; j < 50; j++)
			{
				list.Add(Class107.smethod_21(gstruct, gstruct2, gstruct3, gstruct84_, (float)j / 50f));
				list.Add(Class107.smethod_21(gstruct, gstruct2, gstruct3, gstruct84_, (float)(j + 1) / 50f));
			}
		}
		return list;
	}

	// Token: 0x06003A7F RID: 14975 RVA: 0x00184C94 File Offset: 0x00182E94
	private static GStruct84 smethod_21(GStruct84 gstruct84_0, GStruct84 gstruct84_1, GStruct84 gstruct84_2, GStruct84 gstruct84_3, float float_3)
	{
		float num = float_3 * float_3;
		float float_4 = float_3 * num;
		GStruct84 result;
		result.X = Class107.smethod_22(gstruct84_0.X, gstruct84_1.X, gstruct84_2.X, gstruct84_3.X, float_3, num, float_4);
		result.Y = Class107.smethod_22(gstruct84_0.Y, gstruct84_1.Y, gstruct84_2.Y, gstruct84_3.Y, float_3, num, float_4);
		return result;
	}

	// Token: 0x06003A80 RID: 14976 RVA: 0x00184D00 File Offset: 0x00182F00
	private static float smethod_22(float float_3, float float_4, float float_5, float float_6, float float_7, float float_8, float float_9)
	{
		float num = 2f * float_4;
		float num2 = (-float_3 + float_5) * float_7;
		float num3 = (2f * float_3 - 5f * float_4 + 4f * float_5 - float_6) * float_8;
		float num4 = (-float_3 + 3f * float_4 - 3f * float_5 + float_6) * float_9;
		return 0.5f * (num + num2 + num3 + num4);
	}

	// Token: 0x06003A81 RID: 14977 RVA: 0x00184D74 File Offset: 0x00182F74
	private static List<GStruct84> smethod_23(GStruct84[] gstruct84_0)
	{
		double num;
		double num2;
		double num3;
		float num4;
		GStruct84 gstruct84_;
		if (!Class107.smethod_24(gstruct84_0, out num, out num2, out num3, out num4, out gstruct84_))
		{
			return Class107.smethod_15(gstruct84_0, Math.Max(1, gstruct84_0.Length - 1));
		}
		int num5 = (2f * num4 <= 0.1f) ? 2 : Math.Max(2, (int)Math.Ceiling(num2 / (2.0 * Math.Acos((double)(1f - 0.1f / num4)))));
		List<GStruct84> list = new List<GStruct84>(num5);
		for (int i = 0; i < num5; i++)
		{
			double num6 = (double)i / (double)(num5 - 1);
			double num7 = num + num3 * num6 * num2;
			GStruct84 gstruct84_2 = Class107.smethod_8(new GStruct84((float)Math.Cos(num7), (float)Math.Sin(num7)), num4);
			list.Add(Class107.smethod_6(gstruct84_, gstruct84_2));
		}
		return list;
	}

	// Token: 0x06003A82 RID: 14978 RVA: 0x00184E44 File Offset: 0x00183044
	private static bool smethod_24(GStruct84[] gstruct84_0, out double double_1, out double double_2, out double double_3, out float float_3, out GStruct84 gstruct84_1)
	{
		GStruct84 gstruct = gstruct84_0[0];
		GStruct84 gstruct2 = gstruct84_0[1];
		GStruct84 gstruct3 = gstruct84_0[2];
		double_1 = 0.0;
		double_2 = 0.0;
		double_3 = 0.0;
		float_3 = 0f;
		gstruct84_1 = GStruct84.Zero;
		if (Math.Abs(Class107.smethod_12(gstruct, gstruct2, gstruct3)) <= 0.001f)
		{
			return false;
		}
		float float_4 = 2f * (gstruct.X * Class107.smethod_7(gstruct2, gstruct3).Y + gstruct2.X * Class107.smethod_7(gstruct3, gstruct).Y + gstruct3.X * Class107.smethod_7(gstruct, gstruct2).Y);
		float num = Class107.smethod_10(gstruct);
		float num2 = Class107.smethod_10(gstruct2);
		float num3 = Class107.smethod_10(gstruct3);
		float num4 = num * Class107.smethod_7(gstruct2, gstruct3).Y + num2 * Class107.smethod_7(gstruct3, gstruct).Y + num3 * Class107.smethod_7(gstruct, gstruct2).Y;
		float num5 = num * Class107.smethod_7(gstruct3, gstruct2).X + num2 * Class107.smethod_7(gstruct, gstruct3).X + num3 * Class107.smethod_7(gstruct2, gstruct).X;
		gstruct84_1 = Class107.smethod_9(new GStruct84(num4, num5), float_4);
		GStruct84 gstruct4 = Class107.smethod_7(gstruct, gstruct84_1);
		GStruct84 gstruct5 = Class107.smethod_7(gstruct3, gstruct84_1);
		float_3 = Class107.Length(gstruct4);
		double_1 = Math.Atan2((double)gstruct4.Y, (double)gstruct4.X);
		double num6;
		for (num6 = Math.Atan2((double)gstruct5.Y, (double)gstruct5.X); num6 < double_1; num6 += 6.283185307179586)
		{
		}
		double_3 = 1.0;
		double_2 = num6 - double_1;
		GStruct84 gstruct6 = Class107.smethod_7(gstruct3, gstruct);
		gstruct6 = new GStruct84(gstruct6.Y, -gstruct6.X);
		if (Class107.smethod_11(gstruct6, Class107.smethod_7(gstruct2, gstruct)) < 0f)
		{
			double_3 = -double_3;
			double_2 = 6.283185307179586 - double_2;
		}
		return true;
	}

	// Token: 0x04002B0B RID: 11019
	private const float float_0 = 0.25f;

	// Token: 0x04002B0C RID: 11020
	private const int int_0 = 50;

	// Token: 0x04002B0D RID: 11021
	private const float float_1 = 0.1f;

	// Token: 0x04002B0E RID: 11022
	private const float float_2 = 0.001f;

	// Token: 0x04002B0F RID: 11023
	private const double double_0 = 1E-07;

	// Token: 0x04002B10 RID: 11024
	private readonly Class107.Struct10[] struct10_0;

	// Token: 0x04002B11 RID: 11025
	private readonly double? nullable_0;

	// Token: 0x04002B12 RID: 11026
	private List<GStruct84> list_0;

	// Token: 0x04002B13 RID: 11027
	private List<double> list_1;

	// Token: 0x020007DB RID: 2011
	private enum Enum14
	{
		// Token: 0x04002B15 RID: 11029
		None,
		// Token: 0x04002B16 RID: 11030
		Linear,
		// Token: 0x04002B17 RID: 11031
		PerfectCurve,
		// Token: 0x04002B18 RID: 11032
		Catmull,
		// Token: 0x04002B19 RID: 11033
		BSpline
	}

	// Token: 0x020007DC RID: 2012
	private struct Struct10
	{
		// Token: 0x04002B1A RID: 11034
		public GStruct84 gstruct84_0;

		// Token: 0x04002B1B RID: 11035
		public Class107.Enum14 enum14_0;

		// Token: 0x04002B1C RID: 11036
		public int int_0;
	}
}
