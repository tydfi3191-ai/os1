using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

// Token: 0x020000EC RID: 236
[GAttribute18(1)]
[GAttribute17(0)]
public sealed class GClass98
{
	// Token: 0x06000800 RID: 2048 RVA: 0x0000AFF6 File Offset: 0x000091F6
	public GClass98(string string_0)
	{
		GClass228.Method12216(string_0, "expression");
		this.text4 = string_0;
		this.list2 = new List<GClass113>();
		this.Method12254();
	}

	// Token: 0x06000801 RID: 2049 RVA: 0x0000B021 File Offset: 0x00009221
	public List<GClass113> GetList9575_12253()
	{
		return this.list2;
	}

	// Token: 0x06000802 RID: 2050 RVA: 0x0004ED58 File Offset: 0x0004CF58
	private void Method12254()
	{
		int int_ = this.number2;
		this.Method12259();
		if (this.text4.Length == this.number2)
		{
			return;
		}
		if (this.text4[this.number2] == '$')
		{
			if (this.text4.Length == 1)
			{
				return;
			}
			char c = this.text4[this.number2 + 1];
			if (c == '.' || c == '[')
			{
				this.number2++;
				int_ = this.number2;
			}
		}
		if (!this.Method12255(this.GetList9575_12253(), int_, false))
		{
			int index = this.number2;
			this.Method12259();
			if (this.number2 < this.text4.Length)
			{
				throw new GException0("Unexpected character while parsing path: " + this.text4[index].ToString());
			}
		}
	}

	// Token: 0x06000803 RID: 2051 RVA: 0x0004EE34 File Offset: 0x0004D034
	private bool Method12255(List<GClass113> list_0, int int_0, bool bool_0)
	{
		bool bool_ = false;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		while (this.number2 < this.text4.Length && !flag3)
		{
			char c = this.text4[this.number2];
			if (c <= ')')
			{
				if (c != ' ')
				{
					if (c == '(')
					{
						goto IL_C3;
					}
					if (c == ')')
					{
						goto IL_BC;
					}
				}
				else
				{
					if (this.number2 < this.text4.Length)
					{
						flag3 = true;
						continue;
					}
					continue;
				}
			}
			else
			{
				if (c == '.')
				{
					if (this.number2 > int_0)
					{
						string text = this.text4.Substring(int_0, this.number2 - int_0);
						if (text == "*")
						{
							text = null;
						}
						list_0.Add(GClass98.Method12256(text, bool_));
						bool_ = false;
					}
					if (this.number2 + 1 < this.text4.Length && this.text4[this.number2 + 1] == '.')
					{
						bool_ = true;
						this.number2++;
					}
					this.number2++;
					int_0 = this.number2;
					flag = false;
					flag2 = true;
					continue;
				}
				if (c == '[')
				{
					goto IL_C3;
				}
				if (c == ']')
				{
					goto IL_BC;
				}
			}
			if (bool_0 && (c == '=' || c == '<' || c == '!' || c == '>' || c == '|' || c == '&'))
			{
				flag3 = true;
				continue;
			}
			if (!flag)
			{
				this.number2++;
				continue;
			}
			throw new GException0("Unexpected character following indexer: " + c.ToString());
			IL_BC:
			flag3 = true;
			continue;
			IL_C3:
			if (this.number2 > int_0)
			{
				string text2 = this.text4.Substring(int_0, this.number2 - int_0);
				if (text2 == "*")
				{
					text2 = null;
				}
				list_0.Add(GClass98.Method12256(text2, bool_));
				bool_ = false;
			}
			list_0.Add(this.Method12257(c, bool_));
			bool_ = false;
			this.number2++;
			int_0 = this.number2;
			flag = true;
			flag2 = false;
		}
		bool flag4 = this.number2 == this.text4.Length;
		if (this.number2 > int_0)
		{
			string text3 = this.text4.Substring(int_0, this.number2 - int_0).TrimEnd(Array.Empty<char>());
			if (text3 == "*")
			{
				text3 = null;
			}
			list_0.Add(GClass98.Method12256(text3, bool_));
		}
		else if (flag2 && (flag4 || bool_0))
		{
			throw new GException0("Unexpected end while parsing path.");
		}
		return flag4;
	}

	// Token: 0x06000804 RID: 2052 RVA: 0x0000B029 File Offset: 0x00009229
	private static GClass113 Method12256([GAttribute17(2)] string string_0, bool bool_0)
	{
		if (!bool_0)
		{
			return new GClass118(string_0);
		}
		return new GClass116(string_0);
	}

