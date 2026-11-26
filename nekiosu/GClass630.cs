using System;
using System.IO;

// Token: 0x02000458 RID: 1112
public sealed class GClass630 : GClass629
{
	// Token: 0x06002214 RID: 8724 RVA: 0x000B67E4 File Offset: 0x000B49E4
	internal GClass630(GClass1360 gclass1360_1, string string_2, int int_6, int int_7)
	{
		this.gclass1360_0 = gclass1360_1;
		this.gclass1362_0 = (gclass1360_1 as GClass1362);
		this.int_5 = 0;
		this.int_5 = int_6;
		this.genum119_0 = GEnum119.Animation;
		this.int_4 = int_7;
		this.string_0 = string_2.Replace(GClass1507.smethod_4().method_42() + Path.DirectorySeparatorChar.ToString(), string.Empty);
	}

	// Token: 0x06002215 RID: 8725 RVA: 0x000B6854 File Offset: 0x000B4A54
	internal GClass630(string string_2, GStruct84 gstruct84_1, GEnum275 genum275_1, GEnum120 genum120_1, int int_6, double double_1, bool bool_4, GEnum204 genum204_0)
	{
		this.gstruct84_0 = gstruct84_1;
		this.genum275_0 = genum275_1;
		this.int_3 = int_6;
		this.bool_3 = bool_4;
		this.double_0 = Math.Max(1.0, double_1);
		this.genum120_0 = genum120_1;
		this.float_0 = GClass635.smethod_7(this.genum120_0);
		this.gclass1362_0 = new GClass1362(null, (GEnum196)3, genum275_1, (GEnum263)1, gstruct84_1, this.float_0, false, GStruct88.White, null);
		this.gclass1362_0.genum204_0 = genum204_0;
		if (GClass1507.smethod_4() != null && GClass1507.smethod_4().int_6 < 6)
		{
			this.gclass1362_0.method_52(Math.Round(0.015 * double_1) * 1.186 * 16.666666666666668);
		}
		else
		{
			this.gclass1362_0.method_52(double_1);
		}
		this.gclass1360_0 = this.gclass1362_0;
		this.genum119_0 = GEnum119.Animation;
		this.string_0 = GClass605.smethod_16(string_2).Replace(GClass1507.smethod_4().method_42() + Path.DirectorySeparatorChar.ToString(), string.Empty);
		this.string_1 = new string[this.int_3];
		for (int i = 0; i < this.int_3; i++)
		{
			string text = this.string_0.Replace(".", i.ToString() + ".");
			GClass1422.smethod_15(text);
			this.string_1[i] = text;
		}
		this.gclass1362_0.method_40(new EventHandler(this.method_3));
	}

	// Token: 0x06002216 RID: 8726 RVA: 0x000B69E0 File Offset: 0x000B4BE0
	private void method_3(object sender, EventArgs e)
	{
		if (this.bool_0 && !(bool)sender)
		{
			for (int i = 0; i < this.int_3; i++)
			{
				GClass1422.smethod_16(this.string_1[i]);
			}
		}
	}

	// Token: 0x06002217 RID: 8727 RVA: 0x0001502D File Offset: 0x0001322D
	internal override void SetStartTime(int int_6)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06002218 RID: 8728 RVA: 0x0001502D File Offset: 0x0001322D
	internal override void SetEndTime(int int_6)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06002219 RID: 8729 RVA: 0x000B6A1C File Offset: 0x000B4C1C
	internal override bool LoadTextures()
	{
		if (this.bool_0)
		{
			return false;
		}
		this.bool_0 = true;
		GClass1380[] array = null;
		if (this.bool_3)
		{
			array = GClass1422.smethod_4(this.string_0, (GEnum199)7, false);
		}
		if (array == null)
		{
			array = new GClass1380[this.int_3];
			if (this.string_1 != null)
			{
				for (int i = 0; i < this.int_3; i++)
				{
					array[i] = GClass1422.smethod_1(this.string_1[i], (GEnum199)4, null);
				}
			}
		}
		this.gclass1362_0.method_54(array);
		return true;
	}

	// Token: 0x0600221A RID: 8730 RVA: 0x000B6A9C File Offset: 0x000B4C9C
	internal override GClass629 Clone()
	{
		return new GClass630((GClass1362)this.gclass1362_0.Clone(), this.string_0, this.int_2, this.int_0)
		{
			string_1 = this.string_1,
			double_0 = this.double_0,
			int_3 = this.int_3,
			bool_2 = this.bool_2,
			genum120_0 = this.genum120_0,
			bool_1 = this.bool_1
		};
	}

	// Token: 0x0400177C RID: 6012
	private readonly GStruct84 gstruct84_0;

	// Token: 0x0400177D RID: 6013
	private readonly GEnum275 genum275_0;

	// Token: 0x0400177E RID: 6014
	private int int_3;

	// Token: 0x0400177F RID: 6015
	private readonly bool bool_3;

	// Token: 0x04001780 RID: 6016
	private int int_4;

	// Token: 0x04001781 RID: 6017
	internal GClass1362 gclass1362_0;

	// Token: 0x04001782 RID: 6018
	internal double double_0;

	// Token: 0x04001783 RID: 6019
	private int int_5;

	// Token: 0x04001784 RID: 6020
	private float float_0;

	// Token: 0x04001785 RID: 6021
	private string[] string_1;
}
