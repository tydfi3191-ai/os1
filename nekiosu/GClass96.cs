using System;
using System.Globalization;
using System.IO;
using System.Numerics;

// Token: 0x0200010F RID: 271
[GAttribute18(1)]
[GAttribute17(0)]
public sealed class GClass96 : GClass92
{
	// Token: 0x060009C5 RID: 2501 RVA: 0x000574B4 File Offset: 0x000556B4
	public GClass96(GClass92 gclass92_0)
	{
		this.jsonWriter2 = gclass92_0;
		this.stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		this.stringWriter.Write("Serialized JSON: " + Environment.NewLine);
		this.jsonTextWriter = new GClass94(this.stringWriter);
		this.jsonTextWriter.SetFormatting((GEnum20)1);
		this.jsonTextWriter.SetCulture(gclass92_0.GetCulture());
		this.jsonTextWriter.SetDateFormatHandling(gclass92_0.GetDateFormatHandling());
		this.jsonTextWriter.DateFormatString = gclass92_0.DateFormatString;
		this.jsonTextWriter.SetDateTimeZoneHandling(gclass92_0.GetDateTimeZoneHandling());
		this.jsonTextWriter.SetFloatFormatHandling(gclass92_0.GetFloatFormatHandling());
	}

	// Token: 0x060009C6 RID: 2502 RVA: 0x0000C2FC File Offset: 0x0000A4FC
	public string Method12021()
	{
		return this.stringWriter.ToString();
	}

	// Token: 0x060009C7 RID: 2503 RVA: 0x0000C309 File Offset: 0x0000A509
	public override void WriteValue(decimal decimal_0)
	{
		this.jsonTextWriter.WriteValue(decimal_0);
		this.jsonWriter2.WriteValue(decimal_0);
		base.WriteValue(decimal_0);
	}

	// Token: 0x060009C8 RID: 2504 RVA: 0x0000C32A File Offset: 0x0000A52A
	public override void WriteValue(decimal? nullable_0)
	{
		this.jsonTextWriter.WriteValue(nullable_0);
		this.jsonWriter2.WriteValue(nullable_0);
		if (nullable_0 != null)
		{
			base.WriteValue(nullable_0.GetValueOrDefault());
			return;
		}
		base.WriteUndefined();
	}

	// Token: 0x060009C9 RID: 2505 RVA: 0x0000C361 File Offset: 0x0000A561
	public override void WriteValue(bool bool_0)
	{
		this.jsonTextWriter.WriteValue(bool_0);
		this.jsonWriter2.WriteValue(bool_0);
		base.WriteValue(bool_0);
	}

	// Token: 0x060009CA RID: 2506 RVA: 0x0000C382 File Offset: 0x0000A582
	public override void WriteValue(bool? nullable_0)
	{
		this.jsonTextWriter.WriteValue(nullable_0);
		this.jsonWriter2.WriteValue(nullable_0);
		if (nullable_0 != null)
		{
			base.WriteValue(nullable_0.GetValueOrDefault());
			return;
		}
		base.WriteUndefined();
	}

	// Token: 0x060009CB RID: 2507 RVA: 0x0000C3B9 File Offset: 0x0000A5B9
	public override void WriteValue(byte byte_0)
	{
		this.jsonTextWriter.WriteValue(byte_0);
		this.jsonWriter2.WriteValue(byte_0);
		base.WriteValue(byte_0);
	}

	// Token: 0x060009CC RID: 2508 RVA: 0x0000C3DA File Offset: 0x0000A5DA
	public override void WriteValue(byte? nullable_0)
	{
		this.jsonTextWriter.WriteValue(nullable_0);
		this.jsonWriter2.WriteValue(nullable_0);
		if (nullable_0 != null)
		{
			base.WriteValue(nullable_0.GetValueOrDefault());
			return;
		}
		base.WriteUndefined();
	}

	// Token: 0x060009CD RID: 2509 RVA: 0x0000C411 File Offset: 0x0000A611
	public override void WriteValue(char char_0)
	{
		this.jsonTextWriter.WriteValue(char_0);
		this.jsonWriter2.WriteValue(char_0);
		base.WriteValue(char_0);
	}

	// Token: 0x060009CE RID: 2510 RVA: 0x0000C432 File Offset: 0x0000A632
	public override void WriteValue(char? nullable_0)
	{
		this.jsonTextWriter.WriteValue(nullable_0);
		this.jsonWriter2.WriteValue(nullable_0);
		if (nullable_0 != null)
		{
			base.WriteValue(nullable_0.GetValueOrDefault());
			return;
		}
		base.WriteUndefined();
	}

