using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text;

// Token: 0x020001FC RID: 508
[GAttribute18(1)]
[GAttribute17(0)]
public static class GClass275
{
	// Token: 0x06001016 RID: 4118 RVA: 0x00065464 File Offset: 0x00063664
	private static GClass206 Method5802([GAttribute17(new byte[]
	{
		0,
		1,
		2
	})] GStruct31<Type, GClass254> gstruct31_0)
	{
		Type item = gstruct31_0._item5821;
		string[] names = Enum.GetNames(item);
		string[] array = new string[names.Length];
		ulong[] array2 = new ulong[names.Length];
		for (int i = 0; i < names.Length; i++)
		{
			string text = names[i];
			FieldInfo field = item.GetField(text, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			array2[i] = GClass275.ToUInt64(field.GetValue(null));
			string text2 = field.GetCustomAttributes(typeof(EnumMemberAttribute), true).Cast<EnumMemberAttribute>().Select(new Func<EnumMemberAttribute, string>(GClass275.GClass276.instance.Method5800)).SingleOrDefault<string>();
			bool bool_ = text2 != null;
			if (text2 == null)
			{
				text2 = text;
			}
			string text3 = text2;
			if (Array.IndexOf<string>(array, text3, 0, i) != -1)
			{
				throw new InvalidOperationException("Enum name '{0}' already exists on enum '{1}'.".Method6825(CultureInfo.InvariantCulture, text3, item.Name));
			}
			array[i] = ((gstruct31_0._item5822 != null) ? gstruct31_0._item5822.GetPropertyName(text3, bool_) : text3);
		}
		return new GClass206(item.IsDefined(typeof(FlagsAttribute), false), array2, names, array);
	}

	// Token: 0x06001017 RID: 4119 RVA: 0x0006557C File Offset: 0x0006377C
	[GAttribute18(0)]
	[return: GAttribute17(new byte[]
	{
		1,
		0
	})]
	public static IList<T> Method5803<T>(T gparam_0) where T : struct
	{
		Type typeFromHandle = typeof(T);
		if (!typeFromHandle.IsDefined(typeof(FlagsAttribute), false))
		{
			throw new ArgumentException("Enum type {0} is not a set of flags.".Method6825(CultureInfo.InvariantCulture, typeFromHandle));
		}
		Type underlyingType = Enum.GetUnderlyingType(gparam_0.GetType());
		ulong num = GClass275.ToUInt64(gparam_0);
		GClass206 enumValuesAndNames = GClass275.GetEnumValuesAndNames(typeFromHandle);
		IList<T> list = new List<T>();
		for (int i = 0; i < enumValuesAndNames.numberArray2.Length; i++)
		{
			ulong num2 = enumValuesAndNames.numberArray2[i];
			if ((num & num2) == num2 && num2 != 0UL)
			{
				list.Add((T)((object)Convert.ChangeType(num2, underlyingType, CultureInfo.CurrentCulture)));
			}
		}
		if (list.Count == 0 && enumValuesAndNames.numberArray2.Any(new Func<ulong, bool>(GClass275.GClass277<T>._recoveredType10504627.Method5801)))
		{
			list.Add(default(T));
		}
		return list;
	}

	// Token: 0x06001018 RID: 4120 RVA: 0x000109F7 File Offset: 0x0000EBF7
	public static bool Method5804(Type type_0, object object_0, bool bool_0, [GAttribute17(2)] [GAttribute16(true)] out string string_0)
	{
		return GClass275.Method5804(type_0, object_0, bool_0 ? GClass275._recoveredType22124630 : null, out string_0);
	}

	// Token: 0x06001019 RID: 4121 RVA: 0x00065670 File Offset: 0x00063870
	public static bool Method5804(Type type_0, object object_0, [GAttribute17(2)] GClass254 gclass254_0, [GAttribute17(2)] [GAttribute16(true)] out string string_0)
	{
		GClass206 gclass = GClass275._recoveredType08384629.Method4701(new GStruct31<Type, GClass254>(type_0, gclass254_0));
		ulong num = GClass275.ToUInt64(object_0);
		if (gclass.flag2)
		{
			string_0 = GClass275.Method5806(gclass, num);
			return string_0 != null;
		}
		int num2 = Array.BinarySearch<ulong>(gclass.numberArray2, num);
		if (num2 >= 0)
		{
			string_0 = gclass.textArray4[num2];
			return true;
		}
		string_0 = null;
		return false;
	}

	// Token: 0x0600101A RID: 4122 RVA: 0x000656D0 File Offset: 0x000638D0
	[return: GAttribute17(2)]
	private static string Method5806(GClass206 gclass206_0, ulong ulong_0)
	{
		string[] textArray = gclass206_0.textArray4;
		ulong[] numberArray = gclass206_0.numberArray2;
		int num = numberArray.Length - 1;
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		ulong num2 = ulong_0;
		while (num >= 0 && (num != 0 || numberArray[num] != 0UL))
		{
			if ((ulong_0 & numberArray[num]) == numberArray[num])
			{
				ulong_0 -= numberArray[num];
				if (!flag)
				{
					stringBuilder.Insert(0, ", ");
				}
				string value = textArray[num];
				stringBuilder.Insert(0, value);
				flag = false;
			}
			num--;
		}
		if (ulong_0 != 0UL)
		{
			return null;
		}
		if (num2 != 0UL)
		{
			return stringBuilder.ToString();
		}
		if (numberArray.Length != 0 && numberArray[0] == 0UL)
		{
			return textArray[0];
		}
		return null;
	}

	// Token: 0x0600101B RID: 4123 RVA: 0x00010A0C File Offset: 0x0000EC0C
	public static GClass206 GetEnumValuesAndNames(Type type_0)
	{
		return GClass275._recoveredType08384629.Method4701(new GStruct31<Type, GClass254>(type_0, null));
	}

	// Token: 0x0600101C RID: 4124 RVA: 0x00065764 File Offset: 0x00063964
	private static ulong ToUInt64(object object_0)
	{
		bool flag;
		switch (GClass111.Method1490(object_0.GetType(), out flag))
		{
		case GEnum50.Char:
			return (ulong)((char)object_0);
		case GEnum50.Boolean:
			return (ulong)Convert.ToByte((bool)object_0);
		case GEnum50.SByte:
			return (ulong)((long)((sbyte)object_0));
		case GEnum50.Int16:
			return (ulong)((long)((short)object_0));
		case GEnum50.UInt16:
			return (ulong)((ushort)object_0);
		case GEnum50.Int32:
			return (ulong)((long)((int)object_0));
		case GEnum50.Byte:
			return (ulong)((byte)object_0);
		case GEnum50.UInt32:
			return (ulong)((uint)object_0);
		case GEnum50.Int64:
			return (ulong)((long)object_0);
		case GEnum50.UInt64:
			return (ulong)object_0;
		}
		throw new InvalidOperationException("Unknown enum type.");
	}

	// Token: 0x0600101D RID: 4125 RVA: 0x00065848 File Offset: 0x00063A48
	public static object ParseEnum(Type type_0, [GAttribute17(2)] GClass254 gclass254_0, string string_0, bool bool_0)
	{
		GClass228.Method12216(type_0, "enumType");
		GClass228.Method12216(string_0, "value");
		if (!type_0.Method6709())
		{
			throw new ArgumentException("Type provided must be an Enum.", "enumType");
		}
		GClass206 gclass = GClass275._recoveredType08384629.Method4701(new GStruct31<Type, GClass254>(type_0, gclass254_0));
		string[] textArray = gclass.textArray3;
		string[] textArray2 = gclass.textArray4;
		ulong[] numberArray = gclass.numberArray2;
		int? num = GClass275.Method5811(textArray2, string_0, 0, string_0.Length, StringComparison.Ordinal);
		if (num != null)
		{
			return Enum.ToObject(type_0, numberArray[num.Value]);
		}
		int num2 = -1;
		int i = 0;
		while (i < string_0.Length)
		{
			if (char.IsWhiteSpace(string_0[i]))
			{
				i++;
			}
			else
			{
				num2 = i;
				IL_A9:
				if (num2 == -1)
				{
					throw new ArgumentException("Must specify valid information for parsing in the string.");
				}
				char c = string_0[num2];
				if (char.IsDigit(c) || c == '-' || c == '+')
				{
					Type underlyingType = Enum.GetUnderlyingType(type_0);
					string_0 = string_0.Trim();
					object obj = null;
					try
					{
						obj = Convert.ChangeType(string_0, underlyingType, CultureInfo.InvariantCulture);
					}
					catch (FormatException)
					{
					}
					if (obj != null)
					{
						if (bool_0)
						{
							throw new FormatException("Integer string '{0}' is not allowed.".Method6825(CultureInfo.InvariantCulture, string_0));
						}
						return Enum.ToObject(type_0, obj);
					}
				}
				ulong num3 = 0UL;
				int j = num2;
				while (j <= string_0.Length)
				{
					int num4 = string_0.IndexOf(',', j);
					if (num4 == -1)
					{
						num4 = string_0.Length;
					}
					int num5 = num4;
					while (j < num4 && char.IsWhiteSpace(string_0[j]))
					{
						j++;
					}
					while (num5 > j && char.IsWhiteSpace(string_0[num5 - 1]))
					{
						num5--;
					}
					int int_ = num5 - j;
					num = GClass275.Method5810(string_0, textArray, textArray2, j, int_, StringComparison.Ordinal);
					if (num == null)
					{
						num = GClass275.Method5810(string_0, textArray, textArray2, j, int_, StringComparison.OrdinalIgnoreCase);
					}
					if (num != null)
					{
						num3 |= numberArray[num.Value];
						j = num4 + 1;
					}
					else
					{
						num = GClass275.Method5811(textArray2, string_0, 0, string_0.Length, StringComparison.OrdinalIgnoreCase);
						if (num == null)
						{
							throw new ArgumentException("Requested value '{0}' was not found.".Method6825(CultureInfo.InvariantCulture, string_0));
						}
						return Enum.ToObject(type_0, numberArray[num.Value]);
					}
				}
				return Enum.ToObject(type_0, num3);
			}
		}
		goto IL_A9;
	}

	// Token: 0x0600101E RID: 4126 RVA: 0x00065A94 File Offset: 0x00063C94
	private static int? Method5810(string string_0, string[] string_1, string[] string_2, int int_0, int int_1, StringComparison stringComparison_0)
	{
		int? result = GClass275.Method5811(string_2, string_0, int_0, int_1, stringComparison_0);
		if (result == null)
		{
			result = GClass275.Method5811(string_1, string_0, int_0, int_1, stringComparison_0);
		}
		return result;
	}

	// Token: 0x0600101F RID: 4127 RVA: 0x00065AC8 File Offset: 0x00063CC8
	private static int? Method5811(string[] string_0, string string_1, int int_0, int int_1, StringComparison stringComparison_0)
	{
		for (int i = 0; i < string_0.Length; i++)
		{
			if (string_0[i].Length == int_1 && string.Compare(string_0[i], 0, string_1, int_0, int_1, stringComparison_0) == 0)
			{
				return new int?(i);
			}
		}
		return null;
	}

	// Token: 0x040007D4 RID: 2004
	[GAttribute17(new byte[]
	{
		1,
		0,
		1,
		2,
		1
	})]
	private static readonly GClass151<GStruct31<Type, GClass254>, GClass206> _recoveredType08384629 = new GClass151<GStruct31<Type, GClass254>, GClass206>(new Func<GStruct31<Type, GClass254>, GClass206>(GClass275.Method5802));

	// Token: 0x040007D5 RID: 2005
	private static GClass258 _recoveredType22124630 = new GClass258();

	// Token: 0x020001FD RID: 509
	[Serializable]
	public sealed class GClass276
	{
		// Token: 0x06001021 RID: 4129 RVA: 0x00010A41 File Offset: 0x0000EC41
		[GAttribute18(0)]
		internal string Method5800(EnumMemberAttribute enumMemberAttribute_0)
		{
			return enumMemberAttribute_0.Value;
		}

		// Token: 0x040007D6 RID: 2006
		[GAttribute17(0)]
		public static readonly GClass275.GClass276 instance = new GClass275.GClass276();

		// Token: 0x040007D7 RID: 2007
		[GAttribute17(0)]
		public static Func<EnumMemberAttribute, string> func;
	}

	// Token: 0x020001FE RID: 510
	[Serializable]
	public sealed class GClass277<TItem> where TItem : struct
	{
		// Token: 0x06001024 RID: 4132 RVA: 0x00010A55 File Offset: 0x0000EC55
		internal bool Method5801(ulong ulong_0)
		{
			return ulong_0 == 0UL;
		}

		// Token: 0x040007D8 RID: 2008
		[GAttribute17(0)]
		public static readonly GClass275.GClass277<TItem> _recoveredType10504627 = new GClass275.GClass277<TItem>();

		// Token: 0x040007D9 RID: 2009
		[GAttribute17(0)]
		public static Func<ulong, bool> _func4628;
	}
}
