using System;
using System.Globalization;
using System.IO;
using System.Numerics;
using System.Runtime.InteropServices;

// Token: 0x020000E5 RID: 229
[ComVisible(false)]
[GAttribute17(0)]
[GAttribute18(2)]
public sealed class GClass94 : GClass92
{
	// Token: 0x17000051 RID: 81
	// (get) Token: 0x06000674 RID: 1652 RVA: 0x00009E3B File Offset: 0x0000803B
	[GAttribute17(1)]
	private GClass274 RecoveredType09292357
	{
		[GAttribute18(1)]
		get
		{
			if (this.embeddedBase64Encoder == null)
			{
				this.embeddedBase64Encoder = new GClass274(this.textWriter2);
			}
			return this.embeddedBase64Encoder;
		}
	}

	// Token: 0x06000675 RID: 1653 RVA: 0x0004C488 File Offset: 0x0004A688
	[GAttribute18(1)]
	public GClass94(TextWriter textWriter_0)
	{
		if (textWriter_0 == null)
		{
			throw new ArgumentNullException("#=zSwiHjn_dqHQx");
		}
		this.textWriter2 = textWriter_0;
		this.charValue3 = '"';
		this.flag2 = true;
		this.charValue2 = ' ';
		this.number2 = 2;
		this.SetFlagArray2353_2962();
	}

	// Token: 0x06000676 RID: 1654 RVA: 0x00009E5C File Offset: 0x0000805C
	public GInterface18<char> GetRecoveredType18542355_2942()
	{
		return this._recoveredType18542355;
	}

	// Token: 0x06000677 RID: 1655 RVA: 0x00009E64 File Offset: 0x00008064
	public void Method2943(GInterface18<char> ginterface18_0)
	{
		if (ginterface18_0 == null)
		{
			throw new ArgumentNullException("value");
		}
		this._recoveredType18542355 = ginterface18_0;
	}

	// Token: 0x06000678 RID: 1656 RVA: 0x00009E7B File Offset: 0x0000807B
	public int GetNumber2350_2944()
	{
		return this.number2;
	}

	// Token: 0x06000679 RID: 1657 RVA: 0x00009E83 File Offset: 0x00008083
	public void Method2945(int int_0)
	{
		if (int_0 < 0)
		{
			throw new ArgumentException("Indentation value must be greater than 0.");
		}
		this.number2 = int_0;
	}

	// Token: 0x0600067A RID: 1658 RVA: 0x00009E9B File Offset: 0x0000809B
	public char GetChar2351_2946()
	{
		return this.charValue3;
	}

	// Token: 0x0600067B RID: 1659 RVA: 0x00009EA3 File Offset: 0x000080A3
	public void Method2947(char char_0)
	{
		if (char_0 != '"' && char_0 != '\'')
		{
			throw new ArgumentException("Invalid JavaScript string quote character. Valid quote characters are ' and \".");
		}
		this.charValue3 = char_0;
		this.SetFlagArray2353_2962();
	}

	// Token: 0x0600067C RID: 1660 RVA: 0x00009EC7 File Offset: 0x000080C7
	public char GetChar2349_2948()
	{
		return this.charValue2;
	}

	// Token: 0x0600067D RID: 1661 RVA: 0x00009ECF File Offset: 0x000080CF
	public void Method2949(char char_0)
	{
		if (char_0 != this.charValue2)
		{
			this.charValue2 = char_0;
			this.charArray2 = null;
		}
	}

	// Token: 0x0600067E RID: 1662 RVA: 0x00009EE8 File Offset: 0x000080E8
	public bool GetFlag2352_2950()
	{
		return this.flag2;
	}

	// Token: 0x0600067F RID: 1663 RVA: 0x00009EF0 File Offset: 0x000080F0
	public void SetFlag2352_2951(bool bool_0)
	{
		this.flag2 = bool_0;
	}

	// Token: 0x06000680 RID: 1664 RVA: 0x00009EF9 File Offset: 0x000080F9
	public override void Flush()
	{
		this.textWriter2.Flush();
	}

	// Token: 0x06000681 RID: 1665 RVA: 0x00009F06 File Offset: 0x00008106
	public override void Close()
	{
		base.Close();
		this.Method2954();
	}

