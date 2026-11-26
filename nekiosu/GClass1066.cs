using System;
using System.Collections.Generic;

// Token: 0x020007C2 RID: 1986
public sealed class GClass1066 : GClass1062
{
	// Token: 0x060039DD RID: 14813 RVA: 0x00181F7C File Offset: 0x0018017C
	internal GClass1066(GClass1095 gclass1095_1, int int_15, int int_16, GEnum223 genum223_1) : base(gclass1095_1, int_15, int_16, genum223_1)
	{
		GClass1087 gclass = this.gclass1095_0.gclass1083_0 as GClass1087;
		bool flag = true;
		float num;
		for (num = (float)(int_16 - int_15); num > 100f; num /= 2f)
		{
		}
		if (num > 0f)
		{
			int num2 = 0;
			for (float num3 = (float)int_15; num3 <= (float)int_16; num3 += num)
			{
				GClass1073 item = new GClass1073(this.gclass1095_0, new GStruct84((float)gclass.gclass1543_0.Next(0, 512), 0f), (int)num3, flag && this.IsNewCombo(), this.genum223_0, gclass.method_2(), num2);
				this.list_3.Add(item);
				flag = false;
				num2++;
			}
		}
	}

	// Token: 0x060039DE RID: 14814 RVA: 0x0001502D File Offset: 0x0001322D
	public override int GetComboNumber()
	{
		throw new NotImplementedException();
	}

	// Token: 0x060039DF RID: 14815 RVA: 0x0001502D File Offset: 0x0001322D
	public override void SetComboNumber(int int_15)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060039E0 RID: 14816 RVA: 0x0001502D File Offset: 0x0001322D
	public override GStruct84 GetEndPosition()
	{
		throw new NotImplementedException();
	}

	// Token: 0x060039E1 RID: 14817 RVA: 0x0001502D File Offset: 0x0001322D
	public override void SetEndPosition(GStruct84 gstruct84_2)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060039E2 RID: 14818 RVA: 0x0001502D File Offset: 0x0001322D
	internal override bool IsActive()
	{
		throw new NotImplementedException();
	}

	// Token: 0x060039E3 RID: 14819 RVA: 0x0001502D File Offset: 0x0001322D
	internal override void SetComboColour(GStruct88 gstruct88_1)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060039E4 RID: 14820 RVA: 0x0001502D File Offset: 0x0001322D
	internal override GEnum162 GetOrCalculateJudgement()
	{
		throw new NotImplementedException();
	}

	// Token: 0x060039E5 RID: 14821 RVA: 0x0001502D File Offset: 0x0001322D
	internal override GClass1056 Clone()
	{
		throw new NotImplementedException();
	}

	// Token: 0x060039E6 RID: 14822 RVA: 0x0001502D File Offset: 0x0001322D
	internal override void OnSelected()
	{
		throw new NotImplementedException();
	}

	// Token: 0x060039E7 RID: 14823 RVA: 0x0001502D File Offset: 0x0001322D
	internal override void OnDeselected()
	{
		throw new NotImplementedException();
	}

	// Token: 0x060039E8 RID: 14824 RVA: 0x0001502D File Offset: 0x0001322D
	internal override void SetStartTime(int int_15)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060039E9 RID: 14825 RVA: 0x0001502D File Offset: 0x0001322D
	internal override void SetPosition(GStruct84 gstruct84_2, bool bool_8 = false)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060039EA RID: 14826 RVA: 0x000090C4 File Offset: 0x000072C4
	internal override GEnum162 JudgeAtPosition(GStruct84 gstruct84_2)
	{
		return (GEnum162)0;
	}

	// Token: 0x060039EB RID: 14827 RVA: 0x0001502D File Offset: 0x0001322D
	internal override void SetEndTime(int int_15)
	{
		throw new NotImplementedException();
	}

	// Token: 0x04002AC9 RID: 10953
	internal List<GClass1073> list_3 = new List<GClass1073>();
}
