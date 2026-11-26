using System;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x020002DD RID: 733
[ComVisible(false)]
public sealed class GClass410 : GInterface44
{
	// Token: 0x060015FB RID: 5627 RVA: 0x00013EB1 File Offset: 0x000120B1
	public GClass410()
	{
		this._recoveredType03711143 = new GClass430();
	}

	// Token: 0x060015FC RID: 5628 RVA: 0x00013ED6 File Offset: 0x000120D6
	public GClass410(GClass410.GEnum74 genum74_0)
	{
		this._recoveredType03071145 = genum74_0;
		this._recoveredType03711143 = new GClass430();
	}

	// Token: 0x060015FD RID: 5629 RVA: 0x00013F02 File Offset: 0x00012102
	public GClass410(DateTime dateTime_0)
	{
		this._recoveredType03071145 = (GClass410.GEnum74)6;
		this.Method1673(dateTime_0);
		this._recoveredType03711143 = new GClass430();
	}

	// Token: 0x060015FE RID: 5630 RVA: 0x00013F35 File Offset: 0x00012135
	public GInterface40 GetRecoveredType03711143_1668()
	{
		return this._recoveredType03711143;
	}

	// Token: 0x060015FF RID: 5631 RVA: 0x00013F3D File Offset: 0x0001213D
	public void Method1669(GInterface40 ginterface40_0)
	{
		if (ginterface40_0 == null)
		{
			this._recoveredType03711143 = new GClass430();
			return;
		}
		this._recoveredType03711143 = ginterface40_0;
	}

	// Token: 0x06001600 RID: 5632 RVA: 0x00013F55 File Offset: 0x00012155
	public GClass410.GEnum74 GetRecoveredType03071145_1670()
	{
		return this._recoveredType03071145;
	}

	// Token: 0x06001601 RID: 5633 RVA: 0x00013F5D File Offset: 0x0001215D
	public void SetRecoveredType03071145_1671(GClass410.GEnum74 genum74_0)
	{
		this._recoveredType03071145 = genum74_0;
	}

	// Token: 0x06001602 RID: 5634 RVA: 0x00013F66 File Offset: 0x00012166
	public DateTime GetDateTime1144_1672()
	{
		return this.dateTime2;
	}

	// Token: 0x06001603 RID: 5635 RVA: 0x00013F6E File Offset: 0x0001216E
	public void Method1673(DateTime dateTime_0)
	{
		if (dateTime_0.Year < 1970)
		{
			throw new ArgumentException("Value is too old to be valid", "#=zUkSU2UA=");
		}
		this.dateTime2 = dateTime_0;
	}

	// Token: 0x06001604 RID: 5636 RVA: 0x00013F95 File Offset: 0x00012195
	public int GetNumber1147_1674()
	{
		return this.number2;
	}

	// Token: 0x06001605 RID: 5637 RVA: 0x00013F9D File Offset: 0x0001219D
	public void SetNumber1147_1675(int int_0)
	{
		this.number2 = int_0;
	}

	// Token: 0x06001606 RID: 5638 RVA: 0x00013FA6 File Offset: 0x000121A6
	public int GetNumber1148_1676()
	{
		return this.number3;
	}

	// Token: 0x06001607 RID: 5639 RVA: 0x00013FAE File Offset: 0x000121AE
	public void SetNumber1148_1677(int int_0)
	{
		this.number3 = int_0;
	}

	// Token: 0x06001608 RID: 5640 RVA: 0x00013FB7 File Offset: 0x000121B7
	public bool GetFlag1146_1678()
	{
		return this.flag3;
	}

	// Token: 0x06001609 RID: 5641 RVA: 0x00013FBF File Offset: 0x000121BF
	public void SetFlag1146_1679(bool bool_0)
	{
		this.flag3 = bool_0;
	}

	// Token: 0x0600160A RID: 5642 RVA: 0x00013FC8 File Offset: 0x000121C8
	public GClass443 Method16802(string string_0)
	{
		return this.Method16802(string_0, null, true);
	}

	// Token: 0x0600160B RID: 5643 RVA: 0x00013FD3 File Offset: 0x000121D3
	public GClass443 Method16802(string string_0, bool bool_0)
	{
		return this.Method16802(string_0, null, bool_0);
	}

