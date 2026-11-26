using System;

// Token: 0x02000021 RID: 33
public struct GStruct0
{
	// Token: 0x060000B4 RID: 180 RVA: 0x00006D86 File Offset: 0x00004F86
	public GStruct0(int int_0, byte byte_0)
	{
		this.number2 = 0;
		this.byteValue2 = 0;
		this.SetNumber0091_245(int_0);
		this.byteValue2 = byte_0;
	}

	// Token: 0x060000B5 RID: 181 RVA: 0x00006DA4 File Offset: 0x00004FA4
	public int GetNumber0091_244()
	{
		return this.number2;
	}

	// Token: 0x060000B6 RID: 182 RVA: 0x00006DAC File Offset: 0x00004FAC
	public void SetNumber0091_245(int int_0)
	{
		this.number2 = int_0;
	}

	// Token: 0x060000B7 RID: 183 RVA: 0x00006DB5 File Offset: 0x00004FB5
	public byte GetByte0092_246()
	{
		return this.byteValue2;
	}

	// Token: 0x060000B8 RID: 184 RVA: 0x0003DDA4 File Offset: 0x0003BFA4
	public override bool Equals(object obj)
	{
		if (obj is GStruct0)
		{
			GStruct0 gstruct0_ = (GStruct0)obj;
			return this.Method0247(gstruct0_);
		}
		return false;
	}

	// Token: 0x060000B9 RID: 185 RVA: 0x00006DBD File Offset: 0x00004FBD
	public bool Method0247(GStruct0 gstruct0_0)
	{
		return gstruct0_0.GetNumber0091_244() == this.GetNumber0091_244();
	}

	// Token: 0x060000BA RID: 186 RVA: 0x00006DCE File Offset: 0x00004FCE
	public static bool operator ==(GStruct0 gstruct0_0, GStruct0 gstruct0_1)
	{
		return gstruct0_0.Method0247(gstruct0_1);
	}

	// Token: 0x060000BB RID: 187 RVA: 0x00006DD8 File Offset: 0x00004FD8
	public static bool operator !=(GStruct0 gstruct0_0, GStruct0 gstruct0_1)
	{
		return !(gstruct0_0 == gstruct0_1);
	}

	// Token: 0x060000BC RID: 188 RVA: 0x0003DDCC File Offset: 0x0003BFCC
	public override int GetHashCode()
	{
		return this.GetNumber0091_244().GetHashCode();
	}

	// Token: 0x060000BD RID: 189 RVA: 0x0003DDE8 File Offset: 0x0003BFE8
	public override string ToString()
	{
		return this.GetNumber0091_244().ToString();
	}

	// Token: 0x04000055 RID: 85
	private int number2;

	// Token: 0x04000056 RID: 86
	private readonly byte byteValue2;
}
