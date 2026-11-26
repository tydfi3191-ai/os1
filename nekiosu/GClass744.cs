using System;
using System.Collections.Generic;

// Token: 0x02000551 RID: 1361
public class GClass744 : IComparable<GClass744>
{
	// Token: 0x060029CB RID: 10699 RVA: 0x000F7B8C File Offset: 0x000F5D8C
	internal GClass744(int int_4, GClass934 gclass934_1, GEnum149 genum149_1) : this(int_4, gclass934_1.string_1, genum149_1)
	{
		this.bool_1 = true;
		this.SetScore(gclass934_1, null);
	}

	// Token: 0x060029CC RID: 10700 RVA: 0x000F7BC0 File Offset: 0x000F5DC0
	internal GClass744(int int_4, string string_1, GEnum149 genum149_1)
	{
		this.int_2 = int_4;
		this.genum149_0 = genum149_1;
		this.string_0 = (string_1 ?? "-");
		this.int_1 = GClass744.int_0++;
		float num = 0.92f;
		this.gclass1360_0 = new GClass1360(GClass1422.smethod_1("menu-button-background", (GEnum199)7, null), (GEnum196)6, GEnum275.Custom, (GEnum263)0, GStruct84.Zero, num, true, new GStruct88(0, 0, 0, 150), null)
		{
			float_3 = 0f,
			float_2 = 0.62f
		};
		this.gclass1367_0 = new GClass1367(string_1, 14f, new GStruct84(0f, -2f), GStruct84.Zero, (float)0.9200030166894066, true, new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 0), true);
		this.gclass1368_0 = new GClass1368(string.Empty, "scoreentry", 2.5f, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(2f, 18f), (float)0.9200030166894066, true, new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 0), true, (GEnum199)7)
		{
			bool_24 = true
		};
		this.gclass1368_1 = new GClass1368(string.Empty, "scoreentry", 2.5f, (GEnum196)6, GEnum275.TopRight, (GEnum263)0, new GStruct84(82f, 18f), (float)0.9200030166894066, true, new GStruct88(153, 251, byte.MaxValue, 0), true, (GEnum199)7)
		{
			bool_24 = true
		};
		this.gclass1368_2 = new GClass1368((int_4 > 0) ? int_4.ToString() : string.Empty, "scoreentry", 3f, (GEnum196)6, GEnum275.TopRight, (GEnum263)0, new GStruct84(82f, -2f), num + 2E-06f, true, new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 80), true, (GEnum199)7)
		{
			float_2 = 2.2f,
			float_3 = 0f
		};
		this.list_0 = new List<GClass1360>
		{
			this.gclass1360_0,
			this.gclass1367_0,
			this.gclass1368_0,
			this.gclass1368_1,
			this.gclass1368_2
		};
		this.UpdateLayout();
	}

	// Token: 0x060029CD RID: 10701 RVA: 0x0002023C File Offset: 0x0001E43C
	internal bool method_0()
	{
		return this.nullable_0.GetValueOrDefault();
	}

	// Token: 0x060029CE RID: 10702 RVA: 0x00020249 File Offset: 0x0001E449
	internal void method_1(bool bool_5)
	{
		this.nullable_0 = new bool?(bool_5);
		this.UpdateLayout();
	}

	// Token: 0x060029CF RID: 10703 RVA: 0x000F7E14 File Offset: 0x000F6014
	protected virtual void UpdateLayout()
	{
		this.gclass1367_0.genum275_0 = (this.gclass1368_0.genum275_0 = (this.method_0() ? GEnum275.TopRight : GEnum275.TopLeft));
		this.gclass1368_2.genum275_0 = (this.gclass1368_1.genum275_0 = ((!this.method_0()) ? GEnum275.TopRight : GEnum275.TopLeft));
		this.gclass1360_0.gstruct84_5 = (this.method_0() ? new GStruct84(230f, 20f) : new GStruct84(470f, 20f));
		this.list_0.ForEach(delegate(GClass1360 gclass1360_1)
		{
			gclass1360_1.genum196_0 = (this.method_0() ? ((GEnum196)8) : ((GEnum196)6));
			gclass1360_1.UpdateOriginOffset();
		});
	}

	// Token: 0x060029D0 RID: 10704 RVA: 0x000F7EB8 File Offset: 0x000F60B8
	public int CompareTo(GClass744 other)
	{
		if (other == this)
		{
			return 0;
		}
		if (this.method_2() != other.method_2())
		{
			if (!this.method_2())
			{
				return 1;
			}
			return -1;
		}
		else
		{
			int num = other.int_3.CompareTo(this.int_3);
			if (num != 0)
			{
				return num;
			}
			num = this.string_0.CompareTo(other.string_0);
			if (num != 0)
			{
				return num;
			}
			if (this.int_1 <= other.int_1)
			{
				return -1;
			}
			return 1;
		}
	}

	// Token: 0x060029D1 RID: 10705 RVA: 0x0002025D File Offset: 0x0001E45D
	internal bool method_2()
	{
		return this.bool_3;
	}

	// Token: 0x060029D2 RID: 10706 RVA: 0x000F7F28 File Offset: 0x000F6128
	internal void method_3(bool bool_5)
	{
		if (bool_5 != this.bool_3)
		{
			this.bool_3 = bool_5;
			this.gclass1367_0.method_38(this.bool_3 ? GStruct88.White : new GStruct88(236, 39, 81), 150, false, (GEnum264)0);
		}
	}

	// Token: 0x060029D3 RID: 10707 RVA: 0x000F7F78 File Offset: 0x000F6178
	internal void method_4(GStruct84 gstruct84_1, bool bool_5, bool bool_6)
	{
		int num = (!bool_6) ? 600 : 0;
		GStruct84 gstruct84_2 = gstruct84_1 - (this.list_0[0].gstruct84_1 - this.gstruct84_0);
		foreach (GClass1360 gclass in this.list_0)
		{
			if (this.bool_0 != bool_5)
			{
				if (bool_5)
				{
					gclass.method_23(this.float_0, num, (GEnum264)0);
				}
				else
				{
					gclass.method_15(num, (GEnum264)0, 0);
				}
			}
			if (bool_6)
			{
				gclass.list_0.RemoveAll(new Predicate<GClass1413>(GClass744.GClass745.instance.method_0));
				gclass.gstruct84_1 += gstruct84_2;
			}
			else
			{
				gclass.method_18(gclass.gstruct84_1 + gstruct84_2, num, (GEnum264)1);
			}
		}
		if (bool_5 && !this.bool_2)
		{
			bool flag = false;
			while (this.gclass1367_0.GetTextSize().X > 90f)
			{
				this.gclass1367_0.SetText(this.gclass1367_0.GetText().Remove(this.gclass1367_0.GetText().Length - 1));
				flag = true;
			}
			if (flag)
			{
				GClass1367 gclass2 = this.gclass1367_0;
				gclass2.SetText(gclass2.GetText() + "...");
			}
			this.bool_2 = true;
		}
		this.bool_0 = bool_5;
	}

	// Token: 0x060029D4 RID: 10708 RVA: 0x000F80E8 File Offset: 0x000F62E8
	internal virtual void SetScore(GClass934 gclass934_1, int? nullable_1)
	{
		this.gclass934_0 = gclass934_1;
		this.int_3 = (nullable_1 ?? gclass934_1.GetScore());
		int num = this.bool_1 ? gclass934_1.int_0 : ((int)gclass934_1.ushort_6);
		this.gclass1368_0.SetText((this.int_3 > 0) ? this.int_3.ToString("#,#", GClass1187.numberFormatInfo_0) : "-");
		this.gclass1368_1.SetText(num.ToString("#,#", GClass1187.numberFormatInfo_0) + ((num > 0) ? "x" : string.Empty));
		if (this.bool_1)
		{
			return;
		}
		GStruct88 gstruct88_ = this.gclass1360_0.gstruct88_0;
		if (gclass934_1.bool_1)
		{
			if (gclass934_1.double_1 > 0.0)
			{
				gstruct88_ = new GStruct88((byte)(200.0 - gclass934_1.double_1), 20, (byte)gclass934_1.double_1, this.gclass1360_0.gstruct88_0.A);
			}
		}
		else
		{
			gstruct88_ = new GStruct88(80, 80, 80, this.gclass1360_0.gstruct88_0.A);
		}
		this.gclass1360_0.method_38(gstruct88_, 50, false, (GEnum264)0);
	}

	// Token: 0x060029D5 RID: 10709 RVA: 0x00020265 File Offset: 0x0001E465
	internal virtual void SetBigNumber(int int_4)
	{
		if (this.bool_4)
		{
			this.gclass1368_2.SetText((int_4 <= 0) ? string.Empty : int_4.ToString());
		}
	}

	// Token: 0x060029D6 RID: 10710 RVA: 0x000F8224 File Offset: 0x000F6424
	internal void method_5()
	{
		foreach (GClass1360 gclass in this.list_0)
		{
			gclass.method_15(0, (GEnum264)0, 0);
		}
		this.gclass1360_0.method_15(0, (GEnum264)0, 0);
		this.gclass1368_0.method_15(0, (GEnum264)0, 0);
		this.gclass1367_0.method_15(0, (GEnum264)0, 0);
		this.gclass1368_2.method_15(0, (GEnum264)0, 0);
	}

	// Token: 0x04001E63 RID: 7779
	internal readonly GClass1367 gclass1367_0;

	// Token: 0x04001E64 RID: 7780
	private static int int_0;

	// Token: 0x04001E65 RID: 7781
	private int int_1;

	// Token: 0x04001E66 RID: 7782
	internal string string_0;

	// Token: 0x04001E67 RID: 7783
	internal int int_2;

	// Token: 0x04001E68 RID: 7784
	internal int int_3;

	// Token: 0x04001E69 RID: 7785
	internal GClass1360 gclass1360_0;

	// Token: 0x04001E6A RID: 7786
	internal List<GClass1360> list_0;

	// Token: 0x04001E6B RID: 7787
	protected GClass1368 gclass1368_0;

	// Token: 0x04001E6C RID: 7788
	protected GClass1368 gclass1368_1;

	// Token: 0x04001E6D RID: 7789
	protected GClass1368 gclass1368_2;

	// Token: 0x04001E6E RID: 7790
	internal GEnum149 genum149_0;

	// Token: 0x04001E6F RID: 7791
	internal GEnum148 genum148_0;

	// Token: 0x04001E70 RID: 7792
	internal bool bool_0;

	// Token: 0x04001E71 RID: 7793
	private bool? nullable_0;

	// Token: 0x04001E72 RID: 7794
	internal GClass934 gclass934_0;

	// Token: 0x04001E73 RID: 7795
	internal bool bool_1;

	// Token: 0x04001E74 RID: 7796
	private bool bool_2;

	// Token: 0x04001E75 RID: 7797
	private bool bool_3 = true;

	// Token: 0x04001E76 RID: 7798
	internal bool bool_4 = true;

	// Token: 0x04001E77 RID: 7799
	internal GClass715 gclass715_0;

	// Token: 0x04001E78 RID: 7800
	protected GStruct84 gstruct84_0;

	// Token: 0x04001E79 RID: 7801
	internal float float_0 = 1f;

	// Token: 0x02000552 RID: 1362
	[Serializable]
	public sealed class GClass745
	{
		// Token: 0x060029D8 RID: 10712 RVA: 0x0001DD50 File Offset: 0x0001BF50
		internal bool method_0(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Movement;
		}

		// Token: 0x04001E7A RID: 7802
		public static readonly GClass744.GClass745 instance = new GClass744.GClass745();

		// Token: 0x04001E7B RID: 7803
		public static Predicate<GClass1413> isMovementPredicate;
	}
}