	// Token: 0x060009CF RID: 2511 RVA: 0x0000C469 File Offset: 0x0000A669
	[GAttribute18(2)]
	public override void WriteValue(byte[] byte_0)
	{
		this.jsonTextWriter.WriteValue(byte_0);
		this.jsonWriter2.WriteValue(byte_0);
		if (byte_0 == null)
		{
			base.WriteUndefined();
			return;
		}
		base.WriteValue(byte_0);
	}

	// Token: 0x060009D0 RID: 2512 RVA: 0x0000C494 File Offset: 0x0000A694
	public override void WriteValue(DateTime dateTime_0)
	{
		this.jsonTextWriter.WriteValue(dateTime_0);
		this.jsonWriter2.WriteValue(dateTime_0);
		base.WriteValue(dateTime_0);
	}

	// Token: 0x060009D1 RID: 2513 RVA: 0x0000C4B5 File Offset: 0x0000A6B5
	public override void WriteValue(DateTime? nullable_0)
	{
		this.jsonTextWriter.WriteValue(nullable_0);
		this.jsonWriter2.WriteValue(nullable_0);
		if (nullable_0 != null)
		{
			base.WriteValue(nullable_0.GetValueOrDefault());
			return;
		}
		base.WriteUndefined();
	}

	// Token: 0x060009D2 RID: 2514 RVA: 0x0000C4EC File Offset: 0x0000A6EC
	public override void WriteValue(DateTimeOffset dateTimeOffset_0)
	{
		this.jsonTextWriter.WriteValue(dateTimeOffset_0);
		this.jsonWriter2.WriteValue(dateTimeOffset_0);
		base.WriteValue(dateTimeOffset_0);
	}

	// Token: 0x060009D3 RID: 2515 RVA: 0x0000C50D File Offset: 0x0000A70D
	public override void WriteValue(DateTimeOffset? nullable_0)
	{
		this.jsonTextWriter.WriteValue(nullable_0);
		this.jsonWriter2.WriteValue(nullable_0);
		if (nullable_0 != null)
		{
			base.WriteValue(nullable_0.GetValueOrDefault());
			return;
		}
		base.WriteUndefined();
	}

	// Token: 0x060009D4 RID: 2516 RVA: 0x0000C544 File Offset: 0x0000A744
	public override void WriteValue(double double_0)
	{
		this.jsonTextWriter.WriteValue(double_0);
		this.jsonWriter2.WriteValue(double_0);
		base.WriteValue(double_0);
	}

	// Token: 0x060009D5 RID: 2517 RVA: 0x0000C565 File Offset: 0x0000A765
	public override void WriteValue(double? nullable_0)
	{
		this.jsonTextWriter.WriteValue(nullable_0);
		this.jsonWriter2.WriteValue(nullable_0);
		if (nullable_0 != null)
		{
			base.WriteValue(nullable_0.GetValueOrDefault());
			return;
		}
		base.WriteUndefined();
	}

	// Token: 0x060009D6 RID: 2518 RVA: 0x0000C59C File Offset: 0x0000A79C
	public override void WriteUndefined()
	{
		this.jsonTextWriter.WriteUndefined();
		this.jsonWriter2.WriteUndefined();
		base.WriteUndefined();
	}

	// Token: 0x060009D7 RID: 2519 RVA: 0x0000C5BA File Offset: 0x0000A7BA
	public override void WriteNull()
	{
		this.jsonTextWriter.WriteNull();
		this.jsonWriter2.WriteNull();
		base.WriteUndefined();
	}

	// Token: 0x060009D8 RID: 2520 RVA: 0x0000C5D8 File Offset: 0x0000A7D8
	public override void WriteValue(float float_0)
	{
		this.jsonTextWriter.WriteValue(float_0);
		this.jsonWriter2.WriteValue(float_0);
		base.WriteValue(float_0);
	}

	// Token: 0x060009D9 RID: 2521 RVA: 0x0000C5F9 File Offset: 0x0000A7F9
	public override void WriteValue(float? nullable_0)
	{
		this.jsonTextWriter.WriteValue(nullable_0);
		this.jsonWriter2.WriteValue(nullable_0);
		if (nullable_0 != null)
		{
			base.WriteValue(nullable_0.GetValueOrDefault());
			return;
		}
		base.WriteUndefined();
	}

