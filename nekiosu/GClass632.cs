using System;
using System.IO;

// Token: 0x02000464 RID: 1124
public sealed class GClass632 : GClass629
{
	// Token: 0x0600226F RID: 8815 RVA: 0x000B8B90 File Offset: 0x000B6D90
	internal GClass632(GClass1360 gclass1360_1, string string_1, int int_5, int int_6)
	{
		this.gclass1360_0 = gclass1360_1;
		this.int_4 = 0;
		this.int_4 = int_5;
		this.int_3 = int_6;
		this.genum119_0 = GEnum119.Sprite;
		this.string_0 = GClass605.smethod_16(string_1).Replace(GClass1507.smethod_4().method_42() + Path.DirectorySeparatorChar.ToString(), string.Empty);
	}

	// Token: 0x06002270 RID: 8816 RVA: 0x0001B695 File Offset: 0x00019895
	internal GClass632(string string_1, GStruct84 gstruct84_1, GEnum275 genum275_1, GEnum120 genum120_1) : this(string_1, gstruct84_1, genum275_1, genum120_1, false)
	{
	}

	// Token: 0x06002271 RID: 8817 RVA: 0x000B8BFC File Offset: 0x000B6DFC
	internal GClass632(string string_1, GStruct84 gstruct84_1, GEnum275 genum275_1, GEnum120 genum120_1, bool bool_4)
	{
		this.gstruct84_0 = gstruct84_1;
		this.genum275_0 = genum275_1;
		this.bool_3 = bool_4;
		this.genum120_0 = genum120_1;
		this.genum119_0 = GEnum119.Sprite;
		this.float_0 = GClass635.smethod_7(this.genum120_0);
		this.string_0 = GClass605.smethod_16(string_1).Replace(GClass1507.smethod_4().method_42() + Path.DirectorySeparatorChar.ToString(), string.Empty);
		GClass1422.smethod_15(this.string_0);
		this.gclass1360_0 = new GClass1360(null, (GEnum196)3, genum275_1, (GEnum263)1, gstruct84_1, this.float_0, false, GStruct88.White, null);
		this.gclass1360_0.method_40(new EventHandler(this.method_3));
	}

	// Token: 0x06002272 RID: 8818 RVA: 0x0001B6A3 File Offset: 0x000198A3
	internal void method_3(object sender, EventArgs e)
	{
		if (!(bool)sender)
		{
			GClass1422.smethod_16(this.string_0);
		}
	}

	// Token: 0x06002273 RID: 8819 RVA: 0x000B8CB8 File Offset: 0x000B6EB8
	internal override bool LoadTextures()
	{
		if (this.bool_0)
		{
			return false;
		}
		this.bool_0 = true;
		if (this.bool_3)
		{
			this.gclass1360_0.SetTexture(GClass1422.smethod_1(this.string_0, (GEnum199)7, null) ?? GClass1422.smethod_1(this.string_0, (GEnum199)4, null));
		}
		else
		{
			this.gclass1360_0.SetTexture(GClass1422.smethod_1(this.string_0, (GEnum199)4, null));
		}
		return true;
	}

	// Token: 0x06002274 RID: 8820 RVA: 0x0001502D File Offset: 0x0001322D
	internal override void SetStartTime(int int_5)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06002275 RID: 8821 RVA: 0x0001502D File Offset: 0x0001322D
	internal override void SetEndTime(int int_5)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06002276 RID: 8822 RVA: 0x000B8D24 File Offset: 0x000B6F24
	internal override GClass629 Clone()
	{
		return new GClass632(this.gclass1360_0.Clone(), this.string_0, this.int_2, this.int_0)
		{
			bool_2 = this.bool_2,
			genum119_0 = this.genum119_0,
			genum120_0 = this.genum120_0,
			bool_1 = this.bool_1,
			dictionary_0 = this.dictionary_0
		};
	}

	// Token: 0x040017DC RID: 6108
	private readonly GStruct84 gstruct84_0;

	// Token: 0x040017DD RID: 6109
	private readonly GEnum275 genum275_0;

	// Token: 0x040017DE RID: 6110
	private readonly bool bool_3;

	// Token: 0x040017DF RID: 6111
	private int int_3;

	// Token: 0x040017E0 RID: 6112
	private int int_4;

	// Token: 0x040017E1 RID: 6113
	private float float_0;
}
