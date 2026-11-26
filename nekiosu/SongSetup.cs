using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

// Token: 0x02000642 RID: 1602
public sealed partial class SongSetup : GForm1
{
	// Token: 0x0600309F RID: 12447 RVA: 0x00131360 File Offset: 0x0012F560
	private void buttonHit_Click(object sender, EventArgs e)
	{
		GStruct146 gstruct146_ = this.method_8();
		gstruct146_.genum223_0 = GEnum223.Normal;
		GClass1519.smethod_29(gstruct146_, 0f, false);
	}

	// Token: 0x060030A0 RID: 12448 RVA: 0x00131388 File Offset: 0x0012F588
	private void buttonWhistle_Click(object sender, EventArgs e)
	{
		GStruct146 gstruct146_ = this.method_8();
		gstruct146_.genum223_0 = GEnum223.Whistle;
		GClass1519.smethod_29(gstruct146_, 0f, false);
	}

	// Token: 0x060030A1 RID: 12449 RVA: 0x001313B0 File Offset: 0x0012F5B0
	private void buttonFinish_Click(object sender, EventArgs e)
	{
		GStruct146 gstruct146_ = this.method_8();
		gstruct146_.genum223_0 = GEnum223.Finish;
		GClass1519.smethod_29(gstruct146_, 0f, false);
	}

	// Token: 0x060030A2 RID: 12450 RVA: 0x001313D8 File Offset: 0x0012F5D8
	private void buttonClap_Click(object sender, EventArgs e)
	{
		GStruct146 gstruct146_ = this.method_8();
		gstruct146_.genum223_0 = GEnum223.Clap;
		GClass1519.smethod_29(gstruct146_, 0f, false);
	}

