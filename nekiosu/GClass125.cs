using System;
using System.Globalization;
using System.IO;
using System.Xml;

// Token: 0x02000118 RID: 280
[GAttribute18(1)]
[GAttribute17(0)]
public static class GClass125
{
	// Token: 0x06000A1E RID: 2590 RVA: 0x0000CC0C File Offset: 0x0000AE0C
	public static TimeSpan Method2106(this DateTime dateTime_0)
	{
		return TimeZoneInfo.Local.GetUtcOffset(dateTime_0);
	}

	// Token: 0x06000A1F RID: 2591 RVA: 0x00058A34 File Offset: 0x00056C34
	public static XmlDateTimeSerializationMode Method2107(DateTimeKind dateTimeKind_0)
	{
		XmlDateTimeSerializationMode result;
		switch (dateTimeKind_0)
		{
		case DateTimeKind.Unspecified:
			result = XmlDateTimeSerializationMode.Unspecified;
			break;
		case DateTimeKind.Utc:
			result = XmlDateTimeSerializationMode.Utc;
			break;
		case DateTimeKind.Local:
			result = XmlDateTimeSerializationMode.Local;
			break;
		default:
			throw GClass221.Method11629("kind", dateTimeKind_0, "Unexpected DateTimeKind value.");
		}
		return result;
	}

	// Token: 0x06000A20 RID: 2592 RVA: 0x00058A74 File Offset: 0x00056C74
	internal static DateTime Method2108(DateTime dateTime_0, GEnum16 genum16_0)
	{
		switch (genum16_0)
		{
		case (GEnum16)0:
			dateTime_0 = GClass125.Method2109(dateTime_0);
			break;
		case (GEnum16)1:
			dateTime_0 = GClass125.Method2110(dateTime_0);
			break;
		case (GEnum16)2:
			dateTime_0 = new DateTime(dateTime_0.Ticks, DateTimeKind.Unspecified);
			break;
		case (GEnum16)3:
			break;
		default:
			throw new ArgumentException("Invalid date time handling value.");
		}
		return dateTime_0;
	}

	// Token: 0x06000A21 RID: 2593 RVA: 0x00058AC8 File Offset: 0x00056CC8
	private static DateTime Method2109(DateTime dateTime_0)
	{
		DateTime result;
		switch (dateTime_0.Kind)
		{
		case DateTimeKind.Unspecified:
			result = new DateTime(dateTime_0.Ticks, DateTimeKind.Local);
			break;
		case DateTimeKind.Utc:
			result = dateTime_0.ToLocalTime();
			break;
		case DateTimeKind.Local:
			result = dateTime_0;
			break;
		default:
			result = dateTime_0;
			break;
		}
		return result;
	}

	// Token: 0x06000A22 RID: 2594 RVA: 0x00058B10 File Offset: 0x00056D10
	private static DateTime Method2110(DateTime dateTime_0)
	{
		DateTime result;
		switch (dateTime_0.Kind)
		{
		case DateTimeKind.Unspecified:
			result = new DateTime(dateTime_0.Ticks, DateTimeKind.Utc);
			break;
		case DateTimeKind.Utc:
			result = dateTime_0;
			break;
		case DateTimeKind.Local:
			result = dateTime_0.ToUniversalTime();
			break;
		default:
			result = dateTime_0;
			break;
		}
		return result;
	}

	// Token: 0x06000A23 RID: 2595 RVA: 0x0000CC19 File Offset: 0x0000AE19
	private static long Method2111(DateTime dateTime_0)
	{
		if (dateTime_0.Kind == DateTimeKind.Utc)
		{
			return dateTime_0.Ticks;
		}
		return GClass125.Method2111(dateTime_0, dateTime_0.Method2106());
	}

	// Token: 0x06000A24 RID: 2596 RVA: 0x00058B58 File Offset: 0x00056D58
	private static long Method2111(DateTime dateTime_0, TimeSpan timeSpan_0)
	{
		if (dateTime_0.Kind == DateTimeKind.Utc || dateTime_0 == DateTime.MaxValue || dateTime_0 == DateTime.MinValue)
		{
			return dateTime_0.Ticks;
		}
		long num = dateTime_0.Ticks - timeSpan_0.Ticks;
		if (num > 3155378975999999999L)
		{
			return 3155378975999999999L;
		}
		if (num < 0L)
		{
			return 0L;
		}
		return num;
	}

