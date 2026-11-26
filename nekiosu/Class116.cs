using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200083C RID: 2108
internal static class Class116
{
	// Token: 0x170002CD RID: 717
	// (get) Token: 0x06003D31 RID: 15665 RVA: 0x0002BDE6 File Offset: 0x00029FE6
	private static string FilePath
	{
		get
		{
			return GClass515.smethod_1("nekiosu.checkpoints");
		}
	}

	// Token: 0x06003D32 RID: 15666 RVA: 0x00194CCC File Offset: 0x00192ECC
	internal static List<int> Get(string string_1)
	{
		Class116.smethod_33();
		List<int> collection;
		if (string_1 != null && Class116.dictionary_0.TryGetValue(string_1, out collection))
		{
			return new List<int>(collection);
		}
		return new List<int>();
	}

	// Token: 0x06003D33 RID: 15667 RVA: 0x00194CFC File Offset: 0x00192EFC
	internal static List<Struct14> smethod_0(string string_1)
	{
		Class116.smethod_33();
		List<Struct14> collection;
		if (string_1 != null && Class116.dictionary_1.TryGetValue(string_1, out collection))
		{
			return new List<Struct14>(collection);
		}
		return new List<Struct14>();
	}

	// Token: 0x06003D34 RID: 15668 RVA: 0x00194D2C File Offset: 0x00192F2C
	internal static string smethod_1(string string_1, int int_2)
	{
		string text = Class116.smethod_9(string_1, Class116.smethod_7(int_2));
		if (text != null)
		{
			return text;
		}
		int num = Class116.Get(string_1).IndexOf(int_2);
		return "Checkpoint " + ((num >= 0) ? (num + 1) : 0).ToString();
	}

	// Token: 0x06003D35 RID: 15669 RVA: 0x00194D74 File Offset: 0x00192F74
	internal static string smethod_2(string string_1, Struct14 struct14_0)
	{
		string text = Class116.smethod_9(string_1, Class116.smethod_8(struct14_0));
		if (text != null)
		{
			return text;
		}
		int num = Class116.smethod_0(string_1).IndexOf(struct14_0);
		return "Segment " + ((num >= 0) ? (num + 1) : 0).ToString();
	}

	// Token: 0x06003D36 RID: 15670 RVA: 0x0002BDF2 File Offset: 0x00029FF2
	internal static string smethod_3(string string_1, int int_2)
	{
		return Class116.smethod_9(string_1, Class116.smethod_7(int_2));
	}

	// Token: 0x06003D37 RID: 15671 RVA: 0x0002BE00 File Offset: 0x0002A000
	internal static string smethod_4(string string_1, Struct14 struct14_0)
	{
		return Class116.smethod_9(string_1, Class116.smethod_8(struct14_0));
	}

	// Token: 0x06003D38 RID: 15672 RVA: 0x0002BE0E File Offset: 0x0002A00E
	internal static void smethod_5(string string_1, int int_2, string string_2)
	{
		Class116.smethod_10(string_1, Class116.smethod_7(int_2), string_2);
	}

	// Token: 0x06003D39 RID: 15673 RVA: 0x0002BE1D File Offset: 0x0002A01D
	internal static void smethod_6(string string_1, Struct14 struct14_0, string string_2)
	{
		Class116.smethod_10(string_1, Class116.smethod_8(struct14_0), string_2);
	}

	// Token: 0x06003D3A RID: 15674 RVA: 0x0002BE2C File Offset: 0x0002A02C
	private static string smethod_7(int int_2)
	{
		return "c" + int_2.ToString(CultureInfo.InvariantCulture);
	}

	// Token: 0x06003D3B RID: 15675 RVA: 0x00194DBC File Offset: 0x00192FBC
	private static string smethod_8(Struct14 struct14_0)
	{
		return "s" + struct14_0.int_0.ToString(CultureInfo.InvariantCulture) + "-" + struct14_0.int_1.ToString(CultureInfo.InvariantCulture);
	}

	// Token: 0x06003D3C RID: 15676 RVA: 0x00194E00 File Offset: 0x00193000
	private static string smethod_9(string string_1, string string_2)
	{
		Class116.smethod_33();
		Dictionary<string, string> dictionary;
		string result;
		if (string_1 != null && Class116.dictionary_3.TryGetValue(string_1, out dictionary) && dictionary.TryGetValue(string_2, out result))
		{
			return result;
		}
		return null;
	}

