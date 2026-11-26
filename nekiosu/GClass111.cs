using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Numerics;
using System.Reflection;

// Token: 0x02000113 RID: 275
[GAttribute18(1)]
[GAttribute17(0)]
public static class GClass111
{
	// Token: 0x060009FD RID: 2557 RVA: 0x000575CC File Offset: 0x000557CC
	public static GEnum50 Method1490(Type type_0)
	{
		bool flag;
		return GClass111.Method1490(type_0, out flag);
	}

	// Token: 0x060009FE RID: 2558 RVA: 0x000575E4 File Offset: 0x000557E4
	public static GEnum50 Method1490(Type type_0, out bool bool_0)
	{
		GEnum50 result;
		if (GClass111.dictionary.TryGetValue(type_0, out result))
		{
			bool_0 = false;
			return result;
		}
		if (type_0.Method6709())
		{
			bool_0 = true;
			return GClass111.Method1490(Enum.GetUnderlyingType(type_0));
		}
		if (GClass279.IsNullableType(type_0))
		{
			Type underlyingType = Nullable.GetUnderlyingType(type_0);
			if (underlyingType.Method6709())
			{
				Type type_ = typeof(Nullable<>).MakeGenericType(new Type[]
				{
					Enum.GetUnderlyingType(underlyingType)
				});
				bool_0 = true;
				return GClass111.Method1490(type_);
			}
		}
		bool_0 = false;
		return GEnum50.Object;
	}

	// Token: 0x060009FF RID: 2559 RVA: 0x0000CB50 File Offset: 0x0000AD50
	public static GClass217 Method1492(IConvertible iconvertible_0)
	{
		return GClass111._recoveredType1927Array0920[(int)iconvertible_0.GetTypeCode()];
	}

	// Token: 0x06000A00 RID: 2560 RVA: 0x0000CB5E File Offset: 0x0000AD5E
	public static bool Method1493(Type type_0)
	{
		return typeof(IConvertible).IsAssignableFrom(type_0);
	}

	// Token: 0x06000A01 RID: 2561 RVA: 0x0000CB70 File Offset: 0x0000AD70
	public static TimeSpan Method1494(string string_0)
	{
		return TimeSpan.Parse(string_0, CultureInfo.InvariantCulture);
	}

	// Token: 0x06000A02 RID: 2562 RVA: 0x00057660 File Offset: 0x00055860
	[GAttribute18(2)]
	private static Func<object, object> Method1495([GAttribute17(new byte[]
	{
		0,
		1,
		1
	})] GStruct31<Type, Type> gstruct31_0)
	{
		GClass111.GClass112 gclass = new GClass111.GClass112();
		Type item = gstruct31_0._item5821;
		Type item2 = gstruct31_0._item5822;
		MethodInfo method;
		if ((method = item2.GetMethod("op_Implicit", new Type[]
		{
			item
		})) == null)
		{
			method = item2.GetMethod("op_Explicit", new Type[]
			{
				item
			});
		}
		MethodInfo methodInfo = method;
		if (methodInfo == null)
		{
			return null;
		}
		gclass._recoveredType06220918 = GClass259.GetReflectionDelegateFactory().Method9975<object>(methodInfo);
		return new Func<object, object>(gclass.Method1489);
	}

	// Token: 0x06000A03 RID: 2563 RVA: 0x000576D8 File Offset: 0x000558D8
	internal static BigInteger Method1496(object object_0)
	{
		if (object_0 is BigInteger)
		{
			return (BigInteger)object_0;
		}
		string text = object_0 as string;
		if (text != null)
		{
			return BigInteger.Parse(text, CultureInfo.InvariantCulture);
		}
		if (object_0 is float)
		{
			float value = (float)object_0;
			return new BigInteger(value);
		}
		if (object_0 is double)
		{
			double value2 = (double)object_0;
			return new BigInteger(value2);
		}
		if (object_0 is decimal)
		{
			decimal value3 = (decimal)object_0;
			return new BigInteger(value3);
		}
		if (object_0 is int)
		{
			int value4 = (int)object_0;
			return new BigInteger(value4);
		}
		if (object_0 is long)
		{
			long value5 = (long)object_0;
			return new BigInteger(value5);
		}
		if (object_0 is uint)
		{
			uint value6 = (uint)object_0;
			return new BigInteger(value6);
		}
		if (object_0 is ulong)
		{
			ulong value7 = (ulong)object_0;
			return new BigInteger(value7);
		}
		byte[] array = object_0 as byte[];
		if (array == null)
		{
			throw new InvalidCastException("Cannot convert {0} to BigInteger.".Method6825(CultureInfo.InvariantCulture, object_0.GetType()));
		}
		return new BigInteger(array);
	}

