using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

// Token: 0x0200062F RID: 1583
public sealed partial class AiModWindow : GForm1
{
	// Token: 0x06002FED RID: 12269 RVA: 0x00128C94 File Offset: 0x00126E94
	internal AiModWindow(GClass572 gclass572_1)
	{
		this.gclass572_0 = gclass572_1;
		this.gclass920_0 = new GClass920();
		this.InitializeComponent();
		base.StartPosition = FormStartPosition.CenterScreen;
		base.method_5(delegate(object sender, GEventArgs9 e)
		{
			if (base.PointToClient(e.point_0).Y < this.pnlTop.Height && e.genum138_0 == (GEnum138)1)
			{
				e.genum138_0 = (GEnum138)2;
			}
		});
		this.pnlTop.method_0(true);
		this.dataGridView1.ColumnHeadersHeight = (int)(23f * GClass804.smethod_0(this, false) / 96f);
	}

	// Token: 0x06002FEE RID: 12270 RVA: 0x0002452D File Offset: 0x0002272D
	internal void method_8()
	{
		this.bool_1 = true;
		base.Close();
	}

	// Token: 0x06002FEF RID: 12271 RVA: 0x00128D48 File Offset: 0x00126F48
	protected override void OnClosing(CancelEventArgs e)
	{
		GClass1187.gclass621_0.Schedule(new GDelegate130(this.method_15), false);
		e.Cancel = !this.bool_1;
		this.gclass924_0.Dispose();
		base.Hide();
		base.OnClosing(e);
	}

	// Token: 0x06002FF0 RID: 12272 RVA: 0x0002453C File Offset: 0x0002273C
	protected override void OnClosed(EventArgs e)
	{
		base.OnClosed(e);
	}

	// Token: 0x06002FF1 RID: 12273 RVA: 0x00024545 File Offset: 0x00022745
	internal void method_9()
	{
		this.buttonRun_Click(null, null);
	}

	// Token: 0x06002FF2 RID: 12274 RVA: 0x00128D94 File Offset: 0x00126F94
	private void method_10(List<GClass789> list_0)
	{
		this.bool_2 = true;
		DataGridViewRow[] array = new DataGridViewRow[list_0.Count];
		this.dataGridView1.Rows.Clear();
		int num = 0;
		foreach (GClass789 gclass in list_0)
		{
			DataGridViewRow dataGridViewRow = (DataGridViewRow)this.dataGridView1.RowTemplate.Clone();
			DataGridViewImageCell dataGridViewImageCell = new DataGridViewImageCell();
			switch (gclass.genum137_0)
			{
			case (GEnum137)0:
				dataGridViewImageCell.Value = GClass466.GetAimodInfoImage();
				break;
			case (GEnum137)1:
				dataGridViewImageCell.Value = GClass466.GetAimodWarningImage();
				break;
			case (GEnum137)2:
				dataGridViewImageCell.Value = GClass466.GetAimodErrorImage();
				break;
			}
			dataGridViewRow.Cells.Add(dataGridViewImageCell);
			dataGridViewRow.Cells.Add(new DataGridViewTextBoxCell());
			dataGridViewRow.Cells.Add(new DataGridViewLinkCell());
			dataGridViewRow.Cells[2].Value = ((gclass.int_0 != -1) ? string.Format("{0:00}:{1:00}:{2:000}", gclass.int_0 / 60000, gclass.int_0 % 60000 / 1000, Math.Max(0, gclass.int_0) % 1000) : string.Empty);
			dataGridViewRow.Cells[1].Value = gclass.string_0;
			dataGridViewRow.Tag = gclass;
			array[num++] = dataGridViewRow;
		}
		this.dataGridView1.Rows.AddRange(array);
		this.dataGridView1.ClearSelection();
		this.bool_2 = false;
	}

	// Token: 0x06002FF3 RID: 12275 RVA: 0x00128F60 File Offset: 0x00127160
	private void dataGridView1_SelectionChanged(object sender, EventArgs e)
	{
		if (this.dataGridView1.SelectedRows.Count != 0 && !this.bool_2 && this.bool_3)
		{
			this.gclass789_0 = (this.dataGridView1.SelectedRows[0].Tag as GClass789);
			if (this.gclass789_0.list_0.Count > 0)
			{
				this.gclass572_0.gclass808_0.SelectObjects(this.gclass789_0.list_0.ToArray());
			}
			if (this.gclass789_0.int_0 != -1)
			{
				GClass1519.smethod_3(this.gclass789_0.int_0, false, false);
			}
			return;
		}
		this.gclass789_0 = null;
	}

