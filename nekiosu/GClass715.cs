using System;
using System.Collections.Generic;

// Token: 0x020004F7 RID: 1271
[Attribute2]
public class GClass715 : IDisposable
{
	// Token: 0x060026D8 RID: 9944 RVA: 0x000E0A5C File Offset: 0x000DEC5C
	internal GClass715(int int_3, GClass744 gclass744_1, GStruct84 gstruct84_3, bool bool_6)
	{
		GClass1422.smethod_1("scoreboard-explosion-1", (GEnum199)1, null);
		GClass1422.smethod_1("scoreboard-explosion-2", (GEnum199)1, null);
		this.bool_0 = bool_6;
		this.int_0 = int_3;
		this.gstruct84_0 = gstruct84_3;
		if (gclass744_1 != null)
		{
			this.SetCurrentItem(gclass744_1);
		}
	}

	// Token: 0x060026D9 RID: 9945 RVA: 0x000E0AFC File Offset: 0x000DECFC
	internal virtual void SetCurrentItem(GClass744 gclass744_1)
	{
		this.gclass744_0 = gclass744_1;
		if (!this.list_0.Contains(this.gclass744_0))
		{
			this.method_0(this.gclass744_0);
		}
		this.gclass744_0.gclass1360_0.gstruct88_0 = new GStruct88(250, 250, 250, 100);
	}

	// Token: 0x060026DA RID: 9946 RVA: 0x000E0B58 File Offset: 0x000DED58
	internal void method_0(GClass744 gclass744_1)
	{
		this.list_0.Add(gclass744_1);
		if (this.method_1())
		{
			gclass744_1.method_1(this.method_1());
		}
		gclass744_1.gclass715_0 = this;
		if (gclass744_1.bool_4)
		{
			if (gclass744_1.int_2 == 0 && this.bool_2)
			{
				gclass744_1.gclass1360_0.gstruct88_0 = new GStruct88(97, 190, byte.MaxValue, 150);
			}
			else
			{
				gclass744_1.gclass1360_0.gstruct88_0 = new GStruct88(31, 115, 153, 150);
			}
		}
		this.gclass1405_0.method_13<GClass1360>(gclass744_1.list_0);
	}

	// Token: 0x060026DB RID: 9947 RVA: 0x000E0BF8 File Offset: 0x000DEDF8
	internal virtual bool SortAndLayout(bool bool_6)
	{
		this.list_0.Sort();
		bool result = false;
		if (this.gclass744_0 != null)
		{
			int num = this.list_0.IndexOf(this.gclass744_0);
			bool flag;
			float num2 = (float)((!(flag = (this.gclass744_0.method_0() || this.method_1()))) ? 1 : -1);
			GEnum275 genum275_ = flag ? GEnum275.CentreRight : GEnum275.CentreLeft;
			if (num < this.int_1)
			{
				this.gclass744_0.gclass1360_0.method_39(GStruct88.White, 200);
				GClass1360 gclass = new GClass1360(GClass1422.smethod_1("scoreboard-explosion-2", (GEnum199)1, null), genum275_, this.gclass744_0.gclass1360_0.gstruct84_1 + new GStruct84(0f, 15f), 0.99f, false, GStruct88.White);
				gclass.genum196_0 = this.gclass744_0.gclass1360_0.genum196_0;
				gclass.bool_7 = true;
				gclass.method_15(400, (GEnum264)0, 0);
				gclass.list_0.Add(new GClass1413(GEnum201.VectorScale, new GStruct84(num2, 1f), new GStruct84(num2 * 6f, 1.2f), GClass1187.int_2, GClass1187.int_2 + 200, (GEnum264)1));
				this.gclass1405_0.method_11(gclass);
				GClass1360 gclass2 = new GClass1360(GClass1422.smethod_1("scoreboard-explosion-1", (GEnum199)1, null), genum275_, this.gclass744_0.gclass1360_0.gstruct84_1 + new GStruct84(0f, 15f), 1f, false, GStruct88.White);
				gclass2.genum196_0 = this.gclass744_0.gclass1360_0.genum196_0;
				gclass2.method_15(700, (GEnum264)0, 0);
				gclass2.bool_7 = true;
				gclass2.list_0.Add(new GClass1413(GEnum201.VectorScale, new GStruct84(num2, 1f), new GStruct84(num2, 1.3f), GClass1187.int_2, GClass1187.int_2 + 700, (GEnum264)1));
				this.gclass1405_0.method_11(gclass2);
				if (flag)
				{
					gclass.method_44(true);
					gclass2.method_44(true);
				}
			}
			result = (num != this.int_1);
			this.int_1 = num;
			this.method_3(bool_6);
		}
		return result;
	}

	// Token: 0x060026DC RID: 9948 RVA: 0x0001E55D File Offset: 0x0001C75D
	internal bool method_1()
	{
		return this.bool_4;
	}

	// Token: 0x060026DD RID: 9949 RVA: 0x0001E565 File Offset: 0x0001C765
	internal void method_2(bool bool_6)
	{
		this.bool_4 = bool_6;
		this.list_0.ForEach(new Action<GClass744>(this.method_6));
	}