	// Token: 0x06000A25 RID: 2597 RVA: 0x0000CC39 File Offset: 0x0000AE39
	internal static long Method2113(DateTime dateTime_0, TimeSpan timeSpan_0)
	{
		return GClass125.Method2116(GClass125.Method2111(dateTime_0, timeSpan_0));
	}

	// Token: 0x06000A26 RID: 2598 RVA: 0x0000CC47 File Offset: 0x0000AE47
	internal static long Method2113(DateTime dateTime_0)
	{
		return GClass125.Method2113(dateTime_0, true);
	}

	// Token: 0x06000A27 RID: 2599 RVA: 0x0000CC50 File Offset: 0x0000AE50
	internal static long Method2113(DateTime dateTime_0, bool bool_0)
	{
		return GClass125.Method2116(bool_0 ? GClass125.Method2111(dateTime_0) : dateTime_0.Ticks);
	}

	// Token: 0x06000A28 RID: 2600 RVA: 0x0000CC69 File Offset: 0x0000AE69
	private static long Method2116(long long_0)
	{
		return (long_0 - GClass125.number5) / 10000L;
	}

	// Token: 0x06000A29 RID: 2601 RVA: 0x0000CC7C File Offset: 0x0000AE7C
	internal static DateTime Method2117(long long_0)
	{
		return new DateTime(long_0 * 10000L + GClass125.number5, DateTimeKind.Utc);
	}

	// Token: 0x06000A2A RID: 2602 RVA: 0x00058BD0 File Offset: 0x00056DD0
	internal static bool Method2118(GStruct33 gstruct33_0, GEnum16 genum16_0, out DateTime dateTime_0)
	{
		GStruct40 gstruct = default(GStruct40);
		if (!gstruct.Method1646(gstruct33_0.GetCharArray9358_11931(), gstruct33_0.GetNumber9359_11932(), gstruct33_0.GetNumber9360_11933()))
		{
			dateTime_0 = default(DateTime);
			return false;
		}
		DateTime dateTime_ = GClass125.Method2120(gstruct);
		switch (gstruct._recoveredType18661110)
		{
		case (GEnum97)1:
			dateTime_ = new DateTime(dateTime_.Ticks, DateTimeKind.Utc);
			break;
		case (GEnum97)2:
		{
			TimeSpan timeSpan = new TimeSpan(gstruct.number10, gstruct.number11, 0);
			long num = dateTime_.Ticks + timeSpan.Ticks;
			if (num <= DateTime.MaxValue.Ticks)
			{
				dateTime_ = new DateTime(num, DateTimeKind.Utc).ToLocalTime();
			}
			else
			{
				num += dateTime_.Method2106().Ticks;
				if (num > DateTime.MaxValue.Ticks)
				{
					num = DateTime.MaxValue.Ticks;
				}
				dateTime_ = new DateTime(num, DateTimeKind.Local);
			}
			break;
		}
		case (GEnum97)3:
		{
			TimeSpan timeSpan2 = new TimeSpan(gstruct.number10, gstruct.number11, 0);
			long num2 = dateTime_.Ticks - timeSpan2.Ticks;
			if (num2 >= DateTime.MinValue.Ticks)
			{
				dateTime_ = new DateTime(num2, DateTimeKind.Utc).ToLocalTime();
			}
			else
			{
				num2 += dateTime_.Method2106().Ticks;
				if (num2 < DateTime.MinValue.Ticks)
				{
					num2 = DateTime.MinValue.Ticks;
				}
				dateTime_ = new DateTime(num2, DateTimeKind.Local);
			}
			break;
		}
		}
		dateTime_0 = GClass125.Method2108(dateTime_, genum16_0);
		return true;
	}

