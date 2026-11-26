using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;

// Token: 0x0200066C RID: 1644
[Attribute2]
internal static class Class60
{
	// Token: 0x17000277 RID: 631
	// (get) Token: 0x060031C6 RID: 12742 RVA: 0x0002576E File Offset: 0x0002396E
	internal static bool Available
	{
		get
		{
			return !GClass516.FullyOffline && GClass1486.gclass1491_34.method_0() && GClass518.IsConfigured;
		}
	}

	// Token: 0x060031C7 RID: 12743 RVA: 0x0014502C File Offset: 0x0014322C
	private static string smethod_0(string string_0, double double_0, GEnum149 genum149_0)
	{
		string[] array = new string[5];
		array[0] = string_0;
		array[1] = ":";
		int num = 2;
		int num2 = (int)genum149_0;
		array[num] = num2.ToString();
		array[3] = ":";
		array[4] = ((long)Math.Round(double_0 * 100.0)).ToString(CultureInfo.InvariantCulture);
		return string.Concat(array);
	}

	// Token: 0x060031C8 RID: 12744 RVA: 0x0002578A File Offset: 0x0002398A
	private static bool smethod_1(string string_0, double double_0)
	{
		return Class60.Available && Class57.smethod_0(string_0) && !double.IsNaN(double_0) && !double.IsInfinity(double_0) && double_0 >= 0.01;
	}

	// Token: 0x060031C9 RID: 12745 RVA: 0x00145088 File Offset: 0x00143288
	internal static int? Get(string string_0, double double_0, Action action_0, GEnum149 genum149_0 = GEnum149.Osu)
	{
		int? num;
		if (!Class60.smethod_1(string_0, double_0))
		{
			num = null;
			return num;
		}
		string_0 = string_0.ToUpperInvariant();
		string text = Class60.smethod_0(string_0, double_0, genum149_0);
		object obj = Class60.object_0;
		lock (obj)
		{
			KeyValuePair<int, DateTime> keyValuePair;
			if (Class60.dictionary_1.TryGetValue(text, out keyValuePair) && DateTime.UtcNow - keyValuePair.Value < Class60.timeSpan_0)
			{
				int? num2;
				if (keyValuePair.Key <= 0)
				{
					num = null;
					num2 = num;
				}
				else
				{
					num2 = new int?(keyValuePair.Key);
				}
				num = num2;
			}
			else
			{
				DateTime t;
				if (!Class60.dictionary_3.TryGetValue(text, out t) || !(DateTime.UtcNow < t))
				{
					Class60.smethod_3(string_0, double_0, genum149_0, text, action_0);
				}
				num = null;
			}
		}
		return num;
	}

	// Token: 0x060031CA RID: 12746 RVA: 0x00145168 File Offset: 0x00143368
	internal static bool smethod_2(string string_0, double double_0, GEnum149 genum149_0 = GEnum149.Osu)
	{
		if (!Class60.smethod_1(string_0, double_0))
		{
			return true;
		}
		object obj = Class60.object_0;
		bool result;
		lock (obj)
		{
			result = !Class60.dictionary_2.ContainsKey(Class60.smethod_0(string_0.ToUpperInvariant(), double_0, genum149_0));
		}
		return result;
	}

	// Token: 0x060031CB RID: 12747 RVA: 0x001451C8 File Offset: 0x001433C8
	private static void smethod_3(string string_0, double double_0, GEnum149 genum149_0, string string_1, Action action_0)
	{
		List<Action> list;
		if (Class60.dictionary_2.TryGetValue(string_1, out list))
		{
			if (action_0 != null && !list.Contains(action_0))
			{
				list.Add(action_0);
			}
			return;
		}
		Dictionary<string, List<Action>> dictionary = Class60.dictionary_2;
		string key = string_1;
		List<Action> value;
		if (action_0 == null)
		{
			value = new List<Action>();
		}
		else
		{
			(value = new List<Action>()).Add(action_0);
		}
		dictionary[key] = value;
		ThreadPool.QueueUserWorkItem(delegate(object object_0)
		{
			int? num = null;
			try
			{
				num = new int?(Class60.smethod_4(string_0, Math.Round(double_0, 2), Class55.smethod_0(genum149_0)));
			}
			catch (Exception ex)
			{
				GClass1479.smethod_4(string.Concat(new string[]
				{
					"Country rank: could not look up ",
					string_0,
					" for ",
					double_0.ToString("0.##", CultureInfo.InvariantCulture),
					"pp (",
					ex.Message,
					")"
				}), GEnum206.Runtime, (GEnum245)1);
			}
			object obj = Class60.object_0;
			List<Action> waiting;
			lock (obj)
			{
				Class60.dictionary_2.TryGetValue(string_1, out waiting);
				Class60.dictionary_2.Remove(string_1);
				if (num != null)
				{
					Class60.dictionary_1[string_1] = new KeyValuePair<int, DateTime>(num.Value, DateTime.UtcNow);
					Class60.dictionary_3.Remove(string_1);
				}
				else
				{
					Class60.dictionary_3[string_1] = DateTime.UtcNow + Class60.timeSpan_1;
				}
			}
			if (waiting != null && waiting.Count > 0)
			{
				GClass1187.gclass621_0.Schedule(delegate()
				{
					foreach (Action action in waiting)
					{
						try
						{
							action();
						}
						catch (Exception exception_)
						{
							GClass1479.smethod_3(exception_, "a country rank result's callback", GEnum206.Runtime);
						}
					}
				}, true);
			}
		});
	}

