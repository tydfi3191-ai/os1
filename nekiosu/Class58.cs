using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

// Token: 0x02000668 RID: 1640
[Attribute2]
internal static class Class58
{
	// Token: 0x060031B3 RID: 12723 RVA: 0x001447E8 File Offset: 0x001429E8
	internal static double? smethod_0(GClass934 gclass934_1)
	{
		GClass934 gclass = Class58.gclass934_0;
		if (gclass934_1 == null || gclass == null || Class58.nullable_0 == null)
		{
			return null;
		}
		if (gclass934_1 != gclass && (!(gclass934_1.string_0 == gclass.string_0) || !(gclass934_1.dateTime_0 == gclass.dateTime_0) || !string.Equals(gclass934_1.string_1, gclass.string_1, StringComparison.OrdinalIgnoreCase)))
		{
			return null;
		}
		return Class58.nullable_0;
	}

	// Token: 0x17000273 RID: 627
	// (get) Token: 0x060031B4 RID: 12724 RVA: 0x0002570F File Offset: 0x0002390F
	internal static double? Peak
	{
		get
		{
			return Class58.nullable_0;
		}
	}

	// Token: 0x060031B5 RID: 12725 RVA: 0x0014486C File Offset: 0x00142A6C
	internal static void smethod_1(GClass934 gclass934_1, double double_0)
	{
		if (gclass934_1 == null || !Class58.IsReady)
		{
			return;
		}
		long num = (long)(((((ulong)gclass934_1.ushort_1 * 31UL + (ulong)gclass934_1.ushort_0) * 31UL + (ulong)gclass934_1.ushort_2) * 31UL + (ulong)gclass934_1.ushort_5) * 1000003UL + (ulong)((long)gclass934_1.int_0 * 7919L) + (ulong)((long)gclass934_1.GetScore()));
		if (num == Class58.long_0)
		{
			return;
		}
		Class58.long_0 = num;
		Class58.gclass934_0 = gclass934_1;
		double? num2 = Class58.smethod_4(gclass934_1, double_0);
		if (num2 != null && !double.IsNaN(num2.Value) && (Class58.nullable_0 == null || num2.Value > Class58.nullable_0.Value))
		{
			Class58.nullable_0 = new double?(num2.Value);
		}
	}

