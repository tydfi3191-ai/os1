using System;
using System.Globalization;
using System.IO;
using System.Text;

// Token: 0x020000AC RID: 172
public sealed class GClass70
{
	// Token: 0x06000449 RID: 1097 RVA: 0x00008395 File Offset: 0x00006595
	public GClass70(BinaryWriter binaryWriter_0)
	{
		this.SetDateTimeKind(DateTimeKind.Utc);
		this.writer = binaryWriter_0;
	}

	// Token: 0x0600044A RID: 1098 RVA: 0x000083AB File Offset: 0x000065AB
	public DateTimeKind GetDateTimeKind()
	{
		return this.dateTimeKindHandling;
	}

	// Token: 0x0600044B RID: 1099 RVA: 0x000083B3 File Offset: 0x000065B3
	public void SetDateTimeKind(DateTimeKind dateTimeKind_0)
	{
		this.dateTimeKindHandling = dateTimeKind_0;
	}

	// Token: 0x0600044C RID: 1100 RVA: 0x000083BC File Offset: 0x000065BC
	public void Flush()
	{
		this.writer.Flush();
	}

	// Token: 0x0600044D RID: 1101 RVA: 0x000083C9 File Offset: 0x000065C9
	public void Close()
	{
		this.writer.Close();
	}

	// Token: 0x0600044E RID: 1102 RVA: 0x000083D6 File Offset: 0x000065D6
	public void WriteToken(GClass207 gclass207_0)
	{
		this.Method8462(gclass207_0);
		this.WriteTokenValue(gclass207_0);
	}

	// Token: 0x0600044F RID: 1103 RVA: 0x00043EE0 File Offset: 0x000420E0
	private void WriteTokenValue(GClass207 gclass207_0)
	{
		switch (gclass207_0.GetRegex_12135())
		{
		case GEnum39.Number:
		{
			GClass211 gclass = (GClass211)gclass207_0;
			this.writer.Write(Convert.ToDouble(gclass.GetValue6027_7763(), CultureInfo.InvariantCulture));
			return;
		}
		case GEnum39.String:
		{
			GClass214 gclass2 = (GClass214)gclass207_0;
			this.WriteString((string)gclass2.GetValue6027_7763(), gclass2.GetNumber9323_11836(), new int?(gclass2.GetNumber8042_10257() - 4));
			return;
		}
		case GEnum39.Object:
		{
			GClass210 gclass3 = (GClass210)gclass207_0;
			this.writer.Write(gclass3.GetNumber8042_10257());
			foreach (GClass124 gclass4 in gclass3)
			{
				this.writer.Write((sbyte)gclass4.GetRecoveredType18311340_1962().GetRegex_12135());
				this.WriteString((string)gclass4.GetRecoveredType21551339_1960().GetValue6027_7763(), gclass4.GetRecoveredType21551339_1960().GetNumber9323_11836(), null);
				this.WriteTokenValue(gclass4.GetRecoveredType18311340_1962());
			}
			this.writer.Write(0);
			return;
		}
		case GEnum39.Array:
		{
			GClass209 gclass5 = (GClass209)gclass207_0;
			this.writer.Write(gclass5.GetNumber8042_10257());
			ulong num = 0UL;
			foreach (GClass207 gclass6 in gclass5)
			{
				this.writer.Write((sbyte)gclass6.GetRegex_12135());
				this.WriteString(num.ToString(CultureInfo.InvariantCulture), GClass134.Method3211(num), null);
				this.WriteTokenValue(gclass6);
				num += 1UL;
			}
			this.writer.Write(0);
			return;
		}
		case GEnum39.Binary:
		{
			GClass213 gclass7 = (GClass213)gclass207_0;
			byte[] array = (byte[])gclass7.GetValue6027_7763();
			this.writer.Write(array.Length);
			this.writer.Write((byte)gclass7.GetRecoveredType06609017_11350());
			this.writer.Write(array);
			return;
		}
		case GEnum39.Undefined:
		case GEnum39.Null:
			return;
		case GEnum39.Oid:
		{
			byte[] buffer = (byte[])((GClass211)gclass207_0).GetValue6027_7763();
			this.writer.Write(buffer);
			return;
		}
		case GEnum39.Boolean:
			this.writer.Write(gclass207_0 == GClass212._recoveredType13546079);
			return;
		case GEnum39.Date:
		{
			GClass211 gclass8 = (GClass211)gclass207_0;
			object value6027_ = gclass8.GetValue6027_7763();
			long value;
			if (value6027_ is DateTime)
			{
				DateTime dateTime_ = (DateTime)value6027_;
				if (this.GetDateTimeKind() == DateTimeKind.Utc)
				{
					dateTime_ = dateTime_.ToUniversalTime();
				}
				else if (this.GetDateTimeKind() == DateTimeKind.Local)
				{
					dateTime_ = dateTime_.ToLocalTime();
				}
				value = GClass125.Method2113(dateTime_, false);
			}
			else
			{
				DateTimeOffset dateTimeOffset = (DateTimeOffset)gclass8.GetValue6027_7763();
				value = GClass125.Method2113(dateTimeOffset.UtcDateTime, dateTimeOffset.Offset);
			}
			this.writer.Write(value);
			return;
		}
		case GEnum39.Regex:
		{
			GClass215 gclass9 = (GClass215)gclass207_0;
			this.WriteString((string)gclass9.GetRecoveredType21559482_12131().GetValue6027_7763(), gclass9.GetRecoveredType21559482_12131().GetNumber9323_11836(), null);
			this.WriteString((string)gclass9.GetRecoveredType21559483_12133().GetValue6027_7763(), gclass9.GetRecoveredType21559483_12133().GetNumber9323_11836(), null);
			return;
		}
		case GEnum39.Integer:
		{
			GClass211 gclass10 = (GClass211)gclass207_0;
			this.writer.Write(Convert.ToInt32(gclass10.GetValue6027_7763(), CultureInfo.InvariantCulture));
			return;
		}
		case GEnum39.Long:
		{
			GClass211 gclass11 = (GClass211)gclass207_0;
			this.writer.Write(Convert.ToInt64(gclass11.GetValue6027_7763(), CultureInfo.InvariantCulture));
			return;
		}
		}
		throw new ArgumentOutOfRangeException("t", "Unexpected token when writing BSON: {0}".Method6825(CultureInfo.InvariantCulture, gclass207_0.GetRegex_12135()));
	}

