using System;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x0200030F RID: 783
[ComVisible(false)]
public sealed class GClass433 : GInterface45
{
	// Token: 0x0600177E RID: 6014 RVA: 0x00014DF7 File Offset: 0x00012FF7
	public short GetInt169818_12597()
	{
		return 10;
	}

	// Token: 0x0600177F RID: 6015 RVA: 0x0007B88C File Offset: 0x00079A8C
	public void Method12599(byte[] byte_0, int int_0, int int_1)
	{
		MemoryStream memoryStream = new MemoryStream(byte_0, int_0, int_1, false);
		try
		{
			GStream1 gstream = new GStream1(memoryStream);
			try
			{
				gstream._0006_200A_2001_200A_2007_2002_2005_200A_2003_2009_2009_2005_2002_200A_2007_2004_2007_2000_2001_2000_2000_2000_2005_2006_2001_2001_2006_2001_2006();
				while (gstream.Position < gstream.Length)
				{
					int num = gstream._0003_2009_2009_2001_2003_2004_200A_2001_2002_2008_2000_2002_2007_200A_2009_2000_2003_2005_2001();
					int num2 = gstream._0003_2009_2009_2001_2003_2004_200A_2001_2002_2008_2000_2002_2007_200A_2009_2000_2003_2005_2001();
					if (num == 1)
					{
						if (num2 >= 24)
						{
							long fileTime = gstream._0005_2004_200A_2004_2005_2002_2006_2001_2004_2000_2005_2000_2006_2000_2000_2007_2000_2004_200B_200B_2004_2005_2006_200A_2009_2003();
							this.dateTime3 = DateTime.FromFileTime(fileTime);
							long fileTime2 = gstream._0005_2004_200A_2004_2005_2002_2006_2001_2004_2000_2005_2000_2006_2000_2000_2007_2000_2004_200B_200B_2004_2005_2006_200A_2009_2003();
							this.dateTime2 = DateTime.FromFileTime(fileTime2);
							long fileTime3 = gstream._0005_2004_200A_2004_2005_2002_2006_2001_2004_2000_2005_2000_2006_2000_2000_2007_2000_2004_200B_200B_2004_2005_2006_200A_2009_2003();
							this.dateTime4 = DateTime.FromFileTime(fileTime3);
							break;
						}
						break;
					}
					else
					{
						gstream.Seek((long)num2, SeekOrigin.Current);
					}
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

	// Token: 0x06001780 RID: 6016 RVA: 0x0007B950 File Offset: 0x00079B50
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
				gstream._0003_2004_2003_2008_2007_2007_200B_2007_2003_2009_2000_2004_2007_2004_2009_2005_2001_200A_200A_2006_2003(0);
				gstream._0003_2005_2003_2009_2009_2004_2003_2005_2006_2002_2006_2002_2006_2007_2000_200B_2005_2004_2003_2000_2003_2001_2004_2009(1);
				gstream._0003_2005_2003_2009_2009_2004_2003_2005_2006_2002_2006_2002_2006_2007_2000_200B_2005_2004_2003_2000_2003_2001_2004_2009(24);
				gstream._0003_2009_2003_2009_200B_2004_2009_2006_2000_200B_2009_2007_200B(this.dateTime3.ToFileTime());
				gstream._0003_2009_2003_2009_200B_2004_2009_2006_2000_200B_2009_2007_200B(this.dateTime2.ToFileTime());
				gstream._0003_2009_2003_2009_200B_2004_2009_2006_2000_200B_2009_2007_200B(this.dateTime4.ToFileTime());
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

	// Token: 0x06001781 RID: 6017 RVA: 0x0007B9F0 File Offset: 0x00079BF0
	public static bool Method10374(DateTime dateTime_0)
	{
		bool result = true;
		try
		{
			dateTime_0.ToFileTimeUtc();
		}
		catch
		{
			result = false;
		}
		return result;
	}

	// Token: 0x06001782 RID: 6018 RVA: 0x00014DFB File Offset: 0x00012FFB
	public DateTime GetDateTime8106_10375()
	{
		return this.dateTime3;
	}

	// Token: 0x06001783 RID: 6019 RVA: 0x00014E03 File Offset: 0x00013003
	public void Method10376(DateTime dateTime_0)
	{
		if (!GClass433.Method10374(dateTime_0))
		{
			throw new ArgumentOutOfRangeException("#=zUkSU2UA=");
		}
		this.dateTime3 = dateTime_0;
	}

	// Token: 0x06001784 RID: 6020 RVA: 0x00014E1F File Offset: 0x0001301F
	public DateTime GetDateTime8107_10377()
	{
		return this.dateTime4;
	}

	// Token: 0x06001785 RID: 6021 RVA: 0x00014E27 File Offset: 0x00013027
	public void Method10378(DateTime dateTime_0)
	{
		if (!GClass433.Method10374(dateTime_0))
		{
			throw new ArgumentOutOfRangeException("#=zUkSU2UA=");
		}
		this.dateTime4 = dateTime_0;
	}

	// Token: 0x06001786 RID: 6022 RVA: 0x00014E43 File Offset: 0x00013043
	public DateTime GetDateTime8105_10379()
	{
		return this.dateTime2;
	}

	// Token: 0x06001787 RID: 6023 RVA: 0x00014E4B File Offset: 0x0001304B
	public void Method10380(DateTime dateTime_0)
	{
		if (!GClass433.Method10374(dateTime_0))
		{
			throw new ArgumentOutOfRangeException("#=zUkSU2UA=");
		}
		this.dateTime2 = dateTime_0;
	}

	// Token: 0x04000AF4 RID: 2804
	private DateTime dateTime2 = DateTime.FromFileTime(0L);

	// Token: 0x04000AF5 RID: 2805
	private DateTime dateTime3 = DateTime.FromFileTime(0L);

	// Token: 0x04000AF6 RID: 2806
	private DateTime dateTime4 = DateTime.FromFileTime(0L);
}