	// Token: 0x06000A04 RID: 2564 RVA: 0x000577DC File Offset: 0x000559DC
	public static object Method1497(BigInteger bigInteger_0, Type type_0)
	{
		if (type_0 == typeof(decimal))
		{
			return (decimal)bigInteger_0;
		}
		if (type_0 == typeof(double))
		{
			return (double)bigInteger_0;
		}
		if (type_0 == typeof(float))
		{
			return (float)bigInteger_0;
		}
		if (type_0 == typeof(ulong))
		{
			return (ulong)bigInteger_0;
		}
		if (type_0 == typeof(bool))
		{
			return bigInteger_0 != 0L;
		}
		object result;
		try
		{
			result = Convert.ChangeType((long)bigInteger_0, type_0, CultureInfo.InvariantCulture);
		}
		catch (Exception innerException)
		{
			throw new InvalidOperationException("Can not convert from BigInteger to {0}.".Method6825(CultureInfo.InvariantCulture, type_0), innerException);
		}
		return result;
	}

	// Token: 0x06000A05 RID: 2565 RVA: 0x000578D0 File Offset: 0x00055AD0
	public static object Method1498(object object_0, CultureInfo cultureInfo_0, Type type_0)
	{
		object result;
		switch (GClass111.Method1500(object_0, cultureInfo_0, type_0, out result))
		{
		case (GClass111.GEnum33)0:
			return result;
		case (GClass111.GEnum33)1:
			throw new Exception("Can not convert null {0} into non-nullable {1}.".Method6825(CultureInfo.InvariantCulture, object_0.GetType(), type_0));
		case (GClass111.GEnum33)2:
			throw new ArgumentException("Target type {0} is not a value type or a non-abstract class.".Method6825(CultureInfo.InvariantCulture, type_0), "#=z_ohxpzI=");
		case (GClass111.GEnum33)3:
			throw new InvalidOperationException("Can not convert from {0} to {1}.".Method6825(CultureInfo.InvariantCulture, object_0.GetType(), type_0));
		default:
			throw new InvalidOperationException("Unexpected conversion result.");
		}
	}

	// Token: 0x06000A06 RID: 2566 RVA: 0x00057960 File Offset: 0x00055B60
	private static bool Method1499([GAttribute17(2)] object object_0, CultureInfo cultureInfo_0, Type type_0, [GAttribute17(2)] out object object_1)
	{
		bool result;
		try
		{
			if (GClass111.Method1500(object_0, cultureInfo_0, type_0, out object_1) == (GClass111.GEnum33)0)
			{
				result = true;
			}
			else
			{
				object_1 = null;
				result = false;
			}
		}
		catch
		{
			object_1 = null;
			result = false;
		}
		return result;
	}