	// Token: 0x06003D3D RID: 15677 RVA: 0x00194E34 File Offset: 0x00193034
	private static void smethod_10(string string_1, string string_2, string string_3)
	{
		if (string_1 == null)
		{
			return;
		}
		Class116.smethod_33();
		string_3 = ((string_3 != null) ? string_3.Trim() : null);
		if (string.IsNullOrEmpty(string_3))
		{
			if (!Class116.smethod_11(string_1, string_2))
			{
				return;
			}
		}
		else
		{
			Dictionary<string, string> dictionary;
			if (!Class116.dictionary_3.TryGetValue(string_1, out dictionary))
			{
				dictionary = (Class116.dictionary_3[string_1] = new Dictionary<string, string>(StringComparer.Ordinal));
			}
			dictionary[string_2] = string_3;
		}
		Class116.Save();
	}

	// Token: 0x06003D3E RID: 15678 RVA: 0x00194EA0 File Offset: 0x001930A0
	private static bool smethod_11(string string_1, string string_2)
	{
		Dictionary<string, string> dictionary;
		if (Class116.dictionary_3.TryGetValue(string_1, out dictionary) && dictionary.Remove(string_2))
		{
			if (dictionary.Count == 0)
			{
				Class116.dictionary_3.Remove(string_1);
			}
			return true;
		}
		return false;
	}

	// Token: 0x06003D3F RID: 15679 RVA: 0x00194EDC File Offset: 0x001930DC
	internal static Struct15? smethod_12(string string_1)
	{
		Class116.smethod_33();
		Struct15 value;
		if (string_1 != null && Class116.dictionary_2.TryGetValue(string_1, out value))
		{
			return new Struct15?(value);
		}
		return null;
	}

	// Token: 0x06003D40 RID: 15680 RVA: 0x0002BE44 File Offset: 0x0002A044
	internal static void smethod_13(string string_1, Struct15? nullable_0)
	{
		if (string_1 == null)
		{
			return;
		}
		Class116.smethod_33();
		if (nullable_0 != null)
		{
			Class116.dictionary_2[string_1] = nullable_0.Value;
		}
		else if (!Class116.dictionary_2.Remove(string_1))
		{
			return;
		}
		Class116.Save();
	}

	// Token: 0x06003D41 RID: 15681 RVA: 0x0002BE7F File Offset: 0x0002A07F
	internal static bool smethod_14(string string_1, int int_2)
	{
		if (string_1 == null)
		{
			return false;
		}
		Class116.smethod_33();
		if (!Class116.smethod_22(string_1, int_2))
		{
			return false;
		}
		Class116.Save();
		return true;
	}

	// Token: 0x06003D42 RID: 15682 RVA: 0x0002BE9C File Offset: 0x0002A09C
	internal static bool smethod_15(string string_1, Struct14 struct14_0)
	{
		if (string_1 == null || struct14_0.int_1 - struct14_0.int_0 < 1000)
		{
			return false;
		}
		Class116.smethod_33();
		if (!Class116.smethod_23(string_1, struct14_0))
		{
			return false;
		}
		Class116.Save();
		return true;
	}

	// Token: 0x06003D43 RID: 15683 RVA: 0x00194F10 File Offset: 0x00193110
	internal static void smethod_16(string string_1, Struct14 struct14_0)
	{
		Class116.smethod_33();
		List<Struct14> list;
		if (string_1 != null && Class116.dictionary_1.TryGetValue(string_1, out list) && list.Remove(struct14_0))
		{
			if (list.Count == 0)
			{
				Class116.dictionary_1.Remove(string_1);
			}
			Struct15 @struct;
			if (Class116.dictionary_2.TryGetValue(string_1, out @struct) && @struct.method_1(struct14_0))
			{
				Class116.dictionary_2.Remove(string_1);
			}
			Class116.smethod_11(string_1, Class116.smethod_8(struct14_0));
			Class116.Save();
		}
	}

