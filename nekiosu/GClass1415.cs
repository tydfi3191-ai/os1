using System;

// Token: 0x02000AA6 RID: 2726
public class GClass1415 : GClass1414
{
	// Token: 0x06004B9C RID: 19356 RVA: 0x001E8C2C File Offset: 0x001E6E2C
	public GClass1415(int int_4, GStruct84 gstruct84_0, float float_3, bool bool_8 = true, float float_4 = 0.98f) : base(string.Empty, (float)int_4, gstruct84_0, float_3, float_4, false)
	{
		if (bool_8)
		{
			this.gclass1367_0.int_8 = 0;
			base.method_14(GStruct88.TransparentWhite);
			base.method_13(GStruct88.TransparentWhite);
			this.gclass1367_0.method_53(true);
		}
	}

	// Token: 0x06004B9D RID: 19357 RVA: 0x00034BF8 File Offset: 0x00032DF8
	internal bool method_20()
	{
		return !this.textInputControl_0.bool_0;
	}

	// Token: 0x06004B9E RID: 19358 RVA: 0x00034C08 File Offset: 0x00032E08
	internal void method_21(bool bool_8)
	{
		this.textInputControl_0.bool_0 = !bool_8;
	}

	// Token: 0x06004B9F RID: 19359 RVA: 0x00034C19 File Offset: 0x00032E19
	internal bool method_22()
	{
		return this.bool_7 && this.IsEnabled();
	}

	// Token: 0x06004BA0 RID: 19360 RVA: 0x00034C2B File Offset: 0x00032E2B
	internal void method_23(bool bool_8)
	{
		if (this.bool_7 != bool_8)
		{
			this.bool_7 = bool_8;
			if (bool_8)
			{
				base.method_16(true);
				return;
			}
			this.Unfocus(false);
		}
	}

	// Token: 0x06004BA1 RID: 19361 RVA: 0x00034C4F File Offset: 0x00032E4F
	public override bool IsEnabled()
	{
		return base.IsEnabled();
	}

	// Token: 0x06004BA2 RID: 19362 RVA: 0x001E8C80 File Offset: 0x001E6E80
	public override void SetEnabled(bool bool_8)
	{
		if (this.IsEnabled() != bool_8)
		{
			base.SetEnabled(bool_8);
			if (bool_8)
			{
				base.method_16(true);
			}
		}
	}

	// Token: 0x06004BA3 RID: 19363 RVA: 0x001E8CAC File Offset: 0x001E6EAC
	internal override bool HandleKey(object object_0, GEnum104 genum104_0, bool bool_8)
	{
		if (this.textInputControl_0.TextBox.bool_0 || (this.textInputControl_0.TextBox.int_0 > 0 && GClass1187.int_2 - this.textInputControl_0.TextBox.int_0 < 80))
		{
			return true;
		}
		if (!base.method_0())
		{
			return false;
		}
		if (GClass1595.bool_0)
		{
			if (genum104_0 > GEnum104.A)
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
			if (genum104_0 == GEnum104.Left || genum104_0 == GEnum104.Right)
			{
				return this.method_20();
			}
			if (genum104_0 == GEnum104.A)
			{
				return this.GetText().Length > 0 && this == GClass1328.gclass1415_0;
			}
		}
		return false;
	}

	// Token: 0x06004BA4 RID: 19364 RVA: 0x00034C57 File Offset: 0x00032E57
	protected override void Unfocus(bool bool_8)
	{
		if (!this.method_22())
		{
			base.Unfocus(bool_8);
			return;
		}
		base.method_5(bool_8);
	}

	// Token: 0x06004BA5 RID: 19365 RVA: 0x001E8D6C File Offset: 0x001E6F6C
	internal override void UpdateCaret()
	{
		int length = this.textInputControl_0.TextBox.Text.Length;
		if (!this.method_20() && this.textInputControl_0.TextBox.SelectionStart != length)
		{
			this.textInputControl_0.TextBox.SelectionStart = this.textInputControl_0.TextBox.Text.Length;
		}
		base.UpdateCaret();
		GClass1360 gclass1360_ = this.gclass1360_0;
		gclass1360_.method_8(gclass1360_.method_7() | !this.method_20());
	}

	// Token: 0x06004BA6 RID: 19366 RVA: 0x001E8DF0 File Offset: 0x001E6FF0
	protected override void OnTextChanged(object sender, EventArgs e)
	{
		if (this.bool_2)
		{
			if (!this.bool_1)
			{
				if (this.textInputControl_0.Text.Length == 0)
				{
					this.bool_1 = true;
					this.textInputControl_0.Text = this.string_1;
				}
			}
			else if (this.textInputControl_0.Text.Length < this.string_1.Length)
			{
				this.bool_1 = true;
				this.textInputControl_0.Text = this.string_1;
			}
			else
			{
				string text = this.textInputControl_0.Text.Replace(this.string_1, string.Empty);
				if (text.Length > 0 && text != this.textInputControl_0.Text)
				{
					this.bool_1 = false;
					this.textInputControl_0.Text = text;
				}
			}
		}
		base.OnTextChanged(sender, e);
	}

	// Token: 0x06004BA7 RID: 19367 RVA: 0x00034C70 File Offset: 0x00032E70
	public string method_24()
	{
		return this.string_1;
	}

	// Token: 0x06004BA8 RID: 19368 RVA: 0x00034C78 File Offset: 0x00032E78
	public void method_25(string string_2)
	{
		this.bool_2 = (string_2.Length > 0);
		this.bool_1 = true;
		this.string_1 = string_2;
		this.SetText(this.string_1);
		this.UpdateCaret();
	}

	// Token: 0x06004BA9 RID: 19369 RVA: 0x00034CA9 File Offset: 0x00032EA9
	internal void method_26()
	{
		this.SetText(this.method_24() ?? string.Empty);
		if (this.bool_2)
		{
			this.bool_1 = true;
		}
		this.UpdateCaret();
	}

	// Token: 0x06004BAA RID: 19370 RVA: 0x00034CD5 File Offset: 0x00032ED5
	internal override string GetText()
	{
		if (this.bool_1)
		{
			return string.Empty;
		}
		return base.GetText();
	}

	// Token: 0x06004BAB RID: 19371 RVA: 0x00034CEB File Offset: 0x00032EEB
	internal override void SetText(string string_2)
	{
		this.bool_1 = (string_2 == this.string_1);
		base.SetText(string_2);
		this.UpdateCaret();
	}

	// Token: 0x0400385B RID: 14427
	private bool bool_7;

	// Token: 0x0400385C RID: 14428
	private string string_1;
}
