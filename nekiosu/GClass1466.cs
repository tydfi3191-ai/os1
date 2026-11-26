using System;
using OpenTK.Graphics.ES20;

// Token: 0x02000B21 RID: 2849
public static class GClass1466
{
	// Token: 0x06004F05 RID: 20229 RVA: 0x001FA7D0 File Offset: 0x001F89D0
	internal static void smethod_0(int int_3)
	{
		if (int_3 < 0 || int_3 > 65536)
		{
			throw new ArgumentOutOfRangeException("count");
		}
		if (GClass1466.int_2 != GControl1.BufferContextGeneration)
		{
			GL.GenBuffers(1, ref GClass1466.int_0);
			GClass1466.int_2 = GControl1.BufferContextGeneration;
			GClass1466.int_1 = 0;
		}
		GControl1.smethod_19(34963, GClass1466.int_0);
		if (int_3 <= GClass1466.int_1)
		{
			return;
		}
		ushort[] array = new ushort[int_3];
		for (int i = 0; i < int_3; i++)
		{
			array[i] = (ushort)i;
		}
		GL.BufferData<ushort>(34963, (IntPtr)(int_3 * 2), array, 35044);
		GClass1466.int_1 = int_3;
	}

	// Token: 0x04003AFB RID: 15099
	public static int int_0;

	// Token: 0x04003AFC RID: 15100
	public static int int_1;

	// Token: 0x04003AFD RID: 15101
	private static int int_2 = -1;
}