	// Token: 0x06003D44 RID: 15684 RVA: 0x00194F88 File Offset: 0x00193188
	internal static int? smethod_17(string string_1, int int_2)
	{
		Class116.smethod_33();
		List<int> list;
		if (string_1 != null && Class116.dictionary_0.TryGetValue(string_1, out list) && list.Count != 0)
		{
			int num = (from int_0 in list
			orderby Math.Abs(int_0 - int_2)
			select int_0).First<int>();
			list.Remove(num);
			if (list.Count == 0)
			{
				Class116.dictionary_0.Remove(string_1);
			}
			Struct15 @struct;
			if (Class116.dictionary_2.TryGetValue(string_1, out @struct) && @struct.method_0(num))
			{
				Class116.dictionary_2.Remove(string_1);
			}
			Class116.smethod_11(string_1, Class116.smethod_7(num));
			Class116.Save();
			return new int?(num);
		}
		return null;
	}

	// Token: 0x06003D45 RID: 15685 RVA: 0x0002BECD File Offset: 0x0002A0CD
	internal static void smethod_18(string string_1)
	{
		Class116.smethod_33();
		if (string_1 != null && (Class116.dictionary_0.Remove(string_1) | Class116.dictionary_1.Remove(string_1) | Class116.dictionary_2.Remove(string_1) | Class116.dictionary_3.Remove(string_1)))
		{
			Class116.Save();
		}
	}

	// Token: 0x06003D46 RID: 15686 RVA: 0x00195040 File Offset: 0x00193240
	internal static string smethod_19(string string_1, string string_2, int int_2)
	{
		List<int> list = Class116.Get(string_1);
		List<Struct14> list2 = Class116.smethod_0(string_1);
		if (list.Count == 0 && list2.Count == 0)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("```json\n{\n");
		stringBuilder.Append("  \"beatmap\": ").Append(Class116.smethod_20(string_2 ?? string.Empty)).Append(",\n");
		if (int_2 > 0)
		{
			stringBuilder.Append("  \"beatmap_id\": ").Append(int_2.ToString(CultureInfo.InvariantCulture)).Append(",\n");
		}
		stringBuilder.Append("  \"md5\": ").Append(Class116.smethod_20(string_1)).Append(",\n");
		stringBuilder.Append("  \"checkpoints\": [");
		for (int i = 0; i < list.Count; i++)
		{
			stringBuilder.Append((i == 0) ? "\n" : ",\n").Append("    { \"time\": ").Append(list[i].ToString(CultureInfo.InvariantCulture)).Append(Class116.smethod_21(Class116.smethod_9(string_1, Class116.smethod_7(list[i])))).Append(" }");
		}
		stringBuilder.Append((list.Count > 0) ? "\n  ],\n" : "],\n");
		stringBuilder.Append("  \"segments\": [");
		for (int j = 0; j < list2.Count; j++)
		{
			stringBuilder.Append((j == 0) ? "\n" : ",\n").Append("    { \"start\": ").Append(list2[j].int_0.ToString(CultureInfo.InvariantCulture)).Append(", \"end\": ").Append(list2[j].int_1.ToString(CultureInfo.InvariantCulture)).Append(Class116.smethod_21(Class116.smethod_9(string_1, Class116.smethod_8(list2[j])))).Append(" }");
		}
		stringBuilder.Append((list2.Count > 0) ? "\n  ]" : "]");
		Struct15? @struct = Class116.smethod_12(string_1);
		if (@struct != null)
		{
			StringBuilder stringBuilder2 = stringBuilder.Append(",\n  \"autostart\": ");
			Struct15 value = @struct.Value;
			string value2;
			if (value.nullable_0 == null)
			{
				value2 = "{ \"time\": " + @struct.Value.int_0.ToString(CultureInfo.InvariantCulture) + " }";
			}
			else
			{
				string[] array = new string[5];
				array[0] = "{ \"start\": ";
				int num = 1;
				value = @struct.Value;
				array[num] = value.nullable_0.Value.int_0.ToString(CultureInfo.InvariantCulture);
				array[2] = ", \"end\": ";
				int num2 = 3;
				value = @struct.Value;
				array[num2] = value.nullable_0.Value.int_1.ToString(CultureInfo.InvariantCulture);
				array[4] = " }";
				value2 = string.Concat(array);
			}
			stringBuilder2.Append(value2);
		}
		stringBuilder.Append("\n}\n```");
		return stringBuilder.ToString();
	}