	// Token: 0x06000A07 RID: 2567 RVA: 0x0005799C File Offset: 0x00055B9C
	private static GClass111.GEnum33 Method1500([GAttribute17(2)] object object_0, CultureInfo cultureInfo_0, Type type_0, [GAttribute17(2)] out object object_1)
	{
		if (object_0 == null)
		{
			throw new ArgumentNullException("initialValue");
		}
		if (GClass279.IsNullableType(type_0))
		{
			type_0 = Nullable.GetUnderlyingType(type_0);
		}
		Type type = object_0.GetType();
		if (type_0 == type)
		{
			object_1 = object_0;
			return (GClass111.GEnum33)0;
		}
		if (GClass111.Method1493(object_0.GetType()) && GClass111.Method1493(type_0))
		{
			if (type_0.Method6709())
			{
				if (object_0 is string)
				{
					object_1 = Enum.Parse(type_0, object_0.ToString(), true);
					return (GClass111.GEnum33)0;
				}
				if (GClass111.Method1504(object_0))
				{
					object_1 = Enum.ToObject(type_0, object_0);
					return (GClass111.GEnum33)0;
				}
			}
			object_1 = Convert.ChangeType(object_0, type_0, cultureInfo_0);
			return (GClass111.GEnum33)0;
		}
		if (object_0 is DateTime)
		{
			DateTime dateTime = (DateTime)object_0;
			if (type_0 == typeof(DateTimeOffset))
			{
				object_1 = new DateTimeOffset(dateTime);
				return (GClass111.GEnum33)0;
			}
		}
		byte[] array = object_0 as byte[];
		if (array != null && type_0 == typeof(Guid))
		{
			object_1 = new Guid(array);
			return (GClass111.GEnum33)0;
		}
		if (object_0 is Guid)
		{
			Guid guid = (Guid)object_0;
			if (type_0 == typeof(byte[]))
			{
				object_1 = guid.ToByteArray();
				return (GClass111.GEnum33)0;
			}
		}
		string text = object_0 as string;
		if (text != null)
		{
			if (type_0 == typeof(Guid))
			{
				object_1 = new Guid(text);
				return (GClass111.GEnum33)0;
			}
			if (type_0 == typeof(Uri))
			{
				object_1 = new Uri(text, UriKind.RelativeOrAbsolute);
				return (GClass111.GEnum33)0;
			}
			if (type_0 == typeof(TimeSpan))
			{
				object_1 = GClass111.Method1494(text);
				return (GClass111.GEnum33)0;
			}
			if (type_0 == typeof(byte[]))
			{
				object_1 = Convert.FromBase64String(text);
				return (GClass111.GEnum33)0;
			}
			if (type_0 == typeof(Version))
			{
				Version version;
				if (GClass111.Method1503(text, out version))
				{
					object_1 = version;
					return (GClass111.GEnum33)0;
				}
				object_1 = null;
				return (GClass111.GEnum33)3;
			}
			else if (typeof(Type).IsAssignableFrom(type_0))
			{
				object_1 = Type.GetType(text, true);
				return (GClass111.GEnum33)0;
			}
		}
		if (type_0 == typeof(BigInteger))
		{
			object_1 = GClass111.Method1496(object_0);
			return (GClass111.GEnum33)0;
		}
		if (object_0 is BigInteger)
		{
			BigInteger bigInteger_ = (BigInteger)object_0;
			object_1 = GClass111.Method1497(bigInteger_, type_0);
			return (GClass111.GEnum33)0;
		}
		TypeConverter converter = TypeDescriptor.GetConverter(type);
		if (converter != null && converter.CanConvertTo(type_0))
		{
			object_1 = converter.ConvertTo(null, cultureInfo_0, object_0, type_0);
			return (GClass111.GEnum33)0;
		}
		TypeConverter converter2 = TypeDescriptor.GetConverter(type_0);
		if (converter2 != null && converter2.CanConvertFrom(type))
		{
			object_1 = converter2.ConvertFrom(null, cultureInfo_0, object_0);
			return (GClass111.GEnum33)0;
		}
		if (object_0 == DBNull.Value)
		{
			if (GClass279.IsNullable(type_0))
			{
				object_1 = GClass111.Method1502(null, type, type_0);
				return (GClass111.GEnum33)0;
			}
			object_1 = null;
			return (GClass111.GEnum33)1;
		}
		else
		{
			if (!type_0.Method6704() && !type_0.Method6706() && !type_0.Method6712())
			{
				object_1 = null;
				return (GClass111.GEnum33)3;
			}
			object_1 = null;
			return (GClass111.GEnum33)2;
		}
	}

	// Token: 0x06000A08 RID: 2568 RVA: 0x00057C54 File Offset: 0x00055E54
	[return: GAttribute17(2)]
	public static object Method1501([GAttribute17(2)] object object_0, CultureInfo cultureInfo_0, Type type_0)
	{
		if (type_0 == typeof(object))
		{
			return object_0;
		}
		if (object_0 == null && GClass279.IsNullable(type_0))
		{
			return null;
		}
		object result;
		if (GClass111.Method1499(object_0, cultureInfo_0, type_0, out result))
		{
			return result;
		}
		return GClass111.Method1502(object_0, GClass279.GetObjectType(object_0), type_0);
	}

