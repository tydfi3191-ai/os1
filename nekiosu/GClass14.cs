using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x0200001C RID: 28
[StructLayout(LayoutKind.Auto, CharSet = CharSet.Auto)]
public static class GClass14
{
	// Token: 0x060000A2 RID: 162 RVA: 0x00006D53 File Offset: 0x00004F53
	internal static bool ListHasItems<T>(List<T> list_0)
	{
		if (list_0 == null)
		{
			throw new ArgumentNullException();
		}
		return list_0.Count != 0;
	}

	// Token: 0x060000A3 RID: 163 RVA: 0x0003DA90 File Offset: 0x0003BC90
	internal static T ListFirstOrDefault<T>(List<T> list_0)
	{
		if (list_0 == null)
		{
			throw new ArgumentNullException();
		}
		if (list_0.Count > 0)
		{
			return list_0[0];
		}
		return default(T);
	}

	// Token: 0x060000A4 RID: 164 RVA: 0x0003DAC0 File Offset: 0x0003BCC0
	internal static T ArrayFirstOrDefault<T>(T[] gparam_0)
	{
		if (gparam_0 == null)
		{
			throw new ArgumentNullException();
		}
		if (gparam_0.Length != 0)
		{
			return gparam_0[0];
		}
		return default(T);
	}

	// Token: 0x060000A5 RID: 165 RVA: 0x00006D67 File Offset: 0x00004F67
	internal static bool ArrayHasItems<T>(T[] gparam_0)
	{
		if (gparam_0 == null)
		{
			throw new ArgumentNullException();
		}
		return gparam_0.Length != 0;
	}
}
