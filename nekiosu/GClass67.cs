using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml;
using System.Xml.Linq;

// Token: 0x020000A8 RID: 168
[GAttribute17(0)]
[ComVisible(false)]
[GAttribute18(1)]
public static class GClass67
{
	// Token: 0x17000023 RID: 35
	// (get) Token: 0x060003B6 RID: 950 RVA: 0x00007CE8 File Offset: 0x00005EE8
	// (set) Token: 0x060003B7 RID: 951 RVA: 0x00007CEF File Offset: 0x00005EEF
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	public static Func<GClass68> DefaultSettings
	{
		[return: GAttribute17(new byte[]
		{
			2,
			1
		})]
		get
		{
			return GClass67.defaultSettings;
		}
		[param: GAttribute17(new byte[]
		{
			2,
			1
		})]
		set
		{
			GClass67.defaultSettings = value;
		}
	}

	// Token: 0x060003B8 RID: 952 RVA: 0x00007CF7 File Offset: 0x00005EF7
	public static string Method5202(DateTime dateTime_0)
	{
		return GClass67.Method5202(dateTime_0, (GEnum14)0, (GEnum16)3);
	}

	// Token: 0x060003B9 RID: 953 RVA: 0x000435DC File Offset: 0x000417DC
	public static string Method5202(DateTime dateTime_0, GEnum14 genum14_0, GEnum16 genum16_0)
	{
		DateTime dateTime_ = GClass125.Method2108(dateTime_0, genum16_0);
		string result;
		using (StringWriter stringWriter = GClass164.Method6831(64))
		{
			stringWriter.Write('"');
			GClass125.Method2131(stringWriter, dateTime_, genum14_0, null, CultureInfo.InvariantCulture);
			stringWriter.Write('"');
			result = stringWriter.ToString();
		}
		return result;
	}

	// Token: 0x060003BA RID: 954 RVA: 0x00007D01 File Offset: 0x00005F01
	public static string Method5202(DateTimeOffset dateTimeOffset_0)
	{
		return GClass67.Method5202(dateTimeOffset_0, (GEnum14)0);
	}

	// Token: 0x060003BB RID: 955 RVA: 0x0004363C File Offset: 0x0004183C
	public static string Method5202(DateTimeOffset dateTimeOffset_0, GEnum14 genum14_0)
	{
		string result;
		using (StringWriter stringWriter = GClass164.Method6831(64))
		{
			stringWriter.Write('"');
			GClass125.Method2136(stringWriter, dateTimeOffset_0, genum14_0, null, CultureInfo.InvariantCulture);
			stringWriter.Write('"');
			result = stringWriter.ToString();
		}
		return result;
	}

	// Token: 0x060003BC RID: 956 RVA: 0x00007D0A File Offset: 0x00005F0A
	public static string Method5202(bool bool_0)
	{
		if (!bool_0)
		{
			return GClass67.falseText;
		}
		return GClass67.trueText;
	}

	// Token: 0x060003BD RID: 957 RVA: 0x00007D1A File Offset: 0x00005F1A
	public static string Method5202(char char_0)
	{
		return GClass67.Method5202(char.ToString(char_0));
	}

	// Token: 0x060003BE RID: 958 RVA: 0x00007D27 File Offset: 0x00005F27
	public static string Method5202(Enum enum_0)
	{
		return enum_0.ToString("D");
	}

	// Token: 0x060003BF RID: 959 RVA: 0x00007D34 File Offset: 0x00005F34
	public static string Method5202(int int_0)
	{
		return int_0.ToString(null, CultureInfo.InvariantCulture);
	}

	// Token: 0x060003C0 RID: 960 RVA: 0x00007D43 File Offset: 0x00005F43
	public static string Method5202(short short_0)
	{
		return short_0.ToString(null, CultureInfo.InvariantCulture);
	}

	// Token: 0x060003C1 RID: 961 RVA: 0x00007D52 File Offset: 0x00005F52
	[CLSCompliant(false)]
	public static string Method5202(ushort ushort_0)
	{
		return ushort_0.ToString(null, CultureInfo.InvariantCulture);
	}