	// Token: 0x06000A09 RID: 2569 RVA: 0x00057CA0 File Offset: 0x00055EA0
	[return: GAttribute17(2)]
	private static object Method1502([GAttribute17(2)] object object_0, Type type_0, Type type_1)
	{
		if (object_0 != null)
		{
			Type type = object_0.GetType();
			if (type_1.IsAssignableFrom(type))
			{
				return object_0;
			}
			Func<object, object> func = GClass111._recoveredType08380921.Method4701(new GStruct31<Type, Type>(type, type_1));
			if (func != null)
			{
				return func(object_0);
			}
		}
		else if (GClass279.IsNullable(type_1))
		{
			return null;
		}
		string string_ = "Could not cast or convert from {0} to {1}.";
		IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
		string object_;
		if (type_0 != null)
		{
			if ((object_ = type_0.ToString()) != null)
			{
				goto IL_59;
			}
		}
		object_ = "{null}";
		IL_59:
		throw new ArgumentException(string_.Method6825(invariantCulture, object_, type_1));
	}

	// Token: 0x06000A0A RID: 2570 RVA: 0x0000CB7D File Offset: 0x0000AD7D
	public static bool Method1503(string string_0, [GAttribute17(2)] [GAttribute16(true)] out Version version_0)
	{
		return Version.TryParse(string_0, out version_0);
	}

	// Token: 0x06000A0B RID: 2571 RVA: 0x00057D14 File Offset: 0x00055F14
	public static bool Method1504(object object_0)
	{
		switch (GClass111.Method1490(object_0.GetType()))
		{
		case GEnum50.SByte:
		case GEnum50.Int16:
		case GEnum50.UInt16:
		case GEnum50.Int32:
		case GEnum50.Byte:
		case GEnum50.UInt32:
		case GEnum50.Int64:
		case GEnum50.UInt64:
			return true;
		default:
			return false;
		}
	}

	// Token: 0x06000A0C RID: 2572 RVA: 0x00057D74 File Offset: 0x00055F74
	public static GEnum37 Method1505(char[] char_0, int int_0, int int_1, out int int_2)
	{
		int_2 = 0;
		if (int_1 == 0)
		{
			return (GEnum37)3;
		}
		bool flag;
		if (flag = (char_0[int_0] == '-'))
		{
			if (int_1 == 1)
			{
				return (GEnum37)3;
			}
			int_0++;
			int_1--;
		}
		int num = int_0 + int_1;
		if (int_1 <= 10 && (int_1 != 10 || char_0[int_0] - '0' <= '\u0002'))
		{
			for (int i = int_0; i < num; i++)
			{
				int num2 = (int)(char_0[i] - '0');
				if (num2 < 0 || num2 > 9)
				{
					return (GEnum37)3;
				}
				int num3 = 10 * int_2 - num2;
				if (num3 > int_2)
				{
					for (i++; i < num; i++)
					{
						num2 = (int)(char_0[i] - '0');
						if (num2 < 0 || num2 > 9)
						{
							return (GEnum37)3;
						}
					}
					return (GEnum37)2;
				}
				int_2 = num3;
			}
			if (!flag)
			{
				if (int_2 == -2147483648)
				{
					return (GEnum37)2;
				}
				int_2 = -int_2;
			}
			return (GEnum37)1;
		}
		for (int j = int_0; j < num; j++)
		{
			int num4 = (int)(char_0[j] - '0');
			if (num4 < 0 || num4 > 9)
			{
				return (GEnum37)3;
			}
		}
		return (GEnum37)2;
	}

	// Token: 0x06000A0D RID: 2573 RVA: 0x00057E58 File Offset: 0x00056058
	public static GEnum37 Method1506(char[] char_0, int int_0, int int_1, out long long_0)
	{
		long_0 = 0L;
		if (int_1 == 0)
		{
			return (GEnum37)3;
		}
		bool flag;
		if (flag = (char_0[int_0] == '-'))
		{
			if (int_1 == 1)
			{
				return (GEnum37)3;
			}
			int_0++;
			int_1--;
		}
		int num = int_0 + int_1;
		if (int_1 > 19)
		{
			for (int i = int_0; i < num; i++)
			{
				int num2 = (int)(char_0[i] - '0');
				if (num2 < 0 || num2 > 9)
				{
					return (GEnum37)3;
				}
			}
			return (GEnum37)2;
		}
		for (int j = int_0; j < num; j++)
		{
			int num3 = (int)(char_0[j] - '0');
			if (num3 < 0 || num3 > 9)
			{
				return (GEnum37)3;
			}
			long num4 = 10L * long_0 - (long)num3;
			if (num4 > long_0)
			{
				for (j++; j < num; j++)
				{
					num3 = (int)(char_0[j] - '0');
					if (num3 < 0 || num3 > 9)
					{
						return (GEnum37)3;
					}
				}
				return (GEnum37)2;
			}
			long_0 = num4;
		}
		if (!flag)
		{
			if (long_0 == -9223372036854775808L)
			{
				return (GEnum37)2;
			}
			long_0 = -long_0;
		}
		return (GEnum37)1;
	}

