using System;
using System.Collections.Generic;

// Token: 0x02000B08 RID: 2824
public sealed class GClass1451
{
	// Token: 0x06004E92 RID: 20114 RVA: 0x00036B96 File Offset: 0x00034D96
	internal GClass1451(string string_1, int int_2, GStruct88 gstruct88_1, GDelegate130 gdelegate130_1 = null)
	{
		this.string_0 = GClass516.smethod_1(string_1);
		this.int_0 = int_2;
		this.gstruct88_0 = gstruct88_1;
		this.gdelegate130_0 = gdelegate130_1;
	}

	// Token: 0x06004E93 RID: 20115 RVA: 0x00036BCB File Offset: 0x00034DCB
	internal int method_0()
	{
		return this.int_1;
	}

	// Token: 0x06004E94 RID: 20116 RVA: 0x00036BD3 File Offset: 0x00034DD3
	private void method_1(int int_2)
	{
		this.int_1 = int_2;
	}

	// Token: 0x06004E95 RID: 20117 RVA: 0x00036BDC File Offset: 0x00034DDC
	private void method_2(object sender, EventArgs e)
	{
		if (!this.bool_0)
		{
			this.method_1(GClass1187.int_2);
			this.list_0.ForEach(new Action<GClass1360>(this.method_4));
		}
	}

	// Token: 0x06004E96 RID: 20118 RVA: 0x00036C08 File Offset: 0x00034E08
	private void method_3(object sender, EventArgs e)
	{
		if (!this.bool_0)
		{
			this.method_1(GClass1187.int_2);
			this.list_0.ForEach(new Action<GClass1360>(this.method_5));
		}
	}

	// Token: 0x06004E97 RID: 20119 RVA: 0x001F8744 File Offset: 0x001F6944
	private void OnClick(object sender, EventArgs e)
	{
		this.bool_0 = true;
		this.list_0.ForEach(new Action<GClass1360>(GClass1451.GClass1452.Instance.method_1));
		if (GClass1328.genum103_0 == GEnum103.Pressed && this.gdelegate130_0 != null && !GClass567.bool_7)
		{
			this.gdelegate130_0();
		}
	}

