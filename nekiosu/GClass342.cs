using System;
using System.Reflection;
using System.Runtime.Remoting.Messaging;
using System.Threading;
using System.Web;

// Token: 0x0200025C RID: 604
public sealed class GClass342
{
	// Token: 0x0600126E RID: 4718 RVA: 0x00006D4B File Offset: 0x00004F4B
	private GClass342()
	{
	}

	// Token: 0x0600126F RID: 4719 RVA: 0x0006F608 File Offset: 0x0006D808
	private static string Method2780()
	{
		FieldInfo field = typeof(HttpContext).GetField("CallContextSlotName", BindingFlags.Static | BindingFlags.NonPublic);
		if (field != null)
		{
			return (string)field.GetValue(null);
		}
		return "HttpContext";
	}

	// Token: 0x06001270 RID: 4720 RVA: 0x00012142 File Offset: 0x00010342
	public bool Method2781()
	{
		return this.logicalCallContext != null;
	}

	// Token: 0x06001271 RID: 4721 RVA: 0x0001214D File Offset: 0x0001034D
	public bool Method2782()
	{
		return this.httpContext != null;
	}

	// Token: 0x06001272 RID: 4722 RVA: 0x0006F648 File Offset: 0x0006D848
	public static GClass342 Method2783(bool bool_0, bool bool_1)
	{
		GClass342 gclass = new GClass342();
		if (bool_0 && GClass342.methodInfo != null)
		{
			gclass.logicalCallContext = (LogicalCallContext)GClass342.methodInfo.Invoke(Thread.CurrentThread, null);
			if (gclass.logicalCallContext != null)
			{
				gclass.logicalCallContext = (LogicalCallContext)gclass.logicalCallContext.Clone();
			}
		}
		if (bool_1 && HttpContext.Current != null)
		{
			gclass.httpContext = HttpContext.Current;
		}
		return gclass;
	}

	// Token: 0x06001273 RID: 4723 RVA: 0x0006F6BC File Offset: 0x0006D8BC
	public static void Method2784(GClass342 gclass342_0)
	{
		if (gclass342_0 == null)
		{
			throw new ArgumentNullException("callerThreadContext");
		}
		if (gclass342_0.logicalCallContext != null && GClass342.methodInfo2 != null)
		{
			GClass342.methodInfo2.Invoke(Thread.CurrentThread, new object[]
			{
				gclass342_0.logicalCallContext
			});
		}
		if (gclass342_0.httpContext != null)
		{
			HttpContext.Current = gclass342_0.httpContext;
		}
	}

	// Token: 0x040008E7 RID: 2279
	private static readonly MethodInfo methodInfo = typeof(Thread).GetMethod("GetLogicalCallContext", BindingFlags.Instance | BindingFlags.NonPublic);

	// Token: 0x040008E8 RID: 2280
	private static readonly MethodInfo methodInfo2 = typeof(Thread).GetMethod("SetLogicalCallContext", BindingFlags.Instance | BindingFlags.NonPublic);

	// Token: 0x040008E9 RID: 2281
	private static string text = GClass342.Method2780();

	// Token: 0x040008EA RID: 2282
	private HttpContext httpContext;

	// Token: 0x040008EB RID: 2283
	private LogicalCallContext logicalCallContext;
}