	// Token: 0x060003C2 RID: 962 RVA: 0x00007D61 File Offset: 0x00005F61
	[CLSCompliant(false)]
	public static string Method5202(uint uint_0)
	{
		return uint_0.ToString(null, CultureInfo.InvariantCulture);
	}

	// Token: 0x060003C3 RID: 963 RVA: 0x00007D70 File Offset: 0x00005F70
	public static string Method5202(long long_0)
	{
		return long_0.ToString(null, CultureInfo.InvariantCulture);
	}

	// Token: 0x060003C4 RID: 964 RVA: 0x00007D7F File Offset: 0x00005F7F
	private static string FormatBigInteger(BigInteger bigInteger_0)
	{
		return bigInteger_0.ToString(null, CultureInfo.InvariantCulture);
	}

	// Token: 0x060003C5 RID: 965 RVA: 0x00007D8E File Offset: 0x00005F8E
	[CLSCompliant(false)]
	public static string Method5202(ulong ulong_0)
	{
		return ulong_0.ToString(null, CultureInfo.InvariantCulture);
	}

	// Token: 0x060003C6 RID: 966 RVA: 0x00007D9D File Offset: 0x00005F9D
	public static string Method5202(float float_0)
	{
		return GClass67.Method5221((double)float_0, float_0.ToString("R", CultureInfo.InvariantCulture));
	}

	// Token: 0x060003C7 RID: 967 RVA: 0x00007DB7 File Offset: 0x00005FB7
	internal static string Method5202(float float_0, GEnum18 genum18_0, char char_0, bool bool_0)
	{
		return GClass67.EnsureFloatFormat((double)float_0, GClass67.Method5221((double)float_0, float_0.ToString("R", CultureInfo.InvariantCulture)), genum18_0, char_0, bool_0);
	}

	// Token: 0x060003C8 RID: 968 RVA: 0x00007DDB File Offset: 0x00005FDB
	private static string EnsureFloatFormat(double double_0, string string_0, GEnum18 genum18_0, char char_0, bool bool_0)
	{
		if (genum18_0 == (GEnum18)1 || (!double.IsInfinity(double_0) && !double.IsNaN(double_0)))
		{
			return string_0;
		}
		if (genum18_0 != (GEnum18)2)
		{
			return char_0.ToString() + string_0 + char_0.ToString();
		}
		if (bool_0)
		{
			return GClass67.nullText;
		}
		return "0.0";
	}

	// Token: 0x060003C9 RID: 969 RVA: 0x00007E1B File Offset: 0x0000601B
	public static string Method5202(double double_0)
	{
		return GClass67.Method5221(double_0, double_0.ToString("R", CultureInfo.InvariantCulture));
	}

	// Token: 0x060003CA RID: 970 RVA: 0x00007E34 File Offset: 0x00006034
	internal static string Method5202(double double_0, GEnum18 genum18_0, char char_0, bool bool_0)
	{
		return GClass67.EnsureFloatFormat(double_0, GClass67.Method5221(double_0, double_0.ToString("R", CultureInfo.InvariantCulture)), genum18_0, char_0, bool_0);
	}

	// Token: 0x060003CB RID: 971 RVA: 0x00043694 File Offset: 0x00041894
	private static string Method5221(double double_0, string string_0)
	{
		if (!double.IsNaN(double_0) && !double.IsInfinity(double_0) && GClass164.Method6841(string_0, '.') == -1 && GClass164.Method6841(string_0, 'E') == -1)
		{
			if (GClass164.Method6841(string_0, 'e') == -1)
			{
				return string_0 + ".0";
			}
		}
		return string_0;
	}

	// Token: 0x060003CC RID: 972 RVA: 0x00007E56 File Offset: 0x00006056
	private static string Method5221(string string_0)
	{
		if (GClass164.Method6841(string_0, '.') != -1)
		{
			return string_0;
		}
		return string_0 + ".0";
	}

	// Token: 0x060003CD RID: 973 RVA: 0x00007E70 File Offset: 0x00006070
	public static string Method5202(byte byte_0)
	{
		return byte_0.ToString(null, CultureInfo.InvariantCulture);
	}