	// Token: 0x060030A3 RID: 12451 RVA: 0x00024D32 File Offset: 0x00022F32
	private void linkLabel4_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		GClass1187.smethod_52(GClass1285.smethod_20());
	}

	// Token: 0x060030A4 RID: 12452 RVA: 0x00024D3E File Offset: 0x00022F3E
	private void volume1_Scroll(object sender, EventArgs e)
	{
		this.method_12((TrackBar)sender, 1.0);
		this.allowedModes_TextChanged(null, null);
	}

	// Token: 0x060030A5 RID: 12453 RVA: 0x00024D5D File Offset: 0x00022F5D
	private void sampleCustom_CheckedChanged(object sender, EventArgs e)
	{
		this.allowedModes_TextChanged(null, null);
	}

	// Token: 0x060030A6 RID: 12454 RVA: 0x00024D67 File Offset: 0x00022F67
	private void linkLabel5_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		GClass1187.smethod_52(GClass1285.smethod_21());
	}

	// Token: 0x060030A7 RID: 12455 RVA: 0x00024D73 File Offset: 0x00022F73
	private void buttonSampleReset_Click(object sender, EventArgs e)
	{
		this.hideSampleSettings.Visible = false;
		this.bool_3 = true;
		this.allowedModes_TextChanged(null, null);
	}

	// Token: 0x060030A8 RID: 12456 RVA: 0x00024D90 File Offset: 0x00022F90
	private void buttonVolumeReset_Click(object sender, EventArgs e)
	{
		this.hideSampleVolume.Visible = false;
		this.bool_4 = true;
		this.allowedModes_TextChanged(null, null);
	}

	// Token: 0x060030A9 RID: 12457 RVA: 0x00024DAD File Offset: 0x00022FAD
	private void checkCountdown_CheckedChanged(object sender, EventArgs e)
	{
		this.panelCountdownRate.Enabled = this.checkCountdown.Checked;
		this.allowedModes_TextChanged(null, null);
	}

	// Token: 0x060030AA RID: 12458 RVA: 0x00131400 File Offset: 0x0012F600
	private GStruct146 method_8()
	{
		GEnum224 genum224_ = GEnum224.Default;
		GEnum225 genum225_;
		if (this.bool_3)
		{
			genum225_ = ((this.listSampleset.SelectedItem != null) ? ((GEnum225)Enum.Parse(typeof(GEnum225), this.listSampleset.SelectedItem.ToString())) : GEnum225.None);
			if (this.sampleCustom.Checked)
			{
				genum224_ = GEnum224.Custom1;
			}
		}
		else
		{
			genum225_ = GClass1519.smethod_72().genum225_0;
			genum224_ = GClass1519.smethod_72().genum224_0;
		}
		int int_ = (!this.bool_4) ? GClass1519.smethod_72().int_0 : this.volume1.Value;
		return new GStruct146(GEnum223.None, genum225_, genum224_, int_, GEnum225.None);
	}

	// Token: 0x060030AB RID: 12459 RVA: 0x001314A4 File Offset: 0x0012F6A4
	private int method_9()
	{
		int num = 0;
		while (num < 8 && this.gclass914_0[num].bool_1)
		{
			num++;
		}
		return num;
	}

	// Token: 0x060030AC RID: 12460 RVA: 0x001314D0 File Offset: 0x0012F6D0
	private void method_10()
	{
		int num = this.method_9();
		if (this.buttonAddCombo.Visible = (num < 8))
		{
			this.buttonAddCombo.Location = this.gclass914_0[num].Location;
		}
		this.buttonRemoveCombo.Enabled = (num > 2);
		this.buttonAddCombo.Enabled = (num < 8);
	}

	// Token: 0x060030AD RID: 12461 RVA: 0x00131530 File Offset: 0x0012F730
	private void backgroundColour_Click(object sender, EventArgs e)
	{
		this.colorDialog_0.Color = this.backgroundColour.BackColor;
		if (this.colorDialog_0.ShowDialog() == DialogResult.OK)
		{
			this.backgroundColour.method_1(this.colorDialog_0.Color);
			this.allowedModes_TextChanged(null, null);
		}
	}

	// Token: 0x060030AE RID: 12462 RVA: 0x00131580 File Offset: 0x0012F780
	internal SongSetup(bool bool_7, bool bool_8)
	{
		this.bool_1 = bool_7;
		this.bool_2 = bool_8;
		this.gclass572_0 = GClass572.gclass572_0;
		this.InitializeComponent();
		if (Application.RenderWithVisualStyles)
		{
			foreach (object obj in this.tabControl1.TabPages)
			{
				((TabPage)obj).BackColor = SystemColors.ControlLightLight;
			}
			foreach (object obj2 in base.Controls)
			{
				Control control = (Control)obj2;
				if (control is TrackBar)
				{
					((TrackBar)control).BackColor = SystemColors.ControlLightLight;
				}
			}
		}
		base.DialogResult = DialogResult.Cancel;
	}

	// Token: 0x060030AF RID: 12463 RVA: 0x00131680 File Offset: 0x0012F880
	private void allowedModes_TextChanged(object sender, EventArgs e)
	{
		this.bool_6 = true;
		this.buttonOk.Enabled = (this.title.Text.Length > 0 && this.artist.Text.Length > 0 && this.version.Text.Length > 0 && this.creator.Text.Length > 0);
	}

	// Token: 0x060030B2 RID: 12466 RVA: 0x00024DEC File Offset: 0x00022FEC
	private void SongSetup_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.ShiftKey || e.KeyCode == Keys.LShiftKey || e.KeyCode == Keys.RShiftKey)
		{
			this.bool_5 = true;
			e.Handled = true;
		}
	}

	// Token: 0x060030B3 RID: 12467 RVA: 0x00024E20 File Offset: 0x00023020
	private void SongSetup_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.ShiftKey || e.KeyCode == Keys.LShiftKey || e.KeyCode == Keys.RShiftKey)
		{
			this.bool_5 = false;
			e.Handled = true;
		}
	}

	// Token: 0x060030B4 RID: 12468 RVA: 0x00137130 File Offset: 0x00135330
	private void hpDrainRate_Scroll(object sender, EventArgs e)
	{
		TrackBar trackBar = sender as TrackBar;
		if (!this.bool_5)
		{
			trackBar.Value = (int)Math.Round((double)trackBar.Value / 10.0) * 10;
		}
		this.method_12(trackBar, 0.1);
		this.allowedModes_TextChanged(null, null);
	}

	// Token: 0x060030B5 RID: 12469 RVA: 0x00137130 File Offset: 0x00135330
	private void approachRate_Scroll(object sender, EventArgs e)
	{
		TrackBar trackBar = sender as TrackBar;
		if (!this.bool_5)
		{
			trackBar.Value = (int)Math.Round((double)trackBar.Value / 10.0) * 10;
		}
		this.method_12(trackBar, 0.1);
		this.allowedModes_TextChanged(null, null);
	}

	// Token: 0x060030B6 RID: 12470 RVA: 0x00137184 File Offset: 0x00135384
	private void method_11(TrackBar trackBar_0, float float_0, float float_1, float float_2, double double_0)
	{
		float_0 = Math.Max(0f, Math.Min(10f, float_0));
		if (float_0 <= float_1)
		{
			trackBar_0.Minimum = (int)Math.Round((double)float_0 * double_0);
		}
		else
		{
			trackBar_0.Minimum = (int)Math.Round((double)float_1 * double_0);
		}
		if (float_0 >= float_2)
		{
			trackBar_0.Maximum = (int)Math.Round((double)float_0 * double_0);
		}
		else
		{
			trackBar_0.Maximum = (int)Math.Round((double)float_2 * double_0);
		}
		trackBar_0.Value = (int)Math.Round((double)float_0 * double_0);
	}

	// Token: 0x060030B7 RID: 12471 RVA: 0x0013720C File Offset: 0x0013540C
	private void stackLeniency_MouseDown(object sender, MouseEventArgs e)
	{
		if ((sender == this.circleSize && this.allowedModes.SelectedIndex == 3) || sender == this.stackLeniency)
		{
			this.method_12((TrackBar)sender, 1.0);
			return;
		}
		this.method_12((TrackBar)sender, 0.1);
	}

	// Token: 0x060030B8 RID: 12472 RVA: 0x00137264 File Offset: 0x00135464
	private void method_12(TrackBar trackBar_0, double double_0)
	{
		this.toolTip_0.Show(((double)trackBar_0.Value * double_0).ToString(), this.tabPage4, trackBar_0.Right + 2, trackBar_0.Top + 4);
	}

	// Token: 0x060030B9 RID: 12473 RVA: 0x00024E54 File Offset: 0x00023054
	private void stackLeniency_MouseCaptureChanged(object sender, EventArgs e)
	{
		this.toolTip_0.Hide(this.tabPage4);
		this.toolTip_0.RemoveAll();
	}

	// Token: 0x060030BA RID: 12474 RVA: 0x00024D3E File Offset: 0x00022F3E
	private void stackLeniency_Scroll(object sender, EventArgs e)
	{
		this.method_12((TrackBar)sender, 1.0);
		this.allowedModes_TextChanged(null, null);
	}

	// Token: 0x060030BB RID: 12475 RVA: 0x001372A4 File Offset: 0x001354A4
	private void tabPage4_Enter(object sender, EventArgs e)
	{
		if (this.allowedModes.SelectedIndex == 3)
		{
			this.label13.Text = "Key Count";
			this.lblCircleSizeDescr.Text = "The column count";
			this.circleSize.TickFrequency = 1;
			this.label12.Text = "1";
			this.label10.Text = string.Empty;
			this.label11.Text = "      9";
			this.approachRate.Enabled = false;
			return;
		}
		this.label13.Text = "Circle Size";
		this.lblCircleSizeDescr.Text = "The radial size of hit circles and sliders";
		this.circleSize.TickFrequency = 10;
		this.label12.Text = "Large";
		this.label10.Text = "Normal";
		this.label11.Text = "Small";
		this.approachRate.Enabled = true;
	}

	// Token: 0x060030BC RID: 12476 RVA: 0x00137394 File Offset: 0x00135594
	private void allowedModes_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (this.allowedModes.SelectedIndex == 3)
		{
			this.method_11(this.circleSize, GClass1507.smethod_4().float_1 / (float)((!this.coopmode.Checked) ? 1 : 2), 1f, 9f, 1.0);
			this.coopmode.Visible = true;
		}
		else
		{
			this.method_11(this.circleSize, GClass1507.smethod_4().float_1, 2f, 7f, 10.0);
			this.coopmode.Visible = false;
		}
		this.allowedModes_TextChanged(null, null);
	}

	// Token: 0x060030BD RID: 12477 RVA: 0x00024D5D File Offset: 0x00022F5D
	private void coopmode_CheckedChanged(object sender, EventArgs e)
	{
		this.allowedModes_TextChanged(null, null);
	}

	// Token: 0x060030BE RID: 12478 RVA: 0x00024E72 File Offset: 0x00023072
	private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		GClass1187.smethod_52(GClass1285.smethod_24());
	}

	// Token: 0x060030BF RID: 12479 RVA: 0x00137438 File Offset: 0x00135638
	private void title_TextChanged(object sender, EventArgs e)
	{
		bool flag;
		if (flag = (GClass605.smethod_20(this.title.Text, true) == this.title.Text))
		{
			this.titleRomanised.Text = this.title.Text;
		}
		this.panelRomanisedTitle.Enabled = !flag;
		this.titleRomanised.Text = GClass605.smethod_20(this.titleRomanised.Text, false);
		this.allowedModes_TextChanged(null, null);
	}

	// Token: 0x060030C0 RID: 12480 RVA: 0x001374B4 File Offset: 0x001356B4
	private void artist_TextChanged(object sender, EventArgs e)
	{
		bool flag;
		if (flag = (GClass605.smethod_20(this.artist.Text, true) == this.artist.Text))
		{
			this.artistRomanised.Text = this.artist.Text;
		}
		this.panelRomanisedArtist.Enabled = !flag;
		this.artistRomanised.Text = GClass605.smethod_20(this.artistRomanised.Text, false);
		this.allowedModes_TextChanged(null, null);
	}

	// Token: 0x060030C1 RID: 12481 RVA: 0x00137530 File Offset: 0x00135730
	private void buttonOk_Click(object sender, EventArgs e)
	{
		if (!this.bool_6)
		{
			base.DialogResult = DialogResult.OK;
			base.Close();
			return;
		}
		GClass1095 gclass1095_ = this.gclass572_0.gclass1095_0;
		bool flag = false;
		GEnum149 selectedIndex = (GEnum149)this.allowedModes.SelectedIndex;
		if ((selectedIndex == GEnum149.OsuMania || this.genum149_0 == GEnum149.OsuMania) && this.genum149_0 != selectedIndex)
		{
			if (MessageBox.Show("You changed play mode, do you want to save changes and clear all notes?", "Song Setup", MessageBoxButtons.OKCancel) == DialogResult.OK)
			{
				gclass1095_.method_5();
				this.gclass572_0.gclass902_0.bool_3 = false;
				flag = true;
			}
		}
		else
		{
			flag = (!this.bool_2 || MessageBox.Show("Do you want to save changes to this beatmap?", "Song Setup", MessageBoxButtons.OKCancel) == DialogResult.OK);
		}
		if (flag)
		{
			GClass1051 gclass1051_ = gclass1095_.gclass1051_0;
			this.method_13(gclass1051_);
			base.Enabled = false;
			base.Invalidate();
			gclass1095_.RecalculateDifficulty(false, true, true);
			this.gclass572_0.method_16(true, false, false, true);
			GClass808 gclass808_ = this.gclass572_0.gclass808_0;
			if (gclass808_ != null)
			{
				gclass808_.method_64();
			}
			bool flag2 = gclass1095_.method_38(false, this.bool_1, false, false);
			this.gclass572_0.method_32(gclass1051_, false, false);
			base.DialogResult = (flag2 ? DialogResult.OK : DialogResult.Cancel);
			base.Close();
		}
	}

	// Token: 0x060030C2 RID: 12482 RVA: 0x00137650 File Offset: 0x00135850
	private void method_13(GClass1051 gclass1051_0)
	{
		gclass1051_0.method_3((GEnum149)this.allowedModes.SelectedIndex);
		if (this.bool_1)
		{
			gclass1051_0.int_2 = 0;
		}
		gclass1051_0.string_3 = this.titleRomanised.Text;
		gclass1051_0.string_4 = this.title.Text;
		gclass1051_0.string_0 = this.artistRomanised.Text;
		gclass1051_0.string_1 = this.artist.Text;
		gclass1051_0.string_12 = this.creator.Text;
		gclass1051_0.string_21 = this.version.Text;
		gclass1051_0.string_20 = this.source.Text;
		gclass1051_0.string_2 = this.tags.Text;
		gclass1051_0.float_2 = (float)this.hpDrainRate.Value / 10f;
		gclass1051_0.float_3 = (float)this.overallDifficulty.Value / 10f;
		gclass1051_0.float_1 = ((this.allowedModes.SelectedIndex == 3) ? ((float)(this.circleSize.Value * ((!this.coopmode.Checked) ? 1 : 2))) : ((float)this.circleSize.Value / 10f));
		gclass1051_0.float_0 = (float)this.approachRate.Value / 10f;
		if (gclass1051_0.method_2() == GEnum149.OsuMania)
		{
			gclass1051_0.float_1 = Math.Min(18f, Math.Max(gclass1051_0.float_1, 1f));
		}
		gclass1051_0.int_16 = this.volume1.Value;
		if (this.listSampleset.SelectedItem != null)
		{
			GClass1519.smethod_58((GEnum225)Enum.Parse(typeof(GEnum225), this.listSampleset.SelectedItem.ToString()), true);
		}
		if (this.checkSamplesMatchPlaybackRate.Enabled)
		{
			gclass1051_0.bool_17 = this.checkSamplesMatchPlaybackRate.Checked;
		}
		GStruct146 gstruct = this.method_8();
		if (GClass1519.smethod_80().Count > 0)
		{
			if (this.bool_3)
			{
				foreach (GClass1539 gclass in GClass1519.smethod_80())
				{
					gclass.genum225_0 = gstruct.genum225_0;
					gclass.genum224_0 = gstruct.genum224_0;
				}
			}
			if (this.bool_4)
			{
				foreach (GClass1539 gclass2 in GClass1519.smethod_80())
				{
					gclass2.int_0 = gstruct.int_0;
				}
			}
		}
		GClass651.smethod_11(this.gclass572_0.gclass1095_0);
		gclass1051_0.bool_6 = this.customColour.Checked;
		if (this.customColour.Checked)
		{
			int num = this.method_9();
			List<Color> list = new List<Color>(num);
			for (int i = 0; i < num; i++)
			{
				list.Add(this.gclass914_0[i].method_0());
			}
			list.Insert(0, list[list.Count - 1]);
			list.RemoveAt(list.Count - 1);
			for (int j = 0; j < list.Count; j++)
			{
				GClass651.dictionary_0["Combo" + (j + 1).ToString()] = new GStruct88(list[j].R, list[j].G, list[j].B);
			}
			for (int k = list.Count; k < 8; k++)
			{
				GClass651.dictionary_0["Combo" + (k + 1).ToString()] = GStruct88.TransparentBlack;
			}
		}
		if (GClass635.gclass635_0 != null)
		{
			GClass635.gclass635_0.method_3(new GStruct88(this.backgroundColour.method_0().R, this.backgroundColour.method_0().G, this.backgroundColour.method_0().B));
		}
		gclass1051_0.string_18 = ((this.skinPreference.SelectedIndex > 0) ? this.skinPreference.Text : string.Empty);
		gclass1051_0.bool_11 = this.checkLetterbox.Checked;
		gclass1051_0.bool_12 = this.checkWidescreen.Checked;
		if (!this.checkCountdown.Checked)
		{
			gclass1051_0.genum216_0 = (GEnum216)0;
		}
		else if (this.countdownNormal.Checked)
		{
			gclass1051_0.genum216_0 = (GEnum216)1;
		}
		else if (this.countdownHalf.Checked)
		{
			gclass1051_0.genum216_0 = (GEnum216)2;
		}
		else if (this.countdownDouble.Checked)
		{
			gclass1051_0.genum216_0 = (GEnum216)3;
		}
		gclass1051_0.bool_22 = this.checkEpilepsy.Checked;
		gclass1051_0.int_9 = (int)this.udCountdownOffset.Value;
		gclass1051_0.float_5 = (float)this.stackLeniency.Value / 10f;
		if (gclass1051_0.method_2() == GEnum149.OsuMania)
		{
			gclass1051_0.bool_16 = this.cb_maniaSpecial.Checked;
		}
	}

	// Token: 0x060030C3 RID: 12483 RVA: 0x00024E7E File Offset: 0x0002307E
	private void button1_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.Cancel;
		base.Close();
	}

	// Token: 0x04002336 RID: 9014
	private GClass572 gclass572_0;

	// Token: 0x04002337 RID: 9015
	private readonly bool bool_1;

	// Token: 0x04002338 RID: 9016
	private bool bool_2;

	// Token: 0x04002339 RID: 9017
	private bool bool_3 = true;

	// Token: 0x0400233A RID: 9018
	private bool bool_4 = true;

	// Token: 0x0400233B RID: 9019
	private bool bool_5;

	// Token: 0x0400233C RID: 9020
	private bool bool_6;

	// Token: 0x0400233D RID: 9021
	private GClass914[] gclass914_0;

	// Token: 0x0400233E RID: 9022
	private GEnum149 genum149_0;

	// Token: 0x02000643 RID: 1603
	[Serializable]
	public sealed class GClass917
	{
		// Token: 0x040023CD RID: 9165
		public static readonly SongSetup.GClass917 instance = new SongSetup.GClass917();

		// Token: 0x040023CE RID: 9166
		public static Predicate<string> cachedIsCurrentBeatmapEntry;
	}
}
