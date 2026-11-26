using System;
using System.Collections.Generic;

// Token: 0x0200090F RID: 2319
public sealed class GClass553 : GClass539
{
	// Token: 0x060041F0 RID: 16880 RVA: 0x001A9090 File Offset: 0x001A7290
	internal GClass553(EventHandler eventHandler_4) : base(GClass1311.smethod_0(GEnum116.CollectionDialog_Collection), true)
	{
		this.gclass560_0 = new GClass560(new GStruct83(0, 60, 550, 250), GStruct84.Zero, false, 0f, GEnum192.Dialog);
		GClass553.gclass553_0 = this;
		base.method_2(eventHandler_4);
		this.eventHandler_3 = eventHandler_4;
		this.float_0 = 320f;
		base.method_6(GClass1311.smethod_0(GEnum116.CollectionDialog_DeleteCollection), GStruct88.Red, new EventHandler(this.method_14), true, false, true);
		base.method_6(GClass1311.smethod_0(GEnum116.General_Close), GStruct88.Gray, null, true, false, true);
		this.list_2 = new List<GClass1252>();
		foreach (KeyValuePair<string, List<string>> keyValuePair in GClass1496.smethod_0())
		{
			this.list_2.Add(new GClass1252(keyValuePair.Key));
		}
		this.method_11();
	}

	// Token: 0x060041F1 RID: 16881 RVA: 0x001A919C File Offset: 0x001A739C
	private void method_11()
	{
		int num = 0;
		foreach (GClass1252 gclass in this.list_2)
		{
			if (gclass.method_4(new GStruct84((float)(GClass553.int_0 + 30), (float)num)))
			{
				this.gclass560_0.gclass1405_0.method_13<GClass1360>(gclass.list_0);
			}
			num += 17;
		}
		this.gclass560_0.method_16(new GStruct84(160f, (float)num));
	}

	// Token: 0x060041F2 RID: 16882 RVA: 0x0002F36B File Offset: 0x0002D56B
	internal override void Close(bool bool_5 = false)
	{
		if (GClass553.gclass553_0 == this)
		{
			GClass553.gclass553_0 = null;
		}
		base.Close(bool_5);
	}

	// Token: 0x060041F3 RID: 16883 RVA: 0x0002F382 File Offset: 0x0002D582
	public override void Update()
	{
		this.gclass560_0.Update();
		base.Update();
	}

	// Token: 0x060041F4 RID: 16884 RVA: 0x001A9238 File Offset: 0x001A7438
	internal override void Show()
	{
		string text = GClass1311.smethod_0(GEnum116.Collection_EnterName);
		if (text.Length > 68)
		{
			text = text.Substring(0, 68) + "...";
		}
		this.gclass1414_0 = new GClass1414(text, 15f, new GStruct84((float)(GClass553.int_0 + 30) + GClass1187.gclass1433_0.method_4(), 35f), 448f, 0.94f, false);
		this.gclass1414_0.method_2(new GClass1414.GDelegate118(this.method_12));
		this.gclass1414_0.method_3(new GClass1414.GDelegate118(this.method_13));
		this.gclass1414_0.method_4(delegate(GClass1414 gclass1414_1, bool bool_5)
		{
			this.gclass1414_0.SetText(string.Empty);
		});
		this.gclass1405_0.method_13<GClass1360>(this.gclass1414_0.list_0);
		base.Show();
	}

	// Token: 0x060041F5 RID: 16885 RVA: 0x001A930C File Offset: 0x001A750C
	private void method_12(GClass1414 gclass1414_1, bool bool_5)
	{
		if (this.gclass1414_0.GetText().Length > 0 && bool_5)
		{
			string text = this.gclass1414_0.GetText();
			this.gclass1414_0.SetText(GClass1311.smethod_0(GEnum116.Collection_EnterName));
			if (GClass1496.smethod_7(text))
			{
				this.list_2.Add(new GClass1252(text));
				GClass1187.gclass621_0.Schedule(new GDelegate130(this.method_11), false);
			}
		}
	}

