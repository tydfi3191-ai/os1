using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using System.Runtime.InteropServices;

// Token: 0x020000E0 RID: 224
[GAttribute17(0)]
[ComVisible(false)]
[GAttribute18(2)]
public abstract class GClass86 : IDisposable
{
	// Token: 0x1700004C RID: 76
	// (get) Token: 0x060005D4 RID: 1492 RVA: 0x000486F8 File Offset: 0x000468F8
	[GAttribute17(1)]
	public virtual string Path
	{
		[GAttribute18(1)]
		get
		{
			if (this.jsonPosition2.jsonContainerType2 == GEnum21.None)
			{
				return string.Empty;
			}
			GStruct29? gstruct;
			if (this.readerState != GClass86.GEnum22.ArrayStart && this.readerState != GClass86.GEnum22.ConstructorStart)
			{
				if (this.readerState != GClass86.GEnum22.ObjectStart)
				{
					gstruct = new GStruct29?(this.jsonPosition2);
					goto IL_47;
				}
			}
			gstruct = null;
			IL_47:
			GStruct29? nullable_ = gstruct;
			return GStruct29.Method3521(this.list3, nullable_);
		}
	}

	// Token: 0x1700004D RID: 77
	// (get) Token: 0x060005D5 RID: 1493 RVA: 0x000096EE File Offset: 0x000078EE
	// (set) Token: 0x060005D6 RID: 1494 RVA: 0x000096FF File Offset: 0x000078FF
	[GAttribute17(1)]
	public CultureInfo Culture
	{
		[GAttribute18(1)]
		get
		{
			return this.cultureInfo2 ?? CultureInfo.InvariantCulture;
		}
		[GAttribute18(1)]
		set
		{
			this.cultureInfo2 = value;
		}
	}

	// Token: 0x060005D7 RID: 1495 RVA: 0x00009708 File Offset: 0x00007908
	protected GClass86()
	{
		this.readerState = GClass86.GEnum22.Start;
		this.dateTimeZoneHandling2 = (GEnum16)3;
		this.dateParseHandling2 = (GEnum15)1;
		this.floatParseHandling2 = (GEnum19)0;
		this.nullable2 = new int?(64);
		this.SetCloseInput(true);
	}

	// Token: 0x060005D8 RID: 1496 RVA: 0x00009740 File Offset: 0x00007940
	protected GClass86.GEnum22 GetReaderState()
	{
		return this.readerState;
	}

	// Token: 0x060005D9 RID: 1497 RVA: 0x00009748 File Offset: 0x00007948
	public bool GetCloseInput()
	{
		return this.flag5;
	}

	// Token: 0x060005DA RID: 1498 RVA: 0x00009750 File Offset: 0x00007950
	public void SetCloseInput(bool bool_0)
	{
		this.flag5 = bool_0;
	}

	// Token: 0x060005DB RID: 1499 RVA: 0x00009759 File Offset: 0x00007959
	public bool GetSupportMultipleContent()
	{
		return this.flag6;
	}

	// Token: 0x060005DC RID: 1500 RVA: 0x00009761 File Offset: 0x00007961
	public void SetSupportMultipleContent(bool bool_0)
	{
		this.flag6 = bool_0;
	}

	// Token: 0x060005DD RID: 1501 RVA: 0x0000976A File Offset: 0x0000796A
	public virtual char GetQuoteChar()
	{
		return this.charValue3;
	}

	// Token: 0x060005DE RID: 1502 RVA: 0x00009772 File Offset: 0x00007972
	protected internal virtual void SetQuoteChar(char char_0)
	{
		this.charValue3 = char_0;
	}

	// Token: 0x060005DF RID: 1503 RVA: 0x0000977B File Offset: 0x0000797B
	public GEnum16 GetDateTimeZoneHandling()
	{
		return this.dateTimeZoneHandling2;
	}

	// Token: 0x060005E0 RID: 1504 RVA: 0x00009783 File Offset: 0x00007983
	public void SetDateTimeZoneHandling(GEnum16 genum16_0)
	{
		if (genum16_0 < (GEnum16)0 || genum16_0 > (GEnum16)3)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		this.dateTimeZoneHandling2 = genum16_0;
	}

	// Token: 0x060005E1 RID: 1505 RVA: 0x0000979F File Offset: 0x0000799F
	public GEnum15 GetDateParseHandling()
	{
		return this.dateParseHandling2;
	}

	// Token: 0x060005E2 RID: 1506 RVA: 0x000097A7 File Offset: 0x000079A7
	public void SetDateParseHandling(GEnum15 genum15_0)
	{
		if (genum15_0 < (GEnum15)0 || genum15_0 > (GEnum15)2)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		this.dateParseHandling2 = genum15_0;
	}

	// Token: 0x060005E3 RID: 1507 RVA: 0x000097C3 File Offset: 0x000079C3
	public GEnum19 GetFloatParseHandling()
	{
		return this.floatParseHandling2;
	}

