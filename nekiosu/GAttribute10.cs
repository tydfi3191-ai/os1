using System;

// Token: 0x02000353 RID: 851
[AttributeUsage(AttributeTargets.All, Inherited = false)]
public sealed class GAttribute10 : Attribute
{
	// Token: 0x06001A7A RID: 6778 RVA: 0x00016FA7 File Offset: 0x000151A7
	public GAttribute10(bool bool_0)
	{
		this.parameterValue = bool_0;
	}

	// Token: 0x06001A7B RID: 6779 RVA: 0x00016FB6 File Offset: 0x000151B6
	public bool GetParameterValue()
	{
		return this.parameterValue;
	}

	// Token: 0x04000C9F RID: 3231
	private readonly bool parameterValue;
}
