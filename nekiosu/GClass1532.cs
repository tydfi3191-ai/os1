using System;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x02000BAE RID: 2990
public sealed class GClass1532 : GClass1531
{
	// Token: 0x0600524C RID: 21068 RVA: 0x0020B97C File Offset: 0x00209B7C
	internal GClass1532(Stream stream_0, bool bool_4 = false, bool bool_5 = false)
	{
		this.gclass1623_0 = new GClass1623(new GDelegate141(this.method_4), new GDelegate142(this.method_5), new GDelegate143(this.method_6), new GDelegate144(this.method_7));
		this.SetDirectStream(bool_4);
		this.bool_3 = bool_5;
		GEnum286 genum286_ = (GEnum286)((!this.IsDirectStream()) ? 2228224 : Class160.StreamFlags);
		if (stream_0 == null)
		{
			throw new GException25();
		}
		this.gstream19_0 = (stream_0 as GStream19);
		if (this.gstream19_0 == null)
		{
			this.gstream19_0 = new GStream19(stream_0, bool_4 ? 8 : -1, null);
		}
		this.int_1 = GClass1627.BASS_StreamCreateFileUser((GEnum295)0, genum286_, this.gclass1623_0, IntPtr.Zero);
		if (this.int_1 == 0)
		{
			GStream19 gstream = this.gstream19_0;
			if (gstream != null)
			{
				gstream.Dispose();
			}
			throw new GException25();
		}
		GEnum110 genum110_ = GClass1627.smethod_0(this.int_1).genum110_0;
		if (genum110_ <= GEnum110.BASS_CTYPE_STREAM_MP3)
		{
			if (genum110_ == GEnum110.BASS_CTYPE_STREAM_OGG || genum110_ - GEnum110.BASS_CTYPE_STREAM_MP2 <= 1)
			{
				goto IL_15E;
			}
		}
		else if (genum110_ == GEnum110.BASS_CTYPE_STREAM_WAV || genum110_ == GEnum110.BASS_CTYPE_STREAM_WAV_PCM || genum110_ == GEnum110.BASS_CTYPE_STREAM_WAV_FLOAT)
		{
			goto IL_15E;
		}
		GClass1627.BASS_StreamFree(this.int_1);
		GStream19 gstream2 = this.gstream19_0;
		if (gstream2 != null)
		{
			gstream2.Dispose();
		}
		throw new GException25();
		IL_15E:
		if (this.IsDirectStream())
		{
			base.method_1(this.int_2 = this.int_1);
		}
		else
		{
			base.method_1(this.int_2 = GClass1624.BASS_FX_TempoCreate(this.int_1, (GEnum286)(Class160.StreamFlags | (bool_5 ? 4 : 0))));
			this.int_3 = GClass1624.BASS_FX_ReverseCreate(this.int_1, 5f, (GEnum286)0);
			GClass1627.BASS_ChannelSetAttribute(base.method_0(), (GEnum280)65554, 1f);
			GClass1627.BASS_ChannelSetAttribute(base.method_0(), (GEnum280)65557, 4f);
			GClass1627.BASS_ChannelSetAttribute(base.method_0(), (GEnum280)65555, 30f);
			Class160.smethod_0(base.method_0());
		}
		Class160.smethod_1(base.method_0());
		this.double_0 = GClass1627.BASS_ChannelBytes2Seconds(base.method_0(), GClass1627.smethod_2(base.method_0())) * 1000.0;
		GClass1627.BASS_ChannelGetAttribute(base.method_0(), (GEnum280)1, ref this.float_0);
		this.float_1 = this.float_0;
		GClass1519.smethod_100(this);
	}

	// Token: 0x0600524D RID: 21069 RVA: 0x0020BBEC File Offset: 0x00209DEC
	internal override void ApplyChannelSettings()
	{
		GClass1627.BASS_ChannelSetAttribute(base.method_0(), (GEnum280)2, GClass1519.float_3);
		GClass1627.BASS_ChannelSetAttribute(base.method_0(), (GEnum280)1, this.float_0);
		GClass1627.BASS_ChannelSetAttribute(base.method_0(), (GEnum280)65536, (float)(GClass1519.smethod_37() - 100.0));
		this.float_1 = this.float_0;
		this.float_2 = 0f;
		base.ApplyChannelSettings();
	}

	// Token: 0x0600524E RID: 21070 RVA: 0x00038FE3 File Offset: 0x000371E3
	internal override void SetPitchShift(float float_4)
	{
		if (!this.IsDirectStream() && base.method_0() != 0)
		{
			if (float_4 != this.float_2)
			{
				this.float_2 = float_4;
				this.method_8();
				return;
			}
		}
	}

