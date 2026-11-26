using System;
using System.Collections.Generic;

// Token: 0x020006E9 RID: 1769
public static class GClass955
{
	// Token: 0x0600348A RID: 13450 RVA: 0x0015A85C File Offset: 0x00158A5C
	public static void smethod_0(List<GClass1142> list_0)
	{
		foreach (GClass1154 gclass in GClass955.smethod_1(list_0))
		{
			for (int i = 0; i < gclass.list_0.Count; i++)
			{
				GClass1151 gclass2 = gclass.list_0[i];
				gclass2.gclass1154_0 = gclass;
				gclass2.int_0 = i;
				for (int j = 0; j < gclass2.list_0.Count; j++)
				{
					GClass1125 gclass3 = gclass2.list_0[j];
					gclass3.gclass1151_0 = gclass2;
					gclass3.int_0 = j;
					foreach (GClass1146 gclass4 in gclass3.method_0())
					{
						gclass4.gclass1152_0.gclass1154_0 = gclass;
						gclass4.gclass1152_0.gclass1151_0 = gclass2;
						gclass4.gclass1152_0.gclass1125_0 = gclass3;
					}
				}
			}
		}
	}

	// Token: 0x0600348B RID: 13451 RVA: 0x00027056 File Offset: 0x00025256
	private static List<GClass1154> smethod_1(List<GClass1142> list_0)
	{
		return GClass955.smethod_4(GClass955.smethod_3(GClass955.smethod_2(list_0)));
	}

	// Token: 0x0600348C RID: 13452 RVA: 0x0015A984 File Offset: 0x00158B84
	private static List<GClass1125> smethod_2(List<GClass1142> list_0)
	{
		List<GClass1125> list = new List<GClass1125>();
		GClass1125 gclass = null;
		int i = 0;
		while (i < list_0.Count)
		{
			GClass1146 gclass2 = (GClass1146)list_0[i];
			GClass1146 gclass3 = gclass2.method_3(0);
			GEnum171? genum = null;
			if (gclass2.gclass1056_0.HasObjectType(GEnum165.Normal))
			{
				genum = new GEnum171?((gclass2.gclass1056_0.HasClap() || gclass2.gclass1056_0.HasWhistle()) ? ((GEnum171)1) : ((GEnum171)0));
			}
			GEnum171? genum2 = null;
			if (gclass3 != null && gclass3.gclass1056_0.HasObjectType(GEnum165.Normal))
			{
				genum2 = new GEnum171?((gclass3.gclass1056_0.HasClap() || gclass3.gclass1056_0.HasWhistle()) ? ((GEnum171)1) : ((GEnum171)0));
			}
			if (gclass == null || gclass3 == null)
			{
				goto IL_D4;
			}
			GEnum171? genum3 = genum;
			GEnum171? genum4 = genum2;
			if (!(genum3.GetValueOrDefault() == genum4.GetValueOrDefault() & genum3 != null == (genum4 != null)))
			{
				goto IL_D4;
			}
			IL_E1:
			gclass.method_0().Add(gclass2);
			i++;
			continue;
			IL_D4:
			gclass = new GClass1125();
			list.Add(gclass);
			goto IL_E1;
		}
		return list;
	}

	// Token: 0x0600348D RID: 13453 RVA: 0x0015AA90 File Offset: 0x00158C90
	private static List<GClass1151> smethod_3(List<GClass1125> list_0)
	{
		List<GClass1151> list = new List<GClass1151>();
		GClass1151 gclass = null;
		for (int i = 0; i < list_0.Count; i++)
		{
			if (gclass == null || list_0[i].method_5() != list_0[i - 1].method_5())
			{
				gclass = new GClass1151();
				list.Add(gclass);
			}
			gclass.list_0.Add(list_0[i]);
		}
		return list;
	}

	// Token: 0x0600348E RID: 13454 RVA: 0x0015AAF8 File Offset: 0x00158CF8
	private static List<GClass1154> smethod_4(List<GClass1151> list_0)
	{
		List<GClass1154> list = new List<GClass1154>();
		GClass1154 gclass = null;
		for (int i = 0; i < list_0.Count; i++)
		{
			gclass = new GClass1154(gclass);
			bool flag;
			if (!(flag = (i < list_0.Count - 2 && list_0[i].method_1(list_0[i + 2]))))
			{
				gclass.list_0.Add(list_0[i]);
			}
			else
			{
				while (flag)
				{
					gclass.list_0.Add(list_0[i]);
					i++;
					flag = (i < list_0.Count - 2 && list_0[i].method_1(list_0[i + 2]));
				}
				gclass.list_0.Add(list_0[i]);
				gclass.list_0.Add(list_0[i + 1]);
				i++;
			}
			list.Add(gclass);
		}
		for (int j = 0; j < list.Count; j++)
		{
			list[j].method_4();
		}
		return list;
	}
}
