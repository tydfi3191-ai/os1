using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Globalization;
using System.Linq.Expressions;
using System.Numerics;
using System.Runtime.InteropServices;

// Token: 0x020003C1 RID: 961
[GAttribute17(0)]
[ComVisible(false)]
[GAttribute18(2)]
public class GClass501 : GClass495, IConvertible, IComparable, IFormattable, IEquatable<GClass501>, IComparable<GClass501>
{
	// Token: 0x17000212 RID: 530
	// (get) Token: 0x06001E79 RID: 7801 RVA: 0x000090C4 File Offset: 0x000072C4
	public override bool HasValues
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000213 RID: 531
	// (get) Token: 0x06001E7A RID: 7802 RVA: 0x000192E7 File Offset: 0x000174E7
	public override GEnum49 Type
	{
		get
		{
			return this._recoveredType197110907;
		}
	}

	// Token: 0x17000214 RID: 532
	// (get) Token: 0x06001E7B RID: 7803 RVA: 0x000192EF File Offset: 0x000174EF
	// (set) Token: 0x06001E7C RID: 7804 RVA: 0x0009C928 File Offset: 0x0009AB28
	public new object Value
	{
		get
		{
			return this.value8;
		}
		set
		{
			object obj = this.value8;
			Type left = (obj != null) ? obj.GetType() : null;
			Type right = (value != null) ? value.GetType() : null;
			if (left != right)
			{
				this._recoveredType197110907 = GClass501.Method14362(new GEnum49?(this._recoveredType197110907), value);
			}
			this.value8 = value;
		}
	}

	// Token: 0x06001E7D RID: 7805 RVA: 0x000192F7 File Offset: 0x000174F7
	internal GClass501(object object_0, GEnum49 genum49_0)
	{
		this.value8 = object_0;
		this._recoveredType197110907 = genum49_0;
	}

	// Token: 0x06001E7E RID: 7806 RVA: 0x0001930D File Offset: 0x0001750D
	[GAttribute18(1)]
	internal GClass501(GClass501 gclass501_0, [GAttribute17(2)] GClass150 gclass150_0) : this(gclass501_0.Value, gclass501_0.Type)
	{
		if (gclass150_0 == null || gclass150_0.GetFlag3606_4588())
		{
			base.Method14353(this, gclass501_0);
		}
	}

	// Token: 0x06001E7F RID: 7807 RVA: 0x00019334 File Offset: 0x00017534
	[GAttribute18(1)]
	public GClass501(GClass501 gclass501_0) : this(gclass501_0.Value, gclass501_0.Type)
	{
	}

	// Token: 0x06001E80 RID: 7808 RVA: 0x00019348 File Offset: 0x00017548
	public GClass501(long long_0) : this(GClass133.Method3206(long_0), GEnum49.Integer)
	{
	}

	// Token: 0x06001E81 RID: 7809 RVA: 0x00019357 File Offset: 0x00017557
	public GClass501(decimal decimal_0) : this(GClass133.Method3206(decimal_0), GEnum49.Float)
	{
	}

	// Token: 0x06001E82 RID: 7810 RVA: 0x00019366 File Offset: 0x00017566
	public GClass501(char char_0) : this(char_0, GEnum49.String)
	{
	}

	// Token: 0x06001E83 RID: 7811 RVA: 0x00019375 File Offset: 0x00017575
	[CLSCompliant(false)]
	public GClass501(ulong ulong_0) : this(ulong_0, GEnum49.Integer)
	{
	}

	// Token: 0x06001E84 RID: 7812 RVA: 0x00019384 File Offset: 0x00017584
	public GClass501(double double_0) : this(GClass133.Method3206(double_0), GEnum49.Float)
	{
	}

	// Token: 0x06001E85 RID: 7813 RVA: 0x00019393 File Offset: 0x00017593
	public GClass501(float float_0) : this(float_0, GEnum49.Float)
	{
	}

	// Token: 0x06001E86 RID: 7814 RVA: 0x000193A2 File Offset: 0x000175A2
	public GClass501(DateTime dateTime_0) : this(dateTime_0, GEnum49.Date)
	{
	}

	// Token: 0x06001E87 RID: 7815 RVA: 0x000193B2 File Offset: 0x000175B2
	public GClass501(DateTimeOffset dateTimeOffset_0) : this(dateTimeOffset_0, GEnum49.Date)
	{
	}

	// Token: 0x06001E88 RID: 7816 RVA: 0x000193C2 File Offset: 0x000175C2
	public GClass501(bool bool_0) : this(GClass133.Method3206(bool_0), GEnum49.Boolean)
	{
	}

	// Token: 0x06001E89 RID: 7817 RVA: 0x000193D2 File Offset: 0x000175D2
	public GClass501(string string_0) : this(string_0, GEnum49.String)
	{
	}

	// Token: 0x06001E8A RID: 7818 RVA: 0x000193DC File Offset: 0x000175DC
	public GClass501(Guid guid_0) : this(guid_0, GEnum49.Guid)
	{
	}

	// Token: 0x06001E8B RID: 7819 RVA: 0x000193EC File Offset: 0x000175EC
	public GClass501(Uri uri_0) : this(uri_0, (uri_0 != null) ? GEnum49.Uri : GEnum49.Null)
	{
	}

	// Token: 0x06001E8C RID: 7820 RVA: 0x00019404 File Offset: 0x00017604
	public GClass501(TimeSpan timeSpan_0) : this(timeSpan_0, GEnum49.TimeSpan)
	{
	}

