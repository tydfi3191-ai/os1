using System;
using System.Runtime.InteropServices;

// Token: 0x02000983 RID: 2435
[ComVisible(false)]
public sealed class GClass1282 : GInterface53
{
	// Token: 0x0600445C RID: 17500 RVA: 0x001BDFD0 File Offset: 0x001BC1D0
	public GClass1282(int int_3, string string_1, GEnum179 genum179_1, int int_4, int int_5, GEnum182 genum182_1, float float_2, float float_3, int int_6, bool bool_1, GEnum149 genum149_1)
	{
		this.int_1 = int_3;
		this.string_0 = string_1;
		this.int_0 = int_4;
		this.byte_0 = (byte)int_5;
		this.genum182_0 = genum182_1;
		this.genum179_0 = genum179_1;
		this.float_0 = float_2;
		this.float_1 = float_3;
		this.int_2 = int_6;
		this.bool_0 = bool_1;
		this.genum149_0 = genum149_1;
	}

	// Token: 0x0600445D RID: 17501 RVA: 0x001BE03C File Offset: 0x001BC23C
	public GClass1282(GClass1288 gclass1288_0)
	{
		this.int_1 = gclass1288_0.ReadInt32();
		if (this.int_1 < 0)
		{
			this.int_1 = -this.int_1;
		}
		else
		{
			this.bool_0 = (this.int_1 != 0);
		}
		this.string_0 = gclass1288_0.ReadString();
		this.int_0 = (int)(gclass1288_0.ReadByte() - 24);
		this.byte_0 = gclass1288_0.ReadByte();
		byte b = gclass1288_0.ReadByte();
		this.genum182_0 = ((GEnum182)b & (GEnum182)(-225));
		this.genum149_0 = (GEnum149)Math.Max(0, Math.Min(3, (b & 224) >> 5));
		this.float_0 = gclass1288_0.ReadSingle();
		this.float_1 = gclass1288_0.ReadSingle();
		this.int_2 = gclass1288_0.ReadInt32();
	}

	// Token: 0x0600445E RID: 17502 RVA: 0x0001502D File Offset: 0x0001322D
	public void ReadFrom(GClass1288 gclass1288_0)
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600445F RID: 17503 RVA: 0x001BE0FC File Offset: 0x001BC2FC
	public void WriteTo(GClass1289 gclass1289_0)
	{
		gclass1289_0.Write(this.bool_0 ? this.int_1 : (-this.int_1));
		gclass1289_0.Write(this.string_0);
		gclass1289_0.Write((byte)(this.int_0 + 24));
		gclass1289_0.Write(this.byte_0);
		gclass1289_0.Write((byte)((int)((byte)this.genum182_0 & 31) | (int)((byte)this.genum149_0 & 7) << 5));
		gclass1289_0.Write(this.float_0);
		gclass1289_0.Write(this.float_1);
		gclass1289_0.Write(this.int_2);
	}

	// Token: 0x04003258 RID: 12888
	public byte byte_0;

	// Token: 0x04003259 RID: 12889
	public readonly GEnum182 genum182_0;

	// Token: 0x0400325A RID: 12890
	public GEnum179 genum179_0;

	// Token: 0x0400325B RID: 12891
	public int int_0;

	// Token: 0x0400325C RID: 12892
	public int int_1;

	// Token: 0x0400325D RID: 12893
	public string string_0;

	// Token: 0x0400325E RID: 12894
	public float float_0;

	// Token: 0x0400325F RID: 12895
	public float float_1;

	// Token: 0x04003260 RID: 12896
	public int int_2;

	// Token: 0x04003261 RID: 12897
	public bool bool_0;

	// Token: 0x04003262 RID: 12898
	public GEnum149 genum149_0;
}
