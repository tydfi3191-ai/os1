using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;

// Token: 0x02000148 RID: 328
[ComVisible(false)]
[GAttribute18(1)]
[GAttribute17(0)]
public sealed class GClass152 : GInterface12
{
	// Token: 0x06000B43 RID: 2883 RVA: 0x0000D62F File Offset: 0x0000B82F
	public GClass152(MemberInfo memberInfo_0)
	{
		GClass228.Method12216(memberInfo_0, "memberInfo");
		this.memberInfo2 = memberInfo_0;
	}

	// Token: 0x06000B44 RID: 2884 RVA: 0x0005C068 File Offset: 0x0005A268
	public void Method8004(object object_0, [GAttribute17(2)] object object_1)
	{
		try
		{
			if (this.action == null)
			{
				this.action = GClass156.GetRecoveredType04551976_2510().Method99832<object>(this.memberInfo2);
			}
			this.action(object_0, object_1);
		}
		catch (Exception exception_)
		{
			throw new GException3("Error setting value to '{0}' on '{1}'.".Method6825(CultureInfo.InvariantCulture, this.memberInfo2.Name, object_0.GetType()), exception_);
		}
	}

	// Token: 0x06000B45 RID: 2885 RVA: 0x0005C0DC File Offset: 0x0005A2DC
	[return: GAttribute17(2)]
	public object Method8005(object object_0)
	{
		object result;
		try
		{
			if (this.func == null)
			{
				this.func = GClass156.GetRecoveredType04551976_2510().Method99792<object>(this.memberInfo2);
			}
			result = this.func(object_0);
		}
		catch (Exception exception_)
		{
			throw new GException3("Error getting value from '{0}' on '{1}'.".Method6825(CultureInfo.InvariantCulture, this.memberInfo2.Name, object_0.GetType()), exception_);
		}
		return result;
	}

	// Token: 0x0400058F RID: 1423
	private readonly MemberInfo memberInfo2;

	// Token: 0x04000590 RID: 1424
	[GAttribute17(new byte[]
	{
		2,
		1,
		2
	})]
	private Func<object, object> func;

	// Token: 0x04000591 RID: 1425
	[GAttribute17(new byte[]
	{
		2,
		1,
		2
	})]
	private Action<object, object> action;
}