	// Token: 0x06001E8D RID: 7821 RVA: 0x0009C97C File Offset: 0x0009AB7C
	public GClass501(object object_0) : this(object_0, GClass501.Method14362(null, object_0))
	{
	}

	// Token: 0x06001E8E RID: 7822 RVA: 0x0009C9A0 File Offset: 0x0009ABA0
	[GAttribute18(1)]
	internal override bool Method14356(GClass495 gclass495_0)
	{
		GClass501 gclass = gclass495_0 as GClass501;
		return gclass != null && (gclass == this || GClass501.Method14365(this, gclass));
	}

	// Token: 0x06001E8F RID: 7823 RVA: 0x0009C9C8 File Offset: 0x0009ABC8
	[GAttribute18(1)]
	private static int Method14357(BigInteger bigInteger_0, object object_0)
	{
		int num = bigInteger_0.CompareTo(GClass111.Method1496(object_0));
		if (num != 0)
		{
			return num;
		}
		if (object_0 is decimal)
		{
			decimal num2 = (decimal)object_0;
			return 0m.CompareTo(Math.Abs(num2 - Math.Truncate(num2)));
		}
		if (!(object_0 is double) && !(object_0 is float))
		{
			return num;
		}
		double num3 = Convert.ToDouble(object_0, CultureInfo.InvariantCulture);
		return 0.0.CompareTo(Math.Abs(num3 - Math.Truncate(num3)));
	}

	// Token: 0x06001E90 RID: 7824 RVA: 0x0009CA54 File Offset: 0x0009AC54
	internal static int Method14358(GEnum49 genum49_0, object object_0, object object_1)
	{
		if (object_0 == object_1)
		{
			return 0;
		}
		if (object_1 == null)
		{
			return 1;
		}
		if (object_0 == null)
		{
			return -1;
		}
		switch (genum49_0)
		{
		case GEnum49.Comment:
		case GEnum49.String:
		case GEnum49.Raw:
		{
			string strA = Convert.ToString(object_0, CultureInfo.InvariantCulture);
			string strB = Convert.ToString(object_1, CultureInfo.InvariantCulture);
			return string.CompareOrdinal(strA, strB);
		}
		case GEnum49.Integer:
			if (object_0 is BigInteger)
			{
				BigInteger bigInteger_ = (BigInteger)object_0;
				return GClass501.Method14357(bigInteger_, object_1);
			}
			if (object_1 is BigInteger)
			{
				BigInteger bigInteger_2 = (BigInteger)object_1;
				return -GClass501.Method14357(bigInteger_2, object_0);
			}
			if (object_0 is ulong || object_1 is ulong || object_0 is decimal || object_1 is decimal)
			{
				return Convert.ToDecimal(object_0, CultureInfo.InvariantCulture).CompareTo(Convert.ToDecimal(object_1, CultureInfo.InvariantCulture));
			}
			if (!(object_0 is float) && !(object_1 is float) && !(object_0 is double) && !(object_1 is double))
			{
				return Convert.ToInt64(object_0, CultureInfo.InvariantCulture).CompareTo(Convert.ToInt64(object_1, CultureInfo.InvariantCulture));
			}
			return GClass501.Method14359(object_0, object_1);
		case GEnum49.Float:
			if (object_0 is BigInteger)
			{
				BigInteger bigInteger_3 = (BigInteger)object_0;
				return GClass501.Method14357(bigInteger_3, object_1);
			}
			if (object_1 is BigInteger)
			{
				BigInteger bigInteger_4 = (BigInteger)object_1;
				return -GClass501.Method14357(bigInteger_4, object_0);
			}
			if (!(object_0 is ulong) && !(object_1 is ulong) && !(object_0 is decimal) && !(object_1 is decimal))
			{
				return GClass501.Method14359(object_0, object_1);
			}
			return Convert.ToDecimal(object_0, CultureInfo.InvariantCulture).CompareTo(Convert.ToDecimal(object_1, CultureInfo.InvariantCulture));
		case GEnum49.Boolean:
		{
			bool flag = Convert.ToBoolean(object_0, CultureInfo.InvariantCulture);
			bool value = Convert.ToBoolean(object_1, CultureInfo.InvariantCulture);
			return flag.CompareTo(value);
		}
		case GEnum49.Date:
		{
			if (object_0 is DateTime)
			{
				DateTime dateTime = (DateTime)object_0;
				DateTime value2 = (!(object_1 is DateTimeOffset)) ? Convert.ToDateTime(object_1, CultureInfo.InvariantCulture) : ((DateTimeOffset)object_1).DateTime;
				return dateTime.CompareTo(value2);
			}
			DateTimeOffset dateTimeOffset = (DateTimeOffset)object_0;
			DateTimeOffset other = (!(object_1 is DateTimeOffset)) ? new DateTimeOffset(Convert.ToDateTime(object_1, CultureInfo.InvariantCulture)) : ((DateTimeOffset)object_1);
			return dateTimeOffset.CompareTo(other);
		}
		case GEnum49.Bytes:
		{
			byte[] array = object_1 as byte[];
			if (array == null)
			{
				throw new ArgumentException("Object must be of type byte[].");
			}
			return GClass221.Method11631(object_0 as byte[], array);
		}
		case GEnum49.Guid:
		{
			if (!(object_1 is Guid))
			{
				throw new ArgumentException("Object must be of type Guid.");
			}
			Guid guid = (Guid)object_0;
			Guid value3 = (Guid)object_1;
			return guid.CompareTo(value3);
		}
		case GEnum49.Uri:
		{
			Uri uri = object_1 as Uri;
			if (uri == null)
			{
				throw new ArgumentException("Object must be of type Uri.");
			}
			Uri uri2 = (Uri)object_0;
			return Comparer<string>.Default.Compare(uri2.ToString(), uri.ToString());
		}
		case GEnum49.TimeSpan:
		{
			if (!(object_1 is TimeSpan))
			{
				throw new ArgumentException("Object must be of type TimeSpan.");
			}
			TimeSpan timeSpan = (TimeSpan)object_0;
			TimeSpan value4 = (TimeSpan)object_1;
			return timeSpan.CompareTo(value4);
		}
		}
		throw GClass221.Method11629("valueType", genum49_0, "Unexpected value type: {0}".Method6825(CultureInfo.InvariantCulture, genum49_0));
	}