	// Token: 0x06000682 RID: 1666 RVA: 0x00009F14 File Offset: 0x00008114
	private void Method2954()
	{
		if (this.charArray != null)
		{
			GClass202.Method9988(this._recoveredType18542355, this.charArray);
			this.charArray = null;
		}
		if (base.GetCloseOutput())
		{
			TextWriter textWriter = this.textWriter2;
			if (textWriter == null)
			{
				return;
			}
			textWriter.Close();
		}
	}

	// Token: 0x06000683 RID: 1667 RVA: 0x00009F4E File Offset: 0x0000814E
	public override void WriteStartObject()
	{
		base.Method7424(GEnum108.StartObject, GEnum21.Object);
		this.textWriter2.Write('{');
	}

	// Token: 0x06000684 RID: 1668 RVA: 0x00009F65 File Offset: 0x00008165
	public override void WriteStartArray()
	{
		base.Method7424(GEnum108.StartArray, GEnum21.Array);
		this.textWriter2.Write('[');
	}

	// Token: 0x06000685 RID: 1669 RVA: 0x00009F7C File Offset: 0x0000817C
	[GAttribute18(1)]
	public override void WriteStartConstructor(string string_0)
	{
		base.Method7424(GEnum108.StartConstructor, GEnum21.Constructor);
		this.textWriter2.Write("new ");
		this.textWriter2.Write(string_0);
		this.textWriter2.Write('(');
	}

	// Token: 0x06000686 RID: 1670 RVA: 0x0004C4D4 File Offset: 0x0004A6D4
	protected override void WriteEnd(GEnum108 genum108_0)
	{
		switch (genum108_0)
		{
		case GEnum108.EndObject:
			this.textWriter2.Write('}');
			return;
		case GEnum108.EndArray:
			this.textWriter2.Write(']');
			return;
		case GEnum108.EndConstructor:
			this.textWriter2.Write(')');
			return;
		default:
			throw GException4.Method12341(this, "Invalid JsonToken: " + genum108_0.ToString(), null);
		}
	}

	// Token: 0x06000687 RID: 1671 RVA: 0x00009FAF File Offset: 0x000081AF
	[GAttribute18(1)]
	public override void WritePropertyName(string string_0)
	{
		base.Method7422(string_0);
		this.Method2973(string_0, this.flag2);
		this.textWriter2.Write(':');
	}

	// Token: 0x06000688 RID: 1672 RVA: 0x0004C540 File Offset: 0x0004A740
	[GAttribute18(1)]
	public override void WritePropertyName(string string_0, bool bool_0)
	{
		base.Method7422(string_0);
		if (bool_0)
		{
			this.Method2973(string_0, this.flag2);
		}
		else
		{
			if (this.flag2)
			{
				this.textWriter2.Write(this.charValue3);
			}
			this.textWriter2.Write(string_0);
			if (this.flag2)
			{
				this.textWriter2.Write(this.charValue3);
			}
		}
		this.textWriter2.Write(':');
	}

	// Token: 0x06000689 RID: 1673 RVA: 0x00009FD2 File Offset: 0x000081D2
	internal override void Method2961()
	{
		this.SetFlagArray2353_2962();
	}

	// Token: 0x0600068A RID: 1674 RVA: 0x00009FDA File Offset: 0x000081DA
	private void SetFlagArray2353_2962()
	{
		this.flagArray = GClass148.Method4460(base.GetStringEscapeHandling(), this.charValue3);
	}

	// Token: 0x0600068B RID: 1675 RVA: 0x0004C5B4 File Offset: 0x0004A7B4
	protected override void Method2963()
	{
		int num = base.GetTop() * this.number2;
		int num2 = this.Method2964();
		this.textWriter2.Write(this.charArray2, 0, num2 + Math.Min(num, 12));
		while ((num -= 12) > 0)
		{
			this.textWriter2.Write(this.charArray2, num2, Math.Min(num, 12));
		}
	}

	// Token: 0x0600068C RID: 1676 RVA: 0x0004C618 File Offset: 0x0004A818
	private int Method2964()
	{
		string newLine = this.textWriter2.NewLine;
		int length = newLine.Length;
		bool flag;
		if (flag = (this.charArray2 != null && this.charArray2.Length == 12 + length))
		{
			for (int num = 0; num != length; num++)
			{
				if (newLine[num] != this.charArray2[num])
				{
					flag = false;
					break;
				}
			}
		}
		if (!flag)
		{
			this.charArray2 = (newLine + new string(this.charValue2, 12)).ToCharArray();
		}
		return length;
	}