	// Token: 0x06003D47 RID: 15687 RVA: 0x0019535C File Offset: 0x0019355C
	private static string smethod_20(string string_1)
	{
		StringBuilder stringBuilder = new StringBuilder("\"");
		int i = 0;
		while (i < string_1.Length)
		{
			char c = string_1[i];
			if (c == '"')
			{
				goto IL_5B;
			}
			if (c == '\\')
			{
				goto IL_5B;
			}
			if (c < ' ')
			{
				StringBuilder stringBuilder2 = stringBuilder.Append("\\u");
				int num = (int)c;
				stringBuilder2.Append(num.ToString("x4", CultureInfo.InvariantCulture));
			}
			else
			{
				stringBuilder.Append(c);
			}
			IL_6A:
			i++;
			continue;
			IL_5B:
			stringBuilder.Append('\\').Append(c);
			goto IL_6A;
		}
		return stringBuilder.Append('"').ToString();
	}

	// Token: 0x06003D48 RID: 15688 RVA: 0x0002BF0D File Offset: 0x0002A10D
	private static string smethod_21(string string_1)
	{
		if (!string.IsNullOrEmpty(string_1))
		{
			return ", \"name\": " + Class116.smethod_20(string_1);
		}
		return string.Empty;
	}

	// Token: 0x06003D49 RID: 15689 RVA: 0x001953F0 File Offset: 0x001935F0
	internal static int? Import(string string_1, string string_2, out string string_3)
	{
		string_3 = null;
		string_2 = (string_2 ?? string.Empty);
		int num = string_2.IndexOf('{');
		int num2 = string_2.LastIndexOf('}');
		GClass499 gclass = null;
		if (num >= 0 && num2 > num)
		{
			try
			{
				gclass = GClass499.Parse(string_2.Substring(num, num2 - num + 1));
			}
			catch (Exception)
			{
			}
		}
		int? num3;
		if (gclass == null || gclass["md5"] == null)
		{
			string_3 = "The clipboard has no checkpoints";
			num3 = null;
			return num3;
		}
		if (!string.Equals((string)gclass["md5"], string_1, StringComparison.OrdinalIgnoreCase))
		{
			string_3 = "These checkpoints are for another beatmap (or another version of it)";
			num3 = null;
			return num3;
		}
		List<int> list = new List<int>();
		List<Struct14> list2 = new List<Struct14>();
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
		Struct15? @struct = null;
		try
		{
			foreach (GClass495 gclass2 in ((gclass["checkpoints"] as GClass497) ?? new GClass497()))
			{
				int num4 = (int)gclass2["time"];
				list.Add(num4);
				if (!string.IsNullOrEmpty((string)gclass2["name"]))
				{
					dictionary[Class116.smethod_7(num4)] = (string)gclass2["name"];
				}
			}
			foreach (GClass495 gclass3 in ((gclass["segments"] as GClass497) ?? new GClass497()))
			{
				Struct14 struct2 = new Struct14((int)gclass3["start"], (int)gclass3["end"]);
				list2.Add(struct2);
				if (!string.IsNullOrEmpty((string)gclass3["name"]))
				{
					dictionary[Class116.smethod_8(struct2)] = (string)gclass3["name"];
				}
			}
			GClass499 gclass4 = gclass["autostart"] as GClass499;
			if (gclass4 != null)
			{
				@struct = new Struct15?((gclass4["time"] != null) ? new Struct15((int)gclass4["time"]) : new Struct15(new Struct14((int)gclass4["start"], (int)gclass4["end"])));
			}
			goto IL_26F;
		}
		catch (Exception)
		{
			string_3 = "The checkpoints could not be read";
			num3 = null;
			num3 = num3;
		}
		return num3;
		IL_26F:
		Class116.smethod_33();
		int num5 = 0;
		foreach (int int_ in list)
		{
			if (Class116.smethod_22(string_1, int_))
			{
				num5++;
			}
		}
		foreach (Struct14 struct3 in list2)
		{
			if (struct3.int_1 - struct3.int_0 >= 1000 && Class116.smethod_23(string_1, struct3))
			{
				num5++;
			}
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		List<int> list3;
		if (Class116.dictionary_0.TryGetValue(string_1, out list3))
		{
			HashSet<string> hashSet2 = hashSet;
			IEnumerable<int> source = list3;
			Func<int, string> selector;
			if ((selector = Class116.<>O.<0>__CheckpointKey) == null)
			{
				selector = (Class116.<>O.<0>__CheckpointKey = new Func<int, string>(Class116.smethod_7));
			}
			hashSet2.UnionWith(source.Select(selector));
		}
		List<Struct14> list4;
		if (Class116.dictionary_1.TryGetValue(string_1, out list4))
		{
			HashSet<string> hashSet3 = hashSet;
			IEnumerable<Struct14> source2 = list4;
			Func<Struct14, string> selector2;
			if ((selector2 = Class116.<>O.<1>__SegmentKey) == null)
			{
				selector2 = (Class116.<>O.<1>__SegmentKey = new Func<Struct14, string>(Class116.smethod_8));
			}
			hashSet3.UnionWith(source2.Select(selector2));
		}
		if (@struct != null)
		{
			HashSet<string> hashSet4 = hashSet;
			Struct15 value = @struct.Value;
			string item;
			if (value.nullable_0 == null)
			{
				item = Class116.smethod_7(@struct.Value.int_0);
			}
			else
			{
				value = @struct.Value;
				item = Class116.smethod_8(value.nullable_0.Value);
			}
			if (!hashSet4.Contains(item))
			{
				@struct = null;
			}
		}
		if (dictionary != null && dictionary.Count > 0)
		{
			Dictionary<string, string> dictionary2;
			if (!Class116.dictionary_3.TryGetValue(string_1, out dictionary2))
			{
				dictionary2 = (Class116.dictionary_3[string_1] = new Dictionary<string, string>(StringComparer.Ordinal));
			}
			foreach (KeyValuePair<string, string> keyValuePair in dictionary)
			{
				if (!dictionary2.ContainsKey(keyValuePair.Key) && hashSet.Contains(keyValuePair.Key))
				{
					dictionary2[keyValuePair.Key] = keyValuePair.Value;
					num5++;
				}
			}
		}
		if (@struct != null && !Class116.dictionary_2.ContainsKey(string_1))
		{
			Class116.dictionary_2[string_1] = @struct.Value;
			Class116.Save();
		}
		if (num5 > 0)
		{
			Class116.Save();
		}
		return new int?(num5);
	}

	// Token: 0x06003D4A RID: 15690 RVA: 0x00195980 File Offset: 0x00193B80
	private static bool smethod_22(string string_1, int int_2)
	{
		List<int> list;
		if (!Class116.dictionary_0.TryGetValue(string_1, out list))
		{
			list = (Class116.dictionary_0[string_1] = new List<int>());
		}
		if (list.Any((int int_0) => Math.Abs(int_0 - int_2) < 50))
		{
			return false;
		}
		list.Add(int_2);
		list.Sort();
		return true;
	}

	// Token: 0x06003D4B RID: 15691 RVA: 0x001959E4 File Offset: 0x00193BE4
	private static bool smethod_23(string string_1, Struct14 struct14_0)
	{
		List<Struct14> list;
		if (!Class116.dictionary_1.TryGetValue(string_1, out list))
		{
			list = (Class116.dictionary_1[string_1] = new List<Struct14>());
		}
		if (list.Any((Struct14 struct14_0) => Math.Abs(struct14_0.int_0 - struct14_.int_0) < 50 && Math.Abs(struct14_0.int_1 - struct14_.int_1) < 50))
		{
			return false;
		}
		list.Add(struct14_);
		Class116.smethod_24(list);
		return true;
	}

	// Token: 0x06003D4C RID: 15692 RVA: 0x0002BF2D File Offset: 0x0002A12D
	private static void smethod_24(List<Struct14> list_0)
	{
		list_0.Sort(delegate(Struct14 struct14_0, Struct14 struct14_1)
		{
			if (struct14_0.int_0 == struct14_1.int_0)
			{
				return struct14_0.int_1.CompareTo(struct14_1.int_1);
			}
			return struct14_0.int_0.CompareTo(struct14_1.int_0);
		});
	}

	// Token: 0x06003D4D RID: 15693 RVA: 0x00195A48 File Offset: 0x00193C48
	private static string smethod_25(IEnumerable<int> ienumerable_0)
	{
		string text = string.Join(",", from int_0 in ienumerable_0
		select int_0.ToString(CultureInfo.InvariantCulture));
		if (text.Length <= 0)
		{
			return "-";
		}
		return text;
	}

	// Token: 0x06003D4E RID: 15694 RVA: 0x00195A98 File Offset: 0x00193C98
	private static string smethod_26(IEnumerable<Struct14> ienumerable_0)
	{
		string text = string.Join(",", from struct14_0 in ienumerable_0
		select struct14_0.int_0.ToString(CultureInfo.InvariantCulture) + "-" + struct14_0.int_1.ToString(CultureInfo.InvariantCulture));
		if (text.Length <= 0)
		{
			return "-";
		}
		return text;
	}

	// Token: 0x06003D4F RID: 15695 RVA: 0x00195AE8 File Offset: 0x00193CE8
	private static string smethod_27(string string_1)
	{
		Dictionary<string, string> dictionary;
		if (Class116.dictionary_3.TryGetValue(string_1, out dictionary) && dictionary.Count != 0)
		{
			return string.Join(",", from keyValuePair_0 in dictionary
			select keyValuePair_0.Key + "=" + Uri.EscapeDataString(keyValuePair_0.Value));
		}
		return "-";
	}

	// Token: 0x06003D50 RID: 15696 RVA: 0x00195B44 File Offset: 0x00193D44
	private static Dictionary<string, string> smethod_28(string string_1)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
		if (string_1 == "-")
		{
			return dictionary;
		}
		foreach (string text in string_1.Split(new char[]
		{
			','
		}, StringSplitOptions.RemoveEmptyEntries))
		{
			int num = text.IndexOf('=');
			if (num > 1)
			{
				try
				{
					dictionary[text.Substring(0, num)] = Uri.UnescapeDataString(text.Substring(num + 1));
				}
				catch (Exception)
				{
				}
			}
		}
		return dictionary;
	}

