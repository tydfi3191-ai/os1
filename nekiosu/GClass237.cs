using System;
using System.Runtime.InteropServices;

// Token: 0x020001C9 RID: 457
[ComVisible(false)]
public sealed class GClass237
{
	// Token: 0x06000E8A RID: 3722 RVA: 0x0000F99E File Offset: 0x0000DB9E
	public GClass237()
	{
		this.stringComparison2 = StringComparison.Ordinal;
	}

	// Token: 0x06000E8B RID: 3723 RVA: 0x0000F9AD File Offset: 0x0000DBAD
	public GEnum43 GetRecoveredType168210100_12946()
	{
		return this._recoveredType168210100;
	}

	// Token: 0x06000E8C RID: 3724 RVA: 0x0000F9B5 File Offset: 0x0000DBB5
	public void Method12947(GEnum43 genum43_0)
	{
		if (genum43_0 < (GEnum43)0 || genum43_0 > (GEnum43)3)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		this._recoveredType168210100 = genum43_0;
	}

	// Token: 0x06000E8D RID: 3725 RVA: 0x0000F9D1 File Offset: 0x0000DBD1
	public GEnum32 GetRecoveredType025710101_12948()
	{
		return this._recoveredType025710101;
	}

	// Token: 0x06000E8E RID: 3726 RVA: 0x0000F9D9 File Offset: 0x0000DBD9
	public void Method12949(GEnum32 genum32_0)
	{
		if (genum32_0 < (GEnum32)0 || genum32_0 > (GEnum32)1)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		this._recoveredType025710101 = genum32_0;
	}

	// Token: 0x06000E8F RID: 3727 RVA: 0x0000F9F5 File Offset: 0x0000DBF5
	public StringComparison GetStringComparison10102_12950()
	{
		return this.stringComparison2;
	}

	// Token: 0x06000E90 RID: 3728 RVA: 0x0000F9FD File Offset: 0x0000DBFD
	public void Method12951(StringComparison stringComparison_0)
	{
		if (stringComparison_0 < StringComparison.CurrentCulture || stringComparison_0 > StringComparison.OrdinalIgnoreCase)
		{
			throw new ArgumentOutOfRangeException("#=zUkSU2UA=");
		}
		this.stringComparison2 = stringComparison_0;
	}

	// Token: 0x0400071A RID: 1818
	private GEnum43 _recoveredType168210100;

	// Token: 0x0400071B RID: 1819
	private GEnum32 _recoveredType025710101;

	// Token: 0x0400071C RID: 1820
	private StringComparison stringComparison2;
}
