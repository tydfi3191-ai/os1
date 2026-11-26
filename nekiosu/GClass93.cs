using System;
using System.Globalization;
using System.IO;
using System.Numerics;
using System.Runtime.InteropServices;

// Token: 0x020000C0 RID: 192
[ComVisible(false)]
public sealed class GClass93 : GClass92
{
	// Token: 0x060004E5 RID: 1253 RVA: 0x00008B50 File Offset: 0x00006D50
	public GClass93(Stream stream_0)
	{
		GClass228.Method12216(stream_0, "stream");
		this.jsonBsonBinaryWriter = new GClass70(new BinaryWriter(stream_0));
	}

	// Token: 0x060004E6 RID: 1254 RVA: 0x00008B74 File Offset: 0x00006D74
	public GClass93(BinaryWriter binaryWriter_0)
	{
		GClass228.Method12216(binaryWriter_0, "writer");
		this.jsonBsonBinaryWriter = new GClass70(binaryWriter_0);
	}

	// Token: 0x060004E7 RID: 1255 RVA: 0x00008B93 File Offset: 0x00006D93
	public DateTimeKind Method12952()
	{
		return this.jsonBsonBinaryWriter.GetDateTimeKind();
	}

	// Token: 0x060004E8 RID: 1256 RVA: 0x00008BA0 File Offset: 0x00006DA0
	public void Method12953(DateTimeKind dateTimeKind_0)
	{
		this.jsonBsonBinaryWriter.SetDateTimeKind(dateTimeKind_0);
	}

	// Token: 0x060004E9 RID: 1257 RVA: 0x00008BAE File Offset: 0x00006DAE
	public override void Flush()
	{
		this.jsonBsonBinaryWriter.Flush();
	}

	// Token: 0x060004EA RID: 1258 RVA: 0x00008BBB File Offset: 0x00006DBB
	protected override void WriteEnd(GEnum108 genum108_0)
	{
		base.WriteEnd(genum108_0);
		this.SetRecoveredType183110105_12965();
		if (base.GetTop() == 0)
		{
			this.jsonBsonBinaryWriter.WriteToken(this._recoveredType183110104);
		}
	}

	// Token: 0x060004EB RID: 1259 RVA: 0x00008BE3 File Offset: 0x00006DE3
	public override void WriteComment(string string_0)
	{
		throw GException4.Method12341(this, "Cannot write JSON comment as BSON.", null);
	}

	// Token: 0x060004EC RID: 1260 RVA: 0x00008BF1 File Offset: 0x00006DF1
	public override void WriteStartConstructor(string string_0)
	{
		throw GException4.Method12341(this, "Cannot write JSON constructor as BSON.", null);
	}

	// Token: 0x060004ED RID: 1261 RVA: 0x00008BFF File Offset: 0x00006DFF
	public override void WriteRaw(string string_0)
	{
		throw GException4.Method12341(this, "Cannot write raw JSON as BSON.", null);
	}

	// Token: 0x060004EE RID: 1262 RVA: 0x00008BFF File Offset: 0x00006DFF
	public override void WriteRawValue(string string_0)
	{
		throw GException4.Method12341(this, "Cannot write raw JSON as BSON.", null);
	}

	// Token: 0x060004EF RID: 1263 RVA: 0x00008C0D File Offset: 0x00006E0D
	public override void WriteStartArray()
	{
		base.WriteStartArray();
		this.Method12964(new GClass209());
	}

	// Token: 0x060004F0 RID: 1264 RVA: 0x00008C20 File Offset: 0x00006E20
	public override void WriteStartObject()
	{
		base.WriteStartObject();
		this.Method12964(new GClass210());
	}

	// Token: 0x060004F1 RID: 1265 RVA: 0x00008C33 File Offset: 0x00006E33
	public override void WritePropertyName(string string_0)
	{
		base.WritePropertyName(string_0);
		this.text4 = string_0;
	}

	// Token: 0x060004F2 RID: 1266 RVA: 0x00008C43 File Offset: 0x00006E43
	public override void Close()
	{
		base.Close();
		if (base.GetCloseOutput())
		{
			GClass70 gclass = this.jsonBsonBinaryWriter;
			if (gclass == null)
			{
				return;
			}
			gclass.Close();
		}
	}

	// Token: 0x060004F3 RID: 1267 RVA: 0x00008C63 File Offset: 0x00006E63
	private void Method12964(GClass207 gclass207_0)
	{
		this.Method12967(gclass207_0);
		this._recoveredType183110105 = gclass207_0;
	}

	// Token: 0x060004F4 RID: 1268 RVA: 0x00008C73 File Offset: 0x00006E73
	private void SetRecoveredType183110105_12965()
	{
		this._recoveredType183110105 = this._recoveredType183110105.GetRecoveredType18318041_10255();
	}

