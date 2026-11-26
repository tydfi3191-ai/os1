using System;

// Token: 0x020007BF RID: 1983
public sealed class GClass1073 : GClass1072
{
	// Token: 0x060039D3 RID: 14803 RVA: 0x00181DC0 File Offset: 0x0017FFC0
	public GClass1073(GClass1095 gclass1095_1, GStruct84 gstruct84_3, int int_18, bool bool_11, GEnum223 genum223_1, string string_2, int int_19) : base(gclass1095_1, gstruct84_3, int_18, bool_11, genum223_1, string_2)
	{
		GClass1073.GClass1029 catchBananaClosure = new GClass1073.GClass1029();
		GClass1087 gclass = this.gclass1095_0.gclass1083_0 as GClass1087;
		float float_ = (float)gclass.gclass1543_0.method_2() * 1.6f + 0.6f;
		catchBananaClosure.gclass1413_0 = new GClass1413(GEnum201.Scale, float_, 0.6f, this.int_0 - this.gclass1095_0.int_0, this.int_0, (GEnum264)0);
		this.list_1.ForEach(delegate(GClass1360 gclass1360_0)
		{
			gclass1360_0.list_0.Add(catchBananaClosure.gclass1413_0);
		});
		catchBananaClosure.gclass1413_1 = new GClass1413(GEnum201.Rotation, GClass1545.smethod_6(-1f, 1f), GClass1545.smethod_6(-1f, 1f), this.int_0 - this.gclass1095_0.int_0, this.int_0, (GEnum264)0);
		this.list_1.ForEach(new Action<GClass1360>(catchBananaClosure.method_0));
		if (this.gclass1095_0.list_2.Count > 0)
		{
			base.SetComboColour(this.gclass1095_0.list_2[gclass.gclass1543_0.Next(0, this.gclass1095_0.list_2.Count)]);
		}
		this.genum165_0 &= ~GEnum165.NewCombo;
		this.int_17 = int_19;
	}

	// Token: 0x060039D4 RID: 14804 RVA: 0x000090C4 File Offset: 0x000072C4
	internal override bool BreaksComboOnMiss()
	{
		return false;
	}

	// Token: 0x060039D5 RID: 14805 RVA: 0x00029ED3 File Offset: 0x000280D3
	internal override void PlayHitSound()
	{
		GClass1519.smethod_23("metronomelow", GClass1519.smethod_43(GClass1519.smethod_44()), (GEnum199)3, true).method_4(0.77f + (float)this.int_17 * 0.006f);
	}

	// Token: 0x060039D6 RID: 14806 RVA: 0x00181F20 File Offset: 0x00180120
	internal override void SetComboColour(GStruct88 gstruct88_1)
	{
		int num = GClass1545.smethod_1(0, 3);
		GStruct88 comboColour;
		if (num != 1)
		{
			if (num != 2)
			{
				comboColour = new GStruct88(byte.MaxValue, 240, 0);
			}
			else
			{
				comboColour = new GStruct88(214, 221, 28);
			}
		}
		else
		{
			comboColour = new GStruct88(byte.MaxValue, 192, 0);
		}
		base.SetComboColour(comboColour);
	}

	// Token: 0x060039D7 RID: 14807 RVA: 0x00029F03 File Offset: 0x00028103
	internal override GEnum162 GetOrCalculateJudgement()
	{
		this.bool_1 = true;
		if (this.bool_9)
		{
			this.genum162_0 = (GEnum162)16384;
			this.PlayHitSound();
		}
		else
		{
			this.genum162_0 = (GEnum162)0;
		}
		this.ApplyJudgementAnimation(this.genum162_0 > (GEnum162)0);
		return this.genum162_0;
	}

	// Token: 0x060039D8 RID: 14808 RVA: 0x00029F43 File Offset: 0x00028143
	public void method_10()
	{
		base.PlayHitSound();
	}

	// Token: 0x04002AC5 RID: 10949
	private int int_17;

	// Token: 0x020007C0 RID: 1984
	public sealed class GClass1029
	{
		// Token: 0x060039D9 RID: 14809 RVA: 0x00029F4B File Offset: 0x0002814B
		internal void method_0(GClass1360 gclass1360_0)
		{
			gclass1360_0.list_0.Add(this.gclass1413_1);
		}

		// Token: 0x04002AC6 RID: 10950
		public GClass1413 gclass1413_0;

		// Token: 0x04002AC7 RID: 10951
		public GClass1413 gclass1413_1;
	}
}