	// Token: 0x060031B6 RID: 12726 RVA: 0x00144950 File Offset: 0x00142B50
	internal static void smethod_2(GClass934 gclass934_1, GClass1051 gclass1051_0)
	{
		Class58.nullable_0 = null;
		Class58.long_0 = -1L;
		Class58.gclass934_0 = null;
		if (gclass934_1 == null || !Class82.smethod_0(gclass1051_0, gclass934_1.genum149_0) || (gclass934_1.gclass615_0 & GEnum148.Target) != GEnum148.None)
		{
			Class58.class59_0 = null;
			GClass1479.smethod_4("pp counter: not shown for this play (" + ((gclass934_1 == null || gclass1051_0 == null) ? "no score or beatmap" : (((gclass934_1.gclass615_0 & GEnum148.Target) != GEnum148.None) ? "Target Practice" : "beatmap not playable in this mode")) + ")", GEnum206.Runtime, (GEnum245)2);
			return;
		}
		Class82.Class83 settings = Class82.smethod_13(gclass934_1, gclass1051_0);
		Class58.Class59 @class = Class58.class59_0;
		if (@class != null && @class.string_0 == settings.string_0)
		{
			return;
		}
		bool wholeBeatmap = settings.nullable_0 == null && settings.nullable_1 == null;
		Class58.Class59 class2 = Class58.class59_1;
		if (wholeBeatmap && class2 != null && class2.string_0 == settings.string_0)
		{
			Class58.class59_0 = class2;
			return;
		}
		if (@class != null && @class != Class58.class59_1 && @class.keyValuePair_0 == null)
		{
			@class.Cancel();
		}
		Class58.Class59 job = new Class58.Class59
		{
			string_0 = settings.string_0
		};
		Class58.class59_0 = job;
		if (wholeBeatmap)
		{
			Class58.class59_1 = job;
		}
		new Thread(delegate()
		{
			GClass1132 gclass = null;
			try
			{
				Stopwatch stopwatch = Stopwatch.StartNew();
				Class82.Class83 settings;
				if (wholeBeatmap)
				{
					Class58.smethod_3(job, gclass1051_0, settings);
				}
				gclass = Class82.smethod_15(gclass1051_0, settings);
				if (gclass == null)
				{
					GClass1479.smethod_4("pp counter: no difficulty calculator for this beatmap", GEnum206.Runtime, (GEnum245)2);
				}
				else
				{
					job.gclass1132_0 = gclass;
					if (!job.bool_0)
					{
						List<KeyValuePair<double, GClass1127>> list = new List<KeyValuePair<double, GClass1127>>();
						Class117 class3 = new Class117();
						if (wholeBeatmap && job.class118_0 == null)
						{
							GClass1133 gclass2 = gclass as GClass1133;
							if (gclass2 != null)
							{
								gclass2.class117_0 = class3;
							}
						}
						GClass1127 gclass3 = Class82.smethod_16(gclass, settings.genum148_0, list);
						if (!job.bool_0)
						{
							if ((gclass3 != null & wholeBeatmap) && job.class118_0 == null)
							{
								try
								{
									job.class118_0 = class3.method_0(Class117.smethod_0(gclass3, class3.list_1.Count));
								}
								catch (Exception exception_)
								{
									GClass1479.smethod_3(exception_, "working out the strain graph", GEnum206.Runtime);
								}
							}
							if (list.Count == 0 && gclass3 != null)
							{
								list.Add(new KeyValuePair<double, GClass1127>(double.MinValue, gclass3));
							}
							KeyValuePair<double, GClass1127>[] array = list.ToArray();
							Array.Sort<KeyValuePair<double, GClass1127>>(array, (KeyValuePair<double, GClass1127> keyValuePair_0, KeyValuePair<double, GClass1127> keyValuePair_1) => keyValuePair_0.Key.CompareTo(keyValuePair_1.Key));
							job.keyValuePair_0 = array;
							string[] array2 = new string[7];
							array2[0] = "pp counter: difficulty ready (";
							array2[1] = array.Length.ToString();
							array2[2] = " steps, ";
							array2[3] = stopwatch.ElapsedMilliseconds.ToString();
							array2[4] = " ms";
							int num = 5;
							string text;
							if (!wholeBeatmap)
							{
								string str = ", objects ";
								settings = settings;
								string str2;
								if (settings.nullable_0 != null)
								{
									if ((str2 = settings.nullable_0.GetValueOrDefault().ToString()) != null)
									{
										goto IL_1FB;
									}
								}
								str2 = "-";
								IL_1FB:
								string str3 = " to ";
								Class82.Class83 settings2 = settings;
								string str4;
								if (settings2.nullable_1 != null)
								{
									if ((str4 = settings2.nullable_1.GetValueOrDefault().ToString()) != null)
									{
										goto IL_22E;
									}
								}
								str4 = "-";
								IL_22E:
								text = str + str2 + str3 + str4;
							}
							else
							{
								text = string.Empty;
							}
							array2[num] = text;
							array2[6] = ")";
							GClass1479.smethod_4(string.Concat(array2), GEnum206.Runtime, (GEnum245)2);
						}
					}
				}
			}
			catch (Exception exception_2)
			{
				GClass1479.smethod_3(exception_2, "working out the pp counter's difficulty", GEnum206.Runtime);
			}
			finally
			{
				if (gclass != null)
				{
					gclass.ReleaseHitObjectManager();
				}
			}
		})
		{
			IsBackground = true,
			Priority = ThreadPriority.BelowNormal,
			Name = "pp counter difficulty"
		}.Start();
	}