	// Token: 0x060003CE RID: 974 RVA: 0x00007E7F File Offset: 0x0000607F
	[CLSCompliant(false)]
	public static string Method5202(sbyte sbyte_0)
	{
		return sbyte_0.ToString(null, CultureInfo.InvariantCulture);
	}

	// Token: 0x060003CF RID: 975 RVA: 0x00007E8E File Offset: 0x0000608E
	public static string Method5202(decimal decimal_0)
	{
		return GClass67.Method5221(decimal_0.ToString(null, CultureInfo.InvariantCulture));
	}

	// Token: 0x060003D0 RID: 976 RVA: 0x00007EA2 File Offset: 0x000060A2
	public static string Method5202(Guid guid_0)
	{
		return GClass67.Method5202(guid_0, '"');
	}

	// Token: 0x060003D1 RID: 977 RVA: 0x000436E4 File Offset: 0x000418E4
	internal static string Method5202(Guid guid_0, char char_0)
	{
		string str = guid_0.ToString("D", CultureInfo.InvariantCulture);
		string text = char_0.ToString(CultureInfo.InvariantCulture);
		return text + str + text;
	}

	// Token: 0x060003D2 RID: 978 RVA: 0x00007EAC File Offset: 0x000060AC
	public static string Method5202(TimeSpan timeSpan_0)
	{
		return GClass67.Method5202(timeSpan_0, '"');
	}

	// Token: 0x060003D3 RID: 979 RVA: 0x00007EB6 File Offset: 0x000060B6
	internal static string Method5202(TimeSpan timeSpan_0, char char_0)
	{
		return GClass67.Method5202(timeSpan_0.ToString(), char_0);
	}

	// Token: 0x060003D4 RID: 980 RVA: 0x00007ECB File Offset: 0x000060CB
	public static string Method5202([GAttribute17(2)] Uri uri_0)
	{
		if (uri_0 == null)
		{
			return GClass67.nullText;
		}
		return GClass67.Method5202(uri_0, '"');
	}

	// Token: 0x060003D5 RID: 981 RVA: 0x00007EE4 File Offset: 0x000060E4
	internal static string Method5202(Uri uri_0, char char_0)
	{
		return GClass67.Method5202(uri_0.OriginalString, char_0);
	}

	// Token: 0x060003D6 RID: 982 RVA: 0x00007EF2 File Offset: 0x000060F2
	public static string Method5202([GAttribute17(2)] string string_0)
	{
		return GClass67.Method5202(string_0, '"');
	}

	// Token: 0x060003D7 RID: 983 RVA: 0x00007EFC File Offset: 0x000060FC
	public static string Method5202([GAttribute17(2)] string string_0, char char_0)
	{
		return GClass67.Method5202(string_0, char_0, (GEnum29)0);
	}

	// Token: 0x060003D8 RID: 984 RVA: 0x00007F06 File Offset: 0x00006106
	public static string Method5202([GAttribute17(2)] string string_0, char char_0, GEnum29 genum29_0)
	{
		if (char_0 != '"' && char_0 != '\'')
		{
			throw new ArgumentException("Delimiter must be a single or double quote.", "delimiter");
		}
		return GClass148.Method4463(string_0, char_0, true, genum29_0);
	}