	// Token: 0x06000A0E RID: 2574 RVA: 0x00057F40 File Offset: 0x00056140
	public static GEnum37 Method1507(char[] char_0, int int_0, int int_1, out decimal decimal_0)
	{
		decimal_0 = 0m;
		if (int_1 == 0)
		{
			return (GEnum37)3;
		}
		bool flag;
		if (flag = (char_0[int_0] == '-'))
		{
			if (int_1 == 1)
			{
				return (GEnum37)3;
			}
			int_0++;
			int_1--;
		}
		int i = int_0;
		int num = int_0 + int_1;
		int num2 = num;
		int num3 = num;
		int num4 = 0;
		ulong num5 = 0UL;
		ulong num6 = 0UL;
		int num7 = 0;
		int num8 = 0;
		char? c = null;
		bool? flag2 = null;
		while (i < num)
		{
			char c2 = char_0[i];
			if (c2 == '.')
			{
				goto IL_23A;
			}
			if (c2 != 'E' && c2 != 'e')
			{
				if (c2 >= '0' && c2 <= '9')
				{
					if (i == int_0 && c2 == '0')
					{
						i++;
						if (i != num)
						{
							c2 = char_0[i];
							if (c2 == '.')
							{
								goto IL_23A;
							}
							if (c2 != 'e' && c2 != 'E')
							{
								return (GEnum37)3;
							}
							goto IL_1AE;
						}
					}
					if (num7 < 29)
					{
						if (num7 == 28)
						{
							bool? flag3 = flag2;
							bool valueOrDefault;
							if (flag3 == null)
							{
								flag2 = new bool?(num5 > 7922816251426433759UL || (num5 == 7922816251426433759UL && (num6 > 354395033UL || (num6 == 354395033UL && c2 > '5'))));
								bool? flag4 = flag2;
								valueOrDefault = flag4.GetValueOrDefault();
							}
							else
							{
								valueOrDefault = flag3.GetValueOrDefault();
							}
							if (valueOrDefault)
							{
								goto IL_191;
							}
						}
						if (num7 < 19)
						{
							num5 = num5 * 10UL + (ulong)((long)(c2 - '0'));
						}
						else
						{
							num6 = num6 * 10UL + (ulong)((long)(c2 - '0'));
						}
						num7++;
						goto IL_25B;
					}
					IL_191:
					if (c == null)
					{
						c = new char?(c2);
					}
					num8++;
					goto IL_25B;
				}
				return (GEnum37)3;
			}
			IL_1AE:
			if (i == int_0)
			{
				return (GEnum37)3;
			}
			if (i == num2)
			{
				return (GEnum37)3;
			}
			i++;
			if (i == num)
			{
				return (GEnum37)3;
			}
			if (num2 < num)
			{
				num3 = i - 1;
			}
			c2 = char_0[i];
			bool flag5 = false;
			if (c2 != '+')
			{
				if (c2 == '-')
				{
					flag5 = true;
					i++;
				}
			}
			else
			{
				i++;
			}
			while (i < num)
			{
				c2 = char_0[i];
				if (c2 < '0' || c2 > '9')
				{
					return (GEnum37)3;
				}
				int num9 = 10 * num4 + (int)(c2 - '0');
				if (num4 < num9)
				{
					num4 = num9;
				}
				i++;
			}
			if (flag5)
			{
				num4 = -num4;
			}
			IL_25B:
			i++;
			continue;
			IL_23A:
			if (i == int_0)
			{
				return (GEnum37)3;
			}
			if (i + 1 == num)
			{
				return (GEnum37)3;
			}
			if (num2 != num)
			{
				return (GEnum37)3;
			}
			num2 = i + 1;
			goto IL_25B;
		}
		num4 += num8;
		num4 -= num3 - num2;
		if (num7 <= 19)
		{
			decimal_0 = num5;
		}
		else
		{
			decimal_0 = num5 / new decimal(1, 0, 0, false, (byte)(num7 - 19)) + num6;
		}
		if (num4 > 0)
		{
			num7 += num4;
			if (num7 > 29)
			{
				return (GEnum37)2;
			}
			if (num7 == 29)
			{
				if (num4 > 1)
				{
					decimal_0 /= new decimal(1, 0, 0, false, (byte)(num4 - 1));
					if (decimal_0 > 7922816251426433759354395033m)
					{
						return (GEnum37)2;
					}
				}
				else if (decimal_0 == 7922816251426433759354395033m)
				{
					char? c3 = c;
					int? num10 = (c3 != null) ? new int?((int)c3.GetValueOrDefault()) : null;
					if (num10.GetValueOrDefault() > 53 & num10 != null)
					{
						return (GEnum37)2;
					}
				}
				decimal_0 *= 10m;
			}
			else
			{
				decimal_0 /= new decimal(1, 0, 0, false, (byte)num4);
			}
		}
		else
		{
			char? c3 = c;
			int? num10 = (c3 != null) ? new int?((int)c3.GetValueOrDefault()) : null;
			if ((num10.GetValueOrDefault() >= 53 & num10 != null) && num4 >= -28)
			{
				decimal_0 = ++decimal_0;
			}
			if (num4 < 0)
			{
				if (num7 + num4 + 28 <= 0)
				{
					decimal_0 = (flag ? 0m : 0m);
					return (GEnum37)1;
				}
				if (num4 >= -28)
				{
					decimal_0 *= new decimal(1, 0, 0, false, (byte)(-(byte)num4));
				}
				else
				{
					decimal_0 /= 10000000000000000000000000000m;
					decimal_0 *= new decimal(1, 0, 0, false, (byte)(-num4 - 28));
				}
			}
		}
		if (flag)
		{
			decimal_0 = -decimal_0;
		}
		return (GEnum37)1;
	}

