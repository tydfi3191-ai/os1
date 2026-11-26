using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

// Token: 0x0200068E RID: 1678
[Attribute2]
internal sealed class Class75
{
	// Token: 0x1700027E RID: 638
	// (get) Token: 0x06003280 RID: 12928 RVA: 0x00025E81 File Offset: 0x00024081
	internal bool IsEmpty
	{
		get
		{
			return this.list_0.Count == 0;
		}
	}

	// Token: 0x1700027F RID: 639
	// (get) Token: 0x06003281 RID: 12929 RVA: 0x00025E91 File Offset: 0x00024091
	// (set) Token: 0x06003282 RID: 12930 RVA: 0x00025E99 File Offset: 0x00024099
	internal string Problem { get; private set; }

	// Token: 0x06003283 RID: 12931 RVA: 0x0014BB54 File Offset: 0x00149D54
	internal Class75(string string_0)
	{
		foreach (string text in Class75.smethod_7(string_0 ?? string.Empty))
		{
			if (!this.method_1(text))
			{
				this.Problem = ((this.Problem == null) ? text : (this.Problem + " " + text));
			}
		}
	}

	// Token: 0x06003284 RID: 12932 RVA: 0x0014BBE8 File Offset: 0x00149DE8
	internal bool method_0(Class62.Class64 class64_0)
	{
		using (List<Func<Class62.Class64, bool>>.Enumerator enumerator = this.list_0.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (!enumerator.Current(class64_0))
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x06003285 RID: 12933 RVA: 0x0014BC44 File Offset: 0x00149E44
	private bool method_1(string string_0)
	{
		if (string_0.Length > 1 && (string_0[0] == '+' || string_0[0] == '-'))
		{
			HashSet<string> wanted = Class75.smethod_5(string_0.Substring(1));
			if (wanted != null && wanted.Count != 0)
			{
				bool has = string_0[0] == '+';
				this.list_0.Add(delegate(Class62.Class64 class64_0)
				{
					HashSet<string> hashSet = Class75.smethod_6(class64_0.gclass934_0, wanted);
					foreach (string item in wanted)
					{
						if (hashSet.Contains(item) != has)
						{
							return false;
						}
					}
					return true;
				});
				return true;
			}
			string name = string_0.ToLowerInvariant();
			this.list_0.Add((Class62.Class64 class64_0) => (Class75.smethod_1(class64_0) ?? string.Empty).ToLowerInvariant().Contains(name));
			return true;
		}
		else
		{
			Match match = Class75.regex_0.Match(string_0);
			if (!match.Success)
			{
				string text = string_0.ToLowerInvariant();
				this.list_0.Add((Class62.Class64 class64_0) => (Class75.smethod_1(class64_0) ?? string.Empty).ToLowerInvariant().Contains(text));
				return true;
			}
			string text3 = match.Groups[1].Value.ToLowerInvariant();
			string op = match.Groups[2].Value;
			string text2 = match.Groups[3].Value.Trim();
			if (!(text3 == "mods") && !(text3 == "mod"))
			{
				if (!(text3 == "set"))
				{
					if (!(text3 == "grade") && !(text3 == "rank"))
					{
						Func<Class62.Class64, double> field2;
						if (text3 != null)
						{
							switch (text3.Length)
							{
							case 2:
								if (text3 == "pp")
								{
									field2 = ((Class62.Class64 class64_0) => class64_0.double_0);
									goto IL_387;
								}
								goto IL_384;
							case 3:
							{
								char c = text3[1];
								if (c != 'c')
								{
									if (c != 'g')
									{
										goto IL_384;
									}
									if (!(text3 == "age"))
									{
										goto IL_384;
									}
								}
								else
								{
									if (!(text3 == "acc"))
									{
										goto IL_384;
									}
									goto IL_361;
								}
								break;
							}
							case 4:
							{
								char c = text3[0];
								if (c != 'd')
								{
									if (c != 'm')
									{
										goto IL_384;
									}
									if (!(text3 == "miss"))
									{
										goto IL_384;
									}
									goto IL_331;
								}
								else if (!(text3 == "days"))
								{
									goto IL_384;
								}
								break;
							}
							case 5:
							{
								char c = text3[0];
								if (c != 'c')
								{
									if (c != 's')
									{
										goto IL_384;
									}
									if (text3 == "score")
									{
										field2 = ((Class62.Class64 class64_0) => (double)class64_0.gclass934_0.GetScore());
										goto IL_387;
									}
									goto IL_384;
								}
								else
								{
									if (text3 == "combo")
									{
										field2 = ((Class62.Class64 class64_0) => (double)class64_0.gclass934_0.int_0);
										goto IL_387;
									}
									goto IL_384;
								}
								break;
							}
							case 6:
								if (text3 == "misses")
								{
									goto IL_331;
								}
								goto IL_384;
							case 7:
								goto IL_384;
							case 8:
								if (text3 == "accuracy")
								{
									goto IL_361;
								}
								goto IL_384;
							default:
								goto IL_384;
							}
							field2 = ((Class62.Class64 class64_0) => (DateTime.UtcNow - class64_0.gclass934_0.dateTime_0.ToUniversalTime()).TotalDays);
							goto IL_387;
							IL_331:
							field2 = ((Class62.Class64 class64_0) => (double)class64_0.gclass934_0.ushort_5);
							goto IL_387;
							IL_361:
							field2 = ((Class62.Class64 class64_0) => class64_0.double_1 * 100.0);
							goto IL_387;
						}
						IL_384:
						field2 = null;
						IL_387:
						Func<Class62.Class64, double> field = field2;
						double number;
						if (field != null && double.TryParse(text2.TrimEnd(new char[]
						{
							'%',
							'x',
							'X'
						}), NumberStyles.Float, CultureInfo.InvariantCulture, out number))
						{
							this.list_0.Add((Class62.Class64 class64_0) => Class75.smethod_2(field(class64_0), op, number));
							return true;
						}
						return false;
					}
					else
					{
						int wanted = Class75.smethod_3(text2.ToUpperInvariant());
						if (wanted < 0)
						{
							return false;
						}
						this.list_0.Add((Class62.Class64 class64_0) => Class75.smethod_2((double)Class75.smethod_4(class64_0.gclass934_0), op, (double)wanted));
						return true;
					}
				}
				else
				{
					string a = text2.ToLowerInvariant();
					bool? online2;
					if (!(a == "bancho") && !(a == "online"))
					{
						if (!(a == "offline") && !(a == "local"))
						{
							online2 = null;
						}
						else
						{
							online2 = new bool?(false);
						}
					}
					else
					{
						online2 = new bool?(true);
					}
					bool? online = online2;
					if (online != null && (!(op != "=") || !(op != "==") || !(op != "!=")))
					{
						bool equal = op != "!=";
						this.list_0.Add((Class62.Class64 class64_0) => Class75.smethod_0(class64_0.gclass934_0) == online.Value == equal);
						return true;
					}
					return false;
				}
			}
			else
			{
				HashSet<string> wanted = Class75.smethod_5(text2);
				if (wanted != null && (!(op != "=") || !(op != "==") || !(op != "!=")))
				{
					bool equal = op != "!=";
					this.list_0.Add((Class62.Class64 class64_0) => Class75.smethod_6(class64_0.gclass934_0, wanted).SetEquals(wanted) == equal);
					return true;
				}
				return false;
			}
		}
	}

	// Token: 0x06003286 RID: 12934 RVA: 0x00025EA2 File Offset: 0x000240A2
	internal static bool smethod_0(GClass934 gclass934_0)
	{
		return gclass934_0.long_0 > 0L;
	}

	// Token: 0x06003287 RID: 12935 RVA: 0x00025EB5 File Offset: 0x000240B5
	private static string smethod_1(Class62.Class64 class64_0)
	{
		GClass1051 gclass1051_ = class64_0.gclass1051_0;
		string result;
		if (gclass1051_ != null)
		{
			if ((result = gclass1051_.string_13) != null)
			{
				return result;
			}
		}
		result = class64_0.string_1;
		return result;
	}

	// Token: 0x06003288 RID: 12936 RVA: 0x0014C1E4 File Offset: 0x0014A3E4
	private static bool smethod_2(double double_0, string string_0, double double_1)
	{
		if (string_0 == "<")
		{
			return double_0 < double_1;
		}
		if (string_0 == ">")
		{
			return double_0 > double_1;
		}
		if (string_0 == "<=")
		{
			return double_0 <= double_1;
		}
		if (string_0 == ">=")
		{
			return double_0 >= double_1;
		}
		if (!(string_0 == "!="))
		{
			return Math.Abs(double_0 - double_1) <= 1E-09;
		}
		return Math.Abs(double_0 - double_1) > 1E-09;
	}

	// Token: 0x06003289 RID: 12937 RVA: 0x0014C278 File Offset: 0x0014A478
	private static int smethod_3(string string_0)
	{
		if (string_0 != null)
		{
			switch (string_0.Length)
			{
			case 1:
			{
				char c = string_0[0];
				switch (c)
				{
				case 'A':
					return 3;
				case 'B':
					return 2;
				case 'C':
					return 1;
				case 'D':
					return 0;
				default:
					if (c != 'S')
					{
						if (c != 'X')
						{
							return -1;
						}
						return 5;
					}
					break;
				}
				break;
			}
			case 2:
			{
				char c = string_0[0];
				if (c != 'S')
				{
					if (c != 'X')
					{
						return -1;
					}
					if (!(string_0 == "XH"))
					{
						return -1;
					}
					return 5;
				}
				else if (!(string_0 == "SH"))
				{
					if (!(string_0 == "SS"))
					{
						return -1;
					}
					return 5;
				}
				break;
			}
			case 3:
				if (string_0 == "SSH")
				{
					return 5;
				}
				return -1;
			default:
				return -1;
			}
			return 4;
		}
		return -1;
	}

	// Token: 0x0600328A RID: 12938 RVA: 0x0014C334 File Offset: 0x0014A534
	private static int smethod_4(GClass934 gclass934_0)
	{
		return Class75.smethod_3(gclass934_0.CalculateGrade().ToString());
	}

	// Token: 0x0600328B RID: 12939 RVA: 0x0014C35C File Offset: 0x0014A55C
	private static HashSet<string> smethod_5(string string_0)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		string text = string_0.ToUpperInvariant().Replace(",", string.Empty).Replace("+", string.Empty);
		if (!(text == "NM") && !(text == "NOMOD") && text.Length != 0)
		{
			int i = 0;
			IL_127:
			while (i < text.Length)
			{
				string text2 = null;
				string[] array = new string[]
				{
					"SV2",
					"DA",
					"NL",
					"AL",
					"SG",
					"PR"
				};
				int j = 0;
				while (j < array.Length)
				{
					string text3 = array[j];
					if (string.CompareOrdinal(text, i, text3, 0, text3.Length) != 0)
					{
						j++;
					}
					else
					{
						text2 = text3;
						IL_CE:
						if (text2 == null && i + 2 <= text.Length)
						{
							string pair = text.Substring(i, 2);
							if (Array.Exists<KeyValuePair<string, GEnum148>>(Class75.keyValuePair_0, (KeyValuePair<string, GEnum148> keyValuePair_0) => keyValuePair_0.Key == pair))
							{
								text2 = pair;
							}
						}
						if (text2 != null)
						{
							hashSet.Add(text2);
							i += text2.Length;
							goto IL_127;
						}
						return null;
					}
				}
				goto IL_CE;
			}
			return hashSet;
		}
		return hashSet;
	}

	// Token: 0x0600328C RID: 12940 RVA: 0x0014C4A4 File Offset: 0x0014A6A4
	private static HashSet<string> smethod_6(GClass934 gclass934_0, HashSet<string> hashSet_0)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		GEnum148 genum = gclass934_0.gclass615_0;
		foreach (KeyValuePair<string, GEnum148> keyValuePair in Class75.keyValuePair_0)
		{
			if ((genum & keyValuePair.Value) != GEnum148.None)
			{
				hashSet.Add(keyValuePair.Key);
			}
		}
		if (hashSet.Contains("NC") && !hashSet_0.Contains("NC"))
		{
			hashSet.Remove("NC");
			hashSet.Add("DT");
		}
		else if (hashSet.Contains("NC"))
		{
			hashSet.Remove("DT");
		}
		if (hashSet.Contains("PF") && !hashSet_0.Contains("PF"))
		{
			hashSet.Remove("PF");
			hashSet.Add("SD");
		}
		else if (hashSet.Contains("PF"))
		{
			hashSet.Remove("SD");
		}
		if (gclass934_0.gclass1118_0 != null)
		{
			hashSet.Add("DA");
		}
		if (gclass934_0.bool_6)
		{
			hashSet.Add("NL");
		}
		if (gclass934_0.bool_8)
		{
			hashSet.Add("PR");
		}
		if (gclass934_0.gclass1116_0 != null)
		{
			foreach (string text in gclass934_0.gclass1116_0.method_0())
			{
				hashSet.Add(text.ToUpperInvariant());
			}
		}
		return hashSet;
	}