	// Token: 0x0600068D RID: 1677 RVA: 0x00009FF3 File Offset: 0x000081F3
	protected override void Method2965()
	{
		this.textWriter2.Write(',');
	}

	// Token: 0x0600068E RID: 1678 RVA: 0x0000A002 File Offset: 0x00008202
	protected override void Method2966()
	{
		this.textWriter2.Write(' ');
	}

	// Token: 0x0600068F RID: 1679 RVA: 0x0000A011 File Offset: 0x00008211
	[GAttribute18(1)]
	private void Method2967(string string_0, GEnum108 genum108_0)
	{
		this.textWriter2.Write(string_0);
	}

	// Token: 0x06000690 RID: 1680 RVA: 0x0004C69C File Offset: 0x0004A89C
	public override void WriteValue(object object_0)
	{
		if (object_0 is BigInteger)
		{
			BigInteger bigInteger = (BigInteger)object_0;
			base.Method7425(GEnum108.Integer);
			this.Method2967(bigInteger.ToString(CultureInfo.InvariantCulture), GEnum108.String);
			return;
		}
		base.WriteValue(object_0);
	}

	// Token: 0x06000691 RID: 1681 RVA: 0x0000A01F File Offset: 0x0000821F
	public override void WriteNull()
	{
		base.Method7425(GEnum108.Null);
		this.Method2967(GClass67.nullText, GEnum108.Null);
	}

	// Token: 0x06000692 RID: 1682 RVA: 0x0000A036 File Offset: 0x00008236
	public override void WriteUndefined()
	{
		base.Method7425(GEnum108.Undefined);
		this.Method2967(GClass67.undefinedText, GEnum108.Undefined);
	}

	// Token: 0x06000693 RID: 1683 RVA: 0x0000A04D File Offset: 0x0000824D
	public override void WriteRaw(string string_0)
	{
		base.Method7423();
		this.textWriter2.Write(string_0);
	}

	// Token: 0x06000694 RID: 1684 RVA: 0x0000A061 File Offset: 0x00008261
	public override void WriteValue(string string_0)
	{
		base.Method7425(GEnum108.String);
		if (string_0 == null)
		{
			this.Method2967(GClass67.nullText, GEnum108.Null);
			return;
		}
		this.Method2973(string_0, true);
	}

	// Token: 0x06000695 RID: 1685 RVA: 0x0000A084 File Offset: 0x00008284
	[GAttribute18(1)]
	private void Method2973(string string_0, bool bool_0)
	{
		this.Method2999();
		GClass148.Method4462(this.textWriter2, string_0, this.charValue3, bool_0, this.flagArray, base.GetStringEscapeHandling(), this._recoveredType18542355, ref this.charArray);
	}

	// Token: 0x06000696 RID: 1686 RVA: 0x0000A0B7 File Offset: 0x000082B7
	public override void WriteValue(int int_0)
	{
		base.Method7425(GEnum108.Integer);
		this.Method3000(int_0);
	}

	// Token: 0x06000697 RID: 1687 RVA: 0x0000A0C7 File Offset: 0x000082C7
	[CLSCompliant(false)]
	public override void WriteValue(uint uint_0)
	{
		base.Method7425(GEnum108.Integer);
		this.Method3000((long)((ulong)uint_0));
	}

	// Token: 0x06000698 RID: 1688 RVA: 0x0000A0D8 File Offset: 0x000082D8
	public override void WriteValue(long long_0)
	{
		base.Method7425(GEnum108.Integer);
		this.Method3000(long_0);
	}

	// Token: 0x06000699 RID: 1689 RVA: 0x0000A0E8 File Offset: 0x000082E8
	[CLSCompliant(false)]
	public override void WriteValue(ulong ulong_0)
	{
		base.Method7425(GEnum108.Integer);
		this.Method3000(ulong_0, false);
	}

	// Token: 0x0600069A RID: 1690 RVA: 0x0000A0F9 File Offset: 0x000082F9
	public override void WriteValue(float float_0)
	{
		base.Method7425(GEnum108.Float);
		this.Method2967(GClass67.Method5202(float_0, base.GetFloatFormatHandling(), this.GetChar2351_2946(), false), GEnum108.Float);
	}