	// Token: 0x0600160C RID: 5644 RVA: 0x00077700 File Offset: 0x00075900
	public GClass443 Method16802(string string_0, string string_1, bool bool_0)
	{
		GClass443 gclass = new GClass443(this._recoveredType03711143.Method10309((string_1 == null || string_1.Length <= 0) ? string_0 : string_1));
		gclass.Method12776(this.flag3);
		int num = 0;
		bool flag = this.number3 != 0;
		FileInfo fileInfo = null;
		if (bool_0)
		{
			fileInfo = new FileInfo(string_0);
		}
		if (fileInfo != null && fileInfo.Exists)
		{
			switch (this._recoveredType03071145)
			{
			case (GClass410.GEnum74)0:
				gclass.Method12801(fileInfo.LastWriteTime);
				break;
			case (GClass410.GEnum74)1:
				gclass.Method12801(fileInfo.LastWriteTimeUtc);
				break;
			case (GClass410.GEnum74)2:
				gclass.Method12801(fileInfo.CreationTime);
				break;
			case (GClass410.GEnum74)3:
				gclass.Method12801(fileInfo.CreationTimeUtc);
				break;
			case (GClass410.GEnum74)4:
				gclass.Method12801(fileInfo.LastAccessTime);
				break;
			case (GClass410.GEnum74)5:
				gclass.Method12801(fileInfo.LastAccessTimeUtc);
				break;
			case (GClass410.GEnum74)6:
				gclass.Method12801(this.dateTime2);
				break;
			default:
				throw new GException13("Unhandled time setting in MakeFileEntry");
			}
			gclass.Method12804(fileInfo.Length);
			flag = true;
			num = (int)(fileInfo.Attributes & (FileAttributes)this.number2);
		}
		else if (this._recoveredType03071145 == (GClass410.GEnum74)6)
		{
			gclass.Method12801(this.dateTime2);
		}
		if (flag)
		{
			num |= this.number3;
			gclass.Method12786(num);
		}
		return gclass;
	}

	// Token: 0x0600160D RID: 5645 RVA: 0x00013FDE File Offset: 0x000121DE
	public GClass443 Method16832(string string_0)
	{
		return this.Method16832(string_0, true);
	}

	// Token: 0x0600160E RID: 5646 RVA: 0x00077840 File Offset: 0x00075A40
	public GClass443 Method16832(string string_0, bool bool_0)
	{
		GClass443 gclass = new GClass443(this._recoveredType03711143.Method10308(string_0));
		gclass.Method12776(this.flag3);
		gclass.Method12804(0L);
		int num = 0;
		DirectoryInfo directoryInfo = null;
		if (bool_0)
		{
			directoryInfo = new DirectoryInfo(string_0);
		}
		if (directoryInfo != null && directoryInfo.Exists)
		{
			switch (this._recoveredType03071145)
			{
			case (GClass410.GEnum74)0:
				gclass.Method12801(directoryInfo.LastWriteTime);
				break;
			case (GClass410.GEnum74)1:
				gclass.Method12801(directoryInfo.LastWriteTimeUtc);
				break;
			case (GClass410.GEnum74)2:
				gclass.Method12801(directoryInfo.CreationTime);
				break;
			case (GClass410.GEnum74)3:
				gclass.Method12801(directoryInfo.CreationTimeUtc);
				break;
			case (GClass410.GEnum74)4:
				gclass.Method12801(directoryInfo.LastAccessTime);
				break;
			case (GClass410.GEnum74)5:
				gclass.Method12801(directoryInfo.LastAccessTimeUtc);
				break;
			case (GClass410.GEnum74)6:
				gclass.Method12801(this.dateTime2);
				break;
			default:
				throw new GException13("Unhandled time setting in MakeDirectoryEntry");
			}
			num = (int)(directoryInfo.Attributes & (FileAttributes)this.number2);
		}
		else if (this._recoveredType03071145 == (GClass410.GEnum74)6)
		{
			gclass.Method12801(this.dateTime2);
		}
		num |= (this.number3 | 16);
		gclass.Method12786(num);
		return gclass;
	}

	// Token: 0x04000A65 RID: 2661
	private GInterface40 _recoveredType03711143;

	// Token: 0x04000A66 RID: 2662
	private DateTime dateTime2 = DateTime.Now;

	// Token: 0x04000A67 RID: 2663
	private GClass410.GEnum74 _recoveredType03071145;

	// Token: 0x04000A68 RID: 2664
	private bool flag3;

	// Token: 0x04000A69 RID: 2665
	private int number2 = -1;

	// Token: 0x04000A6A RID: 2666
	private int number3;

	// Token: 0x020002DE RID: 734
	public enum GEnum74
	{

	}
}
