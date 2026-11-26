using System;
using System.IO;

// Token: 0x02000BAD RID: 2989
public abstract class GClass1531 : IDisposable
{
	// Token: 0x06005230 RID: 21040 RVA: 0x00038F48 File Offset: 0x00037148
	private static GClass1533 smethod_0(GClass1051 gclass1051_1)
	{
		return new GClass1533
		{
			double_0 = (double)((gclass1051_1.int_17 < 0) ? 600000 : (gclass1051_1.int_17 + 10000))
		};
	}

	// Token: 0x06005231 RID: 21041 RVA: 0x0020B8B8 File Offset: 0x00209AB8
	internal static GClass1531 Create(GClass1051 gclass1051_1, bool bool_3, bool bool_4, GClass1531 gclass1531_0)
	{
		GClass1531 gclass = null;
		GClass1532 gclass2 = gclass1531_0 as GClass1532;
		Stream stream = (gclass2 == null || gclass2.gclass1051_0 != gclass1051_1 || gclass2.gstream19_0 == null) ? gclass1051_1.method_44() : new GStream19(gclass1051_1.method_44(), bool_3 ? 4 : -1, gclass2.gstream19_0);
		if (stream == null)
		{
			gclass = GClass1531.smethod_0(gclass1051_1);
		}
		else
		{
			try
			{
				gclass = new GClass1532(stream, bool_3, bool_4);
			}
			catch (GException25)
			{
				gclass = GClass1531.smethod_0(gclass1051_1);
			}
		}
		if (gclass != null)
		{
			gclass.gclass1051_0 = gclass1051_1;
		}
		return gclass;
	}

	// Token: 0x06005232 RID: 21042 RVA: 0x0020B944 File Offset: 0x00209B44
	~GClass1531()
	{
		if (!this.bool_0)
		{
			this.ReleaseResources(false);
		}
	}

	// Token: 0x06005233 RID: 21043 RVA: 0x00038F72 File Offset: 0x00037172
	public void Dispose()
	{
		this.bool_0 = true;
		this.ReleaseResources(true);
	}

	// Token: 0x06005234 RID: 21044 RVA: 0x00006E54 File Offset: 0x00005054
	protected virtual void ReleaseResources(bool bool_3)
	{
	}

	// Token: 0x06005235 RID: 21045
	internal abstract float GetVolume();

	// Token: 0x06005236 RID: 21046
	internal abstract void SetVolume(float float_0);

	// Token: 0x06005237 RID: 21047 RVA: 0x00038F82 File Offset: 0x00037182
	internal virtual bool IsDirectStream()
	{
		return this.bool_1;
	}

	// Token: 0x06005238 RID: 21048 RVA: 0x00038F8A File Offset: 0x0003718A
	internal virtual void SetDirectStream(bool bool_3)
	{
		this.bool_1 = bool_3;
	}

	// Token: 0x06005239 RID: 21049 RVA: 0x00009E06 File Offset: 0x00008006
	internal virtual bool IsStreamAvailable()
	{
		return true;
	}

	// Token: 0x0600523A RID: 21050 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void SetPitchShift(float float_0)
	{
	}

	// Token: 0x0600523B RID: 21051 RVA: 0x0002AB67 File Offset: 0x00028D67
	internal virtual float GetPitchFactor()
	{
		return 1f;
	}

	// Token: 0x0600523C RID: 21052 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void ApplyChannelSettings()
	{
	}

	// Token: 0x0600523D RID: 21053
	internal abstract double GetPosition();

	// Token: 0x0600523E RID: 21054 RVA: 0x00038F93 File Offset: 0x00037193
	internal int method_0()
	{
		return this.int_0;
	}

	// Token: 0x0600523F RID: 21055 RVA: 0x00038F9B File Offset: 0x0003719B
	internal void method_1(int int_2)
	{
		this.int_0 = int_2;
	}

	// Token: 0x06005240 RID: 21056
	internal abstract void Seek(double double_1);

	// Token: 0x06005241 RID: 21057
	internal abstract void Play(bool bool_3);

	// Token: 0x06005242 RID: 21058
	internal abstract void Pause();

	// Token: 0x06005243 RID: 21059
	public abstract bool IsPlaying();

	// Token: 0x06005244 RID: 21060
	public abstract void Update();

	// Token: 0x06005245 RID: 21061 RVA: 0x00038FA4 File Offset: 0x000371A4
	internal void method_2()
	{
		this.Pause();
		this.Seek(0.0);
	}

	// Token: 0x06005246 RID: 21062
	public abstract double GetPlaybackRate();

	// Token: 0x06005247 RID: 21063
	public abstract void SetPlaybackRate(double double_1);

	// Token: 0x06005248 RID: 21064 RVA: 0x00038FBB File Offset: 0x000371BB
	public virtual bool GetPreservePitch()
	{
		return this.bool_2;
	}

	// Token: 0x06005249 RID: 21065 RVA: 0x00038FC3 File Offset: 0x000371C3
	public virtual void SetPreservePitch(bool bool_3)
	{
		this.bool_2 = bool_3;
	}

	// Token: 0x0600524A RID: 21066 RVA: 0x00038FCC File Offset: 0x000371CC
	internal virtual bool ShouldScaleEffectsWithRate()
	{
		return this.gclass1051_0 != null && this.gclass1051_0.bool_17;
	}

	// Token: 0x04003EA3 RID: 16035
	internal GClass1051 gclass1051_0;

	// Token: 0x04003EA4 RID: 16036
	internal bool bool_0;

	// Token: 0x04003EA5 RID: 16037
	private bool bool_1;

	// Token: 0x04003EA6 RID: 16038
	internal double double_0;

	// Token: 0x04003EA7 RID: 16039
	private int int_0;

	// Token: 0x04003EA8 RID: 16040
	internal int int_1;

	// Token: 0x04003EA9 RID: 16041
	private bool bool_2;
}
