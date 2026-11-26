using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

// Token: 0x0200096A RID: 2410
public sealed class GClass559 : GClass539
{
	// Token: 0x060043E7 RID: 17383 RVA: 0x001B9BC8 File Offset: 0x001B7DC8
	internal GClass559() : base("Sprite Library", true)
	{
		this.gclass560_0 = new GClass560(new GStruct83(0, 50, 640, 360), new GStruct84(640f, 480f), false, 0f, GEnum192.Dialog);
		if (GClass1507.smethod_4().bool_10)
		{
			GClass1507.smethod_4().method_60((GClass1051.GEnum214)2, false);
			this.string_2 = GClass1507.smethod_4().method_51();
		}
		else
		{
			this.string_2 = GClass1507.smethod_4().method_42();
		}
		this.list_2 = new List<string>();
		GClass1349 gclass = new GClass1349("Cancel", new GStruct84(40f, 440f), new GStruct84(240f, 30f), 1f, GStruct88.Gray, new EventHandler(this.method_12), true, false, null, true);
		this.gclass1405_0.method_13<GClass1360>(gclass.list_0);
		gclass = new GClass1349("Browse...", new GStruct84(360f, 440f), new GStruct84(240f, 30f), 1f, GStruct88.Orange, new EventHandler(this.method_13), true, false, null, true);
		this.gclass1405_0.method_13<GClass1360>(gclass.list_0);
		string[] files = Directory.GetFiles(this.string_2, "*.png", SearchOption.AllDirectories);
		this.list_2.AddRange(files);
		string[] files2 = Directory.GetFiles(this.string_2, "*.jpg", SearchOption.AllDirectories);
		this.list_2.AddRange(files2);
	}

