using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

// Token: 0x02000153 RID: 339
[GAttribute17(0)]
[GAttribute18(1)]
public static class GClass164
{
	// Token: 0x06000BCA RID: 3018 RVA: 0x0000DA47 File Offset: 0x0000BC47
	[GAttribute18(2)]
	public static bool Method6824([GAttribute16(false)] string string_0)
	{
		return string.IsNullOrEmpty(string_0);
	}

	// Token: 0x06000BCB RID: 3019 RVA: 0x0000DA4F File Offset: 0x0000BC4F
	public static string Method6825(this string string_0, IFormatProvider iformatProvider_0, [GAttribute17(2)] object object_0)
	{
		return string_0.Method6825(iformatProvider_0, new object[]
		{
			object_0
		});
	}

	// Token: 0x06000BCC RID: 3020 RVA: 0x0000DA62 File Offset: 0x0000BC62
	public static string Method6825(this string string_0, IFormatProvider iformatProvider_0, [GAttribute17(2)] object object_0, [GAttribute17(2)] object object_1)
	{
		return string_0.Method6825(iformatProvider_0, new object[]
		{
			object_0,
			object_1
		});
	}

	// Token: 0x06000BCD RID: 3021 RVA: 0x0000DA79 File Offset: 0x0000BC79
	public static string Method6825(this string string_0, IFormatProvider iformatProvider_0, [GAttribute17(2)] object object_0, [GAttribute17(2)] object object_1, [GAttribute17(2)] object object_2)
	{
		return string_0.Method6825(iformatProvider_0, new object[]
		{
			object_0,
			object_1,
			object_2
		});
	}

	// Token: 0x06000BCE RID: 3022 RVA: 0x0000DA95 File Offset: 0x0000BC95
	[GAttribute18(2)]
	[return: GAttribute17(1)]
	public static string Method6825([GAttribute17(1)] this string string_0, [GAttribute17(1)] IFormatProvider iformatProvider_0, object object_0, object object_1, object object_2, object object_3)
	{
		return string_0.Method6825(iformatProvider_0, new object[]
		{
			object_0,
			object_1,
			object_2,
			object_3
		});
	}

	// Token: 0x06000BCF RID: 3023 RVA: 0x0000DAB6 File Offset: 0x0000BCB6
	private static string Method6825(this string string_0, IFormatProvider iformatProvider_0, [GAttribute17(new byte[]
	{
		1,
		2
	})] object[] object_0)
	{
		GClass228.Method12216(string_0, "format");
		return string.Format(iformatProvider_0, string_0, object_0);
	}

