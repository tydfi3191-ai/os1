using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020007DF RID: 2015
internal static class Class108
{
	// Token: 0x06003A97 RID: 14999 RVA: 0x00185600 File Offset: 0x00183800
	internal static GClass1131 smethod_0(byte[] byte_0, GEnum148 genum148_0, GClass1118 gclass1118_0, double double_1, bool bool_0, List<KeyValuePair<double, GClass1131>> list_0, List<string> list_1 = null, List<KeyValuePair<double, double>> list_2 = null)
	{
		if (byte_0 == null)
		{
			return null;
		}
		float num = 5f;
		float num2 = 5f;
		float num3 = 5f;
		bool flag = false;
		double num4 = 1.4;
		double num5 = 1.0;
		int num6 = 14;
		List<string[]> list = new List<string[]>();
		List<string[]> list2 = new List<string[]>();
		string a = null;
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
					int num7 = text.IndexOf("osu file format v", StringComparison.Ordinal);
					int num8;
					if (num7 >= 0 && int.TryParse(text.Substring(num7 + 17).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out num8))
					{
						num6 = num8;
					}
				}
				string text2 = text.Trim();
				if (text2.Length != 0 && !text2.StartsWith("//", StringComparison.Ordinal))
				{
					if (text2.StartsWith("[", StringComparison.Ordinal) && text2.EndsWith("]", StringComparison.Ordinal))
					{
						a = text2.Substring(1, text2.Length - 2);
					}
					else if (!(a == "Difficulty"))
					{
						if (!(a == "TimingPoints"))
						{
							if (a == "HitObjects")
							{
								list2.Add(text2.Split(new char[]
								{
									','
								}));
							}
						}
						else
						{
							list.Add(text2.Split(new char[]
							{
								','
							}));
						}
					}
					else
					{
						int num9 = text2.IndexOf(':');
						if (num9 >= 0)
						{
							string a2 = text2.Substring(0, num9).Trim();
							string string_ = text2.Substring(num9 + 1).Trim();
							if (!(a2 == "CircleSize"))
							{
								if (!(a2 == "OverallDifficulty"))
								{
									if (!(a2 == "ApproachRate"))
									{
										if (!(a2 == "SliderMultiplier"))
										{
											if (a2 == "SliderTickRate")
											{
												num5 = Class108.smethod_14(string_);
											}
										}
										else
										{
											num4 = Class108.smethod_14(string_);
										}
									}
									else
									{
										num3 = Class108.smethod_15(string_);
										flag = true;
									}
								}
								else
								{
									num2 = Class108.smethod_15(string_);
									if (!flag)
									{
										num3 = num2;
									}
								}
							}
							else
							{
								num = Class108.smethod_15(string_);
							}
						}
					}
				}
			}
		}
		num = Math.Max(0f, Math.Min(10f, num));
		num2 = Math.Max(0f, Math.Min(10f, num2));
		num3 = Math.Max(0f, Math.Min(10f, num3));
		num4 = Math.Max(0.4, Math.Min(3.6, num4));
		num5 = Math.Max(0.5, Math.Min(8.0, num5));
		double offset = (double)((num6 < 5) ? 24 : 0);
		List<Class108.Struct11> list3 = new List<Class108.Struct11>();
		List<Class108.Struct12> list4 = new List<Class108.Struct12>();
		IEnumerable<string[]> source = from string_0 in list
		where string_0.Length >= 2
		select string_0;
		Func<string[], double> <>9__11;
		Func<string[], double> keySelector;
		if ((keySelector = <>9__11) == null)
		{
			keySelector = (<>9__11 = ((string[] string_0) => Class108.smethod_14(string_0[0].Trim()) + offset));
		}
		foreach (IGrouping<double, string[]> grouping in from igrouping_0 in source.GroupBy(keySelector)
		orderby igrouping_0.Key
		select igrouping_0)
		{
			string[] array = null;
			string[] array2 = null;
			foreach (string[] array3 in grouping)
			{
				if (array3.Length < 7 || array3[6].Length == 0 || array3[6][0] == '1')
				{
					if (array == null)
					{
						array = array3;
					}
				}
				else
				{
					array2 = array3;
				}
			}
			if (array != null)
			{
				double num10 = Class108.smethod_14(Class108.smethod_1(array));
				if (!double.IsNaN(num10))
				{
					list3.Add(new Class108.Struct11
					{
						double_0 = grouping.Key,
						double_1 = Math.Max(6.0, Math.Min(60000.0, num10))
					});
				}
			}
			double num11 = Class108.smethod_14(Class108.smethod_1(array2 ?? array));
			double val = (num11 < 0.0) ? (100.0 / -num11) : 1.0;
			list4.Add(new Class108.Struct12
			{
				double_0 = grouping.Key,
				double_1 = Math.Max(0.1, Math.Min(10.0, val))
			});
		}
		List<Class108.Class110> list5 = new List<Class108.Class110>();
		foreach (string[] array4 in list2)
		{
			if (array4.Length >= 4)
			{
				float num12 = Math.Max(0f, Math.Min(512f, Class108.smethod_15(array4[0])));
				float num13 = Math.Max(0f, Math.Min(512f, Class108.smethod_15(array4[1])));
				double num14 = Class108.smethod_14(array4[2]) + offset;
				int num15 = int.Parse(array4[3].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture);
				Class108.Class110 @class = new Class108.Class110
				{
					double_0 = num14,
					float_0 = num12
				};
				if ((num15 & 2) != 0 && array4.Length > 5)
				{
					int num16 = (array4.Length > 6) ? int.Parse(array4[6].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture) : 1;
					double double_2 = (array4.Length > 7) ? Math.Max(0.0, Class108.smethod_14(array4[7])) : 0.0;
					@class.bool_0 = true;
					@class.int_0 = Math.Max(0, num16 - 1);
					@class.class107_0 = Class107.smethod_1(array4[5], new GStruct84(num12, num13), double_2, false, false);
					double num17 = Class108.smethod_17(list4, num14);
					@class.double_1 = num17;
					@class.double_2 = ((num6 < 8) ? (1.0 / num17) : 1.0);
				}
				else if ((num15 & 8) != 0)
				{
					double num18 = (array4.Length > 5) ? Math.Max(num14, Class108.smethod_14(array4[5]) + offset) : num14;
					@class.bool_1 = true;
					@class.double_3 = num18 - num14;
				}
				list5.Add(@class);
			}
		}
		list5 = (from <>f__AnonymousType0_0 in list5.Select((Class108.Class110 class110_0, int int_0) => new
		{
			gparam_0 = class110_0,
			gparam_1 = int_0
		})
		orderby <>f__AnonymousType0_0.top.double_0, <>f__AnonymousType0_0.order
		select <>f__AnonymousType0_0.top).ToList<Class108.Class110>();
		num = ((gclass1118_0 != null) ? gclass1118_0.Apply(GEnum170.CircleSize, num) : num);
		num3 = ((gclass1118_0 != null) ? gclass1118_0.Apply(GEnum170.ApproachRate, num3) : num3);
		if ((genum148_0 & GEnum148.Easy) != GEnum148.None)
		{
			num *= 0.5f;
			num3 *= 0.5f;
		}
		bool bool_;
		if (bool_ = ((genum148_0 & GEnum148.HardRock) > GEnum148.None))
		{
			num = Math.Min(num * 1.3f, 10f);
			num3 = Math.Min(num3 * 1.4f, 10f);
		}
		foreach (Class108.Class110 class2 in list5)
		{
			if (class2.bool_0)
			{
				Class108.smethod_2(class2, list3, num4, num5);
			}
			else if (class2.bool_1)
			{
				Class108.smethod_4(class2);
			}
			else
			{
				class2.class109_0 = new Class108.Class109
				{
					enum15_0 = Class108.Enum15.Fruit,
					double_0 = class2.double_0,
					float_0 = class2.float_0
				};
			}
		}
		Class108.smethod_5(list5, bool_);
		List<Class108.Class109> source2 = Class108.smethod_9(list5);
		Class108.smethod_10((from class109_0 in source2
		where class109_0.enum15_0 == Class108.Enum15.Fruit || class109_0.enum15_0 == Class108.Enum15.Droplet
		select class109_0).ToList<Class108.Class109>(), num);
		if (bool_0)
		{
			foreach (Class108.Class110 class3 in list5)
			{
				Class108.Class109[] array5;
				if (class3.class109_0 == null)
				{
					array5 = class3.list_0.ToArray();
				}
				else
				{
					(array5 = new Class108.Class109[1])[0] = class3.class109_0;
				}
				foreach (Class108.Class109 class4 in array5)
				{
					if (class4.enum15_0 == Class108.Enum15.Banana)
					{
						class4.float_1 = 512f - class4.float_1;
					}
					else
					{
						class4.float_0 = 512f - class4.float_0;
						class4.float_1 = -class4.float_1;
					}
				}
			}
		}
		List<Class108.Class109> list6 = (from class109_0 in source2
		where class109_0.enum15_0 == Class108.Enum15.Fruit || class109_0.enum15_0 == Class108.Enum15.Droplet
		select class109_0).ToList<Class108.Class109>();
		if (list_1 != null)
		{
			list_1.AddRange(from class109_0 in list6
			select string.Concat(new string[]
			{
				class109_0.enum15_0.ToString(),
				" ",
				class109_0.double_0.ToString("R", CultureInfo.InvariantCulture),
				" ",
				class109_0.EffectiveX.ToString("R", CultureInfo.InvariantCulture),
				" ",
				((class109_0.bool_0 > false) ? 1 : 0).ToString(),
				" ",
				class109_0.float_2.ToString("R", CultureInfo.InvariantCulture)
			}));
		}
		float num19 = Class108.smethod_11(num) * 0.5f;
		num19 *= 1f - Math.Max(0f, num - 5.5f) * 0.0625f;
		GClass1131 gclass = Class108.smethod_12(list6, double_1, num19, num3, list_0, list_2);
		gclass.int_1 = source2.Count((Class108.Class109 class109_0) => class109_0.enum15_0 == Class108.Enum15.Fruit);
		gclass.int_2 = source2.Count((Class108.Class109 class109_0) => class109_0.enum15_0 == Class108.Enum15.Droplet);
		gclass.int_3 = source2.Count((Class108.Class109 class109_0) => class109_0.enum15_0 == Class108.Enum15.TinyDroplet);
		if (list_0 != null)
		{
			List<Class108.Class109> list7 = (from class109_0 in source2
			orderby class109_0.double_0
			select class109_0).ToList<Class108.Class109>();
			int num20 = 0;
			int num21 = 0;
			int num22 = 0;
			int num23 = 0;
			foreach (KeyValuePair<double, GClass1131> keyValuePair in from keyValuePair_0 in list_0
			orderby keyValuePair_0.Key
			select keyValuePair_0)
			{
				while (num20 < list7.Count && list7[num20].double_0 <= keyValuePair.Key)
				{
					switch (list7[num20].enum15_0)
					{
					case Class108.Enum15.Fruit:
						num21++;
						break;
					case Class108.Enum15.Droplet:
						num22++;
						break;
					case Class108.Enum15.TinyDroplet:
						num23++;
						break;
					}
					num20++;
				}
				keyValuePair.Value.int_1 = num21;
				keyValuePair.Value.int_2 = num22;
				keyValuePair.Value.int_3 = num23;
			}
		}
		return gclass;
	}

	// Token: 0x06003A98 RID: 15000 RVA: 0x0002A5C7 File Offset: 0x000287C7
	private static string smethod_1(string[] string_0)
	{
		return string_0[1].Trim();
	}

	// Token: 0x06003A99 RID: 15001 RVA: 0x00186248 File Offset: 0x00184448
	private static void smethod_2(Class108.Class110 class110_0, List<Class108.Struct11> list_0, double double_1, double double_2)
	{
		Class108.Struct11 @struct = Class108.smethod_16(list_0, class110_0.double_0);
		double num = -100.0 / class110_0.double_1;
		double num2 = (num < 0.0) ? ((double)Math.Max(10f, Math.Min(1000f, (float)(-(float)num))) / 100.0) : 1.0;
		double num3 = 100.0 * double_1 / (@struct.double_1 * num2);
		double double_3 = num3 * @struct.double_1 / double_2 * class110_0.double_2;
		int num4 = class110_0.int_0 + 1;
		double distance = class110_0.class107_0.Distance;
		double double_4 = (double)num4 * distance / num3 / (double)num4;
		float num5 = Math.Max(0f, Math.Min(512f, class110_0.float_0));
		Class108.Struct13? struct2 = null;
		foreach (Class108.Struct13 struct3 in Class108.smethod_3(class110_0.double_0, double_4, num3, double_3, distance, num4))
		{
			if (struct2 != null)
			{
				double num6 = (double)((int)struct3.double_0 - (int)struct2.Value.double_0);
				if (num6 > 80.0)
				{
					double num7;
					for (num7 = num6; num7 > 100.0; num7 /= 2.0)
					{
					}
					for (double num8 = num7; num8 < num6; num8 += num7)
					{
						class110_0.list_0.Add(new Class108.Class109
						{
							enum15_0 = Class108.Enum15.TinyDroplet,
							double_0 = num8 + struct2.Value.double_0,
							float_0 = num5 + class110_0.class107_0.method_3(struct2.Value.double_1 + num8 / num6 * (struct3.double_1 - struct2.Value.double_1)).X
						});
					}
				}
			}
			struct2 = new Class108.Struct13?(struct3);
			int num9 = struct3.int_0;
			if (num9 != 0)
			{
				if (num9 - 2 <= 2)
				{
					class110_0.list_0.Add(new Class108.Class109
					{
						enum15_0 = Class108.Enum15.Fruit,
						double_0 = struct3.double_0,
						float_0 = num5 + class110_0.class107_0.method_3(struct3.double_1).X
					});
				}
			}
			else
			{
				class110_0.list_0.Add(new Class108.Class109
				{
					enum15_0 = Class108.Enum15.Droplet,
					double_0 = struct3.double_0,
					float_0 = num5 + class110_0.class107_0.method_3(struct3.double_1).X
				});
			}
		}
	}

	// Token: 0x06003A9A RID: 15002 RVA: 0x0002A5D1 File Offset: 0x000287D1
	private static IEnumerable<Class108.Struct13> smethod_3(double double_1, double double_2, double double_3, double double_4, double double_5, int int_1)
	{
		double length = Math.Min(100000.0, double_5);
		double_4 = Math.Max(0.0, Math.Min(length, double_4));
		double minDistanceFromEnd = double_3 * 10.0;
		yield return new Class108.Struct13
		{
			int_0 = 2,
			double_0 = double_1,
			double_1 = 0.0
		};
		int span = 0;
		goto IL_F4;
		for (;;)
		{
			List<Class108.Struct13>.Enumerator enumerator;
			double spanStartTime;
			try
			{
				IL_1F2:
				if (!enumerator.MoveNext())
				{
					goto JumpOutOfTryFinally-3;
				}
				goto IL_2F9;
				IL_E8:
				goto IL_227;
				IL_F4:
				if (span >= int_1)
				{
					goto IL_23E;
				}
				spanStartTime = double_1 + (double)span * double_2;
				bool flag = span % 2 == 1;
				if (double_4 == 0.0)
				{
					goto IL_214;
				}
				List<Class108.Struct13> list = new List<Class108.Struct13>();
				double num = double_4;
				goto IL_1C8;
				Block_7:
				double num2 = num / length;
				double num3 = flag ? (1.0 - num2) : num2;
				list.Add(new Class108.Struct13
				{
					int_0 = 0,
					double_0 = spanStartTime + num3 * double_2,
					double_1 = num2
				});
				num += double_4;
				IL_1C8:
				if (num > length || num >= length - minDistanceFromEnd)
				{
					goto IL_1D2;
				}
				goto Block_7;
				IL_1D2:
				if (!flag)
				{
					goto IL_1DD;
				}
				list.Reverse();
				IL_1DD:
				enumerator = list.GetEnumerator();
				goto IL_1F2;
			}
			finally
			{
				((IDisposable)enumerator).Dispose();
			}
			goto JumpOutOfTryFinally-3;
			IL_227:
			int num4 = span;
			span = num4 + 1;
			goto IL_F4;
			IL_2F9:
			Class108.Struct13 @struct = enumerator.Current;
			yield return @struct;
			continue;
			IL_214:
			if (span >= int_1 - 1)
			{
				goto IL_227;
			}
			yield return new Class108.Struct13
			{
				int_0 = 4,
				double_0 = spanStartTime + double_2,
				double_1 = (double)((span + 1) % 2)
			};
			goto IL_E8;
			JumpOutOfTryFinally-3:
			enumerator = default(List<Class108.Struct13>.Enumerator);
			goto IL_214;
		}
		IL_23E:
		double totalDuration = (double)int_1 * double_2;
		int num5 = int_1 - 1;
		double num6 = double_1 + (double)num5 * double_2;
		double num7 = Math.Max(double_1 + totalDuration / 2.0, num6 + double_2 + -36.0);
		double num8 = (num7 - num6) / double_2;
		if (int_1 % 2 == 0)
		{
			num8 = 1.0 - num8;
		}
		yield return new Class108.Struct13
		{
			int_0 = 1,
			double_0 = num7,
			double_1 = num8
		};
		yield return new Class108.Struct13
		{
			int_0 = 3,
			double_0 = double_1 + totalDuration,
			double_1 = (double)(int_1 % 2)
		};
		yield break;
		yield break;
	}

	// Token: 0x06003A9B RID: 15003 RVA: 0x00186500 File Offset: 0x00184700
	private static void smethod_4(Class108.Class110 class110_0)
	{
		int num = (int)class110_0.double_0;
		int num2 = (int)(class110_0.double_0 + class110_0.double_3);
		float num3;
		for (num3 = (float)(class110_0.double_0 + class110_0.double_3 - class110_0.double_0); num3 > 100f; num3 /= 2f)
		{
		}
		if (num3 <= 0f)
		{
			return;
		}
		for (float num4 = (float)num; num4 <= (float)num2; num4 += num3)
		{
			class110_0.list_0.Add(new Class108.Class109
			{
				enum15_0 = Class108.Enum15.Banana,
				double_0 = (double)num4
			});
		}
	}

	// Token: 0x06003A9C RID: 15004 RVA: 0x00186584 File Offset: 0x00184784
	private static void smethod_5(List<Class108.Class110> list_0, bool bool_0)
	{
		Class108.Class112 @class = new Class108.Class112(1337);
		float? num = null;
		double num2 = 0.0;
		foreach (Class108.Class110 class2 in list_0)
		{
			if (class2.class109_0 != null)
			{
				class2.class109_0.float_1 = 0f;
				if (bool_0)
				{
					Class108.smethod_6(class2.class109_0, ref num, ref num2, @class);
				}
			}
			else
			{
				if (class2.bool_1)
				{
					using (List<Class108.Class109>.Enumerator enumerator2 = class2.list_0.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							Class108.Class109 class3 = enumerator2.Current;
							class3.float_1 = (float)(@class.method_1() * 512.0);
							@class.Next();
							@class.Next();
							@class.Next();
						}
						continue;
					}
				}
				if (class2.bool_0)
				{
					num = new float?(class2.float_0 + class2.class107_0.LastControlPointX);
					num2 = class2.double_0;
					foreach (Class108.Class109 class4 in class2.list_0)
					{
						class4.float_1 = 0f;
						if (class4.enum15_0 == Class108.Enum15.TinyDroplet)
						{
							class4.float_1 = Math.Max(-class4.float_0, Math.Min(512f - class4.float_0, (float)@class.Next(-20, 20)));
						}
						else if (class4.enum15_0 == Class108.Enum15.Droplet)
						{
							@class.Next();
						}
					}
				}
			}
		}
	}

	// Token: 0x06003A9D RID: 15005 RVA: 0x00186788 File Offset: 0x00184988
	private static void smethod_6(Class108.Class109 class109_0, ref float? nullable_0, ref double double_1, Class108.Class112 class112_0)
	{
		float num = class109_0.float_0;
		double num2 = class109_0.double_0;
		if (nullable_0 != null)
		{
			float? num3 = nullable_0;
			float num4 = 0f;
			if (!(num3.GetValueOrDefault() == num4 & num3 != null))
			{
				float num5 = num - nullable_0.Value;
				int num6 = (int)(num2 - double_1);
				if (num6 > 1000)
				{
					nullable_0 = new float?(num);
					double_1 = num2;
					return;
				}
				if (num5 == 0f)
				{
					Class108.smethod_7(ref num, (double)num6 / 4.0, class112_0);
					class109_0.float_1 = num - class109_0.float_0;
					return;
				}
				if (Math.Abs(num5) < (float)(num6 / 3))
				{
					Class108.smethod_8(ref num, num5);
				}
				class109_0.float_1 = num - class109_0.float_0;
				nullable_0 = new float?(num);
				double_1 = num2;
				return;
			}
		}
		nullable_0 = new float?(num);
		double_1 = num2;
	}

	// Token: 0x06003A9E RID: 15006 RVA: 0x0018686C File Offset: 0x00184A6C
	private static void smethod_7(ref float float_5, double double_1, Class108.Class112 class112_0)
	{
		bool flag = class112_0.method_2();
		float num = Math.Min(20f, (float)class112_0.Next(0.0, Math.Max(0.0, double_1)));
		if (flag)
		{
			if (float_5 + num <= 512f)
			{
				float_5 += num;
				return;
			}
			float_5 -= num;
			return;
		}
		else
		{
			if (float_5 - num >= 0f)
			{
				float_5 -= num;
				return;
			}
			float_5 += num;
			return;
		}
	}

	// Token: 0x06003A9F RID: 15007 RVA: 0x0002A606 File Offset: 0x00028806
	private static void smethod_8(ref float float_5, float float_6)
	{
		if (float_6 > 0f)
		{
			if (float_5 + float_6 < 512f)
			{
				float_5 += float_6;
				return;
			}
		}
		else if (float_5 + float_6 > 0f)
		{
			float_5 += float_6;
		}
	}

	// Token: 0x06003AA0 RID: 15008 RVA: 0x001868E4 File Offset: 0x00184AE4
	private static List<Class108.Class109> smethod_9(List<Class108.Class110> list_0)
	{
		List<Class108.Class109> list = new List<Class108.Class109>();
		foreach (Class108.Class110 @class in list_0)
		{
			if (@class.class109_0 != null)
			{
				list.Add(@class.class109_0);
			}
			list.AddRange(@class.list_0);
		}
		return (from <>f__AnonymousType1_0 in list.Select((Class108.Class109 class109_0, int int_0) => new
		{
			gparam_0 = class109_0,
			gparam_1 = int_0
		})
		orderby <>f__AnonymousType1_0.catchObject.double_0, <>f__AnonymousType1_0.order
		select <>f__AnonymousType1_0.catchObject).ToList<Class108.Class109>();
	}

	// Token: 0x06003AA1 RID: 15009 RVA: 0x001869E8 File Offset: 0x00184BE8
	private static void smethod_10(List<Class108.Class109> list_0, float float_5)
	{
		double num = (double)(Class108.smethod_11(float_5) / 2f);
		num /= 0.800000011920929;
		int num2 = 0;
		double num3 = num;
		for (int i = 0; i < list_0.Count - 1; i++)
		{
			Class108.Class109 @class = list_0[i];
			Class108.Class109 class2 = list_0[i + 1];
			@class.bool_0 = false;
			@class.float_2 = 0f;
			int num4 = (class2.EffectiveX > @class.EffectiveX) ? 1 : -1;
			double num5 = (double)((float)((int)class2.double_0 - (int)@class.double_0) - 4.1666665f);
			double num6 = (double)Math.Abs(class2.EffectiveX - @class.EffectiveX) - ((num2 == num4) ? num3 : num);
			float num7 = (float)(num5 * 1.0 - num6);
			if (num7 < 0f)
			{
				@class.bool_0 = true;
				num3 = num;
			}
			else
			{
				@class.float_2 = num7;
				num3 = Math.Max(0.0, Math.Min(num, (double)num7));
			}
			num2 = num4;
		}
	}

	// Token: 0x06003AA2 RID: 15010 RVA: 0x00186AF0 File Offset: 0x00184CF0
	private static float smethod_11(float float_5)
	{
		float value = (float)(1.0 - 0.699999988079071 * (((double)float_5 - 5.0) / 5.0)) / 2f * 2f;
		return 106.75f * Math.Abs(value) * 0.8f;
	}

	// Token: 0x06003AA3 RID: 15011 RVA: 0x00186B4C File Offset: 0x00184D4C
	private static GClass1131 smethod_12(List<Class108.Class109> list_0, double double_1, float float_5, float float_6, List<KeyValuePair<double, GClass1131>> list_1, List<KeyValuePair<double, double>> list_2)
	{
		Class108.<>c__DisplayClass26_0 CS$<>8__locals1;
		CS$<>8__locals1.approachRate = float_6;
		CS$<>8__locals1.clockRate = double_1;
		if (list_0.Count == 0)
		{
			return Class108.smethod_18(0.0, 0, ref CS$<>8__locals1);
		}
		List<Class108.Class111> list = new List<Class108.Class111>(list_0.Count);
		float num = 41f / float_5;
		for (int i = 1; i < list_0.Count; i++)
		{
			Class108.Class111 @class = new Class108.Class111
			{
				class109_0 = list_0[i],
				class109_1 = list_0[i - 1],
				int_0 = list.Count,
				double_0 = CS$<>8__locals1.clockRate,
				double_1 = list_0[i].double_0 / CS$<>8__locals1.clockRate,
				double_2 = (list_0[i].double_0 - list_0[i - 1].double_0) / CS$<>8__locals1.clockRate
			};
			@class.float_0 = @class.class109_0.EffectiveX * num;
			@class.float_1 = @class.class109_1.EffectiveX * num;
			@class.double_3 = Math.Max(40.0, @class.double_2);
			@class.float_3 = ((@class.int_0 == 0) ? @class.float_1 : list[@class.int_0 - 1].float_2);
			@class.float_2 = Math.Max(@class.float_0 - 25f, Math.Min(@class.float_0 + 25f, @class.float_3));
			@class.float_4 = @class.float_2 - @class.float_3;
			@class.float_5 = @class.float_0 - @class.float_3;
			if (@class.class109_1.bool_0)
			{
				@class.float_2 = @class.float_0;
			}
			list.Add(@class);
		}
		List<double> list2 = new List<double>();
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		int num5 = 1;
		foreach (Class108.Class111 class2 in list)
		{
			if (class2.int_0 == 0)
			{
				num3 = Math.Ceiling(class2.double_1 / 750.0) * 750.0;
			}
			while (class2.double_1 > num3)
			{
				list2.Add(num2);
				num2 = num4 * GClass1147.smethod_10(0.2, (num3 - list[class2.int_0 - 1].double_1) / 1000.0);
				num3 += 750.0;
			}
			num4 *= GClass1147.smethod_10(0.2, class2.double_2 / 1000.0);
			num4 += Class108.smethod_13(class2, list);
			num2 = Math.Max(num4, num2);
			if (list_2 != null)
			{
				list_2.Add(new KeyValuePair<double, double>(class2.class109_0.double_0, num4));
			}
			if (list_1 != null)
			{
				while (num5 < list_0.Count && list_0[num5].double_0 <= class2.class109_0.double_0)
				{
					num5++;
				}
				list_1.Add(new KeyValuePair<double, GClass1131>(class2.class109_0.double_0, Class108.smethod_18(Class108.StarRating(list2, num2), num5, ref CS$<>8__locals1)));
			}
		}
		return Class108.smethod_18(Class108.StarRating(list2, num2), list_0.Count, ref CS$<>8__locals1);
	}

	// Token: 0x06003AA4 RID: 15012 RVA: 0x00186EF4 File Offset: 0x001850F4
	private static double StarRating(List<double> list_0, double double_1)
	{
		double num = 0.0;
		double num2 = 1.0;
		foreach (double num3 in from double_0 in list_0.Append(double_1)
		where double_0 > 0.0
		orderby double_0 descending
		select double_0)
		{
			num += num3 * num2;
			num2 *= 0.94;
		}
		return Math.Sqrt(num) * 4.59;
	}

	// Token: 0x06003AA5 RID: 15013 RVA: 0x00186FBC File Offset: 0x001851BC
	private static double smethod_13(Class108.Class111 class111_0, List<Class108.Class111> list_0)
	{
		Class108.Class111 @class = (class111_0.int_0 >= 1) ? list_0[class111_0.int_0 - 1] : null;
		Class108.Class111 class2 = (class111_0.int_0 >= 2) ? list_0[class111_0.int_0 - 2] : null;
		double num = class111_0.double_0;
		double num2 = class111_0.double_3 + 13.0 + 3.0 / num;
		double num3 = GClass1147.smethod_10((double)Math.Abs(class111_0.float_4), 1.3) / 510.0;
		double num4 = Math.Sqrt(num2);
		double num5 = 0.0;
		if ((double)Math.Abs(class111_0.float_4) > 0.1)
		{
			if (class111_0.int_0 >= 1 && (double)Math.Abs(@class.float_4) > 0.1 && Math.Sign(class111_0.float_4) != Math.Sign(@class.float_4))
			{
				double num6 = (double)(Math.Min(50f, Math.Abs(class111_0.float_4)) / 50f);
				double num7 = Math.Max((double)(Math.Min(70f, Math.Abs(@class.float_4)) / 70f), 0.38);
				num3 += 21.0 / Math.Sqrt(@class.double_3 + 16.0) * num6 * num7 * Math.Max(1.0 - GClass1147.smethod_11(num2 / 1000.0, 3), 0.0);
			}
			num3 += 12.5 * (double)Math.Min(Math.Abs(class111_0.float_4), 82f) / 246.0 / num4;
		}
		int num8 = 0;
		for (int i = 0; i < Math.Min(class111_0.int_0, 10); i++)
		{
			Class108.Class111 class3 = list_0[class111_0.int_0 - (i + 1)];
			if (Math.Sign(class111_0.float_4) != Math.Sign(class3.float_4) || class111_0.float_4 == 0f || class3.float_4 == 0f)
			{
				break;
			}
			double num9 = Math.Abs((double)class111_0.float_4 / class111_0.double_3);
			double num10 = Math.Abs((double)class3.float_4 / class3.double_3);
			if (Math.Abs(num9 / num10 - 1.0) > 0.05)
			{
				break;
			}
			num8++;
		}
		num3 *= GClass1147.smethod_11(0.7, num8);
		if (class111_0.class109_1.float_2 <= 20f)
		{
			if (!class111_0.class109_1.bool_0)
			{
				num5 += 5.7;
			}
			num3 *= 1.0 + num5 * (double)((20f - class111_0.class109_1.float_2) / 20f) * GClass1147.smethod_10(Math.Min(class111_0.double_3 * num, 265.0) / 265.0, 1.5);
		}
		if (class111_0.int_0 >= 2 && Math.Abs(class111_0.float_5) <= 82f && class111_0.float_5 == -@class.float_5 && @class.float_5 == -class2.float_5 && class111_0.double_3 == @class.double_3 && @class.double_3 == class2.double_3)
		{
			num3 = 0.0;
		}
		return num3 / num2;
	}

	// Token: 0x06003AA6 RID: 15014 RVA: 0x00029765 File Offset: 0x00027965
	private static double smethod_14(string string_0)
	{
		return double.Parse(string_0.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture);
	}

	// Token: 0x06003AA7 RID: 15015 RVA: 0x0002759A File Offset: 0x0002579A
	private static float smethod_15(string string_0)
	{
		return float.Parse(string_0.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture);
	}

	// Token: 0x06003AA8 RID: 15016 RVA: 0x00187348 File Offset: 0x00185548
	private static Class108.Struct11 smethod_16(List<Class108.Struct11> list_0, double double_1)
	{
		if (list_0.Count == 0)
		{
			return new Class108.Struct11
			{
				double_0 = 0.0,
				double_1 = 1000.0
			};
		}
		Class108.Struct11 result = list_0[0];
		foreach (Class108.Struct11 @struct in list_0)
		{
			if (@struct.double_0 > double_1)
			{
				break;
			}
			result = @struct;
		}
		return result;
	}

	// Token: 0x06003AA9 RID: 15017 RVA: 0x001873D8 File Offset: 0x001855D8
	private static double smethod_17(List<Class108.Struct12> list_0, double double_1)
	{
		double result = 1.0;
		foreach (Class108.Struct12 @struct in list_0)
		{
			if (@struct.double_0 > double_1)
			{
				break;
			}
			result = @struct.double_1;
		}
		return result;
	}

	// Token: 0x06003AAA RID: 15018 RVA: 0x0002A637 File Offset: 0x00028837
	[CompilerGenerated]
	internal static GClass1131 smethod_18(double double_1, int int_1, ref Class108.<>c__DisplayClass26_0 <>c__DisplayClass26_0_0)
	{
		return new GClass1131
		{
			double_0 = double_1,
			int_0 = int_1,
			double_1 = (double)<>c__DisplayClass26_0_0.approachRate,
			double_2 = <>c__DisplayClass26_0_0.clockRate,
			int_4 = int_1
		};
	}

	// Token: 0x04002B27 RID: 11047
	private const float float_0 = 512f;

	// Token: 0x04002B28 RID: 11048
	private const float float_1 = 106.75f;

	// Token: 0x04002B29 RID: 11049
	private const float float_2 = 0.8f;

	// Token: 0x04002B2A RID: 11050
	private const double double_0 = 1.0;

	// Token: 0x04002B2B RID: 11051
	private const float float_3 = 41f;

	// Token: 0x04002B2C RID: 11052
	private const float float_4 = 16f;

	// Token: 0x04002B2D RID: 11053
	private const int int_0 = 1337;

	// Token: 0x020007E0 RID: 2016
	private enum Enum15
	{
		// Token: 0x04002B2F RID: 11055
		Fruit,
		// Token: 0x04002B30 RID: 11056
		Droplet,
		// Token: 0x04002B31 RID: 11057
		TinyDroplet,
		// Token: 0x04002B32 RID: 11058
		Banana
	}

	// Token: 0x020007E1 RID: 2017
	private sealed class Class109
	{
		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06003AAB RID: 15019 RVA: 0x0002A66C File Offset: 0x0002886C
		public float EffectiveX
		{
			get
			{
				return Math.Max(0f, Math.Min(512f, this.float_0 + this.float_1));
			}
		}

		// Token: 0x04002B33 RID: 11059
		public Class108.Enum15 enum15_0;

		// Token: 0x04002B34 RID: 11060
		public double double_0;

		// Token: 0x04002B35 RID: 11061
		public float float_0;

		// Token: 0x04002B36 RID: 11062
		public float float_1;

		// Token: 0x04002B37 RID: 11063
		public bool bool_0;

		// Token: 0x04002B38 RID: 11064
		public float float_2;
	}

	// Token: 0x020007E2 RID: 2018
	private sealed class Class110
	{
		// Token: 0x04002B39 RID: 11065
		public double double_0;

		// Token: 0x04002B3A RID: 11066
		public float float_0;

		// Token: 0x04002B3B RID: 11067
		public bool bool_0;

		// Token: 0x04002B3C RID: 11068
		public bool bool_1;

		// Token: 0x04002B3D RID: 11069
		public Class107 class107_0;

		// Token: 0x04002B3E RID: 11070
		public int int_0;

		// Token: 0x04002B3F RID: 11071
		public double double_1 = 1.0;

		// Token: 0x04002B40 RID: 11072
		public double double_2 = 1.0;

		// Token: 0x04002B41 RID: 11073
		public double double_3;

		// Token: 0x04002B42 RID: 11074
		public Class108.Class109 class109_0;

		// Token: 0x04002B43 RID: 11075
		public readonly List<Class108.Class109> list_0 = new List<Class108.Class109>();
	}

	// Token: 0x020007E3 RID: 2019
	private struct Struct11
	{
		// Token: 0x04002B44 RID: 11076
		public double double_0;

		// Token: 0x04002B45 RID: 11077
		public double double_1;
	}

	// Token: 0x020007E4 RID: 2020
	private struct Struct12
	{
		// Token: 0x04002B46 RID: 11078
		public double double_0;

		// Token: 0x04002B47 RID: 11079
		public double double_1;
	}

	// Token: 0x020007E5 RID: 2021
	private struct Struct13
	{
		// Token: 0x04002B48 RID: 11080
		public int int_0;

		// Token: 0x04002B49 RID: 11081
		public double double_0;

		// Token: 0x04002B4A RID: 11082
		public double double_1;
	}

	// Token: 0x020007E6 RID: 2022
	private sealed class Class111
	{
		// Token: 0x04002B4B RID: 11083
		public Class108.Class109 class109_0;

		// Token: 0x04002B4C RID: 11084
		public Class108.Class109 class109_1;

		// Token: 0x04002B4D RID: 11085
		public int int_0;

		// Token: 0x04002B4E RID: 11086
		public double double_0;

		// Token: 0x04002B4F RID: 11087
		public double double_1;

		// Token: 0x04002B50 RID: 11088
		public double double_2;

		// Token: 0x04002B51 RID: 11089
		public double double_3;

		// Token: 0x04002B52 RID: 11090
		public float float_0;

		// Token: 0x04002B53 RID: 11091
		public float float_1;

		// Token: 0x04002B54 RID: 11092
		public float float_2;

		// Token: 0x04002B55 RID: 11093
		public float float_3;

		// Token: 0x04002B56 RID: 11094
		public float float_4;

		// Token: 0x04002B57 RID: 11095
		public float float_5;
	}

	// Token: 0x020007E7 RID: 2023
	private sealed class Class112
	{
		// Token: 0x06003AAF RID: 15023 RVA: 0x0002A6C1 File Offset: 0x000288C1
		public Class112(int int_1)
		{
			this.uint_1 = (uint)int_1;
		}

		// Token: 0x06003AB0 RID: 15024 RVA: 0x00187440 File Offset: 0x00185640
		public uint method_0()
		{
			uint num = this.uint_1 ^ this.uint_1 << 11;
			this.uint_1 = this.uint_2;
			this.uint_2 = this.uint_3;
			this.uint_3 = this.uint_4;
			return this.uint_4 = (this.uint_4 ^ this.uint_4 >> 19 ^ num ^ num >> 8);
		}

		// Token: 0x06003AB1 RID: 15025 RVA: 0x0002A6F9 File Offset: 0x000288F9
		public int Next()
		{
			return (int)(2147483647U & this.method_0());
		}

		// Token: 0x06003AB2 RID: 15026 RVA: 0x0002A707 File Offset: 0x00028907
		public int Next(int int_1, int int_2)
		{
			return (int)((double)int_1 + this.method_1() * (double)(int_2 - int_1));
		}

		// Token: 0x06003AB3 RID: 15027 RVA: 0x0002A718 File Offset: 0x00028918
		public int Next(double double_1, double double_2)
		{
			return (int)(double_1 + this.method_1() * (double_2 - double_1));
		}

		// Token: 0x06003AB4 RID: 15028 RVA: 0x0002A727 File Offset: 0x00028927
		public double method_1()
		{
			return 4.656612873077393E-10 * (double)this.Next();
		}

		// Token: 0x06003AB5 RID: 15029 RVA: 0x001874A4 File Offset: 0x001856A4
		public bool method_2()
		{
			if (this.int_0 == 32)
			{
				this.uint_5 = this.method_0();
				this.int_0 = 1;
				return (this.uint_5 & 1U) == 1U;
			}
			this.int_0++;
			return ((this.uint_5 >>= 1) & 1U) == 1U;
		}

		// Token: 0x04002B58 RID: 11096
		private const double double_0 = 4.656612873077393E-10;

		// Token: 0x04002B59 RID: 11097
		private const uint uint_0 = 2147483647U;

		// Token: 0x04002B5A RID: 11098
		private uint uint_1;

		// Token: 0x04002B5B RID: 11099
		private uint uint_2 = 842502087U;

		// Token: 0x04002B5C RID: 11100
		private uint uint_3 = 3579807591U;

		// Token: 0x04002B5D RID: 11101
		private uint uint_4 = 273326509U;

		// Token: 0x04002B5E RID: 11102
		private uint uint_5;

		// Token: 0x04002B5F RID: 11103
		private int int_0 = 32;
	}
}
