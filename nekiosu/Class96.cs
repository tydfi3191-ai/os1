using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000795 RID: 1941
internal static class Class96
{
	// Token: 0x060038F5 RID: 14581 RVA: 0x0017B634 File Offset: 0x00179834
	internal static Class96.Class97 smethod_0(byte[] byte_0, GEnum148 genum148_0)
	{
		if (byte_0 == null)
		{
			return null;
		}
		Class96.Class100 @class = Class96.smethod_1(byte_0);
		if (@class != null && @class.int_0 == 0)
		{
			return new Class96.Class101(@class, genum148_0).method_1();
		}
		return null;
	}

	// Token: 0x060038F6 RID: 14582 RVA: 0x0017B668 File Offset: 0x00179868
	private static Class96.Class100 smethod_1(byte[] byte_0)
	{
		Class96.Class100 @class = new Class96.Class100();
		int num = 14;
		bool flag = false;
		string a = null;
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		using (StringReader stringReader = new StringReader(Encoding.UTF8.GetString(byte_0)))
		{
			bool flag2 = true;
			string text;
			while ((text = stringReader.ReadLine()) != null)
			{
				if (flag2)
				{
					flag2 = false;
					text = text.TrimStart(new char[]
					{
						'﻿'
					});
					int num2 = text.IndexOf("osu file format v", StringComparison.Ordinal);
					int num3;
					if (num2 >= 0 && int.TryParse(text.Substring(num2 + 17).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out num3))
					{
						num = num3;
					}
				}
				string text2 = text.Trim();
				if (text2.Length != 0 && !text2.StartsWith("//", StringComparison.Ordinal))
				{
					if (text2.StartsWith("[", StringComparison.Ordinal) && text2.EndsWith("]", StringComparison.Ordinal))
					{
						a = text2.Substring(1, text2.Length - 2);
					}
					else if (!(a == "General") && !(a == "Difficulty"))
					{
						if (!(a == "Events"))
						{
							if (!(a == "TimingPoints"))
							{
								if (a == "HitObjects")
								{
									list2.Add(text2);
								}
							}
							else
							{
								list.Add(text2);
							}
						}
						else if (!text.StartsWith(" ", StringComparison.Ordinal) && !text.StartsWith("_", StringComparison.Ordinal))
						{
							list3.Add(text2);
						}
					}
					else
					{
						int num4 = text2.IndexOf(':');
						if (num4 >= 0)
						{
							string a2 = text2.Substring(0, num4).Trim();
							string text3 = text2.Substring(num4 + 1).Trim();
							try
							{
								if (!(a2 == "Mode"))
								{
									if (!(a2 == "HPDrainRate"))
									{
										if (!(a2 == "CircleSize"))
										{
											if (!(a2 == "OverallDifficulty"))
											{
												if (!(a2 == "ApproachRate"))
												{
													if (a2 == "SliderMultiplier")
													{
														@class.double_0 = Class96.smethod_5(text3);
													}
												}
												else
												{
													@class.float_3 = Class96.smethod_6(text3);
													flag = true;
												}
											}
											else
											{
												@class.float_2 = Class96.smethod_6(text3);
												if (!flag)
												{
													@class.float_3 = @class.float_2;
												}
											}
										}
										else
										{
											@class.float_1 = Class96.smethod_6(text3);
										}
									}
									else
									{
										@class.float_0 = Class96.smethod_6(text3);
									}
								}
								else
								{
									@class.int_0 = int.Parse(text3, NumberStyles.Integer, CultureInfo.InvariantCulture);
								}
							}
							catch (Exception)
							{
							}
						}
					}
				}
			}
		}
		double num5 = (double)((num < 5) ? 24 : 0);
		@class.float_0 = Math.Max(0f, Math.Min(10f, @class.float_0));
		@class.float_1 = Math.Max(0f, Math.Min(10f, @class.float_1));
		@class.float_2 = Math.Max(0f, Math.Min(10f, @class.float_2));
		@class.float_3 = Math.Max(0f, Math.Min(10f, @class.float_3));
		@class.double_0 = Math.Max(0.4, Math.Min(3.6, @class.double_0));
		foreach (string text4 in list3)
		{
			try
			{
				string[] array = text4.Split(new char[]
				{
					','
				});
				if (array.Length >= 3 && (array[0].Trim() == "2" || array[0].Trim() == "Break"))
				{
					double num6 = Class96.smethod_5(array[1]) + num5;
					double num7 = Math.Max(num6, Class96.smethod_5(array[2]) + num5);
					@class.double_1 += num7 - num6;
				}
			}
			catch (Exception)
			{
			}
		}
		Class96.smethod_2(@class, list, num5);
		foreach (string string_ in list2)
		{
			try
			{
				Class96.Class98 class2 = Class96.smethod_4(string_, num5, num);
				if (class2 != null)
				{
					class2.double_3 = Class96.smethod_3(@class.list_1, class2.double_0, 1.0);
					@class.list_3.Add(class2);
				}
			}
			catch (Exception)
			{
			}
		}
		@class.list_3 = (from <>f__AnonymousType2_0 in @class.list_3.Select((Class96.Class98 class98_0, int int_0) => new
		{
			gparam_0 = class98_0,
			gparam_1 = int_0
		})
		orderby <>f__AnonymousType2_0.hitObject.double_0, <>f__AnonymousType2_0.order
		select <>f__AnonymousType2_0.hitObject).ToList<Class96.Class98>();
		return @class;
	}

	// Token: 0x060038F7 RID: 14583 RVA: 0x0017BC34 File Offset: 0x00179E34
	private static void smethod_2(Class96.Class100 class100_0, List<string> list_0, double double_0)
	{
		Class96.<>c__DisplayClass16_0 CS$<>8__locals1;
		CS$<>8__locals1.timing = new Dictionary<double, double>();
		CS$<>8__locals1.velocity = new Dictionary<double, double>();
		CS$<>8__locals1.kiai = new Dictionary<double, double>();
		CS$<>8__locals1.pending = new List<KeyValuePair<int, double>>();
		CS$<>8__locals1.pendingTime = 0.0;
		foreach (string text in list_0)
		{
			try
			{
				string[] array = text.Split(new char[]
				{
					','
				});
				double double_ = Class96.smethod_5(array[0].Trim()) + double_0;
				double num = Class96.smethod_5(array[1].Trim());
				double val = (num < 0.0) ? (100.0 / -num) : 1.0;
				bool flag = true;
				if (array.Length >= 7)
				{
					flag = (array[6][0] == '1');
				}
				bool flag2 = false;
				if (array.Length >= 8)
				{
					flag2 = ((int.Parse(array[7].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture) & 1) != 0);
				}
				if (flag)
				{
					if (double.IsNaN(num))
					{
						continue;
					}
					Class96.smethod_8(double_, 0, Math.Max(6.0, Math.Min(60000.0, num)), true, ref CS$<>8__locals1);
				}
				Class96.smethod_8(double_, 1, Math.Max(0.1, Math.Min(10.0, val)), flag, ref CS$<>8__locals1);
				Class96.smethod_8(double_, 2, flag2 > false, flag, ref CS$<>8__locals1);
			}
			catch (Exception)
			{
			}
		}
		Class96.smethod_7(ref CS$<>8__locals1);
		class100_0.list_0.AddRange(from keyValuePair_0 in CS$<>8__locals1.timing
		orderby keyValuePair_0.Key
		select new Class96.Struct9
		{
			double_0 = keyValuePair_0.Key,
			double_1 = keyValuePair_0.Value
		});
		class100_0.list_1.AddRange(from keyValuePair_0 in CS$<>8__locals1.velocity
		orderby keyValuePair_0.Key
		select new Class96.Struct9
		{
			double_0 = keyValuePair_0.Key,
			double_1 = keyValuePair_0.Value
		});
		class100_0.list_2.AddRange(from keyValuePair_0 in CS$<>8__locals1.kiai
		orderby keyValuePair_0.Key
		select new Class96.Struct9
		{
			double_0 = keyValuePair_0.Key,
			double_1 = keyValuePair_0.Value
		});
	}

	// Token: 0x060038F8 RID: 14584 RVA: 0x0017BF08 File Offset: 0x0017A108
	private static double smethod_3(List<Class96.Struct9> list_0, double double_0, double double_1)
	{
		double result = double_1;
		foreach (Class96.Struct9 @struct in list_0)
		{
			if (@struct.double_0 > double_0)
			{
				break;
			}
			result = @struct.double_1;
		}
		return result;
	}

