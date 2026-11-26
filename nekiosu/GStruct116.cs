using System;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x020006C1 RID: 1729
[ComVisible(false)]
[Attribute2]
public struct GStruct116 : GInterface53
{
	// Token: 0x06003385 RID: 13189 RVA: 0x00026662 File Offset: 0x00024862
	public GStruct116(Stream stream_0)
	{
		this = new GStruct116(new GClass1288(stream_0));
	}

	// Token: 0x06003386 RID: 13190 RVA: 0x0015388C File Offset: 0x00151A8C
	public GStruct116(GClass1288 gclass1288_0)
	{
		this.int_1 = gclass1288_0.ReadInt32();
		this.byte_0 = gclass1288_0.ReadByte();
		this.ushort_1 = gclass1288_0.ReadUInt16();
		this.ushort_0 = gclass1288_0.ReadUInt16();
		this.ushort_2 = gclass1288_0.ReadUInt16();
		this.ushort_3 = gclass1288_0.ReadUInt16();
		this.ushort_4 = gclass1288_0.ReadUInt16();
		this.ushort_5 = gclass1288_0.ReadUInt16();
		this.int_2 = gclass1288_0.ReadInt32();
		this.ushort_7 = gclass1288_0.ReadUInt16();
		this.ushort_6 = gclass1288_0.ReadUInt16();
		this.bool_1 = gclass1288_0.ReadBoolean();
		this.int_0 = (int)gclass1288_0.ReadByte();
		this.int_3 = (int)gclass1288_0.ReadByte();
		this.bool_2 = gclass1288_0.ReadBoolean();
		this.double_0 = (this.bool_2 ? gclass1288_0.ReadDouble() : 0.0);
		this.double_1 = (this.bool_2 ? gclass1288_0.ReadDouble() : 0.0);
		if (this.int_0 == 254)
		{
			this.int_0 = 0;
			this.bool_0 = false;
			return;
		}
		this.bool_0 = true;
	}

	// Token: 0x06003387 RID: 13191 RVA: 0x0001502D File Offset: 0x0001322D
	public void ReadFrom(GClass1288 gclass1288_0)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003388 RID: 13192 RVA: 0x001539B0 File Offset: 0x00151BB0
	public void WriteTo(GClass1289 gclass1289_0)
	{
		gclass1289_0.Write(this.int_1);
		gclass1289_0.Write(this.byte_0);
		gclass1289_0.Write(this.ushort_1);
		gclass1289_0.Write(this.ushort_0);
		gclass1289_0.Write(this.ushort_2);
		gclass1289_0.Write(this.ushort_3);
		gclass1289_0.Write(this.ushort_4);
		gclass1289_0.Write(this.ushort_5);
		gclass1289_0.Write(this.int_2);
		gclass1289_0.Write(this.ushort_7);
		gclass1289_0.Write(this.ushort_6);
		gclass1289_0.Write(this.bool_1);
		gclass1289_0.Write((byte)(this.bool_0 ? this.int_0 : 254));
		gclass1289_0.Write((byte)this.int_3);
		gclass1289_0.Write(this.bool_2);
		if (this.bool_2)
		{
			gclass1289_0.Write(this.double_0);
			gclass1289_0.Write(this.double_1);
		}
	}

	// Token: 0x04002650 RID: 9808
	public ushort ushort_0;

	// Token: 0x04002651 RID: 9809
	public ushort ushort_1;

	// Token: 0x04002652 RID: 9810
	public ushort ushort_2;

	// Token: 0x04002653 RID: 9811
	public ushort ushort_3;

	// Token: 0x04002654 RID: 9812
	public ushort ushort_4;

	// Token: 0x04002655 RID: 9813
	public ushort ushort_5;

	// Token: 0x04002656 RID: 9814
	public ushort ushort_6;

	// Token: 0x04002657 RID: 9815
	public int int_0;

	// Token: 0x04002658 RID: 9816
	public byte byte_0;

	// Token: 0x04002659 RID: 9817
	public ushort ushort_7;

	// Token: 0x0400265A RID: 9818
	public bool bool_0;

	// Token: 0x0400265B RID: 9819
	public bool bool_1;

	// Token: 0x0400265C RID: 9820
	public int int_1;

	// Token: 0x0400265D RID: 9821
	public int int_2;

	// Token: 0x0400265E RID: 9822
	public int int_3;

	// Token: 0x0400265F RID: 9823
	public bool bool_2;

	// Token: 0x04002660 RID: 9824
	public double double_0;

	// Token: 0x04002661 RID: 9825
	public double double_1;
}
