using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

// Token: 0x02000698 RID: 1688
[Attribute2]
internal static class Class76
{
	// Token: 0x060032A7 RID: 12967 RVA: 0x0014C8F8 File Offset: 0x0014AAF8
	internal static Class76.Class77 Get(string string_1)
	{
		Class76.smethod_0();
		Class76.Class77 result;
		if (!Class76.dictionary_0.TryGetValue(string_1 ?? string.Empty, out result))
		{
			return null;
		}
		return result;
	}

	// Token: 0x060032A8 RID: 12968 RVA: 0x0014C928 File Offset: 0x0014AB28
	internal static void Note(string string_1, int int_0, double double_0)
	{
		if (string.IsNullOrEmpty(string_1))
		{
			return;
		}
		Class76.smethod_0();
		Class76.Class77 @class;
		if (!Class76.dictionary_0.TryGetValue(string_1, out @class))
		{
			@class = (Class76.dictionary_0[string_1] = new Class76.Class77());
		}
		bool flag = false;
		DateTime utcNow = DateTime.UtcNow;
		if (int_0 > 0 && (@class.int_0 <= 0 || int_0 < @class.int_0))
		{
			@class.int_0 = int_0;
			@class.dateTime_0 = utcNow;
			flag = true;
		}
		if (double_0 > @class.double_0 + 1E-09)
		{
			@class.double_0 = double_0;
			@class.dateTime_1 = utcNow;
			flag = true;
		}
		if (flag)
		{
			Class76.Save();
		}
	}

	// Token: 0x17000280 RID: 640
	// (get) Token: 0x060032A9 RID: 12969 RVA: 0x00026005 File Offset: 0x00024205
	private static string FilePath
	{
		get
		{
			return GClass515.smethod_1("nekiosu.peaks.json");
		}
	}

	// Token: 0x060032AA RID: 12970 RVA: 0x0014C9C0 File Offset: 0x0014ABC0
	private static void smethod_0()
	{
		if (Class76.dictionary_0 != null)
		{
			return;
		}
		Class76.dictionary_0 = new Dictionary<string, Class76.Class77>(StringComparer.Ordinal);
		try
		{
			if (File.Exists(Class76.FilePath))
			{
				foreach (GClass500 gclass in GClass499.Parse(File.ReadAllText(Class76.FilePath, Encoding.UTF8)).Properties())
				{
					GClass499 gclass2 = gclass.Value as GClass499;
					if (gclass2 != null)
					{
						Class76.dictionary_0[gclass.Name] = new Class76.Class77
						{
							int_0 = ((int?)gclass2["rank"]).GetValueOrDefault(),
							dateTime_0 = Class76.Time(gclass2["rank_time"]),
							double_0 = ((double?)gclass2["acc"]).GetValueOrDefault(),
							dateTime_1 = Class76.Time(gclass2["acc_time"])
						};
					}
				}
			}
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "reading nekiosu.peaks.json", GEnum206.Runtime);
		}
	}

	// Token: 0x060032AB RID: 12971 RVA: 0x0014CAF0 File Offset: 0x0014ACF0
	private static DateTime Time(GClass495 gclass495_0)
	{
		DateTime result;
		if (!DateTime.TryParse((string)gclass495_0, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out result))
		{
			return DateTime.MinValue;
		}
		return result;
	}

	// Token: 0x060032AC RID: 12972 RVA: 0x0014CB1C File Offset: 0x0014AD1C
	private static void Save()
	{
		try
		{
			GClass499 gclass = new GClass499();
			foreach (KeyValuePair<string, Class76.Class77> keyValuePair in Class76.dictionary_0)
			{
				GClass499 gclass2 = gclass;
				string key = keyValuePair.Key;
				GClass499 gclass3 = new GClass499();
				gclass3["rank"] = keyValuePair.Value.int_0;
				gclass3["rank_time"] = keyValuePair.Value.dateTime_0.ToString("o", CultureInfo.InvariantCulture);
				gclass3["acc"] = keyValuePair.Value.double_0;
				gclass3["acc_time"] = keyValuePair.Value.dateTime_1.ToString("o", CultureInfo.InvariantCulture);
				gclass2[key] = gclass3;
			}
			byte[] bytes = Encoding.UTF8.GetBytes(gclass.ToString((GEnum20)0, Array.Empty<GClass470>()));
			using (GStream17 gstream = new GStream17(Class76.FilePath))
			{
				gstream.Write(bytes, 0, bytes.Length);
			}
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "saving nekiosu.peaks.json", GEnum206.Runtime);
		}
	}

	// Token: 0x04002575 RID: 9589
	private const string string_0 = "nekiosu.peaks.json";

	// Token: 0x04002576 RID: 9590
	private static Dictionary<string, Class76.Class77> dictionary_0;

	// Token: 0x02000699 RID: 1689
	[Attribute2]
	internal sealed class Class77
	{
		// Token: 0x04002577 RID: 9591
		public int int_0;

		// Token: 0x04002578 RID: 9592
		public DateTime dateTime_0;

		// Token: 0x04002579 RID: 9593
		public double double_0;

		// Token: 0x0400257A RID: 9594
		public DateTime dateTime_1;
	}
}
