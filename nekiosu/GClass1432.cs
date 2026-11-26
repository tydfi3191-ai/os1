using System;
using System.IO;
using osu_ui;

// Token: 0x02000AE6 RID: 2790
public sealed class GClass1432 : IDisposable
{
	// Token: 0x06004DC2 RID: 19906 RVA: 0x001F4ADC File Offset: 0x001F2CDC
	internal GClass1432(string string_0, GEnum199 genum199_0, GEnum263 genum263_1)
	{
		this.genum263_0 = genum263_1;
		string_0 = GClass605.smethod_16(string_0);
		byte[] array = null;
		if ((genum199_0 & (GEnum199)2) > (GEnum199)0)
		{
			array = GClass1432.smethod_0(Path.Combine(GClass651.gclass646_0.method_13(), (string_0.IndexOf('.') < 0) ? (string_0 + ".mp4") : string_0));
		}
		if (array == null && (genum199_0 & (GEnum199)1) > (GEnum199)0)
		{
			array = (byte[])ResourcesStore.ResourceManager.GetObject(string_0);
		}
		if (array == null && (genum199_0 & (GEnum199)4) > (GEnum199)0)
		{
			array = GClass1507.smethod_4().method_47(string_0);
		}
		this.gclass36_0 = new GClass36((genum263_1 == (GEnum263)0) ? 4 : ((int)(GClass1519.smethod_37() / 100.0 * 4.0)));
		if (this.gclass36_0.Method9955(array))
		{
			this.int_2 = this.gclass36_0.GetWidth();
			this.int_0 = this.gclass36_0.GetHeight();
			this.gclass1380_0 = new GClass1380[3];
			this.method_2();
			this.int_1 = (int)this.gclass36_0.GetDuration();
		}
	}

	// Token: 0x06004DC3 RID: 19907 RVA: 0x00036313 File Offset: 0x00034513
	internal GEnum274 method_0()
	{
		return this.genum274_0;
	}

	// Token: 0x06004DC4 RID: 19908 RVA: 0x0003631B File Offset: 0x0003451B
	private void method_1(GEnum274 genum274_1)
	{
		this.genum274_0 = genum274_1;
	}

	// Token: 0x06004DC5 RID: 19909 RVA: 0x001F4BF4 File Offset: 0x001F2DF4
	private void method_2()
	{
		byte[] array = new byte[this.int_2 * this.int_0 * 4];
		for (int i = 0; i < array.Length - 1; i++)
		{
			array[i] = ((i % 4 == 3) ? byte.MaxValue : 0);
		}
		for (int j = 0; j < 3; j++)
		{
			this.gclass1380_0[j] = new GClass1380(this.int_2, this.int_0);
			this.gclass1380_0[j].method_7(array, 0, 0);
		}
	}

	// Token: 0x06004DC6 RID: 19910 RVA: 0x00036324 File Offset: 0x00034524
	internal double method_3()
	{
		return this.gclass36_0.GetCurrentFrameTime();
	}

	// Token: 0x06004DC7 RID: 19911 RVA: 0x00036331 File Offset: 0x00034531
	internal GClass1380 method_4()
	{
		if (this.gclass1380_0 != null && this.gclass1380_0.Length != 0)
		{
			return this.gclass1380_0[this.int_3];
		}
		return null;
	}

	// Token: 0x06004DC8 RID: 19912 RVA: 0x00036353 File Offset: 0x00034553
	internal int method_5()
	{
		return this.int_2;
	}

	// Token: 0x06004DC9 RID: 19913 RVA: 0x0003635B File Offset: 0x0003455B
	internal int method_6()
	{
		return this.int_0;
	}

	// Token: 0x06004DCA RID: 19914 RVA: 0x001F4C70 File Offset: 0x001F2E70
	~GClass1432()
	{
		this.method_7(false);
	}

	// Token: 0x06004DCB RID: 19915 RVA: 0x00036363 File Offset: 0x00034563
	public void Dispose()
	{
		GC.SuppressFinalize(this);
		this.method_7(true);
	}