	// Token: 0x06001E91 RID: 7825 RVA: 0x0009CD7C File Offset: 0x0009AF7C
	[GAttribute18(1)]
	private static int Method14359(object object_0, object object_1)
	{
		double double_ = Convert.ToDouble(object_0, CultureInfo.InvariantCulture);
		double num = Convert.ToDouble(object_1, CultureInfo.InvariantCulture);
		if (GClass134.Method3216(double_, num))
		{
			return 0;
		}
		return double_.CompareTo(num);
	}

	// Token: 0x06001E92 RID: 7826 RVA: 0x0009CDB4 File Offset: 0x0009AFB4
	private static bool Method14360(ExpressionType expressionType_0, object object_0, object object_1, out object object_2)
	{
		if (object_0 is string || object_1 is string)
		{
			if (expressionType_0 != ExpressionType.Add)
			{
				if (expressionType_0 != ExpressionType.AddAssign)
				{
					goto IL_20;
				}
			}
			object_2 = ((object_0 != null) ? object_0.ToString() : null) + ((object_1 != null) ? object_1.ToString() : null);
			return true;
		}
		IL_20:
		if (!(object_0 is BigInteger) && !(object_1 is BigInteger))
		{
			if (!(object_0 is ulong) && !(object_1 is ulong) && !(object_0 is decimal) && !(object_1 is decimal))
			{
				if (!(object_0 is float) && !(object_1 is float) && !(object_0 is double) && !(object_1 is double))
				{
					if (object_0 is int || object_0 is uint || object_0 is long || object_0 is short || object_0 is ushort || object_0 is sbyte || object_0 is byte || object_1 is int || object_1 is uint || object_1 is long || object_1 is short || object_1 is ushort || object_1 is sbyte || object_1 is byte)
					{
						if (object_0 != null && object_1 != null)
						{
							long num = Convert.ToInt64(object_0, CultureInfo.InvariantCulture);
							long num2 = Convert.ToInt64(object_1, CultureInfo.InvariantCulture);
							if (expressionType_0 <= ExpressionType.Subtract)
							{
								if (expressionType_0 <= ExpressionType.Divide)
								{
									if (expressionType_0 == ExpressionType.Add)
									{
										goto IL_16F;
									}
									if (expressionType_0 != ExpressionType.Divide)
									{
										goto IL_380;
									}
								}
								else
								{
									if (expressionType_0 == ExpressionType.Multiply)
									{
										goto IL_19A;
									}
									if (expressionType_0 != ExpressionType.Subtract)
									{
										goto IL_380;
									}
									goto IL_18C;
								}
							}
							else if (expressionType_0 <= ExpressionType.DivideAssign)
							{
								if (expressionType_0 == ExpressionType.AddAssign)
								{
									goto IL_16F;
								}
								if (expressionType_0 != ExpressionType.DivideAssign)
								{
									goto IL_380;
								}
							}
							else
							{
								if (expressionType_0 == ExpressionType.MultiplyAssign)
								{
									goto IL_19A;
								}
								if (expressionType_0 != ExpressionType.SubtractAssign)
								{
									goto IL_380;
								}
								goto IL_18C;
							}
							object_2 = num / num2;
							return true;
							IL_16F:
							object_2 = num + num2;
							return true;
							IL_18C:
							object_2 = num - num2;
							return true;
							IL_19A:
							object_2 = num * num2;
							return true;
						}
						object_2 = null;
						return true;
					}
				}
				else
				{
					if (object_0 != null && object_1 != null)
					{
						double num3 = Convert.ToDouble(object_0, CultureInfo.InvariantCulture);
						double num4 = Convert.ToDouble(object_1, CultureInfo.InvariantCulture);
						if (expressionType_0 <= ExpressionType.Subtract)
						{
							if (expressionType_0 <= ExpressionType.Divide)
							{
								if (expressionType_0 == ExpressionType.Add)
								{
									goto IL_21B;
								}
								if (expressionType_0 != ExpressionType.Divide)
								{
									goto IL_380;
								}
							}
							else
							{
								if (expressionType_0 == ExpressionType.Multiply)
								{
									goto IL_246;
								}
								if (expressionType_0 != ExpressionType.Subtract)
								{
									goto IL_380;
								}
								goto IL_238;
							}
						}
						else if (expressionType_0 <= ExpressionType.DivideAssign)
						{
							if (expressionType_0 == ExpressionType.AddAssign)
							{
								goto IL_21B;
							}
							if (expressionType_0 != ExpressionType.DivideAssign)
							{
								goto IL_380;
							}
						}
						else
						{
							if (expressionType_0 == ExpressionType.MultiplyAssign)
							{
								goto IL_246;
							}
							if (expressionType_0 != ExpressionType.SubtractAssign)
							{
								goto IL_380;
							}
							goto IL_238;
						}
						object_2 = num3 / num4;
						return true;
						IL_21B:
						object_2 = num3 + num4;
						return true;
						IL_238:
						object_2 = num3 - num4;
						return true;
						IL_246:
						object_2 = num3 * num4;
						return true;
					}
					object_2 = null;
					return true;
				}
			}
			else
			{
				if (object_0 != null && object_1 != null)
				{
					decimal d = Convert.ToDecimal(object_0, CultureInfo.InvariantCulture);
					decimal d2 = Convert.ToDecimal(object_1, CultureInfo.InvariantCulture);
					if (expressionType_0 <= ExpressionType.Subtract)
					{
						if (expressionType_0 <= ExpressionType.Divide)
						{
							if (expressionType_0 == ExpressionType.Add)
							{
								goto IL_2C7;
							}
							if (expressionType_0 != ExpressionType.Divide)
							{
								goto IL_380;
							}
						}
						else
						{
							if (expressionType_0 == ExpressionType.Multiply)
							{
								goto IL_2F6;
							}
							if (expressionType_0 != ExpressionType.Subtract)
							{
								goto IL_380;
							}
							goto IL_2E6;
						}
					}
					else if (expressionType_0 <= ExpressionType.DivideAssign)
					{
						if (expressionType_0 == ExpressionType.AddAssign)
						{
							goto IL_2C7;
						}
						if (expressionType_0 != ExpressionType.DivideAssign)
						{
							goto IL_380;
						}
					}
					else
					{
						if (expressionType_0 == ExpressionType.MultiplyAssign)
						{
							goto IL_2F6;
						}
						if (expressionType_0 != ExpressionType.SubtractAssign)
						{
							goto IL_380;
						}
						goto IL_2E6;
					}
					object_2 = d / d2;
					return true;
					IL_2C7:
					object_2 = d + d2;
					return true;
					IL_2E6:
					object_2 = d - d2;
					return true;
					IL_2F6:
					object_2 = d * d2;
					return true;
				}
				object_2 = null;
				return true;
			}
		}
		else
		{
			if (object_0 != null && object_1 != null)
			{
				BigInteger bigInteger = GClass111.Method1496(object_0);
				BigInteger bigInteger2 = GClass111.Method1496(object_1);
				if (expressionType_0 <= ExpressionType.Subtract)
				{
					if (expressionType_0 <= ExpressionType.Divide)
					{
						if (expressionType_0 == ExpressionType.Add)
						{
							goto IL_366;
						}
						if (expressionType_0 != ExpressionType.Divide)
						{
							goto IL_380;
						}
					}
					else
					{
						if (expressionType_0 == ExpressionType.Multiply)
						{
							goto IL_395;
						}
						if (expressionType_0 != ExpressionType.Subtract)
						{
							goto IL_380;
						}
						goto IL_385;
					}
				}
				else if (expressionType_0 <= ExpressionType.DivideAssign)
				{
					if (expressionType_0 == ExpressionType.AddAssign)
					{
						goto IL_366;
					}
					if (expressionType_0 != ExpressionType.DivideAssign)
					{
						goto IL_380;
					}
				}
				else
				{
					if (expressionType_0 == ExpressionType.MultiplyAssign)
					{
						goto IL_395;
					}
					if (expressionType_0 != ExpressionType.SubtractAssign)
					{
						goto IL_380;
					}
					goto IL_385;
				}
				object_2 = bigInteger / bigInteger2;
				return true;
				IL_366:
				object_2 = bigInteger + bigInteger2;
				return true;
				IL_385:
				object_2 = bigInteger - bigInteger2;
				return true;
				IL_395:
				object_2 = bigInteger * bigInteger2;
				return true;
			}
			object_2 = null;
			return true;
		}
		IL_380:
		object_2 = null;
		return false;
	}

