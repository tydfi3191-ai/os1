using System;
using System.Globalization;
using System.Numerics;
using System.Runtime.InteropServices;

// Token: 0x020000EE RID: 238
[GAttribute18(2)]
[ComVisible(false)]
[GAttribute17(0)]
public sealed class GClass95 : GClass92
{
	// Token: 0x06000829 RID: 2089 RVA: 0x0000B17B File Offset: 0x0000937B
	[GAttribute18(1)]
	public GClass95(GClass496 gclass496_0)
	{
		GClass228.Method12216(gclass496_0, "container");
		this.jContainer2 = gclass496_0;
		this.jContainer3 = gclass496_0;
	}

	// Token: 0x0600082A RID: 2090 RVA: 0x0000B19C File Offset: 0x0000939C
	public GClass95()
	{
	}

	// Token: 0x0600082B RID: 2091 RVA: 0x0000B1A4 File Offset: 0x000093A4
	public GClass495 GetJToken9349_11874()
	{
		return this.jToken2;
	}

	// Token: 0x0600082C RID: 2092 RVA: 0x0000B1AC File Offset: 0x000093AC
	public GClass495 Method11875()
	{
		if (this.jContainer2 != null)
		{
			return this.jContainer2;
		}
		return this.jValue2;
	}

	// Token: 0x0600082D RID: 2093 RVA: 0x00006E54 File Offset: 0x00005054
	public override void Flush()
	{
	}

	// Token: 0x0600082E RID: 2094 RVA: 0x0000B1C3 File Offset: 0x000093C3
	public override void Close()
	{
		base.Close();
	}

	// Token: 0x0600082F RID: 2095 RVA: 0x0000B1CB File Offset: 0x000093CB
	public override void WriteStartObject()
	{
		base.WriteStartObject();
		this.Method11879(new GClass499());
	}

	// Token: 0x06000830 RID: 2096 RVA: 0x0000B1DE File Offset: 0x000093DE
	[GAttribute18(1)]
	private void Method11879(GClass496 gclass496_0)
	{
		if (this.jContainer3 == null)
		{
			this.jContainer2 = gclass496_0;
		}
		else
		{
			this.jContainer3.Method7258(gclass496_0);
		}
		this.jContainer3 = gclass496_0;
		this.jToken2 = gclass496_0;
	}

	// Token: 0x06000831 RID: 2097 RVA: 0x00050278 File Offset: 0x0004E478
	private void Method11880()
	{
		this.jToken2 = this.jContainer3;
		this.jContainer3 = this.jContainer3.Parent;
		if (this.jContainer3 != null && this.jContainer3.Type == GEnum49.Property)
		{
			this.jContainer3 = this.jContainer3.Parent;
		}
	}

	// Token: 0x06000832 RID: 2098 RVA: 0x0000B20B File Offset: 0x0000940B
	public override void WriteStartArray()
	{
		base.WriteStartArray();
		this.Method11879(new GClass497());
	}

	// Token: 0x06000833 RID: 2099 RVA: 0x0000B21E File Offset: 0x0000941E
	[GAttribute18(1)]
	public override void WriteStartConstructor(string string_0)
	{
		base.WriteStartConstructor(string_0);
		this.Method11879(new GClass498(string_0));
	}

	// Token: 0x06000834 RID: 2100 RVA: 0x0000B233 File Offset: 0x00009433
	protected override void WriteEnd(GEnum108 genum108_0)
	{
		this.Method11880();
	}

	// Token: 0x06000835 RID: 2101 RVA: 0x0000B23B File Offset: 0x0000943B
	[GAttribute18(1)]
	public override void WritePropertyName(string string_0)
	{
		GClass499 gclass = this.jContainer3 as GClass499;
		if (gclass != null)
		{
			gclass.Remove(string_0);
		}
		this.Method11879(new GClass500(string_0));
		base.WritePropertyName(string_0);
	}

	// Token: 0x06000836 RID: 2102 RVA: 0x0000B268 File Offset: 0x00009468
	private void Method11885(object object_0, GEnum49 genum49_0, GEnum108 genum108_0)
	{
		this.Method11886(new GClass501(object_0, genum49_0), genum108_0);
	}

	// Token: 0x06000837 RID: 2103 RVA: 0x000502CC File Offset: 0x0004E4CC
	internal void Method11886(GClass501 gclass501_0, GEnum108 genum108_0)
	{
		if (this.jContainer3 != null)
		{
			if (this.jContainer3.Method7257(gclass501_0))
			{
				this.jToken2 = this.jContainer3.Last;
				if (this.jContainer3.Type == GEnum49.Property)
				{
					this.jContainer3 = this.jContainer3.Parent;
					return;
				}
			}
		}
		else
		{
			this.jValue2 = (gclass501_0 ?? GClass501.CreateNull());
			this.jToken2 = this.jValue2;
		}
	}

