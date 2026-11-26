using System;
using System.Collections.Generic;
using System.Reflection;

// Token: 0x0200037E RID: 894
[GAttribute18(1)]
[GAttribute17(0)]
public static class GClass468
{
	// Token: 0x06001A8D RID: 6797 RVA: 0x0001700B File Offset: 0x0001520B
	public static MemberTypes Method6702(this MemberInfo memberInfo_0)
	{
		return memberInfo_0.MemberType;
	}

	// Token: 0x06001A8E RID: 6798 RVA: 0x00017013 File Offset: 0x00015213
	public static bool Method6703(this Type type_0)
	{
		return type_0.ContainsGenericParameters;
	}

	// Token: 0x06001A8F RID: 6799 RVA: 0x0001701B File Offset: 0x0001521B
	public static bool Method6704(this Type type_0)
	{
		return type_0.IsInterface;
	}

	// Token: 0x06001A90 RID: 6800 RVA: 0x00017023 File Offset: 0x00015223
	public static bool Method6705(this Type type_0)
	{
		return type_0.IsGenericType;
	}

	// Token: 0x06001A91 RID: 6801 RVA: 0x0001702B File Offset: 0x0001522B
	public static bool Method6706(this Type type_0)
	{
		return type_0.IsGenericTypeDefinition;
	}

	// Token: 0x06001A92 RID: 6802 RVA: 0x00017033 File Offset: 0x00015233
	[return: GAttribute17(2)]
	public static Type Method6707(this Type type_0)
	{
		return type_0.BaseType;
	}

	// Token: 0x06001A93 RID: 6803 RVA: 0x0001703B File Offset: 0x0001523B
	public static Assembly Method6708(this Type type_0)
	{
		return type_0.Assembly;
	}

	// Token: 0x06001A94 RID: 6804 RVA: 0x00017043 File Offset: 0x00015243
	public static bool Method6709(this Type type_0)
	{
		return type_0.IsEnum;
	}

	// Token: 0x06001A95 RID: 6805 RVA: 0x0001704B File Offset: 0x0001524B
	public static bool Method6710(this Type type_0)
	{
		return type_0.IsClass;
	}

	// Token: 0x06001A96 RID: 6806 RVA: 0x00017053 File Offset: 0x00015253
	public static bool Method6711(this Type type_0)
	{
		return type_0.IsSealed;
	}

	// Token: 0x06001A97 RID: 6807 RVA: 0x0001705B File Offset: 0x0001525B
	public static bool Method6712(this Type type_0)
	{
		return type_0.IsAbstract;
	}

	// Token: 0x06001A98 RID: 6808 RVA: 0x00017063 File Offset: 0x00015263
	public static bool Method6713(this Type type_0)
	{
		return type_0.IsVisible;
	}

	// Token: 0x06001A99 RID: 6809 RVA: 0x0001706B File Offset: 0x0001526B
	public static bool Method6714(this Type type_0)
	{
		return type_0.IsValueType;
	}

	// Token: 0x06001A9A RID: 6810 RVA: 0x00017073 File Offset: 0x00015273
	public static bool Method6715(this Type type_0)
	{
		return type_0.IsPrimitive;
	}

	// Token: 0x06001A9B RID: 6811 RVA: 0x0008CE74 File Offset: 0x0008B074
	public static bool Method6716(this Type type_0, string string_0, bool bool_0, [GAttribute17(2)] [GAttribute16(true)] out Type type_1)
	{
		Type type = type_0;
		while (type != null)
		{
			if (string.Equals(type.FullName, string_0, StringComparison.Ordinal))
			{
				type_1 = type;
				return true;
			}
			type = type.Method6707();
		}
		if (bool_0)
		{
			Type[] interfaces = type_0.GetInterfaces();
			for (int i = 0; i < interfaces.Length; i++)
			{
				if (string.Equals(interfaces[i].Name, string_0, StringComparison.Ordinal))
				{
					type_1 = type_0;
					return true;
				}
			}
		}
		type_1 = null;
		return false;
	}

	// Token: 0x06001A9C RID: 6812 RVA: 0x0008CEE0 File Offset: 0x0008B0E0
	public static bool Method6716(this Type type_0, string string_0, bool bool_0)
	{
		Type type;
		return type_0.Method6716(string_0, bool_0, out type);
	}

	// Token: 0x06001A9D RID: 6813 RVA: 0x0008CEF8 File Offset: 0x0008B0F8
	public static bool Method6718(this Type type_0, Type type_1)
	{
		Type type = type_0;
		while (type != null)
		{
			foreach (Type type2 in ((IEnumerable<Type>)type.GetInterfaces()))
			{
				if (type2 == type_1 || (type2 != null && type2.Method6718(type_1)))
				{
					return true;
				}
			}
			type = type.Method6707();
		}
		return false;
	}
}