	// Token: 0x06001E93 RID: 7827 RVA: 0x00019414 File Offset: 0x00017614
	[GAttribute18(1)]
	internal override GClass495 Method14299([GAttribute17(2)] GClass150 gclass150_0)
	{
		return new GClass501(this, gclass150_0);
	}

	// Token: 0x06001E94 RID: 7828 RVA: 0x0001941D File Offset: 0x0001761D
	[GAttribute18(1)]
	public static GClass501 CreateComment([GAttribute17(2)] string string_0)
	{
		return new GClass501(string_0, GEnum49.Comment);
	}

	// Token: 0x06001E95 RID: 7829 RVA: 0x00019426 File Offset: 0x00017626
	[GAttribute18(1)]
	public static GClass501 CreateString([GAttribute17(2)] string string_0)
	{
		return new GClass501(string_0, GEnum49.String);
	}

	// Token: 0x06001E96 RID: 7830 RVA: 0x0001942F File Offset: 0x0001762F
	[GAttribute18(1)]
	public static GClass501 CreateNull()
	{
		return new GClass501(null, GEnum49.Null);
	}

	// Token: 0x06001E97 RID: 7831 RVA: 0x00019439 File Offset: 0x00017639
	[GAttribute18(1)]
	public static GClass501 CreateUndefined()
	{
		return new GClass501(null, GEnum49.Undefined);
	}

