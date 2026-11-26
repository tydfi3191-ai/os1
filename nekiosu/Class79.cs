using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

// Token: 0x0200069B RID: 1691
[Attribute2]
internal static class Class79
{
	// Token: 0x060032B7 RID: 12983 RVA: 0x0014D03C File Offset: 0x0014B23C
	internal static void smethod_0(string string_1, bool bool_0)
	{
		string fileName;
		using (SaveFileDialog saveFileDialog = new SaveFileDialog())
		{
			saveFileDialog.Title = "Export the profile " + string_1;
			saveFileDialog.Filter = "nekiosu profile (*.nekiprofile)|*.nekiprofile";
			saveFileDialog.FileName = Class79.smethod_4(string_1) + ".nekiprofile";
			saveFileDialog.RestoreDirectory = true;
			if (GClass1187.smethod_35(saveFileDialog) != DialogResult.OK)
			{
				return;
			}
			fileName = saveFileDialog.FileName;
		}
		try
		{
			GClass1233.smethod_4(string.Concat(new string[]
			{
				"Profile ",
				string_1,
				" exported (",
				Class79.smethod_1(string_1, fileName, bool_0).ToString(),
				" play(s))."
			}), GStruct88.YellowGreen, 4000, null);
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "exporting the profile " + string_1 + " to " + fileName, GEnum206.Runtime);
			GClass1233.smethod_4("The profile could not be exported.", GStruct88.OrangeRed, 5000, null);
		}
	}

	// Token: 0x060032B8 RID: 12984 RVA: 0x0014D140 File Offset: 0x0014B340
	internal static string Import()
	{
		string fileName;
		using (OpenFileDialog openFileDialog = new OpenFileDialog())
		{
			openFileDialog.Title = "Import a profile";
			openFileDialog.Filter = "nekiosu profile (*.nekiprofile)|*.nekiprofile|All files|*.*";
			openFileDialog.RestoreDirectory = true;
			if (GClass1187.smethod_35(openFileDialog) != DialogResult.OK)
			{
				return null;
			}
			fileName = openFileDialog.FileName;
		}
		string result;
		try
		{
			int num;
			int num2;
			string text = Class79.smethod_2(fileName, out num, out num2);
			GClass1233.smethod_4(string.Concat(new string[]
			{
				"Profile ",
				text,
				" imported (",
				num.ToString(),
				" play(s)",
				(num2 > 0) ? (", " + num2.ToString() + " already here") : string.Empty,
				")."
			}), GStruct88.YellowGreen, 4000, null);
			result = text;
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "importing a profile from " + fileName, GEnum206.Runtime);
			GClass1233.smethod_4("This file could not be read as a nekiosu profile.", GStruct88.OrangeRed, 5000, null);
			result = null;
		}
		return result;
	}

	// Token: 0x060032B9 RID: 12985 RVA: 0x0014D258 File Offset: 0x0014B458
	private static int smethod_1(string string_1, string string_2, bool bool_0)
	{
		List<GClass934> list = Class62.smethod_16(string_1);
		string text = string_2 + ".tmp";
		using (BinaryWriter binaryWriter = new BinaryWriter(File.Create(text), Encoding.UTF8))
		{
			binaryWriter.Write("nekiosu-profile");
			binaryWriter.Write(3);
			binaryWriter.Write(string_1);
			double? num = Class62.smethod_19(string_1, GEnum149.Osu);
			binaryWriter.Write(num != null);
			binaryWriter.Write(num.GetValueOrDefault());
			binaryWriter.Write(Class62.smethod_12(string_1, GEnum149.Osu));
			foreach (GEnum149 genum149_ in Class79.genum149_0)
			{
				double? num2 = Class62.smethod_19(string_1, genum149_);
				binaryWriter.Write(num2 != null);
				binaryWriter.Write(num2.GetValueOrDefault());
				binaryWriter.Write(Class62.smethod_12(string_1, genum149_));
			}
			Dictionary<string, int> dictionary = Class62.smethod_21(string_1);
			binaryWriter.Write(dictionary.Count);
			foreach (KeyValuePair<string, int> keyValuePair in dictionary)
			{
				binaryWriter.Write(keyValuePair.Key);
				binaryWriter.Write(keyValuePair.Value);
			}
			Class79.smethod_5(binaryWriter, Class78.smethod_1(string_1) ? File.ReadAllBytes(Class78.smethod_0(string_1)) : null);
			binaryWriter.Write(list.Count);
			foreach (GClass934 gclass in list)
			{
				Class79.smethod_5(binaryWriter, GClass928.smethod_24(gclass));
				Class62.Class67 @class = Class62.smethod_17(gclass, string_1);
				binaryWriter.Write(@class.nullable_0 != null);
				binaryWriter.Write(@class.nullable_0.GetValueOrDefault());
				binaryWriter.Write(@class.string_0 ?? string.Empty);
				binaryWriter.Write(@class.int_0);
				binaryWriter.Write(@class.int_1);
				binaryWriter.Write(@class.string_1 ?? string.Empty);
				binaryWriter.Write(@class.bool_0);
				binaryWriter.Write(@class.bool_1);
				Class79.smethod_5(binaryWriter, (!bool_0 || !gclass.method_7()) ? null : File.ReadAllBytes(gclass.method_6()));
			}
		}
		if (File.Exists(string_2))
		{
			File.Delete(string_2);
		}
		File.Move(text, string_2);
		return list.Count;
	}

	// Token: 0x060032BA RID: 12986 RVA: 0x0014D50C File Offset: 0x0014B70C
	private static string smethod_2(string string_1, out int int_2, out int int_3)
	{
		int_2 = 0;
		int_3 = 0;
		string result;
		using (BinaryReader binaryReader = new BinaryReader(File.OpenRead(string_1), Encoding.UTF8))
		{
			int num = (binaryReader.ReadString() == "nekiosu-profile") ? binaryReader.ReadInt32() : int.MaxValue;
			if (num > 3)
			{
				throw new InvalidDataException("not a nekiosu profile file (or one of a newer nekiosu)");
			}
			string text = Class79.smethod_3(binaryReader.ReadString());
			bool flag = binaryReader.ReadBoolean();
			double double_ = binaryReader.ReadDouble();
			double double_2 = binaryReader.ReadDouble();
			List<KeyValuePair<GEnum149, double?>> list = new List<KeyValuePair<GEnum149, double?>>();
			List<KeyValuePair<GEnum149, double>> list2 = new List<KeyValuePair<GEnum149, double>>();
			if (num >= 2)
			{
				foreach (GEnum149 key in Class79.genum149_0)
				{
					bool flag2 = binaryReader.ReadBoolean();
					double value = binaryReader.ReadDouble();
					list.Add(new KeyValuePair<GEnum149, double?>(key, flag2 ? new double?(value) : null));
					list2.Add(new KeyValuePair<GEnum149, double>(key, binaryReader.ReadDouble()));
				}
			}
			Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
			int num2 = binaryReader.ReadInt32();
			for (int j = 0; j < num2; j++)
			{
				string key2 = binaryReader.ReadString();
				dictionary[key2] = binaryReader.ReadInt32();
			}
			byte[] array2 = Class79.smethod_6(binaryReader);
			int num3 = binaryReader.ReadInt32();
			List<KeyValuePair<GClass934, Class62.Class67>> list3 = new List<KeyValuePair<GClass934, Class62.Class67>>();
			for (int k = 0; k < num3; k++)
			{
				GClass934 gclass = GClass928.smethod_25(Class79.smethod_6(binaryReader));
				Class62.Class67 @class = new Class62.Class67();
				bool flag3 = binaryReader.ReadBoolean();
				double value2 = binaryReader.ReadDouble();
				@class.nullable_0 = (flag3 ? new double?(value2) : null);
				@class.string_0 = binaryReader.ReadString();
				@class.int_0 = binaryReader.ReadInt32();
				@class.int_1 = binaryReader.ReadInt32();
				string text2 = binaryReader.ReadString();
				@class.string_1 = ((text2.Length > 0) ? text2 : null);
				@class.bool_0 = binaryReader.ReadBoolean();
				@class.bool_1 = (num >= 3 && binaryReader.ReadBoolean());
				byte[] array3 = Class79.smethod_6(binaryReader);
				if (gclass != null)
				{
					gclass.string_1 = text;
					if (array3 != null && !gclass.method_7())
					{
						try
						{
							Directory.CreateDirectory(Path.GetDirectoryName(gclass.method_6()));
							File.WriteAllBytes(gclass.method_6(), array3);
							goto IL_247;
						}
						catch (Exception exception_)
						{
							GClass1479.smethod_3(exception_, "writing an imported replay", GEnum206.Runtime);
							goto IL_247;
						}
						goto IL_23C;
					}
					IL_247:
					list3.Add(new KeyValuePair<GClass934, Class62.Class67>(gclass, @class));
				}
				IL_23C:;
			}
			Class62.smethod_23(text);
			foreach (KeyValuePair<GClass934, Class62.Class67> keyValuePair in list3)
			{
				Class62.smethod_18(keyValuePair.Key, keyValuePair.Value);
			}
			if (flag)
			{
				Class62.smethod_53(text, double_, GEnum149.Osu);
			}
			Class62.smethod_20(text, double_2, GEnum149.Osu);
			foreach (KeyValuePair<GEnum149, double?> keyValuePair2 in list)
			{
				if (keyValuePair2.Value != null)
				{
					Class62.smethod_53(text, keyValuePair2.Value.Value, keyValuePair2.Key);
				}
			}
			foreach (KeyValuePair<GEnum149, double> keyValuePair3 in list2)
			{
				Class62.smethod_20(text, keyValuePair3.Value, keyValuePair3.Key);
			}
			if (dictionary.Count > 0)
			{
				Class62.smethod_22(text, dictionary);
			}
			Class62.Save();
			List<GClass934> list4 = list3.ConvertAll<GClass934>((KeyValuePair<GClass934, Class62.Class67> keyValuePair_0) => keyValuePair_0.Key);
			int_2 = ((list4.Count > 0) ? GClass928.smethod_26(list4) : 0);
			int_3 = list4.Count - int_2;
			if (array2 != null)
			{
				Class78.smethod_3(text, array2);
			}
			Class62.smethod_6();
			result = text;
		}
		return result;
	}

	// Token: 0x060032BB RID: 12987 RVA: 0x0014D96C File Offset: 0x0014BB6C
	private static string smethod_3(string string_1)
	{
		string_1 = (string_1 ?? string.Empty).Trim();
		if (string_1.Length == 0)
		{
			string_1 = "imported";
		}
		if (string_1.Length > 20)
		{
			string_1 = string_1.Substring(0, 20);
		}
		List<string> list = Class62.smethod_54();
		string candidate = string_1;
		int num = 2;
		Predicate<string> <>9__0;
		for (;;)
		{
			List<string> list2 = list;
			Predicate<string> match;
			if ((match = <>9__0) == null)
			{
				match = (<>9__0 = ((string string_0) => string.Equals(string_0, candidate, StringComparison.OrdinalIgnoreCase)));
			}
			if (!list2.Exists(match))
			{
				break;
			}
			string text = " (" + num.ToString() + ")";
			candidate = ((string_1.Length + text.Length > 20) ? string_1.Substring(0, 20 - text.Length) : string_1) + text;
			num++;
		}
		return candidate;
	}

	// Token: 0x060032BC RID: 12988 RVA: 0x0014DA44 File Offset: 0x0014BC44
	private static string smethod_4(string string_1)
	{
		foreach (char oldChar in Path.GetInvalidFileNameChars())
		{
			string_1 = string_1.Replace(oldChar, '_');
		}
		return string_1;
	}

	// Token: 0x060032BD RID: 12989 RVA: 0x0002604B File Offset: 0x0002424B
	private static void smethod_5(BinaryWriter binaryWriter_0, byte[] byte_0)
	{
		binaryWriter_0.Write((byte_0 != null) ? byte_0.Length : -1);
		if (byte_0 != null)
		{
			binaryWriter_0.Write(byte_0);
		}
	}

	// Token: 0x060032BE RID: 12990 RVA: 0x0014DA78 File Offset: 0x0014BC78
	private static byte[] smethod_6(BinaryReader binaryReader_0)
	{
		int num = binaryReader_0.ReadInt32();
		if (num < 0)
		{
			return null;
		}
		if (num > 67108864)
		{
			throw new InvalidDataException("an entry is too large");
		}
		return binaryReader_0.ReadBytes(num);
	}

	// Token: 0x0400257C RID: 9596
	private const string string_0 = "nekiosu-profile";

	// Token: 0x0400257D RID: 9597
	private const int int_0 = 3;

	// Token: 0x0400257E RID: 9598
	private static readonly GEnum149[] genum149_0 = new GEnum149[]
	{
		GEnum149.Taiko,
		GEnum149.CatchTheBeat,
		GEnum149.OsuMania
	};

	// Token: 0x0400257F RID: 9599
	private const int int_1 = 20;
}
