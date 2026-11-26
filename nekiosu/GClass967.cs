using System;
using System.Collections.Generic;

// Token: 0x02000700 RID: 1792
[Attribute2]
public static class GClass967
{
	// Token: 0x17000286 RID: 646
	// (get) Token: 0x060034E6 RID: 13542 RVA: 0x0015CAE0 File Offset: 0x0015ACE0
	private static GEnum169 Rule
	{
		get
		{
			GClass567 gclass567_ = GClass567.gclass567_0;
			if (GClass1187.genum113_1 == GEnum113.Play && gclass567_ != null && gclass567_.gclass1095_0 != null)
			{
				GClass934 gclass934_ = GClass567.gclass934_0;
				if (((gclass934_ != null) ? gclass934_.gclass1116_0 : null) != null && GClass567.bool_36 && !GClass567.bool_6 && !GClass567.bool_0)
				{
					return GClass567.gclass934_0.gclass1116_0.genum169_1;
				}
			}
			return GEnum169.None;
		}
	}

	// Token: 0x17000287 RID: 647
	// (get) Token: 0x060034E7 RID: 13543 RVA: 0x0002736A File Offset: 0x0002556A
	public static bool IsActive
	{
		get
		{
			return GClass967.Rule > GEnum169.None;
		}
	}

	// Token: 0x060034E8 RID: 13544 RVA: 0x00027374 File Offset: 0x00025574
	public static void Reset()
	{
		GClass967.enum8_0 = GClass967.Enum8.None;
		GClass967.list_0 = null;
		GClass967.gclass1095_0 = null;
	}

	// Token: 0x060034E9 RID: 13545 RVA: 0x00027388 File Offset: 0x00025588
	public static void smethod_0()
	{
		if (GClass967.enum8_0 != GClass967.Enum8.None && GClass967.Rule != GEnum169.None && GClass967.smethod_2())
		{
			GClass967.enum8_0 = GClass967.Enum8.None;
		}
	}

	// Token: 0x060034EA RID: 13546 RVA: 0x0015CB40 File Offset: 0x0015AD40
	public static bool smethod_1(bool bool_0)
	{
		GEnum169 rule = GClass967.Rule;
		if (rule == GEnum169.None || GClass967.smethod_2())
		{
			return true;
		}
		GClass967.Enum8 @enum = bool_0 ? GClass967.Enum8.Left : GClass967.Enum8.Right;
		if ((rule == GEnum169.Alternate) ? (GClass967.enum8_0 != @enum) : (GClass967.enum8_0 == GClass967.Enum8.None || GClass967.enum8_0 == @enum))
		{
			GClass967.enum8_0 = @enum;
			return true;
		}
		GClass1360 gclass1360_ = GClass1328.gclass1360_0;
		if (gclass1360_ != null)
		{
			gclass1360_.method_39(GStruct88.Red, 1000);
		}
		return false;
	}

	// Token: 0x060034EB RID: 13547 RVA: 0x0015CBB0 File Offset: 0x0015ADB0
	private static bool smethod_2()
	{
		GClass567 gclass567_ = GClass567.gclass567_0;
		GClass1095 gclass = gclass567_.gclass1095_0;
		if (GClass967.list_0 == null || GClass967.gclass1095_0 != gclass || GClass967.int_0 != gclass.list_3.Count)
		{
			GClass967.smethod_3(gclass567_, gclass);
		}
		int int_ = GClass1519.int_4;
		foreach (int[] array in GClass967.list_0)
		{
			if (int_ >= array[0] && int_ <= array[1])
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060034EC RID: 13548 RVA: 0x0015CC50 File Offset: 0x0015AE50
	private static void smethod_3(GClass567 gclass567_0, GClass1095 gclass1095_1)
	{
		GClass967.list_0 = new List<int[]>();
		GClass967.gclass1095_0 = gclass1095_1;
		GClass967.int_0 = gclass1095_1.list_3.Count;
		if (gclass1095_1.list_3.Count == 0)
		{
			return;
		}
		GClass967.list_0.Add(new int[]
		{
			int.MinValue,
			gclass1095_1.list_3[0].int_0 - gclass1095_1.int_1 - 1
		});
		GClass635 gclass635_ = gclass567_0.gclass635_0;
		List<GClass634> list = (gclass635_ != null) ? gclass635_.list_0 : null;
		if (list == null)
		{
			return;
		}
		using (List<GClass634>.Enumerator enumerator = list.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GClass634 breakPeriod = enumerator.Current;
				GClass1056 gclass = gclass1095_1.list_3.Find((GClass1056 gclass1056_0) => gclass1056_0.int_0 >= breakPeriod.int_0);
				if (gclass != null)
				{
					GClass967.list_0.Add(new int[]
					{
						breakPeriod.int_2,
						gclass.int_0 - gclass1095_1.int_1 - 1
					});
				}
			}
		}
	}

	// Token: 0x0400273C RID: 10044
	private static GClass967.Enum8 enum8_0;

	// Token: 0x0400273D RID: 10045
	private static List<int[]> list_0;

	// Token: 0x0400273E RID: 10046
	private static GClass1095 gclass1095_0;

	// Token: 0x0400273F RID: 10047
	private static int int_0;

	// Token: 0x02000701 RID: 1793
	[Attribute2]
	private enum Enum8
	{
		// Token: 0x04002741 RID: 10049
		None,
		// Token: 0x04002742 RID: 10050
		Left,
		// Token: 0x04002743 RID: 10051
		Right
	}
}
