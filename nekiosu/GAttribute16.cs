using System;

// Token: 0x02000359 RID: 857
[AttributeUsage(AttributeTargets.All, AllowMultiple = false)]
public sealed class GAttribute16 : Attribute
{
	// Token: 0x06001A81 RID: 6785 RVA: 0x00016FBE File Offset: 0x000151BE
	public GAttribute16(bool bool_0)
	{
		this.returnValue = bool_0;
	}

	// Token: 0x06001A82 RID: 6786 RVA: 0x00016FCD File Offset: 0x000151CD
	public bool GetReturnValue()
	{
		return this.returnValue;
	}

	// Token: 0x04000CA0 RID: 3232
	private readonly bool returnValue;
}
