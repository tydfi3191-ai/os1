using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

// Token: 0x02000BAF RID: 2991
internal static class Class164
{
	// Token: 0x1700031B RID: 795
	// (get) Token: 0x06005264 RID: 21092 RVA: 0x0020BF8C File Offset: 0x0020A18C
	internal static int Current
	{
		get
		{
			GClass1051 gclass = GClass1507.smethod_4();
			if (gclass != Class164.gclass1051_0)
			{
				Class164.gclass1051_0 = gclass;
				Class164.int_2 = Class164.Get(gclass);
			}
			return Class164.int_2;
		}
	}

	// Token: 0x06005265 RID: 21093 RVA: 0x0020BFC0 File Offset: 0x0020A1C0
	internal static int Get(GClass1051 gclass1051_1)
	{
		if (gclass1051_1 == null || gclass1051_1.string_8 == null)
		{
			return 100;
		}
		Class164.smethod_0();
		int result;
		if (!Class164.dictionary_0.TryGetValue(gclass1051_1.string_8, out result))
		{
			return 100;
		}
		return result;
	}

	// Token: 0x06005266 RID: 21094 RVA: 0x0020BFF8 File Offset: 0x0020A1F8
	internal static void Set(GClass1051 gclass1051_1, int int_3)
	{
		if (gclass1051_1 != null && gclass1051_1.string_8 != null)
		{
			Class164.smethod_0();
			int_3 = Math.Max(0, Math.Min(300, int_3));
			if (int_3 == 100)
			{
				Class164.dictionary_0.Remove(gclass1051_1.string_8);
			}
			else
			{
				Class164.dictionary_0[gclass1051_1.string_8] = int_3;
			}
			if (gclass1051_1 == Class164.gclass1051_0)
			{
				Class164.int_2 = int_3;
			}
			return;
		}
	}

	// Token: 0x1700031C RID: 796
	// (get) Token: 0x06005267 RID: 21095 RVA: 0x0003914D File Offset: 0x0003734D
	private static string FilePath
	{
		get
		{
			return GClass515.smethod_1("nekiosu.hitsounds.json");
		}
	}

	// Token: 0x06005268 RID: 21096 RVA: 0x0020C060 File Offset: 0x0020A260
	private static void smethod_0()
	{
		if (Class164.dictionary_0 != null)
		{
			return;
		}
		Class164.dictionary_0 = new Dictionary<string, int>(StringComparer.Ordinal);
		try
		{
			if (File.Exists(Class164.FilePath))
			{
				foreach (GClass500 gclass in GClass499.Parse(File.ReadAllText(Class164.FilePath, Encoding.UTF8)).Properties())
				{
					int? num = (int?)gclass.Value;
					if (num != null)
					{
						Class164.dictionary_0[gclass.Name] = Math.Max(0, Math.Min(300, num.Value));
					}
				}
			}
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "reading nekiosu.hitsounds.json", GEnum206.Runtime);
		}
	}

	// Token: 0x06005269 RID: 21097 RVA: 0x0020C13C File Offset: 0x0020A33C
	internal static void Save()
	{
		if (Class164.dictionary_0 == null)
		{
			return;
		}
		try
		{
			GClass499 gclass = new GClass499();
			foreach (KeyValuePair<string, int> keyValuePair in Class164.dictionary_0)
			{
				gclass[keyValuePair.Key] = keyValuePair.Value;
			}
			byte[] bytes = Encoding.UTF8.GetBytes(gclass.ToString((GEnum20)0, Array.Empty<GClass470>()));
			using (GStream17 gstream = new GStream17(Class164.FilePath))
			{
				gstream.Write(bytes, 0, bytes.Length);
			}
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "saving nekiosu.hitsounds.json", GEnum206.Runtime);
		}
	}

	// Token: 0x04003EB7 RID: 16055
	private const string string_0 = "nekiosu.hitsounds.json";

	// Token: 0x04003EB8 RID: 16056
	internal const int int_0 = 0;

	// Token: 0x04003EB9 RID: 16057
	internal const int int_1 = 300;

	// Token: 0x04003EBA RID: 16058
	private static Dictionary<string, int> dictionary_0;

	// Token: 0x04003EBB RID: 16059
	private static GClass1051 gclass1051_0;

	// Token: 0x04003EBC RID: 16060
	private static int int_2 = 100;
}
