using System;
using System.Runtime.InteropServices;

// Token: 0x02000343 RID: 835
[ClassInterface(ClassInterfaceType.AutoDispatch)]
[Guid("ebc25cf6-9120-4283-b972-0e5520d0000D")]
[ComVisible(true)]
public sealed class GClass456
{
	// Token: 0x060019D8 RID: 6616 RVA: 0x0001660E File Offset: 0x0001480E
	public GClass456()
	{
		this._recoveredType20635610 = (GEnum90)6;
		this.number10 = 15;
		this._recoveredType05485618 = (GEnum86)0;
	}

	// Token: 0x060019D9 RID: 6617 RVA: 0x00088650 File Offset: 0x00086850
	public GClass456(GEnum91 genum91_0)
	{
		this._recoveredType20635610 = (GEnum90)6;
		this.number10 = 15;
		this._recoveredType05485618 = (GEnum86)0;
		if (genum91_0 != (GEnum91)0)
		{
			if (genum91_0 != (GEnum91)1)
			{
				throw new GException15("Invalid ZlibStreamFlavor.");
			}
			if (this.Method7092() != 0)
			{
				throw new GException15("Cannot initialize for inflate.");
			}
		}
		else if (this.Method7087() != 0)
		{
			throw new GException15("Cannot initialize for deflate.");
		}
	}

	// Token: 0x060019DA RID: 6618 RVA: 0x000886B4 File Offset: 0x000868B4
	private int Method7081(bool bool_0)
	{
		if (this.zlibInflate != null)
		{
			throw new GException15("You may not call InitializeDeflate() after calling InitializeInflate().");
		}
		this._recoveredType04975611 = new GClass453();
		this._recoveredType04975611.SetFlag2268_2917(bool_0);
		return this._recoveredType04975611.Method2896(this, this._recoveredType20635610, this.number10, this._recoveredType05485618);
	}

	// Token: 0x060019DB RID: 6619 RVA: 0x0001662C File Offset: 0x0001482C
	public int Method7082(GEnum88 genum88_0)
	{
		if (this._recoveredType04975611 == null)
		{
			throw new GException15("No Deflate State!");
		}
		return this._recoveredType04975611.Method2890(genum88_0);
	}

	// Token: 0x060019DC RID: 6620 RVA: 0x0001664D File Offset: 0x0001484D
	public int Method7083()
	{
		if (this._recoveredType04975611 == null)
		{
			throw new GException15("No Deflate State!");
		}
		int result = this._recoveredType04975611.Method2894();
		this._recoveredType04975611 = null;
		return result;
	}

	// Token: 0x060019DD RID: 6621 RVA: 0x00016674 File Offset: 0x00014874
	public int Method7084()
	{
		if (this.zlibInflate == null)
		{
			throw new GException15("No Inflate State!");
		}
		int result = this.zlibInflate.End();
		this.zlibInflate = null;
		return result;
	}

	// Token: 0x060019DE RID: 6622 RVA: 0x0008870C File Offset: 0x0008690C
	internal void Method7085()
	{
		int number = this._recoveredType04975611.number29;
		if (number > this.number5)
		{
			number = this.number5;
		}
		if (number != 0)
		{
			if (this._recoveredType04975611.byteArray2.Length <= this._recoveredType04975611.number27 || this.byteArray3.Length <= this.number7 || this._recoveredType04975611.byteArray2.Length < this._recoveredType04975611.number27 + number || this.byteArray3.Length < this.number7 + number)
			{
				throw new GException15(string.Format("Invalid State. (pending.Length={0}, pendingCount={1})", this._recoveredType04975611.byteArray2.Length, this._recoveredType04975611.number29));
			}
			Array.Copy(this._recoveredType04975611.byteArray2, this._recoveredType04975611.number27, this.byteArray3, this.number7, number);
			this.number7 += number;
			this._recoveredType04975611.number27 += number;
			this.number9 += (long)number;
			this.number5 -= number;
			this._recoveredType04975611.number29 -= number;
			if (this._recoveredType04975611.number29 == 0)
			{
				this._recoveredType04975611.number27 = 0;
			}
		}
	}

	// Token: 0x060019DF RID: 6623 RVA: 0x0001669B File Offset: 0x0001489B
	public int Method7086(GEnum88 genum88_0)
	{
		if (this.zlibInflate == null)
		{
			throw new GException15("No Inflate State!");
		}
		return this.zlibInflate.Inflate(genum88_0);
	}

	// Token: 0x060019E0 RID: 6624 RVA: 0x000166BC File Offset: 0x000148BC
	public int Method7087()
	{
		return this.Method7081(true);
	}

	// Token: 0x060019E1 RID: 6625 RVA: 0x000166C5 File Offset: 0x000148C5
	public int Method7087(GEnum90 genum90_0)
	{
		this._recoveredType20635610 = genum90_0;
		return this.Method7081(true);
	}

	// Token: 0x060019E2 RID: 6626 RVA: 0x000166D5 File Offset: 0x000148D5
	public int Method7087(GEnum90 genum90_0, bool bool_0)
	{
		this._recoveredType20635610 = genum90_0;
		return this.Method7081(bool_0);
	}