	// Token: 0x060031CC RID: 12748 RVA: 0x0014525C File Offset: 0x0014345C
	private static int smethod_4(string string_0, double double_0, string string_1)
	{
		Class60.Class61 @class = Class60.smethod_6(string_0, 1, string_1);
		if (@class.double_0.Length == 0 || double_0 > @class.double_0[0])
		{
			return 1;
		}
		int num = Math.Max(1, Math.Min(200, (@class.int_0 + 50 - 1) / 50));
		int i = 1;
		int num2 = num;
		while (i < num2)
		{
			int num3 = (i + num2) / 2;
			if (Class60.smethod_5(Class60.smethod_6(string_0, num3, string_1)) < double_0)
			{
				num2 = num3;
			}
			else
			{
				i = num3 + 1;
			}
		}
		Class60.Class61 class2 = Class60.smethod_6(string_0, i, string_1);
		if (Class60.smethod_5(class2) < double_0)
		{
			int num4 = 0;
			double[] double_ = class2.double_0;
			for (int j = 0; j < double_.Length; j++)
			{
				if (double_[j] > double_0)
				{
					num4++;
				}
			}
			return (i - 1) * 50 + num4 + 1;
		}
		if (@class.int_0 <= 10000 && num != 200)
		{
			return @class.int_0 + 1;
		}
		return 0;
	}

	// Token: 0x060031CD RID: 12749 RVA: 0x000257BC File Offset: 0x000239BC
	private static double smethod_5(Class60.Class61 class61_0)
	{
		if (class61_0.double_0.Length == 0)
		{
			return double.MinValue;
		}
		return class61_0.double_0[class61_0.double_0.Length - 1];
	}

	// Token: 0x060031CE RID: 12750 RVA: 0x00145348 File Offset: 0x00143548
	private static Class60.Class61 smethod_6(string string_0, int int_2, string string_1)
	{
		string key = string.Concat(new string[]
		{
			string_0,
			"#",
			string_1,
			"#",
			int_2.ToString(CultureInfo.InvariantCulture)
		});
		object obj = Class60.object_0;
		lock (obj)
		{
			Class60.Class61 @class;
			if (Class60.dictionary_0.TryGetValue(key, out @class) && DateTime.UtcNow - @class.dateTime_0 < Class60.timeSpan_0)
			{
				return @class;
			}
		}
		string text = GClass518.smethod_6(string_0, int_2, string_1);
		if (text == null)
		{
			throw new InvalidOperationException("no ranking for " + string_0);
		}
		GClass499 gclass = GClass499.Parse(text);
		List<double> list = new List<double>();
		GClass497 gclass2 = gclass["ranking"] as GClass497;
		if (gclass2 != null)
		{
			foreach (GClass495 gclass3 in gclass2)
			{
				list.Add(((double?)gclass3["pp"]).GetValueOrDefault());
			}
		}
		Class60.Class61 class2 = new Class60.Class61
		{
			double_0 = list.ToArray(),
			int_0 = (((int?)gclass["total"]) ?? list.Count),
			dateTime_0 = DateTime.UtcNow
		};
		obj = Class60.object_0;
		lock (obj)
		{
			Class60.dictionary_0[key] = class2;
			foreach (string key2 in new List<string>(Class60.dictionary_0.Keys))
			{
				if (DateTime.UtcNow - Class60.dictionary_0[key2].dateTime_0 >= Class60.timeSpan_0)
				{
					Class60.dictionary_0.Remove(key2);
				}
			}
		}
		return class2;
	}

	// Token: 0x040024B5 RID: 9397
	private const int int_0 = 50;

	// Token: 0x040024B6 RID: 9398
	private const int int_1 = 200;

	// Token: 0x040024B7 RID: 9399
	private static readonly TimeSpan timeSpan_0 = TimeSpan.FromMinutes(30.0);

	// Token: 0x040024B8 RID: 9400
	private static readonly TimeSpan timeSpan_1 = TimeSpan.FromMinutes(1.0);

	// Token: 0x040024B9 RID: 9401
	private static readonly object object_0 = new object();

	// Token: 0x040024BA RID: 9402
	private static readonly Dictionary<string, Class60.Class61> dictionary_0 = new Dictionary<string, Class60.Class61>(StringComparer.Ordinal);

	// Token: 0x040024BB RID: 9403
	private static readonly Dictionary<string, KeyValuePair<int, DateTime>> dictionary_1 = new Dictionary<string, KeyValuePair<int, DateTime>>(StringComparer.Ordinal);

	// Token: 0x040024BC RID: 9404
	private static readonly Dictionary<string, List<Action>> dictionary_2 = new Dictionary<string, List<Action>>(StringComparer.Ordinal);

	// Token: 0x040024BD RID: 9405
	private static readonly Dictionary<string, DateTime> dictionary_3 = new Dictionary<string, DateTime>(StringComparer.Ordinal);

	// Token: 0x0200066D RID: 1645
	[Attribute2]
	private sealed class Class61
	{
		// Token: 0x040024BE RID: 9406
		public double[] double_0;

		// Token: 0x040024BF RID: 9407
		public int int_0;

		// Token: 0x040024C0 RID: 9408
		public DateTime dateTime_0;
	}
}