	// Token: 0x060009DA RID: 2522 RVA: 0x0000C630 File Offset: 0x0000A830
	public override void WriteValue(Guid guid_0)
	{
		this.jsonTextWriter.WriteValue(guid_0);
		this.jsonWriter2.WriteValue(guid_0);
		base.WriteValue(guid_0);
	}

	// Token: 0x060009DB RID: 2523 RVA: 0x0000C651 File Offset: 0x0000A851
	public override void WriteValue(Guid? nullable_0)
	{
		this.jsonTextWriter.WriteValue(nullable_0);
		this.jsonWriter2.WriteValue(nullable_0);
		if (nullable_0 != null)
		{
			base.WriteValue(nullable_0.GetValueOrDefault());
			return;
		}
		base.WriteUndefined();
	}

	// Token: 0x060009DC RID: 2524 RVA: 0x0000C688 File Offset: 0x0000A888
	public override void WriteValue(int int_0)
	{
		this.jsonTextWriter.WriteValue(int_0);
		this.jsonWriter2.WriteValue(int_0);
		base.WriteValue(int_0);
	}

	// Token: 0x060009DD RID: 2525 RVA: 0x0000C6A9 File Offset: 0x0000A8A9
	public override void WriteValue(int? nullable_0)
	{
		this.jsonTextWriter.WriteValue(nullable_0);
		this.jsonWriter2.WriteValue(nullable_0);
		if (nullable_0 != null)
		{
			base.WriteValue(nullable_0.GetValueOrDefault());
			return;
		}
		base.WriteUndefined();
	}

	// Token: 0x060009DE RID: 2526 RVA: 0x0000C6E0 File Offset: 0x0000A8E0
	public override void WriteValue(long long_0)
	{
		this.jsonTextWriter.WriteValue(long_0);
		this.jsonWriter2.WriteValue(long_0);
		base.WriteValue(long_0);
	}

	// Token: 0x060009DF RID: 2527 RVA: 0x0000C701 File Offset: 0x0000A901
	public override void WriteValue(long? nullable_0)
	{
		this.jsonTextWriter.WriteValue(nullable_0);
		this.jsonWriter2.WriteValue(nullable_0);
		if (nullable_0 != null)
		{
			base.WriteValue(nullable_0.GetValueOrDefault());
			return;
		}
		base.WriteUndefined();
	}

	// Token: 0x060009E0 RID: 2528 RVA: 0x0005756C File Offset: 0x0005576C
	[GAttribute18(2)]
	public override void WriteValue(object object_0)
	{
		if (object_0 is BigInteger)
		{
			this.jsonTextWriter.WriteValue(object_0);
			this.jsonWriter2.WriteValue(object_0);
			base.Method7425(GEnum108.Integer);
			return;
		}
		this.jsonTextWriter.WriteValue(object_0);
		this.jsonWriter2.WriteValue(object_0);
		if (object_0 == null)
		{
			base.WriteUndefined();
			return;
		}
		base.Method7425(GEnum108.String);
	}

	// Token: 0x060009E1 RID: 2529 RVA: 0x0000C738 File Offset: 0x0000A938
	public override void WriteValue(sbyte sbyte_0)
	{
		this.jsonTextWriter.WriteValue(sbyte_0);
		this.jsonWriter2.WriteValue(sbyte_0);
		base.WriteValue(sbyte_0);
	}

	// Token: 0x060009E2 RID: 2530 RVA: 0x0000C759 File Offset: 0x0000A959
	public override void WriteValue(sbyte? nullable_0)
	{
		this.jsonTextWriter.WriteValue(nullable_0);
		this.jsonWriter2.WriteValue(nullable_0);
		if (nullable_0 != null)
		{
			base.WriteValue(nullable_0.GetValueOrDefault());
			return;
		}
		base.WriteUndefined();
	}

	// Token: 0x060009E3 RID: 2531 RVA: 0x0000C790 File Offset: 0x0000A990
	public override void WriteValue(short short_0)
	{
		this.jsonTextWriter.WriteValue(short_0);
		this.jsonWriter2.WriteValue(short_0);
		base.WriteValue(short_0);
	}

	// Token: 0x060009E4 RID: 2532 RVA: 0x0000C7B1 File Offset: 0x0000A9B1
	public override void WriteValue(short? nullable_0)
	{
		this.jsonTextWriter.WriteValue(nullable_0);
		this.jsonWriter2.WriteValue(nullable_0);
		if (nullable_0 != null)
		{
			base.WriteValue(nullable_0.GetValueOrDefault());
			return;
		}
		base.WriteUndefined();
	}