	// Token: 0x060019E3 RID: 6627 RVA: 0x000166E5 File Offset: 0x000148E5
	public int Method7087(GEnum90 genum90_0, int int_0)
	{
		this._recoveredType20635610 = genum90_0;
		this.number10 = int_0;
		return this.Method7081(true);
	}

	// Token: 0x060019E4 RID: 6628 RVA: 0x000166FC File Offset: 0x000148FC
	public int Method7087(GEnum90 genum90_0, int int_0, bool bool_0)
	{
		this._recoveredType20635610 = genum90_0;
		this.number10 = int_0;
		return this.Method7081(bool_0);
	}

	// Token: 0x060019E5 RID: 6629 RVA: 0x00016713 File Offset: 0x00014913
	public int Method7092()
	{
		return this.Method7092(this.number10);
	}

	// Token: 0x060019E6 RID: 6630 RVA: 0x00016721 File Offset: 0x00014921
	public int Method7092(bool bool_0)
	{
		return this.Method7092(this.number10, bool_0);
	}

	// Token: 0x060019E7 RID: 6631 RVA: 0x00016730 File Offset: 0x00014930
	public int Method7092(int int_0)
	{
		this.number10 = int_0;
		return this.Method7092(int_0, true);
	}

	// Token: 0x060019E8 RID: 6632 RVA: 0x00016741 File Offset: 0x00014941
	public int Method7092(int int_0, bool bool_0)
	{
		this.number10 = int_0;
		if (this._recoveredType04975611 != null)
		{
			throw new GException15("You may not call InitializeInflate() after calling InitializeDeflate().");
		}
		this.zlibInflate = new GClass465(bool_0);
		return this.zlibInflate.Initialize(this, int_0);
	}

	// Token: 0x060019E9 RID: 6633 RVA: 0x00088868 File Offset: 0x00086A68
	internal int Method7096(byte[] byte_0, int int_0, int int_1)
	{
		int num = this.number4;
		if (num > int_1)
		{
			num = int_1;
		}
		if (num == 0)
		{
			return 0;
		}
		this.number4 -= num;
		if (this._recoveredType04975611.GetFlag2268_2916())
		{
			this.number3 = GClass461.Method11313(this.number3, this.byteArray2, this.number6, num);
		}
		Array.Copy(this.byteArray2, this.number6, byte_0, int_0, num);
		this.number6 += num;
		this.number8 += (long)num;
		return num;
	}

	// Token: 0x060019EA RID: 6634 RVA: 0x00016776 File Offset: 0x00014976
	public void Method7097()
	{
		if (this._recoveredType04975611 == null)
		{
			throw new GException15("No Deflate State!");
		}
		this._recoveredType04975611.Method2906();
	}

	// Token: 0x060019EB RID: 6635 RVA: 0x00016796 File Offset: 0x00014996
	public int Method7098(GEnum90 genum90_0, GEnum86 genum86_0)
	{
		if (this._recoveredType04975611 == null)
		{
			throw new GException15("No Deflate State!");
		}
		return this._recoveredType04975611.Method2915(genum90_0, genum86_0);
	}

	// Token: 0x060019EC RID: 6636 RVA: 0x000167B8 File Offset: 0x000149B8
	public int Method7099(byte[] byte_0)
	{
		if (this.zlibInflate != null)
		{
			return this.zlibInflate.SetDictionary(byte_0);
		}
		if (this._recoveredType04975611 == null)
		{
			throw new GException15("No Inflate or Deflate state!");
		}
		return this._recoveredType04975611.Method2914(byte_0);
	}

	// Token: 0x060019ED RID: 6637 RVA: 0x000167EE File Offset: 0x000149EE
	public int Method7100()
	{
		if (this.zlibInflate == null)
		{
			throw new GException15("No Inflate State!");
		}
		return this.zlibInflate.Sync();
	}

	// Token: 0x060019EE RID: 6638 RVA: 0x0001680E File Offset: 0x00014A0E
	public long GetNumber5607_7101()
	{
		return this.number3;
	}

	// Token: 0x04000C22 RID: 3106
	internal long number3;

	// Token: 0x04000C23 RID: 3107
	public int number4;

	// Token: 0x04000C24 RID: 3108
	public int number5;

	// Token: 0x04000C25 RID: 3109
	public GEnum90 _recoveredType20635610;

	// Token: 0x04000C26 RID: 3110
	internal GClass453 _recoveredType04975611;

	// Token: 0x04000C27 RID: 3111
	public byte[] byteArray2;

	// Token: 0x04000C28 RID: 3112
	internal GClass465 zlibInflate;

	// Token: 0x04000C29 RID: 3113
	public string text;

	// Token: 0x04000C2A RID: 3114
	public int number6;

	// Token: 0x04000C2B RID: 3115
	public int number7;

	// Token: 0x04000C2C RID: 3116
	public byte[] byteArray3;

	// Token: 0x04000C2D RID: 3117
	public GEnum86 _recoveredType05485618;

	// Token: 0x04000C2E RID: 3118
	public long number8;

	// Token: 0x04000C2F RID: 3119
	public long number9;

	// Token: 0x04000C30 RID: 3120
	public int number10;
}
