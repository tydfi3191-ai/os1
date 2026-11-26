using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;

// Token: 0x02000030 RID: 48
public sealed class GClass28 : GInterface3
{
	// Token: 0x06000134 RID: 308 RVA: 0x0003F4D4 File Offset: 0x0003D6D4
	public GClass28(bool bool_0, GClass25 gclass25_0)
	{
		this._recoveredType01190604 = new GClass26();
		this._recoveredType01190604.Method0700(bool_0, gclass25_0);
		this.number4 = this._recoveredType01190604.GetNumber0215_701();
		this.number5 = this._recoveredType01190604.GetNumber0216_703();
	}

	// Token: 0x06000135 RID: 309 RVA: 0x0003F524 File Offset: 0x0003D724
	public int TransformBlock(byte[] byte_0, int int_0, int int_1, byte[] byte_1, int int_2, RandomNumberGenerator randomNumberGenerator_0)
	{
		GClass27 gclass27_ = this._recoveredType01190604.Method0707(byte_0, int_0, int_1);
		GClass27 gclass27_2 = this._recoveredType01190604.Method0709(gclass27_);
		return this._recoveredType01190604.Method0708(gclass27_2, byte_1, int_2);
	}

	// Token: 0x06000136 RID: 310 RVA: 0x0000714D File Offset: 0x0000534D
	[CompilerGenerated]
	public int GetInputBlockSize()
	{
		return this.number4;
	}

	// Token: 0x06000137 RID: 311 RVA: 0x00007155 File Offset: 0x00005355
	[CompilerGenerated]
	public int GetOutputBlockSize()
	{
		return this.number5;
	}

	// Token: 0x04000079 RID: 121
	private GClass26 _recoveredType01190604;

	// Token: 0x0400007A RID: 122
	private readonly int number4;

	// Token: 0x0400007B RID: 123
	private readonly int number5;
}
