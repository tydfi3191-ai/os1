using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

// Token: 0x02000143 RID: 323
[GAttribute18(1)]
[GAttribute17(0)]
public static class GClass148
{
	// Token: 0x06000B23 RID: 2851 RVA: 0x0005B788 File Offset: 0x00059988
	static GClass148()
	{
		IList<char> list = new List<char>
		{
			'\n',
			'\r',
			'\t',
			'\\',
			'\f',
			'\b'
		};
		for (int i = 0; i < 32; i++)
		{
			list.Add((char)i);
		}
		foreach (char c in list.Union(new char[]
		{
			'\''
		}))
		{
			GClass148.flagArray2[(int)c] = true;
		}
		foreach (char c2 in list.Union(new char[]
		{
			'"'
		}))
		{
			GClass148.flagArray3[(int)c2] = true;
		}
		foreach (char c3 in list.Union(new char[]
		{
			'"',
			'\'',
			'<',
			'>',
			'&'
		}))
		{
			GClass148.flagArray4[(int)c3] = true;
		}
	}

	// Token: 0x06000B24 RID: 2852 RVA: 0x0000D506 File Offset: 0x0000B706
	public static bool[] Method4460(GEnum29 genum29_0, char char_0)
	{
		if (genum29_0 == (GEnum29)2)
		{
			return GClass148.flagArray4;
		}
		if (char_0 == '"')
		{
			return GClass148.flagArray3;
		}
		return GClass148.flagArray2;
	}