	// Token: 0x060038F9 RID: 14585 RVA: 0x0017BF68 File Offset: 0x0017A168
	private static Class96.Class98 smethod_4(string string_0, double double_0, int int_5)
	{
		string[] array = string_0.Split(new char[]
		{
			','
		});
		float num = Math.Max(0f, Math.Min(512f, Class96.smethod_6(array[0])));
		float num2 = Math.Max(0f, Math.Min(512f, Class96.smethod_6(array[1])));
		if (int_5 < 128)
		{
			num = (float)((int)num);
			num2 = (float)((int)num2);
		}
		double num3 = Class96.smethod_5(array[2]) + double_0;
		int num4 = int.Parse(array[3].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture);
		int element = int.Parse(array[4].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture);
		Class96.Class98 @class = new Class96.Class98
		{
			double_0 = num3,
			float_0 = num,
			float_1 = num2,
			int_0 = element,
			double_2 = num3
		};
		if ((num4 & 1) != 0)
		{
			@class.enum12_0 = Class96.Enum12.Circle;
		}
		else if ((num4 & 2) != 0)
		{
			int num5 = int.Parse(array[6].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture);
			if (num5 > 9000)
			{
				throw new FormatException("Repeat count is way too high");
			}
			num5 = Math.Max(0, num5 - 1);
			@class.enum12_0 = Class96.Enum12.Slider;
			@class.int_1 = num5;
			@class.double_1 = ((array.Length > 7) ? Math.Max(0.0, Class96.smethod_5(array[7])) : 0.0);
			int num6 = num5 + 2;
			@class.list_0 = Enumerable.Repeat<int>(element, num6).ToList<int>();
			if (array.Length > 8 && array[8].Length > 0)
			{
				string[] array2 = array[8].Split(new char[]
				{
					'|'
				});
				int num7 = 0;
				while (num7 < num6 && num7 < array2.Length)
				{
					int value;
					int.TryParse(array2[num7], out value);
					@class.list_0[num7] = value;
					num7++;
				}
			}
		}
		else if ((num4 & 8) != 0)
		{
			@class.enum12_0 = Class96.Enum12.Spinner;
			@class.float_0 = 256f;
			@class.float_1 = 192f;
			@class.double_2 = num3 + Math.Max(0.0, Class96.smethod_5(array[5]) + double_0 - num3);
		}
		else
		{
			if ((num4 & 128) == 0)
			{
				return null;
			}
			double num8 = Math.Max(num3, Class96.smethod_5(array[2]));
			if (array.Length > 5 && !string.IsNullOrEmpty(array[5]))
			{
				num8 = Math.Max(num3, Class96.smethod_5(array[5].Split(new char[]
				{
					':'
				})[0]));
			}
			@class.enum12_0 = Class96.Enum12.Hold;
			@class.double_2 = num3 + (num8 + double_0 - num3);
		}
		return @class;
	}

	// Token: 0x060038FA RID: 14586 RVA: 0x00029765 File Offset: 0x00027965
	private static double smethod_5(string string_0)
	{
		return double.Parse(string_0.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture);
	}

	// Token: 0x060038FB RID: 14587 RVA: 0x0002759A File Offset: 0x0002579A
	private static float smethod_6(string string_0)
	{
		return float.Parse(string_0.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture);
	}

	// Token: 0x060038FC RID: 14588 RVA: 0x0017C1F8 File Offset: 0x0017A3F8
	[CompilerGenerated]
	internal static void smethod_7(ref Class96.<>c__DisplayClass16_0 <>c__DisplayClass16_0_0)
	{
		HashSet<int> hashSet = new HashSet<int>();
		for (int i = <>c__DisplayClass16_0_0.pending.Count - 1; i >= 0; i--)
		{
			if (hashSet.Add(<>c__DisplayClass16_0_0.pending[i].Key))
			{
				((<>c__DisplayClass16_0_0.pending[i].Key == 0) ? <>c__DisplayClass16_0_0.timing : ((<>c__DisplayClass16_0_0.pending[i].Key == 1) ? <>c__DisplayClass16_0_0.velocity : <>c__DisplayClass16_0_0.kiai))[<>c__DisplayClass16_0_0.pendingTime] = <>c__DisplayClass16_0_0.pending[i].Value;
			}
		}
		<>c__DisplayClass16_0_0.pending.Clear();
	}

	// Token: 0x060038FD RID: 14589 RVA: 0x0017C2B4 File Offset: 0x0017A4B4
	[CompilerGenerated]
	internal static void smethod_8(double double_0, int int_5, double double_1, bool bool_0, ref Class96.<>c__DisplayClass16_0 <>c__DisplayClass16_0_0)
	{
		if (double_0 != <>c__DisplayClass16_0_0.pendingTime)
		{
			Class96.smethod_7(ref <>c__DisplayClass16_0_0);
		}
		if (bool_0)
		{
			<>c__DisplayClass16_0_0.pending.Insert(0, new KeyValuePair<int, double>(int_5, double_1));
		}
		else
		{
			<>c__DisplayClass16_0_0.pending.Add(new KeyValuePair<int, double>(int_5, double_1));
		}
		<>c__DisplayClass16_0_0.pendingTime = double_0;
	}

	// Token: 0x04002A0D RID: 10765
	private const int int_0 = 24;

	// Token: 0x04002A0E RID: 10766
	private const int int_1 = 7;

	// Token: 0x04002A0F RID: 10767
	private const int int_2 = 2;

	// Token: 0x04002A10 RID: 10768
	private const int int_3 = 4;

	// Token: 0x04002A11 RID: 10769
	private const int int_4 = 8;

	// Token: 0x02000796 RID: 1942
	internal struct Struct8
	{
		// Token: 0x04002A12 RID: 10770
		public int int_0;

		// Token: 0x04002A13 RID: 10771
		public double double_0;

		// Token: 0x04002A14 RID: 10772
		public double double_1;
	}

	// Token: 0x02000797 RID: 1943
	internal sealed class Class97
	{
		// Token: 0x04002A15 RID: 10773
		public List<Class96.Struct8> list_0;

		// Token: 0x04002A16 RID: 10774
		public int int_0;
	}

	// Token: 0x02000798 RID: 1944
	private enum Enum12
	{
		// Token: 0x04002A18 RID: 10776
		Circle,
		// Token: 0x04002A19 RID: 10777
		Slider,
		// Token: 0x04002A1A RID: 10778
		Spinner,
		// Token: 0x04002A1B RID: 10779
		Hold
	}

	// Token: 0x02000799 RID: 1945
	[Flags]
	private enum Enum13
	{
		// Token: 0x04002A1D RID: 10781
		None = 0,
		// Token: 0x04002A1E RID: 10782
		ForceStack = 1,
		// Token: 0x04002A1F RID: 10783
		ForceNotStack = 2,
		// Token: 0x04002A20 RID: 10784
		KeepSingle = 4,
		// Token: 0x04002A21 RID: 10785
		LowProbability = 8,
		// Token: 0x04002A22 RID: 10786
		Alternate = 16,
		// Token: 0x04002A23 RID: 10787
		ForceSigSlider = 32,
		// Token: 0x04002A24 RID: 10788
		ForceNotSlider = 64,
		// Token: 0x04002A25 RID: 10789
		Gathered = 128,
		// Token: 0x04002A26 RID: 10790
		Mirror = 256,
		// Token: 0x04002A27 RID: 10791
		Reverse = 512,
		// Token: 0x04002A28 RID: 10792
		Cycle = 1024,
		// Token: 0x04002A29 RID: 10793
		Stair = 2048,
		// Token: 0x04002A2A RID: 10794
		ReverseStair = 4096
	}

	// Token: 0x0200079A RID: 1946
	private sealed class Class98
	{
		// Token: 0x04002A2B RID: 10795
		public Class96.Enum12 enum12_0;

		// Token: 0x04002A2C RID: 10796
		public double double_0;

		// Token: 0x04002A2D RID: 10797
		public float float_0;

		// Token: 0x04002A2E RID: 10798
		public float float_1;

		// Token: 0x04002A2F RID: 10799
		public int int_0;

