using System;
using System.Collections.Generic;

// Token: 0x020006FF RID: 1791
[Attribute2]
public static class GClass966
{
	// Token: 0x17000285 RID: 645
	// (get) Token: 0x060034DC RID: 13532 RVA: 0x00027310 File Offset: 0x00025510
	public static bool UsesLazerNoteLock
	{
		get
		{
			return GClass567.gclass934_0 != null && GClass567.gclass934_0.bool_6;
		}
	}

	// Token: 0x060034DD RID: 13533 RVA: 0x00027325 File Offset: 0x00025525
	public static GEnum164 smethod_0(GClass1095 gclass1095_0, GClass1056 gclass1056_0)
	{
		if (!GClass966.UsesLazerNoteLock)
		{
			return GClass966.smethod_1(gclass1095_0, gclass1056_0);
		}
		return GClass966.smethod_2(gclass1095_0, gclass1056_0);
	}

	// Token: 0x060034DE RID: 13534 RVA: 0x0015C7E0 File Offset: 0x0015A9E0
	private static GEnum164 smethod_1(GClass1095 gclass1095_0, GClass1056 gclass1056_0)
	{
		if (gclass1056_0.HasObjectType(GEnum165.Normal))
		{
			int num = gclass1095_0.list_4.IndexOf(gclass1056_0);
			if (num > 0)
			{
				GClass1056 gclass = gclass1095_0.list_4[num - 1];
				if (gclass.int_3 > 0 && gclass.IsActive() && !gclass.bool_1)
				{
					return (GEnum164)0;
				}
			}
		}
		using (List<GClass1056>.Enumerator enumerator = gclass1095_0.list_4.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GClass1056 gclass2 = enumerator.Current;
				if (!gclass2.bool_1)
				{
					if (gclass2 == gclass1056_0)
					{
						break;
					}
					if (gclass2.int_1 + 3 < gclass1056_0.int_0)
					{
						return (GEnum164)1;
					}
				}
			}
			goto IL_A0;
		}
		GEnum164 result;
		return result;
		IL_A0:
		int num2 = 400 - (GClass567.bool_11 ? 200 : 0);
		if (Math.Abs(gclass1056_0.int_0 - GClass1519.int_4) < num2)
		{
			return (GEnum164)2;
		}
		return (GEnum164)1;
	}

	// Token: 0x060034DF RID: 13535 RVA: 0x0015C8CC File Offset: 0x0015AACC
	private static GEnum164 smethod_2(GClass1095 gclass1095_0, GClass1056 gclass1056_0)
	{
		GClass1056 gclass = GClass966.smethod_5(gclass1095_0, gclass1056_0);
		if (gclass != null && !GClass966.smethod_8(gclass) && GClass1519.int_4 < gclass.int_0)
		{
			return (GEnum164)1;
		}
		if (Math.Abs(gclass1056_0.int_0 - GClass1519.int_4) <= 400)
		{
			return (GEnum164)2;
		}
		return (GEnum164)1;
	}

	// Token: 0x060034E0 RID: 13536 RVA: 0x0015C918 File Offset: 0x0015AB18
	public static void smethod_3(GClass1095 gclass1095_0, GClass1056 gclass1056_0)
	{
		if (GClass966.UsesLazerNoteLock && GClass966.smethod_7(gclass1056_0))
		{
			foreach (GClass1056 gclass in gclass1095_0.list_4.ToArray())
			{
				if (gclass.int_0 < gclass1056_0.int_0 && GClass966.smethod_7(gclass) && GClass966.smethod_6(gclass1095_0, gclass) && !GClass966.smethod_8(gclass))
				{
					GClass1058 gclass2 = gclass as GClass1058;
					GClass1076 gclass3 = (gclass2 != null) ? gclass2.gclass1076_0 : (gclass as GClass1076);
					if (gclass3 != null)
					{
						gclass3.bool_8 = true;
						gclass1095_0.JudgeHitObject(gclass3);
					}
				}
			}
			return;
		}
	}

	// Token: 0x060034E1 RID: 13537 RVA: 0x0015C9A8 File Offset: 0x0015ABA8
	public static GClass1056 smethod_4(GClass1095 gclass1095_0, GStruct84 gstruct84_0, float float_0)
	{
		if (!GClass966.UsesLazerNoteLock)
		{
			return gclass1095_0.method_48(gstruct84_0.X, gstruct84_0.Y, true, float_0);
		}
		bool flag = !GClass1328.smethod_0();
		foreach (GClass1056 gclass in gclass1095_0.list_4)
		{
			if (GClass966.smethod_7(gclass) && !GClass966.smethod_8(gclass) && (!flag || gclass.bool_7) && gclass.HitTest(gstruct84_0, true, float_0))
			{
				return gclass;
			}
		}
		return null;
	}

	// Token: 0x060034E2 RID: 13538 RVA: 0x0015CA48 File Offset: 0x0015AC48
	private static GClass1056 smethod_5(GClass1095 gclass1095_0, GClass1056 gclass1056_0)
	{
		GClass1056 result = null;
		foreach (GClass1056 gclass in gclass1095_0.list_4)
		{
			if (gclass.int_0 >= gclass1056_0.int_0)
			{
				break;
			}
			if (GClass966.smethod_7(gclass) && GClass966.smethod_6(gclass1095_0, gclass))
			{
				result = gclass;
			}
		}
		return result;
	}

	// Token: 0x060034E3 RID: 13539 RVA: 0x0002733D File Offset: 0x0002553D
	private static bool smethod_6(GClass1095 gclass1095_0, GClass1056 gclass1056_0)
	{
		return GClass1519.int_4 >= gclass1056_0.int_0 - gclass1095_0.int_0;
	}

	// Token: 0x060034E4 RID: 13540 RVA: 0x00027356 File Offset: 0x00025556
	private static bool smethod_7(GClass1056 gclass1056_0)
	{
		return gclass1056_0.HasObjectType(GEnum165.Normal) || gclass1056_0.HasObjectType(GEnum165.Slider);
	}

	// Token: 0x060034E5 RID: 13541 RVA: 0x0015CABC File Offset: 0x0015ACBC
	private static bool smethod_8(GClass1056 gclass1056_0)
	{
		GClass1058 gclass = gclass1056_0 as GClass1058;
		if (gclass == null)
		{
			return gclass1056_0.bool_1;
		}
		return gclass.IsHeadJudged();
	}

	// Token: 0x04002738 RID: 10040
	private const GEnum164 genum164_0 = (GEnum164)0;

	// Token: 0x04002739 RID: 10041
	private const GEnum164 genum164_1 = (GEnum164)1;

	// Token: 0x0400273A RID: 10042
	private const GEnum164 genum164_2 = (GEnum164)2;

	// Token: 0x0400273B RID: 10043
	private const int int_0 = 400;
}
