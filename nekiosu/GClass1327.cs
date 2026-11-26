using System;
using System.Runtime.CompilerServices;

// Token: 0x02000A48 RID: 2632
public static class GClass1327
{
	// Token: 0x060048D1 RID: 18641 RVA: 0x0003336F File Offset: 0x0003156F
	internal static void smethod_0()
	{
		GEnum249 genum249_ = (GEnum249)8;
		GDelegate134 gdelegate134_;
		if ((gdelegate134_ = GClass1327.<>O.<0>__HandleInput) == null)
		{
			gdelegate134_ = (GClass1327.<>O.<0>__HandleInput = new GDelegate134(GClass1327.smethod_1));
		}
		GClass1328.smethod_39(genum249_, gdelegate134_, GEnum192.Highest, (GEnum193)2);
	}

	// Token: 0x060048D2 RID: 18642 RVA: 0x00033394 File Offset: 0x00031594
	private static bool smethod_1(object object_0, EventArgs eventArgs_0)
	{
		if (GClass1327.bool_0)
		{
			GClass1233.smethod_2();
			GClass1327.bool_0 = false;
		}
		GClass1327.int_0 = GClass1187.int_2;
		return false;
	}

	// Token: 0x060048D3 RID: 18643 RVA: 0x000333B3 File Offset: 0x000315B3
	internal static void smethod_2()
	{
		GClass1327.int_0 = GClass1187.int_2;
	}

	// Token: 0x060048D4 RID: 18644 RVA: 0x00006E54 File Offset: 0x00005054
	internal static void smethod_3(int int_1)
	{
	}

	// Token: 0x0400361D RID: 13853
	private static int int_0;

	// Token: 0x0400361E RID: 13854
	private static bool bool_0;

	// Token: 0x02000A49 RID: 2633
	[CompilerGenerated]
	private static class <>O
	{
		// Token: 0x0400361F RID: 13855
		public static GDelegate134 <0>__HandleInput;
	}
}
