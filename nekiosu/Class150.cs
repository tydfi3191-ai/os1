using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

// Token: 0x02000A74 RID: 2676
internal static class Class150
{
	// Token: 0x06004A36 RID: 18998 RVA: 0x001E1638 File Offset: 0x001DF838
	internal static double? Get(GClass1051 gclass1051_0)
	{
		if (gclass1051_0 == null || gclass1051_0.string_8 == null)
		{
			return null;
		}
		Class150.smethod_0();
		double value;
		if (!Class150.dictionary_0.TryGetValue(Class150.Key(gclass1051_0), out value))
		{
			return null;
		}
		return new double?(value);
	}

	// Token: 0x06004A37 RID: 18999 RVA: 0x001E1684 File Offset: 0x001DF884
	private static string Key(GClass1051 gclass1051_0)
	{
		double? num = Class152.smethod_2();
		if (num == null)
		{
			return gclass1051_0.string_8;
		}
		return gclass1051_0.string_8 + "@" + num.Value.ToString("0.00", CultureInfo.InvariantCulture);
	}

	// Token: 0x06004A38 RID: 19000 RVA: 0x001E16D0 File Offset: 0x001DF8D0
	internal static void Set(GClass1051 gclass1051_0, double? nullable_0)
	{
		if (gclass1051_0 == null || gclass1051_0.string_8 == null)
		{
			return;
		}
		Class150.smethod_0();
		if (nullable_0 != null && !double.IsNaN(nullable_0.Value) && !double.IsInfinity(nullable_0.Value))
		{
			Class150.dictionary_0[Class150.Key(gclass1051_0)] = Math.Max(0.1, Math.Min(3.0, nullable_0.Value));
			return;
		}
		Class150.dictionary_0.Remove(Class150.Key(gclass1051_0));
	}

	// Token: 0x1700030C RID: 780
	// (get) Token: 0x06004A39 RID: 19001 RVA: 0x00033E28 File Offset: 0x00032028
	private static string FilePath
	{
		get
		{
			return GClass515.smethod_1("nekiosu.gamma.json");
		}
	}

	// Token: 0x06004A3A RID: 19002 RVA: 0x001E1758 File Offset: 0x001DF958
	private static void smethod_0()
	{
		if (Class150.dictionary_0 != null)
		{
			return;
		}
		Class150.dictionary_0 = new Dictionary<string, double>(StringComparer.Ordinal);
		try
		{
			if (File.Exists(Class150.FilePath))
			{
				foreach (GClass500 gclass in GClass499.Parse(File.ReadAllText(Class150.FilePath, Encoding.UTF8)).Properties())
				{
					double? num = (double?)gclass.Value;
					if (num != null && !double.IsNaN(num.Value) && !double.IsInfinity(num.Value))
					{
						Class150.dictionary_0[gclass.Name] = Math.Max(0.1, Math.Min(3.0, num.Value));
					}
				}
			}
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "reading nekiosu.gamma.json", GEnum206.Runtime);
		}
	}

	// Token: 0x06004A3B RID: 19003 RVA: 0x001E185C File Offset: 0x001DFA5C
	internal static void Save()
	{
		if (Class150.dictionary_0 == null)
		{
			return;
		}
		try
		{
			GClass499 gclass = new GClass499();
			foreach (KeyValuePair<string, double> keyValuePair in Class150.dictionary_0)
			{
				gclass[keyValuePair.Key] = keyValuePair.Value;
			}
			byte[] bytes = Encoding.UTF8.GetBytes(gclass.ToString((GEnum20)0, Array.Empty<GClass470>()));
			using (GStream17 gstream = new GStream17(Class150.FilePath))
			{
				gstream.Write(bytes, 0, bytes.Length);
			}
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "saving nekiosu.gamma.json", GEnum206.Runtime);
		}
	}

	// Token: 0x0400374C RID: 14156
	private const string string_0 = "nekiosu.gamma.json";

	// Token: 0x0400374D RID: 14157
	private static Dictionary<string, double> dictionary_0;
}
