using System;
using System.Collections.Generic;

// Token: 0x02000B0E RID: 2830
public static class GClass1454
{
	// Token: 0x06004EA8 RID: 20136 RVA: 0x001F8E78 File Offset: 0x001F7078
	internal static void smethod_0()
	{
		GClass1454.GClass1455 gclass = new GClass1454.GClass1455();
		if (GClass1187.int_2 >= GClass1454.int_0 && GClass1454.queue_0.Count != 0)
		{
			gclass.gclass1344_0 = GClass1454.queue_0.Dequeue();
			gclass.gclass1344_0.method_0();
			GClass1454.list_0[gclass.gclass1344_0.int_1] = true;
			GClass1454.int_0 = GClass1187.int_2 + gclass.gclass1344_0.int_0 + 300;
			GClass1187.gclass621_0.Schedule(new GDelegate130(gclass.method_0), false);
		}
	}

	// Token: 0x04003AA4 RID: 15012
	private static List<bool> list_0 = new List<bool>();

	// Token: 0x04003AA5 RID: 15013
	private static readonly Queue<GClass1344> queue_0 = new Queue<GClass1344>();

	// Token: 0x04003AA6 RID: 15014
	private static int int_0;

	// Token: 0x02000B0F RID: 2831
	public sealed class GClass1455
	{
		// Token: 0x06004EAA RID: 20138 RVA: 0x00036C94 File Offset: 0x00034E94
		internal void method_0()
		{
			GClass1187.gclass1405_3.method_13<GClass1360>(this.gclass1344_0.list_0);
			GClass1233.smethod_1(this.gclass1344_0.string_0, this.gclass1344_0.int_0, (GEnum197)0);
		}

		// Token: 0x04003AA7 RID: 15015
		public GClass1344 gclass1344_0;
	}
}
