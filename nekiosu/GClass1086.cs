using System;
using System.Collections.Generic;

// Token: 0x02000784 RID: 1924
public sealed class GClass1086 : GClass1083
{
	// Token: 0x06003884 RID: 14468 RVA: 0x00177B80 File Offset: 0x00175D80
	public GClass1086(GClass1095 gclass1095_1) : base(gclass1095_1)
	{
		if (this.gclass1095_0.gclass1405_0 != null)
		{
			int num = (!GClass1328.smethod_0() || (GClass1328.gclass934_0 != null && (GClass1328.gclass934_0.gclass615_0 & GEnum148.Autoplay) > GEnum148.None)) ? 1 : 0;
			GClass1004.smethod_0((byte)num > 0);
		}
		this.int_2 = (int)Math.Round((double)(this.gclass1095_0.gclass1051_0.float_2 + this.gclass1095_0.gclass1051_0.float_1)) * 20 + (int)((double)this.gclass1095_0.gclass1051_0.float_3 * 41.2) + (int)Math.Round((double)this.gclass1095_0.gclass1051_0.float_0);
		this.ResetState();
	}

	// Token: 0x06003885 RID: 14469 RVA: 0x00177C90 File Offset: 0x00175E90
	internal override void ResetState()
	{
		this.gclass1543_0.method_0(this.int_2);
		this.gclass1543_1.method_0(this.int_2);
		this.gclass1543_2.method_0(10086);
		this.double_0 = 2147483647.0;
		this.genum159_0 = (GEnum159)2048;
		this.list_0 = new List<int>(7);
		this.int_0 = 0;
		this.method_2(GStruct84.Zero, 0);
		this.bool_0 = new bool[GClass1005.smethod_3(this.gclass1095_0.gclass1051_0, this.gclass1095_0.gclass615_0)];
	}

	// Token: 0x06003886 RID: 14470 RVA: 0x00177D34 File Offset: 0x00175F34
	internal int method_0(float float_0, float float_1, float float_2, float float_3, float float_4)
	{
		double num = this.gclass1543_0.method_2();
		if (num >= (double)float_4)
		{
			return 6;
		}
		if (num >= (double)float_3)
		{
			return 5;
		}
		if (num >= (double)float_2)
		{
			return 4;
		}
		if (num >= (double)float_1)
		{
			return 3;
		}
		if (num >= (double)float_0)
		{
			return 2;
		}
		return 1;
	}

	// Token: 0x06003887 RID: 14471 RVA: 0x00177D74 File Offset: 0x00175F74
	private void method_1(int int_3)
	{
		if (this.list_0.Count == 7)
		{
			this.list_0.RemoveAt(0);
		}
		this.list_0.Add(int_3);
		if (this.list_0.Count >= 2)
		{
			this.double_0 = (double)(this.list_0[this.list_0.Count - 1] - this.list_0[0]) / (double)this.list_0.Count;
		}
	}

	// Token: 0x06003888 RID: 14472 RVA: 0x0002946C File Offset: 0x0002766C
	private void method_2(GStruct84 gstruct84_1, int int_3)
	{
		this.int_1 = int_3 - this.int_0;
		this.int_0 = int_3;
		this.gstruct84_0 = gstruct84_1;
	}