	// Token: 0x06000A2B RID: 2603 RVA: 0x00058D74 File Offset: 0x00056F74
	internal static bool Method2119(GStruct33 gstruct33_0, out DateTimeOffset dateTimeOffset_0)
	{
		GStruct40 gstruct = default(GStruct40);
		if (!gstruct.Method1646(gstruct33_0.GetCharArray9358_11931(), gstruct33_0.GetNumber9359_11932(), gstruct33_0.GetNumber9360_11933()))
		{
			dateTimeOffset_0 = default(DateTimeOffset);
			return false;
		}
		DateTime dateTime = GClass125.Method2120(gstruct);
		TimeSpan timeSpan;
		switch (gstruct._recoveredType18661110)
		{
		case (GEnum97)1:
			timeSpan = new TimeSpan(0L);
			break;
		case (GEnum97)2:
			timeSpan = new TimeSpan(-gstruct.number10, -gstruct.number11, 0);
			break;
		case (GEnum97)3:
			timeSpan = new TimeSpan(gstruct.number10, gstruct.number11, 0);
			break;
		default:
			timeSpan = TimeZoneInfo.Local.GetUtcOffset(dateTime);
			break;
		}
		TimeSpan offset = timeSpan;
		long num = dateTime.Ticks - offset.Ticks;
		if (num >= 0L && num <= 3155378975999999999L)
		{
			dateTimeOffset_0 = new DateTimeOffset(dateTime, offset);
			return true;
		}
		dateTimeOffset_0 = default(DateTimeOffset);
		return false;
	}

	// Token: 0x06000A2C RID: 2604 RVA: 0x00058E64 File Offset: 0x00057064
	private static DateTime Method2120(GStruct40 gstruct40_0)
	{
		bool flag;
		if (gstruct40_0.number6 == 24)
		{
			flag = true;
			gstruct40_0.number6 = 0;
		}
		else
		{
			flag = false;
		}
		DateTime result = new DateTime(gstruct40_0.number3, gstruct40_0.number4, gstruct40_0.number5, gstruct40_0.number6, gstruct40_0.number7, gstruct40_0.number8).AddTicks((long)gstruct40_0.number9);
		if (flag)
		{
			result = result.AddDays(1.0);
		}
		return result;
	}

	// Token: 0x06000A2D RID: 2605 RVA: 0x00058ED8 File Offset: 0x000570D8
	internal static bool Method2121(GStruct33 gstruct33_0, GEnum16 genum16_0, [GAttribute17(2)] string string_0, CultureInfo cultureInfo_0, out DateTime dateTime_0)
	{
		if (gstruct33_0.GetNumber9360_11933() > 0)
		{
			int number9359_ = gstruct33_0.GetNumber9359_11932();
			if (gstruct33_0[number9359_] == '/')
			{
				if (gstruct33_0.GetNumber9360_11933() >= 9 && gstruct33_0.StartsWith("/Date(") && gstruct33_0.EndsWith(")/") && GClass125.Method2126(gstruct33_0, genum16_0, out dateTime_0))
				{
					return true;
				}
			}
			else if (gstruct33_0.GetNumber9360_11933() >= 19 && gstruct33_0.GetNumber9360_11933() <= 40 && char.IsDigit(gstruct33_0[number9359_]) && gstruct33_0[number9359_ + 10] == 'T' && GClass125.Method2118(gstruct33_0, genum16_0, out dateTime_0))
			{
				return true;
			}
			if (!GClass164.Method6824(string_0) && GClass125.Method2127(gstruct33_0.ToString(), genum16_0, string_0, cultureInfo_0, out dateTime_0))
			{
				return true;
			}
		}
		dateTime_0 = default(DateTime);
		return false;
	}

	// Token: 0x06000A2E RID: 2606 RVA: 0x00058FA8 File Offset: 0x000571A8
	internal static bool Method2121(string string_0, GEnum16 genum16_0, [GAttribute17(2)] string string_1, CultureInfo cultureInfo_0, out DateTime dateTime_0)
	{
		if (string_0.Length > 0)
		{
			if (string_0[0] == '/')
			{
				if (string_0.Length >= 9 && string_0.StartsWith("/Date(", StringComparison.Ordinal) && string_0.EndsWith(")/", StringComparison.Ordinal) && GClass125.Method2126(new GStruct33(string_0.ToCharArray(), 0, string_0.Length), genum16_0, out dateTime_0))
				{
					return true;
				}
			}
			else if (string_0.Length >= 19 && string_0.Length <= 40 && char.IsDigit(string_0[0]) && string_0[10] == 'T' && DateTime.TryParseExact(string_0, "yyyy-MM-ddTHH:mm:ss.FFFFFFFK", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out dateTime_0))
			{
				dateTime_0 = GClass125.Method2108(dateTime_0, genum16_0);
				return true;
			}
			if (!GClass164.Method6824(string_1) && GClass125.Method2127(string_0, genum16_0, string_1, cultureInfo_0, out dateTime_0))
			{
				return true;
			}
		}
		dateTime_0 = default(DateTime);
		return false;
	}

