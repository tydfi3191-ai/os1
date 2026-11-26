using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000728 RID: 1832
[Attribute2]
public static class GClass985
{
	// Token: 0x06003623 RID: 13859 RVA: 0x001696D4 File Offset: 0x001678D4
	private static int smethod_0<T>(List<T> list_0, double double_4, Func<T, double> func_0, out bool bool_0)
	{
		int i = 0;
		int num = list_0.Count;
		while (i < num)
		{
			int num2 = (i + num) / 2;
			int num3 = func_0(list_0[num2]).CompareTo(double_4);
			if (num3 == 0)
			{
				bool_0 = true;
				return num2;
			}
			if (num3 < 0)
			{
				i = num2 + 1;
			}
			else
			{
				num = num2;
			}
		}
		bool_0 = false;
		return i;
	}

	// Token: 0x06003624 RID: 13860 RVA: 0x00169728 File Offset: 0x00167928
	private static GClass985.Class88 smethod_1(List<GClass985.Class88> list_0, double double_4)
	{
		bool flag;
		int num = GClass985.smethod_0<GClass985.Class88>(list_0, double_4, (GClass985.Class88 class88_0) => class88_0.double_0, out flag);
		if (!flag)
		{
			num = Math.Max(0, num - 1);
		}
		if (num >= list_0.Count)
		{
			return null;
		}
		return list_0[num];
	}

	// Token: 0x06003625 RID: 13861 RVA: 0x00169780 File Offset: 0x00167980
	private static GClass985.Class89 smethod_2(List<GClass985.Class89> list_0, double double_4)
	{
		bool flag;
		int num = GClass985.smethod_0<GClass985.Class89>(list_0, double_4, (GClass985.Class89 class89_0) => class89_0.double_0, out flag);
		if (flag)
		{
			return list_0[num];
		}
		if (num <= 0)
		{
			return null;
		}
		return list_0[num - 1];
	}

	// Token: 0x06003626 RID: 13862 RVA: 0x001697D0 File Offset: 0x001679D0
	private static double smethod_3(string string_0, double double_4)
	{
		double num = double.Parse(string_0.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture);
		if (num < -double_4 || num > double_4)
		{
			throw new FormatException("number out of range");
		}
		return num;
	}

	// Token: 0x06003627 RID: 13863 RVA: 0x00027EAF File Offset: 0x000260AF
	private static int smethod_4(double double_4)
	{
		if (double.IsNaN(double_4))
		{
			return 0;
		}
		if (double_4 >= 2147483647.0)
		{
			return int.MaxValue;
		}
		if (double_4 > -2147483648.0)
		{
			return (int)double_4;
		}
		return int.MinValue;
	}

	// Token: 0x06003628 RID: 13864 RVA: 0x00169808 File Offset: 0x00167A08
	private static string smethod_5(string string_0)
	{
		int num = string_0.IndexOf("//", StringComparison.Ordinal);
		return ((num >= 0) ? string_0.Substring(0, num) : string_0).TrimEnd(Array.Empty<char>());
	}

	// Token: 0x06003629 RID: 13865 RVA: 0x0016983C File Offset: 0x00167A3C
	private static GClass985.Class91 smethod_6(byte[] byte_0)
	{
		GClass985.Class91 result;
		try
		{
			string @string = Encoding.UTF8.GetString(byte_0);
			GClass985.Class91 @class = new GClass985.Class91();
			GClass985.Class92 class2 = new GClass985.Class92
			{
				class91_0 = @class
			};
			string a = null;
			int num = 0;
			using (StringReader stringReader = new StringReader(@string))
			{
				bool flag = true;
				string text;
				while ((text = stringReader.ReadLine()) != null)
				{
					string text2 = text.Trim().TrimStart(new char[]
					{
						'﻿'
					});
					if (flag)
					{
						flag = false;
						if (text2.StartsWith("osu file format v", StringComparison.Ordinal))
						{
							string s = GClass985.smethod_5(text2.Substring("osu file format v".Length)).Trim();
							@class.int_0 = int.Parse(s, NumberStyles.Integer, CultureInfo.InvariantCulture);
							continue;
						}
					}
					if (text2.Length != 0)
					{
						string a2;
						string s2;
						if (text2.StartsWith("[", StringComparison.Ordinal) && text2.EndsWith("]", StringComparison.Ordinal))
						{
							a = text2.Substring(1, text2.Length - 2);
						}
						else if (!(a == "General"))
						{
							if (!(a == "Difficulty"))
							{
								if (!(a == "TimingPoints"))
								{
									if (a == "HitObjects")
									{
										GClass985.smethod_10(@class, text2, num++);
									}
								}
								else
								{
									GClass985.smethod_9(class2, text2);
								}
							}
							else
							{
								GClass985.smethod_8(@class, text2);
							}
						}
						else if (GClass985.smethod_7(text2, out a2, out s2) && a2 == "Mode")
						{
							@class.int_1 = int.Parse(s2, NumberStyles.Integer, CultureInfo.InvariantCulture);
						}
					}
				}
			}
			class2.method_1();
			List<GClass985.Class90> list = new List<GClass985.Class90>(@class.list_2);
			GClass985.smethod_11(list);
			@class.list_2.Clear();
			@class.list_2.AddRange(list);
			result = @class;
		}
		catch (Exception)
		{
			result = null;
		}
		return result;
	}

	// Token: 0x0600362A RID: 13866 RVA: 0x00169A38 File Offset: 0x00167C38
	private static bool smethod_7(string string_0, out string string_1, out string string_2)
	{
		string text = GClass985.smethod_5(string_0);
		int num = text.IndexOf(':');
		if (num < 0)
		{
			string_1 = null;
			string_2 = null;
			return false;
		}
		string_1 = text.Substring(0, num).Trim();
		string_2 = text.Substring(num + 1).Trim();
		return true;
	}

	// Token: 0x0600362B RID: 13867 RVA: 0x00169A84 File Offset: 0x00167C84
	private static void smethod_8(GClass985.Class91 class91_0, string string_0)
	{
		string a;
		string string_;
		if (!GClass985.smethod_7(string_0, out a, out string_))
		{
			return;
		}
		if (!(a == "CircleSize"))
		{
			if (!(a == "OverallDifficulty"))
			{
				if (a == "ApproachRate")
				{
					class91_0.float_2 = (float)GClass985.smethod_3(string_, 2147483647.0);
					class91_0.bool_0 = true;
					return;
				}
				if (a == "SliderMultiplier")
				{
					class91_0.double_0 = GClass985.smethod_3(string_, 2147483647.0);
					return;
				}
				if (!(a == "SliderTickRate"))
				{
					return;
				}
				class91_0.double_1 = GClass985.smethod_3(string_, 2147483647.0);
			}
			else
			{
				class91_0.float_1 = (float)GClass985.smethod_3(string_, 2147483647.0);
				if (!class91_0.bool_0)
				{
					class91_0.float_2 = class91_0.float_1;
					return;
				}
			}
			return;
		}
		class91_0.float_0 = (float)GClass985.smethod_3(string_, 2147483647.0);
	}