	// Token: 0x06000805 RID: 2053 RVA: 0x0004F0B0 File Offset: 0x0004D2B0
	private GClass113 Method12257(char char_0, bool bool_0)
	{
		this.number2++;
		char char_ = (char_0 == '[') ? ']' : ')';
		this.Method12271("Path ended with open indexer.");
		this.Method12259();
		if (this.text4[this.number2] == '\'')
		{
			return this.Method12270(char_, bool_0);
		}
		if (this.text4[this.number2] == '?')
		{
			return this.Method12260(char_, bool_0);
		}
		return this.Method12258(char_);
	}

	// Token: 0x06000806 RID: 2054 RVA: 0x0004F12C File Offset: 0x0004D32C
	private GClass113 Method12258(char char_0)
	{
		int num = this.number2;
		int? num2 = null;
		List<int> list = null;
		int num3 = 0;
		int? nullable9986_ = null;
		int? nullable9987_ = null;
		int? nullable9988_ = null;
		while (this.number2 < this.text4.Length)
		{
			char c = this.text4[this.number2];
			if (c == ' ')
			{
				num2 = new int?(this.number2);
				this.Method12259();
			}
			else if (c == char_0)
			{
				int num4 = (num2 ?? this.number2) - num;
				if (list != null)
				{
					if (num4 == 0)
					{
						throw new GException0("Array index expected.");
					}
					int item = Convert.ToInt32(this.text4.Substring(num, num4), CultureInfo.InvariantCulture);
					list.Add(item);
					return new GClass121(list);
				}
				else
				{
					if (num3 > 0)
					{
						if (num4 > 0)
						{
							int value = Convert.ToInt32(this.text4.Substring(num, num4), CultureInfo.InvariantCulture);
							if (num3 == 1)
							{
								nullable9987_ = new int?(value);
							}
							else
							{
								nullable9988_ = new int?(value);
							}
						}
						GClass123 gclass = new GClass123();
						gclass.SetNullable9986_12756(nullable9986_);
						gclass.SetNullable9987_12758(nullable9987_);
						gclass.SetNullable9988_12760(nullable9988_);
						return gclass;
					}
					if (num4 == 0)
					{
						throw new GException0("Array index expected.");
					}
					int value2 = Convert.ToInt32(this.text4.Substring(num, num4), CultureInfo.InvariantCulture);
					GClass122 gclass2 = new GClass122();
					gclass2.SetNullable9513_12177(new int?(value2));
					return gclass2;
				}
			}
			else if (c != '*')
			{
				if (c != ',')
				{
					if (c != ':')
					{
						if (!char.IsDigit(c) && c != '-')
						{
							throw new GException0("Unexpected character while parsing path indexer: " + c.ToString());
						}
						if (num2 != null)
						{
							throw new GException0("Unexpected character while parsing path indexer: " + c.ToString());
						}
						this.number2++;
					}
					else
					{
						int num5 = (num2 ?? this.number2) - num;
						if (num5 > 0)
						{
							int value3 = Convert.ToInt32(this.text4.Substring(num, num5), CultureInfo.InvariantCulture);
							if (num3 != 0)
							{
								if (num3 != 1)
								{
									nullable9988_ = new int?(value3);
								}
								else
								{
									nullable9987_ = new int?(value3);
								}
							}
							else
							{
								nullable9986_ = new int?(value3);
							}
						}
						num3++;
						this.number2++;
						this.Method12259();
						num = this.number2;
						num2 = null;
					}
				}
				else
				{
					int num6 = (num2 ?? this.number2) - num;
					if (num6 == 0)
					{
						throw new GException0("Array index expected.");
					}
					if (list == null)
					{
						list = new List<int>();
					}
					string value4 = this.text4.Substring(num, num6);
					list.Add(Convert.ToInt32(value4, CultureInfo.InvariantCulture));
					this.number2++;
					this.Method12259();
					num = this.number2;
					num2 = null;
				}
			}
			else
			{
				this.number2++;
				this.Method12271("Path ended with open indexer.");
				this.Method12259();
				if (this.text4[this.number2] != char_0)
				{
					throw new GException0("Unexpected character while parsing path indexer: " + c.ToString());
				}
				return new GClass122();
			}
		}
		throw new GException0("Path ended with open indexer.");
	}

