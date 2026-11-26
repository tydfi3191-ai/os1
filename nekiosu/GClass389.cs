using System;

// Token: 0x020002AE RID: 686
public sealed class GClass389 : IEquatable<GClass389>
{
	// Token: 0x060014C5 RID: 5317 RVA: 0x000133B0 File Offset: 0x000115B0
	public int GetNumber0629_1093()
	{
		return this.number2;
	}

	// Token: 0x060014C6 RID: 5318 RVA: 0x000133B8 File Offset: 0x000115B8
	public void SetNumber0629_1094(int int_0)
	{
		this.number2 = int_0;
	}

	// Token: 0x060014C7 RID: 5319 RVA: 0x000133C1 File Offset: 0x000115C1
	public int GetNumber0630_1095()
	{
		return this.number3;
	}

	// Token: 0x060014C8 RID: 5320 RVA: 0x000133C9 File Offset: 0x000115C9
	public void SetNumber0630_1096(int int_0)
	{
		this.number3 = int_0;
	}

	// Token: 0x060014C9 RID: 5321 RVA: 0x000133D2 File Offset: 0x000115D2
	public int GetNumber0631_1097()
	{
		return this.number4;
	}

	// Token: 0x060014CA RID: 5322 RVA: 0x000133DA File Offset: 0x000115DA
	public void SetNumber0631_1098(int int_0)
	{
		this.number4 = int_0;
	}

	// Token: 0x060014CB RID: 5323 RVA: 0x000133E3 File Offset: 0x000115E3
	public int GetNumber0632_1099()
	{
		return this.number5;
	}

	// Token: 0x060014CC RID: 5324 RVA: 0x000133EB File Offset: 0x000115EB
	public void SetNumber0632_1100(int int_0)
	{
		this.number5 = int_0;
	}

	// Token: 0x060014CD RID: 5325 RVA: 0x000133F4 File Offset: 0x000115F4
	public int GetNumber0633_1101()
	{
		return this.number6;
	}

	// Token: 0x060014CE RID: 5326 RVA: 0x000133FC File Offset: 0x000115FC
	public void SetNumber0633_1102(int int_0)
	{
		this.number6 = int_0;
	}

	// Token: 0x060014CF RID: 5327 RVA: 0x00013405 File Offset: 0x00011605
	public static GClass389 GetRecoveredType02000634_1103()
	{
		return GClass389._recoveredType02000634;
	}

	// Token: 0x060014D0 RID: 5328 RVA: 0x0001340C File Offset: 0x0001160C
	public override bool Equals(object obj)
	{
		return GClass389.Method1104(this, obj as GClass389);
	}

	// Token: 0x060014D1 RID: 5329 RVA: 0x0001341A File Offset: 0x0001161A
	public bool Equals(GClass389 other)
	{
		return GClass389.Method1104(this, other);
	}

	// Token: 0x060014D2 RID: 5330 RVA: 0x00074A50 File Offset: 0x00072C50
	public static bool Method1104(GClass389 gclass389_0, GClass389 gclass389_1)
	{
		return gclass389_0 == gclass389_1 || (gclass389_0 != null && gclass389_1 != null && (gclass389_0.GetNumber0629_1093() == gclass389_1.GetNumber0629_1093() && gclass389_0.GetNumber0630_1095() == gclass389_1.GetNumber0630_1095() && gclass389_0.GetNumber0631_1097() == gclass389_1.GetNumber0631_1097() && gclass389_0.GetNumber0632_1099() == gclass389_1.GetNumber0632_1099()) && gclass389_0.GetNumber0633_1101() == gclass389_1.GetNumber0633_1101());
	}

	// Token: 0x060014D3 RID: 5331 RVA: 0x00074AB4 File Offset: 0x00072CB4
	public override int GetHashCode()
	{
		return ((((-8832819 + this.GetNumber0629_1093().GetHashCode()) * -1521134295 + this.GetNumber0630_1095().GetHashCode()) * -1521134295 + this.GetNumber0631_1097().GetHashCode()) * -1521134295 + this.GetNumber0632_1099().GetHashCode()) * -1521134295 + this.GetNumber0633_1101().GetHashCode();
	}

	// Token: 0x040009C6 RID: 2502
	private int number2 = 255;

	// Token: 0x040009C7 RID: 2503
	private int number3 = 12;

	// Token: 0x040009C8 RID: 2504
	private int number4 = 96;

	// Token: 0x040009C9 RID: 2505
	private int number5 = 10;

	// Token: 0x040009CA RID: 2506
	private int number6 = 4;

	// Token: 0x040009CB RID: 2507
	private static readonly GClass389 _recoveredType02000634 = new GClass389();
}