		// Token: 0x04002A30 RID: 10800
		public List<int> list_0;

		// Token: 0x04002A31 RID: 10801
		public double double_1;

		// Token: 0x04002A32 RID: 10802
		public int int_1;

		// Token: 0x04002A33 RID: 10803
		public double double_2;

		// Token: 0x04002A34 RID: 10804
		public double double_3 = 1.0;
	}

	// Token: 0x0200079B RID: 1947
	private struct Struct9
	{
		// Token: 0x04002A35 RID: 10805
		public double double_0;

		// Token: 0x04002A36 RID: 10806
		public double double_1;
	}

	// Token: 0x0200079C RID: 1948
	private sealed class Class99
	{
		// Token: 0x06003900 RID: 14592 RVA: 0x00029793 File Offset: 0x00027993
		public bool method_0(int int_0)
		{
			return this.hashSet_0.Contains(int_0);
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06003901 RID: 14593 RVA: 0x000297A1 File Offset: 0x000279A1
		public int ColumnWithObjects
		{
			get
			{
				return this.hashSet_0.Count;
			}
		}

		// Token: 0x06003902 RID: 14594 RVA: 0x000297AE File Offset: 0x000279AE
		public void method_1(Class96.Struct8 struct8_0)
		{
			this.list_0.Add(struct8_0);
			this.hashSet_0.Add(struct8_0.int_0);
		}

		// Token: 0x06003903 RID: 14595 RVA: 0x0017C308 File Offset: 0x0017A508
		public void method_2(Class96.Class99 class99_0)
		{
			foreach (Class96.Struct8 struct8_ in class99_0.list_0)
			{
				this.method_1(struct8_);
			}
		}

		// Token: 0x06003904 RID: 14596 RVA: 0x000297CE File Offset: 0x000279CE
		public void method_3()
		{
			this.list_0.Clear();
			this.hashSet_0.Clear();
		}

		// Token: 0x04002A37 RID: 10807
		public readonly List<Class96.Struct8> list_0 = new List<Class96.Struct8>();

		// Token: 0x04002A38 RID: 10808
		private readonly HashSet<int> hashSet_0 = new HashSet<int>();
	}

	// Token: 0x0200079D RID: 1949
	private sealed class Exception0 : Exception
	{
	}

	// Token: 0x0200079E RID: 1950
	private sealed class Class100
	{
		// Token: 0x04002A39 RID: 10809
		public int int_0;

		// Token: 0x04002A3A RID: 10810
		public float float_0 = 5f;

		// Token: 0x04002A3B RID: 10811
		public float float_1 = 5f;

		// Token: 0x04002A3C RID: 10812
		public float float_2 = 5f;

		// Token: 0x04002A3D RID: 10813
		public float float_3 = 5f;

		// Token: 0x04002A3E RID: 10814
		public double double_0 = 1.4;

		// Token: 0x04002A3F RID: 10815
		public double double_1;

		// Token: 0x04002A40 RID: 10816
		public readonly List<Class96.Struct9> list_0 = new List<Class96.Struct9>();

		// Token: 0x04002A41 RID: 10817
		public readonly List<Class96.Struct9> list_1 = new List<Class96.Struct9>();

		// Token: 0x04002A42 RID: 10818
		public readonly List<Class96.Struct9> list_2 = new List<Class96.Struct9>();

		// Token: 0x04002A43 RID: 10819
		public List<Class96.Class98> list_3 = new List<Class96.Class98>();
	}

	// Token: 0x0200079F RID: 1951
	private sealed class Class101
	{
		// Token: 0x06003908 RID: 14600 RVA: 0x0017C3D8 File Offset: 0x0017A5D8
		public Class101(Class96.Class100 class100_1, GEnum148 genum148_0)
		{
			this.class100_0 = class100_1;
			this.class104_0 = new Class96.Class104((int)Math.Round((double)(this.class100_0.float_0 + this.class100_0.float_1)) * 20 + (int)((double)this.class100_0.float_2 * 41.2) + (int)Math.Round((double)this.class100_0.float_3));
			int num = Class96.Class101.smethod_0(genum148_0) ?? this.method_0();
			this.int_0 = num * (((genum148_0 & GEnum148.KeyCoop) != GEnum148.None) ? 2 : 1);
			this.int_1 = ((this.int_0 == 8) ? 1 : 0);
			Class96.Class98 @class = this.class100_0.list_3.LastOrDefault<Class96.Class98>();
			Class96.Class98 class2 = this.class100_0.list_3.FirstOrDefault<Class96.Class98>();
			int num2 = (int)((((@class != null) ? @class.double_0 : 0.0) - ((class2 != null) ? class2.double_0 : 0.0) - this.class100_0.double_1) / 1000.0);
			if (num2 == 0)
			{
				num2 = 10000;
			}
			double val = ((double)(this.class100_0.float_0 + Math.Max(4f, Math.Min(7f, this.class100_0.float_3))) / 1.5 + (double)this.class100_0.list_3.Count / (double)num2 * 9.0) / 38.0 * 5.0 / 1.15;
			this.double_0 = Math.Min(val, 12.0);
		}

		// Token: 0x06003909 RID: 14601 RVA: 0x0017C5B4 File Offset: 0x0017A7B4
		private static int? smethod_0(GEnum148 genum148_0)
		{
			if ((genum148_0 & GEnum148.Key1) != GEnum148.None)
			{
				return new int?(1);
			}
			if ((genum148_0 & GEnum148.Key2) != GEnum148.None)
			{
				return new int?(2);
			}
			if ((genum148_0 & GEnum148.Key3) != GEnum148.None)
			{
				return new int?(3);
			}
			if ((genum148_0 & GEnum148.Key4) != GEnum148.None)
			{
				return new int?(4);
			}
			if ((genum148_0 & GEnum148.Key5) != GEnum148.None)
			{
				return new int?(5);
			}
			if ((genum148_0 & GEnum148.Key6) != GEnum148.None)
			{
				return new int?(6);
			}
			if ((genum148_0 & GEnum148.Key7) != GEnum148.None)
			{
				return new int?(7);
			}
			if ((genum148_0 & GEnum148.Key8) != GEnum148.None)
			{
				return new int?(8);
			}
			if ((genum148_0 & GEnum148.Key9) != GEnum148.None)
			{
				return new int?(9);
			}
			return null;
		}

		// Token: 0x0600390A RID: 14602 RVA: 0x0017C65C File Offset: 0x0017A85C
		private int method_0()
		{
			double num = Math.Round((double)this.class100_0.float_1);
			double num2 = Math.Round((double)this.class100_0.float_2);
			int count = this.class100_0.list_3.Count;
			if (count > 0)
			{
				double num3 = (double)this.class100_0.list_3.Count((Class96.Class98 class98_0) => class98_0.enum12_0 > Class96.Enum12.Circle) / (double)count;
				if (num3 < 0.2)
				{
					return 7;
				}
				if (num3 >= 0.3 && num < 5.0)
				{
					if (num3 > 0.6)
					{
						if (num2 <= 4.0)
						{
							return 4;
						}
						return 5;
					}
				}
				else
				{
					if (num2 <= 5.0)
					{
						return 6;
					}
					return 7;
				}
			}
			return Math.Max(4, Math.Min((int)num2 + 1, 7));
		}