	// Token: 0x06000450 RID: 1104 RVA: 0x000083E7 File Offset: 0x000065E7
	private void WriteString(string string_0, int int_0, int? nullable_0)
	{
		if (nullable_0 != null)
		{
			this.writer.Write(nullable_0.GetValueOrDefault());
		}
		this.WriteUtf8Bytes(string_0, int_0);
		this.writer.Write(0);
	}

	// Token: 0x06000451 RID: 1105 RVA: 0x000442D8 File Offset: 0x000424D8
	public void WriteUtf8Bytes(string string_0, int int_0)
	{
		if (string_0 == null)
		{
			return;
		}
		if (int_0 <= 256)
		{
			if (this.byteArray == null)
			{
				this.byteArray = new byte[256];
			}
			GClass70.encoding.GetBytes(string_0, 0, string_0.Length, this.byteArray, 0);
			this.writer.Write(this.byteArray, 0, int_0);
			return;
		}
		byte[] bytes = GClass70.encoding.GetBytes(string_0);
		this.writer.Write(bytes);
	}

	// Token: 0x06000452 RID: 1106 RVA: 0x00008418 File Offset: 0x00006618
	private int Method8462(int int_0)
	{
		return int_0 + 1;
	}

	// Token: 0x06000453 RID: 1107 RVA: 0x0000841D File Offset: 0x0000661D
	private int AddStringOverhead(int int_0, bool bool_0)
	{
		return ((!bool_0) ? 1 : 5) + int_0;
	}

	// Token: 0x06000454 RID: 1108 RVA: 0x00044350 File Offset: 0x00042550
	private int Method8462(GClass207 gclass207_0)
	{
		switch (gclass207_0.GetRegex_12135())
		{
		case GEnum39.Number:
			return 8;
		case GEnum39.String:
		{
			GClass214 gclass = (GClass214)gclass207_0;
			string text = (string)gclass.GetValue6027_7763();
			gclass.SetNumber9323_11837((text != null) ? GClass70.encoding.GetByteCount(text) : 0);
			gclass.SetNumber8042_10258(this.AddStringOverhead(gclass.GetNumber9323_11836(), gclass.GetFlag9324_11838()));
			return gclass.GetNumber8042_10257();
		}
		case GEnum39.Object:
		{
			GClass210 gclass2 = (GClass210)gclass207_0;
			int num = 4;
			foreach (GClass124 gclass3 in gclass2)
			{
				int num2 = 1 + this.Method8462(gclass3.GetRecoveredType21551339_1960());
				num2 += this.Method8462(gclass3.GetRecoveredType18311340_1962());
				num += num2;
			}
			num++;
			gclass2.SetNumber8042_10258(num);
			return num;
		}
		case GEnum39.Array:
		{
			GClass209 gclass4 = (GClass209)gclass207_0;
			int num3 = 4;
			ulong num4 = 0UL;
			foreach (GClass207 gclass207_ in gclass4)
			{
				num3++;
				num3 += this.Method8462(GClass134.Method3211(num4));
				num3 += this.Method8462(gclass207_);
				num4 += 1UL;
			}
			num3++;
			gclass4.SetNumber8042_10258(num3);
			return gclass4.GetNumber8042_10257();
		}
		case GEnum39.Binary:
		{
			GClass213 gclass5 = (GClass213)gclass207_0;
			byte[] array = (byte[])gclass5.GetValue6027_7763();
			gclass5.SetNumber8042_10258(5 + array.Length);
			return gclass5.GetNumber8042_10257();
		}
		case GEnum39.Undefined:
		case GEnum39.Null:
			return 0;
		case GEnum39.Oid:
			return 12;
		case GEnum39.Boolean:
			return 1;
		case GEnum39.Date:
			return 8;
		case GEnum39.Regex:
		{
			GClass215 gclass6 = (GClass215)gclass207_0;
			int num5 = 0 + this.Method8462(gclass6.GetRecoveredType21559482_12131());
			num5 += this.Method8462(gclass6.GetRecoveredType21559483_12133());
			gclass6.SetNumber8042_10258(num5);
			return gclass6.GetNumber8042_10257();
		}
		case GEnum39.Integer:
			return 4;
		case GEnum39.Long:
			return 8;
		}
		throw new ArgumentOutOfRangeException("t", "Unexpected token when writing BSON: {0}".Method6825(CultureInfo.InvariantCulture, gclass207_0.GetRegex_12135()));
	}

	// Token: 0x040003BA RID: 954
	private static readonly Encoding encoding = new UTF8Encoding(false);

	// Token: 0x040003BB RID: 955
	private readonly BinaryWriter writer;

	// Token: 0x040003BC RID: 956
	private byte[] byteArray;

	// Token: 0x040003BD RID: 957
	private DateTimeKind dateTimeKindHandling;
}