	// Token: 0x06001E98 RID: 7832 RVA: 0x0009D18C File Offset: 0x0009B38C
	private static GEnum49 Method14362(GEnum49? nullable_0, object object_0)
	{
		if (object_0 == null)
		{
			return GEnum49.Null;
		}
		if (object_0 == DBNull.Value)
		{
			return GEnum49.Null;
		}
		if (object_0 is string)
		{
			return GClass501.Method14363(nullable_0);
		}
		if (object_0 is long || object_0 is int || object_0 is short || object_0 is sbyte || object_0 is ulong || object_0 is uint || object_0 is ushort || object_0 is byte)
		{
			return GEnum49.Integer;
		}
		if (object_0 is Enum)
		{
			return GEnum49.Integer;
		}
		if (object_0 is BigInteger)
		{
			return GEnum49.Integer;
		}
		if (object_0 is double || object_0 is float || object_0 is decimal)
		{
			return GEnum49.Float;
		}
		if (object_0 is DateTime)
		{
			return GEnum49.Date;
		}
		if (object_0 is DateTimeOffset)
		{
			return GEnum49.Date;
		}
		if (object_0 is byte[])
		{
			return GEnum49.Bytes;
		}
		if (object_0 is bool)
		{
			return GEnum49.Boolean;
		}
		if (object_0 is Guid)
		{
			return GEnum49.Guid;
		}
		if (object_0 is Uri)
		{
			return GEnum49.Uri;
		}
		if (object_0 is TimeSpan)
		{
			return GEnum49.TimeSpan;
		}
		throw new ArgumentException("Could not determine JSON object type for type {0}.".Method6825(CultureInfo.InvariantCulture, object_0.GetType()));
	}

	// Token: 0x06001E99 RID: 7833 RVA: 0x0009D2A8 File Offset: 0x0009B4A8
	private static GEnum49 Method14363(GEnum49? nullable_0)
	{
		if (nullable_0 == null)
		{
			return GEnum49.String;
		}
		GEnum49 valueOrDefault = nullable_0.GetValueOrDefault();
		if (valueOrDefault != GEnum49.Comment && valueOrDefault != GEnum49.String)
		{
			if (valueOrDefault != GEnum49.Raw)
			{
				return GEnum49.String;
			}
		}
		return nullable_0.GetValueOrDefault();
	}

	// Token: 0x06001E9A RID: 7834 RVA: 0x0009D2E0 File Offset: 0x0009B4E0
	[GAttribute18(1)]
	public override void WriteTo(GClass92 gclass92_0, params GClass470[] gclass470_0)
	{
		if (gclass470_0 != null && gclass470_0.Length != 0 && this.value8 != null)
		{
			GClass470 gclass = GClass102.Method3855(gclass470_0, this.value8.GetType());
			if (gclass != null && gclass.CanWrite)
			{
				gclass.WriteJson(gclass92_0, this.value8, GClass102.Method3835());
				return;
			}
		}
		switch (this._recoveredType197110907)
		{
		case GEnum49.Comment:
		{
			object obj = this.value8;
			gclass92_0.WriteComment((obj != null) ? obj.ToString() : null);
			return;
		}
		case GEnum49.Integer:
		{
			object obj2 = this.value8;
			if (obj2 is int)
			{
				int int_ = (int)obj2;
				gclass92_0.WriteValue(int_);
				return;
			}
			obj2 = this.value8;
			if (obj2 is long)
			{
				long long_ = (long)obj2;
				gclass92_0.WriteValue(long_);
				return;
			}
			obj2 = this.value8;
			if (obj2 is ulong)
			{
				ulong ulong_ = (ulong)obj2;
				gclass92_0.WriteValue(ulong_);
				return;
			}
			obj2 = this.value8;
			if (obj2 is BigInteger)
			{
				BigInteger bigInteger = (BigInteger)obj2;
				gclass92_0.WriteValue(bigInteger);
				return;
			}
			gclass92_0.WriteValue(Convert.ToInt64(this.value8, CultureInfo.InvariantCulture));
			return;
		}
		case GEnum49.Float:
		{
			object obj2 = this.value8;
			if (obj2 is decimal)
			{
				decimal decimal_ = (decimal)obj2;
				gclass92_0.WriteValue(decimal_);
				return;
			}
			obj2 = this.value8;
			if (obj2 is double)
			{
				double double_ = (double)obj2;
				gclass92_0.WriteValue(double_);
				return;
			}
			obj2 = this.value8;
			if (obj2 is float)
			{
				float float_ = (float)obj2;
				gclass92_0.WriteValue(float_);
				return;
			}
			gclass92_0.WriteValue(Convert.ToDouble(this.value8, CultureInfo.InvariantCulture));
			return;
		}
		case GEnum49.String:
		{
			object obj3 = this.value8;
			gclass92_0.WriteValue((obj3 != null) ? obj3.ToString() : null);
			return;
		}
		case GEnum49.Boolean:
			gclass92_0.WriteValue(Convert.ToBoolean(this.value8, CultureInfo.InvariantCulture));
			return;
		case GEnum49.Null:
			gclass92_0.WriteNull();
			return;
		case GEnum49.Undefined:
			gclass92_0.WriteUndefined();
			return;
		case GEnum49.Date:
		{
			object obj2 = this.value8;
			if (obj2 is DateTimeOffset)
			{
				DateTimeOffset dateTimeOffset_ = (DateTimeOffset)obj2;
				gclass92_0.WriteValue(dateTimeOffset_);
				return;
			}
			gclass92_0.WriteValue(Convert.ToDateTime(this.value8, CultureInfo.InvariantCulture));
			return;
		}
		case GEnum49.Raw:
		{
			object obj4 = this.value8;
			gclass92_0.WriteRawValue((obj4 != null) ? obj4.ToString() : null);
			return;
		}
		case GEnum49.Bytes:
			gclass92_0.WriteValue((byte[])this.value8);
			return;
		case GEnum49.Guid:
			gclass92_0.WriteValue((this.value8 != null) ? ((Guid?)this.value8) : null);
			return;
		case GEnum49.Uri:
			gclass92_0.WriteValue((Uri)this.value8);
			return;
		case GEnum49.TimeSpan:
			gclass92_0.WriteValue((this.value8 != null) ? ((TimeSpan?)this.value8) : null);
			return;
		default:
			throw GClass221.Method11629("Type", this._recoveredType197110907, "Unexpected token type.");
		}
	}

