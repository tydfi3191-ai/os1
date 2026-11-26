using System;

// Token: 0x020008CC RID: 2252
public sealed class GClass1217 : GClass1208
{
	// Token: 0x06004091 RID: 16529 RVA: 0x0002E238 File Offset: 0x0002C438
	public GClass1217(GEnum116 genum116_0, GClass1492 gclass1492_1, string string_1 = null, bool bool_4 = true, float float_2 = 0f) : this(GClass1311.smethod_0(genum116_0), genum116_0.ToString(), gclass1492_1, string_1, bool_4, float_2)
	{
	}

	// Token: 0x06004092 RID: 16530 RVA: 0x0002E259 File Offset: 0x0002C459
	public GClass1217(string string_1, GClass1492 gclass1492_1, string string_2 = null, bool bool_4 = true, float float_2 = 0f) : this(string_1, null, gclass1492_1, string_2, bool_4, float_2)
	{
	}

	// Token: 0x06004093 RID: 16531 RVA: 0x001A1BD8 File Offset: 0x0019FDD8
	internal static float smethod_0(params string[] string_1)
	{
		float num = 0f;
		for (int i = 0; i < string_1.Length; i++)
		{
			using (GClass1367 gclass = new GClass1367(string_1[i], 12f, GStruct84.Zero, 1f, true, GStruct88.White))
			{
				num = Math.Max(num, gclass.GetTextSize().X);
			}
		}
		return num;
	}

	// Token: 0x06004094 RID: 16532 RVA: 0x001A1C48 File Offset: 0x0019FE48
	private GClass1217(string string_1, string string_2, GClass1492 gclass1492_1, string string_3, bool bool_4, float float_2)
	{
		this.gclass1492_0 = gclass1492_1;
		this.double_0 = gclass1492_1.GetValue();
		this.string_0 = string_3;
		this.bool_2 = bool_4;
		gclass1492_1.SubscribeChanged(new EventHandler(this.method_19));
		this.gclass1367_0 = new GClass1367(string_1, 12f, GStruct84.Zero, 1f, true, GStruct88.White);
		this.gclass1405_0.method_11(this.gclass1367_0);
		GStruct84 textSize = this.gclass1367_0.GetTextSize();
		base.method_2(new GStruct84(Math.Max(textSize.X, float_2), textSize.Y));
		this.gclass1401_0 = new GClass1401(this.gclass1405_0, gclass1492_1.method_0(), gclass1492_1.method_2(), gclass1492_1.GetValue(), new GStruct84(base.method_1().X + 5f, base.method_1().Y / 2f), (int)(244f - base.method_1().X - 5f));
		GClass1401 gclass = this.gclass1401_0;
		gclass.gdelegate116_0 = (GClass1401.GDelegate116)Delegate.Combine(gclass.gdelegate116_0, new GClass1401.GDelegate116(this.method_21));
		this.gclass1401_0.bool_3 = true;
		this.gclass1401_0.double_4 = ((gclass1492_1 is GClass1493) ? 1.0 : 0.01);
		base.method_9(string_1);
		if (string_2 != null)
		{
			base.method_9(string_2);
		}
		this.method_20();
	}

	// Token: 0x06004095 RID: 16533 RVA: 0x0002E269 File Offset: 0x0002C469
	internal override bool IsDefaultValue()
	{
		GClass1492 gclass = this.gclass1492_0;
		return gclass == null || gclass.method_4();
	}

	// Token: 0x06004096 RID: 16534 RVA: 0x0002E27C File Offset: 0x0002C47C
	internal string method_17()
	{
		return this.string_0;
	}

	// Token: 0x06004097 RID: 16535 RVA: 0x0002E284 File Offset: 0x0002C484
	internal void method_18(string string_1)
	{
		if (!(string_1 == this.string_0))
		{
			this.string_0 = string_1;
			this.method_20();
		}
	}

	// Token: 0x06004098 RID: 16536 RVA: 0x0002E2A1 File Offset: 0x0002C4A1
	private void method_19(object sender, EventArgs e)
	{
		this.double_0 = this.gclass1492_0.GetValue();
		this.gclass1401_0.method_22(this.gclass1492_0.GetValue(), false, false);
		base.method_0();
	}

	// Token: 0x06004099 RID: 16537 RVA: 0x0002E2D2 File Offset: 0x0002C4D2
	protected override void ResetToDefault()
	{
		this.gclass1492_0.SetValue(this.gclass1492_0.double_3);
		base.ResetToDefault();
	}

	// Token: 0x0600409A RID: 16538 RVA: 0x001A1DC8 File Offset: 0x0019FFC8
	private void method_20()
	{
		if (!string.IsNullOrEmpty(this.method_17()))
		{
			if (this.bool_2)
			{
				GClass1401 gclass = this.gclass1401_0;
				GClass1492 gclass2 = this.gclass1492_0;
				gclass.method_7(((gclass2 != null) ? gclass2.ToString() : null) + this.method_17());
				return;
			}
			this.gclass1401_0.method_7(((this.gclass1492_0 is GClass1493) ? this.double_0.ToString("0", GClass1187.numberFormatInfo_0) : this.double_0.ToString("0.##", GClass1187.numberFormatInfo_0)) + this.method_17());
		}
	}

	// Token: 0x0600409B RID: 16539 RVA: 0x0002E2F0 File Offset: 0x0002C4F0
	private void method_21(bool bool_4)
	{
		this.double_0 = this.gclass1401_0.double_1;
		if (this.bool_2 || bool_4)
		{
			this.gclass1492_0.SetValue(this.double_0);
		}
		this.method_20();
	}

	// Token: 0x0600409C RID: 16540 RVA: 0x0002E324 File Offset: 0x0002C524
	public override void Dispose()
	{
		base.Dispose();
		this.gclass1401_0.Dispose();
		this.gclass1492_0.UnsubscribeChanged(new EventHandler(this.method_19));
	}

	// Token: 0x04002F38 RID: 12088
	internal GClass1401 gclass1401_0;

	// Token: 0x04002F39 RID: 12089
	private GClass1367 gclass1367_0;

	// Token: 0x04002F3A RID: 12090
	private GClass1492 gclass1492_0;

	// Token: 0x04002F3B RID: 12091
	private double double_0;

	// Token: 0x04002F3C RID: 12092
	private string string_0;

	// Token: 0x04002F3D RID: 12093
	private bool bool_2;

	// Token: 0x04002F3E RID: 12094
	private bool bool_3 = true;
}