	// Token: 0x06003D51 RID: 15697 RVA: 0x00195BD4 File Offset: 0x00193DD4
	private static string smethod_29(Struct15? nullable_0)
	{
		if (nullable_0 == null)
		{
			return "-";
		}
		Struct15 value = nullable_0.Value;
		if (value.nullable_0 == null)
		{
			return "c" + nullable_0.Value.int_0.ToString(CultureInfo.InvariantCulture);
		}
		string str = "s";
		Struct14[] array = new Struct14[1];
		int num = 0;
		value = nullable_0.Value;
		array[num] = value.nullable_0.Value;
		return str + Class116.smethod_26(array);
	}

	// Token: 0x06003D52 RID: 15698 RVA: 0x00195C5C File Offset: 0x00193E5C
	private static Struct15? smethod_30(string string_1)
	{
		if (string_1.Length < 2)
		{
			return null;
		}
		int num;
		if (string_1[0] == 'c' && int.TryParse(string_1.Substring(1), NumberStyles.Integer, CultureInfo.InvariantCulture, out num))
		{
			return new Struct15?(new Struct15(num));
		}
		List<Struct14> list = (string_1[0] == 's') ? Class116.smethod_32(string_1.Substring(1)) : null;
		if (list != null)
		{
			if (list.Count == 1)
			{
				return new Struct15?(new Struct15(list[0]));
			}
		}
		return null;
	}