	// Token: 0x060005E4 RID: 1508 RVA: 0x000097CB File Offset: 0x000079CB
	public void SetFloatParseHandling(GEnum19 genum19_0)
	{
		if (genum19_0 < (GEnum19)0 || genum19_0 > (GEnum19)1)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		this.floatParseHandling2 = genum19_0;
	}

	// Token: 0x060005E5 RID: 1509 RVA: 0x000097E7 File Offset: 0x000079E7
	public string GetDateFormatString()
	{
		return this.text7;
	}

	// Token: 0x060005E6 RID: 1510 RVA: 0x000097EF File Offset: 0x000079EF
	public void SetDateFormatString(string string_0)
	{
		this.text7 = string_0;
	}

	// Token: 0x060005E7 RID: 1511 RVA: 0x000097F8 File Offset: 0x000079F8
	public int? GetMaxDepth()
	{
		return this.nullable2;
	}

	// Token: 0x060005E8 RID: 1512 RVA: 0x0004875C File Offset: 0x0004695C
	public void SetMaxDepth(int? nullable_0)
	{
		int? num = nullable_0;
		if (num.GetValueOrDefault() <= 0 & num != null)
		{
			throw new ArgumentException("Value must be positive.", "#=zUkSU2UA=");
		}
		this.nullable2 = nullable_0;
	}

	// Token: 0x060005E9 RID: 1513 RVA: 0x00009800 File Offset: 0x00007A00
	public virtual GEnum108 GetTokenType()
	{
		return this.jsonToken3;
	}

	// Token: 0x060005EA RID: 1514 RVA: 0x00009808 File Offset: 0x00007A08
	public virtual object GetValue()
	{
		return this.value2;
	}

	// Token: 0x060005EB RID: 1515 RVA: 0x00009810 File Offset: 0x00007A10
	public virtual Type GetValueType()
	{
		object obj = this.value2;
		if (obj == null)
		{
			return null;
		}
		return obj.GetType();
	}

	// Token: 0x060005EC RID: 1516 RVA: 0x0004879C File Offset: 0x0004699C
	public virtual int GetDepth()
	{
		List<GStruct29> list = this.list3;
		int num = (list != null) ? list.Count : 0;
		if (!GClass71.IsStartToken(this.GetTokenType()) && this.jsonPosition2.jsonContainerType2 != GEnum21.None)
		{
			return num + 1;
		}
		return num;
	}

	// Token: 0x060005ED RID: 1517 RVA: 0x00009823 File Offset: 0x00007A23
	internal GStruct29 Method2806(int int_0)
	{
		if (this.list3 != null && int_0 < this.list3.Count)
		{
			return this.list3[int_0];
		}
		return this.jsonPosition2;
	}

	// Token: 0x060005EE RID: 1518 RVA: 0x000487DC File Offset: 0x000469DC
	private void Method2807(GEnum21 genum21_0)
	{
		this.Method2835();
		if (this.jsonPosition2.jsonContainerType2 == GEnum21.None)
		{
			this.jsonPosition2 = new GStruct29(genum21_0);
			return;
		}
		if (this.list3 == null)
		{
			this.list3 = new List<GStruct29>();
		}
		this.list3.Add(this.jsonPosition2);
		this.jsonPosition2 = new GStruct29(genum21_0);
		if (this.nullable2 != null)
		{
			int num = this.GetDepth() + 1;
			int? num2 = this.nullable2;
			if ((num > num2.GetValueOrDefault() & num2 != null) && !this.flag4)
			{
				this.flag4 = true;
				throw GException2.Method12886(this, "The reader's MaxDepth of {0} has been exceeded.".Method6825(CultureInfo.InvariantCulture, this.nullable2));
			}
		}
	}

	// Token: 0x060005EF RID: 1519 RVA: 0x00048898 File Offset: 0x00046A98
	private GEnum21 Method2808()
	{
		GStruct29 gstruct;
		if (this.list3 != null && this.list3.Count > 0)
		{
			gstruct = this.jsonPosition2;
			this.jsonPosition2 = this.list3[this.list3.Count - 1];
			this.list3.RemoveAt(this.list3.Count - 1);
		}
		else
		{
			gstruct = this.jsonPosition2;
			this.jsonPosition2 = default(GStruct29);
		}
		if (this.nullable2 != null)
		{
			int depth = this.GetDepth();
			int? num = this.nullable2;
			if (depth <= num.GetValueOrDefault() & num != null)
			{
				this.flag4 = false;
			}
		}
		return gstruct.jsonContainerType2;
	}

	// Token: 0x060005F0 RID: 1520 RVA: 0x0000984E File Offset: 0x00007A4E
	private GEnum21 GetRecoveredType24302792_2809()
	{
		return this.jsonPosition2.jsonContainerType2;
	}

	// Token: 0x060005F1 RID: 1521
	public abstract bool Read();

