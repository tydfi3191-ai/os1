using System;

// Token: 0x02000512 RID: 1298
[Attribute2]
internal sealed class Class32 : Class30
{
	// Token: 0x060027A8 RID: 10152 RVA: 0x0001ECC6 File Offset: 0x0001CEC6
	internal Class32(Class34 class34_1, Class49 class49_1) : base(class34_1, class49_1)
	{
		base.method_3();
	}

	// Token: 0x060027A9 RID: 10153 RVA: 0x000E6ADC File Offset: 0x000E4CDC
	protected override string GetText()
	{
		GClass934 gclass934_ = GClass567.gclass934_0;
		string text = (gclass934_ != null) ? gclass934_.string_1 : null;
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return GClass1486.gclass1494_23 ?? "Player";
	}
}
