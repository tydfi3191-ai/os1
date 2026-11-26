using System;

// Token: 0x020008CD RID: 2253
public sealed class GClass1218 : GClass1208
{
	// Token: 0x0600409D RID: 16541 RVA: 0x001A1E68 File Offset: 0x001A0068
	public GClass1218(string string_0, bool bool_2 = false)
	{
		this.gclass1367_0 = new GClass1367(string_0, 12f, GStruct84.Zero, 1f, true, GStruct88.White);
		this.gclass1405_0.method_11(this.gclass1367_0);
		this.gclass1414_0 = new GClass1414(string.Empty, 12f, new GStruct84(0f, this.gclass1367_0.GetTextSize().Y + 5f), 239f, 1f, bool_2);
		this.gclass1414_0.method_3(new GClass1414.GDelegate118(this.method_21));
		this.gclass1414_0.method_2(new GClass1414.GDelegate118(this.method_22));
		this.gclass1405_0.method_13<GClass1360>(this.gclass1414_0.list_0);
		base.method_9(string_0);
		this.method_18();
	}

	// Token: 0x0600409E RID: 16542 RVA: 0x001A1F40 File Offset: 0x001A0140
	public GClass1218(string string_0, GClass1494<string> gclass1494_1, bool bool_2 = false) : this(string_0, bool_2)
	{
		GClass1218.GClass1229 textInputOptionClosure = new GClass1218.GClass1229
		{
			gclass1494_0 = gclass1494_1
		};
		textInputOptionClosure.gclass1218_0 = this;
		this.gclass1494_0 = textInputOptionClosure.gclass1494_0;
		this.gclass1494_0.SubscribeChanged(new EventHandler(this.method_17));
		this.gclass1414_0.SetText(this.gclass1494_0.GetValue());
		this.gclass1414_0.method_2(delegate(GClass1414 gclass1414_0, bool bool_0)
		{
			textInputOptionClosure.gclass1494_0.SetValue(textInputOptionClosure.gclass1218_0.gclass1414_0.GetText());
		});
	}

	// Token: 0x0600409F RID: 16543 RVA: 0x0002E34E File Offset: 0x0002C54E
	public GClass1218(GEnum116 genum116_0, GClass1494<string> gclass1494_1, bool bool_2 = false) : this(GClass1311.smethod_0(genum116_0), gclass1494_1, bool_2)
	{
		base.method_9(genum116_0.ToString());
	}

	// Token: 0x060040A0 RID: 16544 RVA: 0x0002E371 File Offset: 0x0002C571
	public GClass1218(GEnum116 genum116_0, bool bool_2 = false) : this(GClass1311.smethod_0(genum116_0), bool_2)
	{
		base.method_9(genum116_0.ToString());
	}

	// Token: 0x060040A1 RID: 16545 RVA: 0x0002E393 File Offset: 0x0002C593
	private void method_17(object sender, EventArgs e)
	{
		this.gclass1414_0.SetText(this.gclass1494_0.GetValue());
	}

	// Token: 0x060040A2 RID: 16546 RVA: 0x001A1FD0 File Offset: 0x001A01D0
	private void method_18()
	{
		float float_ = this.gclass1414_0.gclass1367_0.gstruct84_1.Y + this.gclass1414_0.gclass1367_0.GetTextSize().Y;
		base.method_2(new GStruct84(base.method_1().X, float_));
	}

	// Token: 0x060040A3 RID: 16547 RVA: 0x0002E3AB File Offset: 0x0002C5AB
	internal void method_19()
	{
		this.gclass1414_0.method_16(true);
	}

	// Token: 0x060040A4 RID: 16548 RVA: 0x0002E3B9 File Offset: 0x0002C5B9
	internal void method_20()
	{
		this.gclass1414_0.method_17(true);
	}

	// Token: 0x060040A5 RID: 16549 RVA: 0x0002E3C7 File Offset: 0x0002C5C7
	public override void Dispose()
	{
		base.Dispose();
		this.gclass1414_0.Dispose();
	}

	// Token: 0x060040A6 RID: 16550 RVA: 0x0002E3DA File Offset: 0x0002C5DA
	private void method_21(GClass1414 gclass1414_1, bool bool_2)
	{
		this.method_18();
	}

	// Token: 0x060040A7 RID: 16551 RVA: 0x0002E3DA File Offset: 0x0002C5DA
	private void method_22(GClass1414 gclass1414_1, bool bool_2)
	{
		this.method_18();
	}

	// Token: 0x04002F3F RID: 12095
	internal GClass1414 gclass1414_0;

	// Token: 0x04002F40 RID: 12096
	private GClass1494<string> gclass1494_0;

	// Token: 0x04002F41 RID: 12097
	private GClass1367 gclass1367_0;

	// Token: 0x020008CE RID: 2254
	public sealed class GClass1229
	{
		// Token: 0x04002F42 RID: 12098
		public GClass1494<string> gclass1494_0;

		// Token: 0x04002F43 RID: 12099
		public GClass1218 gclass1218_0;
	}
}
