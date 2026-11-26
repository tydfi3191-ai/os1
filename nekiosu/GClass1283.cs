using System;
using System.Runtime.InteropServices;

// Token: 0x02000984 RID: 2436
[ComVisible(false)]
public sealed class GClass1283 : GInterface53
{
	// Token: 0x06004460 RID: 17504 RVA: 0x00006D4B File Offset: 0x00004F4B
	public GClass1283()
	{
	}

	// Token: 0x06004461 RID: 17505 RVA: 0x001BE190 File Offset: 0x001BC390
	public GClass1283(GClass1288 gclass1288_0)
	{
		this.int_3 = gclass1288_0.ReadInt32();
		this.gclass1284_0 = new GClass1284(gclass1288_0);
		this.long_0 = gclass1288_0.ReadInt64();
		this.float_0 = gclass1288_0.ReadSingle();
		this.int_1 = gclass1288_0.ReadInt32();
		this.long_1 = gclass1288_0.ReadInt64();
		this.int_2 = gclass1288_0.ReadInt32();
		this.short_0 = gclass1288_0.ReadInt16();
	}

	// Token: 0x06004462 RID: 17506 RVA: 0x0001502D File Offset: 0x0001322D
	public void ReadFrom(GClass1288 gclass1288_0)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06004463 RID: 17507 RVA: 0x001BE204 File Offset: 0x001BC404
	public void WriteTo(GClass1289 gclass1289_0)
	{
		gclass1289_0.Write(this.int_3);
		this.gclass1284_0.WriteTo(gclass1289_0);
		gclass1289_0.Write(this.long_0);
		gclass1289_0.Write(this.float_0);
		gclass1289_0.Write(this.int_1);
		gclass1289_0.Write(this.long_1);
		gclass1289_0.Write(this.int_2);
		gclass1289_0.Write(this.short_0);
	}

	// Token: 0x06004464 RID: 17508 RVA: 0x001BE274 File Offset: 0x001BC474
	public GClass1283 Clone(bool bool_0)
	{
		GClass1283 gclass = (GClass1283)base.MemberwiseClone();
		if (bool_0)
		{
			gclass.gclass1284_0 = this.gclass1284_0.Clone();
		}
		return gclass;
	}

	// Token: 0x04003263 RID: 12899
	public float float_0;

	// Token: 0x04003264 RID: 12900
	public int int_0;

	// Token: 0x04003265 RID: 12901
	public int int_1;

	// Token: 0x04003266 RID: 12902
	public int int_2;

	// Token: 0x04003267 RID: 12903
	public long long_0;

	// Token: 0x04003268 RID: 12904
	public GClass1284 gclass1284_0;

	// Token: 0x04003269 RID: 12905
	public long long_1;

	// Token: 0x0400326A RID: 12906
	public int int_3;

	// Token: 0x0400326B RID: 12907
	public short short_0;
}