	// Token: 0x0600069B RID: 1691 RVA: 0x0000A11C File Offset: 0x0000831C
	public override void WriteValue(float? nullable_0)
	{
		if (nullable_0 == null)
		{
			this.WriteNull();
			return;
		}
		base.Method7425(GEnum108.Float);
		this.Method2967(GClass67.Method5202(nullable_0.GetValueOrDefault(), base.GetFloatFormatHandling(), this.GetChar2351_2946(), true), GEnum108.Float);
	}

	// Token: 0x0600069C RID: 1692 RVA: 0x0000A155 File Offset: 0x00008355
	public override void WriteValue(double double_0)
	{
		base.Method7425(GEnum108.Float);
		this.Method2967(GClass67.Method5202(double_0, base.GetFloatFormatHandling(), this.GetChar2351_2946(), false), GEnum108.Float);
	}

	// Token: 0x0600069D RID: 1693 RVA: 0x0000A178 File Offset: 0x00008378
	public override void WriteValue(double? nullable_0)
	{
		if (nullable_0 == null)
		{
			this.WriteNull();
			return;
		}
		base.Method7425(GEnum108.Float);
		this.Method2967(GClass67.Method5202(nullable_0.GetValueOrDefault(), base.GetFloatFormatHandling(), this.GetChar2351_2946(), true), GEnum108.Float);
	}

	// Token: 0x0600069E RID: 1694 RVA: 0x0000A1B1 File Offset: 0x000083B1
	public override void WriteValue(bool bool_0)
	{
		base.Method7425(GEnum108.Boolean);
		this.Method2967(GClass67.Method5202(bool_0), GEnum108.Boolean);
	}

	// Token: 0x0600069F RID: 1695 RVA: 0x0000A0B7 File Offset: 0x000082B7
	public override void WriteValue(short short_0)
	{
		base.Method7425(GEnum108.Integer);
		this.Method3000((int)short_0);
	}

	// Token: 0x060006A0 RID: 1696 RVA: 0x0000A0B7 File Offset: 0x000082B7
	[CLSCompliant(false)]
	public override void WriteValue(ushort ushort_0)
	{
		base.Method7425(GEnum108.Integer);
		this.Method3000((int)ushort_0);
	}

	// Token: 0x060006A1 RID: 1697 RVA: 0x0000A1C9 File Offset: 0x000083C9
	public override void WriteValue(char char_0)
	{
		base.Method7425(GEnum108.String);
		this.Method2967(GClass67.Method5202(char_0), GEnum108.String);
	}

	// Token: 0x060006A2 RID: 1698 RVA: 0x0000A0B7 File Offset: 0x000082B7
	public override void WriteValue(byte byte_0)
	{
		base.Method7425(GEnum108.Integer);
		this.Method3000((int)byte_0);
	}

	// Token: 0x060006A3 RID: 1699 RVA: 0x0000A0B7 File Offset: 0x000082B7
	[CLSCompliant(false)]
	public override void WriteValue(sbyte sbyte_0)
	{
		base.Method7425(GEnum108.Integer);
		this.Method3000((int)sbyte_0);
	}

	// Token: 0x060006A4 RID: 1700 RVA: 0x0000A1E1 File Offset: 0x000083E1
	public override void WriteValue(decimal decimal_0)
	{
		base.Method7425(GEnum108.Float);
		this.Method2967(GClass67.Method5202(decimal_0), GEnum108.Float);
	}

	// Token: 0x060006A5 RID: 1701 RVA: 0x0004C6DC File Offset: 0x0004A8DC
	public override void WriteValue(DateTime dateTime_0)
	{
		base.Method7425(GEnum108.Date);
		dateTime_0 = GClass125.Method2108(dateTime_0, base.GetDateTimeZoneHandling());
		if (GClass164.Method6824(base.DateFormatString))
		{
			int count = this.Method2990(dateTime_0);
			this.textWriter2.Write(this.charArray, 0, count);
			return;
		}
		this.textWriter2.Write(this.charValue3);
		this.textWriter2.Write(dateTime_0.ToString(base.DateFormatString, base.GetCulture()));
		this.textWriter2.Write(this.charValue3);
	}

