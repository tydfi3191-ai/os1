using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Threading;

// Token: 0x02000681 RID: 1665
[Attribute2]
internal static class Class70
{
	// Token: 0x1700027D RID: 637
	// (get) Token: 0x0600325B RID: 12891 RVA: 0x00025D5A File Offset: 0x00023F5A
	internal static bool Available
	{
		get
		{
			return !GClass516.FullyOffline && GClass1486.gclass1491_33.method_0();
		}
	}

	// Token: 0x0600325C RID: 12892 RVA: 0x00025D6F File Offset: 0x00023F6F
	private static long smethod_0(double double_0, GEnum149 genum149_0)
	{
		return (long)Math.Round(double_0 * 100.0) * 4L + (long)genum149_0;
	}

	// Token: 0x0600325D RID: 12893 RVA: 0x00025D8F File Offset: 0x00023F8F
	private static bool smethod_1(double double_0)
	{
		return Class70.Available && !double.IsNaN(double_0) && !double.IsInfinity(double_0) && double_0 >= 0.01;
	}

	// Token: 0x0600325E RID: 12894 RVA: 0x0014A50C File Offset: 0x0014870C
	internal static int? Get(double double_0, Action action_0, GEnum149 genum149_0 = GEnum149.Osu)
	{
		int? result;
		if (!Class70.smethod_1(double_0))
		{
			result = null;
			return result;
		}
		long num = Class70.smethod_0(double_0, genum149_0);
		object obj = Class70.object_0;
		lock (obj)
		{
			Class70.Class71 @class;
			if (Class70.dictionary_0.TryGetValue(num, out @class) && DateTime.UtcNow - @class.dateTime_0 < Class70.timeSpan_0)
			{
				result = new int?(@class.int_0);
			}
			else
			{
				DateTime t;
				if (!Class70.dictionary_2.TryGetValue(num, out t) || !(DateTime.UtcNow < t))
				{
					Class70.smethod_3(num, action_0);
				}
				result = null;
			}
		}
		return result;
	}

	// Token: 0x0600325F RID: 12895 RVA: 0x0014A5CC File Offset: 0x001487CC
	internal static bool smethod_2(double double_0, GEnum149 genum149_0 = GEnum149.Osu)
	{
		if (!Class70.smethod_1(double_0))
		{
			return true;
		}
		object obj = Class70.object_0;
		bool result;
		lock (obj)
		{
			result = !Class70.dictionary_1.ContainsKey(Class70.smethod_0(double_0, genum149_0));
		}
		return result;
	}

	// Token: 0x06003260 RID: 12896 RVA: 0x0014A628 File Offset: 0x00148828
	private static void smethod_3(long long_0, Action action_0)
	{
		List<Action> list;
		if (Class70.dictionary_1.TryGetValue(long_0, out list))
		{
			if (action_0 != null && !list.Contains(action_0))
			{
				list.Add(action_0);
			}
			return;
		}
		Dictionary<long, List<Action>> dictionary = Class70.dictionary_1;
		long key = long_0;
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
				Match match = Class70.regex_0.Match(GClass524.smethod_0((double)(long_0 / 4L) / 100.0, Class55.smethod_0((GEnum149)(long_0 % 4L))));
				int num2;
				if (match.Success && int.TryParse(match.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out num2) && num2 > 0)
				{
					num = new int?(num2);
				}
			}
			catch (Exception ex)
			{
				GClass1479.smethod_4(string.Concat(new string[]
				{
					"Rank: could not ask for the rank of ",
					((double)(long_0 / 4L) / 100.0).ToString("0.##", CultureInfo.InvariantCulture),
					"pp (",
					ex.Message,
					")"
				}), GEnum206.Runtime, (GEnum245)1);
			}
			object obj = Class70.object_0;
			List<Action> waiting;
			lock (obj)
			{
				Class70.dictionary_1.TryGetValue(long_0, out waiting);
				Class70.dictionary_1.Remove(long_0);
				if (num != null)
				{
					Class70.dictionary_0[long_0] = new Class70.Class71
					{
						int_0 = num.Value,
						dateTime_0 = DateTime.UtcNow
					};
					Class70.dictionary_2.Remove(long_0);
				}
				else
				{
					Class70.dictionary_2[long_0] = DateTime.UtcNow + Class70.timeSpan_1;
				}
				foreach (long key2 in new List<long>(Class70.dictionary_0.Keys))
				{
					if (DateTime.UtcNow - Class70.dictionary_0[key2].dateTime_0 >= Class70.timeSpan_0)
					{
						Class70.dictionary_0.Remove(key2);
					}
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
							GClass1479.smethod_3(exception_, "a rank result's callback", GEnum206.Runtime);
						}
					}
				}, true);
			}
		});
	}

	// Token: 0x0400253C RID: 9532
	private static readonly TimeSpan timeSpan_0 = TimeSpan.FromSeconds(60.0);

	// Token: 0x0400253D RID: 9533
	private static readonly TimeSpan timeSpan_1 = TimeSpan.FromSeconds(30.0);

	// Token: 0x0400253E RID: 9534
	private static readonly Regex regex_0 = new Regex("\"rank\"\\s*:\\s*(\\d+)", RegexOptions.Compiled);

	// Token: 0x0400253F RID: 9535
	private static readonly object object_0 = new object();

	// Token: 0x04002540 RID: 9536
	private static readonly Dictionary<long, Class70.Class71> dictionary_0 = new Dictionary<long, Class70.Class71>();

	// Token: 0x04002541 RID: 9537
	private static readonly Dictionary<long, List<Action>> dictionary_1 = new Dictionary<long, List<Action>>();

	// Token: 0x04002542 RID: 9538
	private static readonly Dictionary<long, DateTime> dictionary_2 = new Dictionary<long, DateTime>();

	// Token: 0x02000682 RID: 1666
	[Attribute2]
	private sealed class Class71
	{
		// Token: 0x04002543 RID: 9539
		public int int_0;

		// Token: 0x04002544 RID: 9540
		public DateTime dateTime_0;
	}
}
