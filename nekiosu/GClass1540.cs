using System;

// Token: 0x02000BC2 RID: 3010
public static class GClass1540
{
	// Token: 0x060052D9 RID: 21209 RVA: 0x0020DCD4 File Offset: 0x0020BED4
	public static T[] smethod_0<T>(this T[] gparam_0, int int_0)
	{
		if (int_0 < 0)
		{
			int_0 = gparam_0.Length + int_0;
		}
		int num = int_0;
		T[] array = new T[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = gparam_0[i];
		}
		return array;
	}
}