	// Token: 0x06000A2F RID: 2607 RVA: 0x00059094 File Offset: 0x00057294
	internal static bool Method2123(GStruct33 gstruct33_0, [GAttribute17(2)] string string_0, CultureInfo cultureInfo_0, out DateTimeOffset dateTimeOffset_0)
	{
		if (gstruct33_0.GetNumber9360_11933() > 0)
		{
			int number9359_ = gstruct33_0.GetNumber9359_11932();
			if (gstruct33_0[number9359_] == '/')
			{
				if (gstruct33_0.GetNumber9360_11933() >= 9 && gstruct33_0.StartsWith("/Date(") && gstruct33_0.EndsWith(")/") && GClass125.Method2128(gstruct33_0, out dateTimeOffset_0))
				{
					return true;
				}
			}
			else if (gstruct33_0.GetNumber9360_11933() >= 19 && gstruct33_0.GetNumber9360_11933() <= 40 && char.IsDigit(gstruct33_0[number9359_]) && gstruct33_0[number9359_ + 10] == 'T' && GClass125.Method2119(gstruct33_0, out dateTimeOffset_0))
			{
				return true;
			}
			if (!GClass164.Method6824(string_0) && GClass125.Method2129(gstruct33_0.ToString(), string_0, cultureInfo_0, out dateTimeOffset_0))
			{
				return true;
			}
		}
		dateTimeOffset_0 = default(DateTimeOffset);
		return false;
	}

	// Token: 0x06000A30 RID: 2608 RVA: 0x0005915C File Offset: 0x0005735C
	internal static bool Method2123(string string_0, [GAttribute17(2)] string string_1, CultureInfo cultureInfo_0, out DateTimeOffset dateTimeOffset_0)
	{
		if (string_0.Length > 0)
		{
			if (string_0[0] == '/')
			{
				if (string_0.Length >= 9 && string_0.StartsWith("/Date(", StringComparison.Ordinal) && string_0.EndsWith(")/", StringComparison.Ordinal) && GClass125.Method2128(new GStruct33(string_0.ToCharArray(), 0, string_0.Length), out dateTimeOffset_0))
				{
					return true;
				}
			}
			else if (string_0.Length >= 19 && string_0.Length <= 40 && char.IsDigit(string_0[0]) && string_0[10] == 'T' && DateTimeOffset.TryParseExact(string_0, "yyyy-MM-ddTHH:mm:ss.FFFFFFFK", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out dateTimeOffset_0) && GClass125.Method2119(new GStruct33(string_0.ToCharArray(), 0, string_0.Length), out dateTimeOffset_0))
			{
				return true;
			}
			if (!GClass164.Method6824(string_1) && GClass125.Method2129(string_0, string_1, cultureInfo_0, out dateTimeOffset_0))
			{
				return true;
			}
		}
		dateTimeOffset_0 = default(DateTimeOffset);
		return false;
	}

	// Token: 0x06000A31 RID: 2609 RVA: 0x00059248 File Offset: 0x00057448
	private static bool Method2125(GStruct33 gstruct33_0, out long long_0, out TimeSpan timeSpan_0, out DateTimeKind dateTimeKind_0)
	{
		dateTimeKind_0 = DateTimeKind.Utc;
		int num = gstruct33_0.IndexOf('+', 7, gstruct33_0.GetNumber9360_11933() - 8);
		if (num == -1)
		{
			num = gstruct33_0.IndexOf('-', 7, gstruct33_0.GetNumber9360_11933() - 8);
		}
		if (num != -1)
		{
			dateTimeKind_0 = DateTimeKind.Local;
			if (!GClass125.Method2130(gstruct33_0, num + gstruct33_0.GetNumber9359_11932(), out timeSpan_0))
			{
				long_0 = 0L;
				return false;
			}
		}
		else
		{
			timeSpan_0 = TimeSpan.Zero;
			num = gstruct33_0.GetNumber9360_11933() - 2;
		}
		return GClass111.Method1506(gstruct33_0.GetCharArray9358_11931(), 6 + gstruct33_0.GetNumber9359_11932(), num - 6, out long_0) == (GEnum37)1;
	}