	// Token: 0x06000B25 RID: 2853 RVA: 0x0005B8F8 File Offset: 0x00059AF8
	public static bool Method4461([GAttribute17(2)] string string_0, bool[] bool_0)
	{
		if (string_0 == null)
		{
			return false;
		}
		foreach (char c in string_0)
		{
			if ((int)c >= bool_0.Length || bool_0[(int)c])
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000B26 RID: 2854 RVA: 0x0005B934 File Offset: 0x00059B34
	[GAttribute18(2)]
	public static void Method4462([GAttribute17(1)] TextWriter textWriter_0, string string_0, char char_0, bool bool_0, [GAttribute17(1)] bool[] bool_1, GEnum29 genum29_0, GInterface18<char> ginterface18_0, ref char[] char_1)
	{
		if (bool_0)
		{
			textWriter_0.Write(char_0);
		}
		if (!GClass164.Method6824(string_0))
		{
			int num = GClass148.Method4464(string_0, bool_1, genum29_0);
			if (num == -1)
			{
				textWriter_0.Write(string_0);
			}
			else
			{
				if (num != 0)
				{
					if (char_1 == null || char_1.Length < num)
					{
						char_1 = GClass202.Method9989(ginterface18_0, num, char_1);
					}
					string_0.CopyTo(0, char_1, 0, num);
					textWriter_0.Write(char_1, 0, num);
				}
				int num2;
				for (int i = num; i < string_0.Length; i++)
				{
					char c = string_0[i];
					if ((int)c >= bool_1.Length || bool_1[(int)c])
					{
						string text;
						if (c <= '\\')
						{
							switch (c)
							{
							case '\b':
								text = "\\b";
								break;
							case '\t':
								text = "\\t";
								break;
							case '\n':
								text = "\\n";
								break;
							case '\v':
								goto IL_113;
							case '\f':
								text = "\\f";
								break;
							case '\r':
								text = "\\r";
								break;
							default:
								if (c != '\\')
								{
									goto IL_113;
								}
								text = "\\\\";
								break;
							}
						}
						else if (c != '\u0085')
						{
							if (c != '\u2028')
							{
								if (c != '\u2029')
								{
									goto IL_113;
								}
								text = "\\u2029";
							}
							else
							{
								text = "\\u2028";
							}
						}
						else
						{
							text = "\\u0085";
						}
						IL_192:
						if (text == null)
						{
							goto IL_234;
						}
						bool flag = string.Equals(text, "!", StringComparison.Ordinal);
						if (i > num)
						{
							num2 = i - num + (flag ? 6 : 0);
							int num3 = flag ? 6 : 0;
							if (char_1 == null || char_1.Length < num2)
							{
								char[] array = GClass202.Method9987(ginterface18_0, num2);
								if (flag)
								{
									Array.Copy(char_1, array, 6);
								}
								GClass202.Method9988(ginterface18_0, char_1);
								char_1 = array;
							}
							string_0.CopyTo(num, char_1, num3, num2 - num3);
							textWriter_0.Write(char_1, num3, num2 - num3);
						}
						num = i + 1;
						if (!flag)
						{
							textWriter_0.Write(text);
							goto IL_234;
						}
						textWriter_0.Write(char_1, 0, 6);
						goto IL_234;
						IL_113:
						if ((int)c >= bool_1.Length)
						{
							if (genum29_0 != (GEnum29)1)
							{
								text = null;
								goto IL_192;
							}
						}
						if (c == '\'' && genum29_0 != (GEnum29)2)
						{
							text = "\\'";
							goto IL_192;
						}
						if (c == '"' && genum29_0 != (GEnum29)2)
						{
							text = "\\\"";
							goto IL_192;
						}
						if (char_1 == null || char_1.Length < 6)
						{
							char_1 = GClass202.Method9989(ginterface18_0, 6, char_1);
						}
						GClass164.Method6832(c, char_1);
						text = "!";
						goto IL_192;
					}
					IL_234:;
				}
				num2 = string_0.Length - num;
				if (num2 > 0)
				{
					if (char_1 == null || char_1.Length < num2)
					{
						char_1 = GClass202.Method9989(ginterface18_0, num2, char_1);
					}
					string_0.CopyTo(num, char_1, 0, num2);
					textWriter_0.Write(char_1, 0, num2);
				}
			}
		}
		if (bool_0)
		{
			textWriter_0.Write(char_0);
		}
	}

	// Token: 0x06000B27 RID: 2855 RVA: 0x0005BBD0 File Offset: 0x00059DD0
	public static string Method4463([GAttribute17(2)] string string_0, char char_0, bool bool_0, GEnum29 genum29_0)
	{
		bool[] bool_ = GClass148.Method4460(genum29_0, char_0);
		string result;
		using (StringWriter stringWriter = GClass164.Method6831((string_0 != null) ? string_0.Length : 16))
		{
			char[] array = null;
			GClass148.Method4462(stringWriter, string_0, char_0, bool_0, bool_, genum29_0, null, ref array);
			result = stringWriter.ToString();
		}
		return result;
	}

	// Token: 0x06000B28 RID: 2856 RVA: 0x0005BC2C File Offset: 0x00059E2C
	private static int Method4464(string string_0, bool[] bool_0, GEnum29 genum29_0)
	{
		for (int num = 0; num != string_0.Length; num++)
		{
			char c = string_0[num];
			if ((int)c < bool_0.Length)
			{
				if (bool_0[(int)c])
				{
					return num;
				}
			}
			else
			{
				if (genum29_0 == (GEnum29)1)
				{
					return num;
				}
				if (c != '\u0085' && c != '\u2028')
				{
					if (c != '\u2029')
					{
						goto IL_39;
					}
				}
				return num;
			}
			IL_39:;
		}
		return -1;
	}

	// Token: 0x06000B29 RID: 2857 RVA: 0x0005BC88 File Offset: 0x00059E88
	public static bool Method4465(GClass86 gclass86_0, out DateTime dateTime_0, [GAttribute17(2)] [GAttribute16(false)] out string string_0)
	{
		dateTime_0 = default(DateTime);
		string_0 = null;
		long? num;
		if (!GClass148.Method4466(gclass86_0, out num, out string_0) || num == null)
		{
			string_0 = (string_0 ?? "Date constructor has no arguments.");
			return false;
		}
		long? num2;
		if (!GClass148.Method4466(gclass86_0, out num2, out string_0))
		{
			return false;
		}
		if (num2 != null)
		{
			List<long> list = new List<long>
			{
				num.Value,
				num2.Value
			};
			long? num3;
			while (GClass148.Method4466(gclass86_0, out num3, out string_0))
			{
				if (num3 != null)
				{
					list.Add(num3.Value);
				}
				else
				{
					if (list.Count > 7)
					{
						string_0 = "Unexpected number of arguments when reading date constructor.";
						return false;
					}
					while (list.Count < 7)
					{
						list.Add(0L);
					}
					dateTime_0 = new DateTime((int)list[0], (int)list[1] + 1, (int)((list[2] == 0L) ? 1L : list[2]), (int)list[3], (int)list[4], (int)list[5], (int)list[6]);
					return true;
				}
			}
			return false;
		}
		dateTime_0 = GClass125.Method2117(num.Value);
		return true;
	}

	// Token: 0x06000B2A RID: 2858 RVA: 0x0005BDC0 File Offset: 0x00059FC0
	private static bool Method4466(GClass86 gclass86_0, out long? nullable_0, [GAttribute17(2)] [GAttribute16(false)] out string string_0)
	{
		nullable_0 = null;
		string_0 = null;
		if (!gclass86_0.Read())
		{
			string_0 = "Unexpected end when reading date constructor.";
			return false;
		}
		if (gclass86_0.GetTokenType() == GEnum108.EndConstructor)
		{
			return true;
		}
		if (gclass86_0.GetTokenType() != GEnum108.Integer)
		{
			string_0 = "Unexpected token when reading date constructor. Expected Integer, got " + gclass86_0.GetTokenType().ToString();
			return false;
		}
		nullable_0 = new long?((long)gclass86_0.GetValue());
		return true;
	}

	// Token: 0x0400057E RID: 1406
	internal static readonly bool[] flagArray2 = new bool[128];

	// Token: 0x0400057F RID: 1407
	internal static readonly bool[] flagArray3 = new bool[128];

	// Token: 0x04000580 RID: 1408
	internal static readonly bool[] flagArray4 = new bool[128];
}