	// Token: 0x060005F2 RID: 1522 RVA: 0x0004894C File Offset: 0x00046B4C
	public virtual int? ReadAsInt32()
	{
		GEnum108 genum = this.Method2848();
		if (genum != GEnum108.None)
		{
			switch (genum)
			{
			case GEnum108.Integer:
			case GEnum108.Float:
			{
				object value = this.GetValue();
				if (value is int)
				{
					return new int?((int)value);
				}
				int num;
				if (value is BigInteger)
				{
					BigInteger value2 = (BigInteger)value;
					num = (int)value2;
				}
				else
				{
					try
					{
						num = Convert.ToInt32(value, CultureInfo.InvariantCulture);
					}
					catch (Exception exception_)
					{
						throw GException2.Method12886(this, "Could not convert to integer: {0}.".Method6825(CultureInfo.InvariantCulture, value), exception_);
					}
				}
				this.SetToken(GEnum108.Integer, num, false);
				return new int?(num);
			}
			case GEnum108.String:
			{
				string string_ = (string)this.GetValue();
				return this.Method2812(string_);
			}
			case GEnum108.Null:
			case GEnum108.EndArray:
				goto IL_E0;
			}
			throw GException2.Method12886(this, "Error reading integer. Unexpected token: {0}.".Method6825(CultureInfo.InvariantCulture, genum));
		}
		IL_E0:
		return null;
	}

	// Token: 0x060005F3 RID: 1523 RVA: 0x00048A54 File Offset: 0x00046C54
	internal int? Method2812(string string_0)
	{
		if (GClass164.Method6824(string_0))
		{
			this.SetToken(GEnum108.Null, null, false);
			return null;
		}
		int num;
		if (!int.TryParse(string_0, NumberStyles.Integer, this.Culture, out num))
		{
			this.SetToken(GEnum108.String, string_0, false);
			throw GException2.Method12886(this, "Could not convert string to integer: {0}.".Method6825(CultureInfo.InvariantCulture, string_0));
		}
		this.SetToken(GEnum108.Integer, num, false);
		return new int?(num);
	}

	// Token: 0x060005F4 RID: 1524 RVA: 0x00048AC4 File Offset: 0x00046CC4
	public virtual string ReadAsString()
	{
		GEnum108 genum = this.Method2848();
		if (genum <= GEnum108.String)
		{
			if (genum == GEnum108.None)
			{
				goto IL_A0;
			}
			if (genum == GEnum108.String)
			{
				return (string)this.GetValue();
			}
		}
		else
		{
			if (genum == GEnum108.Null)
			{
				goto IL_A0;
			}
			if (genum == GEnum108.EndArray)
			{
				goto IL_A0;
			}
		}
		if (GClass71.IsPrimitiveToken(genum))
		{
			object value = this.GetValue();
			if (value != null)
			{
				IFormattable formattable = value as IFormattable;
				string text;
				if (formattable != null)
				{
					text = formattable.ToString(null, this.Culture);
				}
				else
				{
					Uri uri = value as Uri;
					text = ((uri != null) ? uri.OriginalString : value.ToString());
				}
				string text2 = text;
				this.SetToken(GEnum108.String, text2, false);
				return text2;
			}
		}
		throw GException2.Method12886(this, "Error reading string. Unexpected token: {0}.".Method6825(CultureInfo.InvariantCulture, genum));
		IL_A0:
		return null;
	}

	// Token: 0x060005F5 RID: 1525 RVA: 0x00048B74 File Offset: 0x00046D74
	public virtual byte[] ReadAsBytes()
	{
		GEnum108 genum = this.Method2848();
		if (genum <= GEnum108.String)
		{
			switch (genum)
			{
			case GEnum108.None:
				goto IL_127;
			case GEnum108.StartObject:
			{
				this.Method2829();
				byte[] array = this.ReadAsBytes();
				this.Method2827();
				if (this.GetTokenType() != GEnum108.EndObject)
				{
					throw GException2.Method12886(this, "Error reading bytes. Unexpected token: {0}.".Method6825(CultureInfo.InvariantCulture, this.GetTokenType()));
				}
				this.SetToken(GEnum108.Bytes, array, false);
				return array;
			}
			case GEnum108.StartArray:
				return this.Method2815();
			default:
				if (genum == GEnum108.String)
				{
					string text = (string)this.GetValue();
					Guid guid;
					byte[] array2 = (text.Length == 0) ? GClass131.GetItemArray2540_3182<byte>() : ((!GClass111.Method1508(text, out guid)) ? Convert.FromBase64String(text) : guid.ToByteArray());
					this.SetToken(GEnum108.Bytes, array2, false);
					return array2;
				}
				break;
			}
		}
		else
		{
			if (genum == GEnum108.Null || genum == GEnum108.EndArray)
			{
				goto IL_127;
			}
			if (genum == GEnum108.Bytes)
			{
				object value = this.GetValue();
				if (value is Guid)
				{
					byte[] array3 = ((Guid)value).ToByteArray();
					this.SetToken(GEnum108.Bytes, array3, false);
					return array3;
				}
				return (byte[])this.GetValue();
			}
		}
		throw GException2.Method12886(this, "Error reading bytes. Unexpected token: {0}.".Method6825(CultureInfo.InvariantCulture, genum));
		IL_127:
		return null;
	}