	// Token: 0x06004E98 RID: 20120 RVA: 0x001F8798 File Offset: 0x001F6998
	internal float Show()
	{
		GClass1380 gclass = GClass1422.smethod_1("notification", (GEnum199)1, null);
		float num = (float)gclass.method_2() * 0.625f;
		float num2 = num * 0.9f;
		float num3 = (num - num2) / 2f;
		float num4 = (float)GClass1187.gclass1433_0.method_1();
		float float_ = Math.Max(7f, 9f - (float)(GClass1187.gclass1433_0.int_1 - 1024) / 256f);
		this.gclass1367_0 = new GClass1367(this.string_0, float_, new GStruct84(3f + num3 + num2, num4 + num3), new GStruct84(num2, 0f), 1f, false, GStruct88.White, false);
		this.gclass1367_0.genum196_0 = (GEnum196)8;
		this.gclass1367_0.genum275_0 = GEnum275.TopLeft;
		this.gclass1367_0.method_53(true);
		ref GStruct84 textSize = this.gclass1367_0.GetTextSize();
		this.gclass1360_1 = new GClass1360(gclass, (GEnum196)8, GEnum275.TopRight, (GEnum263)0, new GStruct84(0f, num4), 0.98f, false, this.gstruct88_0, null);
		this.gclass1360_1.nullable_2 = new bool?(false);
		this.gclass1360_1.int_2 = 13;
		this.gclass1360_1.method_2(new EventHandler(this.OnClick));
		this.gclass1360_1.bool_1 = true;
		this.gclass1360_1.method_34(new EventHandler(this.method_3));
		this.gclass1360_1.method_36(new EventHandler(this.method_2));
		num4 += 8.125f;
		float num5 = textSize.Y - (26.875f - num3 * 2f);
		if (num5 > 0f)
		{
			this.gclass1360_0 = new GClass1360(gclass, (GEnum196)8, GEnum275.TopRight, (GEnum263)0, new GStruct84(0f, num4), 0.98f, false, this.gstruct88_0, null);
			this.gclass1360_0.nullable_2 = new bool?(false);
			this.gclass1360_0.int_5 = 13;
			this.gclass1360_0.int_2 = 13;
			this.gclass1360_0.method_2(new EventHandler(this.OnClick));
			this.gclass1360_0.bool_1 = true;
			this.gclass1360_0.method_34(new EventHandler(this.method_3));
			this.gclass1360_0.method_36(new EventHandler(this.method_2));
			this.gclass1360_0.gstruct84_2.Y = num5 / 8.125f;
			this.list_0.Add(this.gclass1360_0);
			num4 += 8.125f * this.gclass1360_0.gstruct84_2.Y;
		}
		this.gclass1360_2 = new GClass1360(gclass, (GEnum196)8, GEnum275.TopRight, (GEnum263)0, new GStruct84(0f, num4), 0.98f, false, this.gstruct88_0, null);
		this.gclass1360_2.nullable_2 = new bool?(false);
		this.gclass1360_2.int_5 = 26;
		this.gclass1360_2.int_2 = 30;
		this.gclass1360_2.bool_1 = true;
		this.gclass1360_2.method_34(new EventHandler(this.method_3));
		this.gclass1360_2.method_36(new EventHandler(this.method_2));
		this.gclass1360_2.method_2(new EventHandler(this.OnClick));
		num4 += 18.75f;
		this.list_0.Add(this.gclass1360_1);
		this.list_0.Add(this.gclass1367_0);
		this.list_0.Add(this.gclass1360_2);
		this.float_0 = num4 - (float)GClass1187.gclass1433_0.method_1();
		this.method_1(GClass1187.int_2);
		foreach (GClass1360 gclass2 in this.list_0)
		{
			gclass2.gstruct84_1.Y = gclass2.gstruct84_1.Y - (this.float_0 + 28f);
			gclass2.gstruct84_1.X = gclass2.gstruct84_1.X - 100f;
			gclass2.method_21(new GStruct84(100f, 0f), 800, (GEnum264)26);
			gclass2.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, GClass1187.int_2, GClass1187.int_2 + 200, (GEnum264)0));
			gclass2.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1187.int_2 + 200 + this.int_0 - 500, GClass1187.int_2 + 200 + this.int_0, (GEnum264)2));
			gclass2.object_0 = "notice";
			GClass1187.gclass621_0.method_1(new GDelegate130(this.method_6), 200, false);
		}
		return this.float_0;
	}

	// Token: 0x06004E99 RID: 20121 RVA: 0x001F8C40 File Offset: 0x001F6E40
	private void method_4(GClass1360 gclass1360_3)
	{
		if (gclass1360_3 != this.gclass1367_0)
		{
			gclass1360_3.method_38(this.gstruct88_0, 60, false, (GEnum264)0);
		}
		gclass1360_3.list_0.RemoveAll(new Predicate<GClass1413>(GClass1451.GClass1452.Instance.method_0));
		gclass1360_3.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1187.int_2 + 200 + this.int_0 - 500, GClass1187.int_2 + 200 + this.int_0, (GEnum264)2));
	}

	// Token: 0x06004E9A RID: 20122 RVA: 0x001F8CCC File Offset: 0x001F6ECC
	private void method_5(GClass1360 gclass1360_3)
	{
		if (gclass1360_3 != this.gclass1367_0)
		{
			gclass1360_3.method_38(GStruct88.White, 60, false, (GEnum264)0);
		}
		gclass1360_3.list_0.RemoveAll((GClass1413 gclass1413_0) => gclass1413_0.genum201_0 == GEnum201.Fade && gclass1413_0.float_1 == 0f);
		gclass1360_3.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1187.int_2 + 200 + this.int_0 - 500 + 60000, GClass1187.int_2 + 200 + this.int_0 + 60000, (GEnum264)2));
	}

	// Token: 0x06004E9B RID: 20123 RVA: 0x00036C34 File Offset: 0x00034E34
	private void method_6()
	{
		this.gclass1367_0.nullable_2 = new bool?(true);
	}

	// Token: 0x04003A8D RID: 14989
	internal readonly string string_0;

	// Token: 0x04003A8E RID: 14990
	internal readonly int int_0;

	// Token: 0x04003A8F RID: 14991
	private int int_1;

	// Token: 0x04003A90 RID: 14992
	internal readonly GStruct88 gstruct88_0;

	// Token: 0x04003A91 RID: 14993
	internal List<GClass1360> list_0 = new List<GClass1360>();

	// Token: 0x04003A92 RID: 14994
	private float float_0;

	// Token: 0x04003A93 RID: 14995
	private GClass1360 gclass1360_0;

	// Token: 0x04003A94 RID: 14996
	private GClass1360 gclass1360_1;

	// Token: 0x04003A95 RID: 14997
	private GClass1360 gclass1360_2;

	// Token: 0x04003A96 RID: 14998
	private GClass1367 gclass1367_0;

	// Token: 0x04003A97 RID: 14999
	internal GDelegate130 gdelegate130_0;

	// Token: 0x04003A98 RID: 15000
	private bool bool_0;

	// Token: 0x02000B09 RID: 2825
	[Serializable]
	public sealed class GClass1452
	{
		// Token: 0x06004E9C RID: 20124 RVA: 0x00027AA8 File Offset: 0x00025CA8
		internal bool method_0(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Fade && gclass1413_0.float_1 == 0f;
		}

		// Token: 0x06004E9D RID: 20125 RVA: 0x0001E495 File Offset: 0x0001C695
		internal void method_1(GClass1360 gclass1360_0)
		{
			gclass1360_0.method_15(100, (GEnum264)0, 0);
		}

		// Token: 0x04003A99 RID: 15001
		public static readonly GClass1451.GClass1452 Instance = new GClass1451.GClass1452();

		// Token: 0x04003A9A RID: 15002
		public static Predicate<GClass1413> predicate;

		// Token: 0x04003A9B RID: 15003
		public static Predicate<GClass1413> predicate2;

		// Token: 0x04003A9C RID: 15004
		public static Action<GClass1360> action;
	}
}