	// Token: 0x06001E9B RID: 7835 RVA: 0x0009D5C8 File Offset: 0x0009B7C8
	internal override int Method14364()
	{
		int num = (this.value8 != null) ? this.value8.GetHashCode() : 0;
		int recoveredType = (int)this._recoveredType197110907;
		return recoveredType.GetHashCode() ^ num;
	}

	// Token: 0x06001E9C RID: 7836 RVA: 0x00019443 File Offset: 0x00017643
	[GAttribute18(1)]
	private static bool Method14365(GClass501 gclass501_0, GClass501 gclass501_1)
	{
		return gclass501_0 == gclass501_1 || (gclass501_0._recoveredType197110907 == gclass501_1._recoveredType197110907 && GClass501.Method14358(gclass501_0._recoveredType197110907, gclass501_0.value8, gclass501_1.value8) == 0);
	}

	// Token: 0x06001E9D RID: 7837 RVA: 0x00019475 File Offset: 0x00017675
	public bool Equals(GClass501 other)
	{
		return other != null && GClass501.Method14365(this, other);
	}

	// Token: 0x06001E9E RID: 7838 RVA: 0x0009D5FC File Offset: 0x0009B7FC
	public override bool Equals(object obj)
	{
		GClass501 gclass = obj as GClass501;
		return gclass != null && this.Equals(gclass);
	}

	// Token: 0x06001E9F RID: 7839 RVA: 0x00019483 File Offset: 0x00017683
	public override int GetHashCode()
	{
		if (this.value8 == null)
		{
			return 0;
		}
		return this.value8.GetHashCode();
	}

	// Token: 0x06001EA0 RID: 7840 RVA: 0x0001949A File Offset: 0x0001769A
	[GAttribute18(1)]
	public override string ToString()
	{
		if (this.value8 == null)
		{
			return string.Empty;
		}
		return this.value8.ToString();
	}

	// Token: 0x06001EA1 RID: 7841 RVA: 0x000194B5 File Offset: 0x000176B5
	[GAttribute18(1)]
	public string ToString(string string_0)
	{
		return this.ToString(string_0, CultureInfo.CurrentCulture);
	}

	// Token: 0x06001EA2 RID: 7842 RVA: 0x000194C3 File Offset: 0x000176C3
	[GAttribute18(1)]
	public string ToString([GAttribute17(2)] IFormatProvider provider)
	{
		return this.ToString(null, provider);
	}

	// Token: 0x06001EA3 RID: 7843 RVA: 0x0009D61C File Offset: 0x0009B81C
	[return: GAttribute17(1)]
	public string ToString(string format, IFormatProvider provider)
	{
		if (this.value8 == null)
		{
			return string.Empty;
		}
		IFormattable formattable = this.value8 as IFormattable;
		if (formattable != null)
		{
			return formattable.ToString(format, provider);
		}
		return this.value8.ToString();
	}

	// Token: 0x06001EA4 RID: 7844 RVA: 0x000194CD File Offset: 0x000176CD
	[GAttribute18(1)]
	protected override DynamicMetaObject GetMetaObject(Expression expression_0)
	{
		return new GClass183<GClass501>(expression_0, this, new GClass501.GClass181());
	}

	// Token: 0x06001EA5 RID: 7845 RVA: 0x0009D65C File Offset: 0x0009B85C
	private int Method14366(object object_0)
	{
		if (object_0 == null)
		{
			return 1;
		}
		GClass501 gclass = object_0 as GClass501;
		object object_;
		GEnum49 genum49_;
		if (gclass != null)
		{
			object_ = gclass.Value;
			GEnum49 recoveredType;
			if (this._recoveredType197110907 == GEnum49.String)
			{
				if (this._recoveredType197110907 != gclass._recoveredType197110907)
				{
					recoveredType = gclass._recoveredType197110907;
					goto IL_3D;
				}
			}
			recoveredType = this._recoveredType197110907;
			IL_3D:
			genum49_ = recoveredType;
		}
		else
		{
			object_ = object_0;
			genum49_ = this._recoveredType197110907;
		}
		return GClass501.Method14358(genum49_, this.value8, object_);
	}

	// Token: 0x06001EA6 RID: 7846 RVA: 0x000194DB File Offset: 0x000176DB
	int IComparable.CompareTo(object obj)
	{
		return this.Method14366(obj);
	}

	// Token: 0x06001EA7 RID: 7847 RVA: 0x000194E4 File Offset: 0x000176E4
	public int CompareTo(GClass501 other)
	{
		if (other == null)
		{
			return 1;
		}
		GEnum49 recoveredType;
		if (this._recoveredType197110907 == GEnum49.String)
		{
			if (this._recoveredType197110907 != other._recoveredType197110907)
			{
				recoveredType = other._recoveredType197110907;
				goto IL_2C;
			}
		}
		recoveredType = this._recoveredType197110907;
		IL_2C:
		return GClass501.Method14358(recoveredType, this.value8, other.value8);
	}

