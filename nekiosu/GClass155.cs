using System;
using System.Globalization;
using System.Reflection;

// Token: 0x02000151 RID: 337
[GAttribute18(1)]
[GAttribute17(0)]
public abstract class GClass155
{
	// Token: 0x06000BB2 RID: 2994 RVA: 0x0005C450 File Offset: 0x0005A650
	[return: GAttribute17(new byte[]
	{
		1,
		1,
		2
	})]
	public Func<T, object> Method99792<[GAttribute17(2)] T>(MemberInfo memberInfo_0)
	{
		PropertyInfo propertyInfo = memberInfo_0 as PropertyInfo;
		if (propertyInfo != null)
		{
			if (propertyInfo.PropertyType.IsByRef)
			{
				throw new InvalidOperationException("Could not create getter for {0}. ByRef return values are not supported.".Method6825(CultureInfo.InvariantCulture, propertyInfo));
			}
			return this.Method99792<T>(propertyInfo);
		}
		else
		{
			FieldInfo fieldInfo = memberInfo_0 as FieldInfo;
			if (fieldInfo == null)
			{
				throw new Exception("Could not create getter for {0}.".Method6825(CultureInfo.InvariantCulture, memberInfo_0));
			}
			return this.Method99792<T>(fieldInfo);
		}
	}

	// Token: 0x06000BB3 RID: 2995 RVA: 0x0005C4BC File Offset: 0x0005A6BC
	[return: GAttribute17(new byte[]
	{
		1,
		1,
		2
	})]
	public Action<T, object> Method99832<[GAttribute17(2)] T>(MemberInfo memberInfo_0)
	{
		PropertyInfo propertyInfo = memberInfo_0 as PropertyInfo;
		if (propertyInfo != null)
		{
			return this.Method99832<T>(propertyInfo);
		}
		FieldInfo fieldInfo = memberInfo_0 as FieldInfo;
		if (fieldInfo == null)
		{
			throw new Exception("Could not create setter for {0}.".Method6825(CultureInfo.InvariantCulture, memberInfo_0));
		}
		return this.Method99832<T>(fieldInfo);
	}

	// Token: 0x06000BB4 RID: 2996
	[return: GAttribute17(new byte[]
	{
		1,
		1,
		2
	})]
	public abstract GDelegate44<T, object> Method9975<[GAttribute17(2)] T>(MethodBase methodBase_0);

	// Token: 0x06000BB5 RID: 2997
	public abstract GDelegate46<object> Method9974(MethodBase methodBase_0);

	// Token: 0x06000BB6 RID: 2998
	public abstract Func<T> Method9977<[GAttribute17(2)] T>(Type type_0);

	// Token: 0x06000BB7 RID: 2999
	[return: GAttribute17(new byte[]
	{
		1,
		1,
		2
	})]
	public abstract Func<T, object> Method99792<[GAttribute17(2)] T>(PropertyInfo propertyInfo_0);

	// Token: 0x06000BB8 RID: 3000
	[return: GAttribute17(new byte[]
	{
		1,
		1,
		2
	})]
	public abstract Func<T, object> Method99792<[GAttribute17(2)] T>(FieldInfo fieldInfo_0);

	// Token: 0x06000BB9 RID: 3001
	[return: GAttribute17(new byte[]
	{
		1,
		1,
		2
	})]
	public abstract Action<T, object> Method99832<[GAttribute17(2)] T>(FieldInfo fieldInfo_0);

	// Token: 0x06000BBA RID: 3002
	[return: GAttribute17(new byte[]
	{
		1,
		1,
		2
	})]
	public abstract Action<T, object> Method99832<[GAttribute17(2)] T>(PropertyInfo propertyInfo_0);
}