	// Token: 0x060004F5 RID: 1269 RVA: 0x00008C86 File Offset: 0x00006E86
	private void Method12966(object object_0, GEnum39 genum39_0)
	{
		this.Method12967(new GClass211(object_0, genum39_0));
	}

	// Token: 0x060004F6 RID: 1270 RVA: 0x0004558C File Offset: 0x0004378C
	internal void Method12967(GClass207 gclass207_0)
	{
		if (this._recoveredType183110105 != null)
		{
			GClass210 gclass = this._recoveredType183110105 as GClass210;
			if (gclass != null)
			{
				gclass.Method2239(this.text4, gclass207_0);
				this.text4 = null;
				return;
			}
			((GClass209)this._recoveredType183110105).AddToken(gclass207_0);
			return;
		}
		else
		{
			if (gclass207_0.GetRegex_12135() != GEnum39.Object && gclass207_0.GetRegex_12135() != GEnum39.Array)
			{
				throw GException4.Method12341(this, "Error writing {0} value. BSON must start with an Object or Array.".Method6825(CultureInfo.InvariantCulture, gclass207_0.GetRegex_12135()), null);
			}
			this._recoveredType183110105 = gclass207_0;
			this._recoveredType183110104 = gclass207_0;
			return;
		}
	}

	// Token: 0x060004F7 RID: 1271 RVA: 0x0004561C File Offset: 0x0004381C
	public override void WriteValue(object object_0)
	{
		if (object_0 is BigInteger)
		{
			BigInteger bigInteger = (BigInteger)object_0;
			base.Method7420(GEnum108.Integer, null);
			this.Method12967(new GClass213(bigInteger.ToByteArray(), (GEnum34)0));
			return;
		}
		base.WriteValue(object_0);
	}

	// Token: 0x060004F8 RID: 1272 RVA: 0x00008C95 File Offset: 0x00006E95
	public override void WriteNull()
	{
		base.WriteNull();
		this.Method12967(GClass208.NullValue);
	}

	// Token: 0x060004F9 RID: 1273 RVA: 0x00008CA8 File Offset: 0x00006EA8
	public override void WriteUndefined()
	{
		base.WriteUndefined();
		this.Method12967(GClass208.UndefinedValue);
	}

	// Token: 0x060004FA RID: 1274 RVA: 0x00008CBB File Offset: 0x00006EBB
	public override void WriteValue(string string_0)
	{
		base.WriteValue(string_0);
		this.Method12967((string_0 == null) ? GClass208.NullValue : new GClass214(string_0, true));
	}

	// Token: 0x060004FB RID: 1275 RVA: 0x00008CDB File Offset: 0x00006EDB
	public override void WriteValue(int int_0)
	{
		base.WriteValue(int_0);
		this.Method12966(int_0, GEnum39.Integer);
	}

	// Token: 0x060004FC RID: 1276 RVA: 0x00008CF2 File Offset: 0x00006EF2
	[CLSCompliant(false)]
	public override void WriteValue(uint uint_0)
	{
		if (uint_0 > 2147483647U)
		{
			throw GException4.Method12341(this, "Value is too large to fit in a signed 32 bit integer. BSON does not support unsigned values.", null);
		}
		base.WriteValue(uint_0);
		this.Method12966(uint_0, GEnum39.Integer);
	}

	// Token: 0x060004FD RID: 1277 RVA: 0x00008D1E File Offset: 0x00006F1E
	public override void WriteValue(long long_0)
	{
		base.WriteValue(long_0);
		this.Method12966(long_0, GEnum39.Long);
	}

	// Token: 0x060004FE RID: 1278 RVA: 0x00008D35 File Offset: 0x00006F35
	[CLSCompliant(false)]
	public override void WriteValue(ulong ulong_0)
	{
		if (ulong_0 > 9223372036854775807UL)
		{
			throw GException4.Method12341(this, "Value is too large to fit in a signed 64 bit integer. BSON does not support unsigned values.", null);
		}
		base.WriteValue(ulong_0);
		this.Method12966(ulong_0, GEnum39.Long);
	}

	// Token: 0x060004FF RID: 1279 RVA: 0x00008D65 File Offset: 0x00006F65
	public override void WriteValue(float float_0)
	{
		base.WriteValue(float_0);
		this.Method12966(float_0, GEnum39.Number);
	}

	// Token: 0x06000500 RID: 1280 RVA: 0x00008D7B File Offset: 0x00006F7B
	public override void WriteValue(double double_0)
	{
		base.WriteValue(double_0);
		this.Method12966(double_0, GEnum39.Number);
	}

	// Token: 0x06000501 RID: 1281 RVA: 0x00008D91 File Offset: 0x00006F91
	public override void WriteValue(bool bool_0)
	{
		base.WriteValue(bool_0);
		this.Method12967(bool_0 ? GClass212._recoveredType13546079 : GClass212._recoveredType13546078);
	}

