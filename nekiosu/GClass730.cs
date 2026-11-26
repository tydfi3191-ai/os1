using System;
using System.Collections.Generic;

// Token: 0x020006CF RID: 1743
public sealed class GClass730 : GClass729
{
	// Token: 0x060033B1 RID: 13233 RVA: 0x00154D30 File Offset: 0x00152F30
	internal GClass730(GClass1405 gclass1405_1) : base(gclass1405_1)
	{
		this.bool_0 = false;
		this.gclass1360_1.gstruct84_1 = new GStruct84(this.gclass1362_0.gstruct84_1.X + (float)this.gclass1362_0.int_7 * GClass1187.gclass1433_0.method_8(), this.gclass1360_1.gstruct84_1.Y);
		this.gclass1360_1.list_0.Add(new GClass1413(GEnum201.Scale, 0f, 1f, GClass1187.int_2, GClass1187.int_2 + 1000, (GEnum264)1));
		this.gclass1360_1.list_0.Add(new GClass1413(GEnum201.Rotation, -4f, 0f, GClass1187.int_2, GClass1187.int_2 + 1000, (GEnum264)1));
	}

	// Token: 0x060033B2 RID: 13234 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void Show()
	{
	}

	// Token: 0x060033B3 RID: 13235 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void Hide()
	{
	}

	// Token: 0x060033B4 RID: 13236 RVA: 0x00026786 File Offset: 0x00024986
	protected override void OnVisibilityChanged(bool bool_4)
	{
		if (!bool_4)
		{
			this.list_1.ForEach(delegate(GClass1360 gclass1360_0)
			{
				gclass1360_0.method_15(100, (GEnum264)0, 0);
			});
		}
		base.OnVisibilityChanged(bool_4);
	}

	// Token: 0x060033B5 RID: 13237 RVA: 0x000267BC File Offset: 0x000249BC
	internal override void AddHealth(double double_5)
	{
		base.AddHealth(double_5 * 0.06);
		this.method_10();
	}

	// Token: 0x060033B6 RID: 13238 RVA: 0x000267D5 File Offset: 0x000249D5
	protected override GClass1380 GetTexture(string string_0)
	{
		return GClass1422.smethod_1(string_0, (GEnum199)3, null);
	}

	// Token: 0x060033B7 RID: 13239 RVA: 0x000267DF File Offset: 0x000249DF
	protected override GClass1380[] GetFrames(string string_0)
	{
		return GClass1422.smethod_4(string_0, (GEnum199)3, true);
	}

	// Token: 0x060033B8 RID: 13240 RVA: 0x00006E54 File Offset: 0x00005054
	protected override void UpdateMarkerPosition()
	{
	}

	// Token: 0x060033B9 RID: 13241 RVA: 0x00154E00 File Offset: 0x00153000
	private void method_10()
	{
		if (!GClass567.bool_10)
		{
			if (base.method_2() == 200.0 != this.bool_3)
			{
				this.bool_3 = (base.method_2() == 200.0);
				if (this.bool_3)
				{
					GClass1360 gclass = this.gclass1362_0.Clone();
					gclass.bool_7 = true;
					gclass.float_0 += 0.01f;
					GClass1413 gclass2 = new GClass1413(GEnum201.Fade, 0.2f, 1f, GClass1187.int_2, GClass1187.int_2 + 1000, (GEnum264)0);
					gclass2.bool_0 = true;
					gclass2.int_2 = 1000;
					gclass.list_0.Add(gclass2);
					gclass2 = new GClass1413(GEnum201.Fade, 1f, 0.12f, GClass1187.int_2 + 1000, GClass1187.int_2 + 2000, (GEnum264)0);
					gclass2.bool_0 = true;
					gclass2.int_2 = 1000;
					gclass.list_0.Add(gclass2);
					this.list_1.Add(gclass);
					this.gclass1360_1.bool_7 = true;
					this.list_1.Add(gclass);
					this.gclass1405_0.method_13<GClass1360>(this.list_1);
					return;
				}
				this.list_1.ForEach(delegate(GClass1360 gclass1360_0)
				{
					gclass1360_0.method_15(50, (GEnum264)0, 0);
					gclass1360_0.bool_0 = false;
				});
				this.list_1.Clear();
				this.gclass1360_1.bool_7 = false;
				return;
			}
		}
	}

	// Token: 0x060033BA RID: 13242 RVA: 0x000267E9 File Offset: 0x000249E9
	internal override void Drain(double double_5)
	{
		base.Drain(double_5 * 0.06);
		this.method_10();
	}

	// Token: 0x060033BB RID: 13243 RVA: 0x00026802 File Offset: 0x00024A02
	internal override void ResetToFull()
	{
		base.ResetToFull();
		this.SetHealth(0.0);
	}

	// Token: 0x0400269B RID: 9883
	private bool bool_3;

	// Token: 0x0400269C RID: 9884
	private List<GClass1360> list_1 = new List<GClass1360>();

	// Token: 0x020006D0 RID: 1744
	[Serializable]
	public sealed class GClass947
	{
		// Token: 0x0400269D RID: 9885
		public static readonly GClass730.GClass947 instance = new GClass730.GClass947();

		// Token: 0x0400269E RID: 9886
		public static Action<GClass1360> action;

		// Token: 0x0400269F RID: 9887
		public static Action<GClass1360> action2;
	}
}
