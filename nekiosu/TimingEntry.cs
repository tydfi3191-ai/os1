using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

// Token: 0x02000645 RID: 1605
public sealed partial class TimingEntry : GForm1
{
	// Token: 0x060030DC RID: 12508 RVA: 0x001385A0 File Offset: 0x001367A0
	private void radBulkTimingQuad_CheckedChanged(object sender, EventArgs e)
	{
		if (!this.bool_1 && this.radBulkTimingQuad.Checked)
		{
			this.radBulkTimingTriple.Checked = false;
			this.radBulkCustomSignature.Checked = false;
			this.udBulkMetronome.Enabled = false;
			this.bool_1 = true;
			this.udBulkMetronome.Value = 5m;
			this.bool_1 = false;
			this.method_12((GEnum226)4);
			this.method_14();
		}
	}

	// Token: 0x060030DD RID: 12509 RVA: 0x00138614 File Offset: 0x00136814
	private void radBulkCustomSignature_CheckedChanged(object sender, EventArgs e)
	{
		if (!this.bool_1 && this.radBulkCustomSignature.Checked)
		{
			this.radBulkTimingTriple.Checked = false;
			this.radBulkTimingQuad.Checked = false;
			this.udBulkMetronome.Enabled = true;
			this.udBulkMetronome_ValueChanged(null, null);
		}
	}

	// Token: 0x060030DE RID: 12510 RVA: 0x00024EE2 File Offset: 0x000230E2
	private void udBulkMetronome_ValueChanged(object sender, EventArgs e)
	{
		if (!this.bool_1)
		{
			this.method_12((GEnum226)((int)this.udBulkMetronome.Value));
			this.method_14();
		}
	}

	// Token: 0x060030DF RID: 12511 RVA: 0x00138664 File Offset: 0x00136864
	private void radBulkSlider100_CheckedChanged(object sender, EventArgs e)
	{
		if (!this.bool_1 && this.radBulkSlider100.Checked)
		{
			this.radBulkSlider75.Checked = false;
			this.radBulkSlider150.Checked = false;
			this.radBulkSliderCustom.Checked = false;
			this.udBulkSliderMultiplier.Enabled = false;
			this.bool_1 = true;
			this.udBulkSliderMultiplier.Value = 1.0m;
			this.bool_1 = false;
			this.gclass572_0.gclass902_0.method_12((GEnum141)18, (GEnum140)0);
			foreach (GClass1539 gclass in this.list_2)
			{
				if (!gclass.method_0())
				{
					this.gclass572_0.gclass902_0.method_22(gclass, false);
					gclass.double_0 = -100.0;
				}
			}
			this.method_14();
			return;
		}
	}

	// Token: 0x060030E0 RID: 12512 RVA: 0x00138764 File Offset: 0x00136964
	private void radBulkSliderCustom_CheckedChanged(object sender, EventArgs e)
	{
		if (!this.bool_1 && this.radBulkSliderCustom.Checked)
		{
			this.radBulkSlider75.Checked = false;
			this.radBulkSlider100.Checked = false;
			this.radBulkSlider150.Checked = false;
			this.udBulkSliderMultiplier.Enabled = true;
			this.method_14();
		}
	}

	// Token: 0x060030E1 RID: 12513 RVA: 0x001387BC File Offset: 0x001369BC
	private void udBulkSliderMultiplier_ValueChanged(object sender, EventArgs e)
	{
		if (this.bool_1)
		{
			return;
		}
		this.gclass572_0.gclass902_0.method_12((GEnum141)18, (GEnum140)0);
		foreach (GClass1539 gclass in this.list_2)
		{
			if (!gclass.method_0())
			{
				this.gclass572_0.gclass902_0.method_22(gclass, false);
				gclass.double_0 = (double)(-100.0m / this.udBulkSliderMultiplier.Value);
			}
		}
		this.method_14();
	}

	// Token: 0x060030E2 RID: 12514 RVA: 0x00138870 File Offset: 0x00136A70
	private void btnBulkMove_Click(object sender, EventArgs e)
	{
		this.gclass572_0.gclass902_0.method_12((GEnum141)0, (GEnum140)0);
		this.gclass572_0.gclass902_0.method_23<GClass1539>(this.list_2, false);
		foreach (GClass1539 gclass in this.list_2)
		{
			gclass.double_1 += (double)((int)this.udBulkMove.Value);
		}
		this.udBulkMove.Value = 0m;
		this.method_17();
	}

	// Token: 0x060030E3 RID: 12515 RVA: 0x00024F08 File Offset: 0x00023108
	private void udBulkMove_Enter(object sender, EventArgs e)
	{
		base.AcceptButton = this.btnBulkMove;
	}

	// Token: 0x060030E4 RID: 12516 RVA: 0x00138918 File Offset: 0x00136B18
	private void toolAdd_Click(object sender, EventArgs e)
	{
		int int_ = this.listTimingPoints.Items.IndexOf(this.listTimingPoints.TopItem);
		bool flag = this.tabsRight.SelectedIndex == 1 || (this.tabsRight.SelectedIndex == 0 && this.listTimingPoints.SelectedIndices.Count == 0);
		GClass1539 gclass;
		if (this.listTimingPoints.SelectedIndices.Count > 0 && this.gclass1539_1 != null)
		{
			gclass = new GClass1539(flag ? this.method_13(this.gclass1539_1) : ((!this.gclass1539_1.method_0()) ? this.gclass1539_1.double_0 : (this.gclass1539_1.method_0() ? this.gclass1539_1.double_0 : -100.0)), this.bool_2 ? this.gclass1539_1.double_1 : ((double)GClass1519.int_4), this.gclass1539_1.genum226_0, this.gclass1539_1.genum225_0, this.gclass1539_1.genum224_0, this.gclass1539_1.int_0, flag, this.gclass1539_1.genum227_0);
		}
		else
		{
			gclass = new GClass1539(0.0, (double)(flag ? 500 : -100));
			gclass.method_1(flag);
		}
		this.gclass572_0.gclass902_0.method_12((GEnum141)8, (GEnum140)0);
		this.gclass572_0.gclass902_0.method_22(gclass, false);
		this.list_0.Add(gclass);
		this.list_0.Sort();
		GForm1.smethod_1(this.listTimingPoints);
		this.method_15(false);
		this.bool_1 = true;
		int num = this.list_0.IndexOf(gclass);
		this.listTimingPoints.SelectedIndices.Add(num);
		this.bool_1 = false;
		this.method_19(int_);
		this.method_18(num);
		this.listTimingPoints.Focus();
		GForm1.smethod_2(this.listTimingPoints);
		this.method_30();
		this.method_24(true);
		this.bool_2 = true;
	}

	// Token: 0x060030E5 RID: 12517 RVA: 0x00138B18 File Offset: 0x00136D18
	private void method_8(object sender, EventArgs e)
	{
		if (this.listTimingPoints.SelectedIndices.Count == 0)
		{
			return;
		}
		int num = Math.Max(this.listTimingPoints.SelectedIndices[0] - 1, 0);
		this.gclass572_0.gclass902_0.method_12((GEnum141)9, (GEnum140)0);
		this.gclass572_0.gclass902_0.method_23<GClass1539>(this.list_2, false);
		foreach (GClass1539 item in this.list_2)
		{
			this.list_0.Remove(item);
		}
		GForm1.smethod_1(this.listTimingPoints);
		this.bool_1 = true;
		foreach (object obj in this.listTimingPoints.Items)
		{
			ListViewItem listViewItem = (ListViewItem)obj;
			if (listViewItem.Selected)
			{
				this.listTimingPoints.Items.Remove(listViewItem);
			}
		}
		this.bool_1 = false;
		this.method_16();
		if (num < this.list_0.Count)
		{
			this.listTimingPoints.SelectedIndices.Add(num);
		}
		else if (this.list_0.Count > 0)
		{
			this.listTimingPoints.SelectedIndices.Add(this.list_0.Count - 1);
		}
		GForm1.smethod_2(this.listTimingPoints);
		this.method_30();
		this.method_24(true);
		this.method_18(num);
		this.listTimingPoints.Focus();
		this.bool_2 = true;
		GForm1.smethod_2(this.listTimingPoints);
	}

