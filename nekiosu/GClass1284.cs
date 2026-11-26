using System;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x02000985 RID: 2437
[ComVisible(false)]
public sealed class GClass1284 : GInterface53
{
	// Token: 0x06004465 RID: 17509 RVA: 0x00030E57 File Offset: 0x0002F057
	public GClass1284(GEnum181 genum181_1, bool bool_0, string string_2, string string_3, int int_1, GEnum148 genum148_1, GEnum149 genum149_1)
	{
		this.genum181_0 = genum181_1;
		this.string_0 = string_3;
		this.string_1 = string_2;
		this.genum148_0 = genum148_1;
		this.genum149_0 = genum149_1;
		this.int_0 = int_1;
	}

	// Token: 0x06004466 RID: 17510 RVA: 0x00030E8D File Offset: 0x0002F08D
	public GClass1284(Stream stream_0) : this(new GClass1288(stream_0))
	{
	}

	// Token: 0x06004467 RID: 17511 RVA: 0x001BE2A4 File Offset: 0x001BC4A4
	public GClass1284(GClass1288 gclass1288_0)
	{
		this.genum181_0 = (GEnum181)gclass1288_0.ReadByte();
		this.string_1 = gclass1288_0.ReadString();
		this.string_0 = gclass1288_0.ReadString();
		if (GClass944.int_0 > 10)
		{
			this.genum148_0 = (GEnum148)gclass1288_0.ReadUInt32();
		}
		else
		{
			this.genum148_0 = (GEnum148)gclass1288_0.ReadInt16();
		}
		this.genum149_0 = (GEnum149)Math.Max(0, Math.Min(3, gclass1288_0.ReadByte()));
		this.int_0 = gclass1288_0.ReadInt32();
	}

	// Token: 0x06004468 RID: 17512 RVA: 0x0001502D File Offset: 0x0001322D
	public void ReadFrom(GClass1288 gclass1288_0)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06004469 RID: 17513 RVA: 0x001BE324 File Offset: 0x001BC524
	public void WriteTo(GClass1289 gclass1289_0)
	{
		gclass1289_0.Write((byte)this.genum181_0);
		gclass1289_0.Write(this.string_1);
		gclass1289_0.Write(this.string_0);
		gclass1289_0.Write((uint)this.genum148_0);
		gclass1289_0.Write((byte)this.genum149_0);
		gclass1289_0.Write(this.int_0);
	}

	// Token: 0x0600446A RID: 17514 RVA: 0x00030E9B File Offset: 0x0002F09B
	internal GClass1284 Clone()
	{
		return (GClass1284)base.MemberwiseClone();
	}

	// Token: 0x0400326C RID: 12908
	public string string_0;

	// Token: 0x0400326D RID: 12909
	public int int_0;

	// Token: 0x0400326E RID: 12910
	public GEnum148 genum148_0;

	// Token: 0x0400326F RID: 12911
	public GEnum149 genum149_0;

	// Token: 0x04003270 RID: 12912
	public GEnum181 genum181_0;

	// Token: 0x04003271 RID: 12913
	public string string_1;
}