	// Token: 0x06003889 RID: 14473 RVA: 0x00177DF0 File Offset: 0x00175FF0
	internal override GClass1067 CreateCircle(GStruct84 gstruct84_1, int int_3, bool bool_1, GEnum223 genum223_0, int int_4, GEnum225 genum225_0, GEnum225 genum225_1, GEnum224 genum224_0, int int_5, string string_0)
	{
		GClass1086.GClass1015 createCircleClosure = new GClass1086.GClass1015();
		createCircleClosure.string_0 = string_0;
		GClass1068 gclass;
		if (this.gclass1095_0.gclass1051_0.method_2() == GEnum149.OsuMania)
		{
			gclass = new GClass1068(this.gclass1095_0, gstruct84_1, int_3, genum223_0, (GEnum159)8192, this.bool_0)
			{
				genum225_0 = genum225_0,
				genum225_1 = genum225_1,
				genum224_0 = genum224_0,
				int_12 = int_5
			};
			gclass.method_8();
			gclass.list_3.ForEach(delegate(GClass1069 gclass1069_0)
			{
				gclass1069_0.method_5(createCircleClosure.string_0);
			});
			this.method_2(gstruct84_1, int_3);
		}
		else
		{
			this.method_1(int_3);
			int num = int_3 - this.int_0;
			double num2 = this.gclass1095_0.gclass1051_0.method_87((double)int_3, false);
			GEnum159 genum;
			if (num <= 80)
			{
				genum = (GEnum159)6;
			}
			else if (num <= 95)
			{
				genum = ((GEnum159)6 | this.genum159_0);
			}
			else if (num <= 105)
			{
				genum = (GEnum159)10;
			}
			else if (num <= 125)
			{
				genum = (GEnum159)2;
			}
			else
			{
				float num3 = (gstruct84_1 - this.gstruct84_0).Length();
				GClass1539 gclass2 = this.gclass1095_0.gclass1051_0.method_89((double)int_3);
				genum = ((num > 135 || num3 >= 20f) ? ((num > 150 || num3 >= 20f) ? ((num3 >= 20f || this.double_0 < num2 / 2.5) ? ((this.double_0 < num2 / 2.5 || (gclass2 != null && gclass2.method_2())) ? ((GEnum159)0) : ((GEnum159)8)) : ((GEnum159)520)) : ((GEnum159)9)) : ((GEnum159)1028));
			}
			gclass = new GClass1068(this.gclass1095_0, gstruct84_1, int_3, genum223_0, genum, this.bool_0)
			{
				genum225_0 = genum225_0,
				genum225_1 = genum225_1,
				genum224_0 = genum224_0,
				int_12 = int_5
			};
			gclass.method_8();
			this.bool_0 = new bool[this.gclass1095_0.gclass1005_0.list_0.Count];
			foreach (GClass1069 gclass3 in gclass.list_3)
			{
				this.bool_0[gclass3.int_15] = true;
				if ((genum & (GEnum159)2048) > (GEnum159)0 && gclass3.int_15 == this.gclass1095_0.gclass1005_0.list_0.Count - 1)
				{
					this.genum159_0 = (GEnum159)4096;
				}
				else if ((genum & (GEnum159)4096) > (GEnum159)0 && gclass3.int_15 == this.gclass1095_0.gclass1005_0.method_42())
				{
					this.genum159_0 = (GEnum159)2048;
				}
				gclass3.method_5(createCircleClosure.string_0);
			}
			this.method_2(gstruct84_1, int_3);
		}
		return gclass;
	}