	// Token: 0x06000838 RID: 2104 RVA: 0x0000B278 File Offset: 0x00009478
	public override void WriteValue(object object_0)
	{
		if (object_0 is BigInteger)
		{
			base.Method7425(GEnum108.Integer);
			this.Method11885(object_0, GEnum49.Integer, GEnum108.Integer);
			return;
		}
		base.WriteValue(object_0);
	}

	// Token: 0x06000839 RID: 2105 RVA: 0x0000B29A File Offset: 0x0000949A
	public override void WriteNull()
	{
		base.WriteNull();
		this.Method11886(GClass501.CreateNull(), GEnum108.Null);
	}

	// Token: 0x0600083A RID: 2106 RVA: 0x0000B2AF File Offset: 0x000094AF
	public override void WriteUndefined()
	{
		base.WriteUndefined();
		this.Method11886(GClass501.CreateUndefined(), GEnum108.Undefined);
	}

	// Token: 0x0600083B RID: 2107 RVA: 0x0000B2C4 File Offset: 0x000094C4
	public override void WriteRaw(string string_0)
	{
		base.WriteRaw(string_0);
		this.Method11886(new GClass502(string_0), GEnum108.Raw);
	}

	// Token: 0x0600083C RID: 2108 RVA: 0x0000B2DA File Offset: 0x000094DA
	public override void WriteComment(string string_0)
	{
		base.WriteComment(string_0);
		this.Method11886(GClass501.CreateComment(string_0), GEnum108.Comment);
	}

	// Token: 0x0600083D RID: 2109 RVA: 0x0000B2F0 File Offset: 0x000094F0
	public override void WriteValue(string string_0)
	{
		if (string_0 == null)
		{
			this.WriteNull();
			return;
		}
		base.WriteValue(string_0);
		this.Method11886(new GClass501(string_0), GEnum108.String);
	}

	// Token: 0x0600083E RID: 2110 RVA: 0x0000B311 File Offset: 0x00009511
	public override void WriteValue(int int_0)
	{
		base.WriteValue(int_0);
		this.Method11885(int_0, GEnum49.Integer, GEnum108.Integer);
	}

	// Token: 0x0600083F RID: 2111 RVA: 0x0000B328 File Offset: 0x00009528
	[CLSCompliant(false)]
	public override void WriteValue(uint uint_0)
	{
		base.WriteValue(uint_0);
		this.Method11885(uint_0, GEnum49.Integer, GEnum108.Integer);
	}

	// Token: 0x06000840 RID: 2112 RVA: 0x0000B33F File Offset: 0x0000953F
	public override void WriteValue(long long_0)
	{
		base.WriteValue(long_0);
		this.Method11886(new GClass501(long_0), GEnum108.Integer);
	}

	// Token: 0x06000841 RID: 2113 RVA: 0x0000B355 File Offset: 0x00009555
	[CLSCompliant(false)]
	public override void WriteValue(ulong ulong_0)
	{
		base.WriteValue(ulong_0);
		this.Method11886(new GClass501(ulong_0), GEnum108.Integer);
	}

	// Token: 0x06000842 RID: 2114 RVA: 0x0000B36B File Offset: 0x0000956B
	public override void WriteValue(float float_0)
	{
		base.WriteValue(float_0);
		this.Method11886(new GClass501(float_0), GEnum108.Float);
	}

	// Token: 0x06000843 RID: 2115 RVA: 0x0000B381 File Offset: 0x00009581
	public override void WriteValue(double double_0)
	{
		base.WriteValue(double_0);
		this.Method11886(new GClass501(double_0), GEnum108.Float);
	}

	// Token: 0x06000844 RID: 2116 RVA: 0x0000B397 File Offset: 0x00009597
	public override void WriteValue(bool bool_0)
	{
		base.WriteValue(bool_0);
		this.Method11886(new GClass501(bool_0), GEnum108.Boolean);
	}

	// Token: 0x06000845 RID: 2117 RVA: 0x0000B3AE File Offset: 0x000095AE
	public override void WriteValue(short short_0)
	{
		base.WriteValue(short_0);
		this.Method11885(short_0, GEnum49.Integer, GEnum108.Integer);
	}

	// Token: 0x06000846 RID: 2118 RVA: 0x0000B3C5 File Offset: 0x000095C5
	[CLSCompliant(false)]
	public override void WriteValue(ushort ushort_0)
	{
		base.WriteValue(ushort_0);
		this.Method11885(ushort_0, GEnum49.Integer, GEnum108.Integer);
	}