	// Token: 0x06003D53 RID: 15699 RVA: 0x00195CF0 File Offset: 0x00193EF0
	private static List<int> smethod_31(string string_1)
	{
		List<int> list = new List<int>();
		if (string_1 == "-")
		{
			return list;
		}
		string[] array = string_1.Split(new char[]
		{
			','
		}, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			int item;
			if (!int.TryParse(array[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out item))
			{
				return null;
			}
			list.Add(item);
		}
		list.Sort();
		return list;
	}

	// Token: 0x06003D54 RID: 15700 RVA: 0x00195D58 File Offset: 0x00193F58
	private static List<Struct14> smethod_32(string string_1)
	{
		List<Struct14> list = new List<Struct14>();
		if (string_1 == "-")
		{
			return list;
		}
		foreach (string text in string_1.Split(new char[]
		{
			','
		}, StringSplitOptions.RemoveEmptyEntries))
		{
			int num = (text.Length > 1) ? text.IndexOf('-', 1) : -1;
			int int_;
			int int_2;
			if (num <= 0 || !int.TryParse(text.Substring(0, num), NumberStyles.Integer, CultureInfo.InvariantCulture, out int_) || !int.TryParse(text.Substring(num + 1), NumberStyles.Integer, CultureInfo.InvariantCulture, out int_2))
			{
				return null;
			}
			list.Add(new Struct14(int_, int_2));
		}
		Class116.smethod_24(list);
		return list;
	}

	// Token: 0x06003D55 RID: 15701 RVA: 0x00195E04 File Offset: 0x00194004
	private static void smethod_33()
	{
		if (Class116.dictionary_0 != null)
		{
			return;
		}
		Class116.dictionary_0 = new Dictionary<string, List<int>>(StringComparer.OrdinalIgnoreCase);
		Class116.dictionary_1 = new Dictionary<string, List<Struct14>>(StringComparer.OrdinalIgnoreCase);
		Class116.dictionary_2 = new Dictionary<string, Struct15>(StringComparer.OrdinalIgnoreCase);
		Class116.dictionary_3 = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
		try
		{
			if (File.Exists(Class116.FilePath))
			{
				string[] array = File.ReadAllLines(Class116.FilePath);
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split(new char[]
					{
						' '
					}, StringSplitOptions.RemoveEmptyEntries);
					if (array2.Length >= 2)
					{
						List<int> list = Class116.smethod_31(array2[1]);
						if (list != null && list.Count > 0)
						{
							Class116.dictionary_0[array2[0]] = list;
						}
						List<Struct14> list2 = (array2.Length > 2) ? Class116.smethod_32(array2[2]) : null;
						if (list2 != null && list2.Count > 0)
						{
							Class116.dictionary_1[array2[0]] = list2;
						}
						Struct15? @struct = (array2.Length > 3) ? Class116.smethod_30(array2[3]) : null;
						if (@struct != null)
						{
							Class116.dictionary_2[array2[0]] = @struct.Value;
						}
						Dictionary<string, string> dictionary = (array2.Length > 4) ? Class116.smethod_28(array2[4]) : null;
						if (dictionary != null && dictionary.Count > 0)
						{
							Class116.dictionary_3[array2[0]] = dictionary;
						}
					}
				}
			}
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "reading the practice checkpoints", GEnum206.Runtime);
		}
	}

	// Token: 0x06003D56 RID: 15702 RVA: 0x00195F8C File Offset: 0x0019418C
	private static void Save()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text in Class116.dictionary_0.Keys.Union(Class116.dictionary_1.Keys, StringComparer.OrdinalIgnoreCase))
			{
				List<int> list2;
				List<int> list = Class116.dictionary_0.TryGetValue(text, out list2) ? list2 : new List<int>();
				List<Struct14> list4;
				List<Struct14> list3 = Class116.dictionary_1.TryGetValue(text, out list4) ? list4 : new List<Struct14>();
				if (list.Count > 0 || list3.Count > 0)
				{
					stringBuilder.Append(text).Append(' ').Append(Class116.smethod_25(list)).Append(' ').Append(Class116.smethod_26(list3)).Append(' ').Append(Class116.smethod_29(Class116.smethod_12(text))).Append(' ').Append(Class116.smethod_27(text)).Append('\n');
				}
			}
			File.WriteAllText(Class116.FilePath, stringBuilder.ToString(), new UTF8Encoding(false));
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "saving the practice checkpoints", GEnum206.Runtime);
		}
	}

	// Token: 0x04002D16 RID: 11542
	private const string string_0 = "nekiosu.checkpoints";

	// Token: 0x04002D17 RID: 11543
	private const int int_0 = 50;

	// Token: 0x04002D18 RID: 11544
	internal const int int_1 = 1000;

	// Token: 0x04002D19 RID: 11545
	private static Dictionary<string, List<int>> dictionary_0;

	// Token: 0x04002D1A RID: 11546
	private static Dictionary<string, List<Struct14>> dictionary_1;

	// Token: 0x04002D1B RID: 11547
	private static Dictionary<string, Struct15> dictionary_2;

	// Token: 0x04002D1C RID: 11548
	private static Dictionary<string, Dictionary<string, string>> dictionary_3;

	// Token: 0x0200083D RID: 2109
	[CompilerGenerated]
	private static class <>O
	{
		// Token: 0x04002D1D RID: 11549
		public static Func<int, string> <0>__CheckpointKey;

		// Token: 0x04002D1E RID: 11550
		public static Func<Struct14, string> <1>__SegmentKey;
	}
}