	// Token: 0x060006A6 RID: 1702 RVA: 0x0004C768 File Offset: 0x0004A968
	private int Method2990(DateTime dateTime_0)
	{
		this.Method2999();
		this.charArray[0] = this.charValue3;
		int result = GClass125.Method2131(this.charArray, 1, dateTime_0, null, dateTime_0.Kind, base.GetDateFormatHandling());
		this.charArray[result++] = this.charValue3;
		return result;
	}

	// Token: 0x060006A7 RID: 1703 RVA: 0x0004C7C4 File Offset: 0x0004A9C4
	public override void WriteValue(byte[] byte_0)
	{
		if (byte_0 == null)
		{
			this.WriteNull();
			return;
		}
		base.Method7425(GEnum108.Bytes);
		this.textWriter2.Write(this.charValue3);
		this.RecoveredType09292357.Encode(byte_0, 0, byte_0.Length);
		this.RecoveredType09292357.Flush();
		this.textWriter2.Write(this.charValue3);
	}

	// Token: 0x060006A8 RID: 1704 RVA: 0x0004C820 File Offset: 0x0004AA20
	public override void WriteValue(DateTimeOffset dateTimeOffset_0)
	{
		base.Method7425(GEnum108.Date);
		if (GClass164.Method6824(base.DateFormatString))
		{
			int count = this.Method2990(dateTimeOffset_0);
			this.textWriter2.Write(this.charArray, 0, count);
			return;
		}
		this.textWriter2.Write(this.charValue3);
		this.textWriter2.Write(dateTimeOffset_0.ToString(base.DateFormatString, base.GetCulture()));
		this.textWriter2.Write(this.charValue3);
	}

	// Token: 0x060006A9 RID: 1705 RVA: 0x0004C8A0 File Offset: 0x0004AAA0
	private int Method2990(DateTimeOffset dateTimeOffset_0)
	{
		this.Method2999();
		this.charArray[0] = this.charValue3;
		int result = GClass125.Method2131(this.charArray, 1, (base.GetDateFormatHandling() == (GEnum14)0) ? dateTimeOffset_0.DateTime : dateTimeOffset_0.UtcDateTime, new TimeSpan?(dateTimeOffset_0.Offset), DateTimeKind.Local, base.GetDateFormatHandling());
		this.charArray[result++] = this.charValue3;
		return result;
	}

	// Token: 0x060006AA RID: 1706 RVA: 0x0004C910 File Offset: 0x0004AB10
	public override void WriteValue(Guid guid_0)
	{
		base.Method7425(GEnum108.String);
		string value = guid_0.ToString("D", CultureInfo.InvariantCulture);
		this.textWriter2.Write(this.charValue3);
		this.textWriter2.Write(value);
		this.textWriter2.Write(this.charValue3);
	}

	// Token: 0x060006AB RID: 1707 RVA: 0x0004C968 File Offset: 0x0004AB68
	public override void WriteValue(TimeSpan timeSpan_0)
	{
		base.Method7425(GEnum108.String);
		string value = timeSpan_0.ToString(null, CultureInfo.InvariantCulture);
		this.textWriter2.Write(this.charValue3);
		this.textWriter2.Write(value);
		this.textWriter2.Write(this.charValue3);
	}

	// Token: 0x060006AC RID: 1708 RVA: 0x0000A1F7 File Offset: 0x000083F7
	public override void WriteValue(Uri uri_0)
	{
		if (uri_0 == null)
		{
			this.WriteNull();
			return;
		}
		base.Method7425(GEnum108.String);
		this.Method2973(uri_0.OriginalString, true);
	}

	// Token: 0x060006AD RID: 1709 RVA: 0x0000A21E File Offset: 0x0000841E
	public override void WriteComment(string string_0)
	{
		base.Method7427();
		this.textWriter2.Write("/*");
		this.textWriter2.Write(string_0);
		this.textWriter2.Write("*/");
	}

	// Token: 0x060006AE RID: 1710 RVA: 0x0000A252 File Offset: 0x00008452
	[GAttribute18(1)]
	public override void WriteWhitespace(string string_0)
	{
		base.Method7426(string_0);
		this.textWriter2.Write(string_0);
	}