	// Token: 0x060003D9 RID: 985 RVA: 0x00043718 File Offset: 0x00041918
	public static string Method5202([GAttribute17(2)] object object_0)
	{
		if (object_0 == null)
		{
			return GClass67.nullText;
		}
		switch (GClass111.Method1490(object_0.GetType()))
		{
		case GEnum50.Char:
			return GClass67.Method5202((char)object_0);
		case GEnum50.Boolean:
			return GClass67.Method5202((bool)object_0);
		case GEnum50.SByte:
			return GClass67.Method5202((sbyte)object_0);
		case GEnum50.Int16:
			return GClass67.Method5202((short)object_0);
		case GEnum50.UInt16:
			return GClass67.Method5202((ushort)object_0);
		case GEnum50.Int32:
			return GClass67.Method5202((int)object_0);
		case GEnum50.Byte:
			return GClass67.Method5202((byte)object_0);
		case GEnum50.UInt32:
			return GClass67.Method5202((uint)object_0);
		case GEnum50.Int64:
			return GClass67.Method5202((long)object_0);
		case GEnum50.UInt64:
			return GClass67.Method5202((ulong)object_0);
		case GEnum50.Single:
			return GClass67.Method5202((float)object_0);
		case GEnum50.Double:
			return GClass67.Method5202((double)object_0);
		case GEnum50.DateTime:
			return GClass67.Method5202((DateTime)object_0);
		case GEnum50.DateTimeOffset:
			return GClass67.Method5202((DateTimeOffset)object_0);
		case GEnum50.Decimal:
			return GClass67.Method5202((decimal)object_0);
		case GEnum50.Guid:
			return GClass67.Method5202((Guid)object_0);
		case GEnum50.TimeSpan:
			return GClass67.Method5202((TimeSpan)object_0);
		case GEnum50.BigInteger:
			return GClass67.FormatBigInteger((BigInteger)object_0);
		case GEnum50.Uri:
			return GClass67.Method5202((Uri)object_0);
		case GEnum50.String:
			return GClass67.Method5202((string)object_0);
		case GEnum50.DBNull:
			return GClass67.nullText;
		}
		throw new ArgumentException("Unsupported type: {0}. Use the JsonSerializer class to get the object's JSON representation.".Method6825(CultureInfo.InvariantCulture, object_0.GetType()));
	}

	// Token: 0x060003DA RID: 986 RVA: 0x00007F2B File Offset: 0x0000612B
	[DebuggerStepThrough]
	public static string Method5236([GAttribute17(2)] object object_0)
	{
		return GClass67.Method5236(object_0, null, null);
	}

	// Token: 0x060003DB RID: 987 RVA: 0x00007F35 File Offset: 0x00006135
	[DebuggerStepThrough]
	public static string Method5236([GAttribute17(2)] object object_0, GEnum20 genum20_0)
	{
		return GClass67.Method5236(object_0, genum20_0, null);
	}

	// Token: 0x060003DC RID: 988 RVA: 0x00043948 File Offset: 0x00041B48
	[DebuggerStepThrough]
	public static string Method5236([GAttribute17(2)] object object_0, GClass470[] gclass470_0)
	{
		GClass68 gclass;
		if (gclass470_0 != null && gclass470_0.Length != 0)
		{
			(gclass = new GClass68()).Converters = gclass470_0;
		}
		else
		{
			gclass = null;
		}
		GClass68 gclass68_ = gclass;
		return GClass67.Method5236(object_0, null, gclass68_);
	}

	// Token: 0x060003DD RID: 989 RVA: 0x00043974 File Offset: 0x00041B74
	[DebuggerStepThrough]
	public static string Method5236([GAttribute17(2)] object object_0, GEnum20 genum20_0, GClass470[] gclass470_0)
	{
		GClass68 gclass;
		if (gclass470_0 != null && gclass470_0.Length != 0)
		{
			(gclass = new GClass68()).Converters = gclass470_0;
		}
		else
		{
			gclass = null;
		}
		GClass68 gclass68_ = gclass;
		return GClass67.Method5236(object_0, null, genum20_0, gclass68_);
	}

	// Token: 0x060003DE RID: 990 RVA: 0x00007F3F File Offset: 0x0000613F
	[DebuggerStepThrough]
	[GAttribute18(2)]
	[return: GAttribute17(1)]
	public static string Method5236(object object_0, GClass68 gclass68_0)
	{
		return GClass67.Method5236(object_0, null, gclass68_0);
	}

	// Token: 0x060003DF RID: 991 RVA: 0x000439A4 File Offset: 0x00041BA4
	[GAttribute18(2)]
	[DebuggerStepThrough]
	[return: GAttribute17(1)]
	public static string Method5236(object object_0, Type type_0, GClass68 gclass68_0)
	{
		GClass102 gclass102_ = GClass102.Method3835(gclass68_0);
		return GClass67.SerializeObjectInternal(object_0, type_0, gclass102_);
	}

	// Token: 0x060003E0 RID: 992 RVA: 0x00007F49 File Offset: 0x00006149
	[DebuggerStepThrough]
	[GAttribute18(2)]
	[return: GAttribute17(1)]
	public static string Method5236(object object_0, GEnum20 genum20_0, GClass68 gclass68_0)
	{
		return GClass67.Method5236(object_0, null, genum20_0, gclass68_0);
	}