	// Token: 0x060005F6 RID: 1526 RVA: 0x00048CAC File Offset: 0x00046EAC
	[GAttribute18(1)]
	internal byte[] Method2815()
	{
		List<byte> list = new List<byte>();
		do
		{
			if (!this.Read())
			{
				this.SetToken(GEnum108.None);
			}
		}
		while (!this.Method2816(list));
		byte[] array = list.ToArray();
		this.SetToken(GEnum108.Bytes, array, false);
		return array;
	}

	// Token: 0x060005F7 RID: 1527 RVA: 0x00048CF4 File Offset: 0x00046EF4
	[GAttribute18(1)]
	private bool Method2816(List<byte> list_0)
	{
		GEnum108 tokenType = this.GetTokenType();
		if (tokenType <= GEnum108.Comment)
		{
			if (tokenType == GEnum108.None)
			{
				throw GException2.Method12886(this, "Unexpected end when reading bytes.");
			}
			if (tokenType == GEnum108.Comment)
			{
				return false;
			}
		}
		else
		{
			if (tokenType == GEnum108.Integer)
			{
				list_0.Add(Convert.ToByte(this.GetValue(), CultureInfo.InvariantCulture));
				return false;
			}
			if (tokenType == GEnum108.EndArray)
			{
				return true;
			}
		}
		throw GException2.Method12886(this, "Unexpected token when reading bytes: {0}.".Method6825(CultureInfo.InvariantCulture, this.GetTokenType()));
	}

	// Token: 0x060005F8 RID: 1528 RVA: 0x00048D68 File Offset: 0x00046F68
	public virtual double? ReadAsDouble()
	{
		GEnum108 genum = this.Method2848();
		if (genum != GEnum108.None)
		{
			switch (genum)
			{
			case GEnum108.Integer:
			case GEnum108.Float:
			{
				object value = this.GetValue();
				if (value is double)
				{
					return new double?((double)value);
				}
				double num;
				if (value is BigInteger)
				{
					BigInteger value2 = (BigInteger)value;
					num = (double)value2;
				}
				else
				{
					num = Convert.ToDouble(value, CultureInfo.InvariantCulture);
				}
				double num2 = num;
				this.SetToken(GEnum108.Float, num2, false);
				return new double?(num2);
			}
			case GEnum108.String:
				return this.Method2818((string)this.GetValue());
			case GEnum108.Null:
			case GEnum108.EndArray:
				goto IL_BB;
			}
			throw GException2.Method12886(this, "Error reading double. Unexpected token: {0}.".Method6825(CultureInfo.InvariantCulture, genum));
		}
		IL_BB:
		return null;
	}

	// Token: 0x060005F9 RID: 1529 RVA: 0x00048E3C File Offset: 0x0004703C
	internal double? Method2818(string string_0)
	{
		if (GClass164.Method6824(string_0))
		{
			this.SetToken(GEnum108.Null, null, false);
			return null;
		}
		double num;
		if (!double.TryParse(string_0, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands | NumberStyles.AllowExponent, this.Culture, out num))
		{
			this.SetToken(GEnum108.String, string_0, false);
			throw GException2.Method12886(this, "Could not convert string to double: {0}.".Method6825(CultureInfo.InvariantCulture, string_0));
		}
		this.SetToken(GEnum108.Float, num, false);
		return new double?(num);
	}

	// Token: 0x060005FA RID: 1530 RVA: 0x00048EB0 File Offset: 0x000470B0
	public virtual bool? ReadAsBoolean()
	{
		GEnum108 genum = this.Method2848();
		if (genum != GEnum108.None)
		{
			switch (genum)
			{
			case GEnum108.Integer:
			case GEnum108.Float:
			{
				object value = this.GetValue();
				bool flag;
				if (value is BigInteger)
				{
					BigInteger left = (BigInteger)value;
					flag = (left != 0L);
				}
				else
				{
					flag = Convert.ToBoolean(this.GetValue(), CultureInfo.InvariantCulture);
				}
				bool flag2 = flag;
				this.SetToken(GEnum108.Boolean, flag2, false);
				return new bool?(flag2);
			}
			case GEnum108.String:
				return this.Method2820((string)this.GetValue());
			case GEnum108.Boolean:
				return new bool?((bool)this.GetValue());
			case GEnum108.Null:
			case GEnum108.EndArray:
				goto IL_C7;
			}
			throw GException2.Method12886(this, "Error reading boolean. Unexpected token: {0}.".Method6825(CultureInfo.InvariantCulture, genum));
		}
		IL_C7:
		return null;
	}

	// Token: 0x060005FB RID: 1531 RVA: 0x00048F90 File Offset: 0x00047190
	internal bool? Method2820(string string_0)
	{
		if (GClass164.Method6824(string_0))
		{
			this.SetToken(GEnum108.Null, null, false);
			return null;
		}
		bool flag;
		if (!bool.TryParse(string_0, out flag))
		{
			this.SetToken(GEnum108.String, string_0, false);
			throw GException2.Method12886(this, "Could not convert string to boolean: {0}.".Method6825(CultureInfo.InvariantCulture, string_0));
		}
		this.SetToken(GEnum108.Boolean, flag, false);
		return new bool?(flag);
	}