	// Token: 0x060006AF RID: 1711 RVA: 0x0000A267 File Offset: 0x00008467
	private void Method2999()
	{
		if (this.charArray == null)
		{
			this.charArray = GClass202.Method9987(this._recoveredType18542355, 35);
		}
	}

	// Token: 0x060006B0 RID: 1712 RVA: 0x0004C9BC File Offset: 0x0004ABBC
	private void Method3000(long long_0)
	{
		if (long_0 >= 0L && long_0 <= 9L)
		{
			this.textWriter2.Write((char)(48L + long_0));
			return;
		}
		bool flag = long_0 < 0L;
		this.Method3000((ulong)(flag ? (-(ulong)long_0) : long_0), flag);
	}

	// Token: 0x060006B1 RID: 1713 RVA: 0x0004CA18 File Offset: 0x0004AC18
	private void Method3000(ulong ulong_0, bool bool_0)
	{
		if (!bool_0 && ulong_0 <= 9UL)
		{
			this.textWriter2.Write((char)(48UL + ulong_0));
			return;
		}
		int count = this.Method3002(ulong_0, bool_0);
		this.textWriter2.Write(this.charArray, 0, count);
	}

	// Token: 0x060006B2 RID: 1714 RVA: 0x0004CA68 File Offset: 0x0004AC68
	private int Method3002(ulong ulong_0, bool bool_0)
	{
		if (ulong_0 <= 4294967295UL)
		{
			return this.Method3002((uint)ulong_0, bool_0);
		}
		this.Method2999();
		int num = GClass134.Method3211(ulong_0);
		if (bool_0)
		{
			num++;
			this.charArray[0] = '-';
		}
		int num2 = num;
		do
		{
			ulong num3 = ulong_0 / 10UL;
			ulong num4 = ulong_0 - num3 * 10UL;
			this.charArray[--num2] = (char)(48UL + num4);
			ulong_0 = num3;
		}
		while (ulong_0 != 0UL);
		return num;
	}

	// Token: 0x060006B3 RID: 1715 RVA: 0x0004CAE4 File Offset: 0x0004ACE4
	private void Method3000(int int_0)
	{
		if (int_0 >= 0 && int_0 <= 9)
		{
			this.textWriter2.Write((char)(48 + int_0));
			return;
		}
		bool flag = int_0 < 0;
		this.Method3000((uint)(flag ? (-(uint)int_0) : int_0), flag);
	}

	// Token: 0x060006B4 RID: 1716 RVA: 0x0004CB20 File Offset: 0x0004AD20
	private void Method3000(uint uint_0, bool bool_0)
	{
		if (!bool_0 && uint_0 <= 9U)
		{
			this.textWriter2.Write((char)(48U + uint_0));
			return;
		}
		int count = this.Method3002(uint_0, bool_0);
		this.textWriter2.Write(this.charArray, 0, count);
	}

	// Token: 0x060006B5 RID: 1717 RVA: 0x0004CB64 File Offset: 0x0004AD64
	private int Method3002(uint uint_0, bool bool_0)
	{
		this.Method2999();
		int num = GClass134.Method3211((ulong)uint_0);
		if (bool_0)
		{
			num++;
			this.charArray[0] = '-';
		}
		int num2 = num;
		do
		{
			uint num3 = uint_0 / 10U;
			uint num4 = uint_0 - num3 * 10U;
			this.charArray[--num2] = (char)(48U + num4);
			uint_0 = num3;
		}
		while (uint_0 != 0U);
		return num;
	}

	// Token: 0x04000476 RID: 1142
	[GAttribute17(1)]
	private readonly TextWriter textWriter2;

	// Token: 0x04000477 RID: 1143
	private GClass274 embeddedBase64Encoder;

	// Token: 0x04000478 RID: 1144
	private char charValue2;

	// Token: 0x04000479 RID: 1145
	private int number2;

	// Token: 0x0400047A RID: 1146
	private char charValue3;

	// Token: 0x0400047B RID: 1147
	private bool flag2;

	// Token: 0x0400047C RID: 1148
	private bool[] flagArray;

	// Token: 0x0400047D RID: 1149
	private char[] charArray;

	// Token: 0x0400047E RID: 1150
	private GInterface18<char> _recoveredType18542355;

	// Token: 0x0400047F RID: 1151
	private char[] charArray2;
}