	// Token: 0x060003E1 RID: 993 RVA: 0x000439C0 File Offset: 0x00041BC0
	[DebuggerStepThrough]
	[GAttribute18(2)]
	[return: GAttribute17(1)]
	public static string Method5236(object object_0, Type type_0, GEnum20 genum20_0, GClass68 gclass68_0)
	{
		GClass102 gclass = GClass102.Method3835(gclass68_0);
		gclass.Method1788(genum20_0);
		return GClass67.SerializeObjectInternal(object_0, type_0, gclass);
	}

	// Token: 0x060003E2 RID: 994 RVA: 0x000439E4 File Offset: 0x00041BE4
	private static string SerializeObjectInternal([GAttribute17(2)] object object_0, [GAttribute17(2)] Type type_0, GClass102 gclass102_0)
	{
		StringWriter stringWriter = new StringWriter(new StringBuilder(256), CultureInfo.InvariantCulture);
		GClass94 gclass = new GClass94(stringWriter);
		try
		{
			gclass.SetFormatting(gclass102_0.Method1787());
			gclass102_0.Method3848(gclass, object_0, type_0);
		}
		finally
		{
			((IDisposable)gclass).Dispose();
		}
		return stringWriter.ToString();
	}

	// Token: 0x060003E3 RID: 995 RVA: 0x00007F54 File Offset: 0x00006154
	[DebuggerStepThrough]
	[return: GAttribute17(2)]
	public static object Method5245(string string_0)
	{
		return GClass67.Method5245(string_0, null, null);
	}

	// Token: 0x060003E4 RID: 996 RVA: 0x00007F5E File Offset: 0x0000615E
	[DebuggerStepThrough]
	[return: GAttribute17(2)]
	public static object Method5245(string string_0, GClass68 gclass68_0)
	{
		return GClass67.Method5245(string_0, null, gclass68_0);
	}

	// Token: 0x060003E5 RID: 997 RVA: 0x00007F68 File Offset: 0x00006168
	[DebuggerStepThrough]
	[return: GAttribute17(2)]
	public static object Method5245(string string_0, Type type_0)
	{
		return GClass67.Method5245(string_0, type_0, null);
	}

	// Token: 0x060003E6 RID: 998 RVA: 0x00007F72 File Offset: 0x00006172
	[DebuggerStepThrough]
	[GAttribute18(2)]
	public static T Method5245<T>([GAttribute17(1)] string string_0)
	{
		return GClass67.Method5245<T>(string_0, null);
	}

	// Token: 0x060003E7 RID: 999 RVA: 0x00007F7B File Offset: 0x0000617B
	[DebuggerStepThrough]
	[return: GAttribute17(2)]
	public static T Method5249<[GAttribute17(2)] T>(string string_0, T gparam_0)
	{
		return GClass67.Method5245<T>(string_0);
	}

	// Token: 0x060003E8 RID: 1000 RVA: 0x00007F83 File Offset: 0x00006183
	[DebuggerStepThrough]
	[return: GAttribute17(2)]
	public static T Method5249<[GAttribute17(2)] T>(string string_0, T gparam_0, GClass68 gclass68_0)
	{
		return GClass67.Method5245<T>(string_0, gclass68_0);
	}

	// Token: 0x060003E9 RID: 1001 RVA: 0x00007F8C File Offset: 0x0000618C
	[DebuggerStepThrough]
	[return: GAttribute17(2)]
	public static T Method5245<[GAttribute17(2)] T>(string string_0, GClass470[] gclass470_0)
	{
		return (T)((object)GClass67.Method5245(string_0, typeof(T), gclass470_0));
	}

	// Token: 0x060003EA RID: 1002 RVA: 0x00007FA4 File Offset: 0x000061A4
	[GAttribute18(2)]
	[DebuggerStepThrough]
	public static T Method5245<T>([GAttribute17(1)] string string_0, GClass68 gclass68_0)
	{
		return (T)((object)GClass67.Method5245(string_0, typeof(T), gclass68_0));
	}