	// Token: 0x060030E6 RID: 12518 RVA: 0x00138CDC File Offset: 0x00136EDC
	private void listTimingPoints_KeyDown(object sender, KeyEventArgs e)
	{
		Keys keyCode = e.KeyCode;
		if (keyCode <= Keys.A)
		{
			if (keyCode != Keys.Delete)
			{
				if (keyCode == Keys.A)
				{
					if (e.Control)
					{
						this.method_9();
					}
				}
			}
			else if (this.listTimingPoints.SelectedIndices.Count > 0)
			{
				this.method_8(sender, EventArgs.Empty);
			}
		}
		else if (keyCode != Keys.C)
		{
			if (keyCode != Keys.V)
			{
				if (keyCode == Keys.X)
				{
					if (e.Control)
					{
						this.method_10();
						this.method_8(sender, EventArgs.Empty);
					}
				}
			}
			else if (e.Control)
			{
				this.method_11();
			}
		}
		else if (e.Control)
		{
			this.method_10();
		}
		if (this.bool_4)
		{
			this.method_24(true);
		}
		this.listTimingPoints.Focus();
	}

	// Token: 0x060030E7 RID: 12519 RVA: 0x00138D9C File Offset: 0x00136F9C
	private void method_9()
	{
		this.listTimingPoints.SelectedIndices.Clear();
		for (int i = 0; i < this.listTimingPoints.Items.Count; i++)
		{
			this.listTimingPoints.SelectedIndices.Add(i);
		}
	}

	// Token: 0x060030E8 RID: 12520 RVA: 0x00138DE8 File Offset: 0x00136FE8
	private void method_10()
	{
		if (this.list_2.Count == 0)
		{
			return;
		}
		this.gclass572_0.gclass813_0.list_0.Clear();
		this.gclass572_0.gclass808_0.method_21();
		string data = GClass1095.smethod_14(this.list_2);
		foreach (GClass1539 item in this.list_2)
		{
			this.gclass572_0.gclass813_0.list_0.Add(item);
		}
		Clipboard.Clear();
		Clipboard.SetData(DataFormats.Text, data);
	}

	// Token: 0x060030E9 RID: 12521 RVA: 0x00138E9C File Offset: 0x0013709C
	private bool method_11()
	{
		if (!Clipboard.ContainsData(DataFormats.Text))
		{
			return false;
		}
		bool flag;
		List<GClass1539> collection = GClass1095.smethod_12(GClass1507.smethod_4(), (string)Clipboard.GetData(DataFormats.Text), out flag, false);
		if (!flag)
		{
			return false;
		}
		this.listTimingPoints.SelectedIndices.Clear();
		this.list_2.Clear();
		this.gclass572_0.gclass902_0.method_12((GEnum141)8, (GEnum140)0);
		this.gclass572_0.gclass902_0.method_23<GClass1539>(collection, false);
		this.list_0.AddRange(collection);
		this.list_2.AddRange(collection);
		this.method_17();
		this.method_30();
		this.method_24(true);
		this.listTimingPoints.Focus();
		if (this.listTimingPoints.SelectedIndices.Count > 0)
		{
			this.method_18(this.listTimingPoints.SelectedIndices[0]);
		}
		return true;
	}

	// Token: 0x060030EA RID: 12522 RVA: 0x00138F7C File Offset: 0x0013717C
	private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
	{
		this.cutToolStripMenuItem.Enabled = (this.copyToolStripMenuItem.Enabled = (this.deleteToolStripMenuItem.Enabled = (this.list_2.Count > 0)));
		bool enabled = false;
		if (Clipboard.ContainsData(DataFormats.Text))
		{
			GClass1095.smethod_12(GClass1507.smethod_4(), (string)Clipboard.GetData(DataFormats.Text), out enabled, true);
		}
		this.pasteToolStripMenuItem.Enabled = enabled;
		this.selectAllToolStripMenuItem.Enabled = (this.list_0.Count > 0);
	}

