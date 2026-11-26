using System;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x02000874 RID: 2164
[ComVisible(false)]
public sealed class GClass1183 : GInterface53
{
	// Token: 0x06003E65 RID: 15973 RVA: 0x0002CBDA File Offset: 0x0002ADDA
	public GClass1183(int int_1, float float_2, float float_3, GEnum186 genum186_1)
	{
		this.float_0 = float_2;
		this.float_1 = float_3;
		this.genum186_0 = genum186_1;
		this.method_0(genum186_1);
		this.int_0 = int_1;
	}

	// Token: 0x06003E66 RID: 15974 RVA: 0x0002CC07 File Offset: 0x0002AE07
	public GClass1183(Stream stream_0) : this(new GClass1288(stream_0))
	{
	}

	// Token: 0x06003E67 RID: 15975 RVA: 0x00198140 File Offset: 0x00196340
	public GClass1183(GClass1288 gclass1288_0)
	{
		this.genum186_0 = (GEnum186)gclass1288_0.ReadByte();
		this.method_0(this.genum186_0);
		if (gclass1288_0.ReadByte() > 0)
		{
			this.method_0(GEnum186.Right1);
		}
		this.float_0 = gclass1288_0.ReadSingle();
		this.float_1 = gclass1288_0.ReadSingle();
		this.int_0 = gclass1288_0.ReadInt32();
	}

	// Token: 0x06003E68 RID: 15976 RVA: 0x001981A0 File Offset: 0x001963A0
	public void method_0(GEnum186 genum186_1)
	{
		this.genum186_0 = genum186_1;
		this.bool_0 = ((genum186_1 & (GEnum186.Left1 | GEnum186.Left2)) > GEnum186.None);
		this.bool_2 = ((genum186_1 & GEnum186.Left1) > GEnum186.None);
		this.bool_4 = ((genum186_1 & GEnum186.Left2) > GEnum186.None);
		this.bool_1 = ((genum186_1 & (GEnum186.Right1 | GEnum186.Right2)) > GEnum186.None);
		this.bool_3 = ((genum186_1 & GEnum186.Right1) > GEnum186.None);
		this.bool_5 = ((genum186_1 & GEnum186.Right2) > GEnum186.None);
	}

	// Token: 0x06003E69 RID: 15977 RVA: 0x0001502D File Offset: 0x0001322D
	public void ReadFrom(GClass1288 gclass1288_0)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003E6A RID: 15978 RVA: 0x0002CC15 File Offset: 0x0002AE15
	public void WriteTo(GClass1289 gclass1289_0)
	{
		gclass1289_0.Write((byte)this.genum186_0);
		gclass1289_0.Write(0);
		gclass1289_0.Write(this.float_0);
		gclass1289_0.Write(this.float_1);
		gclass1289_0.Write(this.int_0);
	}

	// Token: 0x06003E6B RID: 15979 RVA: 0x00198200 File Offset: 0x00196400
	public override string ToString()
	{
		return string.Format("{0}\t({1},{2})\t{3}\t{4}\t{5}\t{6}\t{7}\t{8}\t{9}", new object[]
		{
			this.int_0,
			this.float_0,
			this.float_1,
			this.bool_0,
			this.bool_1,
			this.bool_2,
			this.bool_3,
			this.bool_4,
			this.bool_5,
			this.genum186_0
		});
	}

	// Token: 0x04002DB1 RID: 11697
	public float float_0;

	// Token: 0x04002DB2 RID: 11698
	public float float_1;

	// Token: 0x04002DB3 RID: 11699
	public bool bool_0;

	// Token: 0x04002DB4 RID: 11700
	public bool bool_1;

	// Token: 0x04002DB5 RID: 11701
	public bool bool_2;

	// Token: 0x04002DB6 RID: 11702
	public bool bool_3;

	// Token: 0x04002DB7 RID: 11703
	public bool bool_4;

	// Token: 0x04002DB8 RID: 11704
	public bool bool_5;

	// Token: 0x04002DB9 RID: 11705
	public GEnum186 genum186_0;

	// Token: 0x04002DBA RID: 11706
	public int int_0;
}
