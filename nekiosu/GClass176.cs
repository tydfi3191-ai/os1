using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;

// Token: 0x0200016E RID: 366
[ComVisible(false)]
[GAttribute17(0)]
[GAttribute18(1)]
public sealed class GClass176 : GInterface12
{
	// Token: 0x06000C42 RID: 3138 RVA: 0x0000DF99 File Offset: 0x0000C199
	public GClass176(MemberInfo memberInfo_0)
	{
		GClass228.Method12216(memberInfo_0, "memberInfo");
		this.memberInfo2 = memberInfo_0;
	}

	// Token: 0x06000C43 RID: 3139 RVA: 0x0005D9D4 File Offset: 0x0005BBD4
	public void Method8004(object object_0, [GAttribute17(2)] object object_1)
	{
		try
		{
			if (this.action == null)
			{
				this.action = GClass158.GetRecoveredType17897850_9972().Method99832<object>(this.memberInfo2);
			}
			this.action(object_0, object_1);
		}
		catch (Exception exception_)
		{
			throw new GException3("Error setting value to '{0}' on '{1}'.".Method6825(CultureInfo.InvariantCulture, this.memberInfo2.Name, object_0.GetType()), exception_);
		}
	}

	// Token: 0x06000C44 RID: 3140 RVA: 0x0005DA48 File Offset: 0x0005BC48
	[return: GAttribute17(2)]
	public object Method8005(object object_0)
	{
		object result;
		try
		{
			if (this.func == null)
			{
				this.func = GClass158.GetRecoveredType17897850_9972().Method99792<object>(this.memberInfo2);
			}
			result = this.func(object_0);
		}
		catch (Exception exception_)
		{
			throw new GException3("Error getting value from '{0}' on '{1}'.".Method6825(CultureInfo.InvariantCulture, this.memberInfo2.Name, object_0.GetType()), exception_);
		}
		return result;
	}

	// Token: 0x04000604 RID: 1540
	private readonly MemberInfo memberInfo2;

	// Token: 0x04000605 RID: 1541
	[GAttribute17(new byte[]
	{
		2,
		1,
		2
	})]
	private Func<object, object> func;

	// Token: 0x04000606 RID: 1542
	[GAttribute17(new byte[]
	{
		2,
		1,
		2
	})]
	private Action<object, object> action;
}
