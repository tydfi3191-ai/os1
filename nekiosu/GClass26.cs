using System;

// Token: 0x0200002E RID: 46
public sealed class GClass26
{
	// Token: 0x06000101 RID: 257 RVA: 0x0003E394 File Offset: 0x0003C594
	public void Method0700(bool bool_0, GClass25 gclass25_0)
	{
		this._recoveredType00210213 = gclass25_0;
		this.number3 = this._recoveredType00210213.GetRecoveredType01460030_115().Method0812();
		this.SetNumber0215_702(GClass26.Method0705(this.number3, bool_0));
		this.SetNumber0216_704(GClass26.Method0706(this.number3, bool_0));
	}

	// Token: 0x06000102 RID: 258 RVA: 0x00007035 File Offset: 0x00005235
	public int GetNumber0215_701()
	{
		return this.number4;
	}

	// Token: 0x06000103 RID: 259 RVA: 0x0000703D File Offset: 0x0000523D
	private void SetNumber0215_702(int int_0)
	{
		this.number4 = int_0;
	}

	// Token: 0x06000104 RID: 260 RVA: 0x00007046 File Offset: 0x00005246
	public int GetNumber0216_703()
	{
		return this.number5;
	}

	// Token: 0x06000105 RID: 261 RVA: 0x0000704E File Offset: 0x0000524E
	private void SetNumber0216_704(int int_0)
	{
		this.number5 = int_0;
	}

	// Token: 0x06000106 RID: 262 RVA: 0x00007057 File Offset: 0x00005257
	private static int Method0705(int int_0, bool bool_0)
	{
		if (!bool_0)
		{
			return (int_0 + 7) / 8;
		}
		return (int_0 - 1) / 8;
	}

	// Token: 0x06000107 RID: 263 RVA: 0x00007067 File Offset: 0x00005267
	private static int Method0706(int int_0, bool bool_0)
	{
		if (!bool_0)
		{
			return (int_0 - 1) / 8;
		}
		return (int_0 + 7) / 8;
	}

	// Token: 0x06000108 RID: 264 RVA: 0x00007077 File Offset: 0x00005277
	public GClass27 Method0707(byte[] byte_0, int int_0, int int_1)
	{
		return new GClass27(1, byte_0, int_0, int_1);
	}

	// Token: 0x06000109 RID: 265 RVA: 0x0003E3E4 File Offset: 0x0003C5E4
	public int Method0708(GClass27 gclass27_0, byte[] byte_0, int int_0)
	{
		int num = this.GetNumber0216_703() - gclass27_0.Method0835();
		Array.Clear(byte_0, int_0, num);
		int_0 += num;
		gclass27_0.Method0836(byte_0, int_0);
		return this.GetNumber0216_703();
	}

	// Token: 0x0600010A RID: 266 RVA: 0x00007082 File Offset: 0x00005282
	public GClass27 Method0709(GClass27 gclass27_0)
	{
		return gclass27_0.Method0819(this._recoveredType00210213.GetRecoveredType01460031_116(), this._recoveredType00210213.GetRecoveredType01460030_115());
	}

	// Token: 0x0400006D RID: 109
	private GClass25 _recoveredType00210213;

	// Token: 0x0400006E RID: 110
	private int number3;

	// Token: 0x0400006F RID: 111
	private int number4;

	// Token: 0x04000070 RID: 112
	private int number5;
}