		// Token: 0x0600390B RID: 14603 RVA: 0x0017C73C File Offset: 0x0017A93C
		public Class96.Class97 method_1()
		{
			List<Class96.Struct8> list = new List<Class96.Struct8>();
			foreach (Class96.Class98 @class in this.class100_0.list_3)
			{
				switch (@class.enum12_0)
				{
				case Class96.Enum12.Circle:
				{
					this.method_2(@class.double_0);
					Class96.Class101.Class102 class2 = new Class96.Class101.Class102(this, @class, this.double_2, this.float_0, this.float_1, this.double_1, this.enum13_0);
					this.method_3(@class.double_0, @class.float_0, @class.float_1);
					Class96.Class99 class3 = class2.method_1();
					this.enum13_0 = class2.enum13_1;
					this.class99_0 = class3;
					list.AddRange(class3.list_0);
					continue;
				}
				case Class96.Enum12.Slider:
				{
					Class96.Class101.Class103 class4 = new Class96.Class101.Class103(this, @class);
					for (int i = 0; i <= class4.int_3; i++)
					{
						double double_ = @class.double_0 + (double)(class4.int_2 * i);
						this.method_3(double_, @class.float_0, @class.float_1);
						this.method_2(double_);
					}
					using (IEnumerator<Class96.Class99> enumerator2 = class4.method_1().GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							Class96.Class99 class5 = enumerator2.Current;
							this.class99_0 = class5;
							list.AddRange(class5.list_0);
						}
						continue;
					}
					break;
				}
				case Class96.Enum12.Spinner:
					break;
				case Class96.Enum12.Hold:
					list.Add(new Class96.Struct8
					{
						int_0 = this.method_4(@class.float_0, false),
						double_0 = @class.double_0,
						double_1 = @class.double_2
					});
					this.method_3(@class.double_2, @class.float_0, @class.float_1);
					this.method_2(@class.double_2);
					continue;
				default:
					continue;
				}
				Class96.Class99 class6 = this.method_9(@class);
				this.method_3(@class.double_2, 256f, 192f);
				this.method_2(@class.double_2);
				list.AddRange(class6.list_0);
			}
			return new Class96.Class97
			{
				list_0 = list,
				int_0 = this.int_0
			};
		}

		// Token: 0x0600390C RID: 14604 RVA: 0x0017C9A8 File Offset: 0x0017ABA8
		private void method_2(double double_3)
		{
			this.queue_0.Enqueue(double_3);
			if (this.queue_0.Count > 7)
			{
				this.queue_0.Dequeue();
			}
			if (this.queue_0.Count >= 2)
			{
				this.double_1 = (this.queue_0.Last<double>() - this.queue_0.Peek()) / (double)this.queue_0.Count;
			}
		}

		// Token: 0x0600390D RID: 14605 RVA: 0x00029804 File Offset: 0x00027A04
		private void method_3(double double_3, float float_2, float float_3)
		{
			this.double_2 = double_3;
			this.float_0 = float_2;
			this.float_1 = float_3;
		}

		// Token: 0x0600390E RID: 14606 RVA: 0x0017CA14 File Offset: 0x0017AC14
		private int method_4(float float_2, bool bool_0 = false)
		{
			if (bool_0 && this.int_0 == 8)
			{
				return Math.Max(0, Math.Min(6, (int)Math.Floor((double)(float_2 / 73.14286f)))) + 1;
			}
			float num = 512f / (float)this.int_0;
			return Math.Max(0, Math.Min(this.int_0 - 1, (int)Math.Floor((double)(float_2 / num))));
		}

		// Token: 0x0600390F RID: 14607 RVA: 0x0017CA78 File Offset: 0x0017AC78
		private int method_5(double double_3, double double_4, double double_5 = 0.0, double double_6 = 0.0, double double_7 = 0.0)
		{
			foreach (double num in new double[]
			{
				double_3,
				double_4,
				double_5,
				double_6,
				double_7
			})
			{
				if (num < 0.0 || num > 1.0)
				{
					throw new ArgumentOutOfRangeException();
				}
			}
			double num2 = this.class104_0.method_1();
			if (num2 >= 1.0 - double_7)
			{
				return 6;
			}
			if (num2 >= 1.0 - double_6)
			{
				return 5;
			}
			if (num2 >= 1.0 - double_5)
			{
				return 4;
			}
			if (num2 >= 1.0 - double_4)
			{
				return 3;
			}
			if (num2 < 1.0 - double_3)
			{
				return 1;
			}
			return 2;
		}

		// Token: 0x06003910 RID: 14608 RVA: 0x0017CB34 File Offset: 0x0017AD34
		private int method_6(int int_2, int? nullable_0 = null, int? nullable_1 = null, Func<int, int> func_0 = null, Func<int, bool> func_1 = null, params Class96.Class99[] class99_1)
		{
			Class96.Class101.<>c__DisplayClass20_0 CS$<>8__locals1 = new Class96.Class101.<>c__DisplayClass20_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.validation = func_1;
			CS$<>8__locals1.patterns = class99_1;
			CS$<>8__locals1.lower = (nullable_0 ?? this.int_1);
			CS$<>8__locals1.upper = (nullable_1 ?? this.int_0);
			if (func_0 == null)
			{
				func_0 = ((int int_0) => CS$<>8__locals1.<>4__this.method_8(new int?(CS$<>8__locals1.lower), new int?(CS$<>8__locals1.upper)));
			}
			if (CS$<>8__locals1.method_0(int_2))
			{
				return int_2;
			}
			bool flag = false;
			int num = CS$<>8__locals1.lower;
			while (num < CS$<>8__locals1.upper && !(flag = CS$<>8__locals1.method_0(num)))
			{
				num++;
			}
			if (!flag)
			{
				throw new Class96.Exception0();
			}
			do
			{
				int_2 = func_0(int_2);
			}
			while (!CS$<>8__locals1.method_0(int_2));
			return int_2;
		}

		// Token: 0x06003911 RID: 14609 RVA: 0x0017CBFC File Offset: 0x0017ADFC
		private int method_7(int int_2, params Class96.Class99[] class99_1)
		{
			return this.method_6(int_2, null, null, null, null, class99_1);
		}

		// Token: 0x06003912 RID: 14610 RVA: 0x0017CC28 File Offset: 0x0017AE28
		private int method_8(int? nullable_0 = null, int? nullable_1 = null)
		{
			return this.class104_0.Next(nullable_0 ?? this.int_1, nullable_1 ?? this.int_0);
		}

		// Token: 0x06003913 RID: 14611 RVA: 0x0002981B File Offset: 0x00027A1B
		private static bool smethod_1(int int_2, int int_3)
		{
			return (int_2 & int_3) != 0;
		}

		// Token: 0x06003914 RID: 14612 RVA: 0x0017CC74 File Offset: 0x0017AE74
		private Class96.Class99 method_9(Class96.Class98 class98_0)
		{
			Class96.Class101.<>c__DisplayClass26_0 CS$<>8__locals1;
			CS$<>8__locals1.<>4__this = this;
			int num = (int)class98_0.double_2;
			CS$<>8__locals1.forceNotStack = (this.class99_0.ColumnWithObjects != this.int_0);
			bool flag = (double)num - class98_0.double_0 >= 100.0;
			int num2;
			if (this.int_0 == 8 && Class96.Class101.smethod_1(class98_0.int_0, 4) && (double)num - class98_0.double_0 < 1000.0)
			{
				num2 = 0;
			}
			else if (this.int_0 == 8)
			{
				num2 = this.method_10(null, ref CS$<>8__locals1);
			}
			else
			{
				num2 = this.method_10(new int?(0), ref CS$<>8__locals1);
			}
			Class96.Class99 @class = new Class96.Class99();
			@class.method_1(new Class96.Struct8
			{
				int_0 = num2,
				double_0 = class98_0.double_0,
				double_1 = (flag ? (class98_0.double_0 + ((double)num - class98_0.double_0)) : class98_0.double_0)
			});
			return @class;
		}

		// Token: 0x06003915 RID: 14613 RVA: 0x0017CD70 File Offset: 0x0017AF70
		[CompilerGenerated]
		private int method_10(int? nullable_0, ref Class96.Class101.<>c__DisplayClass26_0 <>c__DisplayClass26_0_0)
		{
			if (!<>c__DisplayClass26_0_0.forceNotStack)
			{
				return this.method_6(this.method_8(nullable_0, null), nullable_0, null, null, null, Array.Empty<Class96.Class99>());
			}
			return this.method_6(this.method_8(nullable_0, null), nullable_0, null, null, null, new Class96.Class99[]
			{
				this.class99_0
			});
		}

		// Token: 0x04002A44 RID: 10820
		private readonly Class96.Class100 class100_0;

		// Token: 0x04002A45 RID: 10821
		private readonly Class96.Class104 class104_0;

		// Token: 0x04002A46 RID: 10822
		private readonly int int_0;

		// Token: 0x04002A47 RID: 10823
		private readonly int int_1;

		// Token: 0x04002A48 RID: 10824
		private readonly double double_0;

		// Token: 0x04002A49 RID: 10825
		private Class96.Class99 class99_0 = new Class96.Class99();

		// Token: 0x04002A4A RID: 10826
		private readonly Queue<double> queue_0 = new Queue<double>();