	// Token: 0x060005FC RID: 1532 RVA: 0x00048FFC File Offset: 0x000471FC
	public virtual decimal? ReadAsDecimal()
	{
		GEnum108 genum = this.Method2848();
		if (genum != GEnum108.None)
		{
			switch (genum)
			{
			case GEnum108.Integer:
			case GEnum108.Float:
			{
				object value = this.GetValue();
				if (value is decimal)
				{
					return new decimal?((decimal)value);
				}
				decimal num;
				if (value is BigInteger)
				{
					BigInteger value2 = (BigInteger)value;
					num = (decimal)value2;
				}
				else
				{
					try
					{
						num = Convert.ToDecimal(value, CultureInfo.InvariantCulture);
					}
					catch (Exception exception_)
					{
						throw GException2.Method12886(this, "Could not convert to decimal: {0}.".Method6825(CultureInfo.InvariantCulture, value), exception_);
					}
				}
				this.SetToken(GEnum108.Float, num, false);
				return new decimal?(num);
			}
			case GEnum108.String:
				return this.Method2822((string)this.GetValue());
			case GEnum108.Null:
			case GEnum108.EndArray:
				goto IL_DC;
			}
			throw GException2.Method12886(this, "Error reading decimal. Unexpected token: {0}.".Method6825(CultureInfo.InvariantCulture, genum));
		}
		IL_DC:
		return null;
	}

	// Token: 0x060005FD RID: 1533 RVA: 0x00049100 File Offset: 0x00047300
	internal decimal? Method2822(string string_0)
	{
		if (GClass164.Method6824(string_0))
		{
			this.SetToken(GEnum108.Null, null, false);
			return null;
		}
		decimal num;
		if (decimal.TryParse(string_0, NumberStyles.Number, this.Culture, out num))
		{
			this.SetToken(GEnum108.Float, num, false);
			return new decimal?(num);
		}
		if (GClass111.Method1507(string_0.ToCharArray(), 0, string_0.Length, out num) == (GEnum37)1)
		{
			this.SetToken(GEnum108.Float, num, false);
			return new decimal?(num);
		}
		this.SetToken(GEnum108.String, string_0, false);
		throw GException2.Method12886(this, "Could not convert string to decimal: {0}.".Method6825(CultureInfo.InvariantCulture, string_0));
	}

	// Token: 0x060005FE RID: 1534 RVA: 0x000491A0 File Offset: 0x000473A0
	public virtual DateTime? ReadAsDateTime()
	{
		GEnum108 genum = this.Method2848();
		if (genum <= GEnum108.String)
		{
			if (genum == GEnum108.None)
			{
				goto IL_97;
			}
			if (genum == GEnum108.String)
			{
				return this.Method2824((string)this.GetValue());
			}
		}
		else
		{
			if (genum == GEnum108.Null || genum == GEnum108.EndArray)
			{
				goto IL_97;
			}
			if (genum == GEnum108.Date)
			{
				object value = this.GetValue();
				if (value is DateTimeOffset)
				{
					this.SetToken(GEnum108.Date, ((DateTimeOffset)value).DateTime, false);
				}
				return new DateTime?((DateTime)this.GetValue());
			}
		}
		throw GException2.Method12886(this, "Error reading date. Unexpected token: {0}.".Method6825(CultureInfo.InvariantCulture, this.GetTokenType()));
		IL_97:
		return null;
	}

	// Token: 0x060005FF RID: 1535 RVA: 0x00049250 File Offset: 0x00047450
	internal DateTime? Method2824(string string_0)
	{
		if (GClass164.Method6824(string_0))
		{
			this.SetToken(GEnum108.Null, null, false);
			return null;
		}
		DateTime dateTime;
		if (GClass125.Method2121(string_0, this.GetDateTimeZoneHandling(), this.text7, this.Culture, out dateTime))
		{
			dateTime = GClass125.Method2108(dateTime, this.GetDateTimeZoneHandling());
			this.SetToken(GEnum108.Date, dateTime, false);
			return new DateTime?(dateTime);
		}
		if (!DateTime.TryParse(string_0, this.Culture, DateTimeStyles.RoundtripKind, out dateTime))
		{
			throw GException2.Method12886(this, "Could not convert string to DateTime: {0}.".Method6825(CultureInfo.InvariantCulture, string_0));
		}
		dateTime = GClass125.Method2108(dateTime, this.GetDateTimeZoneHandling());
		this.SetToken(GEnum108.Date, dateTime, false);
		return new DateTime?(dateTime);
	}

