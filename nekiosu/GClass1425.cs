using System;
using OpenTK.Graphics.ES20;

// Token: 0x02000AE1 RID: 2785
public static class GClass1425
{
	// Token: 0x06004DA4 RID: 19876 RVA: 0x001F45B0 File Offset: 0x001F27B0
	public static void smethod_0(int int_2)
	{
		if (GClass1425.int_1 != GControl1.BufferContextGeneration)
		{
			GClass1425.int_0 = 0;
			GClass1425.int_1 = GControl1.BufferContextGeneration;
		}
		if (int_2 == GClass1425.int_0)
		{
			return;
		}
		if (int_2 > GClass1425.int_0)
		{
			for (int i = GClass1425.int_0; i < int_2; i++)
			{
				GL.EnableVertexAttribArray(i);
			}
		}
		else
		{
			for (int j = GClass1425.int_0 - 1; j >= int_2; j--)
			{
				GL.DisableVertexAttribArray(j);
			}
		}
		GClass1425.int_0 = int_2;
	}

	// Token: 0x040039E6 RID: 14822
	private static int int_0;

	// Token: 0x040039E7 RID: 14823
	private static int int_1 = -1;
}