	// Token: 0x0600388A RID: 14474 RVA: 0x001780D0 File Offset: 0x001762D0
	internal override GClass1057 CreateSlider(GStruct84 gstruct84_1, int int_3, bool bool_1, GEnum223 genum223_0, GEnum167 genum167_0, int int_4, double double_1, List<GStruct84> list_1, List<GEnum223> list_2, int int_5, GEnum225 genum225_0, GEnum225 genum225_1, List<GEnum225> list_3, List<GEnum225> list_4, GEnum224 genum224_0, int int_6, string string_0)
	{
		GClass1086.GClass1017 gclass = new GClass1086.GClass1017();
		gclass.string_0 = string_0;
		if (this.gclass1095_0.gclass1051_0.method_2() == GEnum149.OsuMania)
		{
			gclass.gclass1060_0 = new GClass1060(this.gclass1095_0, gstruct84_1, int_3, genum223_0, int_4, double_1, list_1, list_2, (GEnum159)8192, this.bool_0)
			{
				genum225_0 = genum225_0,
				genum225_1 = genum225_1,
				genum224_0 = genum224_0,
				int_12 = int_6
			};
			gclass.gclass1060_0.method_45();
			gclass.gclass1060_0.list_13.ForEach(new Action<GClass1069>(gclass.method_0));
			this.method_2(gstruct84_1, gclass.gclass1060_0.int_1);
		}
		else
		{
			GClass1539 gclass2 = this.gclass1095_0.gclass1051_0.method_89((double)int_3);
			GEnum159 genum159_ = (GEnum159)0;
			if (gclass2 != null && !gclass2.method_2())
			{
				genum159_ = (GEnum159)8;
			}
			gclass.gclass1060_0 = new GClass1060(this.gclass1095_0, gstruct84_1, int_3, genum223_0, int_4, double_1, list_1, list_2, genum159_, this.bool_0)
			{
				genum225_0 = genum225_0,
				genum225_1 = genum225_1,
				list_11 = list_3,
				list_12 = list_4,
				genum224_0 = genum224_0,
				int_12 = int_6
			};
			gclass.gclass1060_0.method_45();
			this.bool_0 = new bool[this.gclass1095_0.gclass1005_0.list_0.Count];
			if (gclass.gclass1060_0.list_13.Count > 1)
			{
				using (List<GClass1069>.Enumerator enumerator = gclass.gclass1060_0.list_13.FindAll(new Predicate<GClass1069>(gclass.method_1)).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						GClass1069 gclass3 = enumerator.Current;
						this.bool_0[gclass3.int_15] = true;
					}
					goto IL_1D3;
				}
			}
			this.bool_0[gclass.gclass1060_0.list_13[0].int_15] = true;
			IL_1D3:
			gclass.gclass1060_0.list_13.ForEach(new Action<GClass1069>(gclass.method_2));
			int num = (gclass.gclass1060_0.int_1 - int_3) / int_4;
			while (int_4-- >= 0)
			{
				this.method_2(gstruct84_1, int_3);
				this.method_1(int_3);
				int_3 += num;
			}
		}
		return gclass.gclass1060_0;
	}

	// Token: 0x0600388B RID: 14475 RVA: 0x00178314 File Offset: 0x00176514
	internal override GClass1062 CreateSpinner(int int_3, int int_4, GEnum223 genum223_0, GEnum225 genum225_0, GEnum225 genum225_1, GEnum224 genum224_0, int int_5, string string_0)
	{
		GClass1086.GClass1016 gclass = new GClass1086.GClass1016();
		gclass.string_0 = string_0;
		GClass1065 gclass2 = new GClass1065(this.gclass1095_0, int_3, int_4, genum223_0, (GEnum159)2, this.bool_0);
		gclass2.genum225_0 = genum225_0;
		gclass2.genum225_1 = genum225_1;
		gclass2.genum224_0 = genum224_0;
		gclass2.int_12 = int_5;
		gclass2.method_8();
		gclass2.list_3.ForEach(new Action<GClass1069>(gclass.method_0));
		this.method_2(new GStruct84(256f, 192f), int_4);
		this.method_1(int_4);
		return gclass2;
	}

	// Token: 0x0600388C RID: 14476 RVA: 0x001783A0 File Offset: 0x001765A0
	internal override GClass1067 CreateHold(GStruct84 gstruct84_1, int int_3, int int_4, bool bool_1, GEnum223 genum223_0, int int_5, GEnum225 genum225_0, GEnum225 genum225_1, GEnum224 genum224_0, int int_6, string string_0)
	{
		GClass1071 gclass = new GClass1071(this.gclass1095_0, this.gclass1095_0.gclass1005_0.method_48(gstruct84_1, false), int_3, int_4, genum223_0);
		gclass.genum225_0 = genum225_0;
		gclass.genum225_1 = genum225_1;
		gclass.genum224_0 = genum224_0;
		gclass.int_12 = int_6;
		gclass.method_5(string_0);
		this.method_2(gstruct84_1, int_4);
		this.method_1(int_4);
		return gclass;
	}

	// Token: 0x040029BD RID: 10685
	internal GClass1543 gclass1543_0 = new GClass1543(1337);

	// Token: 0x040029BE RID: 10686
	internal GClass1543 gclass1543_1 = new GClass1543(1337);

	// Token: 0x040029BF RID: 10687
	internal GClass1543 gclass1543_2 = new GClass1543(10086);

	// Token: 0x040029C0 RID: 10688
	private GStruct84 gstruct84_0;

	// Token: 0x040029C1 RID: 10689
	private int int_0;

	// Token: 0x040029C2 RID: 10690
	private int int_1;

	// Token: 0x040029C3 RID: 10691
	private bool[] bool_0;

	// Token: 0x040029C4 RID: 10692
	private List<int> list_0;

	// Token: 0x040029C5 RID: 10693
	private double double_0 = 2147483647.0;

	// Token: 0x040029C6 RID: 10694
	private GEnum159 genum159_0 = (GEnum159)2048;

	// Token: 0x040029C7 RID: 10695
	private readonly int int_2;

	// Token: 0x02000785 RID: 1925
	public sealed class GClass1015
	{
		// Token: 0x040029C8 RID: 10696
		public string string_0;
	}

	// Token: 0x02000786 RID: 1926
	public sealed class GClass1016
	{
		// Token: 0x0600388E RID: 14478 RVA: 0x0002948A File Offset: 0x0002768A
		internal void method_0(GClass1069 gclass1069_0)
		{
			gclass1069_0.method_5(this.string_0);
		}

		// Token: 0x040029C9 RID: 10697
		public string string_0;
	}

	// Token: 0x02000787 RID: 1927
	public sealed class GClass1017
	{
		// Token: 0x06003890 RID: 14480 RVA: 0x00029498 File Offset: 0x00027698
		internal void method_0(GClass1069 gclass1069_0)
		{
			gclass1069_0.method_5(this.string_0);
		}

		// Token: 0x06003891 RID: 14481 RVA: 0x000294A6 File Offset: 0x000276A6
		internal bool method_1(GClass1069 gclass1069_0)
		{
			return gclass1069_0.int_1 == this.gclass1060_0.int_1;
		}

		// Token: 0x06003892 RID: 14482 RVA: 0x00029498 File Offset: 0x00027698
		internal void method_2(GClass1069 gclass1069_0)
		{
			gclass1069_0.method_5(this.string_0);
		}

		// Token: 0x040029CA RID: 10698
		public string string_0;

		// Token: 0x040029CB RID: 10699
		public GClass1060 gclass1060_0;
	}
}
