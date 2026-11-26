using System;
using System.Runtime.InteropServices;

// Token: 0x02000319 RID: 793
[ComVisible(false)]
public sealed class GClass436
{
	// Token: 0x060017D7 RID: 6103 RVA: 0x0007E2D8 File Offset: 0x0007C4D8
	public bool Method11825(string string_0, Exception exception_0)
	{
		bool result = false;
		GDelegate64 recoveredType = this._recoveredType09649319;
		if (recoveredType != null)
		{
			GEventArgs8 geventArgs = new GEventArgs8(string_0, exception_0);
			recoveredType(this, geventArgs);
			result = geventArgs.GetFlag9992_12767();
		}
		return result;
	}

	// Token: 0x060017D8 RID: 6104 RVA: 0x0007E30C File Offset: 0x0007C50C
	public bool Method11826(string string_0, Exception exception_0)
	{
		GDelegate66 recoveredType = this._recoveredType20139320;
		bool result;
		if (result = (recoveredType != null))
		{
			GEventArgs8 geventArgs = new GEventArgs8(string_0, exception_0);
			recoveredType(this, geventArgs);
			result = geventArgs.GetFlag9992_12767();
		}
		return result;
	}

	// Token: 0x060017D9 RID: 6105 RVA: 0x0007E340 File Offset: 0x0007C540
	public bool Method11827(string string_0)
	{
		bool result = true;
		GDelegate63 recoveredType = this._recoveredType08789316;
		if (recoveredType != null)
		{
			GEventArgs5 geventArgs = new GEventArgs5(string_0);
			recoveredType(this, geventArgs);
			result = geventArgs.GetFlag9563_12246();
		}
		return result;
	}

	// Token: 0x060017DA RID: 6106 RVA: 0x0007E370 File Offset: 0x0007C570
	public bool Method11828(string string_0)
	{
		bool result = true;
		GDelegate59 recoveredType = this._recoveredType03549318;
		if (recoveredType != null)
		{
			GEventArgs5 geventArgs = new GEventArgs5(string_0);
			recoveredType(this, geventArgs);
			result = geventArgs.GetFlag9563_12246();
		}
		return result;
	}

	// Token: 0x060017DB RID: 6107 RVA: 0x0007E3A0 File Offset: 0x0007C5A0
	public bool Method11829(string string_0, bool bool_0)
	{
		bool result = true;
		GDelegate61 recoveredType = this._recoveredType06809315;
		if (recoveredType != null)
		{
			GEventArgs6 geventArgs = new GEventArgs6(string_0, bool_0);
			recoveredType(this, geventArgs);
			result = geventArgs.GetFlag9563_12246();
		}
		return result;
	}

	// Token: 0x060017DC RID: 6108 RVA: 0x00015034 File Offset: 0x00013234
	public TimeSpan GetTimeSpan9321_11830()
	{
		return this.timeSpan2;
	}

	// Token: 0x060017DD RID: 6109 RVA: 0x0001503C File Offset: 0x0001323C
	public void SetTimeSpan9321_11831(TimeSpan timeSpan_0)
	{
		this.timeSpan2 = timeSpan_0;
	}

	// Token: 0x04000B27 RID: 2855
	public GDelegate61 _recoveredType06809315;

	// Token: 0x04000B28 RID: 2856
	public GDelegate63 _recoveredType08789316;

	// Token: 0x04000B29 RID: 2857
	public GDelegate60 _recoveredType03709317;

	// Token: 0x04000B2A RID: 2858
	public GDelegate59 _recoveredType03549318;

	// Token: 0x04000B2B RID: 2859
	public GDelegate64 _recoveredType09649319;

	// Token: 0x04000B2C RID: 2860
	public GDelegate66 _recoveredType20139320;

	// Token: 0x04000B2D RID: 2861
	private TimeSpan timeSpan2 = TimeSpan.FromSeconds(3.0);
}
