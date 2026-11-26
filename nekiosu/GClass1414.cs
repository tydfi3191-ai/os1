using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;

// Token: 0x02000AD7 RID: 2775
public class GClass1414 : IDisposable
{
	// Token: 0x06004D1A RID: 19738 RVA: 0x001F0D3C File Offset: 0x001EEF3C
	public GClass1414(string string_1, float float_3, GStruct84 gstruct84_0, float float_4, float float_5 = 1f, bool bool_7 = false)
	{
		this.method_6(float_3);
		this.float_2 = float_4;
		this.gclass1367_0 = new GClass1367(string.Empty, float_3, gstruct84_0, new GStruct84(float_4, 0f), float_5, true, GStruct88.White, false);
		this.gclass1367_0.method_53(true);
		this.gclass1367_0.method_57(this.gstruct88_2);
		this.gclass1367_0.method_61(GStruct88.White);
		this.gclass1367_0.genum270_0 = (GEnum270)1;
		this.gclass1367_0.bool_1 = true;
		this.gclass1367_0.bool_2 = true;
		this.gclass1367_0.method_59(new GStruct88(180, 180, 180));
		this.gclass1367_0.int_8 = 2;
		this.gclass1360_0 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, gstruct84_0, float_5 + 0.001f, true, GStruct88.TransparentWhite, null);
		this.gclass1360_0.gstruct84_2 = new GStruct84(2f, float_3 * 1.5f);
		this.gclass1360_0.method_8(true);
		GClass1360 gclass = this.gclass1360_0;
		gclass.gstruct84_1.Y = gclass.gstruct84_1.Y + (float)this.int_3;
		this.list_0.Add(this.gclass1360_0);
		if (bool_7)
		{
			this.textInputControl_0 = new GControl0(this);
		}
		else
		{
			this.textInputControl_0 = new TextInputControl(this);
		}
		this.textInputControl_0.method_6(delegate(string string_1)
		{
			this.method_10();
			this.gclass1367_1.method_39(GStruct88.White, 200);
			this.gclass1367_1.SetText(string_1);
		});
		this.textInputControl_0.method_8(new GDelegate130(this.method_7));
		this.textInputControl_0.method_7(delegate
		{
			this.method_10();
		});
		this.gclass1367_1 = new GClass1367(string.Empty, float_3, this.gclass1360_0.gstruct84_1, float_5 + 0.002f, true, GStruct88.PaleVioletRed);
		this.list_0.Add(this.gclass1367_1);
		this.bool_6 = true;
		this.textInputControl_0.gclass1414_0 = this;
		this.gclass1367_0.method_2(new EventHandler(this.OnClick));
		GClass1328.smethod_39((GEnum249)8, new GDelegate134(this.method_12), GEnum192.Highest, (GEnum193)2);
		this.textInputControl_0.method_4(new EventHandler(this.OnTextChanged));
		this.textInputControl_0.method_10(new KeyEventHandler(this.OnKeyDown));
		this.list_0.Add(this.gclass1367_0);
		this.SetText(string_2);
	}

	// Token: 0x06004D1B RID: 19739 RVA: 0x00035CE0 File Offset: 0x00033EE0
	internal bool method_0()
	{
		return this.bool_3;
	}

	// Token: 0x06004D1C RID: 19740 RVA: 0x00035CE8 File Offset: 0x00033EE8
	private void method_1(bool bool_7)
	{
		this.bool_3 = bool_7;
	}

	// Token: 0x06004D1D RID: 19741 RVA: 0x001F0FEC File Offset: 0x001EF1EC
	internal void method_2(GClass1414.GDelegate118 gdelegate118_3)
	{
		GClass1414.GDelegate118 gdelegate = this.gdelegate118_0;
		GClass1414.GDelegate118 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass1414.GDelegate118 value = (GClass1414.GDelegate118)Delegate.Combine(gdelegate2, gdelegate118_3);
			gdelegate = Interlocked.CompareExchange<GClass1414.GDelegate118>(ref this.gdelegate118_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06004D1E RID: 19742 RVA: 0x001F1024 File Offset: 0x001EF224
	public void method_3(GClass1414.GDelegate118 gdelegate118_3)
	{
		GClass1414.GDelegate118 gdelegate = this.gdelegate118_1;
		GClass1414.GDelegate118 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass1414.GDelegate118 value = (GClass1414.GDelegate118)Delegate.Combine(gdelegate2, gdelegate118_3);
			gdelegate = Interlocked.CompareExchange<GClass1414.GDelegate118>(ref this.gdelegate118_1, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06004D1F RID: 19743 RVA: 0x001F105C File Offset: 0x001EF25C
	public void method_4(GClass1414.GDelegate118 gdelegate118_3)
	{
		GClass1414.GDelegate118 gdelegate = this.gdelegate118_2;
		GClass1414.GDelegate118 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass1414.GDelegate118 value = (GClass1414.GDelegate118)Delegate.Combine(gdelegate2, gdelegate118_3);
			gdelegate = Interlocked.CompareExchange<GClass1414.GDelegate118>(ref this.gdelegate118_2, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06004D20 RID: 19744 RVA: 0x00035CF1 File Offset: 0x00033EF1
	protected void method_5(bool bool_7)
	{
		GClass1519.smethod_23("key-confirm", 100, (GEnum199)3, false);
		GClass1414.GDelegate118 gdelegate = this.gdelegate118_0;
		if (gdelegate == null)
		{
			return;
		}
		gdelegate(this, bool_7);
	}

	// Token: 0x06004D21 RID: 19745 RVA: 0x00035D14 File Offset: 0x00033F14
	private void method_6(float float_3)
	{
		this.float_1 = float_3;
	}

	// Token: 0x06004D22 RID: 19746 RVA: 0x00035D1D File Offset: 0x00033F1D
	private void method_7()
	{
		this.method_10();
	}

	// Token: 0x06004D23 RID: 19747 RVA: 0x001F1094 File Offset: 0x001EF294
	~GClass1414()
	{
		this.method_8(true);
	}

	// Token: 0x06004D24 RID: 19748 RVA: 0x00035D25 File Offset: 0x00033F25
	public void Dispose()
	{
		this.gdelegate118_1 = null;
		this.gdelegate118_2 = null;
		this.gdelegate118_0 = null;
		GClass1187.gclass621_0.Schedule(new GDelegate130(this.method_19), false);
		GC.SuppressFinalize(this);
		this.method_8(false);
	}

	// Token: 0x06004D25 RID: 19749 RVA: 0x001F10C4 File Offset: 0x001EF2C4
	private void method_8(bool bool_7)
	{
		GClass1328.smethod_40((GEnum249)8, new GDelegate134(this.method_12), GEnum192.Highest);
		this.textInputControl_0.method_5(new EventHandler(this.OnTextChanged));
		this.textInputControl_0.method_11(new KeyEventHandler(this.OnKeyDown));
		if (GClass1187.genum113_1 != GEnum113.Exit)
		{
			this.Unfocus(false);
		}
	}

	// Token: 0x06004D26 RID: 19750 RVA: 0x001F1124 File Offset: 0x001EF324
	protected virtual void OnTextChanged(object sender, EventArgs e)
	{
		if (!this.bool_4)
		{
			if (!this.textInputControl_0.TextBox.bool_0)
			{
				this.method_10();
			}
			if (this.int_0 != 0 && this.textInputControl_0.Text.Length > this.int_0 && !this.bool_1)
			{
				this.textInputControl_0.Text = this.gclass1367_0.GetText();
				this.gclass1367_0.method_59(GStruct88.Red);
			}
			else
			{
				this.gclass1367_0.method_61(this.bool_6 ? GStruct88.White : new GStruct88(180, 180, 180));
				this.gclass1367_0.SetText(this.textInputControl_0.Text);
				this.gclass1367_0.method_59(this.bool_6 ? this.gstruct88_0 : new GStruct88(180, 180, 180));
				GClass1414.GDelegate118 gdelegate = this.gdelegate118_1;
				if (gdelegate != null)
				{
					gdelegate(this, true);
				}
			}
			this.method_9();
		}
	}

	// Token: 0x06004D27 RID: 19751 RVA: 0x001F1234 File Offset: 0x001EF434
	private void method_9()
	{
		float y = (this.float_0 > this.method_18().Y) ? this.float_0 : (this.method_0() ? this.float_0 : this.method_18().Y);
		this.gclass1367_0.gstruct84_9.Y = y;
		this.gclass1367_0.bool_21 = true;
		GClass1414.GDelegate118 gdelegate = this.gdelegate118_1;
		if (gdelegate == null)
		{
			return;
		}
		gdelegate(this, false);
	}

	// Token: 0x06004D28 RID: 19752 RVA: 0x00035D61 File Offset: 0x00033F61
	private void method_10()
	{
		this.gclass1367_1.SetText(string.Empty);
	}

	// Token: 0x06004D29 RID: 19753 RVA: 0x001F12A8 File Offset: 0x001EF4A8
	internal virtual bool HandleKey(object object_0, GEnum104 genum104_0, bool bool_7)
	{
		if (!this.textInputControl_0.TextBox.bool_0 && (this.textInputControl_0.TextBox.int_0 <= 0 || GClass1187.int_2 - this.textInputControl_0.TextBox.int_0 >= 80))
		{
			if (this.method_0() && bool_7)
			{
				if (genum104_0 == GEnum104.Enter)
				{
					this.Unfocus(true);
					return true;
				}
				if (genum104_0 == GEnum104.Escape || genum104_0 - GEnum104.F8 <= 1)
				{
					this.Unfocus(false);
					return true;
				}
				if (GClass1595.bool_0)
				{
					if (genum104_0 > GEnum104.Right)
					{
						if (genum104_0 != GEnum104.C)
						{
							if (genum104_0 == GEnum104.V)
							{
								return true;
							}
							if (genum104_0 != GEnum104.X)
							{
								return false;
							}
						}
						return this.textInputControl_0.TextBox.SelectionLength > 0;
					}
					if (genum104_0 != GEnum104.Left && genum104_0 != GEnum104.Right)
					{
						return false;
					}
					return true;
				}
			}
			return false;
		}
		return true;
	}

	// Token: 0x06004D2A RID: 19754 RVA: 0x00035D73 File Offset: 0x00033F73
	protected virtual void OnKeyDown(object sender, KeyEventArgs e)
	{
		if (!this.method_0())
		{
			return;
		}
		GClass1187.gclass621_0.Schedule(delegate()
		{
			this.gclass1360_0.method_8(!this.method_0() || (this.bool_2 && this.bool_1) || this.gclass1367_0.GetText().Length == this.int_0);
			int num = Math.Max(0, this.textInputControl_0.TextBox.SelectionStart);
			if (this.bool_2 && this.bool_1)
			{
				this.textInputControl_0.TextBox.SelectionStart = this.textInputControl_0.TextBox.Text.Length;
			}
			this.int_1 = this.int_2;
			this.int_2 = num;
			if (this.int_1 != this.int_2)
			{
				GStruct84 gstruct = this.gclass1367_0.method_70(0, Math.Min(this.gclass1367_0.GetText().Length, this.int_2));
				gstruct.X -= 3f;
				gstruct.Y -= 3f;
				int num2 = (int)Math.Max(0.0, Math.Floor((double)(gstruct.X / Math.Max(this.float_2, 1f))));
				GClass1360 gclass = this.gclass1360_0;
				gclass.method_8(gclass.method_7() || num2 > 0);
				float num3 = (float)num2 * gstruct.Y;
				float val = gstruct.X - (float)(num2 * 6);
				this.gclass1360_0.gstruct84_1 = this.gclass1367_0.method_26();
				GClass1360 gclass2 = this.gclass1360_0;
				gclass2.gstruct84_1.X = gclass2.gstruct84_1.X + Math.Max(0f, val);
				GClass1360 gclass3 = this.gclass1360_0;
				gclass3.gstruct84_1.Y = gclass3.gstruct84_1.Y + ((float)this.int_3 + num3);
				this.gclass1367_1.gstruct84_1 = this.gclass1360_0.gstruct84_1;
				GClass1367 gclass4 = this.gclass1367_1;
				gclass4.gstruct84_1.Y = gclass4.gstruct84_1.Y - (float)this.int_3;
			}
		}, true);
	}

	// Token: 0x06004D2B RID: 19755 RVA: 0x001F1368 File Offset: 0x001EF568
	internal virtual void UpdateCaret()
	{
		this.gclass1360_0.method_8(!this.method_0() || (this.bool_2 && this.bool_1) || this.gclass1367_0.GetText().Length == this.int_0);
		int num = Math.Max(0, this.textInputControl_0.TextBox.SelectionStart);
		if (this.bool_2 && this.bool_1)
		{
			this.textInputControl_0.TextBox.SelectionStart = this.textInputControl_0.TextBox.Text.Length;
		}
		this.int_1 = this.int_2;
		this.int_2 = num;
		if (this.int_1 != this.int_2)
		{
			GStruct84 gstruct = this.gclass1367_0.method_70(0, Math.Min(this.gclass1367_0.GetText().Length, this.int_2));
			gstruct.X -= 3f;
			gstruct.Y -= 3f;
			int num2 = (int)Math.Max(0.0, Math.Floor((double)(gstruct.X / Math.Max(this.float_2, 1f))));
			GClass1360 gclass = this.gclass1360_0;
			gclass.method_8(gclass.method_7() || num2 > 0);
			float num3 = (float)num2 * gstruct.Y;
			float val = gstruct.X - (float)(num2 * 6);
			this.gclass1360_0.gstruct84_1 = this.gclass1367_0.method_26();
			GClass1360 gclass2 = this.gclass1360_0;
			gclass2.gstruct84_1.X = gclass2.gstruct84_1.X + Math.Max(0f, val);
			GClass1360 gclass3 = this.gclass1360_0;
			gclass3.gstruct84_1.Y = gclass3.gstruct84_1.Y + ((float)this.int_3 + num3);
			this.gclass1367_1.gstruct84_1 = this.gclass1360_0.gstruct84_1;
			GClass1367 gclass4 = this.gclass1367_1;
			gclass4.gstruct84_1.Y = gclass4.gstruct84_1.Y - (float)this.int_3;
		}
	}

	// Token: 0x06004D2C RID: 19756 RVA: 0x00035D96 File Offset: 0x00033F96
	private void OnClick(object sender, EventArgs e)
	{
		if (!this.bool_4)
		{
			GClass1187.gclass621_0.Schedule(new GDelegate130(this.method_11), true);
		}
	}

	// Token: 0x06004D2D RID: 19757 RVA: 0x001F1550 File Offset: 0x001EF750
	private void method_11()
	{
		if (!this.bool_4 && !this.method_0())
		{
			this.string_0 = this.gclass1367_0.GetText();
			if (this.bool_0)
			{
				this.gclass1367_0.SetText(string.Empty);
			}
			this.method_1(true);
			this.gclass1367_0.method_59(this.gstruct88_0);
			this.gclass1367_0.method_57(this.gstruct88_1);
			this.textInputControl_0.Text = this.gclass1367_0.GetText();
			this.textInputControl_0.method_3(true);
			this.gclass1360_0.list_0.Clear();
			this.gclass1360_0.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0.4f, GClass1187.int_2, GClass1187.int_2 + 1000, (GEnum264)0)
			{
				genum264_0 = (GEnum264)1,
				bool_0 = true
			});
			this.int_1 = -1;
			GClass1414.GDelegate118 gdelegate = this.gdelegate118_2;
			if (gdelegate != null)
			{
				gdelegate(this, false);
			}
			this.UpdateCaret();
			this.method_9();
		}
	}

	// Token: 0x06004D2E RID: 19758 RVA: 0x00035DB8 File Offset: 0x00033FB8
	private bool method_12(object object_0, EventArgs eventArgs_0)
	{
		if (this.method_0() && !this.bool_4 && GClass1340.bool_4)
		{
			if (!this.gclass1367_0.gstruct182_0.method_7(GClass1340.smethod_16()))
			{
				this.Unfocus(this.bool_5);
			}
			return false;
		}
		return false;
	}

	// Token: 0x06004D2F RID: 19759 RVA: 0x00035DF7 File Offset: 0x00033FF7
	internal void method_13(GStruct88 gstruct88_3)
	{
		this.gstruct88_1 = gstruct88_3;
		if (this.method_0())
		{
			this.gclass1367_0.method_57(gstruct88_3);
		}
	}

	// Token: 0x06004D30 RID: 19760 RVA: 0x00035E14 File Offset: 0x00034014
	internal void method_14(GStruct88 gstruct88_3)
	{
		this.gstruct88_2 = gstruct88_3;
		if (!this.method_0())
		{
			this.gclass1367_0.method_57(gstruct88_3);
		}
	}

	// Token: 0x06004D31 RID: 19761 RVA: 0x001F165C File Offset: 0x001EF85C
	protected virtual void Unfocus(bool bool_7)
	{
		if (!this.bool_4 && this.method_0())
		{
			this.method_1(false);
			this.gclass1367_0.method_59(new GStruct88(180, 180, 180));
			this.gclass1367_0.method_57(this.gstruct88_2);
			this.textInputControl_0.method_3(false);
			this.gclass1360_0.list_0.Clear();
			this.gclass1360_0.method_15(50, (GEnum264)0, 0);
			this.method_5(bool_7);
			this.method_9();
		}
	}

	// Token: 0x06004D32 RID: 19762 RVA: 0x00035E31 File Offset: 0x00034031
	public void method_15()
	{
		if (!this.bool_4)
		{
			this.method_11();
		}
	}

	// Token: 0x06004D33 RID: 19763 RVA: 0x001F16E8 File Offset: 0x001EF8E8
	internal virtual string GetText()
	{
		GControl0 gcontrol = this.textInputControl_0 as GControl0;
		if (gcontrol == null)
		{
			return this.gclass1367_0.GetText();
		}
		return gcontrol.method_13();
	}

	// Token: 0x06004D34 RID: 19764 RVA: 0x00035E41 File Offset: 0x00034041
	internal virtual void SetText(string string_1)
	{
		if (!(string_1 == this.gclass1367_0.GetText()))
		{
			this.textInputControl_0.Text = string_1;
			this.gclass1367_0.SetText(this.textInputControl_0.Text);
			this.method_9();
		}
	}

	// Token: 0x06004D35 RID: 19765 RVA: 0x00035E7E File Offset: 0x0003407E
	public virtual bool IsEnabled()
	{
		return this.bool_6;
	}

	// Token: 0x06004D36 RID: 19766 RVA: 0x001F1718 File Offset: 0x001EF918
	public virtual void SetEnabled(bool bool_7)
	{
		if (this.bool_6 != bool_7)
		{
			this.bool_6 = bool_7;
			this.gclass1367_0.bool_1 = this.bool_6;
			this.gclass1367_0.method_61(this.bool_6 ? GStruct88.White : new GStruct88(180, 180, 180));
			if (this.method_0())
			{
				this.Unfocus(this.bool_5);
			}
		}
	}

	// Token: 0x06004D37 RID: 19767 RVA: 0x00035E86 File Offset: 0x00034086
	internal void method_16(bool bool_7)
	{
		if (bool_7)
		{
			this.method_1(false);
		}
		this.method_11();
	}

	// Token: 0x06004D38 RID: 19768 RVA: 0x00035E98 File Offset: 0x00034098
	internal void method_17(bool bool_7)
	{
		if (bool_7)
		{
			this.method_1(true);
		}
		this.Unfocus(false);
	}

	// Token: 0x06004D39 RID: 19769 RVA: 0x00035EAB File Offset: 0x000340AB
	public GStruct84 method_18()
	{
		return this.gclass1367_0.GetTextSize();
	}

	// Token: 0x06004D3A RID: 19770 RVA: 0x00035EB8 File Offset: 0x000340B8
	private void method_19()
	{
		GClass1187.smethod_0().Controls.Remove(this.textInputControl_0);
		this.textInputControl_0.Dispose();
	}

	// Token: 0x04003982 RID: 14722
	internal readonly GClass1367 gclass1367_0;

	// Token: 0x04003983 RID: 14723
	internal List<GClass1360> list_0 = new List<GClass1360>();

	// Token: 0x04003984 RID: 14724
	internal GStruct88 gstruct88_0 = GStruct88.White;

	// Token: 0x04003985 RID: 14725
	internal int int_0;

	// Token: 0x04003986 RID: 14726
	internal bool bool_0;

	// Token: 0x04003987 RID: 14727
	internal string string_0;

	// Token: 0x04003988 RID: 14728
	protected GClass1360 gclass1360_0;

	// Token: 0x04003989 RID: 14729
	protected bool bool_1;

	// Token: 0x0400398A RID: 14730
	protected bool bool_2;

	// Token: 0x0400398B RID: 14731
	private bool bool_3;

	// Token: 0x0400398C RID: 14732
	public bool bool_4;

	// Token: 0x0400398D RID: 14733
	private int int_1;

	// Token: 0x0400398E RID: 14734
	private int int_2;

	// Token: 0x0400398F RID: 14735
	internal float float_0;

	// Token: 0x04003990 RID: 14736
	internal TextInputControl textInputControl_0;

	// Token: 0x04003991 RID: 14737
	private GClass1414.GDelegate118 gdelegate118_0;

	// Token: 0x04003992 RID: 14738
	private GClass1414.GDelegate118 gdelegate118_1;

	// Token: 0x04003993 RID: 14739
	private GClass1414.GDelegate118 gdelegate118_2;

	// Token: 0x04003994 RID: 14740
	private float float_1;

	// Token: 0x04003995 RID: 14741
	private float float_2;

	// Token: 0x04003996 RID: 14742
	internal GClass1367 gclass1367_1;

	// Token: 0x04003997 RID: 14743
	internal int int_3 = 2;

	// Token: 0x04003998 RID: 14744
	private GStruct88 gstruct88_1 = new GStruct88(50, 50, 50, 200);

	// Token: 0x04003999 RID: 14745
	private GStruct88 gstruct88_2 = new GStruct88(50, 50, 50, 80);

	// Token: 0x0400399A RID: 14746
	internal bool bool_5 = true;

	// Token: 0x0400399B RID: 14747
	private bool bool_6;

	// Token: 0x02000AD8 RID: 2776
	// (Invoke) Token: 0x06004D3F RID: 19775
	public delegate void GDelegate118(GClass1414 gclass1414_0, bool bool_0);
}
