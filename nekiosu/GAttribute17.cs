using System;

// Token: 0x0200035A RID: 858
[GAttribute11]
[AttributeUsage(AttributeTargets.All, AllowMultiple = false, Inherited = false)]
public sealed class GAttribute17 : Attribute
{
	// Token: 0x06001A83 RID: 6787 RVA: 0x00016FD5 File Offset: 0x000151D5
	public GAttribute17(byte byte_0)
	{
		this.nullableFlags = new byte[]
		{
			byte_0
		};
	}

	// Token: 0x06001A84 RID: 6788 RVA: 0x00016FED File Offset: 0x000151ED
	public GAttribute17(byte[] byte_0)
	{
		this.nullableFlags = byte_0;
	}

	// Token: 0x04000CA1 RID: 3233
	public readonly byte[] nullableFlags;
}