	// Token: 0x060041F6 RID: 16886 RVA: 0x001A9384 File Offset: 0x001A7584
	private void method_13(GClass1414 gclass1414_1, bool bool_5)
	{
		if (this.gclass1414_0.GetText().Length > 25 && this.gclass1414_0.GetText() != GClass1311.smethod_0(GEnum116.Collection_EnterName))
		{
			this.gclass1414_0.SetText(this.gclass1414_0.GetText().Substring(0, 25));
		}
	}

	// Token: 0x060041F7 RID: 16887 RVA: 0x001A93E0 File Offset: 0x001A75E0
	private void method_14(object sender, EventArgs e)
	{
		if (GClass553.gclass1252_0 == null)
		{
			GClass1233.smethod_1(GClass1311.smethod_0(GEnum116.CollectionDialog_SelectACollectionFirst), 1500, (GEnum197)0);
			GClass1187.smethod_10(new GClass553(this.eventHandler_3));
			return;
		}
		this.Close(false);
		GClass1187.smethod_10(new GClass554(string.Format(GClass1311.smethod_0(GEnum116.CollectionDialog_ConfirmDeleteCollection), GClass553.gclass1252_0.method_2()), new EventHandler(this.method_15), new EventHandler(this.method_16), true));
	}

	// Token: 0x060041F8 RID: 16888 RVA: 0x0002F395 File Offset: 0x0002D595
	internal override void DrawDialog()
	{
		base.DrawDialog();
		this.gclass560_0.method_20();
	}

	// Token: 0x060041F9 RID: 16889 RVA: 0x001A9460 File Offset: 0x001A7660
	protected override void Dispose(bool bool_5)
	{
		this.gclass1414_0.Dispose();
		this.gclass560_0.Dispose();
		foreach (GClass1252 gclass in this.list_2)
		{
			gclass.method_8();
		}
		if (GClass553.gclass553_0 == this)
		{
			GClass553.gclass553_0 = null;
		}
		base.Dispose(bool_5);
	}

	// Token: 0x060041FA RID: 16890 RVA: 0x001A94DC File Offset: 0x001A76DC
	internal static void smethod_0(GClass1252 gclass1252_1)
	{
		GClass553.GClass1251 gclass = new GClass553.GClass1251();
		gclass.gclass1252_0 = gclass1252_1;
		if (GClass553.gclass553_0 != null)
		{
			GClass553.gclass553_0.list_2.ForEach(new Action<GClass1252>(gclass.method_0));
		}
		GClass553.gclass1252_0 = gclass.gclass1252_0;
	}

	// Token: 0x060041FB RID: 16891 RVA: 0x0002F3A8 File Offset: 0x0002D5A8
	private void method_15(object sender, EventArgs e)
	{
		GClass1496.smethod_9(GClass553.gclass1252_0.method_2());
		GClass553.gclass1252_0 = null;
		GClass1187.smethod_10(new GClass553(this.eventHandler_3));
	}

	// Token: 0x060041FC RID: 16892 RVA: 0x0002F3CF File Offset: 0x0002D5CF
	private void method_16(object sender, EventArgs e)
	{
		GClass1187.smethod_10(new GClass553(this.eventHandler_3));
	}

	// Token: 0x04003026 RID: 12326
	private static GClass553 gclass553_0;

	// Token: 0x04003027 RID: 12327
	private static int int_0 = 65;

	// Token: 0x04003028 RID: 12328
	private GClass1414 gclass1414_0;

	// Token: 0x04003029 RID: 12329
	private List<GClass1252> list_2;

	// Token: 0x0400302A RID: 12330
	private readonly GClass560 gclass560_0;

	// Token: 0x0400302B RID: 12331
	private EventHandler eventHandler_3;

	// Token: 0x0400302C RID: 12332
	internal static GClass1252 gclass1252_0;

	// Token: 0x02000910 RID: 2320
	public sealed class GClass1251
	{
		// Token: 0x060041FF RID: 16895 RVA: 0x0002F3FC File Offset: 0x0002D5FC
		internal void method_0(GClass1252 gclass1252_1)
		{
			if (gclass1252_1 != this.gclass1252_0)
			{
				gclass1252_1.method_13();
			}
		}

		// Token: 0x0400302D RID: 12333
		public GClass1252 gclass1252_0;
	}
}
