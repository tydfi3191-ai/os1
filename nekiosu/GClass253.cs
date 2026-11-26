using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;

// Token: 0x020001E5 RID: 485
[GAttribute18(1)]
[ComVisible(false)]
[GAttribute17(0)]
public sealed class GClass253 : GInterface12
{
	// Token: 0x06000F61 RID: 3937 RVA: 0x0001027A File Offset: 0x0000E47A
	public GClass253(MemberInfo memberInfo_0)
	{
		GClass228.Method12216(memberInfo_0, "memberInfo");
		this.member = memberInfo_0;
	}

	// Token: 0x06000F62 RID: 3938 RVA: 0x00063CA4 File Offset: 0x00061EA4
	public void Method8004(object object_0, [GAttribute17(2)] object object_1)
	{
		try
		{
			GClass279.SetMemberValue(this.member, object_0, object_1);
		}
		catch (Exception exception_)
		{
			throw new GException3("Error setting value to '{0}' on '{1}'.".Method6825(CultureInfo.InvariantCulture, this.member.Name, object_0.GetType()), exception_);
		}
	}

	// Token: 0x06000F63 RID: 3939 RVA: 0x00063CF8 File Offset: 0x00061EF8
	[return: GAttribute17(2)]
	public object Method8005(object object_0)
	{
		object memberValue;
		try
		{
			PropertyInfo propertyInfo = this.member as PropertyInfo;
			if (propertyInfo != null && propertyInfo.PropertyType.IsByRef)
			{
				throw new InvalidOperationException("Could not create getter for {0}. ByRef return values are not supported.".Method6825(CultureInfo.InvariantCulture, propertyInfo));
			}
			memberValue = GClass279.GetMemberValue(this.member, object_0);
		}
		catch (Exception exception_)
		{
			throw new GException3("Error getting value from '{0}' on '{1}'.".Method6825(CultureInfo.InvariantCulture, this.member.Name, object_0.GetType()), exception_);
		}
		return memberValue;
	}

	// Token: 0x04000772 RID: 1906
	private readonly MemberInfo member;
}