	// Token: 0x06002FF4 RID: 12276 RVA: 0x00129010 File Offset: 0x00127210
	internal void method_11()
	{
		if (!base.Visible)
		{
			return;
		}
		if (!this.bool_3)
		{
			this.bool_3 = true;
			this.dataGridView1.ClearSelection();
		}
		if (this.gclass789_0 == null)
		{
			return;
		}
		GClass790 gclass = this.gclass789_0 as GClass790;
		GClass791 gclass2 = this.gclass789_0 as GClass791;
		this.gclass789_0._0008_200A_200B_2000_2005_200B_200B_2000_2000_200B_200B_2002_2008_200B();
		GClass1056 gclass3 = null;
		GClass1056 gclass4 = null;
		this.gclass789_0._0002_2002_2003_2006_200A_2006_2002_200B_2008_2007_2004_200A_2000_2004_2008_2006_2004_2004();
		if (gclass2 != null)
		{
			gclass3 = this.method_12(gclass2.gclass1055_0);
			gclass4 = this.method_12(gclass2.gclass1055_1);
		}
		else if (gclass != null)
		{
			gclass3 = this.method_12(gclass.gclass1055_0);
		}
		if (gclass3 != null && gclass4 != null)
		{
			if (gclass3.IsActive() && gclass4.IsActive())
			{
				GClass1612 gclass1612_ = new GClass1612(GClass1187.gclass1387_0.method_16(gclass3.GetEndPosition()), GClass1187.gclass1387_0.method_16(gclass4.gstruct84_0));
				bool flag = gclass2._0002_2002_2003_2006_200A_2006_2002_200B_2008_2007_2004_200A_2000_2004_2008_2006_2004_2004();
				GClass1187.gclass1383_0.DrawPath(gclass1612_, 8f, (GClass1187.int_2 % 1000 > 500 || flag) ? GStruct88.Black : GStruct88.White);
				GClass1187.gclass1383_0.DrawPath(gclass1612_, 5f, flag ? GStruct88.YellowGreen : GStruct88.Red);
				return;
			}
		}
		else if (gclass3 != null && gclass3.IsActive())
		{
			gclass3.OnSelected();
		}
	}

	// Token: 0x06002FF5 RID: 12277 RVA: 0x00129164 File Offset: 0x00127364
	private GClass1056 method_12(GClass1055 gclass1055_0)
	{
		AiModWindow.GClass913 gclass = new AiModWindow.GClass913();
		gclass.gclass1055_0 = gclass1055_0;
		return this.gclass572_0.gclass1095_0.list_3.Find(new Predicate<GClass1056>(gclass.method_0));
	}

	// Token: 0x06002FF6 RID: 12278 RVA: 0x001291A0 File Offset: 0x001273A0
	private void buttonRun_Click(object sender, EventArgs e)
	{
		this.dataGridView1.Rows.Clear();
		GClass1095 gclass1095_ = this.gclass572_0.gclass1095_0;
		if (this.gclass572_0.gclass902_0.bool_3)
		{
			gclass1095_.gclass1051_0.method_29();
		}
		this.gclass920_0.method_3(gclass1095_);
		foreach (KeyValuePair<GEnum131, List<GClass789>> keyValuePair in this.gclass920_0.dictionary_0)
		{
			this.tabControl1.TabPages[(int)keyValuePair.Key].Text = string.Format("{0} ({1})", keyValuePair.Key.ToString(), keyValuePair.Value.Count);
		}
		this.method_13(null, null);
		this.method_14();
	}

	// Token: 0x06002FF7 RID: 12279 RVA: 0x0002454F File Offset: 0x0002274F
	private void method_13(object sender, EventArgs e)
	{
		this.method_10(this.gclass920_0.dictionary_0[(GEnum131)this.tabControl1.SelectedIndex]);
	}

	// Token: 0x06002FF8 RID: 12280 RVA: 0x00129294 File Offset: 0x00127494
	private void method_14()
	{
		if (this.gclass920_0.dictionary_0.Count != 0)
		{
			int count = this.gclass920_0.method_5(GEnum131.All, (GEnum137)2).Count;
			int count2 = this.gclass920_0.method_5(GEnum131.All, (GEnum137)1).Count;
			this.monoDifficulty.Text = this.gclass920_0.method_0().ToString();
			this.monoWarnings.Text = count2.ToString();
			this.monoErrors.Text = count.ToString();
			this.lblDifficulty.Text = this.gclass920_0.method_0().ToString();
			this.lblWarnings.Text = count2.ToString();
			this.lblErrors.Text = count.ToString();
			this.monoWarnings.ForeColor = ((count2 > 0) ? this.color_1 : Color.Black);
			this.monoErrors.ForeColor = ((count > 0) ? this.color_2 : Color.Black);
			this.lblWarnings.ForeColor = ((count2 > 0) ? this.color_1 : Color.Black);
			this.lblErrors.ForeColor = ((count > 0) ? this.color_2 : Color.Black);
		}
	}

	// Token: 0x06002FFB RID: 12283 RVA: 0x00024591 File Offset: 0x00022791
	private void method_15()
	{
		this.gclass572_0.aiModWindow_0 = null;
	}

	// Token: 0x0400226B RID: 8811
	private readonly GClass572 gclass572_0;

	// Token: 0x0400226C RID: 8812
	private GClass920 gclass920_0;

	// Token: 0x0400226D RID: 8813
	private GClass924 gclass924_0 = new GClass924();

	// Token: 0x0400226E RID: 8814
	private int int_0;

	// Token: 0x0400226F RID: 8815
	private int int_1;

	// Token: 0x04002270 RID: 8816
	private bool bool_1;

	// Token: 0x04002271 RID: 8817
	private GClass789 gclass789_0;

	// Token: 0x04002272 RID: 8818
	private bool bool_2;

	// Token: 0x04002273 RID: 8819
	private bool bool_3;

	// Token: 0x04002274 RID: 8820
	private Color color_0 = Color.FromArgb(0, 16, 112, 16);

	// Token: 0x04002275 RID: 8821
	private Color color_1 = Color.FromArgb(0, 120, 80, 16);

	// Token: 0x04002276 RID: 8822
	private Color color_2 = Color.FromArgb(0, 136, 16, 16);

	// Token: 0x02000630 RID: 1584
	public sealed class GClass913
	{
		// Token: 0x06003000 RID: 12288 RVA: 0x000245D8 File Offset: 0x000227D8
		internal bool method_0(GClass1056 gclass1056_0)
		{
			return gclass1056_0.int_0 == this.gclass1055_0.int_0;
		}

		// Token: 0x04002296 RID: 8854
		public GClass1055 gclass1055_0;
	}
}