	// Token: 0x0600328D RID: 12941 RVA: 0x0014C630 File Offset: 0x0014A830
	private static List<string> smethod_7(string string_0)
	{
		List<string> list = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		foreach (char c in string_0)
		{
			if (c == '"')
			{
				flag = !flag;
			}
			else if (c == ' ' && !flag)
			{
				if (stringBuilder.Length > 0)
				{
					list.Add(stringBuilder.ToString());
					stringBuilder.Clear();
				}
			}
			else
			{
				stringBuilder.Append(c);
			}
		}
		if (stringBuilder.Length > 0)
		{
			list.Add(stringBuilder.ToString());
		}
		return list;
	}

	// Token: 0x0400255C RID: 9564
	private static readonly Regex regex_0 = new Regex("^(\\w+)([<>=]=?|!=)(.*)$", RegexOptions.Compiled);

	// Token: 0x0400255D RID: 9565
	private static readonly KeyValuePair<string, GEnum148>[] keyValuePair_0 = new KeyValuePair<string, GEnum148>[]
	{
		new KeyValuePair<string, GEnum148>("NF", GEnum148.NoFail),
		new KeyValuePair<string, GEnum148>("EZ", GEnum148.Easy),
		new KeyValuePair<string, GEnum148>("TD", GEnum148.TouchDevice),
		new KeyValuePair<string, GEnum148>("HD", GEnum148.Hidden),
		new KeyValuePair<string, GEnum148>("HR", GEnum148.HardRock),
		new KeyValuePair<string, GEnum148>("SD", GEnum148.SuddenDeath),
		new KeyValuePair<string, GEnum148>("DT", GEnum148.DoubleTime),
		new KeyValuePair<string, GEnum148>("RX", GEnum148.Relax),
		new KeyValuePair<string, GEnum148>("HT", GEnum148.HalfTime),
		new KeyValuePair<string, GEnum148>("NC", GEnum148.Nightcore),
		new KeyValuePair<string, GEnum148>("FL", GEnum148.Flashlight),
		new KeyValuePair<string, GEnum148>("SO", GEnum148.SpunOut),
		new KeyValuePair<string, GEnum148>("AP", GEnum148.Relax2),
		new KeyValuePair<string, GEnum148>("PF", GEnum148.Perfect),
		new KeyValuePair<string, GEnum148>("RD", GEnum148.Random),
		new KeyValuePair<string, GEnum148>("MR", GEnum148.Mirror),
		new KeyValuePair<string, GEnum148>("SV2", GEnum148.ScoreV2)
	};

	// Token: 0x0400255E RID: 9566
	private readonly List<Func<Class62.Class64, bool>> list_0 = new List<Func<Class62.Class64, bool>>();
}