	// Token: 0x060026DE RID: 9950 RVA: 0x000E0E2C File Offset: 0x000DF02C
	internal void method_3(bool bool_6)
	{
		int num = this.list_0.IndexOf(this.gclass744_0);
		int num2 = (num > this.int_0 - 1) ? (num - (this.int_0 - 1)) : 0;
		if (this.bool_2 && num2 > 0)
		{
			num2++;
		}
		int num3 = 0;
		int num4 = 0;
		int num5;
		if (GClass1328.smethod_0() && !GClass1328.bool_16 && (GClass567.gclass934_0.gclass615_0 & GEnum148.Autoplay) <= GEnum148.None)
		{
			num5 = this.int_2 - 1;
		}
		else
		{
			num5 = this.list_0.Count - 1;
		}
		int num6 = num5;
		if (!GClass1328.smethod_0() && this.list_0.Count > 0 && this.list_0[this.list_0.Count - 1].gclass934_0 != null && this.list_0[this.list_0.Count - 1].gclass934_0 == GClass1507.smethod_4().gclass934_0)
		{
			num6--;
		}
		int num7 = 1;
		for (int i = 0; i < this.list_0.Count; i++)
		{
			GClass744 gclass = this.list_0[i];
			bool flag;
			int num8 = (flag = (this.list_0[i].method_0() || this.method_1())) ? num4 : num3;
			bool flag2;
			if ((flag2 = ((i >= num2 && num8 < this.int_0) || (this.bool_2 && i == 0))) && this.bool_1 && gclass != this.gclass744_0 && gclass.bool_4)
			{
				gclass.float_0 = 0.8f - (float)i / (float)this.int_2 * 0.3f;
			}
			if (i > 0 && (!this.bool_3 || this.list_0[i - 1].int_3 != gclass.int_3))
			{
				num7++;
			}
			if (this.bool_5)
			{
				gclass.int_2 = num7;
				if (gclass.method_2())
				{
					gclass.SetBigNumber((GClass1486.gclass1494_11 == GEnum218.Friends || GClass1486.gclass1494_11 == GEnum218.Local || gclass.int_2 <= num6) ? (i + 1) : -1);
				}
			}
			gclass.method_4(this.gstruct84_0 + this.gstruct84_1 * (float)num8, flag2, bool_6);
			if (flag2)
			{
				if (flag)
				{
					num4++;
				}
				else
				{
					num3++;
				}
			}
		}
	}

	// Token: 0x060026DF RID: 9951 RVA: 0x0001E585 File Offset: 0x0001C785
	internal void method_4()
	{
		this.gclass1405_0.method_21();
	}

	// Token: 0x060026E0 RID: 9952 RVA: 0x000E108C File Offset: 0x000DF28C
	public void method_5(string string_0)
	{
		if (this.gclass1367_0 != null)
		{
			this.gclass1367_0.method_15(100, (GEnum264)0, 0);
		}
		this.gclass1367_0 = new GClass1367(string_0, 12f, this.gstruct84_0 + (this.method_1() ? this.gstruct84_2 : GStruct84.Zero) - new GStruct84(0f, 5f), 1f, false, GStruct88.White);
		this.gclass1367_0.genum275_0 = GEnum275.BottomLeft;
		this.gclass1367_0.method_53(true);
		this.gclass1367_0.method_15(6000, (GEnum264)0, 0);
		this.gclass1405_0.method_11(this.gclass1367_0);
	}

	// Token: 0x060026E1 RID: 9953 RVA: 0x0001E593 File Offset: 0x0001C793
	public void Dispose()
	{
		if (this.gclass1405_0 != null)
		{
			this.gclass1405_0.Dispose();
		}
	}

	// Token: 0x060026E2 RID: 9954 RVA: 0x0001E5A8 File Offset: 0x0001C7A8
	private void method_6(GClass744 gclass744_1)
	{
		gclass744_1.method_1(this.bool_4);
	}

	// Token: 0x04001BD7 RID: 7127
	internal readonly int int_0;

	// Token: 0x04001BD8 RID: 7128
	internal readonly List<GClass744> list_0 = new List<GClass744>();

	// Token: 0x04001BD9 RID: 7129
	internal GStruct84 gstruct84_0;

	// Token: 0x04001BDA RID: 7130
	internal bool bool_0;

	// Token: 0x04001BDB RID: 7131
	internal bool bool_1;

	// Token: 0x04001BDC RID: 7132
	private int int_1;

	// Token: 0x04001BDD RID: 7133
	internal GStruct84 gstruct84_1 = new GStruct84(0f, 36f);

	// Token: 0x04001BDE RID: 7134
	internal GClass1405 gclass1405_0 = new GClass1405(true);

	// Token: 0x04001BDF RID: 7135
	private GClass1367 gclass1367_0;

	// Token: 0x04001BE0 RID: 7136
	internal GClass744 gclass744_0;

	// Token: 0x04001BE1 RID: 7137
	internal int int_2;

	// Token: 0x04001BE2 RID: 7138
	internal GStruct84 gstruct84_2 = new GStruct84((float)(GClass1187.gclass1433_0.method_0() - 115), 0f);

	// Token: 0x04001BE3 RID: 7139
	public bool bool_2;

	// Token: 0x04001BE4 RID: 7140
	public bool bool_3;

	// Token: 0x04001BE5 RID: 7141
	private bool bool_4;

	// Token: 0x04001BE6 RID: 7142
	internal bool bool_5 = true;
}
