using System;

// Token: 0x02000511 RID: 1297
[Attribute2]
internal sealed class Class31 : Class30
{
	// Token: 0x060027A6 RID: 10150 RVA: 0x0001EC94 File Offset: 0x0001CE94
	internal Class31(Class34 class34_1, Class49 class49_1) : base(class34_1, class49_1)
	{
		class49_1.method_2(Class50.Text("text", "Text", "What is written.", "Circles!", 100));
		base.method_3();
	}

	// Token: 0x060027A7 RID: 10151 RVA: 0x000E6AAC File Offset: 0x000E4CAC
	protected override string GetText()
	{
		string text = this.class49_0.method_4("text");
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return " ";
	}
}
