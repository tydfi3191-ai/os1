using System;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x0200030B RID: 779
[ComVisible(false)]
public sealed class GClass429 : GInterface45
{
	// Token: 0x06001759 RID: 5977 RVA: 0x00014BE7 File Offset: 0x00012DE7
	public short GetInt169818_12597()
	{
		return 21589;
	}

	// Token: 0x0600175A RID: 5978 RVA: 0x0007B098 File Offset: 0x00079298
	public void Method12599(byte[] byte_0, int int_0, int int_1)
	{
		MemoryStream memoryStream = new MemoryStream(byte_0, int_0, int_1, false);
		try
		{
			GStream1 gstream = new GStream1(memoryStream);
			try
			{
				this._recoveredType18458060 = (GClass429.GEnum80)gstream.ReadByte();
				if ((this._recoveredType18458060 & (GClass429.GEnum80)1) != (GClass429.GEnum80)0 && int_1 >= 5)
				{
					int seconds = gstream._0006_200A_2001_200A_2007_2002_2005_200A_2003_2009_2009_2005_2002_200A_2007_2004_2007_2000_2001_2000_2000_2000_2005_2006_2001_2001_2006_2001_2006();
					this.dateTime2 = (new DateTime(1970, 1, 1, 0, 0, 0).ToUniversalTime() + new TimeSpan(0, 0, 0, seconds, 0)).ToLocalTime();
				}
				if ((this._recoveredType18458060 & (GClass429.GEnum80)2) != (GClass429.GEnum80)0)
				{
					int seconds2 = gstream._0006_200A_2001_200A_2007_2002_2005_200A_2003_2009_2009_2005_2002_200A_2007_2004_2007_2000_2001_2000_2000_2000_2005_2006_2001_2001_2006_2001_2006();
					this.dateTime3 = (new DateTime(1970, 1, 1, 0, 0, 0).ToUniversalTime() + new TimeSpan(0, 0, 0, seconds2, 0)).ToLocalTime();
				}
				if ((this._recoveredType18458060 & (GClass429.GEnum80)4) != (GClass429.GEnum80)0)
				{
					int seconds3 = gstream._0006_200A_2001_200A_2007_2002_2005_200A_2003_2009_2009_2005_2002_200A_2007_2004_2007_2000_2001_2000_2000_2000_2005_2006_2001_2001_2006_2001_2006();
					this.dateTime4 = (new DateTime(1970, 1, 1, 0, 0, 0).ToUniversalTime() + new TimeSpan(0, 0, 0, seconds3, 0)).ToLocalTime();
				}
			}
			finally
			{
				((IDisposable)gstream).Dispose();
			}
		}
		finally
		{
			((IDisposable)memoryStream).Dispose();
		}
	}

	// Token: 0x0600175B RID: 5979 RVA: 0x0007B1C8 File Offset: 0x000793C8
	public byte[] GetByteArray9819_12600()
	{
		MemoryStream memoryStream = new MemoryStream();
		byte[] result;
		try
		{
			GStream1 gstream = new GStream1(memoryStream);
			try
			{
				gstream._0005_2004_2002_2004_2008_2008_2006_2004_2004_2000_2000_2002_2006_2000_2000_2003_2008_200A_2004_200B_2001_2005_2001_2001(false);
				gstream.WriteByte((byte)this._recoveredType18458060);
				if ((this._recoveredType18458060 & (GClass429.GEnum80)1) != (GClass429.GEnum80)0)
				{
					int int_ = (int)(this.dateTime2.ToUniversalTime() - new DateTime(1970, 1, 1, 0, 0, 0).ToUniversalTime()).TotalSeconds;
					gstream._0003_2004_2003_2008_2007_2007_200B_2007_2003_2009_2000_2004_2007_2004_2009_2005_2001_200A_200A_2006_2003(int_);
				}
				if ((this._recoveredType18458060 & (GClass429.GEnum80)2) != (GClass429.GEnum80)0)
				{
					int int_2 = (int)(this.dateTime3.ToUniversalTime() - new DateTime(1970, 1, 1, 0, 0, 0).ToUniversalTime()).TotalSeconds;
					gstream._0003_2004_2003_2008_2007_2007_200B_2007_2003_2009_2000_2004_2007_2004_2009_2005_2001_200A_200A_2006_2003(int_2);
				}
				if ((this._recoveredType18458060 & (GClass429.GEnum80)4) != (GClass429.GEnum80)0)
				{
					int int_3 = (int)(this.dateTime4.ToUniversalTime() - new DateTime(1970, 1, 1, 0, 0, 0).ToUniversalTime()).TotalSeconds;
					gstream._0003_2004_2003_2008_2007_2007_200B_2007_2003_2009_2000_2004_2007_2004_2009_2005_2001_200A_200A_2006_2003(int_3);
				}
				result = memoryStream.ToArray();
			}
			finally
			{
				((IDisposable)gstream).Dispose();
			}
		}
		finally
		{
			((IDisposable)memoryStream).Dispose();
		}
		return result;
	}

