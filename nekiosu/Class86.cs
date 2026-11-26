using System;
using System.Collections.Generic;
using System.Globalization;

// Token: 0x0200070C RID: 1804
[Attribute2]
internal sealed class Class86
{
	// Token: 0x06003522 RID: 13602 RVA: 0x00027584 File Offset: 0x00025784
	private Class86(Class86.Struct4[] struct4_1, double? nullable_1)
	{
		this.struct4_0 = struct4_1;
		this.nullable_0 = nullable_1;
	}

	// Token: 0x06003523 RID: 13603 RVA: 0x0015F11C File Offset: 0x0015D31C
	public static Class86 smethod_0(string string_0, int int_1, int int_2, double double_1, bool bool_0, bool bool_1)
	{
		GStruct84 gstruct84_ = new GStruct84((float)int_1, (float)int_2);
		string[] array = string_0.Split(new char[]
		{
			'|'
		});
		List<GStruct84> list = new List<GStruct84>(array.Length);
		List<KeyValuePair<Class86.Enum9, int>> list2 = new List<KeyValuePair<Class86.Enum9, int>>();
		List<int> list3 = new List<int>();
		foreach (string text in array)
		{
			if (text.Length != 0)
			{
				if (char.IsLetter(text[0]))
				{
					int item;
					list2.Add(new KeyValuePair<Class86.Enum9, int>(Class86.smethod_2(text, out item), list.Count));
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
					GStruct84 gstruct84_2 = new GStruct84((float)((int)Class86.smethod_1(array3[0])), (float)((int)Class86.smethod_1(array3[1])));
					list.Add(gstruct84_2 - gstruct84_);
				}
			}
		}
		List<Class86.Struct4> list4 = new List<Class86.Struct4>();
		for (int j = 0; j < list2.Count; j++)
		{
			int value = list2[j].Value;
			int num = (j < list2.Count - 1) ? list2[j + 1].Value : list.Count;
			GStruct84? nullable_ = (j >= list2.Count - 1 || num >= list.Count) ? null : new GStruct84?(list[num]);
			Class86.smethod_3(list2[j].Key, list3[j], list.GetRange(value, num - value), nullable_, list4);
		}
		Class86.Struct4[] array4 = list4.ToArray();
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
		return new Class86(array4, nullable_2);
	}

	// Token: 0x06003524 RID: 13604 RVA: 0x0002759A File Offset: 0x0002579A
	private static float smethod_1(string string_0)
	{
		return float.Parse(string_0.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture);
	}