	// Token: 0x06000A32 RID: 2610 RVA: 0x000592DC File Offset: 0x000574DC
	private static bool Method2126(GStruct33 gstruct33_0, GEnum16 genum16_0, out DateTime dateTime_0)
	{
		long long_;
		TimeSpan timeSpan;
		DateTimeKind dateTimeKind;
		if (!GClass125.Method2125(gstruct33_0, out long_, out timeSpan, out dateTimeKind))
		{
			dateTime_0 = default(DateTime);
			return false;
		}
		DateTime dateTime = GClass125.Method2117(long_);
		if (dateTimeKind != DateTimeKind.Unspecified)
		{
			if (dateTimeKind != DateTimeKind.Local)
			{
				dateTime_0 = dateTime;
			}
			else
			{
				dateTime_0 = dateTime.ToLocalTime();
			}
		}
		else
		{
			dateTime_0 = DateTime.SpecifyKind(dateTime.ToLocalTime(), DateTimeKind.Unspecified);
		}
		dateTime_0 = GClass125.Method2108(dateTime_0, genum16_0);
		return true;
	}

	// Token: 0x06000A33 RID: 2611 RVA: 0x0005934C File Offset: 0x0005754C
	private static bool Method2127(string string_0, GEnum16 genum16_0, string string_1, CultureInfo cultureInfo_0, out DateTime dateTime_0)
	{
		DateTime dateTime;
		if (DateTime.TryParseExact(string_0, string_1, cultureInfo_0, DateTimeStyles.RoundtripKind, out dateTime))
		{
			dateTime = GClass125.Method2108(dateTime, genum16_0);
			dateTime_0 = dateTime;
			return true;
		}
		dateTime_0 = default(DateTime);
		return false;
	}

	// Token: 0x06000A34 RID: 2612 RVA: 0x00059388 File Offset: 0x00057588
	private static bool Method2128(GStruct33 gstruct33_0, out DateTimeOffset dateTimeOffset_0)
	{
		long long_;
		TimeSpan timeSpan;
		DateTimeKind dateTimeKind;
		if (!GClass125.Method2125(gstruct33_0, out long_, out timeSpan, out dateTimeKind))
		{
			dateTimeOffset_0 = default(DateTime);
			return false;
		}
		dateTimeOffset_0 = new DateTimeOffset(GClass125.Method2117(long_).Add(timeSpan).Ticks, timeSpan);
		return true;
	}

	// Token: 0x06000A35 RID: 2613 RVA: 0x000593E0 File Offset: 0x000575E0
	private static bool Method2129(string string_0, string string_1, CultureInfo cultureInfo_0, out DateTimeOffset dateTimeOffset_0)
	{
		DateTimeOffset dateTimeOffset;
		if (DateTimeOffset.TryParseExact(string_0, string_1, cultureInfo_0, DateTimeStyles.RoundtripKind, out dateTimeOffset))
		{
			dateTimeOffset_0 = dateTimeOffset;
			return true;
		}
		dateTimeOffset_0 = default(DateTimeOffset);
		return false;
	}

	// Token: 0x06000A36 RID: 2614 RVA: 0x00059410 File Offset: 0x00057610
	private static bool Method2130(GStruct33 gstruct33_0, int int_0, out TimeSpan timeSpan_0)
	{
		bool flag = gstruct33_0[int_0] == '-';
		int num;
		if (GClass111.Method1505(gstruct33_0.GetCharArray9358_11931(), int_0 + 1, 2, out num) != (GEnum37)1)
		{
			timeSpan_0 = default(TimeSpan);
			return false;
		}
		int num2 = 0;
		if (gstruct33_0.GetNumber9360_11933() - int_0 > 5 && GClass111.Method1505(gstruct33_0.GetCharArray9358_11931(), int_0 + 3, 2, out num2) != (GEnum37)1)
		{
			timeSpan_0 = default(TimeSpan);
			return false;
		}
		timeSpan_0 = TimeSpan.FromHours((double)num) + TimeSpan.FromMinutes((double)num2);
		if (flag)
		{
			timeSpan_0 = timeSpan_0.Negate();
		}
		return true;
	}

