using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.Win32;

// Token: 0x02000685 RID: 1669
[Attribute2]
internal static class Class72
{
	// Token: 0x06003267 RID: 12903 RVA: 0x0014AA14 File Offset: 0x00148C14
	internal static void Start()
	{
		string fileName;
		using (OpenFileDialog openFileDialog = new OpenFileDialog())
		{
			openFileDialog.Title = "Import scores from McOsu: choose McOsu's scores.db";
			openFileDialog.Filter = "McOsu scores (scores.db)|scores.db|All files|*.*";
			openFileDialog.RestoreDirectory = true;
			string text = Class72.smethod_7();
			if (text != null)
			{
				openFileDialog.InitialDirectory = text;
				openFileDialog.FileName = "scores.db";
			}
			if (GClass1187.smethod_35(openFileDialog) != DialogResult.OK)
			{
				return;
			}
			fileName = openFileDialog.FileName;
		}
		Class72.Import(fileName);
	}

	// Token: 0x06003268 RID: 12904 RVA: 0x0014AA94 File Offset: 0x00148C94
	private static void Import(string string_0)
	{
		Class72.Class73 @class;
		try
		{
			@class = Class72.smethod_2(string_0);
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "reading McOsu's scores from " + string_0, GEnum206.Runtime);
			GClass1233.smethod_4("This file could not be read as McOsu's scores.db.", GStruct88.OrangeRed, 5000, null);
			return;
		}
		foreach (KeyValuePair<GClass934, double> keyValuePair in @class.list_1)
		{
			Class62.smethod_41(keyValuePair.Key, keyValuePair.Value, !@class.hashSet_0.Contains(keyValuePair.Key));
		}
		foreach (KeyValuePair<GClass934, float[]> keyValuePair2 in @class.dictionary_0)
		{
			Class62.smethod_47(keyValuePair2.Key, keyValuePair2.Value[0], keyValuePair2.Value[1], keyValuePair2.Value[2], keyValuePair2.Value[3]);
		}
		Dictionary<string, List<GClass934>> here = new Dictionary<string, List<GClass934>>(StringComparer.OrdinalIgnoreCase);
		foreach (KeyValuePair<string, List<GClass934>> keyValuePair3 in GClass928.smethod_5(true))
		{
			here[keyValuePair3.Key] = keyValuePair3.Value;
		}
		List<GClass934> list = @class.list_0.FindAll(delegate(GClass934 gclass934_0)
		{
			List<GClass934> list2;
			return !here.TryGetValue(gclass934_0.string_0, out list2) || !list2.Exists((GClass934 gclass934_0) => Class72.smethod_0(gclass934_0, gclass934_0));
		});
		Class62.Save();
		int num = (list.Count > 0) ? GClass928.smethod_26(list) : 0;
		int num2 = @class.list_0.Count - num;
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (GClass934 gclass in @class.list_0)
		{
			hashSet.Add(gclass.string_1 ?? string.Empty);
		}
		string item = GClass1486.gclass1494_23.GetValue() ?? string.Empty;
		hashSet.Remove(item);
		string text = "McOsu: " + num.ToString() + " score(s) imported";
		if (num2 > 0)
		{
			text = text + ", " + num2.ToString() + " were already here";
		}
		if (@class.int_0 > 0)
		{
			text = text + ", " + @class.int_0.ToString() + " with mods nekiosu does not have left out";
		}
		text += ".";
		if (num > 0 && hashSet.Count > 0)
		{
			text = text + " Some are under another name (" + string.Join(", ", hashSet) + "): see Profile Manager in the top plays.";
		}
		GClass1479.smethod_4(text + " (" + string_0 + ")", GEnum206.Runtime, (GEnum245)2);
		GClass1233.smethod_4(text, (num > 0) ? GStruct88.YellowGreen : GStruct88.Orange, 8000, null);
		Class72.smethod_1(list.FindAll((GClass934 gclass934_0) => GClass1507.smethod_7(gclass934_0.string_0) == null));
	}

	// Token: 0x06003269 RID: 12905 RVA: 0x0014ADE0 File Offset: 0x00148FE0
	private static bool smethod_0(GClass934 gclass934_0, GClass934 gclass934_1)
	{
		return gclass934_0 != null && gclass934_0.genum149_0 == GEnum149.Osu && string.Equals(gclass934_0.string_1 ?? string.Empty, gclass934_1.string_1 ?? string.Empty, StringComparison.OrdinalIgnoreCase) && gclass934_0.GetScore() == gclass934_1.GetScore() && gclass934_0.int_0 == gclass934_1.int_0 && gclass934_0.ushort_1 == gclass934_1.ushort_1 && gclass934_0.ushort_0 == gclass934_1.ushort_0 && gclass934_0.ushort_2 == gclass934_1.ushort_2 && gclass934_0.ushort_5 == gclass934_1.ushort_5 && (gclass934_0.gclass615_0 & ~(GEnum148.Nightcore | GEnum148.Perfect)) == (gclass934_1.gclass615_0 & ~(GEnum148.Nightcore | GEnum148.Perfect));
	}

	// Token: 0x0600326A RID: 12906 RVA: 0x0014AEA0 File Offset: 0x001490A0
	private static void smethod_1(List<GClass934> list_0)
	{
		Class72.<>c__DisplayClass6_0 CS$<>8__locals1 = new Class72.<>c__DisplayClass6_0();
		if (list_0.Count == 0 || GClass516.FullyOffline)
		{
			return;
		}
		CS$<>8__locals1.mirror = GClass1290.smethod_0().FirstOrDefault((GInterface52 ginterface52_0) => ginterface52_0.GetBeatmapInfoByHashUrl("0") != null);
		if (CS$<>8__locals1.mirror == null)
		{
			return;
		}
		CS$<>8__locals1.byHash = new Dictionary<string, List<GClass934>>(StringComparer.OrdinalIgnoreCase);
		foreach (GClass934 gclass in list_0)
		{
			List<GClass934> list;
			if (!CS$<>8__locals1.byHash.TryGetValue(gclass.string_0, out list))
			{
				list = (CS$<>8__locals1.byHash[gclass.string_0] = new List<GClass934>());
			}
			list.Add(gclass);
		}
		CS$<>8__locals1.hashes = new Queue<string>(CS$<>8__locals1.byHash.Keys);
		CS$<>8__locals1.found = 0;
		GClass1233.smethod_4("McOsu: looking up " + CS$<>8__locals1.hashes.Count.ToString() + " beatmap(s) that are not here...", GStruct88.YellowGreen, 4000, null);
		CS$<>8__locals1.method_0();
	}

	// Token: 0x0600326B RID: 12907 RVA: 0x0014AFD8 File Offset: 0x001491D8
	private static Class72.Class73 smethod_2(string string_0)
	{
		Class72.Class73 @class = new Class72.Class73();
		Class72.Class73 result;
		using (Stream stream = File.Open(string_0, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Write | FileShare.Delete))
		{
			GClass1288 gclass = new GClass1288(stream);
			int num = gclass.ReadInt32();
			int num2 = gclass.ReadInt32();
			if (num < 20170000 || num > 20991231 || num2 < 0)
			{
				throw new InvalidDataException("not a McOsu score database (version " + num.ToString() + ")");
			}
			for (int i = 0; i < num2; i++)
			{
				string text = gclass.ReadString();
				int num3 = gclass.ReadInt32();
				if (text == null || text.Length > 32 || num3 < 0)
				{
					throw new InvalidDataException("damaged entry " + i.ToString());
				}
				GClass1051 gclass2 = (text.Length == 32) ? GClass1507.smethod_7(text) : null;
				for (int j = 0; j < num3; j++)
				{
					byte b = gclass.ReadByte();
					int num4 = gclass.ReadInt32();
					if (num == 20210103 && num4 > 20190103)
					{
						gclass.ReadBoolean();
					}
					else if (num <= 20210103)
					{
					}
					long val = gclass.ReadInt64();
					string text2 = gclass.ReadString();
					short num5 = gclass.ReadInt16();
					short num6 = gclass.ReadInt16();
					short num7 = gclass.ReadInt16();
					short num8 = gclass.ReadInt16();
					short num9 = gclass.ReadInt16();
					short num10 = gclass.ReadInt16();
					long val2 = gclass.ReadInt64();
					short num11 = gclass.ReadInt16();
					GEnum148 genum = (GEnum148)gclass.ReadInt32();
					short num12 = gclass.ReadInt16();
					float num13 = gclass.ReadSingle();
					for (int k = 0; k < 6; k++)
					{
						gclass.ReadSingle();
					}
					float float_ = gclass.ReadSingle();
					float num14 = gclass.ReadSingle();
					float num15 = gclass.ReadSingle();
					float num16 = gclass.ReadSingle();
					float num17 = gclass.ReadSingle();
					int num18 = -1;
					if (num4 > 20180722)
					{
						num18 = gclass.ReadInt32();
						gclass.ReadInt32();
						gclass.ReadInt32();
					}
					string value = gclass.ReadString();
					bool flag = b == 0 || (num > 20210103 && num4 > 20190103);
					if (text.Length == 32 && flag)
					{
						GClass934 gclass3 = GClass941.Create(GEnum149.Osu, text2 ?? string.Empty, null, false);
						gclass3.string_0 = text;
						gclass3.string_1 = (text2 ?? string.Empty);
						gclass3.bool_1 = true;
						gclass3.dateTime_0 = DateTimeOffset.FromUnixTimeSeconds(Math.Max(0L, val)).UtcDateTime;
						gclass3.ushort_1 = (ushort)num5;
						gclass3.ushort_0 = (ushort)num6;
						gclass3.ushort_2 = (ushort)num7;
						gclass3.ushort_3 = (ushort)num8;
						gclass3.ushort_4 = (ushort)num9;
						gclass3.ushort_5 = (ushort)num10;
						gclass3.SetRawScore((int)Math.Min(2147483647L, Math.Max(0L, val2)));
						gclass3.int_0 = (int)((ushort)num11);
						gclass3.bool_3 = (num10 == 0 && num12 == 0 && (num18 <= 0 || (int)num11 >= num18));
						if (string.IsNullOrWhiteSpace(value) && Class72.smethod_3(gclass3, ref genum, float_) && Class72.smethod_5(gclass3, genum, gclass2, num14, num15, num16, num17))
						{
							gclass3.gclass615_0 = genum;
							@class.list_0.Add(gclass3);
							if (gclass2 == null)
							{
								@class.hashSet_0.Add(gclass3);
								@class.dictionary_0[gclass3] = new float[]
								{
									num14,
									num15,
									num16,
									num17
								};
							}
							if (num13 > 0f && !float.IsNaN(num13) && !float.IsInfinity(num13))
							{
								@class.list_1.Add(new KeyValuePair<GClass934, double>(gclass3, (double)num13));
							}
						}
						else
						{
							@class.int_0++;
						}
					}
				}
			}
			result = @class;
		}
		return result;
	}

	// Token: 0x0600326C RID: 12908 RVA: 0x0014B3E8 File Offset: 0x001495E8
	private static bool smethod_3(GClass934 gclass934_0, ref GEnum148 genum148_0, float float_1)
	{
		bool flag = (genum148_0 & (GEnum148.DoubleTime | GEnum148.Nightcore)) > GEnum148.None;
		bool flag2 = (genum148_0 & GEnum148.HalfTime) > GEnum148.None;
		double num = flag ? 1.5 : (flag2 ? 0.75 : 1.0);
		if (float_1 <= 0f || Math.Abs((double)float_1 - num) <= 0.005)
		{
			return true;
		}
		if ((float_1 > 1f && flag2) || (float_1 < 1f && flag))
		{
			return false;
		}
		if (float_1 > 1f && !flag)
		{
			genum148_0 |= GEnum148.DoubleTime;
		}
		else if (float_1 < 1f && !flag2)
		{
			genum148_0 |= GEnum148.HalfTime;
		}
		double num2 = Math.Round((double)float_1, 2);
		if (num2 >= GClass1124.smethod_4(genum148_0, true) && num2 <= GClass1124.smethod_5(genum148_0, true))
		{
			gclass934_0.gclass1123_0 = new GClass1123(num2, (genum148_0 & GEnum148.Nightcore) > GEnum148.None);
			return true;
		}
		return false;
	}

	// Token: 0x0600326D RID: 12909 RVA: 0x00025DB9 File Offset: 0x00023FB9
	internal static bool smethod_4(GClass934 gclass934_0, GClass1051 gclass1051_0, float float_1, float float_2, float float_3, float float_4)
	{
		return Class72.smethod_5(gclass934_0, gclass934_0.gclass615_0, gclass1051_0, float_1, float_2, float_3, float_4);
	}

	// Token: 0x0600326E RID: 12910 RVA: 0x0014B4D0 File Offset: 0x001496D0
	private static bool smethod_5(GClass934 gclass934_0, GEnum148 genum148_0, GClass1051 gclass1051_0, float float_1, float float_2, float float_3, float float_4)
	{
		if (gclass1051_0 == null)
		{
			return true;
		}
		bool flag = (genum148_0 & GEnum148.HardRock) > GEnum148.None;
		bool flag2 = (genum148_0 & GEnum148.Easy) > GEnum148.None;
		float num = flag ? 1.4f : (flag2 ? 0.5f : 1f);
		float num2 = flag ? 1.3f : (flag2 ? 0.5f : 1f);
		Dictionary<GEnum170, float> dictionary = new Dictionary<GEnum170, float>();
		Class72.smethod_6(dictionary, GEnum170.CircleSize, float_1, gclass1051_0.float_1 * num2);
		Class72.smethod_6(dictionary, GEnum170.ApproachRate, float_2, gclass1051_0.float_0 * num);
		Class72.smethod_6(dictionary, GEnum170.OverallDifficulty, float_3, gclass1051_0.float_3 * num);
		Class72.smethod_6(dictionary, GEnum170.DrainRate, float_4, gclass1051_0.float_2 * num);
		if (dictionary.Count == 0)
		{
			return true;
		}
		if (flag || flag2)
		{
			return false;
		}
		bool flag3 = false;
		foreach (float num3 in dictionary.Values)
		{
			flag3 |= (num3 < 0f || num3 > 10f);
		}
		gclass934_0.gclass1118_0 = new GClass1118(dictionary, flag3);
		return true;
	}

	// Token: 0x0600326F RID: 12911 RVA: 0x00025DD3 File Offset: 0x00023FD3
	private static void smethod_6(Dictionary<GEnum170, float> dictionary_0, GEnum170 genum170_0, float float_1, float float_2)
	{
		float_2 = Math.Min(10f, Math.Max(0f, float_2));
		if (!float.IsNaN(float_1) && Math.Abs(float_1 - float_2) > 0.05f)
		{
			dictionary_0[genum170_0] = (float)Math.Round((double)float_1, 1);
		}
	}

	// Token: 0x06003270 RID: 12912 RVA: 0x0014B5FC File Offset: 0x001497FC
	private static string smethod_7()
	{
		try
		{
			string text = Registry.GetValue("HKEY_CURRENT_USER\\Software\\Valve\\Steam", "SteamPath", null) as string;
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			List<string> list = new List<string>
			{
				text.Replace('/', '\\')
			};
			string path = Path.Combine(list[0], "steamapps", "libraryfolders.vdf");
			if (File.Exists(path))
			{
				foreach (object obj in Regex.Matches(File.ReadAllText(path), "\"path\"\\s+\"([^\"]+)\""))
				{
					Match match = (Match)obj;
					list.Add(match.Groups[1].Value.Replace("\\\\", "\\"));
				}
			}
			foreach (string path2 in list)
			{
				string text2 = Path.Combine(path2, "steamapps", "common", "McOsu");
				if (File.Exists(Path.Combine(text2, "scores.db")))
				{
					return text2;
				}
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	// Token: 0x04002547 RID: 9543
	private const byte byte_0 = 169;

	// Token: 0x04002548 RID: 9544
	private const float float_0 = 0.05f;

	// Token: 0x02000686 RID: 1670
	[Attribute2]
	private sealed class Class73
	{
		// Token: 0x04002549 RID: 9545
		public readonly List<GClass934> list_0 = new List<GClass934>();

		// Token: 0x0400254A RID: 9546
		public readonly List<KeyValuePair<GClass934, double>> list_1 = new List<KeyValuePair<GClass934, double>>();

		// Token: 0x0400254B RID: 9547
		public readonly HashSet<GClass934> hashSet_0 = new HashSet<GClass934>();

		// Token: 0x0400254C RID: 9548
		public readonly Dictionary<GClass934, float[]> dictionary_0 = new Dictionary<GClass934, float[]>();

		// Token: 0x0400254D RID: 9549
		public int int_0;
	}
}
