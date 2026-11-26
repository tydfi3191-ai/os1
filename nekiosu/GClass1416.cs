using System;

// Token: 0x02000AB9 RID: 2745
public sealed class GClass1416 : GClass1415
{
	// Token: 0x06004C3B RID: 19515 RVA: 0x001EAB84 File Offset: 0x001E8D84
	public GClass1416(int int_4, GStruct84 gstruct84_1, int int_5 = 20, GEnum270 genum270_1 = (GEnum270)0) : base(int_4, gstruct84_1, 0f, true, 0.98f)
	{
		GClass1416.GClass1397 searchTextBoxClosure = new GClass1416.GClass1397
		{
			genum270_0 = genum270_1
		};
		searchTextBoxClosure.gclass1416_0 = this;
		base.method_23(true);
		this.gclass1367_0.method_53(false);
		this.gclass1367_0.bool_1 = false;
		this.int_0 = int_5;
		this.float_3 = (float)int_4;
		this.gstruct84_0 = gstruct84_1;
		this.genum270_0 = searchTextBoxClosure.genum270_0;
		base.method_21(false);
		base.method_25(GClass1311.smethod_0(GEnum116.SongSelection_TypeToBegin));
		this.gclass1369_0 = new GClass1369(GEnum265.search, (float)(int_4 + 2), new GStruct84(gstruct84_1.X, gstruct84_1.Y + (float)int_4 * 0.1f));
		this.gclass1369_0.float_0 = this.gclass1367_0.float_0;
		this.list_0.Add(this.gclass1369_0);
		if (searchTextBoxClosure.genum270_0 != (GEnum270)2)
		{
			GClass1367 gclass1367_ = this.gclass1367_0;
			gclass1367_.gstruct84_1.X = gclass1367_.gstruct84_1.X + (float)int_4;
		}
		this.list_0.ForEach(delegate(GClass1360 gclass1360_0)
		{
			switch (searchTextBoxClosure.genum270_0)
			{
			case (GEnum270)0:
				gclass1360_0.genum196_0 = (GEnum196)6;
				gclass1360_0.genum275_0 = GEnum275.TopLeft;
				return;
			case (GEnum270)1:
				break;
			case (GEnum270)2:
				gclass1360_0.genum196_0 = (GEnum196)7;
				gclass1360_0.genum275_0 = GEnum275.TopCentre;
				return;
			case (GEnum270)3:
				gclass1360_0.genum196_0 = (GEnum196)8;
				gclass1360_0.genum275_0 = GEnum275.TopRight;
				break;
			default:
				return;
			}
		});
		base.method_3(new GClass1414.GDelegate118(searchTextBoxClosure.method_0));
	}

	// Token: 0x06004C3C RID: 19516 RVA: 0x000354D0 File Offset: 0x000336D0
	public bool method_27()
	{
		return this.bool_1;
	}

	// Token: 0x06004C3D RID: 19517 RVA: 0x001EACD0 File Offset: 0x001E8ED0
	private void method_28()
	{
		if (this.genum270_0 == (GEnum270)2)
		{
			float x = this.gclass1367_0.GetTextSize().X;
			this.gclass1367_0.gstruct84_1.X = this.gstruct84_0.X + this.float_3 / 2f;
			this.gclass1369_0.gstruct84_1.X = this.gstruct84_0.X - x / 2f;
		}
	}

	// Token: 0x06004C3E RID: 19518 RVA: 0x000354D8 File Offset: 0x000336D8
	internal void method_29()
	{
		this.list_0.ForEach(new Action<GClass1360>(GClass1416.GClass1396.instance.method_0));
	}

	// Token: 0x040038BB RID: 14523
	private GClass1369 gclass1369_0;

	// Token: 0x040038BC RID: 14524
	private float float_3;

	// Token: 0x040038BD RID: 14525
	private GStruct84 gstruct84_0;

	// Token: 0x040038BE RID: 14526
	private GEnum270 genum270_0;

	// Token: 0x02000ABA RID: 2746
	[Serializable]
	public sealed class GClass1396
	{
		// Token: 0x06004C3F RID: 19519 RVA: 0x000354F5 File Offset: 0x000336F5
		internal void method_0(GClass1360 gclass1360_0)
		{
			gclass1360_0.method_39(GClass651.gstruct88_1, 500);
			gclass1360_0.float_1 = GClass1545.smethod_6(-0.5f, 0.5f);
			gclass1360_0.method_25(0f, 500, (GEnum264)0);
		}

		// Token: 0x040038BF RID: 14527
		public static readonly GClass1416.GClass1396 instance = new GClass1416.GClass1396();

		// Token: 0x040038C0 RID: 14528
		public static Action<GClass1360> action;
	}

	// Token: 0x02000ABB RID: 2747
	public sealed class GClass1397
	{
		// Token: 0x06004C42 RID: 19522 RVA: 0x00035539 File Offset: 0x00033739
		internal void method_0(GClass1414 gclass1414_0, bool bool_0)
		{
			this.gclass1416_0.method_28();
		}

		// Token: 0x040038C1 RID: 14529
		public GEnum270 genum270_0;

		// Token: 0x040038C2 RID: 14530
		public GClass1416 gclass1416_0;
	}
}