	// Token: 0x06003525 RID: 13605 RVA: 0x0015F374 File Offset: 0x0015D574
	private static Class86.Enum9 smethod_2(string string_0, out int int_1)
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
			return Class86.Enum9.BSpline;
		}
		if (c == 'L')
		{
			return Class86.Enum9.Linear;
		}
		if (c != 'P')
		{
			return Class86.Enum9.Catmull;
		}
		return Class86.Enum9.PerfectCurve;
	}

	// Token: 0x06003526 RID: 13606 RVA: 0x0015F3C4 File Offset: 0x0015D5C4
	private static void smethod_3(Class86.Enum9 enum9_0, int int_1, List<GStruct84> list_2, GStruct84? nullable_1, List<Class86.Struct4> list_3)
	{
		if (list_2.Count == 0)
		{
			return;
		}
		Class86.Struct4[] array = new Class86.Struct4[list_2.Count];
		for (int i = 0; i < list_2.Count; i++)
		{
			array[i].gstruct84_0 = list_2[i];
		}
		if (enum9_0 == Class86.Enum9.PerfectCurve)
		{
			int num = ((nullable_1 != null) > false) ? 1 : 0;
			if (array.Length + num != 3)
			{
				enum9_0 = Class86.Enum9.BSpline;
				int_1 = 0;
			}
			else if (Class86.smethod_4(list_2[0], list_2[1], nullable_1 ?? list_2[2]))
			{
				enum9_0 = Class86.Enum9.Linear;
			}
		}
		array[0].enum9_0 = enum9_0;
		array[0].int_0 = int_1;
		int num2 = 0;
		int num3 = 0;
		while (++num3 < array.Length)
		{
			if (!(array[num3].gstruct84_0 != array[num3 - 1].gstruct84_0) && (enum9_0 != Class86.Enum9.Catmull || num3 <= 1) && num3 != array.Length - 1)
			{
				array[num3 - 1].enum9_0 = enum9_0;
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

	// Token: 0x06003527 RID: 13607 RVA: 0x0015F51C File Offset: 0x0015D71C
	private static bool smethod_4(GStruct84 gstruct84_0, GStruct84 gstruct84_1, GStruct84 gstruct84_2)
	{
		return Math.Abs((gstruct84_1.Y - gstruct84_0.Y) * (gstruct84_2.X - gstruct84_0.X) - (gstruct84_1.X - gstruct84_0.X) * (gstruct84_2.Y - gstruct84_0.Y)) <= 0.001f;
	}

	// Token: 0x06003528 RID: 13608 RVA: 0x0015F570 File Offset: 0x0015D770
	public void method_0()
	{
		for (int i = 0; i < this.struct4_0.Length; i++)
		{
			this.struct4_0[i].gstruct84_0 = new GStruct84(-this.struct4_0[i].gstruct84_0.X, this.struct4_0[i].gstruct84_0.Y);
		}
		this.method_2();
	}

	// Token: 0x06003529 RID: 13609 RVA: 0x0015F5DC File Offset: 0x0015D7DC
	public void method_1(float float_3)
	{
		for (int i = 0; i < this.struct4_0.Length; i++)
		{
			this.struct4_0[i].gstruct84_0 = Class86.smethod_5(this.struct4_0[i].gstruct84_0, float_3);
		}
		this.method_2();
	}

	// Token: 0x0600352A RID: 13610 RVA: 0x0015F62C File Offset: 0x0015D82C
	public static GStruct84 smethod_5(GStruct84 gstruct84_0, float float_3)
	{
		float num = (float)Math.Atan2((double)gstruct84_0.Y, (double)gstruct84_0.X) + float_3;
		float num2 = gstruct84_0.Length();
		return new GStruct84(num2 * (float)Math.Cos((double)num), num2 * (float)Math.Sin((double)num));
	}

	// Token: 0x0600352B RID: 13611 RVA: 0x000275B1 File Offset: 0x000257B1
	private void method_2()
	{
		this.list_0 = null;
		this.list_1 = null;
	}

	// Token: 0x17000288 RID: 648
	// (get) Token: 0x0600352C RID: 13612 RVA: 0x000275C1 File Offset: 0x000257C1
	public List<GStruct84> CalculatedPath
	{
		get
		{
			this.method_4();
			return this.list_0;
		}
	}

	// Token: 0x17000289 RID: 649
	// (get) Token: 0x0600352D RID: 13613 RVA: 0x000275CF File Offset: 0x000257CF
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

	// Token: 0x0600352E RID: 13614 RVA: 0x0015F674 File Offset: 0x0015D874
	public GStruct84 method_3(double double_1)
	{
		this.method_4();
		double double_2 = Math.Max(0.0, Math.Min(1.0, double_1)) * this.Distance;
		return this.method_8(this.method_7(double_2), double_2);
	}

	// Token: 0x0600352F RID: 13615 RVA: 0x00027606 File Offset: 0x00025806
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

	// Token: 0x06003530 RID: 13616 RVA: 0x0015F6BC File Offset: 0x0015D8BC
	private void method_5()
	{
		if (this.struct4_0.Length == 0)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < this.struct4_0.Length; i++)
		{
			if (this.struct4_0[i].enum9_0 != Class86.Enum9.None || i >= this.struct4_0.Length - 1)
			{
				int num2 = i - num + 1;
				GStruct84[] array = new GStruct84[num2];
				for (int j = 0; j < num2; j++)
				{
					array[j] = this.struct4_0[num + j].gstruct84_0;
				}
				Class86.Enum9 enum9_ = (this.struct4_0[num].enum9_0 == Class86.Enum9.None) ? Class86.Enum9.Linear : this.struct4_0[num].enum9_0;
				if (array.Length == 1)
				{
					this.list_0.Add(array[0]);
				}
				else if (array.Length > 1)
				{
					List<GStruct84> list = Class86.smethod_6(array, enum9_, this.struct4_0[num].int_0);
					for (int k = ((this.list_0.Count > 0 && list.Count > 0 && this.list_0[this.list_0.Count - 1] == list[0]) > false) ? 1 : 0; k < list.Count; k++)
					{
						this.list_0.Add(list[k]);
					}
				}
				num = i;
			}
		}
	}

	// Token: 0x06003531 RID: 13617 RVA: 0x0015F824 File Offset: 0x0015DA24
	private static List<GStruct84> smethod_6(GStruct84[] gstruct84_0, Class86.Enum9 enum9_0, int int_1)
	{
		switch (enum9_0)
		{
		case Class86.Enum9.Linear:
			return new List<GStruct84>(gstruct84_0);
		case Class86.Enum9.PerfectCurve:
		{
			double num;
			double num2;
			double num3;
			float num4;
			GStruct84 gstruct;
			if (gstruct84_0.Length == 3 && Class86.smethod_15(gstruct84_0, out num, out num2, out num3, out num4, out gstruct) && ((2f * num4 <= 0.1f) ? 2 : Math.Max(2, (int)Math.Ceiling(num2 / (2.0 * Math.Acos((double)(1f - 0.1f / num4)))))) < 1000)
			{
				List<GStruct84> list = Class86.smethod_14(gstruct84_0);
				if (list.Count > 0)
				{
					return list;
				}
			}
			break;
		}
		case Class86.Enum9.Catmull:
			return Class86.smethod_12(gstruct84_0);
		}
		return Class86.smethod_7(gstruct84_0, (int_1 > 0) ? int_1 : gstruct84_0.Length);
	}

	// Token: 0x06003532 RID: 13618 RVA: 0x0015F8D8 File Offset: 0x0015DAD8
	private void method_6()
	{
		double num = 0.0;
		this.list_1.Add(0.0);
		for (int i = 0; i < this.list_0.Count - 1; i++)
		{
			num += (double)(this.list_0[i + 1] - this.list_0[i]).Length();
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
			GStruct84 gstruct84_ = this.list_0[num2] - this.list_0[num2 - 1];
			gstruct84_ *= 1f / gstruct84_.Length();
			this.list_0[num2] = this.list_0[num2 - 1] + gstruct84_ * (float)(value - this.list_1[this.list_1.Count - 1]);
			this.list_1.Add(value);
		}
	}

	// Token: 0x06003533 RID: 13619 RVA: 0x0015FAF8 File Offset: 0x0015DCF8
	private int method_7(double double_1)
	{
		int num = this.list_1.BinarySearch(double_1);
		if (num >= 0)
		{
			return num;
		}
		return ~num;
	}

	// Token: 0x06003534 RID: 13620 RVA: 0x0015FB1C File Offset: 0x0015DD1C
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
		return gstruct + (gstruct84_ - gstruct) * (float)num3;
	}

	// Token: 0x06003535 RID: 13621 RVA: 0x0015FBE0 File Offset: 0x0015DDE0
	private static List<GStruct84> smethod_7(GStruct84[] gstruct84_0, int int_1)
	{
		if (gstruct84_0.Length >= 2)
		{
			int_1 = Math.Min(int_1, gstruct84_0.Length - 1);
			List<GStruct84> list = new List<GStruct84>();
			int num = gstruct84_0.Length - 1;
			Stack<GStruct84[]> stack = Class86.smethod_8(gstruct84_0, ref int_1);
			Stack<GStruct84[]> stack2 = new Stack<GStruct84[]>();
			GStruct84[] array = new GStruct84[int_1 + 1];
			GStruct84[] array2 = new GStruct84[int_1 * 2 + 1];
			GStruct84[] array3 = array2;
			while (stack.Count > 0)
			{
				GStruct84[] array4 = stack.Pop();
				if (Class86.smethod_9(array4))
				{
					Class86.smethod_11(array4, list, array, array2, int_1 + 1);
					stack2.Push(array4);
				}
				else
				{
					GStruct84[] array5 = (stack2.Count > 0) ? stack2.Pop() : new GStruct84[int_1 + 1];
					Class86.smethod_10(array4, array3, array5, array, int_1 + 1);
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

	// Token: 0x06003536 RID: 13622 RVA: 0x0015FCFC File Offset: 0x0015DEFC
	private static Stack<GStruct84[]> smethod_8(GStruct84[] gstruct84_0, ref int int_1)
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
					array[i + k] = ((float)num2 * array[i + k] + array[i + k + 1]) / (float)(num2 + 1);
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

	// Token: 0x06003537 RID: 13623 RVA: 0x0015FE40 File Offset: 0x0015E040
	private static bool smethod_9(GStruct84[] gstruct84_0)
	{
		for (int i = 1; i < gstruct84_0.Length - 1; i++)
		{
			if ((gstruct84_0[i - 1] - 2f * gstruct84_0[i] + gstruct84_0[i + 1]).LengthSquared() > 0.25f)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06003538 RID: 13624 RVA: 0x0015FE9C File Offset: 0x0015E09C
	private static void smethod_10(GStruct84[] gstruct84_0, GStruct84[] gstruct84_1, GStruct84[] gstruct84_2, GStruct84[] gstruct84_3, int int_1)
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
				gstruct84_3[k] = (gstruct84_3[k] + gstruct84_3[k + 1]) / 2f;
			}
		}
	}

	// Token: 0x06003539 RID: 13625 RVA: 0x0015FF30 File Offset: 0x0015E130
	private static void smethod_11(GStruct84[] gstruct84_0, List<GStruct84> list_2, GStruct84[] gstruct84_1, GStruct84[] gstruct84_2, int int_1)
	{
		Class86.smethod_10(gstruct84_0, gstruct84_2, gstruct84_1, gstruct84_1, int_1);
		for (int i = 0; i < int_1 - 1; i++)
		{
			gstruct84_2[int_1 + i] = gstruct84_1[i + 1];
		}
		list_2.Add(gstruct84_0[0]);
		for (int j = 1; j < int_1 - 1; j++)
		{
			int num = 2 * j;
			GStruct84 item = 0.25f * (gstruct84_2[num - 1] + 2f * gstruct84_2[num] + gstruct84_2[num + 1]);
			list_2.Add(item);
		}
	}

	// Token: 0x0600353A RID: 13626 RVA: 0x0015FFD4 File Offset: 0x0015E1D4
	private static List<GStruct84> smethod_12(GStruct84[] gstruct84_0)
	{
		List<GStruct84> list = new List<GStruct84>((gstruct84_0.Length - 1) * 50 * 2);
		for (int i = 0; i < gstruct84_0.Length - 1; i++)
		{
			GStruct84 gstruct = (i > 0) ? gstruct84_0[i - 1] : gstruct84_0[i];
			GStruct84 gstruct2 = gstruct84_0[i];
			GStruct84 gstruct3 = (i < gstruct84_0.Length - 1) ? gstruct84_0[i + 1] : (gstruct2 + gstruct2 - gstruct);
			GStruct84 gstruct84_ = (i < gstruct84_0.Length - 2) ? gstruct84_0[i + 2] : (gstruct3 + gstruct3 - gstruct2);
			for (int j = 0; j < 50; j++)
			{
				list.Add(Class86.smethod_13(gstruct, gstruct2, gstruct3, gstruct84_, (float)j / 50f));
				list.Add(Class86.smethod_13(gstruct, gstruct2, gstruct3, gstruct84_, (float)(j + 1) / 50f));
			}
		}
		return list;
	}

	// Token: 0x0600353B RID: 13627 RVA: 0x001600B4 File Offset: 0x0015E2B4
	private static GStruct84 smethod_13(GStruct84 gstruct84_0, GStruct84 gstruct84_1, GStruct84 gstruct84_2, GStruct84 gstruct84_3, float float_3)
	{
		float num = float_3 * float_3;
		float num2 = float_3 * num;
		GStruct84 result;
		result.X = 0.5f * (2f * gstruct84_1.X + (-gstruct84_0.X + gstruct84_2.X) * float_3 + (2f * gstruct84_0.X - 5f * gstruct84_1.X + 4f * gstruct84_2.X - gstruct84_3.X) * num + (-gstruct84_0.X + 3f * gstruct84_1.X - 3f * gstruct84_2.X + gstruct84_3.X) * num2);
		result.Y = 0.5f * (2f * gstruct84_1.Y + (-gstruct84_0.Y + gstruct84_2.Y) * float_3 + (2f * gstruct84_0.Y - 5f * gstruct84_1.Y + 4f * gstruct84_2.Y - gstruct84_3.Y) * num + (-gstruct84_0.Y + 3f * gstruct84_1.Y - 3f * gstruct84_2.Y + gstruct84_3.Y) * num2);
		return result;
	}

	// Token: 0x0600353C RID: 13628 RVA: 0x001601DC File Offset: 0x0015E3DC
	private static List<GStruct84> smethod_14(GStruct84[] gstruct84_0)
	{
		double num;
		double num2;
		double num3;
		float num4;
		GStruct84 gstruct84_;
		if (!Class86.smethod_15(gstruct84_0, out num, out num2, out num3, out num4, out gstruct84_))
		{
			return Class86.smethod_7(gstruct84_0, Math.Max(1, gstruct84_0.Length - 1));
		}
		int num5 = (2f * num4 <= 0.1f) ? 2 : Math.Max(2, (int)Math.Ceiling(num2 / (2.0 * Math.Acos((double)(1f - 0.1f / num4)))));
		List<GStruct84> list = new List<GStruct84>(num5);
		for (int i = 0; i < num5; i++)
		{
			double num6 = (double)i / (double)(num5 - 1);
			double num7 = num + num3 * num6 * num2;
			GStruct84 gstruct84_2 = new GStruct84((float)Math.Cos(num7), (float)Math.Sin(num7)) * num4;
			list.Add(gstruct84_ + gstruct84_2);
		}
		return list;
	}

	// Token: 0x0600353D RID: 13629 RVA: 0x001602AC File Offset: 0x0015E4AC
	private static bool smethod_15(GStruct84[] gstruct84_0, out double double_1, out double double_2, out double double_3, out float float_3, out GStruct84 gstruct84_1)
	{
		GStruct84 gstruct = gstruct84_0[0];
		GStruct84 gstruct2 = gstruct84_0[1];
		GStruct84 gstruct3 = gstruct84_0[2];
		double_1 = 0.0;
		double_2 = 0.0;
		double_3 = 0.0;
		float_3 = 0f;
		gstruct84_1 = GStruct84.Zero;
		if (Math.Abs((gstruct2.Y - gstruct.Y) * (gstruct3.X - gstruct.X) - (gstruct2.X - gstruct.X) * (gstruct3.Y - gstruct.Y)) <= 0.001f)
		{
			return false;
		}
		float num = 2f * (gstruct.X * (gstruct2 - gstruct3).Y + gstruct2.X * (gstruct3 - gstruct).Y + gstruct3.X * (gstruct - gstruct2).Y);
		float num2 = gstruct.LengthSquared();
		float num3 = gstruct2.LengthSquared();
		float num4 = gstruct3.LengthSquared();
		gstruct84_1 = new GStruct84(num2 * (gstruct2 - gstruct3).Y + num3 * (gstruct3 - gstruct).Y + num4 * (gstruct - gstruct2).Y, num2 * (gstruct3 - gstruct2).X + num3 * (gstruct - gstruct3).X + num4 * (gstruct2 - gstruct).X) / num;
		GStruct84 gstruct4 = gstruct - gstruct84_1;
		GStruct84 gstruct5 = gstruct3 - gstruct84_1;
		float_3 = gstruct4.Length();
		double_1 = Math.Atan2((double)gstruct4.Y, (double)gstruct4.X);
		double num5;
		for (num5 = Math.Atan2((double)gstruct5.Y, (double)gstruct5.X); num5 < double_1; num5 += 6.283185307179586)
		{
		}
		double_3 = 1.0;
		double_2 = num5 - double_1;
		GStruct84 gstruct6 = gstruct3 - gstruct;
		gstruct6 = new GStruct84(gstruct6.Y, -gstruct6.X);
		if (GStruct84.Dot(gstruct6, gstruct2 - gstruct) < 0f)
		{
			double_3 = -double_3;
			double_2 = 6.283185307179586 - double_2;
		}
		return true;
	}

	// Token: 0x0400276E RID: 10094
	private const float float_0 = 0.25f;

	// Token: 0x0400276F RID: 10095
	private const int int_0 = 50;

	// Token: 0x04002770 RID: 10096
	private const float float_1 = 0.1f;

	// Token: 0x04002771 RID: 10097
	private const float float_2 = 0.001f;

	// Token: 0x04002772 RID: 10098
	private const double double_0 = 1E-07;

	// Token: 0x04002773 RID: 10099
	private readonly Class86.Struct4[] struct4_0;

	// Token: 0x04002774 RID: 10100
	private readonly double? nullable_0;

	// Token: 0x04002775 RID: 10101
	private List<GStruct84> list_0;

	// Token: 0x04002776 RID: 10102
	private List<double> list_1;

	// Token: 0x0200070D RID: 1805
	[Attribute2]
	private enum Enum9
	{
		// Token: 0x04002778 RID: 10104
		None,
		// Token: 0x04002779 RID: 10105
		Linear,
		// Token: 0x0400277A RID: 10106
		PerfectCurve,
		// Token: 0x0400277B RID: 10107
		Catmull,
		// Token: 0x0400277C RID: 10108
		BSpline
	}

	// Token: 0x0200070E RID: 1806
	[Attribute2]
	private struct Struct4
	{
		// Token: 0x0400277D RID: 10109
		public GStruct84 gstruct84_0;

		// Token: 0x0400277E RID: 10110
		public Class86.Enum9 enum9_0;

		// Token: 0x0400277F RID: 10111
		public int int_0;
	}
}
