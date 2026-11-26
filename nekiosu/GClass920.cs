using System;
using System.Collections.Generic;

// Token: 0x0200064B RID: 1611
public sealed class GClass920
{
	// Token: 0x0600314D RID: 12621 RVA: 0x000252B2 File Offset: 0x000234B2
	internal GClass920()
	{
		this.method_2();
	}

	// Token: 0x0600314E RID: 12622 RVA: 0x000252E1 File Offset: 0x000234E1
	internal GEnum132 method_0()
	{
		return ((GClass760)this.list_0.Find(new Predicate<GClass759>(GClass920.GClass921.instance.method_0))).genum132_0;
	}

	// Token: 0x0600314F RID: 12623 RVA: 0x00025308 File Offset: 0x00023508
	internal void method_1(bool bool_0)
	{
		((GClass764)this.list_0.Find((GClass759 gclass759_0) => gclass759_0._0005_2005_2000_200A_2003_2005_2004_2004_2005_2003_2000() == GEnum131.Compose)).bool_0 = bool_0;
	}

	// Token: 0x06003150 RID: 12624 RVA: 0x001408BC File Offset: 0x0013EABC
	private void method_2()
	{
		this.list_0.Clear();
		this.list_0.Add(GClass788.smethod_0());
		this.list_0.Add(GClass788.smethod_3());
		this.list_0.Add(GClass788.smethod_1());
		this.list_0.Add(GClass788.smethod_2());
		this.list_0.Add(GClass788.smethod_4());
		this.list_0.AddRange(this.gclass924_0.list_0);
	}

	// Token: 0x06003151 RID: 12625 RVA: 0x0014093C File Offset: 0x0013EB3C
	internal void method_3(GClass1095 gclass1095_0)
	{
		if (this.list_0.Count == 0)
		{
			this.method_2();
		}
		this.dictionary_0.Clear();
		gclass1095_0.method_28();
		List<GClass789> list = this.dictionary_0[GEnum131.All] = new List<GClass789>();
		foreach (GClass759 gclass in this.list_0)
		{
			List<GClass789> list_ = gclass._000F_2003_2007_2008_2001_2009_2000_2007_2008_200A_2001_2002_2009_200A_2007_2007_2003_2005(gclass1095_0);
			this.method_4(gclass._0005_2005_2000_200A_2003_2005_2004_2004_2005_2003_2000(), list_);
		}
		if (list.Count == 0)
		{
			list.Add(new GClass789(-1, (GEnum137)0, GClass1311.smethod_0(GEnum116.AIModWindow_NoProblemsFound), 0, null));
		}
	}

	// Token: 0x06003152 RID: 12626 RVA: 0x001409FC File Offset: 0x0013EBFC
	internal void method_4(GEnum131 genum131_0, List<GClass789> list_1)
	{
		if (list_1 != null)
		{
			if (!this.dictionary_0.ContainsKey(genum131_0))
			{
				this.dictionary_0[genum131_0] = new List<GClass789>();
			}
			this.dictionary_0[genum131_0].AddRange(list_1);
			if (genum131_0 != GEnum131.All)
			{
				this.method_4(GEnum131.All, list_1);
			}
		}
	}

	// Token: 0x06003153 RID: 12627 RVA: 0x00140A48 File Offset: 0x0013EC48
	internal List<GClass789> method_5(GEnum131 genum131_0, GEnum137 genum137_0)
	{
		GClass920.GClass922 gclass = new GClass920.GClass922();
		gclass.genum137_0 = genum137_0;
		List<GClass789> result;
		try
		{
			result = this.dictionary_0[genum131_0].FindAll(new Predicate<GClass789>(gclass.method_0));
		}
		catch
		{
			result = null;
		}
		return result;
	}

	// Token: 0x06003154 RID: 12628 RVA: 0x00140A98 File Offset: 0x0013EC98
	internal static bool smethod_0(int int_1, bool bool_0, double double_0)
	{
		int num = GClass572.gclass572_0.gclass813_0.method_28((double)int_1, 8, (double)int_1);
		int num2 = GClass572.gclass572_0.gclass813_0.method_28((double)int_1, 6, (double)int_1);
		return !((!bool_0) ? (Math.Abs(num - int_1) < 1 || Math.Abs(num2 - int_1) < 1) : ((double)Math.Abs(num - int_1) <= double_0 || (double)Math.Abs(num2 - int_1) <= double_0));
	}

	// Token: 0x06003155 RID: 12629 RVA: 0x00140B10 File Offset: 0x0013ED10
	internal static bool smethod_1(int int_1, out int int_2, bool bool_0)
	{
		int[] array = GClass920.int_0;
		for (int i = 0; i < array.Length; i++)
		{
			int int_3 = int_2 = array[i];
			if ((double)Math.Abs(GClass572.gclass572_0.gclass813_0.method_28((double)int_1, int_3, (double)int_1) - int_1) < (bool_0 ? 1.01 : 1.0))
			{
				return true;
			}
		}
		int_2 = -1;
		return false;
	}

	// Token: 0x04002459 RID: 9305
	internal Dictionary<GEnum131, List<GClass789>> dictionary_0 = new Dictionary<GEnum131, List<GClass789>>();

	// Token: 0x0400245A RID: 9306
	internal List<GClass759> list_0 = new List<GClass759>();

	// Token: 0x0400245B RID: 9307
	private GClass924 gclass924_0 = new GClass924();

	// Token: 0x0400245C RID: 9308
	public static int[] int_0 = new int[]
	{
		5,
		7,
		9,
		12,
		16
	};

	// Token: 0x0200064C RID: 1612
	[Serializable]
	public sealed class GClass921
	{
		// Token: 0x06003157 RID: 12631 RVA: 0x00025357 File Offset: 0x00023557
		internal bool method_0(GClass759 gclass759_0)
		{
			return gclass759_0._0005_2005_2000_200A_2003_2005_2004_2004_2005_2003_2000() == GEnum131.Meta;
		}

		// Token: 0x0400245D RID: 9309
		public static readonly GClass920.GClass921 instance = new GClass920.GClass921();

		// Token: 0x0400245E RID: 9310
		public static Predicate<GClass759> predicate;

		// Token: 0x0400245F RID: 9311
		public static Predicate<GClass759> predicate2;
	}

	// Token: 0x0200064D RID: 1613
	public sealed class GClass922
	{
		// Token: 0x0600315A RID: 12634 RVA: 0x0002536E File Offset: 0x0002356E
		internal bool method_0(GClass789 gclass789_0)
		{
			return gclass789_0.genum137_0 == this.genum137_0;
		}

		// Token: 0x04002460 RID: 9312
		public GEnum137 genum137_0;
	}
}