		// Token: 0x04002A4B RID: 10827
		private double double_1 = 2147483647.0;

		// Token: 0x04002A4C RID: 10828
		private double double_2;

		// Token: 0x04002A4D RID: 10829
		private float float_0;

		// Token: 0x04002A4E RID: 10830
		private float float_1;

		// Token: 0x04002A4F RID: 10831
		private Class96.Enum13 enum13_0 = Class96.Enum13.Stair;

		// Token: 0x020007A0 RID: 1952
		private sealed class Class102
		{
			// Token: 0x06003916 RID: 14614 RVA: 0x0017CDE0 File Offset: 0x0017AFE0
			public Class102(Class96.Class101 class101_1, Class96.Class98 class98_1, double double_0, float float_0, float float_1, double double_1, Class96.Enum13 enum13_2)
			{
				this.class101_0 = class101_1;
				this.class98_0 = class98_1;
				this.class99_0 = class101_1.class99_0;
				this.enum13_1 = enum13_2;
				double num = Class96.smethod_3(this.class101_0.class100_0.list_0, this.class98_0.double_0, (this.class101_0.class100_0.list_0.Count > 0) ? this.class101_0.class100_0.list_0[0].double_1 : 1000.0);
				bool flag = Class96.smethod_3(this.class101_0.class100_0.list_2, this.class98_0.double_0, 0.0) != 0.0;
				float num2 = this.class98_0.float_0 - float_0;
				float num3 = this.class98_0.float_1 - float_1;
				float num4 = (float)Math.Sqrt((double)(num2 * num2 + num3 * num3));
				double num5 = this.class98_0.double_0 - double_0;
				if (num5 <= 80.0)
				{
					this.enum13_0 |= (Class96.Enum13.ForceNotStack | Class96.Enum13.KeepSingle);
				}
				else if (num5 <= 95.0)
				{
					this.enum13_0 |= (Class96.Enum13.ForceNotStack | Class96.Enum13.KeepSingle | enum13_2);
				}
				else if (num5 <= 105.0)
				{
					this.enum13_0 |= (Class96.Enum13.ForceNotStack | Class96.Enum13.LowProbability);
				}
				else if (num5 <= 125.0)
				{
					this.enum13_0 |= Class96.Enum13.ForceNotStack;
				}
				else if (num5 <= 135.0 && num4 < 20f)
				{
					this.enum13_0 |= (Class96.Enum13.KeepSingle | Class96.Enum13.Cycle);
				}
				else if (num5 <= 150.0 && num4 < 20f)
				{
					this.enum13_0 |= (Class96.Enum13.ForceStack | Class96.Enum13.LowProbability);
				}
				else if (num4 < 20f && double_1 >= num / 2.5)
				{
					this.enum13_0 |= (Class96.Enum13.LowProbability | Class96.Enum13.Reverse);
				}
				else if (double_1 >= num / 2.5 && !flag)
				{
					this.enum13_0 |= Class96.Enum13.LowProbability;
				}
				if ((this.enum13_0 & Class96.Enum13.KeepSingle) == Class96.Enum13.None)
				{
					if (Class96.Class101.smethod_1(this.class98_0.int_0, 4) && this.class101_0.int_0 != 8)
					{
						this.enum13_0 |= Class96.Enum13.Mirror;
						return;
					}
					if (Class96.Class101.smethod_1(this.class98_0.int_0, 8))
					{
						this.enum13_0 |= Class96.Enum13.Gathered;
					}
				}
			}

			// Token: 0x06003917 RID: 14615 RVA: 0x00029823 File Offset: 0x00027A23
			private bool method_0(Class96.Enum13 enum13_2)
			{
				return (this.enum13_0 & enum13_2) > Class96.Enum13.None;
			}

			// Token: 0x06003918 RID: 14616 RVA: 0x0017D070 File Offset: 0x0017B270
			public Class96.Class99 method_1()
			{
				Class96.Class99 @class = this.method_2();
				foreach (Class96.Struct8 @struct in @class.list_0)
				{
					if (this.method_0(Class96.Enum13.Stair) && @struct.int_0 == this.class101_0.int_0 - 1)
					{
						this.enum13_1 = Class96.Enum13.ReverseStair;
					}
					if (this.method_0(Class96.Enum13.ReverseStair) && @struct.int_0 == this.class101_0.int_1)
					{
						this.enum13_1 = Class96.Enum13.Stair;
					}
				}
				return @class;
			}

			// Token: 0x06003919 RID: 14617 RVA: 0x0017D120 File Offset: 0x0017B320
			private Class96.Class99 method_2()
			{
				Class96.Class99 @class = new Class96.Class99();
				if (this.class101_0.int_0 == 1)
				{
					this.method_9(@class, 0);
					return @class;
				}
				int num = (this.class99_0.list_0.Count > 0) ? this.class99_0.list_0[0].int_0 : 0;
				if (this.method_0(Class96.Enum13.Reverse) && this.class99_0.list_0.Count > 0)
				{
					for (int i = this.class101_0.int_1; i < this.class101_0.int_0; i++)
					{
						if (this.class99_0.method_0(i))
						{
							this.method_9(@class, this.class101_0.int_1 + this.class101_0.int_0 - i - 1);
						}
					}
					return @class;
				}
				if (this.method_0(Class96.Enum13.Cycle) && this.class99_0.list_0.Count == 1 && (this.class101_0.int_0 != 8 || num != 0) && (this.class101_0.int_0 % 2 == 0 || num != this.class101_0.int_0 / 2))
				{
					this.method_9(@class, this.class101_0.int_1 + this.class101_0.int_0 - num - 1);
					return @class;
				}
				if (this.method_0(Class96.Enum13.ForceStack) && this.class99_0.list_0.Count > 0)
				{
					for (int j = this.class101_0.int_1; j < this.class101_0.int_0; j++)
					{
						if (this.class99_0.method_0(j))
						{
							this.method_9(@class, j);
						}
					}
					return @class;
				}
				if (this.class99_0.list_0.Count == 1)
				{
					if (this.method_0(Class96.Enum13.Stair))
					{
						int num2 = num + 1;
						if (num2 == this.class101_0.int_0)
						{
							num2 = this.class101_0.int_1;
						}
						this.method_9(@class, num2);
						return @class;
					}
					if (this.method_0(Class96.Enum13.ReverseStair))
					{
						int num3 = num - 1;
						if (num3 == this.class101_0.int_1 - 1)
						{
							num3 = this.class101_0.int_0 - 1;
						}
						this.method_9(@class, num3);
						return @class;
					}
				}
				if (this.method_0(Class96.Enum13.KeepSingle))
				{
					return this.method_3(1);
				}
				if (this.method_0(Class96.Enum13.Mirror))
				{
					if (this.class101_0.double_0 > 6.5)
					{
						return this.method_6(0.12, 0.38, 0.12);
					}
					if (this.class101_0.double_0 > 4.0)
					{
						return this.method_6(0.12, 0.17, 0.0);
					}
					return this.method_6(0.12, 0.0, 0.0);
				}
				else if (this.class101_0.double_0 > 6.5)
				{
					if (!this.method_0(Class96.Enum13.LowProbability))
					{
						return this.method_5(1.0, 0.62, 0.0, 0.0);
					}
					return this.method_5(0.78, 0.42, 0.0, 0.0);
				}
				else if (this.class101_0.double_0 > 4.0)
				{
					if (!this.method_0(Class96.Enum13.LowProbability))
					{
						return this.method_5(0.52, 0.15, 0.0, 0.0);
					}
					return this.method_5(0.35, 0.08, 0.0, 0.0);
				}
				else
				{
					if (this.class101_0.double_0 <= 2.0)
					{
						return this.method_5(0.0, 0.0, 0.0, 0.0);
					}
					if (!this.method_0(Class96.Enum13.LowProbability))
					{
						return this.method_5(0.45, 0.0, 0.0, 0.0);
					}
					return this.method_5(0.18, 0.0, 0.0, 0.0);
				}
			}