	// Token: 0x06000600 RID: 1536 RVA: 0x00049308 File Offset: 0x00047508
	public virtual DateTimeOffset? ReadAsDateTimeOffset()
	{
		GEnum108 genum = this.Method2848();
		if (genum <= GEnum108.String)
		{
			if (genum == GEnum108.None)
			{
				goto IL_95;
			}
			if (genum == GEnum108.String)
			{
				string string_ = (string)this.GetValue();
				return this.Method2826(string_);
			}
		}
		else
		{
			if (genum == GEnum108.Null || genum == GEnum108.EndArray)
			{
				goto IL_95;
			}
			if (genum == GEnum108.Date)
			{
				object value = this.GetValue();
				if (value is DateTime)
				{
					DateTime dateTime = (DateTime)value;
					this.SetToken(GEnum108.Date, new DateTimeOffset(dateTime), false);
				}
				return new DateTimeOffset?((DateTimeOffset)this.GetValue());
			}
		}
		throw GException2.Method12886(this, "Error reading date. Unexpected token: {0}.".Method6825(CultureInfo.InvariantCulture, genum));
		IL_95:
		return null;
	}

	// Token: 0x06000601 RID: 1537 RVA: 0x000493B4 File Offset: 0x000475B4
	internal DateTimeOffset? Method2826(string string_0)
	{
		if (GClass164.Method6824(string_0))
		{
			this.SetToken(GEnum108.Null, null, false);
			return null;
		}
		DateTimeOffset dateTimeOffset;
		if (GClass125.Method2123(string_0, this.text7, this.Culture, out dateTimeOffset))
		{
			this.SetToken(GEnum108.Date, dateTimeOffset, false);
			return new DateTimeOffset?(dateTimeOffset);
		}
		if (!DateTimeOffset.TryParse(string_0, this.Culture, DateTimeStyles.RoundtripKind, out dateTimeOffset))
		{
			this.SetToken(GEnum108.String, string_0, false);
			throw GException2.Method12886(this, "Could not convert string to DateTimeOffset: {0}.".Method6825(CultureInfo.InvariantCulture, string_0));
		}
		this.SetToken(GEnum108.Date, dateTimeOffset, false);
		return new DateTimeOffset?(dateTimeOffset);
	}

	// Token: 0x06000602 RID: 1538 RVA: 0x0000985B File Offset: 0x00007A5B
	internal void Method2827()
	{
		if (!this.Read())
		{
			throw this.Method2828();
		}
	}

	// Token: 0x06000603 RID: 1539 RVA: 0x0000986C File Offset: 0x00007A6C
	[GAttribute18(1)]
	internal GException2 Method2828()
	{
		return GException2.Method12886(this, "Unexpected end when reading JSON.");
	}

	// Token: 0x06000604 RID: 1540 RVA: 0x00049454 File Offset: 0x00047654
	internal void Method2829()
	{
		this.Method2827();
		if (this.GetValue() != null && this.GetValue().ToString() == "$type")
		{
			this.Method2827();
			if (this.GetValue() != null && this.GetValue().ToString().StartsWith("System.Byte[]", StringComparison.Ordinal))
			{
				this.Method2827();
				if (this.GetValue().ToString() == "$value")
				{
					return;
				}
			}
		}
		throw GException2.Method12886(this, "Error reading bytes. Unexpected token: {0}.".Method6825(CultureInfo.InvariantCulture, GEnum108.StartObject));
	}

	// Token: 0x06000605 RID: 1541 RVA: 0x000494E8 File Offset: 0x000476E8
	public void Skip()
	{
		if (this.GetTokenType() == GEnum108.PropertyName)
		{
			this.Read();
		}
		if (GClass71.IsStartToken(this.GetTokenType()))
		{
			int depth = this.GetDepth();
			while (this.Read() && depth < this.GetDepth())
			{
			}
		}
	}

	// Token: 0x06000606 RID: 1542 RVA: 0x00009879 File Offset: 0x00007A79
	protected void SetToken(GEnum108 genum108_0)
	{
		this.SetToken(genum108_0, null, true);
	}

	// Token: 0x06000607 RID: 1543 RVA: 0x00009884 File Offset: 0x00007A84
	protected void SetToken(GEnum108 genum108_0, object object_0)
	{
		this.SetToken(genum108_0, object_0, true);
	}

	// Token: 0x06000608 RID: 1544 RVA: 0x0004952C File Offset: 0x0004772C
	protected void SetToken(GEnum108 genum108_0, object object_0, bool bool_0)
	{
		this.jsonToken3 = genum108_0;
		this.value2 = object_0;
		switch (genum108_0)
		{
		case GEnum108.StartObject:
			this.readerState = GClass86.GEnum22.ObjectStart;
			this.Method2807(GEnum21.Object);
			return;
		case GEnum108.StartArray:
			this.readerState = GClass86.GEnum22.ArrayStart;
			this.Method2807(GEnum21.Array);
			return;
		case GEnum108.StartConstructor:
			this.readerState = GClass86.GEnum22.ConstructorStart;
			this.Method2807(GEnum21.Constructor);
			return;
		case GEnum108.PropertyName:
			this.readerState = GClass86.GEnum22.Property;
			this.jsonPosition2.text3 = (string)object_0;
			return;
		case GEnum108.Comment:
			break;
		case GEnum108.Raw:
		case GEnum108.Integer:
		case GEnum108.Float:
		case GEnum108.String:
		case GEnum108.Boolean:
		case GEnum108.Null:
		case GEnum108.Undefined:
		case GEnum108.Date:
		case GEnum108.Bytes:
			this.Method2834(bool_0);
			break;
		case GEnum108.EndObject:
			this.Method2836(GEnum108.EndObject);
			return;
		case GEnum108.EndArray:
			this.Method2836(GEnum108.EndArray);
			return;
		case GEnum108.EndConstructor:
			this.Method2836(GEnum108.EndConstructor);
			return;
		default:
			return;
		}
	}