	// Token: 0x06000502 RID: 1282 RVA: 0x00008DAF File Offset: 0x00006FAF
	public override void WriteValue(short short_0)
	{
		base.WriteValue(short_0);
		this.Method12966(short_0, GEnum39.Integer);
	}

	// Token: 0x06000503 RID: 1283 RVA: 0x00008DC6 File Offset: 0x00006FC6
	[CLSCompliant(false)]
	public override void WriteValue(ushort ushort_0)
	{
		base.WriteValue(ushort_0);
		this.Method12966(ushort_0, GEnum39.Integer);
	}

	// Token: 0x06000504 RID: 1284 RVA: 0x0004565C File Offset: 0x0004385C
	public override void WriteValue(char char_0)
	{
		base.WriteValue(char_0);
		string object_ = char_0.ToString(CultureInfo.InvariantCulture);
		this.Method12967(new GClass214(object_, true));
	}

	// Token: 0x06000505 RID: 1285 RVA: 0x00008DDD File Offset: 0x00006FDD
	public override void WriteValue(byte byte_0)
	{
		base.WriteValue(byte_0);
		this.Method12966(byte_0, GEnum39.Integer);
	}

	// Token: 0x06000506 RID: 1286 RVA: 0x00008DF4 File Offset: 0x00006FF4
	[CLSCompliant(false)]
	public override void WriteValue(sbyte sbyte_0)
	{
		base.WriteValue(sbyte_0);
		this.Method12966(sbyte_0, GEnum39.Integer);
	}

	// Token: 0x06000507 RID: 1287 RVA: 0x00008E0B File Offset: 0x0000700B
	public override void WriteValue(decimal decimal_0)
	{
		base.WriteValue(decimal_0);
		this.Method12966(decimal_0, GEnum39.Number);
	}

	// Token: 0x06000508 RID: 1288 RVA: 0x00008E21 File Offset: 0x00007021
	public override void WriteValue(DateTime dateTime_0)
	{
		base.WriteValue(dateTime_0);
		dateTime_0 = GClass125.Method2108(dateTime_0, base.GetDateTimeZoneHandling());
		this.Method12966(dateTime_0, GEnum39.Date);
	}

	// Token: 0x06000509 RID: 1289 RVA: 0x00008E46 File Offset: 0x00007046
	public override void WriteValue(DateTimeOffset dateTimeOffset_0)
	{
		base.WriteValue(dateTimeOffset_0);
		this.Method12966(dateTimeOffset_0, GEnum39.Date);
	}

	// Token: 0x0600050A RID: 1290 RVA: 0x00008E5D File Offset: 0x0000705D
	public override void WriteValue(byte[] byte_0)
	{
		if (byte_0 == null)
		{
			this.WriteNull();
			return;
		}
		base.WriteValue(byte_0);
		this.Method12967(new GClass213(byte_0, (GEnum34)0));
	}

	// Token: 0x0600050B RID: 1291 RVA: 0x00008E7D File Offset: 0x0000707D
	public override void WriteValue(Guid guid_0)
	{
		base.WriteValue(guid_0);
		this.Method12967(new GClass213(guid_0.ToByteArray(), (GEnum34)4));
	}

	// Token: 0x0600050C RID: 1292 RVA: 0x00008E99 File Offset: 0x00007099
	public override void WriteValue(TimeSpan timeSpan_0)
	{
		base.WriteValue(timeSpan_0);
		this.Method12967(new GClass214(timeSpan_0.ToString(), true));
	}

	// Token: 0x0600050D RID: 1293 RVA: 0x00008EBB File Offset: 0x000070BB
	public override void WriteValue(Uri uri_0)
	{
		if (uri_0 == null)
		{
			this.WriteNull();
			return;
		}
		base.WriteValue(uri_0);
		this.Method12967(new GClass214(uri_0.ToString(), true));
	}

	// Token: 0x0600050E RID: 1294 RVA: 0x00008EE6 File Offset: 0x000070E6
	public void Method12991(byte[] byte_0)
	{
		GClass228.Method12216(byte_0, "value");
		if (byte_0.Length != 12)
		{
			throw GException4.Method12341(this, "An object id must be 12 bytes", null);
		}
		base.Method7420(GEnum108.Undefined, null);
		this.Method12966(byte_0, GEnum39.Oid);
	}

	// Token: 0x0600050F RID: 1295 RVA: 0x00008F18 File Offset: 0x00007118
	public void Method12992(string string_0, string string_1)
	{
		GClass228.Method12216(string_0, "pattern");
		base.Method7420(GEnum108.Undefined, null);
		this.Method12967(new GClass215(string_0, string_1));
	}

	// Token: 0x040003FE RID: 1022
	private readonly GClass70 jsonBsonBinaryWriter;

	// Token: 0x040003FF RID: 1023
	private GClass207 _recoveredType183110104;

	// Token: 0x04000400 RID: 1024
	private GClass207 _recoveredType183110105;

	// Token: 0x04000401 RID: 1025
	private string text4;
}