			// Token: 0x0600391A RID: 14618 RVA: 0x0017D578 File Offset: 0x0017B778
			private Class96.Class99 method_3(int int_0)
			{
				Class96.Class99 @class = new Class96.Class99();
				bool flag;
				if (!(flag = !this.method_0(Class96.Enum13.ForceNotStack)))
				{
					int_0 = Math.Min(int_0, this.class101_0.int_0 - this.class101_0.int_1 - this.class99_0.ColumnWithObjects);
				}
				int num = this.class101_0.method_4(this.class98_0.float_0, true);
				for (int i = 0; i < int_0; i++)
				{
					num = (flag ? this.class101_0.method_6(num, null, null, new Func<int, int>(this.method_4), null, new Class96.Class99[]
					{
						@class
					}) : this.class101_0.method_6(num, null, null, new Func<int, int>(this.method_4), null, new Class96.Class99[]
					{
						@class,
						this.class99_0
					}));
					this.method_9(@class, num);
				}
				return @class;
			}

			// Token: 0x0600391B RID: 14619 RVA: 0x0017D674 File Offset: 0x0017B874
			private int method_4(int int_0)
			{
				if (this.method_0(Class96.Enum13.Gathered))
				{
					int_0++;
					if (int_0 == this.class101_0.int_0)
					{
						int_0 = this.class101_0.int_1;
					}
				}
				else
				{
					int_0 = this.class101_0.method_8(null, null);
				}
				return int_0;
			}

			// Token: 0x1700029B RID: 667
			// (get) Token: 0x0600391C RID: 14620 RVA: 0x00029830 File Offset: 0x00027A30
			private bool HasSpecialColumn
			{
				get
				{
					return Class96.Class101.smethod_1(this.class98_0.int_0, 8) && Class96.Class101.smethod_1(this.class98_0.int_0, 4);
				}
			}

			// Token: 0x0600391D RID: 14621 RVA: 0x0017D6D0 File Offset: 0x0017B8D0
			private Class96.Class99 method_5(double double_0, double double_1, double double_2, double double_3)
			{
				Class96.Class99 @class = new Class96.Class99();
				@class.method_2(this.method_3(this.method_7(double_0, double_1, double_2, double_3)));
				if (this.class101_0.int_1 > 0 && this.HasSpecialColumn)
				{
					this.method_9(@class, 0);
				}
				return @class;
			}

			// Token: 0x0600391E RID: 14622 RVA: 0x0017D71C File Offset: 0x0017B91C
			private Class96.Class99 method_6(double double_0, double double_1, double double_2)
			{
				if (this.method_0(Class96.Enum13.ForceNotStack))
				{
					return this.method_5(0.5 + double_1 / 2.0, double_1, (double_1 + double_2) / 2.0, double_2);
				}
				Class96.Class99 @class = new Class96.Class99();
				bool flag;
				int num = this.method_8(double_0, double_1, double_2, out flag);
				int value = ((this.class101_0.int_0 % 2 == 0) ? this.class101_0.int_0 : (this.class101_0.int_0 - 1)) / 2;
				int num2 = this.class101_0.method_8(null, new int?(value));
				for (int i = 0; i < num; i++)
				{
					num2 = this.class101_0.method_6(num2, null, new int?(value), null, null, new Class96.Class99[]
					{
						@class
					});
					this.method_9(@class, num2);
					this.method_9(@class, this.class101_0.int_1 + this.class101_0.int_0 - num2 - 1);
				}
				if (flag)
				{
					this.method_9(@class, this.class101_0.int_0 / 2);
				}
				if (this.class101_0.int_1 > 0 && this.HasSpecialColumn)
				{
					this.method_9(@class, 0);
				}
				return @class;
			}

			// Token: 0x0600391F RID: 14623 RVA: 0x0017D858 File Offset: 0x0017BA58
			private int method_7(double double_0, double double_1, double double_2, double double_3)
			{
				switch (this.class101_0.int_0)
				{
				case 2:
					double_0 = 0.0;
					double_1 = 0.0;
					double_2 = 0.0;
					double_3 = 0.0;
					break;
				case 3:
					double_0 = Math.Min(double_0, 0.1);
					double_1 = 0.0;
					double_2 = 0.0;
					double_3 = 0.0;
					break;
				case 4:
					double_0 = Math.Min(double_0, 0.23);
					double_1 = Math.Min(double_1, 0.04);
					double_2 = 0.0;
					double_3 = 0.0;
					break;
				case 5:
					double_1 = Math.Min(double_1, 0.15);
					double_2 = Math.Min(double_2, 0.03);
					double_3 = 0.0;
					break;
				}
				if (Class96.Class101.smethod_1(this.class98_0.int_0, 8))
				{
					double_0 = 1.0;
				}
				return this.class101_0.method_5(double_0, double_1, double_2, double_3, 0.0);
			}

			// Token: 0x06003920 RID: 14624 RVA: 0x0017D994 File Offset: 0x0017BB94
			private int method_8(double double_0, double double_1, double double_2, out bool bool_0)
			{
				switch (this.class101_0.int_0)
				{
				case 2:
					double_0 = 0.0;
					double_1 = 0.0;
					double_2 = 0.0;
					break;
				case 3:
					double_0 = Math.Min(double_0, 0.03);
					double_1 = 0.0;
					double_2 = 0.0;
					break;
				case 4:
					double_0 = 0.0;
					double_1 = 1.0 - Math.Max((1.0 - double_1) * 2.0, 0.8);
					double_2 = 0.0;
					break;
				case 5:
					double_0 = Math.Min(double_0, 0.03);
					double_2 = 0.0;
					break;
				case 6:
					double_0 = 0.0;
					double_1 = 1.0 - Math.Max((1.0 - double_1) * 2.0, 0.5);
					double_2 = 1.0 - Math.Max((1.0 - double_2) * 2.0, 0.85);
					break;
				}
				double_1 = Math.Max(0.0, Math.Min(1.0, double_1));
				double_2 = Math.Max(0.0, Math.Min(1.0, double_2));
				double num = this.class101_0.class104_0.method_1();
				int num2 = this.class101_0.method_5(double_1, double_2, 0.0, 0.0, 0.0);
				bool_0 = (this.class101_0.int_0 % 2 != 0 && num2 != 3 && num > 1.0 - double_0);
				return num2;
			}

			// Token: 0x06003921 RID: 14625 RVA: 0x0017DB94 File Offset: 0x0017BD94
			private void method_9(Class96.Class99 class99_1, int int_0)
			{
				class99_1.method_1(new Class96.Struct8
				{
					int_0 = int_0,
					double_0 = this.class98_0.double_0,
					double_1 = this.class98_0.double_0
				});
			}

			// Token: 0x04002A50 RID: 10832
			private readonly Class96.Class101 class101_0;

			// Token: 0x04002A51 RID: 10833
			private readonly Class96.Class98 class98_0;

			// Token: 0x04002A52 RID: 10834
			private readonly Class96.Enum13 enum13_0;

			// Token: 0x04002A53 RID: 10835
			private readonly Class96.Class99 class99_0;

			// Token: 0x04002A54 RID: 10836
			public Class96.Enum13 enum13_1;
		}

		// Token: 0x020007A1 RID: 1953
		private sealed class Class103
		{
			// Token: 0x06003922 RID: 14626 RVA: 0x0017DBDC File Offset: 0x0017BDDC
			public Class103(Class96.Class101 class101_1, Class96.Class98 class98_1)
			{
				this.class101_0 = class101_1;
				this.class98_0 = class98_1;
				this.class99_0 = class101_1.class99_0;
				this.enum13_0 = Class96.Enum13.None;
				if (Class96.smethod_3(this.class101_0.class100_0.list_2, this.class98_0.double_0, 0.0) == 0.0)
				{
					this.enum13_0 = Class96.Enum13.LowProbability;
				}
				double num = Class96.smethod_3(this.class101_0.class100_0.list_0, this.class98_0.double_0, (this.class101_0.class100_0.list_0.Count > 0) ? this.class101_0.class100_0.list_0[0].double_1 : 1000.0);
				double num2 = -100.0 / this.class98_0.double_3;
				double num3 = (num2 < 0.0) ? ((double)Math.Max(10f, Math.Min(10000f, (float)(-(float)num2))) / 100.0) : 1.0;
				double num4 = num * num3;
				this.int_3 = this.class98_0.int_1 + 1;
				this.int_0 = (int)Math.Round(this.class98_0.double_0);
				double double_ = this.class98_0.double_1;
				this.int_1 = (int)Math.Floor((double)this.int_0 + double_ * num4 * (double)this.int_3 * 0.01 / this.class101_0.class100_0.double_0);
				this.int_2 = (this.int_1 - this.int_0) / this.int_3;
			}

