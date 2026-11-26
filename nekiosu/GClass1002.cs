using System;

// Token: 0x02000764 RID: 1892
public static class GClass1002
{
	// Token: 0x06003794 RID: 14228 RVA: 0x0017220C File Offset: 0x0017040C
	internal static void smethod_0()
	{
		for (int i = 1; i <= 18; i++)
		{
			int j = 0;
			while (j < 2)
			{
				GClass1003 gclass = GClass1002.gclass1003_0[i, j] = new GClass1003(i, (GEnum155)j);
				string str = GClass1002.smethod_3((GEnum155)j);
				try
				{
					object obj;
					if (GClass1486.dictionary_0.TryGetValue("ManiaLayouts" + i.ToString() + "K" + str, out obj))
					{
						gclass.method_3(obj.ToString());
					}
				}
				catch
				{
				}
				try
				{
					IL_6A:
					object obj2;
					if (GClass1486.dictionary_0.TryGetValue("ManiaLayoutSelected" + i.ToString() + "K" + str, out obj2))
					{
						gclass.method_1(int.Parse(obj2.ToString()));
					}
					goto IL_B2;
				}
				catch
				{
					goto IL_B2;
				}
				goto IL_A6;
				IL_B2:
				j++;
				continue;
				IL_A6:
				goto IL_6A;
			}
		}
	}

	// Token: 0x06003795 RID: 14229 RVA: 0x001722F0 File Offset: 0x001704F0
	internal static void smethod_1()
	{
		for (int i = 1; i <= 18; i++)
		{
			for (int j = 0; j < 2; j++)
			{
				GClass1003 gclass = GClass1002.gclass1003_0[i, j];
				string value;
				if (!string.IsNullOrEmpty(value = gclass.ToString()))
				{
					string str = GClass1002.smethod_3((GEnum155)j);
					GClass1486.dictionary_0["ManiaLayouts" + i.ToString() + "K" + str] = value;
					GClass1486.dictionary_0["ManiaLayoutSelected" + i.ToString() + "K" + str] = gclass.method_0().ToString();
				}
			}
		}
	}

	// Token: 0x06003796 RID: 14230 RVA: 0x00028BB0 File Offset: 0x00026DB0
	internal static GClass1003 smethod_2(int int_0, GEnum155 genum155_0)
	{
		return GClass1002.gclass1003_0[int_0, (int)genum155_0];
	}

	// Token: 0x06003797 RID: 14231 RVA: 0x00028BBE File Offset: 0x00026DBE
	private static string smethod_3(GEnum155 genum155_0)
	{
		if (genum155_0 != GEnum155.Normal)
		{
			return genum155_0.ToString();
		}
		return string.Empty;
	}

	// Token: 0x04002932 RID: 10546
	private static GClass1003[,] gclass1003_0 = new GClass1003[19, 2];
}