	// Token: 0x06000A0F RID: 2575 RVA: 0x0000CB86 File Offset: 0x0000AD86
	public static bool Method1508(string string_0, out Guid guid_0)
	{
		return Guid.TryParseExact(string_0, "D", out guid_0);
	}

	// Token: 0x06000A10 RID: 2576 RVA: 0x00058424 File Offset: 0x00056624
	public static bool Method1509(char[] char_0, int int_0, int int_1, out int int_2)
	{
		int_2 = 0;
		for (int i = int_0; i < int_1; i++)
		{
			char c = char_0[i];
			int num;
			if (c <= '9' && c >= '0')
			{
				num = (int)(c - '0');
			}
			else if (c <= 'F' && c >= 'A')
			{
				num = (int)(c - '7');
			}
			else
			{
				if (c > 'f' || c < 'a')
				{
					int_2 = 0;
					return false;
				}
				num = (int)(c - 'W');
			}
			int_2 += num << (int_1 - 1 - i) * 4;
		}
		return true;
	}

	// Token: 0x0400050C RID: 1292
	private static readonly Dictionary<Type, GEnum50> dictionary = new Dictionary<Type, GEnum50>
	{
		{
			typeof(char),
			GEnum50.Char
		},
		{
			typeof(char?),
			GEnum50.CharNullable
		},
		{
			typeof(bool),
			GEnum50.Boolean
		},
		{
			typeof(bool?),
			GEnum50.BooleanNullable
		},
		{
			typeof(sbyte),
			GEnum50.SByte
		},
		{
			typeof(sbyte?),
			GEnum50.SByteNullable
		},
		{
			typeof(short),
			GEnum50.Int16
		},
		{
			typeof(short?),
			GEnum50.Int16Nullable
		},
		{
			typeof(ushort),
			GEnum50.UInt16
		},
		{
			typeof(ushort?),
			GEnum50.UInt16Nullable
		},
		{
			typeof(int),
			GEnum50.Int32
		},
		{
			typeof(int?),
			GEnum50.Int32Nullable
		},
		{
			typeof(byte),
			GEnum50.Byte
		},
		{
			typeof(byte?),
			GEnum50.ByteNullable
		},
		{
			typeof(uint),
			GEnum50.UInt32
		},
		{
			typeof(uint?),
			GEnum50.UInt32Nullable
		},
		{
			typeof(long),
			GEnum50.Int64
		},
		{
			typeof(long?),
			GEnum50.Int64Nullable
		},
		{
			typeof(ulong),
			GEnum50.UInt64
		},
		{
			typeof(ulong?),
			GEnum50.UInt64Nullable
		},
		{
			typeof(float),
			GEnum50.Single
		},
		{
			typeof(float?),
			GEnum50.SingleNullable
		},
		{
			typeof(double),
			GEnum50.Double
		},
		{
			typeof(double?),
			GEnum50.DoubleNullable
		},
		{
			typeof(DateTime),
			GEnum50.DateTime
		},
		{
			typeof(DateTime?),
			GEnum50.DateTimeNullable
		},
		{
			typeof(DateTimeOffset),
			GEnum50.DateTimeOffset
		},
		{
			typeof(DateTimeOffset?),
			GEnum50.DateTimeOffsetNullable
		},
		{
			typeof(decimal),
			GEnum50.Decimal
		},
		{
			typeof(decimal?),
			GEnum50.DecimalNullable
		},
		{
			typeof(Guid),
			GEnum50.Guid
		},
		{
			typeof(Guid?),
			GEnum50.GuidNullable
		},
		{
			typeof(TimeSpan),
			GEnum50.TimeSpan
		},
		{
			typeof(TimeSpan?),
			GEnum50.TimeSpanNullable
		},
		{
			typeof(BigInteger),
			GEnum50.BigInteger
		},
		{
			typeof(BigInteger?),
			GEnum50.BigIntegerNullable
		},
		{
			typeof(Uri),
			GEnum50.Uri
		},
		{
			typeof(string),
			GEnum50.String
		},
		{
			typeof(byte[]),
			GEnum50.Bytes
		},
		{
			typeof(DBNull),
			GEnum50.DBNull
		}
	};

