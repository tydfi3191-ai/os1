using System;

// Token: 0x0200023D RID: 573
public sealed class GClass317 : GClass304
{
	// Token: 0x060011AA RID: 4522 RVA: 0x000119FA File Offset: 0x0000FBFA
	public GClass317() : base(2)
	{
	}

	// Token: 0x060011AB RID: 4523 RVA: 0x00011A03 File Offset: 0x0000FC03
	public string GetText0574_955()
	{
		return this.text2;
	}

	// Token: 0x060011AC RID: 4524 RVA: 0x00011A0B File Offset: 0x0000FC0B
	public void SetText0574_956(string string_0)
	{
		this.text2 = string_0;
	}

	// Token: 0x060011AD RID: 4525 RVA: 0x00011A14 File Offset: 0x0000FC14
	public override object Method1135()
	{
		return this.GetText0574_955();
	}

	// Token: 0x060011AE RID: 4526 RVA: 0x00011A1C File Offset: 0x0000FC1C
	public override void Method1136(object object_0)
	{
		this.SetText0574_956((string)object_0);
	}

	// Token: 0x060011AF RID: 4527 RVA: 0x0006E0D4 File Offset: 0x0006C2D4
	public override GClass304 Method1137(GClass304 gclass304_0)
	{
		base.SetType0637_1116(gclass304_0.GetType0637_1115());
		int number0636_ = gclass304_0.GetNumber0636_1112();
		if (number0636_ != 2)
		{
			if (number0636_ != 7)
			{
				throw new ArgumentOutOfRangeException();
			}
			this.SetText0574_956((string)((GClass324)gclass304_0).GetValue0650_1133());
		}
		else
		{
			this.SetText0574_956(((GClass317)gclass304_0).GetText0574_955());
		}
		return this;
	}

	// Token: 0x060011B0 RID: 4528 RVA: 0x00011A2A File Offset: 0x0000FC2A
	public override GClass304 Method1138()
	{
		GClass317 gclass = new GClass317();
		gclass.SetText0574_956(this.text2);
		gclass.SetType0637_1116(base.GetType0637_1115());
		return gclass;
	}

	// Token: 0x040008BC RID: 2236
	private string text2;
}
