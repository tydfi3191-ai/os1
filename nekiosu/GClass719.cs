using System;
using System.Collections.Generic;

// Token: 0x02000759 RID: 1881
public sealed class GClass719 : GClass717
{
	// Token: 0x06003740 RID: 14144 RVA: 0x00170A88 File Offset: 0x0016EC88
	public GClass719(GClass1405 gclass1405_1, GClass1005 gclass1005_1, bool bool_3 = true) : base(gclass1405_1)
	{
		this.gclass1005_0 = gclass1005_1;
		this.gclass1368_0.gstruct84_1 = new GStruct84(gclass1005_1.method_27() + gclass1005_1.float_0 / 2f, gclass1005_1.method_46((float)gclass1005_1.gclass647_0.ComboPosition));
		this.gclass1368_0.gstruct84_5 = GStruct84.Zero;
		this.gclass1368_0.genum275_0 = GEnum275.Centre;
		if (GClass651.gclass646_0.Version >= 2.4 || gclass1005_1.method_36() < 1f)
		{
			this.gclass1368_0.float_2 = gclass1005_1.method_38();
		}
		this.gclass1368_0.bool_24 = true;
		this.gstruct88_0 = gclass1005_1.gclass647_0.method_15("Hold");
		this.gstruct88_1 = gclass1005_1.gclass647_0.method_15("Break");
		if (bool_3 && gclass1005_1.method_3() != null)
		{
			foreach (GClass1005 gclass1005_2 in gclass1005_1.method_3())
			{
				this.list_0.Add(new GClass719(gclass1405_1, gclass1005_2, false));
			}
			return;
		}
	}

	// Token: 0x06003741 RID: 14145 RVA: 0x000288AA File Offset: 0x00026AAA
	internal override int GetCombo()
	{
		return base.GetCombo();
	}

	// Token: 0x06003742 RID: 14146 RVA: 0x000288B2 File Offset: 0x00026AB2
	internal override void SetCombo(int int_3)
	{
		base.SetCombo(int_3);
		this.list_0.ForEach(new Action<GClass719>(this.method_3));
	}

	// Token: 0x06003743 RID: 14147 RVA: 0x0002676D File Offset: 0x0002496D
	protected override string FormatCombo()
	{
		return this.int_0.ToString();
	}

	// Token: 0x06003744 RID: 14148 RVA: 0x000288D2 File Offset: 0x00026AD2
	internal override void Hide()
	{
		this.gclass1368_0.method_15(500, (GEnum264)0, 0);
		this.list_0.ForEach(new Action<GClass719>(GClass719.GClass997.instance.method_0));
	}

	// Token: 0x06003745 RID: 14149 RVA: 0x00028901 File Offset: 0x00026B01
	internal override void UpdateVisibility()
	{
		base.UpdateVisibility();
		this.list_0.ForEach(new Action<GClass719>(GClass719.GClass997.instance.method_1));
	}

	// Token: 0x06003746 RID: 14150 RVA: 0x00028924 File Offset: 0x00026B24
	internal override void Show()
	{
		this.gclass1368_0.FadeIn(500, (GEnum264)0, 0);
		this.list_0.ForEach(new Action<GClass719>(GClass719.GClass997.instance.method_2));
	}

	// Token: 0x06003747 RID: 14151 RVA: 0x00170BCC File Offset: 0x0016EDCC
	internal override void UpdateDisplay()
	{
		base.UpdateDisplay();
		if (GClass567.bool_2 && !this.bool_1)
		{
			this.bool_1 = true;
			this.gclass1368_0.list_0.Add(new GClass1413(GStruct88.White, this.gstruct88_0, GClass1187.int_2, GClass1187.int_2 + 300));
		}
		else if (!GClass567.bool_2 && this.bool_1)
		{
			this.bool_1 = false;
			this.gclass1368_0.list_0.Add(new GClass1413(this.gstruct88_0, GStruct88.White, GClass1187.int_2, GClass1187.int_2 + 300));
		}
		this.list_0.ForEach(new Action<GClass719>(GClass719.GClass997.instance.method_3));
	}