	// Token: 0x06004DCC RID: 19916 RVA: 0x001F4CA0 File Offset: 0x001F2EA0
	public void method_7(bool bool_0)
	{
		this.method_1((GEnum274)2);
		if (this.gclass36_0 != null)
		{
			this.gclass36_0.Dispose();
		}
		if (this.gclass1380_0 != null)
		{
			foreach (GClass1380 gclass in this.gclass1380_0)
			{
				if (gclass != null)
				{
					gclass.Dispose();
				}
			}
		}
	}

	// Token: 0x06004DCD RID: 19917 RVA: 0x001F4CF4 File Offset: 0x001F2EF4
	internal GEnum274 method_8()
	{
		byte[] frame = this.gclass36_0.GetFrame(((this.genum263_0 == (GEnum263)0) ? GClass1187.int_2 : GClass1519.int_5) - this.int_6);
		if (frame == null)
		{
			this.method_1((GEnum274)0);
			return this.method_0();
		}
		double currentFrameTime = this.gclass36_0.GetCurrentFrameTime();
		if (frame != this.byte_0 || currentFrameTime != this.double_0)
		{
			this.byte_0 = frame;
			this.double_0 = currentFrameTime;
			this.int_4++;
			this.int_3 = (this.int_3 + 1) % 3;
			this.gclass1380_0[this.int_3].method_7(frame, 0, 0);
		}
		this.method_1((GEnum274)1);
		return this.method_0();
	}

	// Token: 0x06004DCE RID: 19918 RVA: 0x00036372 File Offset: 0x00034572
	public void method_9(int int_7, bool bool_0)
	{
		if (Math.Abs(int_7 - this.int_5) >= 2000 || bool_0)
		{
			this.int_5 = int_7;
			this.gclass36_0.SeekTo(int_7);
			this.byte_0 = null;
		}
	}

	// Token: 0x06004DCF RID: 19919 RVA: 0x001F4DA8 File Offset: 0x001F2FA8
	internal static byte[] smethod_0(string string_0)
	{
		if (!File.Exists(string_0))
		{
			return null;
		}
		byte[] result;
		try
		{
			Stream stream = new FileStream(string_0, FileMode.Open, FileAccess.Read, FileShare.Read);
			try
			{
				result = GClass1432.smethod_1(stream, string_0);
			}
			finally
			{
				((IDisposable)stream).Dispose();
			}
		}
		catch
		{
			result = null;
		}
		return result;
	}

	// Token: 0x06004DD0 RID: 19920 RVA: 0x001F4E00 File Offset: 0x001F3000
	internal static byte[] smethod_1(Stream stream_0, string string_0)
	{
		if (stream_0 != null && stream_0.Length != 0L)
		{
			byte[] result;
			try
			{
				byte[] array = new byte[stream_0.Length];
				stream_0.Read(array, 0, array.Length);
				result = array;
			}
			catch
			{
				result = null;
			}
			return result;
		}
		return null;
	}

	// Token: 0x04003A00 RID: 14848
	private readonly int int_0;

	// Token: 0x04003A01 RID: 14849
	internal readonly int int_1;

	// Token: 0x04003A02 RID: 14850
	private readonly GClass36 gclass36_0;

	// Token: 0x04003A03 RID: 14851
	private readonly GClass1380[] gclass1380_0;

	// Token: 0x04003A04 RID: 14852
	private readonly int int_2;

	// Token: 0x04003A05 RID: 14853
	private int int_3;

	// Token: 0x04003A06 RID: 14854
	private int int_4;

	// Token: 0x04003A07 RID: 14855
	private byte[] byte_0;

	// Token: 0x04003A08 RID: 14856
	private double double_0 = double.NaN;

	// Token: 0x04003A09 RID: 14857
	private int int_5;

	// Token: 0x04003A0A RID: 14858
	private GEnum274 genum274_0;

	// Token: 0x04003A0B RID: 14859
	internal int int_6;

	// Token: 0x04003A0C RID: 14860
	private GEnum263 genum263_0;
}