	// Token: 0x0600362C RID: 13868 RVA: 0x00169B70 File Offset: 0x00167D70
	private static void smethod_9(GClass985.Class92 class92_0, string string_0)
	{
		string[] array = GClass985.smethod_5(string_0).Split(new char[]
		{
			','
		});
		if (array.Length < 2)
		{
			throw new FormatException("invalid timing point line");
		}
		double num = GClass985.smethod_3(array[0], 2147483647.0);
		double num2 = double.Parse(array[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture);
		if (num2 < -2147483647.0 || num2 > 2147483647.0)
		{
			throw new FormatException("beat length out of range");
		}
		double val = (num2 < 0.0) ? (100.0 / -num2) : 1.0;
		if (array.Length > 2 && int.Parse(array[2].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture) < 1)
		{
			throw new FormatException("invalid time signature");
		}
		bool flag = array.Length <= 6 || (array[6].Length > 0 && array[6][0] == '1');
		GClass985.Class88 class88_ = null;
		if (flag)
		{
			if (double.IsNaN(num2))
			{
				throw new FormatException("timing point beat length is NaN");
			}
			class88_ = new GClass985.Class88
			{
				double_0 = num,
				double_1 = Math.Max(6.0, Math.Min(60000.0, num2))
			};
		}
		GClass985.Class89 class89_ = new GClass985.Class89
		{
			double_0 = num,
			double_1 = Math.Max(0.1, Math.Min(10.0, val)),
			bool_0 = !double.IsNaN(num2)
		};
		class92_0.method_0(num, class88_, null, flag);
		class92_0.method_0(num, null, class89_, flag);
	}

	// Token: 0x0600362D RID: 13869 RVA: 0x00169D10 File Offset: 0x00167F10
	private static void smethod_10(GClass985.Class91 class91_0, string string_0, int int_0)
	{
		string[] array = GClass985.smethod_5(string_0).Split(new char[]
		{
			','
		});
		if (array.Length < 5)
		{
			throw new FormatException("invalid hit object line");
		}
		float num = (float)GClass985.smethod_3(array[0], 131072.0);
		double num2 = (double)((float)GClass985.smethod_3(array[1], 131072.0));
		int num3 = GClass985.smethod_4((double)num);
		int num4 = GClass985.smethod_4(num2);
		GClass985.Class90 @class = new GClass985.Class90
		{
			gstruct84_0 = new GStruct84((float)num3, (float)num4),
			int_1 = num3,
			int_2 = num4,
			double_0 = GClass985.smethod_3(array[2], 2147483647.0),
			int_0 = int_0
		};
		int num5 = int.Parse(array[3].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture);
		if ((num5 & 1) != 0)
		{
			@class.enum11_0 = GClass985.Enum11.Circle;
		}
		else if ((num5 & 2) != 0)
		{
			if (array.Length < 7)
			{
				throw new FormatException("invalid hit object line");
			}
			@class.enum11_0 = GClass985.Enum11.Slider;
			@class.string_0 = array[5];
			int num6 = int.Parse(array[6].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture);
			if (num6 > 9000)
			{
				throw new FormatException("repeat count too high");
			}
			@class.int_3 = Math.Max(0, num6 - 1);
			if (array.Length > 7)
			{
				double num7 = Math.Max(0.0, GClass985.smethod_3(array[7], 131072.0));
				@class.double_1 = num7;
			}
		}
		else if ((num5 & 8) != 0)
		{
			if (array.Length < 6)
			{
				throw new FormatException("invalid hit object line");
			}
			@class.enum11_0 = GClass985.Enum11.Spinner;
		}
		else
		{
			if ((num5 & 128) == 0)
			{
				throw new FormatException("unknown hit object type");
			}
			@class.enum11_0 = GClass985.Enum11.Hold;
		}
		class91_0.list_2.Add(@class);
	}

	// Token: 0x0600362E RID: 13870 RVA: 0x00169EC8 File Offset: 0x001680C8
	private static void smethod_11(List<GClass985.Class90> list_0)
	{
		if (list_0.Count < 2)
		{
			return;
		}
		GClass985.Class90[] class90_ = new GClass985.Class90[list_0.Count];
		GClass985.smethod_12(list_0, class90_, 0, list_0.Count);
	}

	// Token: 0x0600362F RID: 13871 RVA: 0x00169EFC File Offset: 0x001680FC
	private static void smethod_12(List<GClass985.Class90> list_0, GClass985.Class90[] class90_0, int int_0, int int_1)
	{
		if (int_1 - int_0 < 2)
		{
			return;
		}
		int num = (int_0 + int_1) / 2;
		GClass985.smethod_12(list_0, class90_0, int_0, num);
		GClass985.smethod_12(list_0, class90_0, num, int_1);
		int i = int_0;
		int j = num;
		int num2 = int_0;
		while (i < num && j < int_1)
		{
			class90_0[num2++] = ((list_0[j].double_0 < list_0[i].double_0) ? list_0[j++] : list_0[i++]);
		}
		while (i < num)
		{
			class90_0[num2++] = list_0[i++];
		}
		while (j < int_1)
		{
			class90_0[num2++] = list_0[j++];
		}
		for (int k = int_0; k < int_1; k++)
		{
			list_0[k] = class90_0[k];
		}
	}

	// Token: 0x06003630 RID: 13872 RVA: 0x00027EE1 File Offset: 0x000260E1
	private static float smethod_13(float float_13)
	{
		return (float)Math.Pow((double)float_13, 0.9900000095367432);
	}

	// Token: 0x06003631 RID: 13873 RVA: 0x00169FC0 File Offset: 0x001681C0
	private static float smethod_14(ref GClass985.Struct6 struct6_0)
	{
		if (struct6_0.struct5_0.IsSpinner)
		{
			return 0f;
		}
		float num = 0f;
		if (struct6_0.bool_0 && struct6_0.bool_1 && struct6_0.float_4 > 1.0471976f)
		{
			float num2 = (float)Math.Sin((double)(struct6_0.float_4 - 1.0471976f));
			float val = (float)Math.Sqrt((double)(num2 * num2 * Math.Max(struct6_0.float_0 - 90f, 0f) * Math.Max(struct6_0.float_2 - 90f, 0f)));
			num = 1.5f * GClass985.smethod_13(Math.Max(val, 0f)) / Math.Max(107f, struct6_0.float_1);
		}
		float num3 = GClass985.smethod_13(struct6_0.float_2);
		float num4 = GClass985.smethod_13(struct6_0.float_3);
		float num5 = num3 + num4 + (float)Math.Sqrt((double)(num4 * num3));
		return Math.Max(num + num5 / Math.Max(struct6_0.float_6, 107f), num5 / struct6_0.float_6);
	}

	// Token: 0x06003632 RID: 13874 RVA: 0x0016A0C8 File Offset: 0x001682C8
	private static float smethod_15(ref GClass985.Struct6 struct6_0)
	{
		if (struct6_0.struct5_0.IsSpinner)
		{
			return 0f;
		}
		float num = Math.Min(125f, struct6_0.float_3 + struct6_0.float_2);
		float num2 = Math.Max(45f, struct6_0.float_5);
		float num3 = 1f;
		if (num2 < 75f)
		{
			float num4 = (75f - num2) / 40f;
			num3 += num4 * num4;
		}
		float num5 = 1f;
		if (struct6_0.bool_1 && struct6_0.float_4 < 2.617994f)
		{
			float num6 = (float)Math.Sin((double)(1.5f * (2.617994f - struct6_0.float_4)));
			num5 = 1f + num6 * num6 / 3.57f;
			if (struct6_0.float_4 < 1.5707964f)
			{
				num5 = 1.28f;
				if (num < 90f && struct6_0.float_4 < 0.7853982f)
				{
					num5 += (1f - num5) * Math.Min((90f - num) / 10f, 1f);
				}
				else if (num < 90f)
				{
					num5 += (1f - num5) * Math.Min((90f - num) / 10f, 1f) * (float)Math.Sin((double)((1.5707964f - struct6_0.float_4) / 0.7853982f));
				}
			}
		}
		return (1f + (num3 - 1f) * 0.75f) * num5 * (0.95f + num3 * (float)Math.Pow((double)(num / 125f), 3.5)) / struct6_0.float_6;
	}

	// Token: 0x06003633 RID: 13875 RVA: 0x0016A254 File Offset: 0x00168454
	private static GClass985.Struct6 smethod_16(GClass985.Struct5 struct5_0, GClass985.Struct5 struct5_1, bool bool_0, float float_13, float float_14, bool bool_1, GClass985.Struct5 struct5_2, float float_15, float float_16)
	{
		float val = (struct5_0.float_0 - struct5_1.float_0) / float_15;
		GClass985.Struct6 result = new GClass985.Struct6
		{
			struct5_0 = struct5_0,
			bool_0 = bool_0,
			float_0 = float_13,
			float_1 = float_14,
			float_5 = val,
			float_6 = Math.Max(val, 50f),
			float_3 = (struct5_1.IsSpinner ? 0f : struct5_1.float_1),
			float_2 = (struct5_0.IsSpinner ? 0f : ((struct5_0.gstruct84_0 - struct5_1.gstruct84_1) * float_16).Length())
		};
		if (bool_1)
		{
			GStruct84 gstruct = struct5_2.gstruct84_1 - struct5_1.gstruct84_0;
			GStruct84 gstruct2 = struct5_0.gstruct84_0 - struct5_1.gstruct84_1;
			float num = gstruct.X * gstruct2.X + gstruct.Y * gstruct2.Y;
			float num2 = gstruct.X * gstruct2.Y - gstruct.Y * gstruct2.X;
			result.bool_1 = true;
			result.float_4 = Math.Abs((float)Math.Atan2((double)num2, (double)num));
		}
		return result;
	}

	// Token: 0x06003634 RID: 13876 RVA: 0x0016A39C File Offset: 0x0016859C
	private static double smethod_17(double double_4, double double_5, double double_6, double double_7)
	{
		if (double_4 > 5.0)
		{
			return double_6 + (double_7 - double_6) * (double_4 - 5.0) / 5.0;
		}
		if (double_4 < 5.0)
		{
			return double_6 - (double_6 - double_5) * (5.0 - double_4) / 5.0;
		}
		return double_6;
	}

	// Token: 0x06003635 RID: 13877 RVA: 0x0016A3FC File Offset: 0x001685FC
	private static GClass985.Struct7 smethod_18(GClass985.Class91 class91_0, GEnum148 genum148_0, GClass1118 gclass1118_0, double double_4)
	{
		bool hardRock = (genum148_0 & GEnum148.HardRock) > GEnum148.None;
		bool easy = (genum148_0 & GEnum148.Easy) > GEnum148.None;
		Func<float, float> func = delegate(float float_0)
		{
			if (hardRock)
			{
				return Math.Min(float_0 * 1.4f, 10f);
			}
			if (!easy)
			{
				return float_0;
			}
			return float_0 * 0.5f;
		};
		float arg = ((gclass1118_0 != null) ? gclass1118_0.Get(GEnum170.ApproachRate) : null) ?? class91_0.float_2;
		float arg2 = ((gclass1118_0 != null) ? gclass1118_0.Get(GEnum170.OverallDifficulty) : null) ?? class91_0.float_1;
		float num = ((gclass1118_0 != null) ? gclass1118_0.Get(GEnum170.CircleSize) : null) ?? class91_0.float_0;
		double num2 = GClass985.smethod_17((double)func(arg), 1800.0, 1200.0, 450.0) / double_4;
		double num3 = GClass985.smethod_17((double)func(arg2), 80.0, 50.0, 20.0) / double_4;
		float num4 = num;
		if (hardRock)
		{
			num4 = Math.Min(num4 * 1.3f, 10f);
		}
		else if (easy)
		{
			num4 *= 0.5f;
		}
		return new GClass985.Struct7
		{
			double_0 = ((num2 > 1200.0) ? ((1800.0 - num2) / 120.0) : ((1200.0 - num2) / 150.0 + 5.0)),
			double_1 = (80.0 - num3) / 6.0,
			double_2 = (double)num4,
			double_3 = double_4
		};
	}

	// Token: 0x06003636 RID: 13878 RVA: 0x0016A5D8 File Offset: 0x001687D8
	private static GClass985.Struct5 smethod_19(GClass985.Class91 class91_0, GClass985.Class90 class90_0, float float_13, float float_14, List<double> list_0, GClass984 gclass984_0, GClass971 gclass971_0, bool bool_0, bool bool_1)
	{
		GClass985.<>c__DisplayClass46_0 CS$<>8__locals1;
		CS$<>8__locals1.attributes = gclass984_0;
		CS$<>8__locals1.attributes.int_3++;
		GClass971.GClass972 gclass = (gclass971_0 == null || class90_0.int_0 >= gclass971_0.gclass972_0.Length) ? null : gclass971_0.gclass972_0[class90_0.int_0];
		GStruct84 gstruct84_;
		if (gclass != null && !gclass.bool_0 && class90_0.enum11_0 != GClass985.Enum11.Spinner)
		{
			if (class90_0.enum11_0 != GClass985.Enum11.Hold)
			{
				gstruct84_ = gclass.gstruct84_0;
				goto IL_72;
			}
		}
		gstruct84_ = class90_0.gstruct84_0;
		IL_72:
		CS$<>8__locals1.position = gstruct84_;
		GClass985.Enum11 enum11_ = class90_0.enum11_0;
		if (enum11_ == GClass985.Enum11.Circle)
		{
			CS$<>8__locals1.attributes.int_0++;
			return new GClass985.Struct5
			{
				float_0 = (float)class90_0.double_0,
				gstruct84_0 = CS$<>8__locals1.position,
				gstruct84_1 = CS$<>8__locals1.position,
				float_1 = 0f
			};
		}
		if (enum11_ != GClass985.Enum11.Slider)
		{
			CS$<>8__locals1.attributes.int_2++;
			return new GClass985.Struct5
			{
				float_0 = (float)class90_0.double_0,
				gstruct84_0 = class90_0.gstruct84_0,
				gstruct84_1 = class90_0.gstruct84_0,
				float_1 = float.NaN
			};
		}
		CS$<>8__locals1.attributes.int_1++;
		GClass985.Class88 @class = GClass985.smethod_1(class91_0.list_0, class90_0.double_0);
		double num = (@class != null) ? @class.double_1 : 1000.0;
		GClass985.Class89 class2 = GClass985.smethod_2(class91_0.list_1, class90_0.double_0);
		double num2 = (class2 != null) ? class2.double_1 : 1.0;
		bool flag = class2 == null || class2.bool_0;
		double num3 = 100.0 * class91_0.double_0 * num2;
		double num4 = num3 / num;
		GClass985.<>c__DisplayClass46_1 CS$<>8__locals2;
		CS$<>8__locals2.endPosition = CS$<>8__locals1.position;
		CS$<>8__locals2.travelDistance = 0f;
		CS$<>8__locals2.approxFollowCircleRadius = float_13 * 3f;
		double num5 = (class91_0.int_0 < 8) ? (1.0 / num2) : 1.0;
		double num6 = flag ? (num3 / class91_0.double_1 * num5) : double.PositiveInfinity;
		double num7 = (double)(class90_0.int_3 + 1);
		CS$<>8__locals2.path = Class86.smethod_0(class90_0.string_0, class90_0.int_1, class90_0.int_2, class90_0.double_1, gclass != null && bool_0, gclass != null && bool_1);
		if (gclass != null)
		{
			foreach (float f in gclass.list_0)
			{
				if (float.IsNaN(f))
				{
					CS$<>8__locals2.path.method_0();
				}
				else
				{
					CS$<>8__locals2.path.method_1(f);
				}
			}
		}
		double distance = CS$<>8__locals2.path.Distance;
		double num8 = num7 * distance / num4;
		CS$<>8__locals2.spanDuration = num8 / num7;
		CS$<>8__locals2.startTime = class90_0.double_0;
		double num9 = Math.Min(distance, 100000.0);
		num6 = Math.Max(0.0, Math.Min(num9, num6));
		double num10 = num4 * 10.0;
		double num11 = num6;
		if (num6 != 0.0)
		{
			while (num11 < num9 - num10)
			{
				double num12 = num11 / num9;
				double num13 = CS$<>8__locals2.startTime + num12 * CS$<>8__locals2.spanDuration;
				GClass985.smethod_32(num13, ref CS$<>8__locals1, ref CS$<>8__locals2);
				list_0.Add(num13);
				num11 += num6;
			}
			for (int i = 1; i <= class90_0.int_3; i++)
			{
				double num14 = (double)i;
				GClass985.smethod_32(CS$<>8__locals2.startTime + CS$<>8__locals2.spanDuration * num14, ref CS$<>8__locals1, ref CS$<>8__locals2);
				double num15 = num14 * CS$<>8__locals2.spanDuration;
				if ((i & 1) == 1)
				{
					double num16 = CS$<>8__locals2.startTime + CS$<>8__locals2.startTime + CS$<>8__locals2.spanDuration;
					for (int j = list_0.Count - 1; j >= 0; j--)
					{
						GClass985.smethod_32(num15 + num16 - list_0[j], ref CS$<>8__locals1, ref CS$<>8__locals2);
					}
				}
				else
				{
					foreach (double num17 in list_0)
					{
						GClass985.smethod_32(num15 + num17, ref CS$<>8__locals1, ref CS$<>8__locals2);
					}
				}
			}
			list_0.Clear();
		}
		double num18 = CS$<>8__locals2.startTime + (double)class90_0.int_3 * CS$<>8__locals2.spanDuration;
		GClass985.smethod_32(Math.Max(CS$<>8__locals2.startTime + num8 / 2.0, num18 + CS$<>8__locals2.spanDuration - 36.0), ref CS$<>8__locals1, ref CS$<>8__locals2);
		CS$<>8__locals2.travelDistance *= float_14;
		return new GClass985.Struct5
		{
			float_0 = (float)CS$<>8__locals2.startTime,
			gstruct84_0 = CS$<>8__locals1.position,
			gstruct84_1 = CS$<>8__locals2.endPosition,
			float_1 = CS$<>8__locals2.travelDistance
		};
	}

	// Token: 0x06003637 RID: 13879 RVA: 0x0016AAEC File Offset: 0x00168CEC
	private static GStruct84 smethod_20(GStruct84 gstruct84_0)
	{
		float num = gstruct84_0.Length();
		return new GStruct84(gstruct84_0.X / num, gstruct84_0.Y / num);
	}

	// Token: 0x06003638 RID: 13880 RVA: 0x0016AB18 File Offset: 0x00168D18
	internal static GClass984[] smethod_21(byte[] byte_0, GEnum148 genum148_0, GClass1118 gclass1118_0, double double_4, GClass971 gclass971_0, bool bool_0, bool bool_1, bool bool_2)
	{
		GClass985.Class91 @class = (byte_0 == null) ? null : GClass985.smethod_6(byte_0);
		if (@class == null || @class.int_1 != 0)
		{
			return null;
		}
		GClass985.Struct7 @struct = GClass985.smethod_18(@class, genum148_0, gclass1118_0, double_4);
		int count = @class.list_2.Count;
		GClass984 gclass = new GClass984
		{
			double_2 = @struct.double_0,
			double_3 = @struct.double_1,
			double_4 = @struct.double_2
		};
		GClass984[] array = bool_2 ? new GClass984[count + 1] : null;
		if (bool_2)
		{
			array[0] = GClass985.Copy(gclass);
		}
		if (count < 2)
		{
			if (bool_2)
			{
				for (int i = 1; i <= count; i++)
				{
					array[i] = GClass985.Copy(gclass);
				}
			}
			if (!bool_2)
			{
				return new GClass984[]
				{
					gclass
				};
			}
			return array;
		}
		else
		{
			float num = (float)@struct.double_3;
			float num2 = 400f * num;
			float num3 = 64f * (1f - 0.7f * ((float)@struct.double_2 - 5f) / 5f) / 2f;
			float num4 = 52f / num3;
			if (num3 < 30f)
			{
				float num5 = Math.Min(30f - num3, 5f) / 50f;
				num4 *= 1f + num5;
			}
			List<double> list_ = new List<double>();
			GClass985.Class93 class2 = new GClass985.Class93(true);
			GClass985.Class93 class3 = new GClass985.Class93(false);
			float num6 = (float)Math.Ceiling((double)((float)@class.list_2[0].double_0 / num2)) * num2;
			if (bool_2)
			{
				array[1] = GClass985.Copy(gclass);
			}
			GClass985.Struct5 struct2 = GClass985.smethod_19(@class, @class.list_2[0], num3, num4, list_, gclass, gclass971_0, bool_0, bool_1);
			bool bool_3 = false;
			GClass985.Struct5 struct5_ = default(GClass985.Struct5);
			bool bool_4 = false;
			float float_ = 0f;
			float float_2 = 0f;
			for (int j = 1; j < count; j++)
			{
				GClass985.Struct5 struct3 = GClass985.smethod_19(@class, @class.list_2[j], num3, num4, list_, gclass, gclass971_0, bool_0, bool_1);
				GClass985.Struct6 struct4 = GClass985.smethod_16(struct3, struct2, bool_4, float_, float_2, bool_3, struct5_, num, num4);
				if (j == 1)
				{
					while (struct4.struct5_0.float_0 > num6)
					{
						num6 += num2;
					}
				}
				else
				{
					while (struct4.struct5_0.float_0 > num6)
					{
						class2.method_0();
						class2.method_1(num6);
						class3.method_0();
						class3.method_1(num6);
						num6 += num2;
					}
				}
				class2.method_2(ref struct4);
				class3.method_2(ref struct4);
				bool_3 = true;
				struct5_ = struct2;
				bool_4 = true;
				float_ = struct4.float_2;
				float_2 = struct4.float_6;
				struct2 = struct3;
				if (bool_2)
				{
					array[j + 1] = GClass985.Finish(GClass985.Copy(gclass), class2, class3);
				}
			}
			if (!bool_2)
			{
				return new GClass984[]
				{
					GClass985.Finish(gclass, class2, class3)
				};
			}
			return array;
		}
	}

	// Token: 0x06003639 RID: 13881 RVA: 0x0016ADE4 File Offset: 0x00168FE4
	private static GClass984 Finish(GClass984 gclass984_0, GClass985.Class93 class93_0, GClass985.Class93 class93_1)
	{
		float num = (float)Math.Sqrt((double)class93_0.method_4(true)) * 0.0675f;
		float num2 = (float)Math.Sqrt((double)class93_1.method_4(true)) * 0.0675f;
		float num3 = num + num2 + Math.Abs(num - num2) / 2f;
		gclass984_0.double_0 = (double)num;
		gclass984_0.double_1 = (double)num2;
		gclass984_0.double_5 = (double)num3;
		return gclass984_0;
	}

	// Token: 0x0600363A RID: 13882 RVA: 0x0016AE48 File Offset: 0x00169048
	private static GClass984 Copy(GClass984 gclass984_0)
	{
		return new GClass984
		{
			double_0 = gclass984_0.double_0,
			double_1 = gclass984_0.double_1,
			double_2 = gclass984_0.double_2,
			double_3 = gclass984_0.double_3,
			double_4 = gclass984_0.double_4,
			int_0 = gclass984_0.int_0,
			int_1 = gclass984_0.int_1,
			int_2 = gclass984_0.int_2,
			int_3 = gclass984_0.int_3,
			double_5 = gclass984_0.double_5
		};
	}

	// Token: 0x0600363B RID: 13883 RVA: 0x0016AED4 File Offset: 0x001690D4
	public static double smethod_22(GClass984 gclass984_0, GEnum148 genum148_0, int int_0, int int_1, int int_2, int int_3, int int_4, bool bool_0)
	{
		if (gclass984_0 == null)
		{
			return 0.0;
		}
		uint num = (uint)Math.Max(0, gclass984_0.ObjectCount);
		uint num2 = (uint)Math.Max(0, int_3);
		long num3 = (long)Math.Max(0, int_0) + (long)Math.Max(0, int_1) + (long)Math.Max(0, int_2) + (long)((ulong)num2);
		float float_ = (num3 == 0L) ? 0f : ((float)(((double)Math.Max(0, int_0) * 300.0 + (double)Math.Max(0, int_1) * 100.0 + (double)Math.Max(0, int_2) * 50.0) / ((double)num3 * 300.0) * 100.0));
		uint num4;
		uint num5;
		uint num6;
		if (!GClass985.smethod_23(num, num2, float_, out num4, out num5, out num6))
		{
			return 0.0;
		}
		float num7 = (6U * num4 + 2U * num5 + num6) / (6U * num);
		float num8 = Math.Min(num4 + num5 + num6 + num2, num);
		float num9 = 1.09f;
		float float_2 = GClass985.smethod_26(gclass984_0, bool_0 ? gclass984_0.int_3 : int_4, num5, num6, num2);
		if ((genum148_0 & GEnum148.SpunOut) != GEnum148.None)
		{
			num9 *= 1f - (float)Math.Pow((double)((float)gclass984_0.int_2 / num8), 0.8500000238418579);
		}
		float num10 = GClass985.smethod_27(gclass984_0, genum148_0, num8, float_2, num7);
		float num11 = GClass985.smethod_28(gclass984_0, genum148_0, num8, float_2, num7, num6);
		float num12 = GClass985.smethod_29(gclass984_0, genum148_0, num8, num4, num5, num6);
		float num13 = 1f;
		if (Math.Round(gclass984_0.double_0 / gclass984_0.double_1 * 100.0, MidpointRounding.AwayFromZero) / 100.0 < 1.09)
		{
			float num14 = Math.Abs(1f - num7);
			num13 = Math.Max(0.86f - num14, 0.5f);
			if (num13 > 0f)
			{
				num10 *= num13;
			}
		}
		float num15 = (float)Math.Pow((double)((float)Math.Pow((double)num10, 1.184999942779541) + (float)Math.Pow((double)num11, (double)(0.83f * num13)) + (float)Math.Pow((double)num12, 1.1399999856948853)), 0.9090908765792847) * num9;
		if (!float.IsNaN(num15) && !float.IsInfinity(num15))
		{
			return Math.Round((double)((float)(Math.Round((double)(num15 * 100f), MidpointRounding.AwayFromZero) / 100.0)), 2);
		}
		return 0.0;
	}

	// Token: 0x0600363C RID: 13884 RVA: 0x0016B13C File Offset: 0x0016933C
	private static bool smethod_23(uint uint_0, uint uint_1, float float_13, out uint uint_2, out uint uint_3, out uint uint_4)
	{
		uint_4 = 0U;
		uint_3 = 0U;
		uint_2 = 0U;
		if (uint_0 == 0U)
		{
			return false;
		}
		float num = float_13 / 100f;
		uint num2 = Math.Min(uint_1, uint_0);
		long num3 = (long)((ulong)((uint)Math.Max(0.0, Math.Round((double)(num * uint_0 * 6f), MidpointRounding.AwayFromZero))) - (ulong)(uint_0 - num2));
		if (num3 < 0L)
		{
			return false;
		}
		uint_2 = (uint)num3 / 5U;
		uint_3 = (uint)num3 % 5U;
		long num4 = (long)((ulong)uint_0 - (ulong)uint_2 - (ulong)uint_3 - (ulong)num2);
		if (num4 < 0L)
		{
			return false;
		}
		uint_4 = (uint)num4;
		uint num5 = Math.Min(uint_2, uint_4 / 4U);
		uint_2 -= num5;
		uint_3 += 5U * num5;
		uint_4 -= 4U * num5;
		return true;
	}

	// Token: 0x0600363D RID: 13885 RVA: 0x0016B1FC File Offset: 0x001693FC
	private static float smethod_24(float float_13)
	{
		return 0.88f + 0.4f * Math.Min(float_13 / 2000f, 1f) + ((float_13 > 2000f) ? 1f : 0f) * 0.5f * (float)Math.Log10((double)(float_13 / 2000f));
	}

	// Token: 0x0600363E RID: 13886 RVA: 0x00027EF4 File Offset: 0x000260F4
	private static float smethod_25(float float_13, float float_14)
	{
		return 0.97f * (float)Math.Pow((double)(1f - (float)Math.Pow((double)(float_13 / float_14), 0.5)), (double)(1f + float_13 / 1.5f));
	}

	// Token: 0x0600363F RID: 13887 RVA: 0x0016B250 File Offset: 0x00169450
	private static float smethod_26(GClass984 gclass984_0, int int_0, uint uint_0, uint uint_1, uint uint_2)
	{
		float val = 0f;
		if (gclass984_0.int_1 > 0)
		{
			float num = (float)gclass984_0.int_3 - 0.1f * (float)gclass984_0.int_1;
			if ((float)int_0 < num)
			{
				val = num / Math.Max((float)int_0, 1f);
			}
		}
		val = Math.Min(val, uint_0 + uint_1 + uint_2);
		return Math.Max(val, uint_2);
	}

	// Token: 0x06003640 RID: 13888 RVA: 0x0016B2B4 File Offset: 0x001694B4
	private static float smethod_27(GClass984 gclass984_0, GEnum148 genum148_0, float float_13, float float_14, float float_15)
	{
		float num = ((genum148_0 & GEnum148.TouchDevice) != GEnum148.None) ? ((float)Math.Pow(gclass984_0.double_0, 0.8)) : ((float)gclass984_0.double_0);
		float num2 = GClass985.smethod_30(5f * Math.Max(num / 0.0675f, 1f) - 4f) / 100000f;
		float num3 = GClass985.smethod_24(float_13);
		num2 *= num3;
		if (float_14 > 0f)
		{
			num2 *= GClass985.smethod_25(float_14, float_13);
		}
		double num4 = (gclass984_0.double_2 > 10.33) ? (0.3 * (gclass984_0.double_2 - 10.33)) : 0.0;
		if (gclass984_0.double_2 < 8.0)
		{
			num4 = 0.025 * (8.0 - gclass984_0.double_2);
		}
		num2 *= 1f + (float)num4 * num3;
		if ((genum148_0 & GEnum148.Hidden) != GEnum148.None)
		{
			num2 *= 1f + 0.05f * (float)(11.0 - gclass984_0.double_2);
		}
		if ((genum148_0 & GEnum148.Flashlight) != GEnum148.None)
		{
			num2 *= 1f + 0.3f * Math.Min(float_13 / 200f, 1f) + ((float_13 > 200f) ? 1f : 0f) * 0.25f * Math.Min((float_13 - 200f) / 300f, 1f) + ((float_13 > 500f) ? 1f : 0f) * (float_13 - 500f) / 1600f;
		}
		num2 *= 0.3f + float_15 / 2f;
		return num2 * (0.98f + (float)gclass984_0.double_3 * (float)gclass984_0.double_3 / 2500f);
	}

	// Token: 0x06003641 RID: 13889 RVA: 0x0016B470 File Offset: 0x00169670
	private static float smethod_28(GClass984 gclass984_0, GEnum148 genum148_0, float float_13, float float_14, float float_15, uint uint_0)
	{
		float num = GClass985.smethod_30(5f * Math.Max((float)gclass984_0.double_1 / 0.0675f, 1f) - 4f) / 100000f;
		float num2 = GClass985.smethod_24(float_13);
		num *= num2;
		if (float_14 > 0f)
		{
			num *= GClass985.smethod_25(float_14, float_13);
		}
		if (gclass984_0.double_2 > 10.33)
		{
			double num3 = 0.3 * (gclass984_0.double_2 - 10.33);
			num *= 1f + (float)num3 * num2;
		}
		if ((genum148_0 & GEnum148.Hidden) != GEnum148.None)
		{
			num *= 1f + 0.05f * (float)(11.0 - gclass984_0.double_2);
		}
		float num4 = (float)gclass984_0.double_3;
		num *= (0.93f + num4 * num4 / 750f) * (float)Math.Pow((double)float_15, (double)((14.5f - (float)Math.Max(gclass984_0.double_3, 8.0)) / 2f));
		return num * (float)Math.Pow(0.9800000190734863, (double)((uint_0 < float_13 / 500f) ? 0f : (uint_0 - float_13 / 500f)));
	}

	// Token: 0x06003642 RID: 13890 RVA: 0x0016B5A4 File Offset: 0x001697A4
	private static float smethod_29(GClass984 gclass984_0, GEnum148 genum148_0, float float_13, uint uint_0, uint uint_1, uint uint_2)
	{
		float num = (float)gclass984_0.int_0;
		float num2 = uint_0;
		float num3 = uint_1;
		float num4 = uint_2;
		float float_14 = ((num > 0f) ? 1f : 0f) * Math.Max(((num2 - (float_13 - num)) * 6f + num3 * 2f + num4) / (num * 6f), 0f);
		float num5 = (float)Math.Pow(1.521630048751831, (double)((float)gclass984_0.double_3)) * GClass985.smethod_31(float_14, 24) * 2.83f;
		num5 *= Math.Min((float)Math.Pow((double)(num / 1000f), 0.30000001192092896), 1.15f);
		if ((genum148_0 & GEnum148.Hidden) != GEnum148.None)
		{
			num5 *= 1.08f;
		}
		if ((genum148_0 & GEnum148.Flashlight) != GEnum148.None)
		{
			num5 *= 1.02f;
		}
		return num5;
	}

	// Token: 0x06003643 RID: 13891 RVA: 0x00027F2A File Offset: 0x0002612A
	private static float smethod_30(float float_13)
	{
		return float_13 * float_13 * float_13;
	}

	// Token: 0x06003644 RID: 13892 RVA: 0x0016B678 File Offset: 0x00169878
	private static float smethod_31(float float_13, int int_0)
	{
		float num = 1f;
		float num2 = float_13;
		for (int i = int_0; i > 0; i >>= 1)
		{
			if ((i & 1) != 0)
			{
				num *= num2;
			}
			num2 *= num2;
		}
		return num;
	}

	// Token: 0x06003645 RID: 13893 RVA: 0x0016B6A8 File Offset: 0x001698A8
	[CompilerGenerated]
	internal static void smethod_32(double double_4, ref GClass985.<>c__DisplayClass46_0 <>c__DisplayClass46_0_0, ref GClass985.<>c__DisplayClass46_1 <>c__DisplayClass46_1_0)
	{
		<>c__DisplayClass46_0_0.attributes.int_3++;
		double num = (double_4 - <>c__DisplayClass46_1_0.startTime) / <>c__DisplayClass46_1_0.spanDuration;
		if (num % 2.0 >= 1.0)
		{
			num = 1.0 - num % 1.0;
		}
		else
		{
			num %= 1.0;
		}
		GStruct84 gstruct84_ = <>c__DisplayClass46_0_0.position + <>c__DisplayClass46_1_0.path.method_3(num) - <>c__DisplayClass46_1_0.endPosition;
		float num2 = gstruct84_.Length();
		if (num2 > <>c__DisplayClass46_1_0.approxFollowCircleRadius)
		{
			num2 -= <>c__DisplayClass46_1_0.approxFollowCircleRadius;
			<>c__DisplayClass46_1_0.endPosition += GClass985.smethod_20(gstruct84_) * num2;
			<>c__DisplayClass46_1_0.travelDistance += num2;
		}
	}

	// Token: 0x04002829 RID: 10281
	private const double double_0 = 2147483647.0;

	// Token: 0x0400282A RID: 10282
	private const double double_1 = 131072.0;

	// Token: 0x0400282B RID: 10283
	private const float float_0 = 64f;

	// Token: 0x0400282C RID: 10284
	private const float float_1 = 400f;

	// Token: 0x0400282D RID: 10285
	private const float float_2 = 0.0675f;

	// Token: 0x0400282E RID: 10286
	private const float float_3 = 52f;

	// Token: 0x0400282F RID: 10287
	private const double double_2 = 36.0;

	// Token: 0x04002830 RID: 10288
	private const double double_3 = 100.0;

	// Token: 0x04002831 RID: 10289
	private const float float_4 = 125f;

	// Token: 0x04002832 RID: 10290
	private const float float_5 = 2.617994f;

	// Token: 0x04002833 RID: 10291
	private const float float_6 = 0.7853982f;

	// Token: 0x04002834 RID: 10292
	private const float float_7 = 1.5707964f;

	// Token: 0x04002835 RID: 10293
	private const float float_8 = 75f;

	// Token: 0x04002836 RID: 10294
	private const float float_9 = 45f;

	// Token: 0x04002837 RID: 10295
	private const float float_10 = 40f;

	// Token: 0x04002838 RID: 10296
	private const float float_11 = 1.0471976f;

	// Token: 0x04002839 RID: 10297
	private const float float_12 = 107f;

	// Token: 0x02000729 RID: 1833
	[Attribute2]
	private sealed class Class88
	{
		// Token: 0x0400283A RID: 10298
		public double double_0;

		// Token: 0x0400283B RID: 10299
		public double double_1;
	}

	// Token: 0x0200072A RID: 1834
	[Attribute2]
	private sealed class Class89
	{
		// Token: 0x06003647 RID: 13895 RVA: 0x00027F31 File Offset: 0x00026131
		public bool method_0(GClass985.Class89 class89_0)
		{
			return this.bool_0 == class89_0.bool_0 && this.double_1 == class89_0.double_1;
		}

		// Token: 0x0400283C RID: 10300
		public double double_0;

		// Token: 0x0400283D RID: 10301
		public double double_1 = 1.0;

		// Token: 0x0400283E RID: 10302
		public bool bool_0 = true;
	}

	// Token: 0x0200072B RID: 1835
	[Attribute2]
	private enum Enum11
	{
		// Token: 0x04002840 RID: 10304
		Circle,
		// Token: 0x04002841 RID: 10305
		Slider,
		// Token: 0x04002842 RID: 10306
		Spinner,
		// Token: 0x04002843 RID: 10307
		Hold
	}

	// Token: 0x0200072C RID: 1836
	[Attribute2]
	private sealed class Class90
	{
		// Token: 0x04002844 RID: 10308
		public GClass985.Enum11 enum11_0;

		// Token: 0x04002845 RID: 10309
		public GStruct84 gstruct84_0;

		// Token: 0x04002846 RID: 10310
		public double double_0;

		// Token: 0x04002847 RID: 10311
		public int int_0;

		// Token: 0x04002848 RID: 10312
		public string string_0;

		// Token: 0x04002849 RID: 10313
		public int int_1;

		// Token: 0x0400284A RID: 10314
		public int int_2;

		// Token: 0x0400284B RID: 10315
		public double double_1;

		// Token: 0x0400284C RID: 10316
		public int int_3;
	}

	// Token: 0x0200072D RID: 1837
	[Attribute2]
	private sealed class Class91
	{
		// Token: 0x0400284D RID: 10317
		public int int_0 = 14;

		// Token: 0x0400284E RID: 10318
		public float float_0 = 5f;

		// Token: 0x0400284F RID: 10319
		public float float_1 = 5f;

		// Token: 0x04002850 RID: 10320
		public float float_2 = 5f;

		// Token: 0x04002851 RID: 10321
		public bool bool_0;

		// Token: 0x04002852 RID: 10322
		public double double_0 = 1.4;

		// Token: 0x04002853 RID: 10323
		public double double_1 = 1.0;

		// Token: 0x04002854 RID: 10324
		public readonly List<GClass985.Class88> list_0 = new List<GClass985.Class88>();

		// Token: 0x04002855 RID: 10325
		public readonly List<GClass985.Class89> list_1 = new List<GClass985.Class89>();

		// Token: 0x04002856 RID: 10326
		public readonly List<GClass985.Class90> list_2 = new List<GClass985.Class90>();

		// Token: 0x04002857 RID: 10327
		public int int_1;
	}

	// Token: 0x0200072E RID: 1838
	[Attribute2]
	private sealed class Class92
	{
		// Token: 0x0600364B RID: 13899 RVA: 0x0016B7F8 File Offset: 0x001699F8
		public void method_0(double double_1, GClass985.Class88 class88_1, GClass985.Class89 class89_1, bool bool_0)
		{
			if (double_1 != this.double_0)
			{
				this.method_1();
			}
			if (class88_1 != null && (!bool_0 || this.class88_0 == null))
			{
				this.class88_0 = class88_1;
			}
			if (class89_1 != null && (!bool_0 || this.class89_0 == null))
			{
				this.class89_0 = class89_1;
			}
			this.double_0 = double_1;
		}

		// Token: 0x0600364C RID: 13900 RVA: 0x0016B848 File Offset: 0x00169A48
		public void method_1()
		{
			if (this.class88_0 != null)
			{
				bool flag;
				int index = GClass985.smethod_0<GClass985.Class88>(this.class91_0.list_0, this.class88_0.double_0, (GClass985.Class88 class88_0) => class88_0.double_0, out flag);
				if (flag)
				{
					this.class91_0.list_0[index] = this.class88_0;
				}
				else
				{
					this.class91_0.list_0.Insert(index, this.class88_0);
				}
				this.class88_0 = null;
			}
			if (this.class89_0 != null)
			{
				GClass985.Class89 @class = GClass985.smethod_2(this.class91_0.list_1, this.class89_0.double_0) ?? new GClass985.Class89();
				if (!this.class89_0.method_0(@class))
				{
					bool flag2;
					int index2 = GClass985.smethod_0<GClass985.Class89>(this.class91_0.list_1, this.class89_0.double_0, (GClass985.Class89 class89_0) => class89_0.double_0, out flag2);
					if (flag2)
					{
						this.class91_0.list_1[index2] = this.class89_0;
					}
					else
					{
						this.class91_0.list_1.Insert(index2, this.class89_0);
					}
				}
				this.class89_0 = null;
			}
		}

		// Token: 0x04002858 RID: 10328
		public GClass985.Class91 class91_0;

		// Token: 0x04002859 RID: 10329
		public double double_0;

		// Token: 0x0400285A RID: 10330
		public GClass985.Class88 class88_0;

		// Token: 0x0400285B RID: 10331
		public GClass985.Class89 class89_0;
	}

	// Token: 0x02000730 RID: 1840
	[Attribute2]
	private struct Struct5
	{
		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06003652 RID: 13906 RVA: 0x00027F8B File Offset: 0x0002618B
		public bool IsSpinner
		{
			get
			{
				return float.IsNaN(this.float_1);
			}
		}

		// Token: 0x0400285F RID: 10335
		public float float_0;

		// Token: 0x04002860 RID: 10336
		public GStruct84 gstruct84_0;

		// Token: 0x04002861 RID: 10337
		public GStruct84 gstruct84_1;

		// Token: 0x04002862 RID: 10338
		public float float_1;
	}

	// Token: 0x02000731 RID: 1841
	[Attribute2]
	private struct Struct6
	{
		// Token: 0x04002863 RID: 10339
		public GClass985.Struct5 struct5_0;

		// Token: 0x04002864 RID: 10340
		public bool bool_0;

		// Token: 0x04002865 RID: 10341
		public float float_0;

		// Token: 0x04002866 RID: 10342
		public float float_1;

		// Token: 0x04002867 RID: 10343
		public float float_2;

		// Token: 0x04002868 RID: 10344
		public float float_3;

		// Token: 0x04002869 RID: 10345
		public bool bool_1;

		// Token: 0x0400286A RID: 10346
		public float float_4;

		// Token: 0x0400286B RID: 10347
		public float float_5;

		// Token: 0x0400286C RID: 10348
		public float float_6;
	}

	// Token: 0x02000732 RID: 1842
	[Attribute2]
	private sealed class Class93
	{
		// Token: 0x06003653 RID: 13907 RVA: 0x00027F98 File Offset: 0x00026198
		public Class93(bool bool_2)
		{
			this.bool_0 = bool_2;
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06003654 RID: 13908 RVA: 0x00027FCD File Offset: 0x000261CD
		public float CurrentSectionPeak
		{
			get
			{
				return this.float_1;
			}
		}

		// Token: 0x06003655 RID: 13909 RVA: 0x00027FD5 File Offset: 0x000261D5
		public void method_0()
		{
			this.list_0.Add(this.float_1);
		}

		// Token: 0x06003656 RID: 13910 RVA: 0x00027FE8 File Offset: 0x000261E8
		public void method_1(float float_3)
		{
			this.float_1 = this.float_0 * this.method_3(float_3 - this.float_2);
		}

		// Token: 0x06003657 RID: 13911 RVA: 0x0016B98C File Offset: 0x00169B8C
		public void method_2(ref GClass985.Struct6 struct6_0)
		{
			this.float_0 *= this.method_3(struct6_0.float_5);
			this.float_0 += (this.bool_0 ? GClass985.smethod_14(ref struct6_0) : GClass985.smethod_15(ref struct6_0)) * (this.bool_0 ? 26.25f : 1400f);
			this.float_1 = Math.Max(this.float_1, this.float_0);
			this.float_2 = struct6_0.struct5_0.float_0;
			this.bool_1 = true;
		}

		// Token: 0x06003658 RID: 13912 RVA: 0x00028005 File Offset: 0x00026205
		private float method_3(float float_3)
		{
			return (float)Math.Pow((double)(this.bool_0 ? 0.15f : 0.3f), (double)(float_3 / 1000f));
		}

		// Token: 0x06003659 RID: 13913 RVA: 0x0016BA1C File Offset: 0x00169C1C
		public float method_4(bool bool_2)
		{
			List<float> list = new List<float>(this.list_0);
			if (bool_2)
			{
				list.Add(this.float_1);
			}
			list.Sort((float float_0, float float_1) => float_1.CompareTo(float_0));
			float num = 0f;
			float num2 = 1f;
			foreach (float num3 in list)
			{
				num += num3 * num2;
				num2 *= 0.9f;
			}
			return num;
		}

		// Token: 0x0400286D RID: 10349
		private readonly bool bool_0;

		// Token: 0x0400286E RID: 10350
		private float float_0 = 1f;

		// Token: 0x0400286F RID: 10351
		private float float_1 = 1f;

		// Token: 0x04002870 RID: 10352
		private bool bool_1;

		// Token: 0x04002871 RID: 10353
		private float float_2;

		// Token: 0x04002872 RID: 10354
		public readonly List<float> list_0 = new List<float>(128);
	}

	// Token: 0x02000734 RID: 1844
	[Attribute2]
	private struct Struct7
	{
		// Token: 0x04002875 RID: 10357
		public double double_0;

		// Token: 0x04002876 RID: 10358
		public double double_1;

		// Token: 0x04002877 RID: 10359
		public double double_2;

		// Token: 0x04002878 RID: 10360
		public double double_3;
	}
}
