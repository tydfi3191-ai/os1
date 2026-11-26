using System;
using System.Runtime.InteropServices;

// Token: 0x020002EA RID: 746
[ComVisible(false)]
public sealed class GClass417
{
	// Token: 0x06001658 RID: 5720 RVA: 0x00014242 File Offset: 0x00012442
	public GClass417(GClass444 gclass444_0)
	{
		this.sharpZipFile2 = gclass444_0;
	}

	// Token: 0x06001659 RID: 5721 RVA: 0x00014251 File Offset: 0x00012451
	public GEnum81 GetRecoveredType18782520_3144()
	{
		return this._recoveredType18782520;
	}

	// Token: 0x0600165A RID: 5722 RVA: 0x00014259 File Offset: 0x00012459
	public GClass444 GetRecoveredType24202515_3145()
	{
		return this.sharpZipFile2;
	}

	// Token: 0x0600165B RID: 5723 RVA: 0x00014261 File Offset: 0x00012461
	public GClass443 GetRecoveredType23392516_3146()
	{
		return this._recoveredType23392516;
	}

	// Token: 0x0600165C RID: 5724 RVA: 0x00014269 File Offset: 0x00012469
	public int GetNumber2518_3147()
	{
		return this.number2;
	}

	// Token: 0x0600165D RID: 5725 RVA: 0x00014271 File Offset: 0x00012471
	public long GetNumber2519_3148()
	{
		return this.number3;
	}

	// Token: 0x0600165E RID: 5726 RVA: 0x00014279 File Offset: 0x00012479
	public bool GetFlag2517_3149()
	{
		return this.flag;
	}

	// Token: 0x0600165F RID: 5727 RVA: 0x00014281 File Offset: 0x00012481
	internal void Method3150()
	{
		this.number2++;
		this.flag = false;
	}

	// Token: 0x06001660 RID: 5728 RVA: 0x00014298 File Offset: 0x00012498
	internal void SetRecoveredType18782520_3151(GEnum81 genum81_0)
	{
		this._recoveredType18782520 = genum81_0;
	}

	// Token: 0x06001661 RID: 5729 RVA: 0x000142A1 File Offset: 0x000124A1
	internal void Method3152(GClass443 gclass443_0)
	{
		this._recoveredType23392516 = gclass443_0;
		this.flag = true;
		this.number3 = 0L;
	}

	// Token: 0x06001662 RID: 5730 RVA: 0x000142C0 File Offset: 0x000124C0
	internal void SetNumber2519_3153(long long_0)
	{
		this.number3 = long_0;
	}

	// Token: 0x04000A7C RID: 2684
	private GClass444 sharpZipFile2;

	// Token: 0x04000A7D RID: 2685
	private GClass443 _recoveredType23392516;

	// Token: 0x04000A7E RID: 2686
	private bool flag;

	// Token: 0x04000A7F RID: 2687
	private int number2;

	// Token: 0x04000A80 RID: 2688
	private long number3;

	// Token: 0x04000A81 RID: 2689
	private GEnum81 _recoveredType18782520;
}
