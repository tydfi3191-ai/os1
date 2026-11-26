using System;

// Token: 0x02000C6F RID: 3183
public class GClass1612 : ICloneable
{
	// Token: 0x060054F4 RID: 21748 RVA: 0x0003A502 File Offset: 0x00038702
	internal GClass1612(GStruct84 gstruct84_2, GStruct84 gstruct84_3)
	{
		this.gstruct84_0 = gstruct84_2;
		this.gstruct84_1 = gstruct84_3;
	}

	// Token: 0x060054F5 RID: 21749 RVA: 0x00214ADC File Offset: 0x00212CDC
	internal float method_0()
	{
		return (this.gstruct84_1 - this.gstruct84_0).Length();
	}

	// Token: 0x060054F6 RID: 21750 RVA: 0x0003A518 File Offset: 0x00038718
	internal float method_1()
	{
		return (float)Math.Atan2((double)(this.gstruct84_1.Y - this.gstruct84_0.Y), (double)(this.gstruct84_1.X - this.gstruct84_0.X));
	}

	// Token: 0x060054F7 RID: 21751 RVA: 0x0003A550 File Offset: 0x00038750
	internal float method_2(GStruct84 gstruct84_2)
	{
		return GStruct84.DistanceSquared(gstruct84_2, this.method_4(gstruct84_2));
	}

	// Token: 0x060054F8 RID: 21752 RVA: 0x0003A55F File Offset: 0x0003875F
	internal float method_3(GStruct84 gstruct84_2)
	{
		return GStruct84.Distance(gstruct84_2, this.method_4(gstruct84_2));
	}

	// Token: 0x060054F9 RID: 21753 RVA: 0x00214B04 File Offset: 0x00212D04
	internal GStruct84 method_4(GStruct84 gstruct84_2)
	{
		GStruct84 gstruct = this.gstruct84_1 - this.gstruct84_0;
		float num = GStruct84.Dot(gstruct84_2 - this.gstruct84_0, gstruct);
		if (num <= 0f)
		{
			return this.gstruct84_0;
		}
		float num2 = GStruct84.Dot(gstruct, gstruct);
		if (num2 <= num)
		{
			return this.gstruct84_1;
		}
		float float_ = num / num2;
		return this.gstruct84_0 + float_ * gstruct;
	}

	// Token: 0x060054FA RID: 21754 RVA: 0x00214B70 File Offset: 0x00212D70
	internal GStruct78 method_5()
	{
		GStruct78 gstruct78_ = GStruct78.CreateRotationZ(this.method_1());
		GStruct78 gstruct78_2 = GStruct78.CreateTranslation(this.gstruct84_0.X, this.gstruct84_0.Y, 0f);
		return gstruct78_ * gstruct78_2;
	}

	// Token: 0x060054FB RID: 21755 RVA: 0x0003A56E File Offset: 0x0003876E
	internal GStruct78 method_6()
	{
		return GStruct78.CreateRotationZ(this.method_1()) * GStruct78.CreateTranslation(this.gstruct84_1.X, this.gstruct84_1.Y, 0f);
	}

	// Token: 0x060054FC RID: 21756 RVA: 0x000264BE File Offset: 0x000246BE
	public object Clone()
	{
		return base.MemberwiseClone();
	}

	// Token: 0x0400432F RID: 17199
	internal GStruct84 gstruct84_0;

	// Token: 0x04004330 RID: 17200
	internal GStruct84 gstruct84_1;

	// Token: 0x04004331 RID: 17201
	internal bool bool_0;

	// Token: 0x04004332 RID: 17202
	internal bool bool_1;
}