			// Token: 0x06003923 RID: 14627 RVA: 0x00029858 File Offset: 0x00027A58
			private bool method_0(Class96.Enum13 enum13_1)
			{
				return (this.enum13_0 & enum13_1) > Class96.Enum13.None;
			}

			// Token: 0x06003924 RID: 14628 RVA: 0x0017DD88 File Offset: 0x0017BF88
			public IEnumerable<Class96.Class99> method_1()
			{
				Class96.Class99 @class = this.method_2();
				if (@class.list_0.Count == 1)
				{
					return new Class96.Class99[]
					{
						@class
					};
				}
				Class96.Class99 class2 = new Class96.Class99();
				Class96.Class99 class3 = new Class96.Class99();
				foreach (Class96.Struct8 @struct in @class.list_0)
				{
					if (this.int_1 != (int)Math.Round(@struct.double_1))
					{
						class2.method_1(@struct);
					}
					else
					{
						class3.method_1(@struct);
					}
				}
				return new Class96.Class99[]
				{
					class2,
					class3
				};
			}

			// Token: 0x06003925 RID: 14629 RVA: 0x0017DE38 File Offset: 0x0017C038
			private Class96.Class99 method_2()
			{
				if (this.class101_0.int_0 == 1)
				{
					Class96.Class99 @class = new Class96.Class99();
					this.method_11(@class, 0, this.int_0, this.int_1);
					return @class;
				}
				if (this.int_3 > 1)
				{
					if (this.int_2 <= 90)
					{
						return this.method_3(this.int_0, 1);
					}
					if (this.int_2 <= 120)
					{
						this.enum13_0 |= Class96.Enum13.ForceNotStack;
						return this.method_4(this.int_0, this.int_3 + 1);
					}
					if (this.int_2 <= 160)
					{
						return this.method_5(this.int_0);
					}
					if (this.int_2 <= 200 && this.class101_0.double_0 > 3.0)
					{
						return this.method_6(this.int_0);
					}
					if ((double)(this.int_1 - this.int_0) >= 4000.0)
					{
						return this.method_7(this.int_0, 0.23, 0.0, 0.0);
					}
					if (this.int_2 > 400 && this.int_3 < this.class101_0.int_0 - 1 - this.class101_0.int_1)
					{
						return this.method_8(this.int_0);
					}
					return this.method_9(this.int_0);
				}
				else
				{
					if (this.int_2 <= 110)
					{
						if (this.class99_0.ColumnWithObjects < this.class101_0.int_0)
						{
							this.enum13_0 |= Class96.Enum13.ForceNotStack;
						}
						else
						{
							this.enum13_0 &= ~Class96.Enum13.ForceNotStack;
						}
						return this.method_4(this.int_0, (this.int_2 < 80) ? 1 : 2);
					}
					if (this.class101_0.double_0 > 6.5)
					{
						if (!this.method_0(Class96.Enum13.LowProbability))
						{
							return this.method_7(this.int_0, 0.85, 0.36, 0.03);
						}
						return this.method_7(this.int_0, 0.78, 0.3, 0.0);
					}
					else if (this.class101_0.double_0 > 4.0)
					{
						if (!this.method_0(Class96.Enum13.LowProbability))
						{
							return this.method_7(this.int_0, 0.56, 0.18, 0.0);
						}
						return this.method_7(this.int_0, 0.43, 0.08, 0.0);
					}
					else if (this.class101_0.double_0 > 2.5)
					{
						if (!this.method_0(Class96.Enum13.LowProbability))
						{
							return this.method_7(this.int_0, 0.37, 0.08, 0.0);
						}
						return this.method_7(this.int_0, 0.3, 0.0, 0.0);
					}
					else
					{
						if (!this.method_0(Class96.Enum13.LowProbability))
						{
							return this.method_7(this.int_0, 0.27, 0.0, 0.0);
						}
						return this.method_7(this.int_0, 0.17, 0.0, 0.0);
					}
				}
			}

			// Token: 0x06003926 RID: 14630 RVA: 0x0017E194 File Offset: 0x0017C394
			private Class96.Class99 method_3(int int_4, int int_5)
			{
				Class96.Class99 @class = new Class96.Class99();
				int num = this.class101_0.int_0 - this.class101_0.int_1 - this.class99_0.ColumnWithObjects;
				int int_6 = this.class101_0.method_8(null, null);
				for (int i = 0; i < Math.Min(num, int_5); i++)
				{
					int_6 = this.class101_0.method_7(int_6, new Class96.Class99[]
					{
						@class,
						this.class99_0
					});
					this.method_11(@class, int_6, int_4, this.int_1);
				}
				for (int j = 0; j < int_5 - num; j++)
				{
					int_6 = this.class101_0.method_7(int_6, new Class96.Class99[]
					{
						@class
					});
					this.method_11(@class, int_6, int_4, this.int_1);
				}
				return @class;
			}

			// Token: 0x06003927 RID: 14631 RVA: 0x0017E268 File Offset: 0x0017C468
			private Class96.Class99 method_4(int int_4, int int_5)
			{
				Class96.Class99 @class = new Class96.Class99();
				int num = this.class101_0.method_4(this.class98_0.float_0, true);
				if (this.method_0(Class96.Enum13.ForceNotStack) && this.class99_0.ColumnWithObjects < this.class101_0.int_0)
				{
					num = this.class101_0.method_7(num, new Class96.Class99[]
					{
						this.class99_0
					});
				}
				int previous2 = num;
				for (int i = 0; i < int_5; i++)
				{
					this.method_11(@class, num, int_4, int_4);
					int previous = previous2;
					num = this.class101_0.method_6(num, null, null, null, (int int_0) => int_0 != previous, Array.Empty<Class96.Class99>());
					previous2 = num;
					int_4 += this.int_2;
				}
				return @class;
			}

			// Token: 0x06003928 RID: 14632 RVA: 0x0017E338 File Offset: 0x0017C538
			private Class96.Class99 method_5(int int_4)
			{
				Class96.Class99 @class = new Class96.Class99();
				int num = this.class101_0.method_4(this.class98_0.float_0, true);
				bool flag = this.class101_0.class104_0.method_1() > 0.5;
				for (int i = 0; i <= this.int_3; i++)
				{
					this.method_11(@class, num, int_4, int_4);
					int_4 += this.int_2;
					if (flag)
					{
						if (num >= this.class101_0.int_0 - 1)
						{
							flag = false;
							num--;
						}
						else
						{
							num++;
						}
					}
					else if (num <= this.class101_0.int_1)
					{
						flag = true;
						num++;
					}
					else
					{
						num--;
					}
				}
				return @class;
			}

			// Token: 0x06003929 RID: 14633 RVA: 0x0017E3E0 File Offset: 0x0017C5E0
			private Class96.Class99 method_6(int int_4)
			{
				Class96.Class99 @class = new Class96.Class99();
				bool flag = this.class101_0.int_0 >= 4 && this.class101_0.int_0 <= 8;
				int num = this.class101_0.class104_0.Next(1, this.class101_0.int_0 - ((flag > false) ? 1 : 0));
				int num2 = this.class101_0.method_4(this.class98_0.float_0, true);
				for (int i = 0; i <= this.int_3; i++)
				{
					this.method_11(@class, num2, int_4, int_4);
					num2 += num;
					if (num2 >= this.class101_0.int_0 - this.class101_0.int_1)
					{
						num2 = num2 - this.class101_0.int_0 - this.class101_0.int_1 + ((flag > false) ? 1 : 0);
					}
					num2 += this.class101_0.int_1;
					if (this.class101_0.int_0 > 2)
					{
						this.method_11(@class, num2, int_4, int_4);
					}
					num2 = this.class101_0.method_8(null, null);
					int_4 += this.int_2;
				}
				return @class;
			}

