using System;
using OpenTK.Graphics.ES20;

// Token: 0x02000A9C RID: 2716
public sealed class GClass1382 : IDisposable
{
	// Token: 0x06004B66 RID: 19302 RVA: 0x000349A5 File Offset: 0x00032BA5
	internal GClass1382(BeginMode beginMode_0)
	{
		this.gclass1428_0 = new GClass1428<GStruct144>(4000, 1, beginMode_0);
	}

	// Token: 0x06004B67 RID: 19303 RVA: 0x001E7218 File Offset: 0x001E5418
	~GClass1382()
	{
		GClass1187.gclass621_0.Schedule(new GDelegate130(this.method_4), false);
	}

	// Token: 0x06004B68 RID: 19304 RVA: 0x000349BF File Offset: 0x00032BBF
	public void Dispose()
	{
		this.method_0(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06004B69 RID: 19305 RVA: 0x000349CE File Offset: 0x00032BCE
	protected void method_0(bool bool_0)
	{
		if (bool_0)
		{
			this.gclass1428_0.method_2();
		}
	}

	// Token: 0x06004B6A RID: 19306 RVA: 0x000349DE File Offset: 0x00032BDE
	internal void method_1()
	{
		GControl1.gclass1399_2.method_2();
	}

	// Token: 0x06004B6B RID: 19307 RVA: 0x001E7258 File Offset: 0x001E5458
	internal void method_2(GStruct84 gstruct84_0, GStruct88 gstruct88_0)
	{
		this.gclass1428_0.method_4(new GStruct144
		{
			Position = gstruct84_0,
			Colour = gstruct88_0
		});
	}

	// Token: 0x06004B6C RID: 19308 RVA: 0x000349EA File Offset: 0x00032BEA
	internal void method_3()
	{
		this.gclass1428_0.method_5();
		GControl1.gclass1399_2.method_3();
	}

	// Token: 0x06004B6D RID: 19309 RVA: 0x00034A01 File Offset: 0x00032C01
	private void method_4()
	{
		this.method_0(false);
	}

	// Token: 0x04003838 RID: 14392
	private GClass1428<GStruct144> gclass1428_0;
}