	// Token: 0x06000807 RID: 2055 RVA: 0x0000B03B File Offset: 0x0000923B
	private void Method12259()
	{
		while (this.number2 < this.text4.Length)
		{
			if (this.text4[this.number2] != ' ')
			{
				break;
			}
			this.number2++;
		}
	}

	// Token: 0x06000808 RID: 2056 RVA: 0x0004F488 File Offset: 0x0004D688
	private GClass113 Method12260(char char_0, bool bool_0)
	{
		this.number2++;
		this.Method12271("Path ended with open indexer.");
		if (this.text4[this.number2] != '(')
		{
			throw new GException0("Unexpected character while parsing path indexer: " + this.text4[this.number2].ToString());
		}
		this.number2++;
		GClass232 gclass232_ = this.Method12264();
		this.number2++;
		this.Method12271("Path ended with open indexer.");
		this.Method12259();
		if (this.text4[this.number2] != char_0)
		{
			throw new GException0("Unexpected character while parsing path indexer: " + this.text4[this.number2].ToString());
		}
		if (!bool_0)
		{
			return new GClass115(gclass232_);
		}
		return new GClass114(gclass232_);
	}

	// Token: 0x06000809 RID: 2057 RVA: 0x0004F570 File Offset: 0x0004D770
	private bool Method12261([GAttribute17(new byte[]
	{
		2,
		1
	})] out List<GClass113> list_0)
	{
		if (this.text4[this.number2] == '$')
		{
			list_0 = new List<GClass113>
			{
				GClass119._recoveredType18428059
			};
		}
		else
		{
			if (this.text4[this.number2] != '@')
			{
				list_0 = null;
				return false;
			}
			list_0 = new List<GClass113>();
		}
		this.number2++;
		if (this.Method12255(list_0, this.number2, true))
		{
			throw new GException0("Path ended with open query.");
		}
		return true;
	}

	// Token: 0x0600080A RID: 2058 RVA: 0x0004F5F4 File Offset: 0x0004D7F4
	private GException0 Method12262()
	{
		return new GException0("Unexpected character while parsing path query: " + this.text4[this.number2].ToString());
	}

	// Token: 0x0600080B RID: 2059 RVA: 0x0004F62C File Offset: 0x0004D82C
	private object Method12263()
	{
		this.Method12259();
		List<GClass113> result;
		if (this.Method12261(out result))
		{
			this.Method12259();
			this.Method12271("Path ended with open query.");
			return result;
		}
		object object_;
		if (!this.Method12265(out object_))
		{
			throw this.Method12262();
		}
		this.Method12259();
		this.Method12271("Path ended with open query.");
		return new GClass501(object_);
	}

	// Token: 0x0600080C RID: 2060 RVA: 0x0004F684 File Offset: 0x0004D884
	private GClass232 Method12264()
	{
		GClass232 gclass = null;
		GClass233 gclass2 = null;
		while (this.number2 < this.text4.Length)
		{
			object object_ = this.Method12263();
			object object_2 = null;
			if (this.text4[this.number2] == ')' || this.text4[this.number2] == '|')
			{
				goto IL_64;
			}
			if (this.text4[this.number2] == '&')
			{
				goto IL_64;
			}
			GEnum45 genum45_ = this.Method12269();
			object_2 = this.Method12263();
			IL_67:
			GClass234 gclass3 = new GClass234(genum45_, object_, object_2);
			if (this.text4[this.number2] == ')')
			{
				if (gclass2 != null)
				{
					gclass2.GetList2844_3597().Add(gclass3);
					return gclass;
				}
				return gclass3;
			}
			else
			{
				if (this.text4[this.number2] == '&')
				{
					if (!this.Method12268("&&"))
					{
						throw this.Method12262();
					}
					if (gclass2 == null || gclass2._recoveredType19089989 != (GEnum45)8)
					{
						GClass233 gclass4 = new GClass233((GEnum45)8);
						if (gclass2 != null)
						{
							gclass2.GetList2844_3597().Add(gclass4);
						}
						gclass2 = gclass4;
						if (gclass == null)
						{
							gclass = gclass2;
						}
					}
					gclass2.GetList2844_3597().Add(gclass3);
				}
				if (this.text4[this.number2] != '|')
				{
					continue;
				}
				if (this.Method12268("||"))
				{
					if (gclass2 == null || gclass2._recoveredType19089989 != (GEnum45)9)
					{
						GClass233 gclass5 = new GClass233((GEnum45)9);
						if (gclass2 != null)
						{
							gclass2.GetList2844_3597().Add(gclass5);
						}
						gclass2 = gclass5;
						if (gclass == null)
						{
							gclass = gclass2;
						}
					}
					gclass2.GetList2844_3597().Add(gclass3);
					continue;
				}
				throw this.Method12262();
			}
			IL_64:
			genum45_ = (GEnum45)3;
			goto IL_67;
		}
		throw new GException0("Path ended with open query.");
	}

