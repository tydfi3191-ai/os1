using System;

// Token: 0x02000BBE RID: 3006
public sealed class GClass1538 : IDisposable
{
	// Token: 0x060052B4 RID: 21172 RVA: 0x00039414 File Offset: 0x00037614
	internal GClass1538(int int_2)
	{
		this.method_9(int_2);
	}

	// Token: 0x060052B5 RID: 21173 RVA: 0x00039439 File Offset: 0x00037639
	public float method_0()
	{
		return this.float_0;
	}

	// Token: 0x060052B6 RID: 21174 RVA: 0x00039441 File Offset: 0x00037641
	public void method_1(float float_5)
	{
		if (float_5 != this.float_0)
		{
			this.float_0 = float_5;
			this.method_5();
		}
	}

	// Token: 0x060052B7 RID: 21175 RVA: 0x00039459 File Offset: 0x00037659
	public void method_2(float float_5)
	{
		if (float_5 != this.float_1)
		{
			this.float_1 = GClass1614.smethod_18(float_5, -1f, 1f);
			this.method_5();
		}
	}

	// Token: 0x060052B8 RID: 21176 RVA: 0x00039480 File Offset: 0x00037680
	public void method_3(float float_5)
	{
		if (float_5 != this.float_2)
		{
			this.float_2 = float_5;
			this.method_5();
		}
	}

	// Token: 0x060052B9 RID: 21177 RVA: 0x00039498 File Offset: 0x00037698
	public void method_4(float float_5)
	{
		if (float_5 != this.float_3)
		{
			this.float_3 = float_5;
			this.method_5();
		}
	}

	// Token: 0x060052BA RID: 21178 RVA: 0x0020D860 File Offset: 0x0020BA60
	internal void method_5()
	{
		if (!this.method_6())
		{
			return;
		}
		if (this.float_2 > 0f)
		{
			if (GClass722.gclass722_0 != null)
			{
				this.float_1 = GClass722.gclass722_0.GetReplayCursorPosition().X / 512f - 0.5f;
			}
			else
			{
				this.float_1 = GClass1328.gstruct84_0.X / GClass1187.gclass1433_0.method_2() / (float)GClass1187.gclass1433_0.method_0() - 0.5f;
			}
			this.float_1 *= this.float_2;
		}
		GClass1627.BASS_ChannelSetAttribute(this.int_0, (GEnum280)2, Math.Min(1f, this.float_0 * (this.bool_2 ? GClass1519.smethod_41() : GClass1519.smethod_40()) / 100f));
		GClass1627.BASS_ChannelSetAttribute(this.int_0, (GEnum280)3, this.float_1);
		GClass1627.BASS_ChannelSetAttribute(this.int_0, (GEnum280)1, this.float_4 * this.float_3);
	}

	// Token: 0x060052BB RID: 21179 RVA: 0x000394B0 File Offset: 0x000376B0
	private bool method_6()
	{
		return this.int_0 != 0;
	}

	// Token: 0x060052BC RID: 21180 RVA: 0x0020D954 File Offset: 0x0020BB54
	public int method_7()
	{
		if (!this.method_6())
		{
			this.int_0 = Class160.smethod_3(this.int_1, false);
			GClass1627.BASS_ChannelSetAttribute(this.int_0, (GEnum280)11, 1f);
			GClass1627.BASS_ChannelGetAttribute(this.int_0, (GEnum280)1, ref this.float_4);
			this.method_5();
		}
		return this.int_0;
	}

	// Token: 0x060052BD RID: 21181 RVA: 0x000394BB File Offset: 0x000376BB
	private bool method_8()
	{
		return this.int_1 != 0 && this.int_1 != -1;
	}

	// Token: 0x060052BE RID: 21182 RVA: 0x000394D3 File Offset: 0x000376D3
	public void method_9(int int_2)
	{
		if (int_2 != this.int_1)
		{
			this.int_1 = int_2;
			this.method_10();
		}
	}

	// Token: 0x060052BF RID: 21183 RVA: 0x000394EB File Offset: 0x000376EB
	private void method_10()
	{
		this.int_0 = 0;
	}

	// Token: 0x060052C0 RID: 21184 RVA: 0x000394F4 File Offset: 0x000376F4
	internal void Play(bool bool_3, bool bool_4)
	{
		if (this.bool_1)
		{
			return;
		}
		if (!this.method_8())
		{
			this.bool_0 = true;
			return;
		}
		if (bool_4)
		{
			this.method_10();
		}
		int int_ = this.method_7();
		this.method_5();
		Class160.Play(int_, bool_3);
		this.bool_0 = true;
	}

	// Token: 0x060052C1 RID: 21185 RVA: 0x00039532 File Offset: 0x00037732
	internal void method_11(bool bool_3)
	{
		if (this.method_6())
		{
			Class160.smethod_5(this.int_0);
		}
	}

	// Token: 0x060052C2 RID: 21186 RVA: 0x0020D9B0 File Offset: 0x0020BBB0
	~GClass1538()
	{
		this.method_12(false);
	}

	// Token: 0x060052C3 RID: 21187 RVA: 0x00039548 File Offset: 0x00037748
	public void Dispose()
	{
		if (!this.bool_1)
		{
			this.bool_1 = true;
			this.method_12(true);
			GC.SuppressFinalize(this);
		}
	}

	// Token: 0x060052C4 RID: 21188 RVA: 0x00039566 File Offset: 0x00037766
	protected void method_12(bool bool_3)
	{
		this.method_11(true);
	}

	// Token: 0x060052C5 RID: 21189 RVA: 0x0003956F File Offset: 0x0003776F
	public bool method_13()
	{
		return this.method_6() && Class160.smethod_6(this.int_0) != 0;
	}

	// Token: 0x060052C6 RID: 21190 RVA: 0x00039589 File Offset: 0x00037789
	internal bool method_14()
	{
		return (!this.method_8() || Class160.smethod_6(this.int_0) == 0) && this.bool_0;
	}

	// Token: 0x060052C7 RID: 21191 RVA: 0x000395A8 File Offset: 0x000377A8
	internal void Pause()
	{
		if (this.method_13() && this.method_6())
		{
			Class160.Pause(this.int_0);
		}
	}

	// Token: 0x04003EFF RID: 16127
	private float float_0 = 1f;

	// Token: 0x04003F00 RID: 16128
	private float float_1;

	// Token: 0x04003F01 RID: 16129
	private float float_2;

	// Token: 0x04003F02 RID: 16130
	private float float_3 = 1f;

	// Token: 0x04003F03 RID: 16131
	private int int_0;

	// Token: 0x04003F04 RID: 16132
	private int int_1;

	// Token: 0x04003F05 RID: 16133
	private float float_4;

	// Token: 0x04003F06 RID: 16134
	private bool bool_0;

	// Token: 0x04003F07 RID: 16135
	internal bool bool_1;

	// Token: 0x04003F08 RID: 16136
	internal bool bool_2;
}
