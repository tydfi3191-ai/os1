using System;

// Token: 0x02000BB3 RID: 2995
public sealed class GClass1533 : GClass1531
{
	// Token: 0x0600526E RID: 21102 RVA: 0x000391C5 File Offset: 0x000373C5
	internal override void Seek(double double_3)
	{
		this.double_1 = double_3;
	}

	// Token: 0x0600526F RID: 21103 RVA: 0x000391CE File Offset: 0x000373CE
	internal override void Play(bool bool_4 = true)
	{
		if (bool_4)
		{
			this.double_1 = 0.0;
		}
		this.bool_3 = true;
	}

	// Token: 0x06005270 RID: 21104 RVA: 0x000391E9 File Offset: 0x000373E9
	internal override void Pause()
	{
		this.bool_3 = false;
	}

	// Token: 0x06005271 RID: 21105 RVA: 0x000391F2 File Offset: 0x000373F2
	public override bool IsPlaying()
	{
		return this.bool_3;
	}

	// Token: 0x06005272 RID: 21106 RVA: 0x000391FA File Offset: 0x000373FA
	internal override double GetPosition()
	{
		return this.double_1;
	}

	// Token: 0x06005273 RID: 21107 RVA: 0x00022933 File Offset: 0x00020B33
	internal override float GetVolume()
	{
		return 0f;
	}

	// Token: 0x06005274 RID: 21108 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void SetVolume(float float_0)
	{
	}

	// Token: 0x06005275 RID: 21109 RVA: 0x0020C278 File Offset: 0x0020A478
	public override void Update()
	{
		if (GClass1187.long_1 != this.long_0 && this.bool_3)
		{
			this.double_1 += GClass1187.double_8 * this.double_2 / 100.0;
			this.long_0 = GClass1187.long_1;
		}
	}

	// Token: 0x06005276 RID: 21110 RVA: 0x00039202 File Offset: 0x00037402
	public override double GetPlaybackRate()
	{
		return this.double_2;
	}

	// Token: 0x06005277 RID: 21111 RVA: 0x0003920A File Offset: 0x0003740A
	public override void SetPlaybackRate(double double_3)
	{
		if (double_3 != this.double_2)
		{
			this.double_2 = double_3;
		}
	}

	// Token: 0x06005278 RID: 21112 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool ShouldScaleEffectsWithRate()
	{
		return true;
	}

	// Token: 0x04003EC9 RID: 16073
	private bool bool_3;

	// Token: 0x04003ECA RID: 16074
	private double double_1;

	// Token: 0x04003ECB RID: 16075
	private long long_0;

	// Token: 0x04003ECC RID: 16076
	private double double_2 = 100.0;
}