	// Token: 0x060009E5 RID: 2533 RVA: 0x0000C7E8 File Offset: 0x0000A9E8
	[GAttribute18(2)]
	public override void WriteValue(string string_0)
	{
		this.jsonTextWriter.WriteValue(string_0);
		this.jsonWriter2.WriteValue(string_0);
		base.WriteValue(string_0);
	}

	// Token: 0x060009E6 RID: 2534 RVA: 0x0000C809 File Offset: 0x0000AA09
	public override void WriteValue(TimeSpan timeSpan_0)
	{
		this.jsonTextWriter.WriteValue(timeSpan_0);
		this.jsonWriter2.WriteValue(timeSpan_0);
		base.WriteValue(timeSpan_0);
	}

	// Token: 0x060009E7 RID: 2535 RVA: 0x0000C82A File Offset: 0x0000AA2A
	public override void WriteValue(TimeSpan? nullable_0)
	{
		this.jsonTextWriter.WriteValue(nullable_0);
		this.jsonWriter2.WriteValue(nullable_0);
		if (nullable_0 != null)
		{
			base.WriteValue(nullable_0.GetValueOrDefault());
			return;
		}
		base.WriteUndefined();
	}

	// Token: 0x060009E8 RID: 2536 RVA: 0x0000C861 File Offset: 0x0000AA61
	public override void WriteValue(uint uint_0)
	{
		this.jsonTextWriter.WriteValue(uint_0);
		this.jsonWriter2.WriteValue(uint_0);
		base.WriteValue(uint_0);
	}

	// Token: 0x060009E9 RID: 2537 RVA: 0x0000C882 File Offset: 0x0000AA82
	public override void WriteValue(uint? nullable_0)
	{
		this.jsonTextWriter.WriteValue(nullable_0);
		this.jsonWriter2.WriteValue(nullable_0);
		if (nullable_0 != null)
		{
			base.WriteValue(nullable_0.GetValueOrDefault());
			return;
		}
		base.WriteUndefined();
	}

	// Token: 0x060009EA RID: 2538 RVA: 0x0000C8B9 File Offset: 0x0000AAB9
	public override void WriteValue(ulong ulong_0)
	{
		this.jsonTextWriter.WriteValue(ulong_0);
		this.jsonWriter2.WriteValue(ulong_0);
		base.WriteValue(ulong_0);
	}

	// Token: 0x060009EB RID: 2539 RVA: 0x0000C8DA File Offset: 0x0000AADA
	public override void WriteValue(ulong? nullable_0)
	{
		this.jsonTextWriter.WriteValue(nullable_0);
		this.jsonWriter2.WriteValue(nullable_0);
		if (nullable_0 != null)
		{
			base.WriteValue(nullable_0.GetValueOrDefault());
			return;
		}
		base.WriteUndefined();
	}

	// Token: 0x060009EC RID: 2540 RVA: 0x0000C911 File Offset: 0x0000AB11
	[GAttribute18(2)]
	public override void WriteValue(Uri uri_0)
	{
		this.jsonTextWriter.WriteValue(uri_0);
		this.jsonWriter2.WriteValue(uri_0);
		if (uri_0 == null)
		{
			base.WriteUndefined();
			return;
		}
		base.WriteValue(uri_0);
	}

	// Token: 0x060009ED RID: 2541 RVA: 0x0000C942 File Offset: 0x0000AB42
	public override void WriteValue(ushort ushort_0)
	{
		this.jsonTextWriter.WriteValue(ushort_0);
		this.jsonWriter2.WriteValue(ushort_0);
		base.WriteValue(ushort_0);
	}

	// Token: 0x060009EE RID: 2542 RVA: 0x0000C963 File Offset: 0x0000AB63
	public override void WriteValue(ushort? nullable_0)
	{
		this.jsonTextWriter.WriteValue(nullable_0);
		this.jsonWriter2.WriteValue(nullable_0);
		if (nullable_0 != null)
		{
			base.WriteValue(nullable_0.GetValueOrDefault());
			return;
		}
		base.WriteUndefined();
	}

	// Token: 0x060009EF RID: 2543 RVA: 0x0000C99A File Offset: 0x0000AB9A
	public override void WriteWhitespace(string string_0)
	{
		this.jsonTextWriter.WriteWhitespace(string_0);
		this.jsonWriter2.WriteWhitespace(string_0);
		base.WriteWhitespace(string_0);
	}

