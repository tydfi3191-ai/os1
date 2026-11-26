using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x02000B4E RID: 2894
[ComVisible(false)]
public sealed class GClass1490
{
	// Token: 0x06004FCB RID: 20427 RVA: 0x0003788F File Offset: 0x00035A8F
	private static string smethod_0()
	{
		if (GClass515.DataDirectory == null)
		{
			return Path.Combine(GClass1490.string_0, GClass515.smethod_8("osu!.cfg"));
		}
		return GClass515.smethod_0("osu!.cfg");
	}

	// Token: 0x06004FCC RID: 20428 RVA: 0x001FF480 File Offset: 0x001FD680
	public static void smethod_1()
	{
		if (GClass1490.dictionary_0 != null)
		{
			return;
		}
		GClass1490.dictionary_0 = new Dictionary<string, string>();
		if (!File.Exists(GClass1490.smethod_0()))
		{
			return;
		}
		StreamReader streamReader = File.OpenText(GClass1490.smethod_0());
		while (!streamReader.EndOfStream)
		{
			string[] array = streamReader.ReadLine().Split(new char[]
			{
				'='
			});
			if (array.Length >= 2)
			{
				GClass1490.dictionary_0[array[0].Trim()] = array[1].Trim();
			}
		}
		streamReader.Close();
	}

	// Token: 0x06004FCD RID: 20429 RVA: 0x001FF500 File Offset: 0x001FD700
	public static void Save()
	{
		object obj = GClass1490.object_0;
		lock (obj)
		{
			GClass1490.smethod_1();
			StreamWriter streamWriter = new StreamWriter(GClass1490.smethod_0(), false);
			foreach (KeyValuePair<string, string> keyValuePair in GClass1490.dictionary_0)
			{
				streamWriter.WriteLine("{0} = {1}", keyValuePair.Key, keyValuePair.Value);
			}
			streamWriter.Close();
		}
	}

	// Token: 0x04003C87 RID: 15495
	public static string string_0 = string.Empty;

	// Token: 0x04003C88 RID: 15496
	public static Dictionary<string, string> dictionary_0;

	// Token: 0x04003C89 RID: 15497
	public static object object_0 = new object();
}