	// Token: 0x060003EB RID: 1003 RVA: 0x00043A44 File Offset: 0x00041C44
	[DebuggerStepThrough]
	[return: GAttribute17(2)]
	public static object Method5245(string string_0, Type type_0, GClass470[] gclass470_0)
	{
		GClass68 gclass;
		if (gclass470_0 != null && gclass470_0.Length != 0)
		{
			(gclass = new GClass68()).Converters = gclass470_0;
		}
		else
		{
			gclass = null;
		}
		GClass68 gclass68_ = gclass;
		return GClass67.Method5245(string_0, type_0, gclass68_);
	}

	// Token: 0x060003EC RID: 1004 RVA: 0x00043A70 File Offset: 0x00041C70
	[GAttribute18(2)]
	public static object Method5245([GAttribute17(1)] string string_0, Type type_0, GClass68 gclass68_0)
	{
		GClass228.Method12216(string_0, "value");
		GClass102 gclass = GClass102.Method3835(gclass68_0);
		if (!gclass.Method3832())
		{
			gclass.Method1808(true);
		}
		GClass88 gclass2 = new GClass88(new StringReader(string_0));
		object result;
		try
		{
			result = gclass.Method3841(gclass2, type_0);
		}
		finally
		{
			((IDisposable)gclass2).Dispose();
		}
		return result;
	}

	// Token: 0x060003ED RID: 1005 RVA: 0x00007FBC File Offset: 0x000061BC
	[DebuggerStepThrough]
	public static void Method5255(string string_0, object object_0)
	{
		GClass67.Method5255(string_0, object_0, null);
	}

	// Token: 0x060003EE RID: 1006 RVA: 0x00043AD0 File Offset: 0x00041CD0
	public static void Method5255(string string_0, object object_0, [GAttribute17(2)] GClass68 gclass68_0)
	{
		GClass102 gclass = GClass102.Method3835(gclass68_0);
		GClass86 gclass2 = new GClass88(new StringReader(string_0));
		try
		{
			gclass.Method3838(gclass2, object_0);
			if (gclass68_0 != null)
			{
				if (gclass68_0.GetCheckAdditionalContent())
				{
					while (gclass2.Read())
					{
						if (gclass2.GetTokenType() != GEnum108.Comment)
						{
							throw GException3.Method1687(gclass2, "Additional text found in JSON string after finishing deserializing object.");
						}
					}
				}
			}
		}
		finally
		{
			((IDisposable)gclass2).Dispose();
		}
	}

	// Token: 0x060003EF RID: 1007 RVA: 0x00007FC6 File Offset: 0x000061C6
	public static string Method5257([GAttribute17(2)] XmlNode xmlNode_0)
	{
		return GClass67.Method5257(xmlNode_0, (GEnum20)0);
	}

	// Token: 0x060003F0 RID: 1008 RVA: 0x00043B40 File Offset: 0x00041D40
	public static string Method5257([GAttribute17(2)] XmlNode xmlNode_0, GEnum20 genum20_0)
	{
		GClass479 gclass = new GClass479();
		return GClass67.Method5236(xmlNode_0, genum20_0, new GClass470[]
		{
			gclass
		});
	}

	// Token: 0x060003F1 RID: 1009 RVA: 0x00043B64 File Offset: 0x00041D64
	public static string Method5257([GAttribute17(2)] XmlNode xmlNode_0, GEnum20 genum20_0, bool bool_0)
	{
		GClass479 gclass = new GClass479();
		gclass.SetFlag3312_4232(bool_0);
		GClass479 gclass2 = gclass;
		return GClass67.Method5236(xmlNode_0, genum20_0, new GClass470[]
		{
			gclass2
		});
	}

	// Token: 0x060003F2 RID: 1010 RVA: 0x00007FCF File Offset: 0x000061CF
	[return: GAttribute17(2)]
	public static XmlDocument Method5260(string string_0)
	{
		return GClass67.Method5260(string_0, null);
	}

	// Token: 0x060003F3 RID: 1011 RVA: 0x00007FD8 File Offset: 0x000061D8
	[GAttribute18(2)]
	public static XmlDocument Method5260([GAttribute17(1)] string string_0, string string_1)
	{
		return GClass67.Method5260(string_0, string_1, false);
	}

