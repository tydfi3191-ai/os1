using System;
using System.Runtime.InteropServices;

// Token: 0x0200031E RID: 798
[ComVisible(false)]
public sealed class GEventArgs7 : EventArgs
{
	// Token: 0x06001805 RID: 6149 RVA: 0x000152DB File Offset: 0x000134DB
	public GEventArgs7(string string_0, long long_0, long long_1)
	{
		this.text2 = string_0;
		this.number3 = long_0;
		this.number4 = long_1;
	}

	// Token: 0x06001806 RID: 6150 RVA: 0x000152FF File Offset: 0x000134FF
	public string GetText9642_12329()
	{
		return this.text2;
	}

	// Token: 0x06001807 RID: 6151 RVA: 0x00015307 File Offset: 0x00013507
	public bool GetFlag9645_12330()
	{
		return this.flag2;
	}

	// Token: 0x06001808 RID: 6152 RVA: 0x0001530F File Offset: 0x0001350F
	public void SetFlag9645_12331(bool bool_0)
	{
		this.flag2 = bool_0;
	}

	// Token: 0x06001809 RID: 6153 RVA: 0x00015318 File Offset: 0x00013518
	public float Method12332()
	{
		if (this.number4 <= 0L)
		{
			return 0f;
		}
		return (float)this.number3 / (float)this.number4 * 100f;
	}

	// Token: 0x0600180A RID: 6154 RVA: 0x00015346 File Offset: 0x00013546
	public long GetNumber9643_12333()
	{
		return this.number3;
	}

	// Token: 0x0600180B RID: 6155 RVA: 0x0001534E File Offset: 0x0001354E
	public long GetNumber9644_12334()
	{
		return this.number4;
	}

	// Token: 0x04000B36 RID: 2870
	private string text2;

	// Token: 0x04000B37 RID: 2871
	private long number3;

	// Token: 0x04000B38 RID: 2872
	private long number4;

	// Token: 0x04000B39 RID: 2873
	private bool flag2 = true;
}