	// Token: 0x06000609 RID: 1545 RVA: 0x0000988F File Offset: 0x00007A8F
	internal void Method2834(bool bool_0)
	{
		if (this.GetRecoveredType24302792_2809() == GEnum21.None && !this.GetSupportMultipleContent())
		{
			this.SetRecoveredType04882230_2838();
		}
		else
		{
			this.readerState = GClass86.GEnum22.PostValue;
		}
		if (bool_0)
		{
			this.Method2835();
		}
	}

	// Token: 0x0600060A RID: 1546 RVA: 0x000098B9 File Offset: 0x00007AB9
	private void Method2835()
	{
		if (this.jsonPosition2.flag)
		{
			this.jsonPosition2.number = this.jsonPosition2.number + 1;
		}
	}

	// Token: 0x0600060B RID: 1547 RVA: 0x00049600 File Offset: 0x00047800
	private void Method2836(GEnum108 genum108_0)
	{
		GEnum21 genum = this.Method2808();
		if (this.Method2839(genum108_0) != genum)
		{
			throw GException2.Method12886(this, "JsonToken {0} is not valid for closing JsonType {1}.".Method6825(CultureInfo.InvariantCulture, genum108_0, genum));
		}
		if (this.GetRecoveredType24302792_2809() == GEnum21.None && !this.GetSupportMultipleContent())
		{
			this.SetRecoveredType04882230_2838();
			return;
		}
		this.readerState = GClass86.GEnum22.PostValue;
	}

	// Token: 0x0600060C RID: 1548 RVA: 0x00049660 File Offset: 0x00047860
	protected void Method2837()
	{
		GEnum21 recoveredType24302792_ = this.GetRecoveredType24302792_2809();
		switch (recoveredType24302792_)
		{
		case GEnum21.None:
			this.SetRecoveredType04882230_2838();
			return;
		case GEnum21.Object:
			this.readerState = GClass86.GEnum22.Object;
			return;
		case GEnum21.Array:
			this.readerState = GClass86.GEnum22.Array;
			return;
		case GEnum21.Constructor:
			this.readerState = GClass86.GEnum22.Constructor;
			return;
		default:
			throw GException2.Method12886(this, "While setting the reader state back to current object an unexpected JsonType was encountered: {0}".Method6825(CultureInfo.InvariantCulture, recoveredType24302792_));
		}
	}

	// Token: 0x0600060D RID: 1549 RVA: 0x000098D8 File Offset: 0x00007AD8
	private void SetRecoveredType04882230_2838()
	{
		this.readerState = ((!this.GetSupportMultipleContent()) ? GClass86.GEnum22.Finished : GClass86.GEnum22.Start);
	}

	// Token: 0x0600060E RID: 1550 RVA: 0x000496C8 File Offset: 0x000478C8
	private GEnum21 Method2839(GEnum108 genum108_0)
	{
		GEnum21 result;
		switch (genum108_0)
		{
		case GEnum108.EndObject:
			result = GEnum21.Object;
			break;
		case GEnum108.EndArray:
			result = GEnum21.Array;
			break;
		case GEnum108.EndConstructor:
			result = GEnum21.Constructor;
			break;
		default:
			throw GException2.Method12886(this, "Not a valid close JsonToken: {0}".Method6825(CultureInfo.InvariantCulture, genum108_0));
		}
		return result;
	}

