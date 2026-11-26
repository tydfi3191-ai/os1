using System;

// Token: 0x020008F8 RID: 2296
public sealed class GClass549 : GClass539
{
	// Token: 0x06004177 RID: 16759 RVA: 0x001A6638 File Offset: 0x001A4838
	public GClass549(string string_1, string string_2, Action<string> action_1, Action action_2) : base("Rename", true)
	{
		GClass549 <>4__this = this;
		this.action_0 = action_1;
		float num = (float)GClass1187.gclass1433_0.method_0() / 2f;
		this.gclass1405_0.method_11(new GClass1367(string_1 + ": type a name and press Enter (Esc: back)", 14f, new GStruct84(0f, this.float_0 - 30f), GStruct84.Zero, 0.94f, true, GStruct88.LightGray, true)
		{
			genum196_0 = (GEnum196)7,
			genum275_0 = GEnum275.Centre
		});
		this.gclass1414_0 = new GClass1414(string_2 ?? string.Empty, 16f, new GStruct84(num - 150f, this.float_0 - 8f), 300f, 0.94f, false);
		this.gclass1414_0.int_0 = 40;
		this.gclass1414_0.bool_5 = false;
		this.gclass1414_0.method_2(delegate(GClass1414 gclass1414_0, bool bool_0)
		{
			if (bool_0)
			{
				<>4__this.Finish(<>4__this.gclass1414_0.GetText());
				return;
			}
			<>4__this.Close(true);
		});
		this.gclass1405_0.method_13<GClass1360>(this.gclass1414_0.list_0);
		this.float_0 += 35f;
		base.method_6("Save", GStruct88.YellowGreen, delegate(object sender, EventArgs e)
		{
			<>4__this.Finish(<>4__this.gclass1414_0.GetText());
		}, false, false, true);
		base.method_6("Reset", GStruct88.DodgerBlue, delegate(object sender, EventArgs e)
		{
			<>4__this.Finish(string.Empty);
		}, false, false, true);
		base.method_6("Back", GStruct88.Gray, null, true, false, true);
		base.method_2(delegate(object sender, EventArgs e)
		{
			Action closed = action_2;
			if (closed == null)
			{
				return;
			}
			closed();
		});
	}

	// Token: 0x06004178 RID: 16760 RVA: 0x0002ED61 File Offset: 0x0002CF61
	private void Finish(string string_1)
	{
		if (this.bool_5)
		{
			return;
		}
		this.bool_5 = true;
		this.action_0((string_1 ?? string.Empty).Trim());
		this.Close(false);
	}

	// Token: 0x06004179 RID: 16761 RVA: 0x0002ED94 File Offset: 0x0002CF94
	internal override void OnShown()
	{
		base.OnShown();
		GClass1187.gclass621_0.Schedule(delegate()
		{
			this.gclass1414_0.method_15();
		}, true);
	}

	// Token: 0x0600417A RID: 16762 RVA: 0x0002EDB4 File Offset: 0x0002CFB4
	internal override bool OnKeyDown(GEnum104 genum104_0)
	{
		return !this.gclass1414_0.method_0() && base.OnKeyDown(genum104_0);
	}

	// Token: 0x0600417B RID: 16763 RVA: 0x0002EDCC File Offset: 0x0002CFCC
	protected override void Dispose(bool bool_6)
	{
		this.gclass1414_0.Dispose();
		base.Dispose(bool_6);
	}

	// Token: 0x04002FCB RID: 12235
	private const int int_0 = 40;

	// Token: 0x04002FCC RID: 12236
	private readonly GClass1414 gclass1414_0;

	// Token: 0x04002FCD RID: 12237
	private readonly Action<string> action_0;

	// Token: 0x04002FCE RID: 12238
	private bool bool_5;
}