	// Token: 0x060043E8 RID: 17384 RVA: 0x001B9D58 File Offset: 0x001B7F58
	private void method_11()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "Images (jpg/png)|*.jpg;*.png";
		openFileDialog.InitialDirectory = Path.GetFullPath(this.string_2);
		openFileDialog.RestoreDirectory = true;
		this.bool_6 = false;
		if (DialogResult.OK != openFileDialog.ShowDialog(GClass1187.smethod_0()))
		{
			return;
		}
		string fileName = openFileDialog.FileName;
		if (fileName.StartsWith(this.string_2))
		{
			return;
		}
		string text = Path.Combine(this.string_2, Path.GetFileName(fileName));
		if (fileName.Contains("0."))
		{
			this.int_2 = 0;
			for (;;)
			{
				string text2 = fileName.Replace("0.", this.int_2.ToString() + ".");
				if (!File.Exists(text2))
				{
					break;
				}
				try
				{
					File.Delete(Path.Combine(this.string_2, Path.GetFileName(text2)));
					File.Copy(text2, Path.Combine(this.string_2, Path.GetFileName(text2)));
					goto IL_F1;
				}
				catch (Exception)
				{
					goto IL_F1;
				}
				goto IL_DA;
				IL_E1:
				this.int_2++;
				continue;
				IL_DA:
				this.bool_6 = true;
				goto IL_E1;
				IL_F1:
				if (this.int_2 > 0)
				{
					goto IL_DA;
				}
				goto IL_E1;
			}
		}
		else
		{
			try
			{
				File.Delete(text);
				File.Copy(fileName, text);
			}
			catch
			{
			}
		}
		this.string_1 = text;
		GClass1187.gclass621_0.Schedule(new GDelegate130(this.method_14), false);
	}

	// Token: 0x060043E9 RID: 17385 RVA: 0x000309B5 File Offset: 0x0002EBB5
	internal override void DrawDialog()
	{
		base.DrawDialog();
		this.gclass560_0.method_20();
	}

	// Token: 0x060043EA RID: 17386 RVA: 0x001B9EB0 File Offset: 0x001B80B0
	public override void Update()
	{
		GClass559.GClass1272 gclass = new GClass559.GClass1272();
		gclass.gclass559_0 = this;
		if (this.bool_5 && GClass1187.int_2 - this.int_1 > 40)
		{
			if (this.list_2.Count > 0)
			{
				this.float_1 = (float)(80 + 100 * (this.int_0 % 6));
				this.float_2 = (float)(50 + this.int_0 / 6 * 100);
				this.int_0++;
				gclass.string_0 = this.list_2[0].Replace(this.string_2 + Path.DirectorySeparatorChar.ToString(), string.Empty);
				gclass.gclass1360_0 = null;
				gclass.int_0 = 0;
				if (this.list_2.Count > 1 && gclass.string_0[gclass.string_0.Length - 5] == '0')
				{
					List<GClass1380> list = new List<GClass1380>();
					int num = 0;
					for (;;)
					{
						string item = gclass.string_0.Replace("0.", num++.ToString() + ".");
						GClass1380 gclass2 = GClass1422.smethod_1(item, (GEnum199)4, null);
						if (gclass2 == null)
						{
							break;
						}
						this.list_2.Remove(item);
						list.Add(gclass2);
					}
					if (list.Count > 1)
					{
						GClass1362 gclass3 = new GClass1362(list.ToArray(), (GEnum196)15, GEnum275.Centre, (GEnum263)0, new GStruct84(this.float_1, this.float_2), 0.98f, true, GStruct88.White, null);
						gclass3.float_2 = 98f / (float)Math.Max(gclass3.int_7, gclass3.int_6);
						this.gclass560_0.gclass1405_0.method_11(gclass3);
						gclass.gclass1360_0 = gclass3;
						gclass.string_0 = gclass.string_0.Replace("0.", ".");
						gclass.int_0 = (int)((GClass1519.smethod_72() != null) ? (GClass1519.smethod_72().double_0 * 2.0 / (double)list.Count) : 500.0);
						gclass3.method_52((double)gclass.int_0);
					}
				}
				if (gclass.gclass1360_0 == null)
				{
					gclass.gclass1360_0 = new GClass1360(GClass1422.smethod_1(gclass.string_0, (GEnum199)4, null), (GEnum196)15, GEnum275.Centre, (GEnum263)0, new GStruct84(this.float_1, this.float_2), 0.98f, true, GStruct88.White, null);
					gclass.gclass1360_0.float_2 = 98f / (float)Math.Max(gclass.gclass1360_0.int_7, gclass.gclass1360_0.int_6);
					this.gclass560_0.gclass1405_0.method_11(gclass.gclass1360_0);
				}
				GClass1360 gclass4 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)15, GEnum275.TopLeft, (GEnum263)0, new GStruct84(this.float_1 - 39f, this.float_2 - 39f), 0.9f, true, new GStruct88(15, 15, 15, byte.MaxValue), null);
				gclass4.gclass1413_1 = new GClass1413(gclass4.gstruct88_0, new GStruct88(50, 50, 50, byte.MaxValue), 0, 100);
				gclass4.object_0 = gclass.gclass1360_0;
				gclass4.method_2(new EventHandler(gclass.method_0));
				gclass4.bool_1 = true;
				gclass4.gstruct84_2 = new GStruct84(100f, 100f);
				this.gclass560_0.gclass1405_0.method_11(gclass4);
				GClass1367 gclass5 = new GClass1367(gclass.string_0, 8f, new GStruct84(this.float_1 - 39f, this.float_2 - 50f), new GStruct84(100f, 100f), 1f, true, GStruct88.White, true);
				gclass5.bool_20 = false;
				gclass5.bool_17 = false;
				gclass5.method_62(true);
				this.gclass560_0.gclass1405_0.method_11(gclass5);
				this.list_2.RemoveAt(0);
			}
			this.gclass560_0.method_16(new GStruct84(this.float_1 + 100f, this.float_2 + 100f));
			this.int_1 = GClass1187.int_2;
			if (this.list_2.Count == 0)
			{
				this.bool_5 = false;
			}
		}
		this.gclass560_0.Update();
		base.Update();
	}

	// Token: 0x060043EB RID: 17387 RVA: 0x000309C8 File Offset: 0x0002EBC8
	protected override void Dispose(bool bool_7)
	{
		this.gclass560_0.Dispose();
		base.Dispose(bool_7);
	}

	// Token: 0x060043EC RID: 17388 RVA: 0x00028DCE File Offset: 0x00026FCE
	private void method_12(object sender, EventArgs e)
	{
		this.Close(false);
	}

	// Token: 0x060043ED RID: 17389 RVA: 0x000309DC File Offset: 0x0002EBDC
	private void method_13(object sender, EventArgs e)
	{
		this.method_11();
	}

	// Token: 0x060043EE RID: 17390 RVA: 0x00028DCE File Offset: 0x00026FCE
	private void method_14()
	{
		this.Close(false);
	}

	// Token: 0x040031C6 RID: 12742
	private readonly GClass560 gclass560_0;

	// Token: 0x040031C7 RID: 12743
	private float float_1;

	// Token: 0x040031C8 RID: 12744
	private float float_2;

	// Token: 0x040031C9 RID: 12745
	private List<string> list_2;

	// Token: 0x040031CA RID: 12746
	private int int_0;

	// Token: 0x040031CB RID: 12747
	private bool bool_5 = true;

	// Token: 0x040031CC RID: 12748
	private int int_1;

	// Token: 0x040031CD RID: 12749
	internal string string_1;

	// Token: 0x040031CE RID: 12750
	internal bool bool_6;

	// Token: 0x040031CF RID: 12751
	internal int int_2;

	// Token: 0x040031D0 RID: 12752
	public double double_0;

	// Token: 0x040031D1 RID: 12753
	private string string_2;

	// Token: 0x0200096B RID: 2411
	public sealed class GClass1272
	{
		// Token: 0x060043EF RID: 17391 RVA: 0x001BA2E0 File Offset: 0x001B84E0
		internal void method_0(object sender, EventArgs e)
		{
			this.gclass559_0.bool_6 = (this.gclass1360_0 is GClass1362);
			this.gclass559_0.string_1 = this.string_0;
			if (this.gclass559_0.bool_6)
			{
				this.gclass559_0.double_0 = (double)this.int_0;
				this.gclass559_0.int_2 = ((GClass1362)this.gclass1360_0).int_8;
			}
			this.gclass559_0.Close(false);
		}

		// Token: 0x040031D2 RID: 12754
		public GClass559 gclass559_0;

		// Token: 0x040031D3 RID: 12755
		public GClass1360 gclass1360_0;

		// Token: 0x040031D4 RID: 12756
		public string string_0;

		// Token: 0x040031D5 RID: 12757
		public int int_0;
	}
}
