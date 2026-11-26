using System;
using System.Collections.Generic;

// Token: 0x020006D2 RID: 1746
public sealed class GClass735 : GClass733
{
	// Token: 0x060033C2 RID: 13250 RVA: 0x00154F7C File Offset: 0x0015317C
	internal override void Initialize()
	{
		this.gclass1405_0.bool_8 = false;
		this.gclass1362_0 = new GClass1362(null, (GEnum196)6, GEnum275.BottomLeft, (GEnum263)1, GStruct84.Zero, 1f, true, GStruct88.White);
		this.gclass1362_0.method_48(new GDelegate130(this.method_0));
		this.gclass1362_0.float_2 = 0.6f;
		this.gclass1405_0.method_11(this.gclass1362_0);
		this.dictionary_0.Add((GEnum150)4, new GClass945(GClass1422.smethod_4("pippidonclear", (GEnum199)7, false), new int[]
		{
			0,
			1,
			2,
			3,
			4,
			5,
			6,
			5,
			6,
			5,
			4,
			3,
			2,
			1,
			0
		}, 100.0));
		this.dictionary_0.Add((GEnum150)2, new GClass945(GClass1422.smethod_4("pippidonfail", (GEnum199)7, false), null, 0.0));
		this.dictionary_0.Add((GEnum150)3, new GClass945(GClass1422.smethod_4("pippidonkiai", (GEnum199)7, false), null, 0.0));
		this.dictionary_0.Add((GEnum150)1, new GClass945(GClass1422.smethod_4("pippidonidle", (GEnum199)7, false), null, 0.0));
		this.method_2((GEnum150)1, false);
		base.Initialize();
	}

	// Token: 0x060033C3 RID: 13251 RVA: 0x00026844 File Offset: 0x00024A44
	private void method_0()
	{
		this.gclass1362_0.genum204_0 = GEnum204.LoopForever;
		this.method_2(this.genum150_0, false);
	}

	// Token: 0x060033C4 RID: 13252 RVA: 0x0002685F File Offset: 0x00024A5F
	internal void method_1(GStruct84 gstruct84_0)
	{
		this.gclass1362_0.gstruct84_1 = gstruct84_0;
	}

	// Token: 0x060033C5 RID: 13253 RVA: 0x001550A8 File Offset: 0x001532A8
	internal void method_2(GEnum150 genum150_2, bool bool_1)
	{
		if (!bool_1)
		{
			this.genum150_0 = genum150_2;
		}
		this.genum150_1 = genum150_2;
		if (this.gclass1362_0.genum204_0 != GEnum204.LoopOnce)
		{
			GClass945 gclass = this.dictionary_0[genum150_2];
			this.gclass1362_0.method_54(gclass.gclass1380_0);
			this.gclass1362_0.method_52((gclass.double_0 != 0.0) ? gclass.double_0 : GClass1519.smethod_75());
			this.gclass1362_0.method_56(gclass.int_0);
			this.gclass1362_0.genum204_0 = (bool_1 ? GEnum204.LoopOnce : GEnum204.LoopForever);
		}
	}

	// Token: 0x060033C6 RID: 13254 RVA: 0x0002686D File Offset: 0x00024A6D
	internal override void Update()
	{
		if (this.gclass1362_0.genum204_0 == GEnum204.LoopForever)
		{
			this.gclass1362_0.method_52(GClass1519.smethod_75());
		}
		base.Update();
	}

	// Token: 0x060033C7 RID: 13255 RVA: 0x00026892 File Offset: 0x00024A92
	public GClass735() : base(false)
	{
	}

	// Token: 0x040026A3 RID: 9891
	private GClass1362 gclass1362_0;

	// Token: 0x040026A4 RID: 9892
	private Dictionary<GEnum150, GClass945> dictionary_0 = new Dictionary<GEnum150, GClass945>();

	// Token: 0x040026A5 RID: 9893
	internal GEnum150 genum150_0;

	// Token: 0x040026A6 RID: 9894
	internal GEnum150 genum150_1;
}