	// Token: 0x060031B7 RID: 12727 RVA: 0x00144B30 File Offset: 0x00142D30
	private static void smethod_3(Class58.Class59 class59_2, GClass1051 gclass1051_0, Class82.Class83 class83_0)
	{
		GClass1132 gclass = null;
		try
		{
			gclass = Class82.smethod_15(gclass1051_0, class83_0);
			GClass1133 gclass2 = gclass as GClass1133;
			if (gclass2 != null)
			{
				Class117 @class = new Class117();
				gclass2.class117_0 = @class;
				GClass1127 gclass3 = Class82.smethod_16(gclass, class83_0.genum148_0, null);
				if (gclass3 != null && @class.list_1.Count > 0)
				{
					class59_2.class118_0 = @class.method_0(Class117.smethod_0(gclass3, @class.list_1.Count));
				}
			}
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "working out the strain graph", GEnum206.Runtime);
		}
		finally
		{
			if (gclass != null)
			{
				gclass.ReleaseHitObjectManager();
			}
		}
	}

	// Token: 0x17000274 RID: 628
	// (get) Token: 0x060031B8 RID: 12728 RVA: 0x00025716 File Offset: 0x00023916
	internal static Class118 StrainGraph
	{
		get
		{
			Class58.Class59 @class = Class58.class59_1;
			if (@class == null)
			{
				return null;
			}
			return @class.class118_0;
		}
	}

	// Token: 0x17000275 RID: 629
	// (get) Token: 0x060031B9 RID: 12729 RVA: 0x0002572C File Offset: 0x0002392C
	internal static bool IsReady
	{
		get
		{
			Class58.Class59 @class = Class58.class59_0;
			return ((@class != null) ? @class.keyValuePair_0 : null) != null;
		}
	}

	// Token: 0x17000276 RID: 630
	// (get) Token: 0x060031BA RID: 12730 RVA: 0x00025746 File Offset: 0x00023946
	internal static bool IsSupported
	{
		get
		{
			return Class58.class59_0 != null;
		}
	}

	// Token: 0x060031BB RID: 12731 RVA: 0x00144BD4 File Offset: 0x00142DD4
	internal static double? smethod_4(GClass934 gclass934_1, double double_0)
	{
		GClass1127 gclass = Class58.smethod_5(double_0);
		double? result;
		if (gclass != null && gclass934_1 != null)
		{
			try
			{
				result = new double?(Class82.smethod_10(gclass, gclass934_1));
			}
			catch (Exception)
			{
				result = null;
			}
			return result;
		}
		result = null;
		return result;
	}

	// Token: 0x060031BC RID: 12732 RVA: 0x00144C28 File Offset: 0x00142E28
	internal static GClass1127 smethod_5(double double_0)
	{
		Class58.Class59 @class = Class58.class59_0;
		KeyValuePair<double, GClass1127>[] array = (@class != null) ? @class.keyValuePair_0 : null;
		if (array != null && array.Length != 0)
		{
			int i = 0;
			int num = array.Length - 1;
			int num2 = 0;
			while (i <= num)
			{
				int num3 = (i + num) / 2;
				if (array[num3].Key <= double_0)
				{
					num2 = num3;
					i = num3 + 1;
				}
				else
				{
					num = num3 - 1;
				}
			}
			return array[num2].Value;
		}
		return null;
	}

	// Token: 0x060031BD RID: 12733 RVA: 0x00144C98 File Offset: 0x00142E98
	internal static double? smethod_6(GClass934 gclass934_1)
	{
		Class58.Class59 @class = Class58.class59_0;
		KeyValuePair<double, GClass1127>[] array = (@class != null) ? @class.keyValuePair_0 : null;
		double? result;
		if (array != null && array.Length != 0 && gclass934_1 != null)
		{
			GClass1127 value = array[array.Length - 1].Value;
			try
			{
				result = new double?(Class82.smethod_11(value, Class82.smethod_7(value, Class82.smethod_9(gclass934_1))));
			}
			catch (Exception)
			{
				result = null;
			}
			return result;
		}
		result = null;
		return result;
	}

	// Token: 0x040024A5 RID: 9381
	private static volatile Class58.Class59 class59_0;

	// Token: 0x040024A6 RID: 9382
	private static volatile Class58.Class59 class59_1;

	// Token: 0x040024A7 RID: 9383
	private static double? nullable_0;

	// Token: 0x040024A8 RID: 9384
	private static long long_0 = -1L;

	// Token: 0x040024A9 RID: 9385
	private static GClass934 gclass934_0;

	// Token: 0x02000669 RID: 1641
	[Attribute2]
	private sealed class Class59
	{
		// Token: 0x060031BF RID: 12735 RVA: 0x00144D18 File Offset: 0x00142F18
		public void Cancel()
		{
			this.bool_0 = true;
			GClass1132 gclass = this.gclass1132_0;
			if (gclass != null)
			{
				gclass.bool_0 = true;
			}
		}

		// Token: 0x040024AA RID: 9386
		public string string_0;

		// Token: 0x040024AB RID: 9387
		public volatile KeyValuePair<double, GClass1127>[] keyValuePair_0;

		// Token: 0x040024AC RID: 9388
		public volatile Class118 class118_0;

		// Token: 0x040024AD RID: 9389
		public volatile bool bool_0;

		// Token: 0x040024AE RID: 9390
		public volatile GClass1132 gclass1132_0;
	}
}