	// Token: 0x06001EA8 RID: 7848 RVA: 0x0009D6C0 File Offset: 0x0009B8C0
	private TypeCode Method14367()
	{
		if (this.value8 == null)
		{
			return TypeCode.Empty;
		}
		IConvertible convertible = this.value8 as IConvertible;
		if (convertible != null)
		{
			return convertible.GetTypeCode();
		}
		return TypeCode.Object;
	}

	// Token: 0x06001EA9 RID: 7849 RVA: 0x00019523 File Offset: 0x00017723
	TypeCode IConvertible.GetTypeCode()
	{
		return this.Method14367();
	}

	// Token: 0x06001EAA RID: 7850 RVA: 0x0001952B File Offset: 0x0001772B
	private bool Method14368(IFormatProvider iformatProvider_0)
	{
		return (bool)this;
	}

	// Token: 0x06001EAB RID: 7851 RVA: 0x00019533 File Offset: 0x00017733
	bool IConvertible.ToBoolean(IFormatProvider provider)
	{
		return this.Method14368(provider);
	}

	// Token: 0x06001EAC RID: 7852 RVA: 0x0001953C File Offset: 0x0001773C
	private char Method14369(IFormatProvider iformatProvider_0)
	{
		return (char)this;
	}

	// Token: 0x06001EAD RID: 7853 RVA: 0x00019544 File Offset: 0x00017744
	char IConvertible.ToChar(IFormatProvider provider)
	{
		return this.Method14369(provider);
	}

	// Token: 0x06001EAE RID: 7854 RVA: 0x0001954D File Offset: 0x0001774D
	private sbyte Method14370(IFormatProvider iformatProvider_0)
	{
		return (sbyte)this;
	}

	// Token: 0x06001EAF RID: 7855 RVA: 0x00019555 File Offset: 0x00017755
	sbyte IConvertible.ToSByte(IFormatProvider provider)
	{
		return this.Method14370(provider);
	}

	// Token: 0x06001EB0 RID: 7856 RVA: 0x0001955E File Offset: 0x0001775E
	private byte Method14371(IFormatProvider iformatProvider_0)
	{
		return (byte)this;
	}

	// Token: 0x06001EB1 RID: 7857 RVA: 0x00019566 File Offset: 0x00017766
	byte IConvertible.ToByte(IFormatProvider provider)
	{
		return this.Method14371(provider);
	}

	// Token: 0x06001EB2 RID: 7858 RVA: 0x0001956F File Offset: 0x0001776F
	private short Method14372(IFormatProvider iformatProvider_0)
	{
		return (short)this;
	}

	// Token: 0x06001EB3 RID: 7859 RVA: 0x00019577 File Offset: 0x00017777
	short IConvertible.ToInt16(IFormatProvider provider)
	{
		return this.Method14372(provider);
	}

	// Token: 0x06001EB4 RID: 7860 RVA: 0x00019580 File Offset: 0x00017780
	private ushort Method14373(IFormatProvider iformatProvider_0)
	{
		return (ushort)this;
	}

	// Token: 0x06001EB5 RID: 7861 RVA: 0x00019588 File Offset: 0x00017788
	ushort IConvertible.ToUInt16(IFormatProvider provider)
	{
		return this.Method14373(provider);
	}

	// Token: 0x06001EB6 RID: 7862 RVA: 0x00019591 File Offset: 0x00017791
	private int Method14374(IFormatProvider iformatProvider_0)
	{
		return (int)this;
	}

	// Token: 0x06001EB7 RID: 7863 RVA: 0x00019599 File Offset: 0x00017799
	int IConvertible.ToInt32(IFormatProvider provider)
	{
		return this.Method14374(provider);
	}

	// Token: 0x06001EB8 RID: 7864 RVA: 0x000195A2 File Offset: 0x000177A2
	private uint Method14375(IFormatProvider iformatProvider_0)
	{
		return (uint)this;
	}

	// Token: 0x06001EB9 RID: 7865 RVA: 0x000195AA File Offset: 0x000177AA
	uint IConvertible.ToUInt32(IFormatProvider provider)
	{
		return this.Method14375(provider);
	}

	// Token: 0x06001EBA RID: 7866 RVA: 0x000195B3 File Offset: 0x000177B3
	private long Method14376(IFormatProvider iformatProvider_0)
	{
		return (long)this;
	}

	// Token: 0x06001EBB RID: 7867 RVA: 0x000195BB File Offset: 0x000177BB
	long IConvertible.ToInt64(IFormatProvider provider)
	{
		return this.Method14376(provider);
	}

	// Token: 0x06001EBC RID: 7868 RVA: 0x000195C4 File Offset: 0x000177C4
	private ulong Method14377(IFormatProvider iformatProvider_0)
	{
		return (ulong)this;
	}

	// Token: 0x06001EBD RID: 7869 RVA: 0x000195CC File Offset: 0x000177CC
	ulong IConvertible.ToUInt64(IFormatProvider provider)
	{
		return this.Method14377(provider);
	}

	// Token: 0x06001EBE RID: 7870 RVA: 0x000195D5 File Offset: 0x000177D5
	private float Method14378(IFormatProvider iformatProvider_0)
	{
		return (float)this;
	}

	// Token: 0x06001EBF RID: 7871 RVA: 0x000195DE File Offset: 0x000177DE
	float IConvertible.ToSingle(IFormatProvider provider)
	{
		return this.Method14378(provider);
	}

	// Token: 0x06001EC0 RID: 7872 RVA: 0x000195E7 File Offset: 0x000177E7
	private double Method14379(IFormatProvider iformatProvider_0)
	{
		return (double)this;
	}

