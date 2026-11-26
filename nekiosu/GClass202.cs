using System;

// Token: 0x02000193 RID: 403
[GAttribute18(2)]
[GAttribute17(0)]
public static class GClass202
{
	// Token: 0x06000D1F RID: 3359 RVA: 0x0000E6AC File Offset: 0x0000C8AC
	[GAttribute18(1)]
	public static char[] Method9987([GAttribute17(2)] GInterface18<char> ginterface18_0, int int_0)
	{
		if (ginterface18_0 == null)
		{
			return new char[int_0];
		}
		return ginterface18_0.Method10338(int_0);
	}

	// Token: 0x06000D20 RID: 3360 RVA: 0x0000E6BF File Offset: 0x0000C8BF
	public static void Method9988(GInterface18<char> ginterface18_0, char[] char_0)
	{
		if (ginterface18_0 != null)
		{
			ginterface18_0.Method10339(char_0);
		}
	}

	// Token: 0x06000D21 RID: 3361 RVA: 0x0000E6CB File Offset: 0x0000C8CB
	[return: GAttribute17(1)]
	public static char[] Method9989(GInterface18<char> ginterface18_0, int int_0, char[] char_0)
	{
		if (ginterface18_0 == null)
		{
			return new char[int_0];
		}
		if (char_0 != null)
		{
			ginterface18_0.Method10339(char_0);
		}
		return ginterface18_0.Method10338(int_0);
	}
}