	// Token: 0x060009F0 RID: 2544 RVA: 0x0000C9BB File Offset: 0x0000ABBB
	[GAttribute18(2)]
	public override void WriteComment(string string_0)
	{
		this.jsonTextWriter.WriteComment(string_0);
		this.jsonWriter2.WriteComment(string_0);
		base.WriteComment(string_0);
	}

	// Token: 0x060009F1 RID: 2545 RVA: 0x0000C9DC File Offset: 0x0000ABDC
	public override void WriteStartArray()
	{
		this.jsonTextWriter.WriteStartArray();
		this.jsonWriter2.WriteStartArray();
		base.WriteStartArray();
	}

	// Token: 0x060009F2 RID: 2546 RVA: 0x0000C9FA File Offset: 0x0000ABFA
	public override void WriteEndArray()
	{
		this.jsonTextWriter.WriteEndArray();
		this.jsonWriter2.WriteEndArray();
		base.WriteEndArray();
	}

	// Token: 0x060009F3 RID: 2547 RVA: 0x0000CA18 File Offset: 0x0000AC18
	public override void WriteStartConstructor(string string_0)
	{
		this.jsonTextWriter.WriteStartConstructor(string_0);
		this.jsonWriter2.WriteStartConstructor(string_0);
		base.WriteStartConstructor(string_0);
	}

	// Token: 0x060009F4 RID: 2548 RVA: 0x0000CA39 File Offset: 0x0000AC39
	public override void WriteEndConstructor()
	{
		this.jsonTextWriter.WriteEndConstructor();
		this.jsonWriter2.WriteEndConstructor();
		base.WriteEndConstructor();
	}

	// Token: 0x060009F5 RID: 2549 RVA: 0x0000CA57 File Offset: 0x0000AC57
	public override void WritePropertyName(string string_0)
	{
		this.jsonTextWriter.WritePropertyName(string_0);
		this.jsonWriter2.WritePropertyName(string_0);
		base.WritePropertyName(string_0);
	}

	// Token: 0x060009F6 RID: 2550 RVA: 0x0000CA78 File Offset: 0x0000AC78
	public override void WritePropertyName(string string_0, bool bool_0)
	{
		this.jsonTextWriter.WritePropertyName(string_0, bool_0);
		this.jsonWriter2.WritePropertyName(string_0, bool_0);
		base.WritePropertyName(string_0);
	}

	// Token: 0x060009F7 RID: 2551 RVA: 0x0000CA9B File Offset: 0x0000AC9B
	public override void WriteStartObject()
	{
		this.jsonTextWriter.WriteStartObject();
		this.jsonWriter2.WriteStartObject();
		base.WriteStartObject();
	}

	// Token: 0x060009F8 RID: 2552 RVA: 0x0000CAB9 File Offset: 0x0000ACB9
	public override void WriteEndObject()
	{
		this.jsonTextWriter.WriteEndObject();
		this.jsonWriter2.WriteEndObject();
		base.WriteEndObject();
	}

	// Token: 0x060009F9 RID: 2553 RVA: 0x0000CAD7 File Offset: 0x0000ACD7
	[GAttribute18(2)]
	public override void WriteRawValue(string string_0)
	{
		this.jsonTextWriter.WriteRawValue(string_0);
		this.jsonWriter2.WriteRawValue(string_0);
		base.Method7425(GEnum108.Undefined);
	}

	// Token: 0x060009FA RID: 2554 RVA: 0x0000CAF9 File Offset: 0x0000ACF9
	[GAttribute18(2)]
	public override void WriteRaw(string string_0)
	{
		this.jsonTextWriter.WriteRaw(string_0);
		this.jsonWriter2.WriteRaw(string_0);
		base.WriteRaw(string_0);
	}

	// Token: 0x060009FB RID: 2555 RVA: 0x0000CB1A File Offset: 0x0000AD1A
	public override void Close()
	{
		this.jsonTextWriter.Close();
		this.jsonWriter2.Close();
		base.Close();
	}

	// Token: 0x060009FC RID: 2556 RVA: 0x0000CB38 File Offset: 0x0000AD38
	public override void Flush()
	{
		this.jsonTextWriter.Flush();
		this.jsonWriter2.Flush();
	}

	// Token: 0x04000506 RID: 1286
	private readonly GClass92 jsonWriter2;

	// Token: 0x04000507 RID: 1287
	private readonly GClass94 jsonTextWriter;

	// Token: 0x04000508 RID: 1288
	private readonly StringWriter stringWriter;
}