	// Token: 0x06000BD0 RID: 3024 RVA: 0x0005C764 File Offset: 0x0005A964
	public static bool Method6830(string string_0)
	{
		if (string_0 == null)
		{
			throw new ArgumentNullException("#=zJIhL83g=");
		}
		if (string_0.Length == 0)
		{
			return false;
		}
		for (int i = 0; i < string_0.Length; i++)
		{
			if (!char.IsWhiteSpace(string_0[i]))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06000BD1 RID: 3025 RVA: 0x0000DACB File Offset: 0x0000BCCB
	public static StringWriter Method6831(int int_0)
	{
		return new StringWriter(new StringBuilder(int_0), CultureInfo.InvariantCulture);
	}

	// Token: 0x06000BD2 RID: 3026 RVA: 0x0005C7AC File Offset: 0x0005A9AC
	public static void Method6832(char char_0, char[] char_1)
	{
		char_1[0] = '\\';
		char_1[1] = 'u';
		char_1[2] = GClass134.Method3212((int)(char_0 >> 12 & '\u000f'));
		char_1[3] = GClass134.Method3212((int)(char_0 >> 8 & '\u000f'));
		char_1[4] = GClass134.Method3212((int)(char_0 >> 4 & '\u000f'));
		char_1[5] = GClass134.Method3212((int)(char_0 & '\u000f'));
	}

	// Token: 0x06000BD3 RID: 3027 RVA: 0x0005C7FC File Offset: 0x0005A9FC
	[return: GAttribute17(2)]
	public static TSource Method6833<[GAttribute17(2)] TSource>(this IEnumerable<TSource> ienumerable_0, Func<TSource, string> func_0, string string_0)
	{
		GClass164.GClass165<TSource> CS_0024_003C_003E8__locals6 = new GClass164.GClass165<TSource>();
		CS_0024_003C_003E8__locals6._func5431 = func_0;
		CS_0024_003C_003E8__locals6._text5432 = string_0;
		if (ienumerable_0 == null)
		{
			throw new ArgumentNullException("#=zUCAUQIw=");
		}
		if (CS_0024_003C_003E8__locals6._func5431 == null)
		{
			throw new ArgumentNullException("#=zm9ia5ZY=");
		}
		IEnumerable<TSource> source = from gparam_0 in ienumerable_0
		where string.Equals(CS_0024_003C_003E8__locals6._func5431(gparam_0), CS_0024_003C_003E8__locals6._text5432, StringComparison.OrdinalIgnoreCase)
		select gparam_0;
		if (source.Count<TSource>() <= 1)
		{
			return source.SingleOrDefault<TSource>();
		}
		return ienumerable_0.Where(new Func<TSource, bool>(CS_0024_003C_003E8__locals6.Method6823)).SingleOrDefault<TSource>();
	}

	// Token: 0x06000BD4 RID: 3028 RVA: 0x0005C898 File Offset: 0x0005AA98
	public static string Method6834(string string_0)
	{
		if (!GClass164.Method6824(string_0) && char.IsUpper(string_0[0]))
		{
			char[] array = string_0.ToCharArray();
			int num = 0;
			while (num < array.Length && (num != 1 || char.IsUpper(array[num])))
			{
				bool flag = num + 1 < array.Length;
				if (num <= 0 || !flag || char.IsUpper(array[num + 1]))
				{
					array[num] = GClass164.Method6835(array[num]);
					num++;
				}
				else
				{
					if (char.IsSeparator(array[num + 1]))
					{
						array[num] = GClass164.Method6835(array[num]);
						break;
					}
					break;
				}
			}
			return new string(array);
		}
		return string_0;
	}

	// Token: 0x06000BD5 RID: 3029 RVA: 0x0000DADD File Offset: 0x0000BCDD
	private static char Method6835(char char_0)
	{
		char_0 = char.ToLower(char_0, CultureInfo.InvariantCulture);
		return char_0;
	}

	// Token: 0x06000BD6 RID: 3030 RVA: 0x0000DAED File Offset: 0x0000BCED
	public static string Method6836(string string_0)
	{
		return GClass164.Method6838(string_0, '_');
	}

	// Token: 0x06000BD7 RID: 3031 RVA: 0x0000DAF7 File Offset: 0x0000BCF7
	public static string Method6837(string string_0)
	{
		return GClass164.Method6838(string_0, '-');
	}

	// Token: 0x06000BD8 RID: 3032 RVA: 0x0005C928 File Offset: 0x0005AB28
	private static string Method6838(string string_0, char char_0)
	{
		if (GClass164.Method6824(string_0))
		{
			return string_0;
		}
		StringBuilder stringBuilder = new StringBuilder();
		GClass164.GEnum38 genum = (GClass164.GEnum38)0;
		for (int i = 0; i < string_0.Length; i++)
		{
			if (string_0[i] == ' ')
			{
				if (genum != (GClass164.GEnum38)0)
				{
					genum = (GClass164.GEnum38)3;
				}
			}
			else if (char.IsUpper(string_0[i]))
			{
				switch (genum)
				{
				case (GClass164.GEnum38)1:
				case (GClass164.GEnum38)3:
					stringBuilder.Append(char_0);
					break;
				case (GClass164.GEnum38)2:
				{
					bool flag = i + 1 < string_0.Length;
					if (i > 0 && flag)
					{
						char c = string_0[i + 1];
						if (!char.IsUpper(c) && c != char_0)
						{
							stringBuilder.Append(char_0);
						}
					}
					break;
				}
				}
				char value = char.ToLower(string_0[i], CultureInfo.InvariantCulture);
				stringBuilder.Append(value);
				genum = (GClass164.GEnum38)2;
			}
			else if (string_0[i] == char_0)
			{
				stringBuilder.Append(char_0);
				genum = (GClass164.GEnum38)0;
			}
			else
			{
				if (genum == (GClass164.GEnum38)3)
				{
					stringBuilder.Append(char_0);
				}
				stringBuilder.Append(string_0[i]);
				genum = (GClass164.GEnum38)1;
			}
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06000BD9 RID: 3033 RVA: 0x0000DB01 File Offset: 0x0000BD01
	public static bool Method6839(char char_0)
	{
		return char.IsHighSurrogate(char_0);
	}

	// Token: 0x06000BDA RID: 3034 RVA: 0x0000DB09 File Offset: 0x0000BD09
	public static bool Method6840(char char_0)
	{
		return char.IsLowSurrogate(char_0);
	}

	// Token: 0x06000BDB RID: 3035 RVA: 0x0000DB11 File Offset: 0x0000BD11
	public static int Method6841(string string_0, char char_0)
	{
		return string_0.IndexOf(char_0);
	}

	// Token: 0x06000BDC RID: 3036 RVA: 0x0000DB1A File Offset: 0x0000BD1A
	public static string Method6842(string string_0, string string_1, string string_2)
	{
		return string_0.Replace(string_1, string_2);
	}

	// Token: 0x06000BDD RID: 3037 RVA: 0x0000DB24 File Offset: 0x0000BD24
	public static bool Method6843(this string string_0, char char_0)
	{
		return string_0.Length > 0 && string_0[0] == char_0;
	}

	// Token: 0x06000BDE RID: 3038 RVA: 0x0000DB3B File Offset: 0x0000BD3B
	public static bool Method6844(this string string_0, char char_0)
	{
		return string_0.Length > 0 && string_0[string_0.Length - 1] == char_0;
	}

	// Token: 0x06000BDF RID: 3039 RVA: 0x0005CA34 File Offset: 0x0005AC34
	public static string Method6845(this string string_0, int int_0, int int_1)
	{
		if (string_0 == null)
		{
			throw new ArgumentNullException();
		}
		if (int_0 < 0)
		{
			throw new ArgumentOutOfRangeException("#=zXA0X49A=");
		}
		if (int_1 < 0)
		{
			throw new ArgumentOutOfRangeException("#=zidzotuw=");
		}
		int num = int_0 + int_1 - 1;
		if (num >= string_0.Length)
		{
			throw new ArgumentOutOfRangeException("#=zidzotuw=");
		}
		while (int_0 < num && char.IsWhiteSpace(string_0[int_0]))
		{
			int_0++;
		}
		while (num >= int_0 && char.IsWhiteSpace(string_0[num]))
		{
			num--;
		}
		return string_0.Substring(int_0, num - int_0 + 1);
	}

	// Token: 0x02000154 RID: 340
	public sealed class GClass165<TItem>
	{
		// Token: 0x06000BE0 RID: 3040 RVA: 0x0000DB59 File Offset: 0x0000BD59
		[GAttribute18(0)]
		internal bool Method6822(TItem gparam_0)
		{
			return string.Equals(this._func5431(gparam_0), this._text5432, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06000BE1 RID: 3041 RVA: 0x0000DB73 File Offset: 0x0000BD73
		[GAttribute18(0)]
		internal bool Method6823(TItem gparam_0)
		{
			return string.Equals(this._func5431(gparam_0), this._text5432, StringComparison.Ordinal);
		}

		// Token: 0x040005C9 RID: 1481
		[GAttribute17(new byte[]
		{
			0,
			0,
			1
		})]
		public Func<TItem, string> _func5431;

		// Token: 0x040005CA RID: 1482
		[GAttribute17(0)]
		public string _text5432;
	}

	// Token: 0x02000155 RID: 341
	[GAttribute18(0)]
	public enum GEnum38
	{

	}
}