	// Token: 0x06000A37 RID: 2615 RVA: 0x000594A0 File Offset: 0x000576A0
	internal static void Method2131(TextWriter textWriter_0, DateTime dateTime_0, GEnum14 genum14_0, [GAttribute17(2)] string string_0, CultureInfo cultureInfo_0)
	{
		if (GClass164.Method6824(string_0))
		{
			char[] array = new char[64];
			int count = GClass125.Method2131(array, 0, dateTime_0, null, dateTime_0.Kind, genum14_0);
			textWriter_0.Write(array, 0, count);
			return;
		}
		textWriter_0.Write(dateTime_0.ToString(string_0, cultureInfo_0));
	}

	// Token: 0x06000A38 RID: 2616 RVA: 0x000594F4 File Offset: 0x000576F4
	internal static int Method2131(char[] char_0, int int_0, DateTime dateTime_0, TimeSpan? nullable_0, DateTimeKind dateTimeKind_0, GEnum14 genum14_0)
	{
		int num2;
		if (genum14_0 == (GEnum14)1)
		{
			TimeSpan timeSpan_ = nullable_0 ?? dateTime_0.Method2106();
			long num = GClass125.Method2113(dateTime_0, timeSpan_);
			"\\/Date(".CopyTo(0, char_0, int_0, 7);
			num2 = int_0 + 7;
			string text = num.ToString(CultureInfo.InvariantCulture);
			text.CopyTo(0, char_0, num2, text.Length);
			num2 += text.Length;
			if (dateTimeKind_0 != DateTimeKind.Unspecified)
			{
				if (dateTimeKind_0 == DateTimeKind.Local)
				{
					num2 = GClass125.Method2135(char_0, num2, timeSpan_, genum14_0);
				}
			}
			else if (dateTime_0 != DateTime.MaxValue && dateTime_0 != DateTime.MinValue)
			{
				num2 = GClass125.Method2135(char_0, num2, timeSpan_, genum14_0);
			}
			")\\/".CopyTo(0, char_0, num2, 3);
			num2 += 3;
		}
		else
		{
			num2 = GClass125.Method2133(char_0, int_0, dateTime_0);
			if (dateTimeKind_0 != DateTimeKind.Utc)
			{
				if (dateTimeKind_0 == DateTimeKind.Local)
				{
					num2 = GClass125.Method2135(char_0, num2, nullable_0 ?? dateTime_0.Method2106(), genum14_0);
				}
			}
			else
			{
				char_0[num2++] = 'Z';
			}
		}
		return num2;
	}

	// Token: 0x06000A39 RID: 2617 RVA: 0x000595FC File Offset: 0x000577FC
	internal static int Method2133(char[] char_0, int int_0, DateTime dateTime_0)
	{
		int num = 19;
		int int_;
		int int_2;
		int int_3;
		GClass125.Method2137(dateTime_0, out int_, out int_2, out int_3);
		GClass125.Method2134(char_0, int_0, int_, 4);
		char_0[int_0 + 4] = '-';
		GClass125.Method2134(char_0, int_0 + 5, int_2, 2);
		char_0[int_0 + 7] = '-';
		GClass125.Method2134(char_0, int_0 + 8, int_3, 2);
		char_0[int_0 + 10] = 'T';
		GClass125.Method2134(char_0, int_0 + 11, dateTime_0.Hour, 2);
		char_0[int_0 + 13] = ':';
		GClass125.Method2134(char_0, int_0 + 14, dateTime_0.Minute, 2);
		char_0[int_0 + 16] = ':';
		GClass125.Method2134(char_0, int_0 + 17, dateTime_0.Second, 2);
		int num2 = (int)(dateTime_0.Ticks % 10000000L);
		if (num2 != 0)
		{
			int num3 = 7;
			while (num2 % 10 == 0)
			{
				num3--;
				num2 /= 10;
			}
			char_0[int_0 + 19] = '.';
			GClass125.Method2134(char_0, int_0 + 20, num2, num3);
			num += num3 + 1;
		}
		return int_0 + num;
	}