	// Token: 0x0600175C RID: 5980 RVA: 0x00014BEE File Offset: 0x00012DEE
	public static bool Method10299(DateTime dateTime_0)
	{
		return dateTime_0 >= new DateTime(1901, 12, 13, 20, 45, 52) || dateTime_0 <= new DateTime(2038, 1, 19, 3, 14, 7);
	}

	// Token: 0x0600175D RID: 5981 RVA: 0x00014C25 File Offset: 0x00012E25
	public DateTime GetDateTime8061_10300()
	{
		return this.dateTime2;
	}

	// Token: 0x0600175E RID: 5982 RVA: 0x00014C2D File Offset: 0x00012E2D
	public void Method10301(DateTime dateTime_0)
	{
		if (!GClass429.Method10299(dateTime_0))
		{
			throw new ArgumentOutOfRangeException("#=zUkSU2UA=");
		}
		this._recoveredType18458060 |= (GClass429.GEnum80)1;
		this.dateTime2 = dateTime_0;
	}

	// Token: 0x0600175F RID: 5983 RVA: 0x00014C57 File Offset: 0x00012E57
	public DateTime GetDateTime8062_10302()
	{
		return this.dateTime3;
	}

	// Token: 0x06001760 RID: 5984 RVA: 0x00014C5F File Offset: 0x00012E5F
	public void Method10303(DateTime dateTime_0)
	{
		if (!GClass429.Method10299(dateTime_0))
		{
			throw new ArgumentOutOfRangeException("#=zUkSU2UA=");
		}
		this._recoveredType18458060 |= (GClass429.GEnum80)2;
		this.dateTime3 = dateTime_0;
	}

	// Token: 0x06001761 RID: 5985 RVA: 0x00014C89 File Offset: 0x00012E89
	public DateTime GetDateTime8063_10304()
	{
		return this.dateTime4;
	}

	// Token: 0x06001762 RID: 5986 RVA: 0x00014C91 File Offset: 0x00012E91
	public void Method10305(DateTime dateTime_0)
	{
		if (!GClass429.Method10299(dateTime_0))
		{
			throw new ArgumentOutOfRangeException("#=zUkSU2UA=");
		}
		this._recoveredType18458060 |= (GClass429.GEnum80)4;
		this.dateTime4 = dateTime_0;
	}

	// Token: 0x06001763 RID: 5987 RVA: 0x00014CBB File Offset: 0x00012EBB
	private GClass429.GEnum80 GetRecoveredType18458060_10306()
	{
		return this._recoveredType18458060;
	}

	// Token: 0x06001764 RID: 5988 RVA: 0x00014CC3 File Offset: 0x00012EC3
	private void SetRecoveredType18458060_10307(GClass429.GEnum80 genum80_0)
	{
		this._recoveredType18458060 = genum80_0;
	}

	// Token: 0x04000AE7 RID: 2791
	private GClass429.GEnum80 _recoveredType18458060;

	// Token: 0x04000AE8 RID: 2792
	private DateTime dateTime2 = new DateTime(1970, 1, 1);

	// Token: 0x04000AE9 RID: 2793
	private DateTime dateTime3 = new DateTime(1970, 1, 1);

	// Token: 0x04000AEA RID: 2794
	private DateTime dateTime4 = new DateTime(1970, 1, 1);

	// Token: 0x0200030C RID: 780
	public enum GEnum80 : byte
	{

	}
}