	// Token: 0x0600524F RID: 21071 RVA: 0x0003900E File Offset: 0x0003720E
	internal override float GetPitchFactor()
	{
		if (this.float_2 != 0f)
		{
			return (float)Math.Pow(2.0, (double)this.float_2 / 12.0);
		}
		return 1f;
	}

	// Token: 0x06005250 RID: 21072 RVA: 0x0020BC5C File Offset: 0x00209E5C
	protected override void ReleaseResources(bool bool_4)
	{
		if (base.method_0() != 0)
		{
			Class160.smethod_5(base.method_0());
		}
		if (this.int_2 != 0)
		{
			Class160.smethod_2(this.int_2);
		}
		if (this.int_3 != 0)
		{
			GClass1627.BASS_StreamFree(this.int_3);
		}
		if (this.int_1 != 0)
		{
			GClass1627.BASS_StreamFree(this.int_1);
		}
		base.method_1(0);
		this.int_2 = 0;
		this.int_3 = 0;
		this.int_1 = 0;
		this.genum277_0 = (GEnum277)0;
		if (this.gstream19_0 != null)
		{
			this.gstream19_0.Dispose();
		}
		this.gstream19_0 = null;
		GClass1519.smethod_101(this);
		base.ReleaseResources(bool_4);
	}

	// Token: 0x06005251 RID: 21073 RVA: 0x000090C4 File Offset: 0x000072C4
	internal override bool IsStreamAvailable()
	{
		return false;
	}

	// Token: 0x06005252 RID: 21074 RVA: 0x00039043 File Offset: 0x00037243
	internal override void Pause()
	{
		if (this.IsPlaying())
		{
			this.method_3();
		}
	}

	// Token: 0x06005253 RID: 21075 RVA: 0x00039054 File Offset: 0x00037254
	internal bool method_3()
	{
		if (this.bool_0)
		{
			return false;
		}
		if (this.IsPlaying())
		{
			Class160.Pause(base.method_0());
			this.genum277_0 = (GEnum277)0;
			return true;
		}
		Class160.Play(base.method_0(), false);
		this.genum277_0 = (GEnum277)1;
		return false;
	}

	// Token: 0x06005254 RID: 21076 RVA: 0x00039092 File Offset: 0x00037292
	internal override void Play(bool bool_4 = true)
	{
		this.genum277_0 = (GEnum277)1;
		Class160.Play(base.method_0(), bool_4);
	}

	// Token: 0x06005255 RID: 21077 RVA: 0x000390A8 File Offset: 0x000372A8
	internal override void Seek(double double_3)
	{
		Class160.smethod_8(base.method_0(), double_3 / 1000.0);
	}

	// Token: 0x06005256 RID: 21078 RVA: 0x00006E54 File Offset: 0x00005054
	private void method_4(IntPtr intptr_0)
	{
	}

	// Token: 0x06005257 RID: 21079 RVA: 0x0020BD04 File Offset: 0x00209F04
	private long method_5(IntPtr intptr_0)
	{
		if (this.gstream19_0 == null)
		{
			return 0L;
		}
		try
		{
			return this.gstream19_0.Length;
		}
		catch
		{
		}
		return 0L;
	}

	// Token: 0x06005258 RID: 21080 RVA: 0x0020BD50 File Offset: 0x00209F50
	private int method_6(IntPtr intptr_0, int int_4, IntPtr intptr_1)
	{
		if (this.gstream19_0 == null)
		{
			return 0;
		}
		try
		{
			if (int_4 > this.byte_0.Length)
			{
				this.byte_0 = new byte[int_4];
			}
			if (!this.gstream19_0.CanRead)
			{
				return 0;
			}
			int num = this.gstream19_0.Read(this.byte_0, 0, int_4);
			Marshal.Copy(this.byte_0, 0, intptr_0, num);
			return num;
		}
		catch
		{
		}
		return 0;
	}

	// Token: 0x06005259 RID: 21081 RVA: 0x0020BDCC File Offset: 0x00209FCC
	private bool method_7(long long_0, IntPtr intptr_0)
	{
		if (this.gstream19_0 == null)
		{
			return false;
		}
		try
		{
			return this.gstream19_0.Seek(long_0, SeekOrigin.Begin) == long_0;
		}
		catch
		{
		}
		return false;
	}

	// Token: 0x0600525A RID: 21082 RVA: 0x0020BE10 File Offset: 0x0020A010
	internal override double GetPosition()
	{
		long num = Class160.smethod_7(base.method_0());
		if (num >= 0L || !Class160.IsLowLatency)
		{
			this.double_2 = GClass1627.BASS_ChannelBytes2Seconds(base.method_0(), num) * 1000.0;
		}
		return this.double_2;
	}