	// Token: 0x0600060F RID: 1551 RVA: 0x000098ED File Offset: 0x00007AED
	private void Method2840()
	{
		this.Method2841(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06000610 RID: 1552 RVA: 0x000098FC File Offset: 0x00007AFC
	void IDisposable.Dispose()
	{
		this.Method2840();
	}

	// Token: 0x06000611 RID: 1553 RVA: 0x00009904 File Offset: 0x00007B04
	protected virtual void Method2841(bool bool_0)
	{
		if (this.readerState != GClass86.GEnum22.Closed && bool_0)
		{
			this.Close();
		}
	}

	// Token: 0x06000612 RID: 1554 RVA: 0x0000991C File Offset: 0x00007B1C
	public virtual void Close()
	{
		this.readerState = GClass86.GEnum22.Closed;
		this.jsonToken3 = GEnum108.None;
		this.value2 = null;
	}

	// Token: 0x06000613 RID: 1555 RVA: 0x00009933 File Offset: 0x00007B33
	internal void Method2843()
	{
		if (!this.Read())
		{
			throw GException3.Method1687(this, "Unexpected end when reading JSON.");
		}
	}

	// Token: 0x06000614 RID: 1556 RVA: 0x00009949 File Offset: 0x00007B49
	internal void Method2844(GClass262 gclass262_0, bool bool_0)
	{
		if (!this.Method2845(gclass262_0, bool_0))
		{
			throw GException3.Method1687(this, "Unexpected end when reading JSON.");
		}
	}

	// Token: 0x06000615 RID: 1557 RVA: 0x00049714 File Offset: 0x00047914
	internal bool Method2845(GClass262 gclass262_0, bool bool_0)
	{
		if (bool_0)
		{
			return this.Read();
		}
		if (gclass262_0 != null)
		{
			switch (gclass262_0.internalReadType)
			{
			case (GEnum52)0:
				goto IL_48;
			case (GEnum52)1:
				this.ReadAsInt32();
				break;
			case (GEnum52)2:
			{
				bool result = this.Method2846();
				if (this.GetTokenType() == GEnum108.Undefined)
				{
					string string_ = "An undefined token is not a valid {0}.";
					IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
					Type object_;
					if (gclass262_0 != null)
					{
						if ((object_ = gclass262_0.GetUnderlyingType()) != null)
						{
							goto IL_8D;
						}
					}
					object_ = typeof(long);
					IL_8D:
					throw GException2.Method12886(this, string_.Method6825(invariantCulture, object_));
				}
				return result;
			}
			case (GEnum52)3:
				this.ReadAsBytes();
				break;
			case (GEnum52)4:
				this.ReadAsString();
				break;
			case (GEnum52)5:
				this.ReadAsDecimal();
				break;
			case (GEnum52)6:
				this.ReadAsDateTime();
				break;
			case (GEnum52)7:
				this.ReadAsDateTimeOffset();
				break;
			case (GEnum52)8:
				this.ReadAsDouble();
				break;
			case (GEnum52)9:
				this.ReadAsBoolean();
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			return this.GetTokenType() > GEnum108.None;
		}
		IL_48:
		return this.Method2846();
	}

	// Token: 0x06000616 RID: 1558 RVA: 0x00009961 File Offset: 0x00007B61
	internal bool Method2846()
	{
		return this.Read() && this.Method2847();
	}

	// Token: 0x06000617 RID: 1559 RVA: 0x00049800 File Offset: 0x00047A00
	internal bool Method2847()
	{
		GEnum108 tokenType = this.GetTokenType();
		while (tokenType == GEnum108.None || tokenType == GEnum108.Comment)
		{
			if (!this.Read())
			{
				return false;
			}
			tokenType = this.GetTokenType();
		}
		return true;
	}

	// Token: 0x06000618 RID: 1560 RVA: 0x00049838 File Offset: 0x00047A38
	private GEnum108 Method2848()
	{
		while (this.Read())
		{
			GEnum108 tokenType = this.GetTokenType();
			if (tokenType != GEnum108.Comment)
			{
				return tokenType;
			}
		}
		this.SetToken(GEnum108.None);
		return GEnum108.None;
	}

	// Token: 0x0400044B RID: 1099
	private GEnum108 jsonToken3;

	// Token: 0x0400044C RID: 1100
	private object value2;

	// Token: 0x0400044D RID: 1101
	internal char charValue3;

	// Token: 0x0400044E RID: 1102
	internal GClass86.GEnum22 readerState;

	// Token: 0x0400044F RID: 1103
	private GStruct29 jsonPosition2;

	// Token: 0x04000450 RID: 1104
	private CultureInfo cultureInfo2;

	// Token: 0x04000451 RID: 1105
	private GEnum16 dateTimeZoneHandling2;

	// Token: 0x04000452 RID: 1106
	private int? nullable2;

	// Token: 0x04000453 RID: 1107
	private bool flag4;

	// Token: 0x04000454 RID: 1108
	internal GEnum15 dateParseHandling2;

	// Token: 0x04000455 RID: 1109
	internal GEnum19 floatParseHandling2;

	// Token: 0x04000456 RID: 1110
	private string text7;

	// Token: 0x04000457 RID: 1111
	private List<GStruct29> list3;

	// Token: 0x04000458 RID: 1112
	private bool flag5;

	// Token: 0x04000459 RID: 1113
	private bool flag6;

	// Token: 0x020000E1 RID: 225
	[GAttribute18(0)]
	public enum GEnum22
	{
		// Token: 0x0400045B RID: 1115
		Start,
		// Token: 0x0400045C RID: 1116
		Complete,
		// Token: 0x0400045D RID: 1117
		Property,
		// Token: 0x0400045E RID: 1118
		ObjectStart,
		// Token: 0x0400045F RID: 1119
		Object,
		// Token: 0x04000460 RID: 1120
		ArrayStart,
		// Token: 0x04000461 RID: 1121
		Array,
		// Token: 0x04000462 RID: 1122
		Closed,
		// Token: 0x04000463 RID: 1123
		PostValue,
		// Token: 0x04000464 RID: 1124
		ConstructorStart,
		// Token: 0x04000465 RID: 1125
		Constructor,
		// Token: 0x04000466 RID: 1126
		Error,
		// Token: 0x04000467 RID: 1127
		Finished
	}
}