	// Token: 0x06000A3A RID: 2618 RVA: 0x0000CC95 File Offset: 0x0000AE95
	private static void Method2134(char[] char_0, int int_0, int int_1, int int_2)
	{
		while (int_2-- != 0)
		{
			char_0[int_0 + int_2] = (char)(int_1 % 10 + 48);
			int_1 /= 10;
		}
	}

	// Token: 0x06000A3B RID: 2619 RVA: 0x000596E4 File Offset: 0x000578E4
	internal static int Method2135(char[] char_0, int int_0, TimeSpan timeSpan_0, GEnum14 genum14_0)
	{
		char_0[int_0++] = ((timeSpan_0.Ticks >= 0L) ? '+' : '-');
		int int_ = Math.Abs(timeSpan_0.Hours);
		GClass125.Method2134(char_0, int_0, int_, 2);
		int_0 += 2;
		if (genum14_0 == (GEnum14)0)
		{
			char_0[int_0++] = ':';
		}
		int int_2 = Math.Abs(timeSpan_0.Minutes);
		GClass125.Method2134(char_0, int_0, int_2, 2);
		int_0 += 2;
		return int_0;
	}

	// Token: 0x06000A3C RID: 2620 RVA: 0x00059758 File Offset: 0x00057958
	internal static void Method2136(TextWriter textWriter_0, DateTimeOffset dateTimeOffset_0, GEnum14 genum14_0, [GAttribute17(2)] string string_0, CultureInfo cultureInfo_0)
	{
		if (GClass164.Method6824(string_0))
		{
			char[] array = new char[64];
			int count = GClass125.Method2131(array, 0, (genum14_0 == (GEnum14)0) ? dateTimeOffset_0.DateTime : dateTimeOffset_0.UtcDateTime, new TimeSpan?(dateTimeOffset_0.Offset), DateTimeKind.Local, genum14_0);
			textWriter_0.Write(array, 0, count);
			return;
		}
		textWriter_0.Write(dateTimeOffset_0.ToString(string_0, cultureInfo_0));
	}

	// Token: 0x06000A3D RID: 2621 RVA: 0x000597B8 File Offset: 0x000579B8
	private static void Method2137(DateTime dateTime_0, out int int_0, out int int_1, out int int_2)
	{
		int i = (int)(dateTime_0.Ticks / 864000000000L);
		int num = i / 146097;
		i -= num * 146097;
		int num2 = i / 36524;
		if (num2 == 4)
		{
			num2 = 3;
		}
		i -= num2 * 36524;
		int num3 = i / 1461;
		i -= num3 * 1461;
		int num4 = i / 365;
		if (num4 == 4)
		{
			num4 = 3;
		}
		int_0 = num * 400 + num2 * 100 + num3 * 4 + num4 + 1;
		i -= num4 * 365;
		int[] array;
		if (num4 == 3)
		{
			if (num3 != 24 || num2 == 3)
			{
				array = GClass125.numberArray2;
				goto IL_9E;
			}
		}
		array = GClass125.numberArray;
		IL_9E:
		int[] array2 = array;
		int num5 = i >> 6;
		while (i >= array2[num5])
		{
			num5++;
		}
		int_1 = num5;
		int_2 = i - array2[num5 - 1] + 1;
	}

	// Token: 0x04000513 RID: 1299
	internal static readonly long number5 = 621355968000000000L;

	// Token: 0x04000514 RID: 1300
	private static readonly int[] numberArray = new int[]
	{
		0,
		31,
		59,
		90,
		120,
		151,
		181,
		212,
		243,
		273,
		304,
		334,
		365
	};

	// Token: 0x04000515 RID: 1301
	private static readonly int[] numberArray2 = new int[]
	{
		0,
		31,
		60,
		91,
		121,
		152,
		182,
		213,
		244,
		274,
		305,
		335,
		366
	};
}