	// Token: 0x0600080D RID: 2061 RVA: 0x0004F81C File Offset: 0x0004DA1C
	[GAttribute18(2)]
	private bool Method12265(out object object_0)
	{
		char c = this.text4[this.number2];
		if (c == '\'')
		{
			object_0 = this.Method12266();
			return true;
		}
		if (!char.IsDigit(c))
		{
			if (c != '-')
			{
				if (c <= 'f')
				{
					if (c == '/')
					{
						object_0 = this.Method12267();
						return true;
					}
					if (c != 'f')
					{
						goto IL_106;
					}
					if (this.Method12268("false"))
					{
						object_0 = false;
						return true;
					}
					goto IL_106;
				}
				else if (c != 'n')
				{
					if (c == 't' && this.Method12268("true"))
					{
						object_0 = true;
						return true;
					}
					goto IL_106;
				}
				else
				{
					if (this.Method12268("null"))
					{
						object_0 = null;
						return true;
					}
					goto IL_106;
				}
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(c);
		this.number2++;
		while (this.number2 < this.text4.Length)
		{
			c = this.text4[this.number2];
			if (c != ' ')
			{
				if (c != ')')
				{
					stringBuilder.Append(c);
					this.number2++;
					continue;
				}
			}
			string text = stringBuilder.ToString();
			if (text.IndexOfAny(GClass98.charArray) != -1)
			{
				double num;
				bool result = double.TryParse(text, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands | NumberStyles.AllowExponent, CultureInfo.InvariantCulture, out num);
				object_0 = num;
				return result;
			}
			long num2;
			bool result2 = long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out num2);
			object_0 = num2;
			return result2;
		}
		IL_106:
		object_0 = null;
		return false;
	}

	// Token: 0x0600080E RID: 2062 RVA: 0x0004F97C File Offset: 0x0004DB7C
	private string Method12266()
	{
		StringBuilder stringBuilder = new StringBuilder();
		this.number2++;
		while (this.number2 < this.text4.Length)
		{
			char c = this.text4[this.number2];
			if (c == '\\' && this.number2 + 1 < this.text4.Length)
			{
				this.number2++;
				c = this.text4[this.number2];
				char value;
				if (c <= '\\')
				{
					if (c <= '\'')
					{
						if (c != '"' && c != '\'')
						{
							goto IL_125;
						}
					}
					else if (c != '/' && c != '\\')
					{
						goto IL_125;
					}
					value = c;
				}
				else if (c <= 'f')
				{
					if (c != 'b')
					{
						if (c != 'f')
						{
							goto IL_125;
						}
						value = '\f';
					}
					else
					{
						value = '\b';
					}
				}
				else if (c != 'n')
				{
					if (c != 'r')
					{
						if (c != 't')
						{
							goto IL_125;
						}
						value = '\t';
					}
					else
					{
						value = '\r';
					}
				}
				else
				{
					value = '\n';
				}
				stringBuilder.Append(value);
				this.number2++;
				continue;
				IL_125:
				throw new GException0("Unknown escape character: \\" + c.ToString());
			}
			if (c == '\'')
			{
				this.number2++;
				return stringBuilder.ToString();
			}
			this.number2++;
			stringBuilder.Append(c);
		}
		throw new GException0("Path ended with an open string.");
	}

	// Token: 0x0600080F RID: 2063 RVA: 0x0004FADC File Offset: 0x0004DCDC
	private string Method12267()
	{
		int num = this.number2;
		this.number2++;
		while (this.number2 < this.text4.Length)
		{
			char c = this.text4[this.number2];
			if (c == '\\' && this.number2 + 1 < this.text4.Length)
			{
				this.number2 += 2;
			}
			else
			{
				if (c == '/')
				{
					this.number2++;
					while (this.number2 < this.text4.Length)
					{
						c = this.text4[this.number2];
						if (!char.IsLetter(c))
						{
							break;
						}
						this.number2++;
					}
					return this.text4.Substring(num, this.number2 - num);
				}
				this.number2++;
			}
		}
		throw new GException0("Path ended with an open regex.");
	}

	// Token: 0x06000810 RID: 2064 RVA: 0x0004FBD0 File Offset: 0x0004DDD0
	private bool Method12268(string string_0)
	{
		int num = this.number2;
		for (int i = 0; i < string_0.Length; i++)
		{
			if (num >= this.text4.Length || this.text4[num] != string_0[i])
			{
				return false;
			}
			num++;
		}
		this.number2 = num;
		return true;
	}

	// Token: 0x06000811 RID: 2065 RVA: 0x0004FC28 File Offset: 0x0004DE28
	private GEnum45 Method12269()
	{
		if (this.number2 + 1 >= this.text4.Length)
		{
			throw new GException0("Path ended with open query.");
		}
		if (this.Method12268("==="))
		{
			return (GEnum45)11;
		}
		if (this.Method12268("=="))
		{
			return (GEnum45)1;
		}
		if (this.Method12268("=~"))
		{
			return (GEnum45)10;
		}
		if (this.Method12268("!=="))
		{
			return (GEnum45)12;
		}
		if (this.Method12268("!=") || this.Method12268("<>"))
		{
			return (GEnum45)2;
		}
		if (this.Method12268("<="))
		{
			return (GEnum45)5;
		}
		if (this.Method12268("<"))
		{
			return (GEnum45)4;
		}
		if (this.Method12268(">="))
		{
			return (GEnum45)7;
		}
		if (this.Method12268(">"))
		{
			return (GEnum45)6;
		}
		throw new GException0("Could not read query operator.");
	}

	// Token: 0x06000812 RID: 2066 RVA: 0x0004FCF8 File Offset: 0x0004DEF8
	private GClass113 Method12270(char char_0, bool bool_0)
	{
		List<string> list = null;
		while (this.number2 < this.text4.Length)
		{
			string text = this.Method12266();
			this.Method12259();
			this.Method12271("Path ended with open indexer.");
			if (this.text4[this.number2] == char_0)
			{
				if (list == null)
				{
					return GClass98.Method12256(text, bool_0);
				}
				list.Add(text);
				if (!bool_0)
				{
					return new GClass120(list);
				}
				return new GClass117(list);
			}
			else
			{
				if (this.text4[this.number2] != ',')
				{
					throw new GException0("Unexpected character while parsing path indexer: " + this.text4[this.number2].ToString());
				}
				this.number2++;
				this.Method12259();
				if (list == null)
				{
					list = new List<string>();
				}
				list.Add(text);
			}
		}
		throw new GException0("Path ended with open indexer.");
	}

	// Token: 0x06000813 RID: 2067 RVA: 0x0000B078 File Offset: 0x00009278
	private void Method12271(string string_0)
	{
		if (this.number2 >= this.text4.Length)
		{
			throw new GException0(string_0);
		}
	}

	// Token: 0x06000814 RID: 2068 RVA: 0x0000B094 File Offset: 0x00009294
	internal IEnumerable<GClass495> Method12272(GClass495 gclass495_0, GClass495 gclass495_1, [GAttribute17(2)] GClass166 gclass166_0)
	{
		return GClass98.Method12272(this.GetList9575_12253(), gclass495_0, gclass495_1, gclass166_0);
	}

	// Token: 0x06000815 RID: 2069 RVA: 0x0004FDDC File Offset: 0x0004DFDC
	internal static IEnumerable<GClass495> Method12272(List<GClass113> list_0, GClass495 gclass495_0, GClass495 gclass495_1, [GAttribute17(2)] GClass166 gclass166_0)
	{
		IEnumerable<GClass495> enumerable = new GClass495[]
		{
			gclass495_1
		};
		foreach (GClass113 gclass in list_0)
		{
			enumerable = gclass.Method12761(gclass495_0, enumerable, gclass166_0);
		}
		return enumerable;
	}

	// Token: 0x040004AA RID: 1194
	private static readonly char[] charArray = new char[]
	{
		'.',
		'E',
		'e'
	};

	// Token: 0x040004AB RID: 1195
	private readonly string text4;

	// Token: 0x040004AC RID: 1196
	private readonly List<GClass113> list2;

	// Token: 0x040004AD RID: 1197
	private int number2;
}