			// Token: 0x0600392A RID: 14634 RVA: 0x0017E504 File Offset: 0x0017C704
			private Class96.Class99 method_7(int int_4, double double_0, double double_1, double double_2)
			{
				switch (this.class101_0.int_0)
				{
				case 2:
					double_0 = 0.0;
					double_1 = 0.0;
					double_2 = 0.0;
					break;
				case 3:
					double_0 = Math.Min(double_0, 0.1);
					double_1 = 0.0;
					double_2 = 0.0;
					break;
				case 4:
					double_0 = Math.Min(double_0, 0.3);
					double_1 = Math.Min(double_1, 0.04);
					double_2 = 0.0;
					break;
				case 5:
					double_0 = Math.Min(double_0, 0.34);
					double_1 = Math.Min(double_1, 0.1);
					double_2 = Math.Min(double_2, 0.03);
					break;
				}
				if (!this.method_0(Class96.Enum13.LowProbability) & (Class96.Class101.Class103.smethod_0(this.class98_0.int_0) || Class96.Class101.Class103.smethod_0(this.method_10(this.int_0))))
				{
					double_0 = 1.0;
				}
				return this.method_3(int_4, this.class101_0.method_5(double_0, double_1, double_2, 0.0, 0.0));
			}

			// Token: 0x0600392B RID: 14635 RVA: 0x00029865 File Offset: 0x00027A65
			private static bool smethod_0(int int_4)
			{
				return Class96.Class101.smethod_1(int_4, 8) || Class96.Class101.smethod_1(int_4, 4);
			}

			// Token: 0x0600392C RID: 14636 RVA: 0x0017E654 File Offset: 0x0017C854
			private Class96.Class99 method_8(int int_4)
			{
				Class96.Class99 @class = new Class96.Class99();
				int num = Math.Min(this.int_3, this.class101_0.int_0);
				int int_5 = int_4 + this.int_2 * this.int_3;
				int int_6 = this.class101_0.method_4(this.class98_0.float_0, true);
				if (this.method_0(Class96.Enum13.ForceNotStack) && this.class99_0.ColumnWithObjects < this.class101_0.int_0)
				{
					int_6 = this.class101_0.method_7(int_6, new Class96.Class99[]
					{
						this.class99_0
					});
				}
				for (int i = 0; i < num; i++)
				{
					int_6 = this.class101_0.method_7(int_6, new Class96.Class99[]
					{
						@class
					});
					this.method_11(@class, int_6, int_4, int_5);
					int_4 += this.int_2;
				}
				return @class;
			}

			// Token: 0x0600392D RID: 14637 RVA: 0x0017E720 File Offset: 0x0017C920
			private Class96.Class99 method_9(int int_4)
			{
				Class96.Class99 @class = new Class96.Class99();
				int holdColumn = this.class101_0.method_4(this.class98_0.float_0, true);
				if (this.method_0(Class96.Enum13.ForceNotStack) && this.class99_0.ColumnWithObjects < this.class101_0.int_0)
				{
					holdColumn = this.class101_0.method_7(holdColumn, new Class96.Class99[]
					{
						this.class99_0
					});
				}
				this.method_11(@class, holdColumn, int_4, this.int_1);
				int num = this.class101_0.method_8(null, null);
				int num2;
				if (this.class101_0.double_0 > 6.5)
				{
					num2 = this.class101_0.method_5(0.63, 0.0, 0.0, 0.0, 0.0);
				}
				else if (this.class101_0.double_0 > 4.0)
				{
					num2 = this.class101_0.method_5((this.class101_0.int_0 < 6) ? 0.12 : 0.45, 0.0, 0.0, 0.0, 0.0);
				}
				else if (this.class101_0.double_0 > 2.5)
				{
					num2 = this.class101_0.method_5((this.class101_0.int_0 < 6) ? 0.0 : 0.24, 0.0, 0.0, 0.0, 0.0);
				}
				else
				{
					num2 = 0;
				}
				num2 = Math.Min(this.class101_0.int_0 - 1, num2);
				int num3 = this.method_10(int_4);
				bool flag = !Class96.Class101.smethod_1(num3, 2) && !Class96.Class101.smethod_1(num3, 4) && !Class96.Class101.smethod_1(num3, 8);
				Class96.Class99 class2 = new Class96.Class99();
				Func<int, bool> <>9__0;
				for (int i = 0; i <= this.int_3; i++)
				{
					if (!flag || int_4 != this.int_0)
					{
						for (int j = 0; j < num2; j++)
						{
							Class96.Class101 class3 = this.class101_0;
							int num4 = num;
							int? nullable_ = null;
							int? nullable_2 = null;
							Func<int, int> func_ = null;
							Func<int, bool> func_2;
							if ((func_2 = <>9__0) == null)
							{
								func_2 = (<>9__0 = ((int int_0) => int_0 != holdColumn));
							}
							num = class3.method_6(num4, nullable_, nullable_2, func_, func_2, new Class96.Class99[]
							{
								class2
							});
							this.method_11(class2, num, int_4, int_4);
						}
					}
					@class.method_2(class2);
					class2.method_3();
					int_4 += this.int_2;
				}
				return @class;
			}

			// Token: 0x0600392E RID: 14638 RVA: 0x0017E9F0 File Offset: 0x0017CBF0
			private int method_10(int int_4)
			{
				int num = (this.int_2 == 0) ? 0 : ((int_4 - this.int_0) / this.int_2);
				List<int> list_ = this.class98_0.list_0;
				if (list_ == null)
				{
					return this.class98_0.int_0;
				}
				if (num < 0 || num >= list_.Count)
				{
					throw new InvalidOperationException();
				}
				return list_[num];
			}

			// Token: 0x0600392F RID: 14639 RVA: 0x0017EA50 File Offset: 0x0017CC50
			private void method_11(Class96.Class99 class99_1, int int_4, int int_5, int int_6)
			{
				class99_1.method_1(new Class96.Struct8
				{
					int_0 = int_4,
					double_0 = (double)int_5,
					double_1 = (double)int_6
				});
			}

			// Token: 0x04002A55 RID: 10837
			private readonly Class96.Class101 class101_0;

			// Token: 0x04002A56 RID: 10838
			private readonly Class96.Class98 class98_0;

			// Token: 0x04002A57 RID: 10839
			private readonly Class96.Class99 class99_0;

			// Token: 0x04002A58 RID: 10840
			private Class96.Enum13 enum13_0;

			// Token: 0x04002A59 RID: 10841
			public readonly int int_0;

			// Token: 0x04002A5A RID: 10842
			public readonly int int_1;

			// Token: 0x04002A5B RID: 10843
			public readonly int int_2;

			// Token: 0x04002A5C RID: 10844
			public readonly int int_3;
		}
	}

	// Token: 0x020007A7 RID: 1959
	private sealed class Class104
	{
		// Token: 0x0600393A RID: 14650 RVA: 0x000298CF File Offset: 0x00027ACF
		public Class104(int int_0)
		{
			this.uint_1 = (uint)int_0;
		}

		// Token: 0x0600393B RID: 14651 RVA: 0x0017EAD0 File Offset: 0x0017CCD0
		private uint method_0()
		{
			uint num = this.uint_1 ^ this.uint_1 << 11;
			this.uint_1 = this.uint_2;
			this.uint_2 = this.uint_3;
			this.uint_3 = this.uint_4;
			return this.uint_4 = (this.uint_4 ^ this.uint_4 >> 19 ^ num ^ num >> 8);
		}

		// Token: 0x0600393C RID: 14652 RVA: 0x000298FF File Offset: 0x00027AFF
		private int Next()
		{
			return (int)(2147483647U & this.method_0());
		}

		// Token: 0x0600393D RID: 14653 RVA: 0x0002990D File Offset: 0x00027B0D
		public int Next(int int_0, int int_1)
		{
			return (int)((double)int_0 + this.method_1() * (double)(int_1 - int_0));
		}

		// Token: 0x0600393E RID: 14654 RVA: 0x0002991E File Offset: 0x00027B1E
		public double method_1()
		{
			return 4.656612873077393E-10 * (double)this.Next();
		}

		// Token: 0x04002A69 RID: 10857
		private const double double_0 = 4.656612873077393E-10;

		// Token: 0x04002A6A RID: 10858
		private const uint uint_0 = 2147483647U;

		// Token: 0x04002A6B RID: 10859
		private uint uint_1;

		// Token: 0x04002A6C RID: 10860
		private uint uint_2 = 842502087U;

		// Token: 0x04002A6D RID: 10861
		private uint uint_3 = 3579807591U;

		// Token: 0x04002A6E RID: 10862
		private uint uint_4 = 273326509U;
	}
}