	// Token: 0x0400050D RID: 1293
	private static readonly GClass217[] _recoveredType1927Array0920 = new GClass217[]
	{
		new GClass217(typeof(object), GEnum50.Empty),
		new GClass217(typeof(object), GEnum50.Object),
		new GClass217(typeof(object), GEnum50.DBNull),
		new GClass217(typeof(bool), GEnum50.Boolean),
		new GClass217(typeof(char), GEnum50.Char),
		new GClass217(typeof(sbyte), GEnum50.SByte),
		new GClass217(typeof(byte), GEnum50.Byte),
		new GClass217(typeof(short), GEnum50.Int16),
		new GClass217(typeof(ushort), GEnum50.UInt16),
		new GClass217(typeof(int), GEnum50.Int32),
		new GClass217(typeof(uint), GEnum50.UInt32),
		new GClass217(typeof(long), GEnum50.Int64),
		new GClass217(typeof(ulong), GEnum50.UInt64),
		new GClass217(typeof(float), GEnum50.Single),
		new GClass217(typeof(double), GEnum50.Double),
		new GClass217(typeof(decimal), GEnum50.Decimal),
		new GClass217(typeof(DateTime), GEnum50.DateTime),
		new GClass217(typeof(object), GEnum50.Empty),
		new GClass217(typeof(string), GEnum50.String)
	};

	// Token: 0x0400050E RID: 1294
	[GAttribute17(new byte[]
	{
		1,
		0,
		1,
		1,
		2,
		2,
		2
	})]
	private static readonly GClass151<GStruct31<Type, Type>, Func<object, object>> _recoveredType08380921 = new GClass151<GStruct31<Type, Type>, Func<object, object>>(new Func<GStruct31<Type, Type>, Func<object, object>>(GClass111.Method1495));

	// Token: 0x02000114 RID: 276
	public sealed class GClass112
	{
		// Token: 0x06000A12 RID: 2578 RVA: 0x0000CB94 File Offset: 0x0000AD94
		[GAttribute18(2)]
		internal object Method1489(object object_0)
		{
			return this._recoveredType06220918(null, new object[]
			{
				object_0
			});
		}

		// Token: 0x0400050F RID: 1295
		[GAttribute17(new byte[]
		{
			0,
			2,
			2
		})]
		public GDelegate44<object, object> _recoveredType06220918;
	}

	// Token: 0x02000115 RID: 277
	[GAttribute18(0)]
	public enum GEnum33
	{

	}
}
