using System;
using System.Runtime.InteropServices;

// Token: 0x02000A42 RID: 2626
[ComVisible(false)]
public struct GStruct136 : GInterface53
{
	// Token: 0x060048BC RID: 18620 RVA: 0x00033296 File Offset: 0x00031496
	public GStruct136(string string_1, int int_2, int int_3, byte[] byte_1, DateTime dateTime_2, DateTime dateTime_3)
	{
		this = default(GStruct136);
		this.method_1(string_1);
		this.method_5(int_2);
		this.method_3(int_3);
		this.method_7(byte_1);
		this.method_9(dateTime_2);
		this.method_11(dateTime_3);
	}

	// Token: 0x060048BD RID: 18621 RVA: 0x000332CC File Offset: 0x000314CC
	public string method_0()
	{
		return this.string_0;
	}

	// Token: 0x060048BE RID: 18622 RVA: 0x000332D4 File Offset: 0x000314D4
	private void method_1(string string_1)
	{
		this.string_0 = string_1;
	}

	// Token: 0x060048BF RID: 18623 RVA: 0x000332DD File Offset: 0x000314DD
	public int method_2()
	{
		return this.int_0;
	}

	// Token: 0x060048C0 RID: 18624 RVA: 0x000332E5 File Offset: 0x000314E5
	private void method_3(int int_2)
	{
		this.int_0 = int_2;
	}

	// Token: 0x060048C1 RID: 18625 RVA: 0x000332EE File Offset: 0x000314EE
	public int method_4()
	{
		return this.int_1;
	}

	// Token: 0x060048C2 RID: 18626 RVA: 0x000332F6 File Offset: 0x000314F6
	private void method_5(int int_2)
	{
		this.int_1 = int_2;
	}

	// Token: 0x060048C3 RID: 18627 RVA: 0x000332FF File Offset: 0x000314FF
	public byte[] method_6()
	{
		return this.byte_0;
	}

	// Token: 0x060048C4 RID: 18628 RVA: 0x00033307 File Offset: 0x00031507
	private void method_7(byte[] byte_1)
	{
		this.byte_0 = byte_1;
	}

	// Token: 0x060048C5 RID: 18629 RVA: 0x00033310 File Offset: 0x00031510
	public DateTime method_8()
	{
		return this.dateTime_0;
	}

	// Token: 0x060048C6 RID: 18630 RVA: 0x00033318 File Offset: 0x00031518
	private void method_9(DateTime dateTime_2)
	{
		this.dateTime_0 = dateTime_2;
	}

	// Token: 0x060048C7 RID: 18631 RVA: 0x00033321 File Offset: 0x00031521
	public DateTime method_10()
	{
		return this.dateTime_1;
	}

	// Token: 0x060048C8 RID: 18632 RVA: 0x00033329 File Offset: 0x00031529
	private void method_11(DateTime dateTime_2)
	{
		this.dateTime_1 = dateTime_2;
	}

	// Token: 0x060048C9 RID: 18633 RVA: 0x001D9278 File Offset: 0x001D7478
	public void ReadFrom(GClass1288 gclass1288_0)
	{
		this.method_1(gclass1288_0.ReadString());
		this.method_3(gclass1288_0.ReadInt32());
		this.method_5(gclass1288_0.ReadInt32());
		this.method_7(gclass1288_0.method_0());
		this.method_9((DateTime)gclass1288_0.method_5());
		this.method_11((DateTime)gclass1288_0.method_5());
	}

	// Token: 0x060048CA RID: 18634 RVA: 0x001D92D8 File Offset: 0x001D74D8
	public void WriteTo(GClass1289 gclass1289_0)
	{
		gclass1289_0.Write(this.method_0());
		gclass1289_0.Write(this.method_2());
		gclass1289_0.Write(this.method_4());
		gclass1289_0.method_5(this.method_6());
		gclass1289_0.method_3(this.method_8());
		gclass1289_0.method_3(this.method_10());
	}

	// Token: 0x040035B1 RID: 13745
	private string string_0;

	// Token: 0x040035B2 RID: 13746
	private int int_0;

	// Token: 0x040035B3 RID: 13747
	private int int_1;

	// Token: 0x040035B4 RID: 13748
	private byte[] byte_0;

	// Token: 0x040035B5 RID: 13749
	private DateTime dateTime_0;

	// Token: 0x040035B6 RID: 13750
	private DateTime dateTime_1;
}