	// Token: 0x060030EB RID: 12523 RVA: 0x00024F16 File Offset: 0x00023116
	private void cutToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.method_10();
		this.method_8(sender, EventArgs.Empty);
	}

	// Token: 0x060030EC RID: 12524 RVA: 0x00024F2A File Offset: 0x0002312A
	private void copyToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.method_10();
	}

	// Token: 0x060030ED RID: 12525 RVA: 0x00024F32 File Offset: 0x00023132
	private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.method_8(sender, EventArgs.Empty);
	}

	// Token: 0x060030EE RID: 12526 RVA: 0x00024F40 File Offset: 0x00023140
	private void selectAllToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.method_9();
	}

	// Token: 0x060030EF RID: 12527 RVA: 0x00024F48 File Offset: 0x00023148
	private void addControlPointToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.toolAdd_Click(sender, EventArgs.Empty);
	}

	// Token: 0x060030F0 RID: 12528 RVA: 0x00024F56 File Offset: 0x00023156
	internal TimingEntry(GClass572 gclass572_1, GEnum144 genum144_1) : this(gclass572_1, genum144_1, true, false)
	{
	}

	// Token: 0x060030F1 RID: 12529 RVA: 0x00024F62 File Offset: 0x00023162
	internal TimingEntry(GClass572 gclass572_1, GEnum144 genum144_1, bool bool_5) : this(gclass572_1, genum144_1, bool_5, false)
	{
	}

	// Token: 0x060030F2 RID: 12530 RVA: 0x00139010 File Offset: 0x00137210
	internal TimingEntry(GClass572 gclass572_1, GEnum144 genum144_1, bool bool_5, bool bool_6)
	{
		this.gclass572_0 = gclass572_1;
		this.genum144_0 = genum144_1;
		this.InitializeComponent();
		this.imageList_0.ColorDepth = (Application.RenderWithVisualStyles ? ColorDepth.Depth32Bit : ColorDepth.Depth24Bit);
		this.imageList_0.Images.Clear();
		this.imageList_0.Images.Add(GClass466.GetRedBulletImage());
		this.imageList_0.Images.Add(GClass466.GetGreenBulletImage());
		if (Application.RenderWithVisualStyles)
		{
			foreach (object obj in this.tabsLeft.TabPages)
			{
				TabPage tabPage = (TabPage)obj;
				tabPage.BackColor = SystemColors.ControlLightLight;
				foreach (object obj2 in tabPage.Controls)
				{
					TrackBar trackBar = ((Control)obj2) as TrackBar;
					if (trackBar != null)
					{
						trackBar.BackColor = SystemColors.ControlLightLight;
					}
				}
			}
		}
		GClass1576.smethod_5(this.listTimingPoints, "explorer");
		this.tabsLeft.TabPages.Remove(this.tabGameplay);
		this.tabsLeft.TabPages.Remove(this.tabBulk);
		this.tabsLeft.SelectedIndex = ((genum144_1 == (GEnum144)3) ? 1 : 0);
		this.list_0 = GClass1519.smethod_80();
		this.list_1 = new List<GClass1539>();
		this.gclass1539_0 = null;
		if (GClass1519.smethod_82().Count > 0)
		{
			this.gclass1539_0 = (GClass1539)GClass1519.smethod_82()[0].Clone();
		}
		int num = gclass572_1.method_87();
		switch (num)
		{
		case 1:
			this.udBeatSnap.SelectedIndex = 0;
			goto IL_283;
		case 2:
			this.udBeatSnap.SelectedIndex = 1;
			goto IL_283;
		case 3:
			this.udBeatSnap.SelectedIndex = 2;
			goto IL_283;
		case 4:
		case 10:
		case 11:
			break;
		case 5:
			this.udBeatSnap.SelectedIndex = 4;
			goto IL_283;
		case 6:
			this.udBeatSnap.SelectedIndex = 5;
			goto IL_283;
		case 7:
			this.udBeatSnap.SelectedIndex = 6;
			goto IL_283;
		case 8:
			this.udBeatSnap.SelectedIndex = 7;
			goto IL_283;
		case 9:
			this.udBeatSnap.SelectedIndex = 8;
			goto IL_283;
		case 12:
			this.udBeatSnap.SelectedIndex = 9;
			goto IL_283;
		default:
			if (num == 24)
			{
				this.udBeatSnap.SelectedIndex = 10;
				goto IL_283;
			}
			break;
		}
		this.udBeatSnap.SelectedIndex = 3;
		IL_283:
		GForm1.smethod_1(this.listTimingPoints);
		this.method_15(false);
		this.int_0 = (bool_5 ? GClass1519.int_19 : GClass1519.int_18);
		gclass572_1.gclass902_0.method_18((GEnum142)1, null);
		gclass572_1.gclass902_0.bool_7 = false;
	}

	// Token: 0x060030F3 RID: 12531 RVA: 0x00139308 File Offset: 0x00137508
	private void TimingEntry_Load(object sender, EventArgs e)
	{
		this.bool_1 = true;
		if (this.int_0 >= 0)
		{
			this.listTimingPoints.SelectedIndices.Add(this.int_0);
		}
		this.method_30();
		this.bool_1 = false;
		GForm1.smethod_2(this.listTimingPoints);
		this.method_24(false);
		if (this.listTimingPoints.Items.Count > 0)
		{
			this.method_18(this.listTimingPoints.SelectedIndices[0]);
		}
		if (this.tabsLeft.TabPages.Contains(this.tabTiming))
		{
			switch (this.genum144_0)
			{
			case (GEnum144)0:
				base.ActiveControl = this.listTimingPoints;
				return;
			case (GEnum144)1:
				base.ActiveControl = this.udBpm;
				this.udBpm.Select(0, this.udBpm.Text.Length);
				return;
			case (GEnum144)2:
				base.ActiveControl = this.udTimingOffset;
				this.udTimingOffset.Select(0, this.udTimingOffset.Text.Length);
				return;
			case (GEnum144)3:
				this.tabsLeft.SelectedIndex = 1;
				base.ActiveControl = this.listSampleset;
				return;
			default:
				return;
			}
		}
		else
		{
			if (!this.tabsLeft.TabPages.Contains(this.tabGameplay))
			{
				if (this.tabsLeft.TabPages.Contains(this.tabBulk))
				{
					switch (this.genum144_0)
					{
					case (GEnum144)0:
						base.ActiveControl = this.listTimingPoints;
						return;
					case (GEnum144)1:
					case (GEnum144)2:
						base.ActiveControl = this.udBulkMove;
						this.udBulkMove.Select(0, this.udBulkMove.Text.Length);
						return;
					case (GEnum144)3:
						this.tabsLeft.SelectedIndex = 1;
						base.ActiveControl = this.listSampleset;
						break;
					default:
						return;
					}
				}
				return;
			}
			switch (this.genum144_0)
			{
			case (GEnum144)0:
				base.ActiveControl = this.listTimingPoints;
				return;
			case (GEnum144)1:
			case (GEnum144)2:
				base.ActiveControl = this.udGameplayOffset;
				this.udGameplayOffset.Select(0, this.udGameplayOffset.Text.Length);
				return;
			case (GEnum144)3:
				this.tabsLeft.SelectedIndex = 1;
				base.ActiveControl = this.listSampleset;
				return;
			default:
				return;
			}
		}
	}

	// Token: 0x060030F4 RID: 12532 RVA: 0x00024F6E File Offset: 0x0002316E
	private void buttonOk_Click(object sender, EventArgs e)
	{
		this.buttonOk.Focus();
		this.bool_3 = true;
		base.Close();
	}

	// Token: 0x060030F5 RID: 12533 RVA: 0x00024F89 File Offset: 0x00023189
	private void btnCancel_Click(object sender, EventArgs e)
	{
		this.bool_3 = false;
		base.Close();
	}

	// Token: 0x060030F6 RID: 12534 RVA: 0x00139540 File Offset: 0x00137740
	private void TimingEntry_FormClosing(object sender, FormClosingEventArgs e)
	{
		this.method_22(true, true);
		GClass1519.smethod_81(this.list_0);
		if (!this.bool_3)
		{
			this.gclass572_0.gclass902_0.bool_7 = true;
			this.gclass572_0.gclass902_0.method_19(true, true);
			return;
		}
		if (GClass1519.smethod_82().Count <= 0)
		{
			MessageBox.Show("At least one timing point is required.", "osu!", MessageBoxButtons.OK);
			base.DialogResult = DialogResult.None;
			return;
		}
		this.gclass572_0.gclass902_0.method_12((GEnum141)21, (GEnum140)0);
		this.gclass572_0.gclass813_0.method_20();
		this.gclass572_0.gclass813_0.bool_7 = true;
		int num2;
		if (this.chkAdjustBookmarkAndPreview.Checked)
		{
			int num = (this.gclass1539_0 == null || GClass1519.smethod_82().Count == 0) ? 0 : ((int)(this.gclass1539_0.double_1 - GClass1519.smethod_82()[0].double_1) * -1);
			if (num != 0)
			{
				List<int> list = this.gclass572_0.gclass1095_0.list_1;
				if (list.Count > 0)
				{
					this.gclass572_0.gclass902_0.method_16<int>((GEnum142)3, (GEnum141)0, list);
					for (int i = 0; i < list.Count; i++)
					{
						List<int> list2 = list;
						num2 = i;
						list2[num2] += num;
					}
				}
				this.gclass572_0.gclass902_0.method_17((GEnum142)4, (GEnum141)0, GClass1507.smethod_4().int_15);
				GClass1507.smethod_4().int_15 += num;
			}
		}
		switch (this.udBeatSnap.SelectedIndex)
		{
		case 0:
			num2 = 1;
			goto IL_1D1;
		case 1:
			num2 = 2;
			goto IL_1D1;
		case 2:
			num2 = 3;
			goto IL_1D1;
		case 4:
			num2 = 5;
			goto IL_1D1;
		case 5:
			num2 = 6;
			goto IL_1D1;
		case 6:
			num2 = 7;
			goto IL_1D1;
		case 7:
			num2 = 8;
			goto IL_1D1;
		case 8:
			num2 = 9;
			goto IL_1D1;
		case 9:
			num2 = 12;
			goto IL_1D1;
		case 10:
			num2 = 16;
			goto IL_1D1;
		}
		num2 = 4;
		IL_1D1:
		int num3 = num2;
		if (this.chkScaleObjects.Checked)
		{
			this.gclass572_0.gclass813_0.bool_4 = true;
			this.gclass572_0.gclass813_0.bool_5 = true;
		}
		else if (this.chkSnapObjects.Checked)
		{
			this.gclass572_0.gclass902_0.bool_7 = false;
			this.gclass572_0.gclass813_0.method_21(false, new int?(num3));
			this.gclass572_0.gclass902_0.bool_7 = true;
		}
		int int_ = this.gclass572_0.method_87();
		if (this.chkResnapSliders.Checked)
		{
			this.gclass572_0.method_88(num3);
			this.gclass572_0.gclass813_0.bool_6 = !this.chkSnapObjects.Checked;
		}
		this.gclass572_0.gclass902_0.bool_7 = false;
		this.gclass572_0.gclass813_0.method_1(true);
		this.gclass572_0.gclass902_0.bool_7 = true;
		this.gclass572_0.method_88(int_);
		this.gclass572_0.gclass902_0.method_18((GEnum142)0, null);
		this.gclass572_0.gclass902_0.method_12((GEnum141)7, (GEnum140)256);
		this.gclass572_0.gclass1095_0.method_15(false);
		this.gclass572_0.method_1(true);
		this.gclass572_0.method_15(true);
	}

	// Token: 0x060030F9 RID: 12537 RVA: 0x0013DC70 File Offset: 0x0013BE70
	private void method_12(GEnum226 genum226_0)
	{
		List<GClass1539> list = this.method_31();
		if (list.Count <= 0)
		{
			return;
		}
		this.gclass572_0.gclass902_0.method_12((GEnum141)21, (GEnum140)0);
		this.gclass572_0.gclass902_0.method_23<GClass1539>(list, false);
		foreach (GClass1539 gclass in list)
		{
			gclass.genum226_0 = genum226_0;
		}
	}

	// Token: 0x060030FA RID: 12538 RVA: 0x0013DCF4 File Offset: 0x0013BEF4
	private void radTimingTriple_CheckedChanged(object sender, EventArgs e)
	{
		if (!this.bool_1 && this.radTimingTriple.Checked)
		{
			this.radTimingQuad.Checked = false;
			this.radCustomSignature.Checked = false;
			this.udMetronome.Enabled = false;
			this.udMetronome.Value = 5m;
			this.method_12((GEnum226)3);
			this.method_14();
		}
	}

	// Token: 0x060030FB RID: 12539 RVA: 0x0013DD58 File Offset: 0x0013BF58
	private void radCustomSignature_CheckedChanged(object sender, EventArgs e)
	{
		if (!this.bool_1 && this.radCustomSignature.Checked)
		{
			this.radTimingTriple.Checked = false;
			this.radTimingQuad.Checked = false;
			this.udMetronome.Enabled = true;
			this.udMetronome_ValueChanged(null, null);
		}
	}

	// Token: 0x060030FC RID: 12540 RVA: 0x00024FB7 File Offset: 0x000231B7
	private void udMetronome_ValueChanged(object sender, EventArgs e)
	{
		if (!this.bool_1)
		{
			this.method_12((GEnum226)((int)this.udMetronome.Value));
			this.method_14();
		}
	}

	// Token: 0x060030FD RID: 12541 RVA: 0x0013DDA8 File Offset: 0x0013BFA8
	private void radSliderCustom_CheckedChanged(object sender, EventArgs e)
	{
		if (!this.bool_1 && this.radSliderCustom.Checked)
		{
			this.radSlider75.Checked = false;
			this.radSlider100.Checked = false;
			this.radSlider150.Checked = false;
			this.udSliderMultiplier.Enabled = true;
			this.method_14();
		}
	}

	// Token: 0x060030FE RID: 12542 RVA: 0x0013DE00 File Offset: 0x0013C000
	private void udSliderMultiplier_ValueChanged(object sender, EventArgs e)
	{
		if (!this.bool_1)
		{
			this.gclass572_0.gclass902_0.method_12((GEnum141)18, (GEnum140)0);
			this.gclass572_0.gclass902_0.method_22(this.gclass1539_1, false);
			this.gclass1539_1.double_0 = (double)(-100.0m / this.udSliderMultiplier.Value);
			this.method_14();
		}
	}

	// Token: 0x060030FF RID: 12543 RVA: 0x0013DE74 File Offset: 0x0013C074
	private void udBpm_ValueChanged(object sender, EventArgs e)
	{
		if (!this.bool_1)
		{
			this.gclass572_0.gclass902_0.method_12((GEnum141)18, (GEnum140)0);
			this.gclass572_0.gclass902_0.method_22(this.gclass1539_1, false);
			this.gclass1539_1.double_0 = 60000.0 / (double)this.udBpm.Value;
			this.method_14();
		}
	}

	// Token: 0x06003100 RID: 12544 RVA: 0x0013DEE0 File Offset: 0x0013C0E0
	private void udTimingOffset_ValueChanged(object sender, EventArgs e)
	{
		if (!this.bool_1)
		{
			this.gclass572_0.gclass902_0.method_12((GEnum141)0, (GEnum140)0);
			this.gclass572_0.gclass902_0.method_22(this.gclass1539_1, false);
			this.gclass1539_1.double_1 = (double)this.udTimingOffset.Value;
			this.method_17();
		}
	}

	// Token: 0x06003101 RID: 12545 RVA: 0x0013DF40 File Offset: 0x0013C140
	private void btnTimingUseCurrent_Click(object sender, EventArgs e)
	{
		this.gclass572_0.gclass902_0.method_12((GEnum141)0, (GEnum140)0);
		this.gclass572_0.gclass902_0.method_22(this.gclass1539_1, false);
		this.gclass1539_1.double_1 = (double)((GClass1519.int_4 >= 0) ? GClass1519.int_4 : 0);
		this.udTimingOffset.Value = (decimal)this.gclass1539_1.double_1;
		this.method_17();
	}

	// Token: 0x06003102 RID: 12546 RVA: 0x0013DFB4 File Offset: 0x0013C1B4
	private void udGameplayOffset_ValueChanged(object sender, EventArgs e)
	{
		if (!this.bool_1)
		{
			this.gclass572_0.gclass902_0.method_12((GEnum141)0, (GEnum140)0);
			this.gclass572_0.gclass902_0.method_22(this.gclass1539_1, false);
			this.gclass1539_1.double_1 = (double)this.udGameplayOffset.Value;
			this.method_17();
		}
	}

	// Token: 0x06003103 RID: 12547 RVA: 0x0013E014 File Offset: 0x0013C214
	private void btnGameplayUseCurrent_Click(object sender, EventArgs e)
	{
		this.gclass572_0.gclass902_0.method_12((GEnum141)0, (GEnum140)0);
		this.gclass572_0.gclass902_0.method_22(this.gclass1539_1, false);
		this.gclass1539_1.double_1 = (double)GClass1519.int_4;
		this.udGameplayOffset.Value = (decimal)this.gclass1539_1.double_1;
		this.method_17();
	}

	// Token: 0x06003104 RID: 12548 RVA: 0x0013E07C File Offset: 0x0013C27C
	private void chkInherit_CheckedChanged(object sender, EventArgs e)
	{
		if (!this.bool_1 && this.gclass1539_1 != null)
		{
			this.gclass572_0.gclass902_0.method_12((GEnum141)18, (GEnum140)0);
			foreach (GClass1539 gclass in this.list_2)
			{
				if (this.chkInherit.Checked)
				{
					if (gclass.method_0())
					{
						this.gclass572_0.gclass902_0.method_22(gclass, false);
						gclass.method_1(false);
					}
				}
				else
				{
					this.gclass572_0.gclass902_0.method_22(gclass, false);
					gclass.double_0 = this.method_13(gclass);
					gclass.method_1(true);
				}
			}
			this.chkInherit.ThreeState = false;
			this.method_14();
			this.method_24(true);
			return;
		}
	}

	// Token: 0x06003105 RID: 12549 RVA: 0x0013E164 File Offset: 0x0013C364
	private double method_13(GClass1539 gclass1539_4)
	{
		for (int i = this.list_0.IndexOf(gclass1539_4); i >= 0; i--)
		{
			GClass1539 gclass = this.list_0[i];
			if (gclass.method_0())
			{
				return gclass.double_0;
			}
		}
		return 500.0;
	}

	// Token: 0x06003106 RID: 12550 RVA: 0x0013E1B0 File Offset: 0x0013C3B0
	private void method_14()
	{
		this.bool_1 = true;
		if (this.listTimingPoints.SelectedIndices.Count == 0)
		{
			return;
		}
		Color backColor = GClass1607.smethod_4(Color.FromKnownColor(KnownColor.Control), Color.FromKnownColor(KnownColor.Window), 0.5f);
		foreach (object obj in this.listTimingPoints.SelectedIndices)
		{
			int num = (int)obj;
			ListViewItem listViewItem = this.method_20(this.list_0[num]);
			if (num % 2 == 0)
			{
				listViewItem.BackColor = backColor;
			}
			for (int i = 0; i < 6; i++)
			{
				this.listTimingPoints.Items[num].SubItems[i].Text = listViewItem.SubItems[i].Text;
				this.listTimingPoints.Items[num].SubItems[i].ForeColor = listViewItem.SubItems[i].ForeColor;
			}
			this.listTimingPoints.Items[num].ImageIndex = listViewItem.ImageIndex;
		}
		this.bool_1 = false;
	}

	// Token: 0x06003107 RID: 12551 RVA: 0x0013E300 File Offset: 0x0013C500
	private void method_15(bool bool_5)
	{
		this.bool_1 = true;
		int int_ = this.listTimingPoints.Items.IndexOf(this.listTimingPoints.TopItem);
		this.listTimingPoints.Items.Clear();
		if (this.list_2 == null)
		{
			bool_5 = false;
		}
		int index = 0;
		bool flag = false;
		Color backColor = GClass1607.smethod_4(Color.FromKnownColor(KnownColor.Control), Color.FromKnownColor(KnownColor.Window), 0.5f);
		foreach (GClass1539 gclass in this.list_0)
		{
			ListViewItem listViewItem = this.method_20(gclass);
			if (flag)
			{
				listViewItem.BackColor = backColor;
			}
			flag = !flag;
			if (bool_5)
			{
				int num = this.list_2.IndexOf(gclass, index);
				if (num >= 0)
				{
					listViewItem.Selected = true;
					index = num;
				}
			}
			this.listTimingPoints.Items.Add(listViewItem);
		}
		this.method_18(int_);
		this.bool_1 = false;
	}

	// Token: 0x06003108 RID: 12552 RVA: 0x0013E408 File Offset: 0x0013C608
	private void method_16()
	{
		Color color = GClass1607.smethod_4(Color.FromKnownColor(KnownColor.Control), Color.FromKnownColor(KnownColor.Window), 0.5f);
		Color color2 = Color.FromKnownColor(KnownColor.Window);
		bool flag = false;
		foreach (object obj in this.listTimingPoints.Items)
		{
			((ListViewItem)obj).BackColor = (flag ? color : color2);
			flag = !flag;
		}
	}

	// Token: 0x06003109 RID: 12553 RVA: 0x0013E498 File Offset: 0x0013C698
	private void method_17()
	{
		int int_ = this.listTimingPoints.Items.IndexOf(this.listTimingPoints.TopItem);
		this.list_0.Sort();
		this.list_2.Sort();
		GForm1.smethod_1(this.listTimingPoints);
		this.method_15(true);
		this.method_19(int_);
		GForm1.smethod_2(this.listTimingPoints);
		this.bool_1 = false;
	}

	// Token: 0x0600310A RID: 12554 RVA: 0x0013E504 File Offset: 0x0013C704
	private void method_18(int int_1)
	{
		int count = this.listTimingPoints.Items.Count;
		if (count == 0)
		{
			return;
		}
		if (int_1 < 0)
		{
			int_1 = 0;
		}
		if (int_1 >= count)
		{
			int_1 = count - 1;
		}
		try
		{
			this.listTimingPoints.EnsureVisible(int_1);
		}
		catch (ArgumentOutOfRangeException)
		{
		}
	}

	// Token: 0x0600310B RID: 12555 RVA: 0x0013E558 File Offset: 0x0013C758
	private void method_19(int int_1)
	{
		int count = this.listTimingPoints.Items.Count;
		if (count == 0)
		{
			return;
		}
		if (int_1 < 0)
		{
			int_1 = 0;
		}
		if (int_1 >= count)
		{
			int_1 = count - 1;
		}
		try
		{
			this.listTimingPoints.EnsureVisible(count - 1);
			this.listTimingPoints.EnsureVisible(int_1);
		}
		catch (ArgumentOutOfRangeException)
		{
		}
	}

	// Token: 0x0600310C RID: 12556 RVA: 0x0013E5BC File Offset: 0x0013C7BC
	private ListViewItem method_20(GClass1539 gclass1539_4)
	{
		if (gclass1539_4.method_0())
		{
			string[] array = new string[6];
			array[0] = string.Format("{0:00}:{1:00}:{2:000}", (int)gclass1539_4.double_1 / 60000, (int)gclass1539_4.double_1 % 60000 / 1000, (int)gclass1539_4.double_1 % 1000);
			array[1] = gclass1539_4.method_7().ToString("0.000");
			int num = (int)gclass1539_4.genum226_0;
			array[2] = num.ToString() + "/4";
			string str = this.method_21(gclass1539_4);
			string str2;
			if (gclass1539_4.genum224_0 <= GEnum224.Default)
			{
				str2 = string.Empty;
			}
			else
			{
				string str3 = ":C";
				num = (int)gclass1539_4.genum224_0;
				str2 = str3 + num.ToString();
			}
			array[3] = str + str2;
			array[4] = gclass1539_4.int_0.ToString() + "%";
			array[5] = (gclass1539_4.method_2() ? "☆" : string.Empty);
			return new ListViewItem(array, 0);
		}
		string[] array2 = new string[6];
		array2[0] = string.Format("{0:00}:{1:00}:{2:000}", (int)gclass1539_4.double_1 / 60000, (int)gclass1539_4.double_1 % 60000 / 1000, (int)gclass1539_4.double_1 % 1000);
		array2[1] = "x" + (-100.0 / gclass1539_4.double_0).ToString("0.00");
		array2[2] = string.Empty;
		string str4 = this.method_21(gclass1539_4);
		string str5;
		if (gclass1539_4.genum224_0 <= GEnum224.Default)
		{
			str5 = string.Empty;
		}
		else
		{
			string str6 = ":C";
			int genum224_ = (int)gclass1539_4.genum224_0;
			str5 = str6 + genum224_.ToString();
		}
		array2[3] = str4 + str5;
		array2[4] = gclass1539_4.int_0.ToString() + "%";
		array2[5] = (gclass1539_4.method_2() ? "☆" : string.Empty);
		return new ListViewItem(array2, 1);
	}

	// Token: 0x0600310D RID: 12557 RVA: 0x0013E7C0 File Offset: 0x0013C9C0
	private string method_21(GClass1539 gclass1539_4)
	{
		string result;
		switch (gclass1539_4.genum225_0)
		{
		case GEnum225.Normal:
			result = "N";
			break;
		case GEnum225.Soft:
			result = "S";
			break;
		case GEnum225.Drum:
			result = "D";
			break;
		default:
			result = "?";
			break;
		}
		return result;
	}

	// Token: 0x0600310E RID: 12558 RVA: 0x00024FDD File Offset: 0x000231DD
	private void listTimingPoints_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!this.bool_1)
		{
			this.method_30();
			this.bool_2 = true;
			this.bool_4 = true;
		}
	}

	// Token: 0x0600310F RID: 12559 RVA: 0x0013E808 File Offset: 0x0013CA08
	private void method_22(bool bool_5, bool bool_6)
	{
		List<GClass1539> list = new List<GClass1539>();
		List<GClass1539> list2 = new List<GClass1539>();
		foreach (GClass1539 gclass in this.list_0)
		{
			if (gclass.method_0())
			{
				if (bool_5)
				{
					list.Add(gclass);
				}
				else
				{
					list2.Add(gclass);
				}
			}
			else if (bool_6)
			{
				list.Add(gclass);
			}
			else
			{
				list2.Add(gclass);
			}
		}
		foreach (GClass1539 gclass2 in this.list_1)
		{
			if (gclass2.method_0())
			{
				if (bool_5)
				{
					list.Add(gclass2);
				}
				else
				{
					list2.Add(gclass2);
				}
			}
			else if (bool_6)
			{
				list.Add(gclass2);
			}
			else
			{
				list2.Add(gclass2);
			}
		}
		list.Sort();
		list2.Sort();
		this.list_0 = list;
		this.list_1 = list2;
	}

	// Token: 0x06003110 RID: 12560 RVA: 0x00024FFB File Offset: 0x000231FB
	private void listTimingPoints_ItemActivate(object sender, EventArgs e)
	{
		if (this.gclass1539_1 != null)
		{
			GClass1519.smethod_3((int)this.gclass1539_1.double_1, false, false);
		}
	}

	// Token: 0x06003111 RID: 12561 RVA: 0x00025018 File Offset: 0x00023218
	private void listTimingPoints_Click(object sender, EventArgs e)
	{
		if (this.bool_4)
		{
			this.method_24(true);
		}
		this.listTimingPoints.Focus();
	}

	// Token: 0x06003112 RID: 12562 RVA: 0x00025018 File Offset: 0x00023218
	private void listTimingPoints_KeyUp(object sender, KeyEventArgs e)
	{
		if (this.bool_4)
		{
			this.method_24(true);
		}
		this.listTimingPoints.Focus();
	}

	// Token: 0x06003113 RID: 12563 RVA: 0x0013E920 File Offset: 0x0013CB20
	private bool method_23(GClass1539 gclass1539_4)
	{
		GClass1539 gclass = (this.list_1.Count == 0) ? this.list_0[0] : ((this.list_0.Count != 0) ? ((this.list_0[0].double_1 < this.list_1[0].double_1) ? this.list_0[0] : this.list_1[0]) : this.list_1[0]);
		return gclass1539_4 == gclass;
	}

	// Token: 0x06003114 RID: 12564 RVA: 0x00025035 File Offset: 0x00023235
	private void listTimingPoints_Leave(object sender, EventArgs e)
	{
		if (this.bool_4)
		{
			this.method_24(true);
		}
	}

	// Token: 0x06003115 RID: 12565 RVA: 0x0013E9A8 File Offset: 0x0013CBA8
	private void radSamplesetDefault_CheckedChanged(object sender, EventArgs e)
	{
		if (!this.bool_1 && this.radSamplesetDefault.Checked)
		{
			this.radSamplesetCustom1.Checked = false;
			this.radSamplesetCustom2.Checked = false;
			this.gclass572_0.gclass902_0.method_12((GEnum141)22, (GEnum140)0);
			this.gclass572_0.gclass902_0.method_23<GClass1539>(this.list_2, false);
			foreach (GClass1539 gclass in this.list_2)
			{
				gclass.genum224_0 = GEnum224.Default;
			}
			this.method_14();
			return;
		}
	}

	// Token: 0x06003116 RID: 12566 RVA: 0x0013EA5C File Offset: 0x0013CC5C
	private void radSamplesetCustom1_CheckedChanged(object sender, EventArgs e)
	{
		if (!this.bool_1 && this.radSamplesetCustom1.Checked)
		{
			this.radSamplesetDefault.Checked = false;
			this.radSamplesetCustom2.Checked = false;
			this.gclass572_0.gclass902_0.method_12((GEnum141)22, (GEnum140)0);
			this.gclass572_0.gclass902_0.method_23<GClass1539>(this.list_2, false);
			foreach (GClass1539 gclass in this.list_2)
			{
				gclass.genum224_0 = GEnum224.Custom1;
			}
			this.method_14();
			return;
		}
	}

	// Token: 0x06003117 RID: 12567 RVA: 0x0013EB10 File Offset: 0x0013CD10
	private void nudCustom_ValueChanged(object sender, EventArgs e)
	{
		if (!this.radSamplesetCustom2.Checked)
		{
			return;
		}
		foreach (GClass1539 gclass in this.list_2)
		{
			gclass.genum224_0 = (GEnum224)((int)this.nudCustom.Value);
		}
		this.method_14();
	}

	// Token: 0x06003118 RID: 12568 RVA: 0x0013EB88 File Offset: 0x0013CD88
	private void tbVolume_ValueChanged(object sender, EventArgs e)
	{
		if (this.bool_1)
		{
			return;
		}
		this.bool_1 = true;
		this.udVolume.Value = this.tbVolume.Value;
		this.bool_1 = false;
		this.gclass572_0.gclass902_0.method_12((GEnum141)19, (GEnum140)0);
		this.gclass572_0.gclass902_0.method_23<GClass1539>(this.list_2, false);
		foreach (GClass1539 gclass in this.list_2)
		{
			gclass.int_0 = this.tbVolume.Value;
		}
		this.method_14();
	}

	// Token: 0x06003119 RID: 12569 RVA: 0x00025046 File Offset: 0x00023246
	private void button1_Click(object sender, EventArgs e)
	{
		GClass1519.smethod_29(new GStruct146(GEnum223.Normal, this.gclass1539_1.genum225_0, this.gclass1539_1.genum224_0, this.gclass1539_1.int_0, GEnum225.None), 0f, false);
	}

	// Token: 0x0600311A RID: 12570 RVA: 0x0002507B File Offset: 0x0002327B
	private void button2_Click(object sender, EventArgs e)
	{
		GClass1519.smethod_29(new GStruct146(GEnum223.Whistle, this.gclass1539_1.genum225_0, this.gclass1539_1.genum224_0, this.gclass1539_1.int_0, GEnum225.None), 0f, false);
	}

	// Token: 0x0600311B RID: 12571 RVA: 0x000250B0 File Offset: 0x000232B0
	private void button3_Click(object sender, EventArgs e)
	{
		GClass1519.smethod_29(new GStruct146(GEnum223.Finish, this.gclass1539_1.genum225_0, this.gclass1539_1.genum224_0, this.gclass1539_1.int_0, GEnum225.None), 0f, false);
	}

	// Token: 0x0600311C RID: 12572 RVA: 0x000250E5 File Offset: 0x000232E5
	private void button4_Click(object sender, EventArgs e)
	{
		GClass1519.smethod_29(new GStruct146(GEnum223.Clap, this.gclass1539_1.genum225_0, this.gclass1539_1.genum224_0, this.gclass1539_1.int_0, GEnum225.None), 0f, false);
	}

	// Token: 0x0600311D RID: 12573 RVA: 0x0013EC48 File Offset: 0x0013CE48
	private void method_24(bool bool_5)
	{
		this.bool_4 = false;
		if (this.gclass1539_1 == null)
		{
			this.tabsLeft.Enabled = false;
			this.chkInherit.Enabled = false;
			this.toolRemove.Enabled = false;
			return;
		}
		this.tabsLeft.Enabled = true;
		this.chkInherit.Enabled = true;
		this.toolRemove.Enabled = true;
		if (bool_5)
		{
			GForm1.smethod_1(this.tabsLeft);
		}
		this.bool_1 = true;
		bool flag = false;
		bool flag2 = this.list_2.Count > 1;
		if (flag2)
		{
			bool flag3 = this.tabsLeft.SelectedIndex == 0;
			if (!this.tabsLeft.TabPages.Contains(this.tabBulk))
			{
				this.tabsLeft.TabPages.Insert(0, this.tabBulk);
			}
			if (flag3)
			{
				this.tabsLeft.SelectedIndex = 0;
			}
			this.tabsLeft.TabPages.Remove(this.tabTiming);
			this.tabsLeft.TabPages.Remove(this.tabGameplay);
		}
		else if (flag = this.gclass1539_1.method_0())
		{
			bool flag4 = this.tabsLeft.SelectedIndex == 0;
			if (!this.tabsLeft.TabPages.Contains(this.tabTiming))
			{
				this.tabsLeft.TabPages.Insert(0, this.tabTiming);
			}
			if (flag4)
			{
				this.tabsLeft.SelectedIndex = 0;
			}
			this.tabsLeft.TabPages.Remove(this.tabGameplay);
			this.tabsLeft.TabPages.Remove(this.tabBulk);
		}
		else
		{
			bool flag5 = this.tabsLeft.SelectedIndex == 0;
			if (!this.tabsLeft.TabPages.Contains(this.tabGameplay))
			{
				this.tabsLeft.TabPages.Insert(0, this.tabGameplay);
			}
			if (flag5)
			{
				this.tabsLeft.SelectedIndex = 0;
			}
			this.tabsLeft.TabPages.Remove(this.tabTiming);
			this.tabsLeft.TabPages.Remove(this.tabBulk);
		}
		if (flag2)
		{
			this.udBulkMove.Value = 0m;
			bool enabled = this.gclass1539_2 != null;
			bool flag6 = this.gclass1539_3 != null;
			this.grpBulkTimeSignature.Enabled = enabled;
			this.radBulkTimingTriple.Enabled = enabled;
			this.radBulkTimingQuad.Enabled = enabled;
			this.radBulkCustomSignature.Enabled = enabled;
			this.udBulkMetronome.Enabled = enabled;
			this.grpBulkDifficulty.Enabled = flag6;
			this.radBulkSlider75.Enabled = flag6;
			this.radBulkSlider100.Enabled = flag6;
			this.radBulkSlider150.Enabled = flag6;
			this.radBulkSliderCustom.Enabled = flag6;
			this.udBulkSliderMultiplier.Enabled = flag6;
			if (this.list_2.TrueForAll((GClass1539 gclass1539_4) => !gclass1539_4.method_0() || gclass1539_4.genum226_0 == this.gclass1539_1.genum226_0))
			{
				this.method_28(this.gclass1539_1.genum226_0, this.radBulkTimingTriple, this.radBulkTimingQuad, this.radBulkCustomSignature, this.udBulkMetronome);
			}
			else
			{
				this.method_29(this.radBulkTimingTriple, this.radBulkTimingQuad, this.radBulkCustomSignature, this.udBulkMetronome);
			}
			if (flag6)
			{
				if (this.list_2.TrueForAll(new Predicate<GClass1539>(this.method_32)))
				{
					this.method_26(this.gclass1539_3.double_0, this.radBulkSlider75, this.radBulkSlider100, this.radBulkSlider150, this.radBulkSliderCustom, this.udBulkSliderMultiplier);
				}
				else
				{
					this.method_27(this.radBulkSlider75, this.radBulkSlider100, this.radBulkSlider150, this.radBulkSliderCustom, this.udBulkSliderMultiplier);
				}
			}
		}
		else if (flag)
		{
			this.udTimingOffset.Value = this.method_25(this.gclass1539_1.double_1, this.udTimingOffset.Minimum, this.udTimingOffset.Maximum);
			this.udBpm.Value = this.method_25(this.gclass1539_1.method_7(), this.udBpm.Minimum, this.udBpm.Maximum);
			this.method_28(this.gclass1539_1.genum226_0, this.radTimingTriple, this.radTimingQuad, this.radCustomSignature, this.udMetronome);
		}
		else
		{
			this.udGameplayOffset.Value = this.method_25(this.gclass1539_1.double_1, this.udGameplayOffset.Minimum, this.udGameplayOffset.Maximum);
			this.method_26(this.gclass1539_1.double_0, this.radSlider75, this.radSlider100, this.radSlider150, this.radSliderCustom, this.udSliderMultiplier);
		}
		if (this.list_2.TrueForAll(new Predicate<GClass1539>(this.method_33)))
		{
			try
			{
				this.listSampleset.SelectedItem = this.gclass1539_1.genum225_0.ToString();
				goto IL_4DB;
			}
			catch (Exception)
			{
				this.listSampleset.SelectedItems.Clear();
				goto IL_4DB;
			}
		}
		this.listSampleset.SelectedItems.Clear();
		IL_4DB:
		if (this.list_2.TrueForAll(new Predicate<GClass1539>(this.method_34)))
		{
			this.radSamplesetDefault.Checked = (this.gclass1539_1.genum224_0 == GEnum224.Default);
			this.radSamplesetCustom1.Checked = (this.gclass1539_1.genum224_0 == GEnum224.Custom1);
			this.nudCustom.Enabled = (this.radSamplesetCustom2.Checked = (this.gclass1539_1.genum224_0 >= GEnum224.Custom2));
			this.nudCustom.Value = Math.Max(2, Math.Min((int)this.gclass1539_1.genum224_0, 100));
		}
		else
		{
			this.radSamplesetDefault.Checked = false;
			this.radSamplesetCustom1.Checked = false;
			Control control = this.nudCustom;
			this.radSamplesetCustom2.Checked = false;
			control.Enabled = false;
		}
		this.tbVolume.Value = Math.Min(100, Math.Max(5, this.gclass1539_1.int_0));
		this.udVolume.Value = this.gclass1539_1.int_0;
		if (this.list_2.TrueForAll((GClass1539 gclass1539_4) => gclass1539_4.method_2() == this.gclass1539_1.method_2()))
		{
			this.chkKiai.CheckState = (this.gclass1539_1.method_2() ? CheckState.Checked : CheckState.Unchecked);
			this.chkKiai.ThreeState = false;
		}
		else
		{
			this.chkKiai.CheckState = CheckState.Indeterminate;
		}
		this.chkKiai.Enabled = (this.chkKiai.CheckState != CheckState.Unchecked || (this.list_2.Count == 1 && !this.method_23(this.list_2[0])) || this.list_2.Count > 1);
		this.chkOmitBarline.Enabled = this.list_2.Exists(new Predicate<GClass1539>(TimingEntry.GClass918.instance.method_0));
		if (this.list_2.TrueForAll(new Predicate<GClass1539>(this.method_35)))
		{
			this.chkOmitBarline.CheckState = (((this.gclass1539_1.genum227_0 & (GEnum227)8) > (GEnum227)0) ? CheckState.Checked : CheckState.Unchecked);
			this.chkOmitBarline.ThreeState = false;
		}
		else
		{
			this.chkOmitBarline.CheckState = CheckState.Indeterminate;
		}
		if (this.list_2.TrueForAll(new Predicate<GClass1539>(this.method_36)))
		{
			this.chkInherit.CheckState = ((!this.gclass1539_1.method_0()) ? CheckState.Checked : CheckState.Unchecked);
			this.chkInherit.ThreeState = false;
		}
		else
		{
			this.chkInherit.CheckState = CheckState.Indeterminate;
		}
		this.bool_1 = false;
		if (bool_5)
		{
			GForm1.smethod_2(this.tabsLeft);
		}
	}

	// Token: 0x0600311E RID: 12574 RVA: 0x0002511A File Offset: 0x0002331A
	private decimal method_25(double double_0, decimal decimal_0, decimal decimal_1)
	{
		if (double.IsNaN(double_0))
		{
			return decimal_0;
		}
		if (double.IsNegativeInfinity(double_0))
		{
			return decimal_0;
		}
		if (double.IsPositiveInfinity(double_0))
		{
			return decimal_1;
		}
		return (decimal)Math.Min((double)decimal_1, Math.Max((double)decimal_0, double_0));
	}

	// Token: 0x0600311F RID: 12575 RVA: 0x0013F3CC File Offset: 0x0013D5CC
	private void method_26(double double_0, RadioButton radioButton_0, RadioButton radioButton_1, RadioButton radioButton_2, RadioButton radioButton_3, NumericUpDown numericUpDown_0)
	{
		radioButton_0.Checked = (double_0 == -133.333333333333);
		radioButton_1.Checked = (double_0 == -100.0);
		radioButton_2.Checked = (double_0 == -66.6666666666667);
		radioButton_3.Checked = (double_0 != -133.333333333333 && double_0 != -100.0 && double_0 != -66.6666666666667);
		numericUpDown_0.Enabled = radioButton_3.Checked;
		decimal num = (decimal)(-100.0 / double_0);
		GEnum149 genum149_ = this.gclass572_0.genum149_0;
		if (genum149_ != GEnum149.Taiko)
		{
			if (genum149_ != GEnum149.OsuMania)
			{
				numericUpDown_0.Minimum = Math.Min(0.1m, num);
				numericUpDown_0.Maximum = Math.Max(10.0m, num);
				goto IL_FD;
			}
		}
		numericUpDown_0.Minimum = Math.Min(0.01m, num);
		numericUpDown_0.Maximum = Math.Max(10.0m, num);
		IL_FD:
		numericUpDown_0.Value = num;
	}

	// Token: 0x06003120 RID: 12576 RVA: 0x0013F4E0 File Offset: 0x0013D6E0
	private void method_27(RadioButton radioButton_0, RadioButton radioButton_1, RadioButton radioButton_2, RadioButton radioButton_3, NumericUpDown numericUpDown_0)
	{
		radioButton_0.Checked = false;
		radioButton_1.Checked = false;
		radioButton_2.Checked = false;
		radioButton_3.Checked = false;
		numericUpDown_0.Enabled = false;
		GEnum149 genum149_ = this.gclass572_0.genum149_0;
		if (genum149_ != GEnum149.Taiko)
		{
			if (genum149_ != GEnum149.OsuMania)
			{
				numericUpDown_0.Minimum = 0.1m;
				numericUpDown_0.Maximum = 10.0m;
				goto IL_83;
			}
		}
		numericUpDown_0.Minimum = 0.01m;
		numericUpDown_0.Maximum = 10.0m;
		IL_83:
		numericUpDown_0.Value = 1.0m;
	}

	// Token: 0x06003121 RID: 12577 RVA: 0x0013F584 File Offset: 0x0013D784
	private void method_28(GEnum226 genum226_0, RadioButton radioButton_0, RadioButton radioButton_1, RadioButton radioButton_2, NumericUpDown numericUpDown_0)
	{
		int num = 5;
		if (genum226_0 != (GEnum226)3)
		{
			if (genum226_0 != (GEnum226)4)
			{
				num = (int)genum226_0;
				radioButton_2.Checked = true;
				numericUpDown_0.Enabled = true;
				radioButton_0.Checked = false;
				radioButton_1.Checked = false;
			}
			else
			{
				radioButton_1.Checked = true;
				radioButton_0.Checked = false;
				radioButton_2.Checked = false;
				numericUpDown_0.Enabled = false;
			}
		}
		else
		{
			radioButton_0.Checked = true;
			radioButton_1.Checked = false;
			radioButton_2.Checked = false;
			numericUpDown_0.Enabled = false;
		}
		numericUpDown_0.Minimum = Math.Min(5, num);
		numericUpDown_0.Maximum = Math.Max(7, num);
		numericUpDown_0.Value = num;
	}

	// Token: 0x06003122 RID: 12578 RVA: 0x0013F630 File Offset: 0x0013D830
	private void method_29(RadioButton radioButton_0, RadioButton radioButton_1, RadioButton radioButton_2, NumericUpDown numericUpDown_0)
	{
		radioButton_0.Checked = false;
		radioButton_1.Checked = false;
		radioButton_2.Checked = false;
		numericUpDown_0.Enabled = false;
		numericUpDown_0.Minimum = 5m;
		numericUpDown_0.Maximum = 7m;
		numericUpDown_0.Value = 5m;
	}

	// Token: 0x06003123 RID: 12579 RVA: 0x0013F684 File Offset: 0x0013D884
	private void method_30()
	{
		this.list_2 = new List<GClass1539>();
		this.gclass1539_2 = null;
		this.gclass1539_3 = null;
		if (this.listTimingPoints.SelectedIndices.Count == 0)
		{
			this.gclass1539_1 = null;
			return;
		}
		foreach (object obj in this.listTimingPoints.SelectedIndices)
		{
			int index = (int)obj;
			this.list_2.Add(this.list_0[index]);
			if (this.gclass1539_2 == null || this.gclass1539_3 == null)
			{
				if (this.list_0[index].method_0())
				{
					if (this.gclass1539_2 == null)
					{
						this.gclass1539_2 = this.list_0[index];
					}
				}
				else if (this.gclass1539_3 == null)
				{
					this.gclass1539_3 = this.list_0[index];
				}
			}
		}
		this.gclass1539_1 = this.list_2[0];
	}

	// Token: 0x06003124 RID: 12580 RVA: 0x0013F794 File Offset: 0x0013D994
	private List<GClass1539> method_31()
	{
		TimingEntry.GClass919 gclass = new TimingEntry.GClass919();
		if (this.list_2.Count == 0)
		{
			return new List<GClass1539>();
		}
		gclass.gclass1539_0 = this.list_2.Last<GClass1539>();
		gclass.gclass1539_1 = (this.gclass1539_2 ?? gclass.gclass1539_0);
		gclass.gclass1539_2 = this.list_0.Find(new Predicate<GClass1539>(gclass.method_0));
		return this.list_0.SkipWhile(new Func<GClass1539, bool>(gclass.method_1)).TakeWhile(new Func<GClass1539, bool>(gclass.method_2)).ToList<GClass1539>();
	}

	// Token: 0x06003125 RID: 12581 RVA: 0x00025158 File Offset: 0x00023358
	private bool method_32(GClass1539 gclass1539_4)
	{
		return gclass1539_4.method_0() || gclass1539_4.double_0 == this.gclass1539_3.double_0;
	}

	// Token: 0x06003126 RID: 12582 RVA: 0x00025177 File Offset: 0x00023377
	private bool method_33(GClass1539 gclass1539_4)
	{
		return gclass1539_4.genum225_0 == this.gclass1539_1.genum225_0;
	}

	// Token: 0x06003127 RID: 12583 RVA: 0x0002518C File Offset: 0x0002338C
	private bool method_34(GClass1539 gclass1539_4)
	{
		return gclass1539_4.genum224_0 == this.gclass1539_1.genum224_0;
	}

	// Token: 0x06003128 RID: 12584 RVA: 0x000251A1 File Offset: 0x000233A1
	private bool method_35(GClass1539 gclass1539_4)
	{
		return (gclass1539_4.genum227_0 & (GEnum227)8) == (this.gclass1539_1.genum227_0 & (GEnum227)8);
	}

	// Token: 0x06003129 RID: 12585 RVA: 0x000251BA File Offset: 0x000233BA
	private bool method_36(GClass1539 gclass1539_4)
	{
		return gclass1539_4.method_0() == this.gclass1539_1.method_0();
	}

	// Token: 0x040023D2 RID: 9170
	private readonly GClass572 gclass572_0;

	// Token: 0x040023D3 RID: 9171
	private readonly GEnum144 genum144_0;

	// Token: 0x040023D4 RID: 9172
	private GClass1539 gclass1539_0;

	// Token: 0x040023D5 RID: 9173
	private List<GClass1539> list_0;

	// Token: 0x040023D6 RID: 9174
	private List<GClass1539> list_1;

	// Token: 0x040023D7 RID: 9175
	private List<GClass1539> list_2;

	// Token: 0x040023D8 RID: 9176
	private GClass1539 gclass1539_1;

	// Token: 0x040023D9 RID: 9177
	private GClass1539 gclass1539_2;

	// Token: 0x040023DA RID: 9178
	private GClass1539 gclass1539_3;

	// Token: 0x040023DB RID: 9179
	private bool bool_1;

	// Token: 0x040023DC RID: 9180
	private bool bool_2;

	// Token: 0x040023DD RID: 9181
	private bool bool_3;

	// Token: 0x040023DE RID: 9182
	private int int_0 = -1;

	// Token: 0x040023DF RID: 9183
	private bool bool_4;

	// Token: 0x02000646 RID: 1606
	[Serializable]
	public sealed class GClass918
	{
		// Token: 0x0600313D RID: 12605 RVA: 0x0002521A File Offset: 0x0002341A
		internal bool method_0(GClass1539 gclass1539_0)
		{
			return gclass1539_0.method_0();
		}

		// Token: 0x0400244A RID: 9290
		public static readonly TimingEntry.GClass918 instance = new TimingEntry.GClass918();

		// Token: 0x0400244B RID: 9291
		public static Predicate<GClass1539> cachedIsTimingChange;
	}

	// Token: 0x02000647 RID: 1607
	public sealed class GClass919
	{
		// Token: 0x06003140 RID: 12608 RVA: 0x0002522E File Offset: 0x0002342E
		internal bool method_0(GClass1539 gclass1539_3)
		{
			return gclass1539_3.method_0() && gclass1539_3.double_1 > this.gclass1539_0.double_1;
		}

		// Token: 0x06003141 RID: 12609 RVA: 0x0002524D File Offset: 0x0002344D
		internal bool method_1(GClass1539 gclass1539_3)
		{
			return !gclass1539_3.Equals(this.gclass1539_1);
		}

		// Token: 0x06003142 RID: 12610 RVA: 0x0002525E File Offset: 0x0002345E
		internal bool method_2(GClass1539 gclass1539_3)
		{
			return this.gclass1539_2 == null || !gclass1539_3.Equals(this.gclass1539_2);
		}

		// Token: 0x0400244C RID: 9292
		public GClass1539 gclass1539_0;

		// Token: 0x0400244D RID: 9293
		public GClass1539 gclass1539_1;

		// Token: 0x0400244E RID: 9294
		public GClass1539 gclass1539_2;
	}
}
