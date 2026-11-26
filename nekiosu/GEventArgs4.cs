using System;
using System.Runtime.InteropServices;

// Token: 0x020002F1 RID: 753
[ComVisible(false)]
public sealed class GEventArgs4 : EventArgs
{
	// Token: 0x0600168C RID: 5772 RVA: 0x00014498 File Offset: 0x00012698
	public GEventArgs4(string string_0)
	{
		this.text2 = string_0;
	}

	// Token: 0x0600168D RID: 5773 RVA: 0x000144A7 File Offset: 0x000126A7
	public GEventArgs4(string string_0, byte[] byte_0)
	{
		this.text2 = string_0;
		this.byteArray2 = byte_0;
	}

	// Token: 0x0600168E RID: 5774 RVA: 0x000144BD File Offset: 0x000126BD
	public string GetText3607_4590()
	{
		return this.text2;
	}

	// Token: 0x0600168F RID: 5775 RVA: 0x000144C5 File Offset: 0x000126C5
	public byte[] GetByteArray3608_4591()
	{
		return this.byteArray2;
	}

	// Token: 0x06001690 RID: 5776 RVA: 0x000144CD File Offset: 0x000126CD
	public void SetByteArray3608_4592(byte[] byte_0)
	{
		this.byteArray2 = byte_0;
	}

	// Token: 0x04000A99 RID: 2713
	private string text2;

	// Token: 0x04000A9A RID: 2714
	private byte[] byteArray2;
}