	// Token: 0x0600525B RID: 21083 RVA: 0x000390C1 File Offset: 0x000372C1
	public override bool IsPlaying()
	{
		return Class160.smethod_6(base.method_0()) - 1 <= 1;
	}

	// Token: 0x0600525C RID: 21084 RVA: 0x000390D6 File Offset: 0x000372D6
	internal override float GetVolume()
	{
		return this.float_3;
	}

	// Token: 0x0600525D RID: 21085 RVA: 0x000390DE File Offset: 0x000372DE
	internal override void SetVolume(float float_4)
	{
		if (this.float_3 != float_4)
		{
			this.float_3 = float_4;
			GClass1627.BASS_ChannelSetAttribute(this.int_2, (GEnum280)2, this.float_3);
			GClass1627.BASS_ChannelSetAttribute(this.int_3, (GEnum280)2, this.float_3);
		}
	}

	// Token: 0x0600525E RID: 21086 RVA: 0x00006E54 File Offset: 0x00005054
	public override void Update()
	{
	}

	// Token: 0x0600525F RID: 21087 RVA: 0x00039116 File Offset: 0x00037316
	public override bool GetPreservePitch()
	{
		return base.GetPreservePitch();
	}

	// Token: 0x06005260 RID: 21088 RVA: 0x0003911E File Offset: 0x0003731E
	public override void SetPreservePitch(bool bool_4)
	{
		base.SetPreservePitch(bool_4);
		this.method_8();
	}

	// Token: 0x06005261 RID: 21089 RVA: 0x0003912D File Offset: 0x0003732D
	public override double GetPlaybackRate()
	{
		return this.double_1;
	}

	// Token: 0x06005262 RID: 21090 RVA: 0x00039135 File Offset: 0x00037335
	public override void SetPlaybackRate(double double_3)
	{
		if (double_3 != this.double_1)
		{
			this.double_1 = double_3;
			this.method_8();
		}
	}

	// Token: 0x06005263 RID: 21091 RVA: 0x0020BE60 File Offset: 0x0020A060
	private void method_8()
	{
		if (this.float_2 != 0f)
		{
			float pitchFactor = this.GetPitchFactor();
			double num = this.GetPreservePitch() ? (this.double_1 / 100.0) : 1.0;
			double num2 = this.GetPreservePitch() ? ((double)this.float_1) : ((double)this.float_1 * this.double_1 / 100.0);
			GClass1627.BASS_ChannelSetAttribute(base.method_0(), (GEnum280)1, (float)(num2 * (double)pitchFactor));
			GClass1627.BASS_ChannelSetAttribute(base.method_0(), (GEnum280)65536, (float)((num / (double)pitchFactor - 1.0) * 100.0));
			return;
		}
		if (!this.GetPreservePitch())
		{
			GClass1627.BASS_ChannelSetAttribute(base.method_0(), (GEnum280)1, (float)((double)this.float_1 * this.double_1 / 100.0));
			GClass1627.BASS_ChannelSetAttribute(base.method_0(), (GEnum280)65536, 0f);
			return;
		}
		GClass1627.BASS_ChannelSetAttribute(base.method_0(), (GEnum280)1, this.float_1);
		GClass1627.BASS_ChannelSetAttribute(base.method_0(), (GEnum280)65536, (float)(this.double_1 - 100.0));
	}

	// Token: 0x04003EAA RID: 16042
	internal int int_2;

	// Token: 0x04003EAB RID: 16043
	internal int int_3;

	// Token: 0x04003EAC RID: 16044
	internal GStream19 gstream19_0;

	// Token: 0x04003EAD RID: 16045
	internal GEnum277 genum277_0;

	// Token: 0x04003EAE RID: 16046
	private float float_0;

	// Token: 0x04003EAF RID: 16047
	private float float_1;

	// Token: 0x04003EB0 RID: 16048
	private float float_2;

	// Token: 0x04003EB1 RID: 16049
	internal bool bool_3;

	// Token: 0x04003EB2 RID: 16050
	private GClass1623 gclass1623_0;

	// Token: 0x04003EB3 RID: 16051
	private byte[] byte_0 = new byte[32768];

	// Token: 0x04003EB4 RID: 16052
	private float float_3 = -1f;

	// Token: 0x04003EB5 RID: 16053
	private double double_1 = 100.0;

	// Token: 0x04003EB6 RID: 16054
	private double double_2;
}