	// Token: 0x06001EC1 RID: 7873 RVA: 0x000195F0 File Offset: 0x000177F0
	double IConvertible.ToDouble(IFormatProvider provider)
	{
		return this.Method14379(provider);
	}

	// Token: 0x06001EC2 RID: 7874 RVA: 0x000195F9 File Offset: 0x000177F9
	private decimal Method14380(IFormatProvider iformatProvider_0)
	{
		return (decimal)this;
	}

	// Token: 0x06001EC3 RID: 7875 RVA: 0x00019601 File Offset: 0x00017801
	decimal IConvertible.ToDecimal(IFormatProvider provider)
	{
		return this.Method14380(provider);
	}

	// Token: 0x06001EC4 RID: 7876 RVA: 0x0001960A File Offset: 0x0001780A
	private DateTime Method14381(IFormatProvider iformatProvider_0)
	{
		return (DateTime)this;
	}

	// Token: 0x06001EC5 RID: 7877 RVA: 0x00019612 File Offset: 0x00017812
	DateTime IConvertible.ToDateTime(IFormatProvider provider)
	{
		return this.Method14381(provider);
	}

	// Token: 0x06001EC6 RID: 7878 RVA: 0x0001961B File Offset: 0x0001781B
	[GAttribute18(1)]
	private object Method14382(Type type_0, [GAttribute17(2)] IFormatProvider iformatProvider_0)
	{
		return base.ToObject(type_0);
	}

	// Token: 0x06001EC7 RID: 7879 RVA: 0x00019624 File Offset: 0x00017824
	object IConvertible.ToType(Type conversionType, [GAttribute17(2)] IFormatProvider provider)
	{
		return this.Method14382(conversionType, provider);
	}

	// Token: 0x04000ED9 RID: 3801
	private GEnum49 _recoveredType197110907;

	// Token: 0x04000EDA RID: 3802
	private object value8;

	// Token: 0x020003C2 RID: 962
	[GAttribute18(1)]
	[GAttribute17(new byte[]
	{
		0,
		1
	})]
	public sealed class GClass181 : GClass179<GClass501>
	{
		// Token: 0x06001EC8 RID: 7880 RVA: 0x0009D6F0 File Offset: 0x0009B8F0
		public override bool Method14354(GClass501 gclass501_0, ConvertBinder convertBinder_0, [GAttribute17(2)] [GAttribute16(true)] out object object_0)
		{
			if (convertBinder_0.Type == typeof(GClass501) || convertBinder_0.Type == typeof(GClass495))
			{
				object_0 = gclass501_0;
				return true;
			}
			object value = gclass501_0.Value;
			if (value == null)
			{
				object_0 = null;
				return GClass279.IsNullable(convertBinder_0.Type);
			}
			object_0 = GClass111.Method1498(value, CultureInfo.InvariantCulture, convertBinder_0.Type);
			return true;
		}

		// Token: 0x06001EC9 RID: 7881 RVA: 0x0009D760 File Offset: 0x0009B960
		public override bool Method14355(GClass501 gclass501_0, BinaryOperationBinder binaryOperationBinder_0, object object_0, [GAttribute17(2)] [GAttribute16(true)] out object object_1)
		{
			GClass501 gclass = object_0 as GClass501;
			object object_2 = (gclass != null) ? gclass.Value : object_0;
			ExpressionType operation = binaryOperationBinder_0.Operation;
			if (operation <= ExpressionType.NotEqual)
			{
				if (operation <= ExpressionType.LessThanOrEqual)
				{
					if (operation != ExpressionType.Add)
					{
						switch (operation)
						{
						case ExpressionType.Divide:
							break;
						case ExpressionType.Equal:
							object_1 = (GClass501.Method14358(gclass501_0.Type, gclass501_0.Value, object_2) == 0);
							return true;
						case ExpressionType.ExclusiveOr:
						case ExpressionType.Invoke:
						case ExpressionType.Lambda:
						case ExpressionType.LeftShift:
							goto IL_178;
						case ExpressionType.GreaterThan:
							object_1 = (GClass501.Method14358(gclass501_0.Type, gclass501_0.Value, object_2) > 0);
							return true;
						case ExpressionType.GreaterThanOrEqual:
							object_1 = (GClass501.Method14358(gclass501_0.Type, gclass501_0.Value, object_2) >= 0);
							return true;
						case ExpressionType.LessThan:
							object_1 = (GClass501.Method14358(gclass501_0.Type, gclass501_0.Value, object_2) < 0);
							return true;
						case ExpressionType.LessThanOrEqual:
							object_1 = (GClass501.Method14358(gclass501_0.Type, gclass501_0.Value, object_2) <= 0);
							return true;
						default:
							goto IL_178;
						}
					}
				}
				else if (operation != ExpressionType.Multiply)
				{
					if (operation != ExpressionType.NotEqual)
					{
						goto IL_178;
					}
					object_1 = (GClass501.Method14358(gclass501_0.Type, gclass501_0.Value, object_2) != 0);
					return true;
				}
			}
			else if (operation <= ExpressionType.AddAssign)
			{
				if (operation != ExpressionType.Subtract && operation != ExpressionType.AddAssign)
				{
					goto IL_178;
				}
			}
			else if (operation != ExpressionType.DivideAssign && operation != ExpressionType.MultiplyAssign && operation != ExpressionType.SubtractAssign)
			{
				goto IL_178;
			}
			if (GClass501.Method14360(binaryOperationBinder_0.Operation, gclass501_0.Value, object_2, out object_1))
			{
				object_1 = new GClass501(object_1);
				return true;
			}
			IL_178:
			object_1 = null;
			return false;
		}
	}
}