	// Token: 0x06003748 RID: 14152 RVA: 0x00170C88 File Offset: 0x0016EE88
	protected override void AnimateComboIncrement(bool bool_3)
	{
		this.bool_2 = true;
		this.gclass1368_0.list_0.RemoveAll((GClass1413 gclass1413_0) => gclass1413_0.byte_0 == 1);
		GClass1413 item = new GClass1413(GEnum201.VectorScale, new GStruct84(1f, 1.4f), new GStruct84(1f, 1f), GClass1187.int_2, GClass1187.int_2 + 300, (GEnum264)0)
		{
			genum264_0 = (GEnum264)1,
			byte_0 = 1
		};
		this.gclass1368_0.list_0.Add(item);
	}

	// Token: 0x06003749 RID: 14153 RVA: 0x00170D28 File Offset: 0x0016EF28
	protected override void OnDisplayedComboDecreased()
	{
		if (this.GetCombo() == 0 && this.bool_2)
		{
			this.bool_2 = false;
			GClass1368 gclass = new GClass1368(this.gclass1368_0.GetText(), GClass651.gclass646_0.FontCombo, (float)GClass651.gclass646_0.FontScoreOverlap, (GEnum196)6, GEnum275.Centre, (GEnum263)0, GStruct84.Zero, 0.915f, true, this.gstruct88_1, true, (GEnum199)7);
			gclass.gstruct84_1 = this.gclass1368_0.gstruct84_1;
			gclass.gstruct84_5 = GStruct84.Zero;
			gclass.list_0.Add(new GClass1413(GEnum201.Fade, 0.8f, 0f, GClass1187.int_2, GClass1187.int_2 + 200, (GEnum264)0));
			gclass.list_0.Add(new GClass1413(GEnum201.Scale, 1f, 4f, GClass1187.int_2, GClass1187.int_2 + 200, (GEnum264)0));
			this.gclass1405_0.method_11(gclass);
		}
	}

	// Token: 0x0600374A RID: 14154 RVA: 0x00028953 File Offset: 0x00026B53
	private void method_3(GClass719 gclass719_0)
	{
		gclass719_0.SetCombo(this.GetCombo());
	}

	// Token: 0x04002916 RID: 10518
	private GStruct88 gstruct88_0;

	// Token: 0x04002917 RID: 10519
	private GStruct88 gstruct88_1;

	// Token: 0x04002918 RID: 10520
	private bool bool_1;

	// Token: 0x04002919 RID: 10521
	private bool bool_2 = true;

	// Token: 0x0400291A RID: 10522
	private List<GClass719> list_0 = new List<GClass719>();

	// Token: 0x0400291B RID: 10523
	private GClass1005 gclass1005_0;

	// Token: 0x0200075A RID: 1882
	[Serializable]
	public sealed class GClass997
	{
		// Token: 0x0600374B RID: 14155 RVA: 0x00028961 File Offset: 0x00026B61
		internal void method_0(GClass719 gclass719_0)
		{
			gclass719_0.Hide();
		}

		// Token: 0x0600374C RID: 14156 RVA: 0x00028969 File Offset: 0x00026B69
		internal void method_1(GClass719 gclass719_0)
		{
			gclass719_0.UpdateVisibility();
		}

		// Token: 0x0600374D RID: 14157 RVA: 0x00028971 File Offset: 0x00026B71
		internal void method_2(GClass719 gclass719_0)
		{
			gclass719_0.Show();
		}

		// Token: 0x0600374E RID: 14158 RVA: 0x00028979 File Offset: 0x00026B79
		internal void method_3(GClass719 gclass719_0)
		{
			gclass719_0.UpdateDisplay();
		}

		// Token: 0x0400291C RID: 10524
		public static readonly GClass719.GClass997 instance = new GClass719.GClass997();

		// Token: 0x0400291D RID: 10525
		public static Action<GClass719> action;

		// Token: 0x0400291E RID: 10526
		public static Action<GClass719> action2;

		// Token: 0x0400291F RID: 10527
		public static Action<GClass719> action3;

		// Token: 0x04002920 RID: 10528
		public static Action<GClass719> action4;

		// Token: 0x04002921 RID: 10529
		public static Predicate<GClass1413> isTaggedPredicate;
	}
}
