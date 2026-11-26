using System;
using System.Collections.Generic;

// Token: 0x02000A54 RID: 2644
public sealed class GClass1335
{
	// Token: 0x06004915 RID: 18709 RVA: 0x00033646 File Offset: 0x00031846
	internal GClass1335(GEnum192 genum192_1, bool bool_1 = true)
	{
		this.genum192_0 = genum192_1;
		this.bool_0 = bool_1;
	}

	// Token: 0x06004916 RID: 18710 RVA: 0x001DC024 File Offset: 0x001DA224
	internal void method_0(GEnum249 genum249_0, GDelegate134 gdelegate134_0)
	{
		GClass1335.GClass1336 gclass = this.method_3(genum249_0);
		if (gclass != null)
		{
			gclass.list_0.Remove(gdelegate134_0);
			gclass.list_0.Add(gdelegate134_0);
		}
	}

	// Token: 0x06004917 RID: 18711 RVA: 0x00033667 File Offset: 0x00031867
	internal void method_1(GEnum249 genum249_0, GDelegate134 gdelegate134_0)
	{
		GClass1335.GClass1336 gclass = this.method_3(genum249_0);
		if (gclass == null)
		{
			return;
		}
		gclass.list_0.Remove(gdelegate134_0);
	}

	// Token: 0x06004918 RID: 18712 RVA: 0x001DC058 File Offset: 0x001DA258
	internal bool method_2(GEnum249 genum249_0)
	{
		if (!this.bool_0)
		{
			return false;
		}
		GClass1335.GClass1336 gclass = this.method_3(genum249_0);
		if (gclass == null)
		{
			return false;
		}
		for (int i = gclass.list_0.Count - 1; i >= 0; i--)
		{
			if ((bool)gclass.list_0[i].DynamicInvoke(new object[2]))
			{
				if (genum249_0 == (GEnum249)8 && GClass1187.genum113_1 == GEnum113.Play && GClass1328.smethod_0())
				{
					GClass539 gclass539_ = GClass1187.gclass539_0;
					string str = "click taken at input level ";
					int num = (int)this.genum192_0;
					GClass1328.smethod_37(str + num.ToString() + ((gclass539_ != null) ? (", dialog open: \"" + gclass539_.string_0 + "\"") : string.Empty));
				}
				return true;
			}
		}
		return false;
	}

	// Token: 0x06004919 RID: 18713 RVA: 0x001DC10C File Offset: 0x001DA30C
	private GClass1335.GClass1336 method_3(GEnum249 genum249_0)
	{
		GClass1335.GClass1337 gclass = new GClass1335.GClass1337();
		gclass.genum249_0 = genum249_0;
		GClass1335.GClass1336 gclass2 = this.list_0.Find(new Predicate<GClass1335.GClass1336>(gclass.method_0));
		if (gclass2 == null)
		{
			this.list_0.Add(gclass2 = new GClass1335.GClass1336(gclass.genum249_0));
		}
		return gclass2;
	}

	// Token: 0x04003687 RID: 13959
	internal GEnum192 genum192_0;

	// Token: 0x04003688 RID: 13960
	internal bool bool_0;

	// Token: 0x04003689 RID: 13961
	internal List<GClass1335.GClass1336> list_0 = new List<GClass1335.GClass1336>();

	// Token: 0x02000A55 RID: 2645
	public sealed class GClass1336
	{
		// Token: 0x0600491A RID: 18714 RVA: 0x00033681 File Offset: 0x00031881
		public GClass1336(GEnum249 genum249_1)
		{
			this.genum249_0 = genum249_1;
		}

		// Token: 0x0400368A RID: 13962
		internal GEnum249 genum249_0;

		// Token: 0x0400368B RID: 13963
		internal List<GDelegate134> list_0 = new List<GDelegate134>();
	}

	// Token: 0x02000A56 RID: 2646
	public sealed class GClass1337
	{
		// Token: 0x0600491B RID: 18715 RVA: 0x0003369B File Offset: 0x0003189B
		internal bool method_0(GClass1335.GClass1336 gclass1336_0)
		{
			return gclass1336_0.genum249_0 == this.genum249_0;
		}

		// Token: 0x0400368C RID: 13964
		public GEnum249 genum249_0;
	}
}