	// Token: 0x06000847 RID: 2119 RVA: 0x0005033C File Offset: 0x0004E53C
	public override void WriteValue(char char_0)
	{
		base.WriteValue(char_0);
		string string_ = char_0.ToString(CultureInfo.InvariantCulture);
		this.Method11886(new GClass501(string_), GEnum108.String);
	}

	// Token: 0x06000848 RID: 2120 RVA: 0x0000B3DC File Offset: 0x000095DC
	public override void WriteValue(byte byte_0)
	{
		base.WriteValue(byte_0);
		this.Method11885(byte_0, GEnum49.Integer, GEnum108.Integer);
	}

	// Token: 0x06000849 RID: 2121 RVA: 0x0000B3F3 File Offset: 0x000095F3
	[CLSCompliant(false)]
	public override void WriteValue(sbyte sbyte_0)
	{
		base.WriteValue(sbyte_0);
		this.Method11885(sbyte_0, GEnum49.Integer, GEnum108.Integer);
	}

	// Token: 0x0600084A RID: 2122 RVA: 0x0000B40A File Offset: 0x0000960A
	public override void WriteValue(decimal decimal_0)
	{
		base.WriteValue(decimal_0);
		this.Method11886(new GClass501(decimal_0), GEnum108.Float);
	}

	// Token: 0x0600084B RID: 2123 RVA: 0x0000B420 File Offset: 0x00009620
	public override void WriteValue(DateTime dateTime_0)
	{
		base.WriteValue(dateTime_0);
		dateTime_0 = GClass125.Method2108(dateTime_0, base.GetDateTimeZoneHandling());
		this.Method11886(new GClass501(dateTime_0), GEnum108.Date);
	}

	// Token: 0x0600084C RID: 2124 RVA: 0x0000B445 File Offset: 0x00009645
	public override void WriteValue(DateTimeOffset dateTimeOffset_0)
	{
		base.WriteValue(dateTimeOffset_0);
		this.Method11886(new GClass501(dateTimeOffset_0), GEnum108.Date);
	}

	// Token: 0x0600084D RID: 2125 RVA: 0x0000B45C File Offset: 0x0000965C
	public override void WriteValue(byte[] byte_0)
	{
		base.WriteValue(byte_0);
		this.Method11886(new GClass501(byte_0, GEnum49.Bytes), GEnum108.Bytes);
	}

	// Token: 0x0600084E RID: 2126 RVA: 0x0000B475 File Offset: 0x00009675
	public override void WriteValue(TimeSpan timeSpan_0)
	{
		base.WriteValue(timeSpan_0);
		this.Method11886(new GClass501(timeSpan_0), GEnum108.String);
	}

	// Token: 0x0600084F RID: 2127 RVA: 0x0000B48C File Offset: 0x0000968C
	public override void WriteValue(Guid guid_0)
	{
		base.WriteValue(guid_0);
		this.Method11886(new GClass501(guid_0), GEnum108.String);
	}

	// Token: 0x06000850 RID: 2128 RVA: 0x0000B4A3 File Offset: 0x000096A3
	public override void WriteValue(Uri uri_0)
	{
		base.WriteValue(uri_0);
		this.Method11886(new GClass501(uri_0), GEnum108.String);
	}

	// Token: 0x06000851 RID: 2129 RVA: 0x0005036C File Offset: 0x0004E56C
	[GAttribute18(1)]
	internal override void WriteToken(GClass86 gclass86_0, bool bool_0, bool bool_1, bool bool_2)
	{
		GClass89 gclass = gclass86_0 as GClass89;
		if (gclass == null || !bool_0 || !bool_1 || !bool_2)
		{
			base.WriteToken(gclass86_0, bool_0, bool_1, bool_2);
			return;
		}
		if (gclass.GetTokenType() == GEnum108.None && !gclass.Read())
		{
			return;
		}
		GClass495 gclass2 = gclass.JToken6023.Method14299(null);
		if (this.jContainer3 != null)
		{
			this.jContainer3.Method7256(gclass2);
			this.jToken2 = this.jContainer3.Last;
			if (this.jContainer3.Type == GEnum49.Property)
			{
				this.jContainer3 = this.jContainer3.Parent;
				base.Method7425(GEnum108.Null);
			}
		}
		else
		{
			this.jToken2 = gclass2;
			if (this.jContainer2 == null && this.jValue2 == null)
			{
				this.jContainer2 = (gclass2 as GClass496);
				this.jValue2 = (gclass2 as GClass501);
			}
		}
		gclass.Skip();
	}

	// Token: 0x040004B2 RID: 1202
	private GClass496 jContainer2;

	// Token: 0x040004B3 RID: 1203
	private GClass496 jContainer3;

	// Token: 0x040004B4 RID: 1204
	private GClass501 jValue2;

	// Token: 0x040004B5 RID: 1205
	private GClass495 jToken2;
}
