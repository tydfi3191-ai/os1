using System;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;

// Token: 0x02000BC3 RID: 3011
[ComVisible(false)]
public static class GClass1541
{
	// Token: 0x060052DA RID: 21210 RVA: 0x0020DD10 File Offset: 0x0020BF10
	public static string smethod_0(this Enum enum_0)
	{
		MemberInfo[] member = enum_0.GetType().GetMember(enum_0.ToString());
		if (member != null && member.Length != 0)
		{
			object[] customAttributes = member[0].GetCustomAttributes(typeof(DescriptionAttribute), false);
			if (customAttributes != null && customAttributes.Count<object>() > 0)
			{
				return ((DescriptionAttribute)customAttributes.ElementAt(0)).Description;
			}
		}
		return enum_0.ToString();
	}
}
