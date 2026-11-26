using System;
using System.Collections.Generic;
using System.Windows.Forms;

// Token: 0x020005B3 RID: 1459
public sealed class GClass810 : GClass808
{
	// Token: 0x06002D2F RID: 11567 RVA: 0x000226E3 File Offset: 0x000208E3
	internal override void CutSelection()
	{
		if (this.bool_24)
		{
			if (this.list_3.Count != 0)
			{
				this.CopySelection();
				this.DeleteSelection();
				return;
			}
		}
		else
		{
			base.CutSelection();
		}
	}

	// Token: 0x06002D30 RID: 11568 RVA: 0x00118D6C File Offset: 0x00116F6C
	internal override void Paste()
	{
		if (!this.gclass902_0.bool_6)
		{
			this.gclass902_0.method_19(false, false);
		}
		if (this.bool_24)
		{
			if (this.list_4.Count == 0)
			{
				return;
			}
			this.gclass902_0.method_14((GEnum142)2, (GEnum141)8, null);
			this.ClearSelection();
			int num = (GClass1519.smethod_74() ? this.gclass572_0.gclass813_0.method_26((double)GClass1519.int_4) : GClass1519.int_4) - this.list_4[0].int_2;
			using (List<GClass631>.Enumerator enumerator = this.list_4.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					GClass631 gclass = enumerator.Current;
					GClass631 gclass2 = (GClass631)gclass.Clone();
					gclass2.int_2 += num;
					gclass2.int_0 += num;
					int num2 = this.gclass572_0.gclass813_0.method_25((double)gclass2.int_2);
					int num3 = this.gclass572_0.gclass813_0.method_25((double)gclass2.int_0);
					if (Math.Abs(num2 - gclass2.int_2) == 1)
					{
						gclass2.int_2 = num2;
					}
					if (Math.Abs(num3 - gclass2.int_0) == 1)
					{
						gclass2.int_0 = num3;
					}
					this.method_110(gclass2);
					this.gclass572_0.gclass635_0.method_4(gclass2);
					this.gclass902_0.method_22(gclass2, false);
				}
				goto IL_2E8;
			}
		}
		if (this.list_0.Count == 0)
		{
			return;
		}
		this.gclass902_0.method_18((GEnum142)0, null);
		this.gclass902_0.method_12((GEnum141)8, (GEnum140)0);
		this.ClearSelection();
		this.list_0.Sort(new Comparison<GClass1056>(GClass810.GClass816.Instance.method_1));
		int num4 = (GClass1519.smethod_74() ? this.gclass572_0.gclass813_0.method_26((double)GClass1519.int_4) : GClass1519.int_4) - this.list_0[0].int_0;
		foreach (GClass1056 gclass3 in this.list_0)
		{
			GClass1056 gclass4 = gclass3.Clone();
			gclass4.int_0 += num4;
			gclass4.int_1 += num4;
			int num5 = this.gclass572_0.gclass813_0.method_25((double)gclass4.int_0);
			int num6 = this.gclass572_0.gclass813_0.method_25((double)gclass4.int_1);
			if (Math.Abs(num5 - gclass4.int_0) == 1)
			{
				gclass4.int_0 = num5;
			}
			if (Math.Abs(num6 - gclass4.int_1) == 1)
			{
				gclass4.int_1 = num6;
			}
			gclass4.method_3(false);
			this.method_89(gclass4);
			this.gclass902_0.method_22(gclass4, false);
		}
		this.gclass1095_0.method_0(true);
		IL_2E8:
		this.gclass902_0.method_19(false, false);
	}

	// Token: 0x06002D31 RID: 11569 RVA: 0x0011908C File Offset: 0x0011728C
	internal override void CopySelection()
	{
		string text = string.Empty;
		int int_ = GClass1519.int_4;
		if (this.bool_24)
		{
			this.list_4.Clear();
			this.list_3.Sort();
			if (this.list_3.Count > 0)
			{
				foreach (GClass631 gclass in this.list_3)
				{
					this.list_4.Add((GClass631)gclass.Clone());
					text = text + gclass.ToString() + "\n";
				}
				text.Remove(text.Length - 1);
			}
		}
		else
		{
			base.method_21();
			this.list_1.Sort();
			if (this.list_1.Count > 0)
			{
				if (GClass808.dictionary_0[GEnum139.NoteLock])
				{
					if (this.list_1.Count == 1)
					{
						this.gclass1056_2 = this.list_1[0];
					}
					if (this.gclass1056_3 != null)
					{
						this.gclass1056_2 = this.gclass1056_3;
					}
				}
				text = " (";
				foreach (GClass1056 gclass2 in this.list_1)
				{
					this.list_0.Add(gclass2.Clone());
					text += string.Format("{0}|{1},", gclass2.int_0, this.gclass1005_0.method_48(gclass2.gstruct84_0, false));
				}
				text = text.Trim(new char[]
				{
					','
				}) + ")";
				int_ = this.list_1[0].int_0;
			}
		}
		if (!this.bool_24 || (this.bool_24 && this.list_4.Count == 0))
		{
			text = string.Format("{0:00}:{1:00}:{2:000}", int_ / 60000, int_ % 60000 / 1000, int_ % 1000) + text + " - ";
		}
		try
		{
			Clipboard.SetText(text);
		}
		catch (Exception)
		{
			GClass1233.smethod_3(GClass1311.smethod_0(GEnum116.General_Editor_ClipboardNotAvailable));
		}
	}

	// Token: 0x06002D32 RID: 11570 RVA: 0x001192F4 File Offset: 0x001174F4
	public GClass810(GClass572 gclass572_1) : base(gclass572_1)
	{
	}

	// Token: 0x06002D33 RID: 11571 RVA: 0x000090C4 File Offset: 0x000072C4
	internal override bool HasGrid()
	{
		return false;
	}

	// Token: 0x06002D34 RID: 11572 RVA: 0x0002270D File Offset: 0x0002090D
	internal override bool IsInputEnabled()
	{
		return base.IsInputEnabled();
	}

	// Token: 0x06002D35 RID: 11573 RVA: 0x00022715 File Offset: 0x00020915
	internal override void SetInputEnabled(bool bool_25)
	{
		base.SetInputEnabled(bool_25);
		this.gclass1405_2.bool_6 = bool_25;
	}

	// Token: 0x06002D36 RID: 11574 RVA: 0x0002272A File Offset: 0x0002092A
	protected override bool IsToolAvailable(GClass808.GEnum130 genum130_1)
	{
		if (genum130_1 > (GClass808.GEnum130)1)
		{
			if (genum130_1 != (GClass808.GEnum130)4)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06002D37 RID: 11575 RVA: 0x00119370 File Offset: 0x00117570
	private float method_82()
	{
		float num = (float)(GClass1187.gclass1433_0.method_0() - this.int_6) - 70f;
		return Math.Min(30f, num / (float)this.int_10);
	}

	// Token: 0x06002D38 RID: 11576 RVA: 0x00022739 File Offset: 0x00020939
	private float method_83()
	{
		return this.method_82() / 30f;
	}

	// Token: 0x06002D39 RID: 11577 RVA: 0x000090C4 File Offset: 0x000072C4
	internal override bool IsEditingSliderPath()
	{
		return false;
	}

	// Token: 0x06002D3A RID: 11578 RVA: 0x000090C4 File Offset: 0x000072C4
	protected override bool SupportsDistanceSpacing()
	{
		return false;
	}

	// Token: 0x06002D3B RID: 11579 RVA: 0x001193AC File Offset: 0x001175AC
	internal override void Initialize()
	{
		this.int_10 = (int)Math.Round((double)GClass1507.smethod_4().float_1);
		this.float_0 = (float)this.int_6 + this.method_82() * (float)this.int_10;
		this.int_9 = this.int_8 - this.int_7;
		this.gclass1005_0 = (this.gclass1095_0.gclass1005_0 = new GClass1005(GClass651.smethod_16(this.int_10, GEnum148.None), true, 0f, 480f, float.NaN, 1f, 0, 0));
		this.gclass1405_1 = new GClass1405(true);
		this.gclass1405_2 = new GClass1405(true);
		this.gclass1405_3 = new GClass1405(true);
		base.method_21();
		this.list_0 = new List<GClass1056>();
		this.list_4 = new List<GClass631>();
		this.list_3 = new List<GClass631>();
		this.gclass1076_0 = new GClass1076[this.int_10];
		base.Initialize();
	}

	// Token: 0x06002D3C RID: 11580 RVA: 0x001194A0 File Offset: 0x001176A0
	protected override void CreateInterface()
	{
		this.gclass1405_0.method_14(true);
		base.CreateInterface();
		GClass1360 gclass = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84((float)(this.int_6 - 1), (float)this.int_7), 0.9f, true, GStruct88.Black, null);
		gclass.gstruct84_2 = new GStruct84((float)this.int_10 * this.method_82() + 1f, (float)this.int_9) * 1.6f;
		this.gclass1405_0.method_11(gclass);
		this.gclass1360_4 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84((float)this.int_5, (float)this.int_7), 0.9f, true, GStruct88.Black, null);
		this.gclass1360_4.gstruct84_2 = new GStruct84(60f, (float)this.int_9) * 1.6f;
		this.gclass1360_4.float_3 = 0.95f;
		this.gclass1360_4.bool_1 = true;
		this.gclass1405_0.method_11(this.gclass1360_4);
		this.gclass1360_5 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.BottomLeft, (GEnum263)0, new GStruct84((float)(this.int_5 - 2), (float)this.int_8), 0.901f, true, GStruct88.White, null);
		this.gclass1360_5.gstruct84_2 = new GStruct84(62f, 0f) * 1.6f;
		this.gclass1360_5.float_3 = 0.5f;
		this.gclass1405_0.method_11(this.gclass1360_5);
		for (int i = 0; i <= this.int_10; i++)
		{
			gclass = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84((float)this.int_6 + this.method_82() * (float)i, (float)this.int_7), 0.91f, true, GStruct88.White, null);
			gclass.gstruct84_2 = new GStruct84(1f, (float)this.int_9) * 1.6f;
			if (i > 0 && i < this.int_10)
			{
				gclass.object_0 = "vertical";
			}
			this.gclass1405_0.method_11(gclass);
		}
		gclass = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84((float)this.int_5, (float)this.int_7), 0.91f, true, GStruct88.White, null);
		gclass.gstruct84_2 = new GStruct84(1f, (float)this.int_9) * 1.6f;
		this.gclass1405_0.method_11(gclass);
		gclass = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84((float)(this.int_5 + 60), (float)this.int_7), 0.91f, true, GStruct88.White, null);
		gclass.gstruct84_2 = new GStruct84(1f, (float)this.int_9) * 1.6f;
		this.gclass1405_0.method_11(gclass);
		gclass = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84((float)this.int_6, (float)(this.int_8 - (this.int_8 - this.int_7) / 5)), 0.96f, true, GStruct88.GreenYellow, null);
		gclass.gstruct84_2 = new GStruct84((float)this.int_10 * this.method_82(), 4f) * 1.6f;
		this.gclass1405_0.method_11(gclass);
		this.gclass1367_7 = new GClass1367(string.Empty, 13f, new GStruct84(200f, 20f), 1f, true, GStruct88.White);
		this.gclass1367_7.genum196_0 = (GEnum196)8;
		this.gclass1367_7.genum275_0 = GEnum275.TopRight;
		this.gclass1405_3.method_11(this.gclass1367_7);
		this.gclass1360_3 = new GClass1360(GClass1422.smethod_1("mania-note1", (GEnum199)1, null), (GEnum196)6, GEnum275.BottomCentre, (GEnum263)0, new GStruct84(0f, 0f), 0.95f, true, GStruct88.White, null);
		this.gclass1360_3.method_8(true);
		this.gclass1360_3.gstruct84_2.X = this.method_83();
		this.gclass1360_3.float_2 = 0.1875f;
		this.gclass1405_3.method_11(this.gclass1360_3);
		if (this.gclass1095_1 != null)
		{
			this.OnReferenceBeatmapChanged();
		}
	}

	// Token: 0x06002D3D RID: 11581 RVA: 0x001198C4 File Offset: 0x00117AC4
	internal override void OnReferenceBeatmapChanged()
	{
		this.gclass1405_0.list_2.RemoveAll(new Predicate<GClass1357>(GClass810.GClass816.Instance.method_0));
		if (this.gclass1095_1 != null)
		{
			int num = (int)Math.Round((double)this.gclass1095_1.gclass1051_0.float_1);
			float num2 = (float)this.int_6 + this.method_82() * (float)this.int_10 + this.method_82();
			GClass1360 gclass = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(num2, (float)this.int_7), 0.9f, true, new GStruct88(50, 50, 50), null);
			gclass.gstruct84_2 = new GStruct84((float)num * this.method_82() + 1f, (float)this.int_9) * 1.6f;
			gclass.int_0 = -10086;
			this.gclass1405_0.method_11(gclass);
			for (int i = 0; i <= num; i++)
			{
				gclass = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(num2 + this.method_82() * (float)i, (float)this.int_7), 0.91f, true, GStruct88.White, null);
				gclass.gstruct84_2 = new GStruct84(1f, (float)this.int_9) * 1.6f;
				gclass.int_0 = -10086;
				this.gclass1405_0.method_11(gclass);
			}
		}
	}

	// Token: 0x06002D3E RID: 11582 RVA: 0x00022747 File Offset: 0x00020947
	internal override void Dispose()
	{
		this.gclass1360_3.Dispose();
		this.gclass1405_1.Dispose();
		this.gclass1405_2.Dispose();
		this.gclass1405_3.Dispose();
		base.Dispose();
	}

	// Token: 0x06002D3F RID: 11583 RVA: 0x00119A18 File Offset: 0x00117C18
	internal override void Update()
	{
		this.gclass1005_0.method_20();
		this.gstruct84_7 = new GStruct84(GClass1328.gstruct84_0.X, GClass1328.gstruct84_0.Y) / GClass1187.gclass1433_0.method_2();
		this.method_112();
		this.bool_22 = this.method_101();
		if (this.bool_22)
		{
			if (this.bool_24)
			{
				this.gclass631_0 = this.method_100();
			}
			else
			{
				this.gclass1056_1 = this.method_99();
			}
		}
		else
		{
			this.gclass1056_1 = null;
			this.gclass631_0 = null;
		}
		if (!this.bool_24)
		{
			this.int_16 = this.method_96();
		}
		else
		{
			this.int_16 = -1;
		}
		if (this.genum130_0 != (GClass808.GEnum130)0 && this.bool_22)
		{
			this.gclass1360_3.method_8(false);
			this.gclass1360_3.gstruct84_1 = this.gstruct84_7;
		}
		else
		{
			this.gclass1360_3.method_8(true);
		}
		if (this.gclass1079_0 != null)
		{
			int num = this.method_114(this.gstruct84_7.Y);
			if (num > this.gclass1079_0.int_0)
			{
				this.gclass1079_0.int_1 = num;
			}
			else
			{
				this.gclass1079_0.int_0 = num;
			}
		}
		if (this.gclass572_0.bool_2)
		{
			this.method_85();
		}
		if (GClass1519.smethod_74())
		{
			int num2 = (int)(GClass1519.smethod_63() / GClass1519.smethod_75());
			int num3 = (int)GClass1519.smethod_83();
			this.int_18 = num2 % num3;
			this.int_19 = num2 / num3;
		}
		this.method_88();
		this.gclass1095_0.method_57();
		if (this.bool_16)
		{
			if (this.bool_24)
			{
				this.list_3.Sort();
			}
			else
			{
				this.list_1.Sort();
			}
			this.method_109();
			this.bool_16 = false;
		}
		this.bool_23 = this.gclass1360_4.IsHovered();
		this.int_17 = this.int_16;
		this.gstruct84_6 = this.gstruct84_7;
	}

	// Token: 0x06002D40 RID: 11584 RVA: 0x00119BF4 File Offset: 0x00117DF4
	internal override void Draw()
	{
		this.gclass1405_0.method_21();
		this.gclass1405_1.method_21();
		this.gclass1405_2.method_21();
		this.gclass1405_3.method_21();
		if (this.bool_5 && this.gclass572_0.genum133_0 == (GEnum133)2)
		{
			GStruct88 gstruct88_ = new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 180);
			GStruct84 gstruct84_ = new GStruct84(this.gstruct84_1.X, this.gstruct84_0.Y);
			GStruct84 gstruct84_2 = new GStruct84(this.gstruct84_0.X, this.gstruct84_1.Y);
			GClass1187.gclass1382_0.method_1();
			GClass1187.gclass1382_0.method_2(this.gstruct84_0, gstruct88_);
			GClass1187.gclass1382_0.method_2(gstruct84_, gstruct88_);
			GClass1187.gclass1382_0.method_2(gstruct84_, gstruct88_);
			GClass1187.gclass1382_0.method_2(this.gstruct84_1, gstruct88_);
			GClass1187.gclass1382_0.method_2(this.gstruct84_1, gstruct88_);
			GClass1187.gclass1382_0.method_2(gstruct84_2, gstruct88_);
			GClass1187.gclass1382_0.method_2(gstruct84_2, gstruct88_);
			GClass1187.gclass1382_0.method_2(this.gstruct84_0, gstruct88_);
			GClass1187.gclass1382_0.method_3();
			GClass1187.gclass1383_0.method_0();
			GClass1187.gclass1383_0.method_1(this.gstruct84_0, this.gstruct84_1, this.gstruct88_4);
			GClass1187.gclass1383_0.method_2();
		}
		if (GClass1519.smethod_74())
		{
			this.gclass1367_7.SetText(string.Format("{0}:{1}", this.int_19, this.int_18));
		}
		else
		{
			this.gclass1367_7.SetText("-");
		}
		try
		{
			GClass635.gclass635_0.method_10();
		}
		catch
		{
		}
	}

	// Token: 0x06002D41 RID: 11585 RVA: 0x00119DC0 File Offset: 0x00117FC0
	internal override void Activate()
	{
		if (this.int_10 != (int)Math.Round((double)GClass1507.smethod_4().float_1))
		{
			this.gclass902_0.method_19(false, false);
			this.gclass902_0.bool_8 = true;
			this.Initialize();
			this.gclass902_0.bool_8 = false;
		}
		base.Activate();
	}

	// Token: 0x06002D42 RID: 11586 RVA: 0x0002277B File Offset: 0x0002097B
	internal override void Deactivate()
	{
		base.Deactivate();
	}

	// Token: 0x06002D43 RID: 11587 RVA: 0x00022783 File Offset: 0x00020983
	private string method_84(string string_0)
	{
		if (string_0.LastIndexOf(".") > 0)
		{
			return string_0.Substring(0, string_0.LastIndexOf("."));
		}
		return string_0;
	}

	// Token: 0x06002D44 RID: 11588 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void OnBeatmapLoaded()
	{
	}

	// Token: 0x06002D45 RID: 11589 RVA: 0x00119E18 File Offset: 0x00118018
	private void method_85()
	{
		if (this.bool_5)
		{
			this.method_107();
			return;
		}
		if (GClass808.dictionary_0[GEnum139.NoteLock] || !this.bool_8)
		{
			return;
		}
		base.method_57(this.method_114(this.gstruct84_7.Y), this.int_12, this.int_13);
		this.method_112();
		if (this.gclass1079_0 != null)
		{
			return;
		}
		int num = this.method_114(this.gstruct84_7.Y) - this.int_14;
		this.int_4 += num;
		int num2 = (int)(this.gclass572_0.double_0 * Math.Round((double)this.int_4 / this.gclass572_0.double_0));
		if (num2 != 0)
		{
			this.int_4 -= num2;
		}
		bool flag = true;
		if (this.bool_24)
		{
			if (GClass1595.bool_2)
			{
				num2 = num;
			}
			num2 = this.method_86(num2);
			if (!flag)
			{
				goto IL_2E3;
			}
			using (List<GClass631>.Enumerator enumerator = this.list_3.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					GClass631 gclass = enumerator.Current;
					gclass.int_2 += num2;
				}
				goto IL_2E3;
			}
		}
		int num3;
		int num4;
		this.method_102(out num3, out num4);
		int num5 = 0;
		if (this.int_16 != -1 && this.int_17 != -1)
		{
			num5 = this.int_16 - this.int_17;
		}
		else if (this.gstruct84_7.X < (float)this.int_6)
		{
			num5 = num3 * -1;
		}
		else if (this.gstruct84_7.X > this.float_0)
		{
			num5 = this.gclass1005_0.list_0.Count - num4 - 1;
		}
		bool flag2 = num3 + num5 >= 0 && this.gstruct84_7.X < this.float_0;
		bool flag3 = num4 + num5 <= this.gclass1005_0.list_0.Count - 1 && this.gstruct84_7.X > (float)this.int_6;
		if (this.list_1.Count > 0)
		{
			num = this.method_86(num);
			foreach (GClass1056 gclass2 in this.list_1)
			{
				if (flag)
				{
					gclass2.int_0 += num;
					gclass2.int_1 += num;
				}
				if ((flag2 && num5 < 0) || (flag3 && num5 > 0))
				{
					int num6 = this.gclass1005_0.method_48(gclass2.gstruct84_0, false);
					num6 += num5;
					num6 = Math.Min(this.int_10, Math.Max(0, num6));
					gclass2.gstruct84_0.X = (gclass2.gstruct84_1.X = (float)this.gclass1005_0.list_0[num6].method_6());
				}
			}
		}
		if (num5 != 0)
		{
			this.float_2 = this.gstruct84_7.X;
		}
		IL_2E3:
		if (num != 0)
		{
			this.int_14 = this.method_114(this.gstruct84_7.Y);
		}
	}

	// Token: 0x06002D46 RID: 11590 RVA: 0x0011A140 File Offset: 0x00118340
	private int method_86(int int_21)
	{
		int num = this.method_114(this.gstruct84_7.Y);
		int num2 = this.method_87(int_21);
		bool flag = false;
		int num3 = this.int_15;
		if (num3 != -1)
		{
			if (num3 != 0)
			{
				if (flag = (num > this.int_15))
				{
					num2 = 0;
				}
			}
			else if (flag = (num < this.int_15))
			{
				num2 = 0;
			}
		}
		else if (int_21 != num2)
		{
			if (int_21 < 0 && num < 0)
			{
				this.int_15 = 0;
				flag = true;
			}
			else if (int_21 > 0 && num > GClass1519.smethod_8())
			{
				this.int_15 = GClass1519.smethod_8();
				flag = true;
			}
		}
		if (flag)
		{
			this.int_14 = this.int_15;
		}
		else
		{
			this.int_15 = -1;
		}
		return num2;
	}

	// Token: 0x06002D47 RID: 11591 RVA: 0x0011A1E4 File Offset: 0x001183E4
	private int method_87(int int_21)
	{
		int num;
		if (this.bool_24)
		{
			if (this.list_3.Count == 0)
			{
				return 0;
			}
			num = this.list_3[0].int_2;
		}
		else
		{
			if (this.list_1.Count == 0)
			{
				return 0;
			}
			num = this.list_1[0].int_0;
		}
		if (int_21 < 0)
		{
			if (num + int_21 < 0)
			{
				double num2;
				for (num2 = (double)this.gclass572_0.gclass813_0.method_26(0.0); num2 < 0.0; num2 += this.gclass572_0.double_0)
				{
				}
				int_21 = (((double)num >= num2) ? ((num - (int)num2) * -1) : 0);
			}
		}
		else if (int_21 > 0)
		{
			double num3;
			for (num3 = (double)this.gclass572_0.gclass813_0.method_26((double)GClass1519.smethod_8()); num3 > (double)GClass1519.smethod_8(); num3 -= this.gclass572_0.double_0)
			{
			}
			for (int i = Math.Min(this.bool_24 ? this.list_3.Count : this.list_1.Count, 70) - 1; i >= 0; i--)
			{
				int num4 = (!this.bool_24) ? this.list_1[i].int_1 : this.list_3[i].int_0;
				int num5 = (int)(num3 - (double)num4);
				if (num5 <= int_21)
				{
					if (num5 < 0)
					{
						int_21 = 0;
						break;
					}
					int_21 = num5;
				}
			}
		}
		return int_21;
	}

	// Token: 0x06002D48 RID: 11592 RVA: 0x0011A354 File Offset: 0x00118554
	internal override void HandleDragEnd()
	{
		if (this.gclass1079_0 == null)
		{
			this.bool_5 = false;
			if (this.bool_24)
			{
				this.list_3.Sort();
			}
			else
			{
				this.list_1.Sort();
			}
			if (this.bool_8)
			{
				this.method_90();
			}
			this.int_15 = -1;
			this.gclass902_0.method_19(false, false);
			this.bool_9 = false;
			this.bool_8 = false;
			this.gclass572_0.genum133_0 = (GEnum133)0;
		}
	}

	// Token: 0x06002D49 RID: 11593 RVA: 0x0011A3CC File Offset: 0x001185CC
	internal override bool HandleDragStart()
	{
		if (this.gclass1079_0 != null || this.gclass572_0.bool_11)
		{
			return false;
		}
		int num = this.int_6 - 100;
		float num2 = this.float_0 + this.method_82();
		if (this.bool_22 || (this.gstruct84_7.X >= (float)(this.int_6 - 20) && this.gstruct84_7.X <= num2 + 20f))
		{
			this.gclass572_0.genum133_0 = (GEnum133)2;
		}
		if (this.gstruct84_7.X >= (float)num && this.gstruct84_7.X <= num2 && this.gstruct84_7.Y > (float)this.int_7)
		{
			this.gstruct84_0 = (this.gstruct84_1 = GClass1328.gstruct84_0);
			this.int_14 = this.method_114(this.gstruct84_7.Y);
			this.float_2 = this.gstruct84_7.X;
			if (this.bool_24)
			{
				if (this.gclass631_0 != null)
				{
					if (this.list_3.Count > 0)
					{
						this.gclass902_0.method_18((GEnum142)2, null);
						this.gclass902_0.method_12((GEnum141)0, (GEnum140)2304);
						this.gclass902_0.method_23<GClass631>(this.list_3, false);
						this.bool_9 = true;
					}
					this.bool_8 = true;
					return true;
				}
			}
			else
			{
				this.bool_8 = (this.gclass1056_1 != null || this.gclass1079_0 != null);
				if (this.gclass1056_1 != null)
				{
					this.gclass902_0.method_18((GEnum142)0, null);
					if (this.gclass1079_0 == null || !this.gclass1079_0.bool_9)
					{
						if (this.list_1.Count <= 0)
						{
							return true;
						}
						this.gclass902_0.method_18((GEnum142)0, null);
						this.gclass902_0.method_12((GEnum141)0, (GEnum140)2304);
						this.gclass902_0.method_12((GEnum141)1, (GEnum140)256);
						this.gclass902_0.method_20<GClass1056>(this.list_1);
						this.bool_9 = true;
					}
					this.bool_8 = true;
					return true;
				}
			}
			this.bool_5 = (this.genum130_0 == (GClass808.GEnum130)0);
			return true;
		}
		return false;
	}

	// Token: 0x06002D4A RID: 11594 RVA: 0x0011A5F8 File Offset: 0x001187F8
	private void method_88()
	{
		if (this.gclass572_0.bool_5 && !this.bool_24)
		{
			if (GClass1519.genum277_0 == (GEnum277)1)
			{
				bool flag = false;
				for (int i = 0; i < this.gclass1005_0.list_0.Count; i++)
				{
					if (this.gclass1005_0.list_0[i].method_22() && !this.gclass1005_0.list_0[i].bool_2)
					{
						GClass1076 gclass = new GClass1076(this.gclass1095_0, new GStruct84((float)this.gclass1005_0.list_0[i].method_6(), 192f), this.gclass572_0.gclass813_0.method_26((double)GClass1519.int_4), false, false, false, false, 0);
						this.gclass902_0.method_17((GEnum142)0, (GEnum141)8, gclass);
						this.method_89(gclass);
						this.gclass1076_0[i] = gclass;
						flag = true;
					}
					else if (!this.gclass1005_0.list_0[i].method_22() && this.gclass1005_0.list_0[i].bool_2)
					{
						int num = this.gclass572_0.gclass813_0.method_26((double)GClass1519.int_4);
						GClass1076 gclass2 = this.gclass1076_0[i];
						if (gclass2 != null && num - gclass2.int_0 > 300)
						{
							this.gclass902_0.method_17((GEnum142)0, (GEnum141)9, gclass2);
							this.gclass1095_0.method_19(gclass2, false);
							GClass1079 gclass3 = new GClass1079(this.gclass1095_0, gclass2.gstruct84_0, gclass2.int_0, false, false, false, false, 0);
							gclass3.int_1 = num;
							this.gclass902_0.method_17((GEnum142)0, (GEnum141)8, gclass3);
							this.method_89(gclass3);
							this.gclass1076_0[i] = null;
							flag = true;
						}
					}
				}
				if (flag)
				{
					this.gclass1095_0.method_0(true);
					this.gclass902_0.method_19(false, false);
				}
				return;
			}
		}
	}

	// Token: 0x06002D4B RID: 11595 RVA: 0x000227A7 File Offset: 0x000209A7
	private void method_89(GClass1056 gclass1056_4)
	{
		this.gclass1095_0.AddCircleReplacingContainingObject(gclass1056_4);
	}

	// Token: 0x06002D4C RID: 11596 RVA: 0x0011A7E4 File Offset: 0x001189E4
	private void method_90()
	{
		if (this.bool_24)
		{
			if (this.list_3.Count == 0)
			{
				return;
			}
			int num = this.list_3[0].int_2 - this.gclass572_0.gclass813_0.method_26((double)this.list_3[0].int_2);
			foreach (GClass631 gclass in this.list_3)
			{
				gclass.int_2 = this.gclass572_0.gclass813_0.method_25((double)(gclass.int_2 - num));
			}
			this.gclass572_0.gclass635_0.list_2.Sort();
			return;
		}
		else
		{
			if (this.list_1.Count == 0)
			{
				return;
			}
			int num2 = this.list_1[0].int_0 - this.gclass572_0.gclass813_0.method_26((double)this.list_1[0].int_0);
			if (this.list_1.Count == 1)
			{
				GClass1056 gclass2 = this.list_1[0];
				gclass2.int_0 = this.gclass572_0.gclass813_0.method_26((double)gclass2.int_0);
				gclass2.int_1 = this.gclass572_0.gclass813_0.method_26((double)gclass2.int_1);
			}
			else
			{
				foreach (GClass1056 gclass3 in this.list_1)
				{
					gclass3.int_0 = this.gclass572_0.gclass813_0.method_25((double)(gclass3.int_0 - num2));
					gclass3.int_1 = this.gclass572_0.gclass813_0.method_25((double)(gclass3.int_1 - num2));
				}
			}
			this.gclass1095_0.method_0(true);
			return;
		}
	}

	// Token: 0x06002D4D RID: 11597 RVA: 0x0011A9E0 File Offset: 0x00118BE0
	internal override void FlipHorizontally()
	{
		if (this.list_1.Count == 0)
		{
			return;
		}
		this.gclass902_0.method_18((GEnum142)0, null);
		this.gclass902_0.method_12((GEnum141)24, (GEnum140)1);
		this.gclass902_0.method_23<GClass1056>(this.list_1, false);
		foreach (GClass1056 gclass in this.list_1)
		{
			int num = this.gclass1005_0.method_48(gclass.gstruct84_0, false);
			num = this.int_10 - num - 1;
			gclass.gstruct84_0.X = (gclass.gstruct84_1.X = (float)this.gclass1005_0.list_0[num].method_6());
		}
		this.gclass902_0.method_19(false, false);
	}

	// Token: 0x06002D4E RID: 11598 RVA: 0x0011AAD0 File Offset: 0x00118CD0
	internal override void FlipVertically()
	{
		if (this.list_1.Count == 0)
		{
			return;
		}
		this.gclass902_0.method_18((GEnum142)0, null);
		this.gclass902_0.method_12((GEnum141)24, (GEnum140)2);
		this.gclass902_0.method_23<GClass1056>(this.list_1, false);
		int num = int.MaxValue;
		int num2 = int.MinValue;
		foreach (GClass1056 gclass in this.list_1)
		{
			if (gclass.int_0 < num)
			{
				num = gclass.int_0;
			}
			if (gclass.int_1 > num2)
			{
				num2 = gclass.int_1;
			}
		}
		foreach (GClass1056 gclass2 in this.list_1)
		{
			int num3 = num2 - (gclass2.int_0 - num);
			int num4 = num2 - (gclass2.int_1 - num);
			if (gclass2.HasObjectType(GEnum165.Hold))
			{
				gclass2.int_0 = num4;
				gclass2.int_1 = num3;
			}
			else
			{
				gclass2.int_0 = num3;
				gclass2.int_1 = num4;
			}
			int num5 = this.gclass572_0.gclass813_0.method_25((double)gclass2.int_0);
			int num6 = this.gclass572_0.gclass813_0.method_25((double)gclass2.int_1);
			if (Math.Abs(num5 - gclass2.int_0) == 1)
			{
				gclass2.int_0 = num5;
			}
			if (Math.Abs(num6 - gclass2.int_1) == 1)
			{
				gclass2.int_1 = num6;
			}
		}
		this.gclass902_0.method_19(false, false);
	}

	// Token: 0x06002D4F RID: 11599 RVA: 0x0011AC9C File Offset: 0x00118E9C
	internal override void DeleteSelection()
	{
		if (this.bool_24)
		{
			if (this.list_3.Count != 0)
			{
				this.gclass902_0.method_16<GClass631>((GEnum142)2, (GEnum141)9, this.list_3);
				this.list_3.ForEach(delegate(GClass631 gclass631_1)
				{
					this.gclass572_0.gclass635_0.method_7(gclass631_1);
				});
				this.ClearSelection();
				this.gclass902_0.method_19(false, false);
				return;
			}
		}
		else
		{
			base.DeleteSelection();
		}
	}

	// Token: 0x06002D50 RID: 11600 RVA: 0x000227B5 File Offset: 0x000209B5
	private void method_91(GClass631 gclass631_1)
	{
		gclass631_1.int_2 += (int)this.gclass572_0.double_0;
	}

	// Token: 0x06002D51 RID: 11601 RVA: 0x000227D0 File Offset: 0x000209D0
	private void method_92(GClass631 gclass631_1)
	{
		gclass631_1.int_2 -= (int)this.gclass572_0.double_0;
	}

	// Token: 0x06002D52 RID: 11602 RVA: 0x000227EB File Offset: 0x000209EB
	internal override bool HandleAltWheelUp()
	{
		if (!GClass1595.bool_0)
		{
			return false;
		}
		if (this.genum130_0 == (GClass808.GEnum130)4)
		{
			base.method_62((GClass808.GEnum130)1);
			return true;
		}
		return base.HandleAltWheelUp();
	}

	// Token: 0x06002D53 RID: 11603 RVA: 0x0011AD04 File Offset: 0x00118F04
	internal override bool HandleAltWheelDown()
	{
		if (!GClass1595.bool_0)
		{
			return false;
		}
		GClass808.GEnum130 genum130_ = this.genum130_0;
		if (genum130_ != (GClass808.GEnum130)1)
		{
			return genum130_ == (GClass808.GEnum130)4 || base.HandleAltWheelDown();
		}
		base.method_62((GClass808.GEnum130)4);
		return true;
	}

	// Token: 0x06002D54 RID: 11604 RVA: 0x0011AD3C File Offset: 0x00118F3C
	internal override bool HandleKey(GEnum104 genum104_0, bool bool_25)
	{
		GClass810.GClass817 gclass = new GClass810.GClass817();
		gclass.genum104_0 = genum104_0;
		gclass.gclass810_0 = this;
		GClass1338.smethod_8(gclass.genum104_0, GEnum190.Editor);
		if (this.gclass572_0.bool_5 && GClass1519.genum277_0 == (GEnum277)1 && this.gclass1005_0.list_0.Find(new Predicate<GClass996>(gclass.method_0)) != null)
		{
			return true;
		}
		if (GClass1595.bool_0 && bool_25)
		{
			if (this.bool_24)
			{
				if (this.list_3.Count > 0)
				{
					GEnum104 genum104_ = gclass.genum104_0;
					if (genum104_ == GEnum104.Up)
					{
						this.method_93(true);
						return true;
					}
					if (genum104_ == GEnum104.Down)
					{
						this.method_93(false);
						return true;
					}
				}
			}
			else if (this.list_1.Count > 0)
			{
				switch (gclass.genum104_0)
				{
				case GEnum104.Left:
					this.method_94(-1, 0);
					return true;
				case GEnum104.Up:
					this.method_94(0, 1);
					return true;
				case GEnum104.Right:
					this.method_94(1, 0);
					return true;
				case GEnum104.Down:
					this.method_94(0, -1);
					return true;
				}
			}
		}
		else if (gclass.genum104_0 == GEnum104.Tab)
		{
			if (GClass1595.bool_1)
			{
				return false;
			}
			this.bool_24 = !this.bool_24;
			if (this.bool_24)
			{
				this.gclass1056_1 = null;
			}
			else
			{
				this.gclass631_0 = null;
			}
			this.gclass1405_0.list_2.ForEach(new Action<GClass1357>(gclass.method_1));
			return true;
		}
		return base.HandleKey(gclass.genum104_0, bool_25);
	}

	// Token: 0x06002D55 RID: 11605 RVA: 0x0011AEB0 File Offset: 0x001190B0
	private void method_93(bool bool_25)
	{
		if (this.list_3.Count != 0)
		{
			this.gclass902_0.method_16<GClass631>((GEnum142)2, (GEnum141)0, this.list_3);
			if (bool_25)
			{
				this.list_3.ForEach(new Action<GClass631>(this.method_91));
			}
			else
			{
				this.list_3.ForEach(new Action<GClass631>(this.method_92));
			}
			this.method_90();
			this.gclass902_0.method_19(false, false);
		}
	}

	// Token: 0x06002D56 RID: 11606 RVA: 0x0011AF24 File Offset: 0x00119124
	private void method_94(int int_21, int int_22)
	{
		if (this.list_1.Count == 0)
		{
			return;
		}
		this.gclass902_0.method_18((GEnum142)0, new bool?(true));
		this.gclass902_0.method_12((GEnum141)1, (GEnum140)256);
		this.gclass902_0.method_12((GEnum141)0, (GEnum140)2304);
		this.gclass902_0.method_23<GClass1056>(this.list_1, false);
		foreach (GClass1056 gclass in this.list_1)
		{
			if (int_21 != 0)
			{
				int num = this.gclass1005_0.method_48(gclass.gstruct84_0, false);
				num += int_21;
				num = Math.Min(this.int_10 - 1, Math.Max(0, num));
				gclass.gstruct84_0.X = (gclass.gstruct84_1.X = (float)this.gclass1005_0.list_0[num].method_6());
			}
			if (int_22 != 0)
			{
				double num2 = GClass1519.smethod_87((double)gclass.int_0, false) / (double)this.gclass572_0.method_87();
				gclass.int_0 += (int)num2 * int_22;
				gclass.int_1 += (int)num2 * int_22;
			}
		}
		this.method_90();
		this.gclass902_0.method_3(false);
		this.gclass902_0.method_19(false, false);
	}

	// Token: 0x06002D57 RID: 11607 RVA: 0x0002280E File Offset: 0x00020A0E
	internal override bool HandleEscape()
	{
		if (!this.bool_24)
		{
			return base.HandleEscape();
		}
		if (this.list_3.Count > 0)
		{
			this.ClearSelection();
			return false;
		}
		return true;
	}

	// Token: 0x06002D58 RID: 11608 RVA: 0x00022836 File Offset: 0x00020A36
	private float method_95(int int_21)
	{
		if (int_21 >= this.gclass1005_0.list_0.Count)
		{
			return -1f;
		}
		return (float)this.int_6 + ((float)(int_21 + 1) * this.method_82() - this.method_82() / 2f);
	}

	// Token: 0x06002D59 RID: 11609 RVA: 0x00022871 File Offset: 0x00020A71
	private int method_96()
	{
		return this.method_97(this.gstruct84_7.X);
	}

	// Token: 0x06002D5A RID: 11610 RVA: 0x0011B08C File Offset: 0x0011928C
	private int method_97(float float_5)
	{
		float num = (float)this.int_6;
		if (float_5 >= num)
		{
			for (int i = 0; i < this.gclass1005_0.list_0.Count; i++)
			{
				num += this.method_82();
				if (float_5 <= num)
				{
					return i;
				}
			}
		}
		return -1;
	}

	// Token: 0x06002D5B RID: 11611 RVA: 0x0011B0D4 File Offset: 0x001192D4
	private GClass1360 method_98()
	{
		for (int i = 0; i < this.gclass1405_2.list_2.Count; i++)
		{
			GClass1360 gclass = this.gclass1405_2.list_2[i] as GClass1360;
			if (gclass.gstruct182_0.method_4(GClass1328.gstruct84_0.X, GClass1328.gstruct84_0.Y) && gclass.object_0 != null)
			{
				return gclass;
			}
		}
		return null;
	}

	// Token: 0x06002D5C RID: 11612 RVA: 0x0011B140 File Offset: 0x00119340
	private GClass1056 method_99()
	{
		GClass1360 gclass = this.method_98();
		if (gclass == null)
		{
			return null;
		}
		return gclass.object_0 as GClass1056;
	}

	// Token: 0x06002D5D RID: 11613 RVA: 0x0011B164 File Offset: 0x00119364
	private GClass631 method_100()
	{
		GClass1360 gclass = this.method_98();
		if (gclass != null)
		{
			if (gclass.int_0 == -10010)
			{
				return gclass.object_0 as GClass631;
			}
		}
		return null;
	}

	// Token: 0x06002D5E RID: 11614 RVA: 0x0011B198 File Offset: 0x00119398
	internal override bool HandleClick()
	{
		if (!this.IsInputEnabled())
		{
			return false;
		}
		bool flag = GClass1328.genum103_5 == GEnum103.Pressed;
		if (this.gclass1095_1 != null && !this.bool_22)
		{
			this.ClearSelection();
			if (this.gclass1056_1 != null)
			{
				if (this.gclass1056_3 != null)
				{
					this.gclass1056_3.method_3(false);
				}
				this.gclass1056_3 = this.gclass1056_1;
				this.gclass1056_3.method_3(true);
				return true;
			}
		}
		if (!flag)
		{
			if (GClass808.dictionary_0[GEnum139.NoteLock] && GClass1595.bool_0 && GClass1595.bool_2 && this.gclass1056_1 != null)
			{
				base.method_42(this.gclass1056_1);
				return true;
			}
			if (GClass1595.bool_1)
			{
				bool flag2 = false;
				if (this.bool_24)
				{
					if (this.list_3.Count > 0)
					{
						flag2 = true;
					}
					else if (this.gclass631_0 != null)
					{
						this.method_110(this.gclass631_0);
						flag2 = true;
					}
				}
				else
				{
					if (this.list_1.Count > 0)
					{
						flag2 = true;
					}
					if (this.gclass1056_1 != null)
					{
						this.SelectObject(this.gclass1056_1);
						flag2 = true;
					}
				}
				if (flag2)
				{
					this.gclass572_0.method_36();
				}
				return true;
			}
			if (this.bool_24)
			{
				if (this.gclass631_0 != null)
				{
					if (!this.gclass631_0.bool_3)
					{
						if (!GClass1595.bool_0)
						{
							this.ClearSelection();
						}
						this.method_110(this.gclass631_0);
					}
					else if (this.gclass631_0.bool_3 && GClass1595.bool_0 && this.list_3.Count > 1)
					{
						this.method_111(this.gclass631_0);
						this.gclass631_0.bool_3 = false;
						this.list_3.Remove(this.gclass631_0);
					}
				}
				else if (!this.gclass572_0.bool_11 && !this.bool_23)
				{
					this.ClearSelection();
				}
				return true;
			}
			int index = (int)((this.gstruct84_7.X - (float)this.int_6) / this.method_82());
			switch (this.genum130_0)
			{
			case (GClass808.GEnum130)0:
			{
				GClass1360 gclass = this.method_98();
				if (gclass != null)
				{
					GClass1056 gclass2 = (GClass1056)gclass.object_0;
					int int_ = gclass.int_0;
					if (GClass1595.bool_2)
					{
						if (GClass808.dictionary_0[GEnum139.NoteLock])
						{
							if (GClass1595.bool_0)
							{
								base.method_42(gclass2);
							}
							return true;
						}
						if (gclass2.HasObjectType(GEnum165.Normal) && int_ == gclass2.int_0)
						{
							this.ClearSelection();
							this.gclass902_0.method_17((GEnum142)0, (GEnum141)9, gclass2);
							this.gclass1095_0.method_19(gclass2, false);
							GClass1079 gclass3 = new GClass1079(this.gclass1095_0, gclass2.gstruct84_0, gclass2.int_0, false, gclass2.genum223_0, 0)
							{
								int_1 = gclass2.int_0,
								genum225_0 = gclass2.genum225_0,
								genum225_1 = gclass2.genum225_1,
								genum224_0 = gclass2.genum224_0,
								string_1 = gclass2.string_1,
								int_11 = gclass2.int_11,
								int_12 = gclass2.int_12,
								bool_9 = true
							};
							this.gclass902_0.method_12((GEnum141)8, (GEnum140)0);
							this.gclass902_0.method_22(gclass3, false);
							this.method_89(gclass3);
							this.gclass1079_0 = gclass3;
							this.gclass902_0.method_19(false, false);
						}
					}
					if (!gclass2.HasObjectType(GEnum165.Normal) && int_ == gclass2.int_1)
					{
						this.ClearSelection();
						GClass1079 gclass4 = (GClass1079)gclass2;
						this.gclass902_0.method_17((GEnum142)0, (GEnum141)7, gclass4);
						gclass4.bool_9 = true;
						this.gclass1079_0 = gclass4;
						return true;
					}
				}
				if (this.gclass1056_1 != null)
				{
					if (!this.gclass1056_1.method_2())
					{
						if (!GClass1595.bool_0)
						{
							this.ClearSelection();
						}
						this.SelectObject(this.gclass1056_1);
					}
					else if (this.gclass1056_1.method_2() && GClass1595.bool_0 && this.list_1.Count > 1)
					{
						base.method_19(this.gclass1056_1);
					}
				}
				else if (!this.gclass572_0.bool_11 && !this.bool_23)
				{
					this.ClearSelection();
				}
				return true;
			}
			case (GClass808.GEnum130)1:
				if (this.bool_22)
				{
					this.ClearSelection();
					int num = this.method_114(this.gstruct84_7.Y);
					num = this.gclass572_0.gclass813_0.method_26((double)num);
					GClass1076 gclass5 = new GClass1076(this.gclass1095_0, new GStruct84((float)this.gclass1005_0.list_0[index].method_6(), 192f), num, false, false, false, false, 0);
					this.gclass902_0.method_17((GEnum142)0, (GEnum141)8, gclass5);
					this.method_89(gclass5);
					this.gclass1095_0.method_0(true);
					this.gclass902_0.method_19(false, false);
				}
				return true;
			case (GClass808.GEnum130)4:
				if (this.bool_22)
				{
					this.ClearSelection();
					int num2 = this.method_114(this.gstruct84_7.Y);
					num2 = this.gclass572_0.gclass813_0.method_26((double)num2);
					GClass1079 gclass6 = new GClass1079(this.gclass1095_0, new GStruct84((float)this.gclass1005_0.list_0[index].method_6(), 192f), num2, false, false, false, false, 0);
					gclass6.bool_9 = true;
					this.gclass902_0.method_17((GEnum142)0, (GEnum141)8, gclass6);
					this.method_89(gclass6);
					this.gclass1095_0.method_0(true);
					this.gclass1079_0 = gclass6;
					this.gclass902_0.method_19(false, false);
				}
				return true;
			}
		}
		else
		{
			if (this.bool_24)
			{
				if (this.gclass631_0 != null)
				{
					if (this.gclass631_0.bool_3)
					{
						this.DeleteSelection();
					}
					else
					{
						this.gclass902_0.method_17((GEnum142)2, (GEnum141)9, this.gclass631_0);
						this.list_3.Remove(this.gclass631_0);
						this.gclass572_0.gclass635_0.method_7(this.gclass631_0);
						this.gclass902_0.method_19(false, false);
					}
					this.gclass631_0 = null;
				}
				return true;
			}
			if (this.gclass1056_1 != null)
			{
				if (this.gclass1056_1.method_2())
				{
					this.DeleteSelection();
				}
				else
				{
					this.gclass902_0.method_17((GEnum142)0, (GEnum141)9, this.gclass1056_1);
					this.gclass1095_0.method_19(this.gclass1056_1, false);
					this.gclass902_0.method_19(false, false);
				}
				this.gclass1056_1 = null;
				return true;
			}
		}
		return true;
	}

	// Token: 0x06002D5F RID: 11615 RVA: 0x0011B7C8 File Offset: 0x001199C8
	private bool method_101()
	{
		return this.gstruct84_7.X > (float)this.int_6 && this.gstruct84_7.X < this.float_0 && this.gstruct84_7.Y > (float)this.int_7 && this.gstruct84_7.Y < (float)this.int_8;
	}

	// Token: 0x06002D60 RID: 11616 RVA: 0x0011B828 File Offset: 0x00119A28
	internal override bool HandleRelease()
	{
		if (this.gclass1079_0 != null)
		{
			this.gclass1079_0.bool_9 = false;
			this.gclass1079_0.int_1 = this.gclass572_0.gclass813_0.method_26((double)this.gclass1079_0.int_1);
			this.gclass1079_0.int_0 = this.gclass572_0.gclass813_0.method_26((double)this.gclass1079_0.int_0);
			if (this.gclass1079_0.int_1 == this.gclass1079_0.int_0)
			{
				this.gclass902_0.method_14((GEnum142)0, (GEnum141)9, null);
				this.gclass902_0.method_22(this.gclass1079_0, false);
				this.gclass1095_0.method_19(this.gclass1079_0, false);
				GClass1076 gclass = (GClass1076)this.gclass1079_0.method_8();
				this.gclass902_0.method_12((GEnum141)8, (GEnum140)0);
				this.gclass902_0.method_22(gclass, false);
				this.gclass1095_0.AddCircleReplacingContainingObject(gclass);
			}
			this.gclass1079_0 = null;
			this.gclass902_0.method_19(false, false);
		}
		return false;
	}

	// Token: 0x06002D61 RID: 11617 RVA: 0x0011B93C File Offset: 0x00119B3C
	internal override bool HandleDoubleClick()
	{
		if (!this.IsInputEnabled())
		{
			return false;
		}
		if (this.bool_24)
		{
			if (this.gclass631_0 == null)
			{
				return false;
			}
			GClass631 gclass = this.gclass631_0;
			if (GClass1595.bool_0)
			{
				GClass1076 gclass2 = new GClass1076(this.gclass1095_0, new GStruct84((float)this.gclass1005_0.list_0[0].method_6(), 192f), this.gclass572_0.gclass813_0.method_26((double)gclass.int_2), false, false, false, false, 0)
				{
					string_1 = gclass.string_0,
					int_12 = gclass.int_3,
					int_11 = gclass.int_4
				};
				this.gclass902_0.method_17((GEnum142)0, (GEnum141)8, gclass2);
				this.gclass902_0.method_17((GEnum142)2, (GEnum141)9, gclass);
				this.method_89(gclass2);
				this.gclass1095_0.method_0(true);
				this.gclass572_0.gclass635_0.method_7(gclass);
				this.gclass902_0.method_19(false, false);
			}
			else
			{
				GClass1519.smethod_27(gclass.string_0, 1f, (GEnum199)7);
			}
			return true;
		}
		else
		{
			if (this.gclass1056_1 == null)
			{
				return false;
			}
			GClass1056 gclass1056_ = this.gclass1056_1;
			if (this.bool_22)
			{
				if (GClass1595.bool_0 && !string.IsNullOrEmpty(gclass1056_.string_1))
				{
					GClass631 gclass3 = new GClass631(gclass1056_.int_11, gclass1056_.string_1, gclass1056_.int_0, GEnum120.Background, gclass1056_.int_12);
					if (gclass3.int_3 == 0)
					{
						gclass3.int_3 = 70;
					}
					this.gclass902_0.method_17((GEnum142)0, (GEnum141)9, gclass1056_);
					this.gclass902_0.method_17((GEnum142)2, (GEnum141)8, gclass3);
					this.gclass572_0.gclass635_0.method_4(gclass3);
					this.gclass1095_0.method_19(gclass1056_, true);
					this.gclass902_0.method_19(false, false);
				}
				else
				{
					gclass1056_.PlayHitSound();
				}
			}
			else
			{
				GClass1056 gclass4 = gclass1056_.Clone();
				gclass4.method_3(false);
				this.gclass902_0.method_17((GEnum142)0, (GEnum141)8, gclass4);
				this.method_89(gclass4);
				this.gclass902_0.method_19(false, false);
			}
			return true;
		}
	}

	// Token: 0x06002D62 RID: 11618 RVA: 0x0011BB34 File Offset: 0x00119D34
	private void method_102(out int int_21, out int int_22)
	{
		int_21 = -1;
		int_22 = -1;
		foreach (GClass1056 gclass in this.list_1)
		{
			int num = this.gclass1005_0.method_48(gclass.gstruct84_0, false);
			if (int_21 == -1)
			{
				int_21 = num;
				int_22 = num;
			}
			else if (num <= int_21)
			{
				int_21 = num;
			}
			else if (num >= int_22)
			{
				int_22 = num;
			}
		}
	}

	// Token: 0x06002D63 RID: 11619 RVA: 0x0011BBBC File Offset: 0x00119DBC
	private bool method_103(GClass1056 gclass1056_4, int int_21, int int_22)
	{
		int num = this.gclass1005_0.method_48(gclass1056_4.gstruct84_0, false);
		return num >= int_21 && num <= int_22;
	}

	// Token: 0x06002D64 RID: 11620 RVA: 0x00022884 File Offset: 0x00020A84
	private bool method_104(float float_5, float float_6)
	{
		return (float_5 > (float)this.int_6 || float_6 > (float)this.int_6) && (float_5 < this.float_0 || float_6 < this.float_0);
	}

	// Token: 0x06002D65 RID: 11621 RVA: 0x000228B0 File Offset: 0x00020AB0
	private float method_105(float float_5)
	{
		return float_5 * GClass1187.gclass1433_0.method_2();
	}

	// Token: 0x06002D66 RID: 11622 RVA: 0x000228BE File Offset: 0x00020ABE
	private GStruct84 method_106(GStruct84 gstruct84_8)
	{
		return gstruct84_8 / GClass1187.gclass1433_0.method_2();
	}

	// Token: 0x06002D67 RID: 11623 RVA: 0x0011BBEC File Offset: 0x00119DEC
	private void method_107()
	{
		GClass810.GClass818 gclass = new GClass810.GClass818();
		gclass.gclass810_0 = this;
		this.gstruct84_1 = GClass1328.gstruct84_0;
		GStruct182 gstruct182_ = new GStruct182(Math.Min(this.gstruct84_0.X, this.gstruct84_1.X), Math.Min(this.gstruct84_0.Y, this.gstruct84_1.Y), Math.Abs(this.gstruct84_1.X - this.gstruct84_0.X), Math.Abs(this.gstruct84_1.Y - this.gstruct84_0.Y));
		GStruct84 gstruct = this.method_106(this.gstruct84_0);
		GStruct84 gstruct2 = this.method_106(this.gstruct84_1);
		if (gstruct.X > (float)this.int_5 && gstruct.X < (float)(this.int_5 + 60) && gstruct2.X > (float)this.int_5 && gstruct2.X < (float)(this.int_5 + 60))
		{
			int val = (int)(((float)this.int_8 - gstruct.Y) / (float)this.int_9 * (float)GClass1519.smethod_8());
			int val2 = (int)(((float)this.int_8 - gstruct2.Y) / (float)this.int_9 * (float)GClass1519.smethod_8());
			gclass.int_0 = Math.Min(val, val2);
			gclass.int_1 = Math.Max(val, val2);
			if (this.gclass572_0.genum133_0 == (GEnum133)2)
			{
				this.gclass1095_0.list_3.ForEach(new Action<GClass1056>(gclass.method_0));
			}
			GClass1519.smethod_3(val2, false, false);
			return;
		}
		if (this.gclass572_0.genum133_0 != (GEnum133)2)
		{
			return;
		}
		int num = this.int_12;
		int num2 = this.method_114(this.gstruct84_7.Y);
		if ((num2 > this.int_13 && num2 < this.int_14) || (num2 < this.int_12 && num2 > this.int_14))
		{
			this.int_14 = num2;
		}
		bool flag = false;
		if (!this.bool_24)
		{
			flag = base.method_57(num2, this.int_12, this.int_13);
			this.method_112();
		}
		if (num != this.int_12)
		{
			this.gstruct84_0.Y = this.method_105(GClass1614.smethod_18(this.method_113(this.int_14), (float)this.int_7, (float)this.int_8));
		}
		this.gstruct84_1.Y = this.method_105(GClass1614.smethod_18(gstruct2.Y, (float)this.int_7, (float)this.int_8));
		int val3 = this.method_114(this.gstruct84_7.Y);
		if (this.gstruct84_7.Y > (float)this.int_8)
		{
			val3 = this.int_12;
		}
		else if (this.gstruct84_7.Y < (float)this.int_7)
		{
			val3 = this.int_13;
		}
		float num3 = Math.Min(gstruct.X, gstruct2.X);
		float num4 = Math.Max(gstruct.X, gstruct2.X);
		if (!flag && this.gstruct84_6 == this.gstruct84_7)
		{
			return;
		}
		this.ClearSelection();
		if (!this.method_104(num3, num4))
		{
			return;
		}
		if (this.int_14 >= this.int_12 && this.int_14 <= this.int_13)
		{
			this.method_108(gstruct182_);
			return;
		}
		num3 = Math.Max(num3, (float)this.int_6);
		num4 = Math.Min(num4, this.float_0);
		int num5 = Math.Min(this.int_14, val3);
		int num6 = Math.Max(this.int_14, val3);
		if (this.bool_24)
		{
			float num7 = (float)this.int_6;
			int num8 = 0;
			while (num7 < num3)
			{
				num7 += this.float_3;
				num8++;
			}
			int num9 = num8;
			while (num7 < num4)
			{
				num7 += this.float_3;
				num9++;
			}
			num7 = (float)this.int_6 + this.float_3 * (float)num8 + this.float_3 / 2f;
			if (num3 > num7)
			{
				num8++;
			}
			num7 = (float)this.int_6 + this.float_3 * (float)num9 + this.float_3 / 2f;
			if (num4 < num7)
			{
				num9--;
			}
			if (num8 > num9 || num9 < 0)
			{
				return;
			}
			int i = this.gclass1095_0.gclass635_0.list_2.BinarySearch(new GClass631(num5));
			if (i < 0)
			{
				i = ~i;
			}
			int count = this.gclass1095_0.gclass635_0.list_2.Count;
			if (i >= count)
			{
				return;
			}
			GClass631 gclass2 = this.gclass1095_0.gclass635_0.list_2[i];
			int int_ = gclass2.int_2;
			int num10 = 0;
			while (i < count)
			{
				gclass2 = this.gclass1095_0.gclass635_0.list_2[i];
				if (gclass2.int_2 > num6)
				{
					break;
				}
				if (gclass2.int_2 == int_)
				{
					if (num10 >= num8 && num10 <= num9)
					{
						this.method_110(gclass2);
					}
					num10++;
				}
				else
				{
					num10 = 0;
					int_ = gclass2.int_2;
				}
				i++;
			}
			return;
		}
		else
		{
			int num8 = this.method_97(num3);
			int num9 = this.method_97(num4);
			if (num3 > this.method_95(num8))
			{
				num8++;
			}
			if (num4 < this.method_95(num9))
			{
				num9--;
			}
			if (num8 > num9 || num8 == this.gclass1005_0.list_0.Count || num9 < 0)
			{
				return;
			}
			int i = this.gclass1095_0.list_3.BinarySearch(new GClass1082(this.gclass1095_0, num5));
			if (i < 0)
			{
				i = ~i;
			}
			if (i >= this.gclass1095_0.int_18)
			{
				return;
			}
			while (i < this.gclass1095_0.int_18)
			{
				GClass1056 gclass3 = this.gclass1095_0.list_3[i];
				if (gclass3.int_0 > num6)
				{
					break;
				}
				if ((gclass3.int_0 >= num5 || (gclass3.int_1 >= num5 && gclass3.int_1 <= num6)) && this.method_103(gclass3, num8, num9))
				{
					this.SelectObject(gclass3);
				}
				i++;
			}
			return;
		}
	}

	// Token: 0x06002D68 RID: 11624 RVA: 0x0011C1F8 File Offset: 0x0011A3F8
	private void method_108(GStruct182 gstruct182_0)
	{
		foreach (GClass1357 gclass in this.gclass1405_2.list_2)
		{
			GClass1360 gclass2 = (GClass1360)gclass;
			if (gclass2.object_0 != null && gstruct182_0.method_8(gclass2.gstruct182_0))
			{
				if (this.bool_24)
				{
					this.method_110((GClass631)gclass2.object_0);
				}
				else
				{
					this.SelectObject((GClass1056)gclass2.object_0);
				}
			}
		}
	}

	// Token: 0x06002D69 RID: 11625 RVA: 0x0011C294 File Offset: 0x0011A494
	internal void method_109()
	{
		GEnum225 genum = GEnum225.None;
		GEnum225 genum2 = GEnum225.None;
		bool flag2;
		bool flag3;
		bool flag4;
		if (!this.bool_24 && this.list_1.Count != 0)
		{
			genum = this.list_1[0].genum225_0;
			genum2 = this.list_1[0].genum225_1;
			bool flag = true;
			flag2 = true;
			flag3 = true;
			flag4 = flag;
			bool flag5 = true;
			bool flag6 = true;
			using (List<GClass1056>.Enumerator enumerator = this.list_1.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					GClass1056 gclass = enumerator.Current;
					if (flag5 && genum != gclass.genum225_0)
					{
						genum = GEnum225.None;
						flag5 = false;
					}
					if (flag6 && genum2 != gclass.genum225_1)
					{
						genum2 = GEnum225.None;
						flag6 = false;
					}
					flag3 &= gclass.HasWhistle();
					flag4 &= gclass.HasFinish();
					flag2 &= gclass.HasClap();
				}
				goto IL_CF;
			}
		}
		bool flag7 = false;
		flag2 = false;
		flag4 = false;
		flag3 = flag7;
		IL_CF:
		base.method_30(GEnum139.Whistle, flag3);
		base.method_30(GEnum139.Finish, flag4);
		base.method_30(GEnum139.Clap, flag2);
		if (genum != (GEnum225)this.gclass1376_0.object_0)
		{
			this.gclass1376_0.method_17(genum, true);
		}
		if (genum2 != (GEnum225)this.gclass1376_1.object_0)
		{
			this.gclass1376_1.method_17(genum2, true);
		}
	}

	// Token: 0x06002D6A RID: 11626 RVA: 0x000228D0 File Offset: 0x00020AD0
	internal override void SelectObjects(GClass1055[] gclass1055_0)
	{
		base.SelectObjects(gclass1055_0);
	}

	// Token: 0x06002D6B RID: 11627 RVA: 0x0011C3E8 File Offset: 0x0011A5E8
	internal override void SelectObject(GClass1056 gclass1056_4)
	{
		if (!this.list_1.Contains(gclass1056_4))
		{
			this.list_1.Add(gclass1056_4);
			gclass1056_4.method_3(true);
			this.gclass1367_5.SetText(gclass1056_4.string_1 + "\n");
			this.gclass1367_5.string_0 = gclass1056_4.string_1;
			if (gclass1056_4.int_12 != 0)
			{
				GClass1367 gclass1367_ = this.gclass1367_5;
				string text = gclass1367_.GetText();
				int num = gclass1056_4.int_12;
				gclass1367_.SetText(text + num.ToString() + "%");
			}
			this.bool_16 = true;
		}
	}

	// Token: 0x06002D6C RID: 11628 RVA: 0x0011C480 File Offset: 0x0011A680
	internal void method_110(GClass631 gclass631_1)
	{
		if (!this.list_3.Contains(gclass631_1))
		{
			this.list_3.Add(gclass631_1);
			gclass631_1.bool_3 = true;
			this.gclass1367_5.SetText(this.method_84(gclass631_1.string_0) + "\n");
			this.gclass1367_5.string_0 = this.method_84(gclass631_1.string_0);
			if (gclass631_1.int_3 != 0)
			{
				GClass1367 gclass1367_ = this.gclass1367_5;
				gclass1367_.SetText(gclass1367_.GetText() + gclass631_1.int_3.ToString() + "%");
			}
			this.bool_16 = true;
		}
	}

	// Token: 0x06002D6D RID: 11629 RVA: 0x000228D9 File Offset: 0x00020AD9
	internal void method_111(GClass631 gclass631_1)
	{
		if (gclass631_1.bool_3)
		{
			gclass631_1.bool_3 = false;
			this.list_3.Remove(gclass631_1);
			this.bool_16 = true;
		}
	}

	// Token: 0x06002D6E RID: 11630 RVA: 0x0011C520 File Offset: 0x0011A720
	internal override void SelectAll()
	{
		this.ClearSelection();
		if (this.bool_24)
		{
			foreach (GClass631 gclass631_ in this.gclass572_0.gclass635_0.list_2)
			{
				this.method_110(gclass631_);
			}
			return;
		}
		foreach (GClass1056 gclass in this.gclass1095_0.list_3)
		{
			this.SelectObject(gclass);
		}
	}

	// Token: 0x06002D6F RID: 11631 RVA: 0x0011C5D8 File Offset: 0x0011A7D8
	internal override void ClearSelection()
	{
		if (this.bool_24)
		{
			if (this.list_3.Count == 0)
			{
				return;
			}
			for (int i = 0; i < this.list_3.Count; i++)
			{
				this.list_3[i].bool_3 = false;
			}
			this.list_3.Clear();
			this.bool_16 = true;
		}
		else
		{
			if (this.list_1.Count == 0)
			{
				return;
			}
			for (int j = 0; j < this.list_1.Count; j++)
			{
				this.list_1[j].method_3(false);
			}
			this.list_1.Clear();
			this.bool_16 = true;
		}
		if (this.gclass1056_3 != null)
		{
			this.gclass1056_3.method_3(false);
		}
		this.gclass1056_3 = null;
		this.gclass1367_5.SetText(string.Empty);
		this.gclass1367_5.string_0 = string.Empty;
	}

	// Token: 0x06002D70 RID: 11632 RVA: 0x000228FE File Offset: 0x00020AFE
	private void method_112()
	{
		this.int_12 = GClass1519.int_4 - this.gclass572_0.int_4 / 12;
		this.int_13 = GClass1519.int_4 + this.gclass572_0.int_4 / 3;
	}

	// Token: 0x06002D71 RID: 11633 RVA: 0x00006E54 File Offset: 0x00005054
	protected override void UpdateInfoText()
	{
	}

	// Token: 0x06002D72 RID: 11634 RVA: 0x00022933 File Offset: 0x00020B33
	protected override float MeasureDistance(GStruct84 gstruct84_8, GStruct84 gstruct84_9)
	{
		return 0f;
	}

	// Token: 0x06002D73 RID: 11635 RVA: 0x0002293A File Offset: 0x00020B3A
	private float method_113(int int_21)
	{
		return (float)this.int_8 - (float)((int_21 - this.int_12) * this.int_9) / (float)(this.int_13 - this.int_12);
	}

	// Token: 0x06002D74 RID: 11636 RVA: 0x00022963 File Offset: 0x00020B63
	private int method_114(float float_5)
	{
		return (int)((float)(this.int_13 - this.int_12) * ((float)this.int_8 - float_5) * 1f / (float)this.int_9 + (float)this.int_12);
	}

	// Token: 0x06002D75 RID: 11637 RVA: 0x0011C6BC File Offset: 0x0011A8BC
	internal override void DrawTimelineOverlay()
	{
		this.method_112();
		this.int_11 = GClass1519.int_4;
		this.float_1 = this.gclass572_0.method_89();
		this.gclass1405_2.method_14(true);
		this.method_117();
		if (this.bool_24)
		{
			List<GClass631> list_ = this.gclass572_0.gclass635_0.list_2;
			this.int_20 = -1;
			for (int i = 0; i < list_.Count; i++)
			{
				GClass631 gclass = list_[i];
				if (gclass.int_2 >= this.int_12 && gclass.int_2 <= this.int_13)
				{
					this.method_115(gclass, gclass.int_2);
				}
			}
		}
		else
		{
			int num = 100;
			int[] array = new int[100];
			int num2 = (int)Math.Ceiling((double)GClass1519.smethod_8() / (double)100f);
			for (int j = 0; j < this.gclass1095_0.list_3.Count; j++)
			{
				GClass1056 gclass2 = this.gclass1095_0.list_3[j];
				int num3 = gclass2.int_0 / num2;
				int num4 = gclass2.int_1 / num2;
				if (num3 >= 0 && num3 < num)
				{
					array[num3]++;
					if (num3 != num4)
					{
						while (++num3 <= num4 && num3 < num)
						{
							array[num3]++;
						}
					}
					if (gclass2.int_1 >= this.int_12 && gclass2.int_0 <= this.int_13)
					{
						this.method_116(gclass2, this.int_10, 0f, this.gclass572_0.bool_6);
					}
				}
			}
			double num5 = (double)(60000f / GClass1507.smethod_4().method_84().Z / 2f);
			int num6 = (int)((double)num2 / num5 * (double)this.int_10 * 0.6000000238418579);
			for (int k = 0; k < num; k++)
			{
				if (array[k] != 0)
				{
					GStruct88 gstruct88_ = new GStruct88(247, 236, 0);
					if (array[k] > num6)
					{
						gstruct88_ = new GStruct88(250, 170, 212);
					}
					GClass1360 gclass3 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.BottomLeft, (GEnum263)0, new GStruct84((float)this.int_5, (float)this.int_8 - (float)this.int_9 / (float)num * (float)k), 0.93f, true, gstruct88_, null);
					gclass3.gstruct84_2 = new GStruct84(60f / (float)num6 * (float)Math.Min(num6, array[k]), (float)this.int_9 / (float)num - 1f) * 1.6f;
					this.gclass1405_2.method_11(gclass3);
				}
			}
		}
		if (this.gclass1095_1 != null)
		{
			for (int l = 0; l < this.gclass1095_1.list_3.Count; l++)
			{
				GClass1056 gclass4 = this.gclass1095_1.list_3[l];
				if (gclass4.int_1 >= this.int_12)
				{
					if (gclass4.int_0 > this.int_13)
					{
						break;
					}
					this.method_116(gclass4, (int)Math.Round((double)this.gclass1095_1.gclass1051_0.float_1), (float)this.int_10 * this.method_82() + this.method_82(), this.gclass572_0.bool_6);
				}
			}
		}
		float num7 = (float)this.int_8 - (float)this.int_12 / (float)GClass1519.smethod_8() * (float)this.int_9;
		float num8 = (float)this.int_8 - (float)this.int_13 / (float)GClass1519.smethod_8() * (float)this.int_9;
		this.gclass1360_5.gstruct84_1.Y = num7;
		this.gclass1360_5.gstruct84_2.Y = num7 - num8;
	}

	// Token: 0x06002D76 RID: 11638 RVA: 0x0011CA68 File Offset: 0x0011AC68
	private void method_115(GClass631 gclass631_1, int int_21)
	{
		if (int_21 != this.int_20)
		{
			this.float_4 = (float)this.int_6;
		}
		else
		{
			this.float_4 += (float)this.int_10 * this.method_82() / 8f;
		}
		this.int_20 = int_21;
		GStruct88 gstruct88_ = gclass631_1.bool_3 ? GStruct88.LightSkyBlue : GStruct88.Orange;
		GClass1360 gclass = new GClass1360(GClass1422.smethod_1("mania-note1", (GEnum199)1, null), (GEnum196)6, GEnum275.BottomLeft, (GEnum263)0, new GStruct84(this.float_4, this.method_113(int_21)), 0.92f, true, gstruct88_, gclass631_1);
		gclass.int_0 = -10010;
		gclass.gstruct84_2 = new GStruct84((float)this.int_10 / 8f * this.method_83(), 1f) * 0.1875f;
		this.gclass1405_2.method_11(gclass);
		this.float_3 = (float)this.int_10 * this.method_82() / 8f;
	}

	// Token: 0x06002D77 RID: 11639 RVA: 0x0011CB58 File Offset: 0x0011AD58
	private void method_116(GClass1056 gclass1056_4, int int_21, float float_5, bool bool_25)
	{
		int num = gclass1056_4.gclass1095_0.gclass1005_0.method_48(gclass1056_4.gstruct84_0, false);
		GStruct88 gstruct88_ = gclass1056_4.method_2() ? GStruct88.LightSkyBlue : gclass1056_4.gclass1095_0.gclass1005_0.list_0[num].method_8();
		if (gclass1056_4.int_0 == gclass1056_4.int_1)
		{
			GClass1360 gclass = new GClass1360(GClass1422.smethod_1("mania-note1", (GEnum199)1, null), (GEnum196)6, GEnum275.BottomLeft, (GEnum263)0, new GStruct84((float)this.int_6 + this.method_82() * (float)num + float_5, this.method_113(gclass1056_4.int_0)), 0.92f, true, gstruct88_, gclass1056_4);
			gclass.int_0 = gclass1056_4.int_0;
			gclass.gstruct84_2.X = this.method_83();
			gclass.float_2 = 0.1875f;
			this.gclass1405_2.method_11(gclass);
		}
		else
		{
			GClass1360 gclass2;
			if (gclass1056_4.int_0 >= this.int_12 && gclass1056_4.int_0 < this.int_13)
			{
				gclass2 = new GClass1360(GClass1422.smethod_1("mania-note1", (GEnum199)1, null), (GEnum196)6, GEnum275.BottomLeft, (GEnum263)0, new GStruct84((float)this.int_6 + this.method_82() * (float)num + float_5, this.method_113(gclass1056_4.int_0)), 0.92f, true, gstruct88_, gclass1056_4);
				gclass2.int_0 = gclass1056_4.int_0;
				gclass2.gstruct84_2.X = this.method_83();
				gclass2.float_2 = 0.1875f;
				this.gclass1405_2.method_11(gclass2);
			}
			if (gclass1056_4.int_1 >= this.int_12 && gclass1056_4.int_1 < this.int_13)
			{
				gclass2 = new GClass1360(GClass1422.smethod_1("mania-note1", (GEnum199)1, null), (GEnum196)6, GEnum275.BottomLeft, (GEnum263)0, new GStruct84((float)this.int_6 + this.method_82() * (float)num + float_5, this.method_113(gclass1056_4.int_1)), 0.92f, true, gstruct88_, gclass1056_4);
				gclass2.int_0 = gclass1056_4.int_1;
				gclass2.gstruct84_2.X = this.method_83();
				gclass2.float_2 = 0.1875f;
				this.gclass1405_2.method_11(gclass2);
			}
			float num2 = Math.Min((float)this.int_8, this.method_113(gclass1056_4.int_0));
			float num3 = Math.Max((float)this.int_7, this.method_113(gclass1056_4.int_1));
			gclass2 = new GClass1360(GClass1422.smethod_4("mania-note1L", (GEnum199)1, true)[0], (GEnum196)6, GEnum275.BottomLeft, (GEnum263)0, new GStruct84((float)this.int_6 + this.method_82() * (float)num + float_5, num2), 0.918f, true, gstruct88_, gclass1056_4);
			gclass2.int_0 = gclass1056_4.int_0;
			gclass2.gstruct84_2 = new GStruct84(0.1875f * this.method_83(), (num2 - num3) / 82f * 1.6f);
			this.gclass1405_2.method_11(gclass2);
		}
		if (bool_25 && gclass1056_4.int_0 > this.int_12 && gclass1056_4.int_0 < this.int_13)
		{
			string text = string.Empty;
			if (!string.IsNullOrEmpty(gclass1056_4.string_1))
			{
				text = this.method_84(gclass1056_4.string_1);
			}
			else if (gclass1056_4.genum223_0 != GEnum223.None)
			{
				if (gclass1056_4.HasWhistle())
				{
					text += "W|";
				}
				if (gclass1056_4.HasFinish())
				{
					text += "F|";
				}
				if (gclass1056_4.HasClap())
				{
					text += "C";
				}
				if (text.EndsWith("|"))
				{
					text = text.Substring(0, text.Length - 1);
				}
			}
			if (text != string.Empty)
			{
				GClass1367 gclass1357_ = new GClass1367(text, 10f, new GStruct84((float)this.int_6 + this.method_82() * (float)num + float_5, this.method_113(gclass1056_4.int_0) - 10f), 0.93f, true, GStruct88.White);
				this.gclass1405_2.method_11(gclass1357_);
			}
			return;
		}
	}

	// Token: 0x06002D78 RID: 11640 RVA: 0x0011CF1C File Offset: 0x0011B11C
	internal void method_117()
	{
		double num = GClass1519.smethod_87((double)GClass1519.int_4, false) / (double)this.gclass572_0.method_87();
		int num2;
		double num3;
		if (GClass1519.smethod_74())
		{
			num2 = (int)(((double)this.int_12 - GClass1519.smethod_78()) / GClass1519.smethod_75());
			num3 = (double)num2 * GClass1519.smethod_75() + GClass1519.smethod_78();
		}
		else
		{
			num3 = (double)this.int_12 / num + num;
			num2 = 0;
		}
		int num4 = (int)GClass1519.smethod_83();
		this.gclass1405_1.method_14(true);
		if (num <= 1E-05)
		{
			return;
		}
		int num5 = 0;
		for (double num6 = num3; num6 < (double)this.int_13; num6 += num)
		{
			int num7 = num5 % this.gclass572_0.method_87();
			GStruct88 gstruct88_ = this.gclass572_0.gstruct88_13;
			gstruct88_ = ((num7 == 0) ? this.gclass572_0.gstruct88_13 : ((num7 * 2 % this.gclass572_0.method_87() == 0) ? this.gclass572_0.gstruct88_11 : ((num7 * 3 % this.gclass572_0.method_87() == 0) ? this.gclass572_0.gstruct88_12 : ((num7 * 4 % this.gclass572_0.method_87() == 0) ? this.gclass572_0.gstruct88_9 : ((num7 * 6 % this.gclass572_0.method_87() == 0) ? this.gclass572_0.gstruct88_14 : ((num7 * 8 % this.gclass572_0.method_87() != 0) ? this.gclass572_0.gstruct88_15 : this.gclass572_0.gstruct88_10))))));
			if (num6 >= (double)this.int_12)
			{
				bool flag = num2 % num4 == 0 && num5 % this.gclass572_0.method_87() == 0;
				float num8 = this.method_113((int)num6);
				GClass1360 gclass = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84((float)this.int_6, num8 - (flag > false)), 0.916f, true, gstruct88_, null);
				gclass.gstruct84_2 = new GStruct84((float)this.int_10 * this.method_82(), (float)((!flag) ? 1 : 3)) * 1.6f;
				this.gclass1405_1.method_11(gclass);
				if (this.gclass1095_1 != null)
				{
					gclass = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84((float)this.int_6 + this.method_82() * (float)this.int_10 + this.method_82(), num8 - (flag > false)), 0.916f, true, gstruct88_, null);
					gclass.gstruct84_2 = new GStruct84((float)((int)Math.Round((double)this.gclass1095_1.gclass1051_0.float_1)) * this.method_82(), (float)((!flag) ? 1 : 3)) * 1.6f;
					gclass.int_0 = -10086;
					this.gclass1405_1.method_11(gclass);
				}
			}
			if (num5 % this.gclass572_0.method_87() == 0)
			{
				num2++;
			}
			num5++;
		}
	}

	// Token: 0x06002D79 RID: 11641 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void DrawTimelineContent()
	{
	}

	// Token: 0x06002D7A RID: 11642 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void UpdateTimelineObjects()
	{
	}

	// Token: 0x04002135 RID: 8501
	private int int_4;

	// Token: 0x04002136 RID: 8502
	private int int_5 = 80;

	// Token: 0x04002137 RID: 8503
	private int int_6 = 160;

	// Token: 0x04002138 RID: 8504
	private float float_0 = 160f;

	// Token: 0x04002139 RID: 8505
	private int int_7 = 66;

	// Token: 0x0400213A RID: 8506
	private int int_8 = 458;

	// Token: 0x0400213B RID: 8507
	private int int_9;

	// Token: 0x0400213C RID: 8508
	private int int_10 = 7;

	// Token: 0x0400213D RID: 8509
	private GStruct84 gstruct84_6;

	// Token: 0x0400213E RID: 8510
	private GStruct84 gstruct84_7;

	// Token: 0x0400213F RID: 8511
	private GClass1360 gclass1360_3;

	// Token: 0x04002140 RID: 8512
	internal GClass1367 gclass1367_7;

	// Token: 0x04002141 RID: 8513
	private GClass1360 gclass1360_4;

	// Token: 0x04002142 RID: 8514
	private GClass1360 gclass1360_5;

	// Token: 0x04002143 RID: 8515
	private GClass1005 gclass1005_0;

	// Token: 0x04002144 RID: 8516
	private GClass1405 gclass1405_1;

	// Token: 0x04002145 RID: 8517
	private GClass1405 gclass1405_2;

	// Token: 0x04002146 RID: 8518
	private GClass1405 gclass1405_3;

	// Token: 0x04002147 RID: 8519
	private int int_11 = -1;

	// Token: 0x04002148 RID: 8520
	private float float_1 = -1f;

	// Token: 0x04002149 RID: 8521
	private int int_12;

	// Token: 0x0400214A RID: 8522
	private int int_13;

	// Token: 0x0400214B RID: 8523
	private GClass1079 gclass1079_0;

	// Token: 0x0400214C RID: 8524
	private GClass1056 gclass1056_3;

	// Token: 0x0400214D RID: 8525
	private float float_2;

	// Token: 0x0400214E RID: 8526
	private int int_14;

	// Token: 0x0400214F RID: 8527
	private int int_15 = -1;

	// Token: 0x04002150 RID: 8528
	private List<GClass631> list_3;

	// Token: 0x04002151 RID: 8529
	private List<GClass631> list_4;

	// Token: 0x04002152 RID: 8530
	private GClass1076[] gclass1076_0;

	// Token: 0x04002153 RID: 8531
	private float float_3;

	// Token: 0x04002154 RID: 8532
	protected GClass631 gclass631_0;

	// Token: 0x04002155 RID: 8533
	private int int_16 = -1;

	// Token: 0x04002156 RID: 8534
	private int int_17 = -1;

	// Token: 0x04002157 RID: 8535
	private bool bool_22;

	// Token: 0x04002158 RID: 8536
	internal bool bool_23;

	// Token: 0x04002159 RID: 8537
	private int int_18;

	// Token: 0x0400215A RID: 8538
	private int int_19;

	// Token: 0x0400215B RID: 8539
	private bool bool_24;

	// Token: 0x0400215C RID: 8540
	private int int_20 = -1;

	// Token: 0x0400215D RID: 8541
	private float float_4;

	// Token: 0x020005B4 RID: 1460
	[Serializable]
	public sealed class GClass816
	{
		// Token: 0x06002D7C RID: 11644 RVA: 0x000229A7 File Offset: 0x00020BA7
		internal bool method_0(GClass1357 gclass1357_0)
		{
			return gclass1357_0.int_0 == -10086;
		}

		// Token: 0x06002D7D RID: 11645 RVA: 0x00020DD1 File Offset: 0x0001EFD1
		internal int method_1(GClass1056 gclass1056_0, GClass1056 gclass1056_1)
		{
			return gclass1056_0.int_0.CompareTo(gclass1056_1.int_0);
		}

		// Token: 0x0400215E RID: 8542
		public static readonly GClass810.GClass816 Instance = new GClass810.GClass816();

		// Token: 0x0400215F RID: 8543
		public static Predicate<GClass1357> predicate;

		// Token: 0x04002160 RID: 8544
		public static Comparison<GClass1056> comparison;
	}

	// Token: 0x020005B5 RID: 1461
	public sealed class GClass817
	{
		// Token: 0x06002D80 RID: 11648 RVA: 0x000229C2 File Offset: 0x00020BC2
		internal bool method_0(GClass996 gclass996_0)
		{
			return gclass996_0.method_15() == this.genum104_0 || gclass996_0.method_17() == this.genum104_0;
		}

		// Token: 0x06002D81 RID: 11649 RVA: 0x000229E2 File Offset: 0x00020BE2
		internal void method_1(GClass1357 gclass1357_0)
		{
			if (gclass1357_0.object_0 != null && gclass1357_0.object_0 == "vertical")
			{
				if (this.gclass810_0.bool_24)
				{
					gclass1357_0.method_12();
					return;
				}
				gclass1357_0.method_13();
			}
		}

		// Token: 0x04002161 RID: 8545
		public GEnum104 genum104_0;

		// Token: 0x04002162 RID: 8546
		public GClass810 gclass810_0;
	}

	// Token: 0x020005B6 RID: 1462
	public sealed class GClass818
	{
		// Token: 0x06002D83 RID: 11651 RVA: 0x00022A13 File Offset: 0x00020C13
		internal void method_0(GClass1056 gclass1056_0)
		{
			if (gclass1056_0.int_1 >= this.int_0 && gclass1056_0.int_0 <= this.int_1)
			{
				this.gclass810_0.SelectObject(gclass1056_0);
			}
		}

		// Token: 0x04002163 RID: 8547
		public GClass810 gclass810_0;

		// Token: 0x04002164 RID: 8548
		public int int_0;

		// Token: 0x04002165 RID: 8549
		public int int_1;
	}
}
