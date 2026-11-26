using System;
using System.Runtime.InteropServices;

// Token: 0x02000A5E RID: 2654
[ComVisible(false)]
public static class GClass1339
{
	// Token: 0x06004959 RID: 18777
	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool GetKeyboardState(byte[] byte_0);

	// Token: 0x0600495A RID: 18778 RVA: 0x001DD76C File Offset: 0x001DB96C
	public static GStruct172 smethod_0()
	{
		GStruct172 result;
		if (Class4.smethod_3(out result))
		{
			return result;
		}
		GStruct172 result2 = default(GStruct172);
		byte[] array = new byte[256];
		GClass1339.GetKeyboardState(array);
		int num = 0;
		do
		{
			if ((array[num] & 128) != 0)
			{
				result2.method_0(num);
			}
			num++;
		}
		while (num < 256);
		return result2;
	}
}