	// Token: 0x060003F4 RID: 1012 RVA: 0x00007FE2 File Offset: 0x000061E2
	[GAttribute18(2)]
	public static XmlDocument Method5260([GAttribute17(1)] string string_0, string string_1, bool bool_0)
	{
		return GClass67.Method5260(string_0, string_1, bool_0, false);
	}

	// Token: 0x060003F5 RID: 1013 RVA: 0x00043B90 File Offset: 0x00041D90
	[GAttribute18(2)]
	public static XmlDocument Method5260([GAttribute17(1)] string string_0, string string_1, bool bool_0, bool bool_1)
	{
		GClass479 gclass = new GClass479();
		gclass.Text3314 = string_1;
		gclass.SetFlag3311_4230(bool_0);
		gclass.SetFlag3313_4234(bool_1);
		return (XmlDocument)GClass67.Method5245(string_0, typeof(XmlDocument), new GClass470[]
		{
			gclass
		});
	}

	// Token: 0x060003F6 RID: 1014 RVA: 0x00007FED File Offset: 0x000061ED
	public static string Method5264([GAttribute17(2)] XObject xobject_0)
	{
		return GClass67.Method5264(xobject_0, (GEnum20)0);
	}

	// Token: 0x060003F7 RID: 1015 RVA: 0x00007FF6 File Offset: 0x000061F6
	public static string Method5264([GAttribute17(2)] XObject xobject_0, GEnum20 genum20_0)
	{
		return GClass67.Method5264(xobject_0, genum20_0, false);
	}

	// Token: 0x060003F8 RID: 1016 RVA: 0x00043B64 File Offset: 0x00041D64
	public static string Method5264([GAttribute17(2)] XObject xobject_0, GEnum20 genum20_0, bool bool_0)
	{
		GClass479 gclass = new GClass479();
		gclass.SetFlag3312_4232(bool_0);
		GClass479 gclass2 = gclass;
		return GClass67.Method5236(xobject_0, genum20_0, new GClass470[]
		{
			gclass2
		});
	}

	// Token: 0x060003F9 RID: 1017 RVA: 0x00008000 File Offset: 0x00006200
	[return: GAttribute17(2)]
	public static XDocument Method5267(string string_0)
	{
		return GClass67.Method5267(string_0, null);
	}

	// Token: 0x060003FA RID: 1018 RVA: 0x00008009 File Offset: 0x00006209
	[GAttribute18(2)]
	public static XDocument Method5267([GAttribute17(1)] string string_0, string string_1)
	{
		return GClass67.Method5267(string_0, string_1, false);
	}

	// Token: 0x060003FB RID: 1019 RVA: 0x00008013 File Offset: 0x00006213
	[GAttribute18(2)]
	public static XDocument Method5267([GAttribute17(1)] string string_0, string string_1, bool bool_0)
	{
		return GClass67.Method5267(string_0, string_1, bool_0, false);
	}

	// Token: 0x060003FC RID: 1020 RVA: 0x00043BD8 File Offset: 0x00041DD8
	[GAttribute18(2)]
	public static XDocument Method5267([GAttribute17(1)] string string_0, string string_1, bool bool_0, bool bool_1)
	{
		GClass479 gclass = new GClass479();
		gclass.Text3314 = string_1;
		gclass.SetFlag3311_4230(bool_0);
		gclass.SetFlag3313_4234(bool_1);
		return (XDocument)GClass67.Method5245(string_0, typeof(XDocument), new GClass470[]
		{
			gclass
		});
	}

	// Token: 0x0400038F RID: 911
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	private static Func<GClass68> defaultSettings;

	// Token: 0x04000390 RID: 912
	public static readonly string trueText = "true";

	// Token: 0x04000391 RID: 913
	public static readonly string falseText = "false";

	// Token: 0x04000392 RID: 914
	public static readonly string nullText = "null";

	// Token: 0x04000393 RID: 915
	public static readonly string undefinedText = "undefined";

	// Token: 0x04000394 RID: 916
	public static readonly string positiveInfinityText = "Infinity";

	// Token: 0x04000395 RID: 917
	public static readonly string negativeInfinityText = "-Infinity";

	// Token: 0x04000396 RID: 918
	public static readonly string nanText = "NaN";
}
