using System;

// Token: 0x02000801 RID: 2049
[Attribute2]
public abstract class GClass1055 : MarshalByRefObject
{
	// Token: 0x06003B60 RID: 15200 RVA: 0x0002AD76 File Offset: 0x00028F76
	public int GetDuration()
	{
		return this.int_1 - this.int_0;
	}

	// Token: 0x06003B61 RID: 15201 RVA: 0x0002AD85 File Offset: 0x00028F85
	public bool HasObjectType(GEnum165 genum165_1)
	{
		return this.genum165_0.smethod_0(genum165_1);
	}

	// Token: 0x06003B62 RID: 15202 RVA: 0x0002AD93 File Offset: 0x00028F93
	public bool HasWhistle()
	{
		return this.genum223_0.smethod_1(GEnum223.Whistle);
	}

	// Token: 0x06003B63 RID: 15203 RVA: 0x0002ADA1 File Offset: 0x00028FA1
	public void SetWhistle(bool bool_1)
	{
		if (bool_1)
		{
			this.genum223_0 |= GEnum223.Whistle;
			return;
		}
		this.genum223_0 &= ~GEnum223.Whistle;
	}

	// Token: 0x06003B64 RID: 15204 RVA: 0x00026CCF File Offset: 0x00024ECF
	public bool HasFinish()
	{
		return this.genum223_0.smethod_1(GEnum223.Finish);
	}

	// Token: 0x06003B65 RID: 15205 RVA: 0x0002ADC4 File Offset: 0x00028FC4
	public void SetFinish(bool bool_1)
	{
		if (bool_1)
		{
			this.genum223_0 |= GEnum223.Finish;
			return;
		}
		this.genum223_0 &= ~GEnum223.Finish;
	}

	// Token: 0x06003B66 RID: 15206 RVA: 0x0002ADE7 File Offset: 0x00028FE7
	public bool HasClap()
	{
		return this.genum223_0.smethod_1(GEnum223.Clap);
	}

	// Token: 0x06003B67 RID: 15207 RVA: 0x0002ADF5 File Offset: 0x00028FF5
	public void SetClap(bool bool_1)
	{
		if (bool_1)
		{
			this.genum223_0 |= GEnum223.Clap;
			return;
		}
		this.genum223_0 &= ~GEnum223.Clap;
	}

	// Token: 0x06003B68 RID: 15208 RVA: 0x0002AE18 File Offset: 0x00029018
	public int GetSpanDuration()
	{
		return this.GetDuration() / this.int_2;
	}

	// Token: 0x06003B69 RID: 15209 RVA: 0x0002AE27 File Offset: 0x00029027
	public virtual bool IsNewCombo()
	{
		return this.HasObjectType(GEnum165.NewCombo);
	}

	// Token: 0x06003B6A RID: 15210 RVA: 0x0002AE30 File Offset: 0x00029030
	public virtual void SetNewCombo(bool bool_1)
	{
		if (bool_1)
		{
			this.genum165_0 |= GEnum165.NewCombo;
			return;
		}
		this.genum165_0 &= ~GEnum165.NewCombo;
	}

	// Token: 0x06003B6B RID: 15211
	public abstract GStruct84 GetEndPosition();

	// Token: 0x06003B6C RID: 15212
	public abstract void SetEndPosition(GStruct84 gstruct84_1);

	// Token: 0x06003B6D RID: 15213
	public abstract int GetComboNumber();

	// Token: 0x06003B6E RID: 15214
	public abstract void SetComboNumber(int int_4);

	// Token: 0x06003B6F RID: 15215 RVA: 0x00189890 File Offset: 0x00187A90
	public override string ToString()
	{
		return string.Concat(new string[]
		{
			this.genum165_0.ToString(),
			": ",
			this.int_0.ToString(),
			"-",
			this.int_1.ToString(),
			" stack:",
			this.int_3.ToString()
		});
	}

	// Token: 0x06003B70 RID: 15216 RVA: 0x00026CDD File Offset: 0x00024EDD
	public virtual GStruct84 GetPositionAtTime(int int_4)
	{
		return this.gstruct84_0;
	}

	// Token: 0x04002BEF RID: 11247
	public int int_0;

	// Token: 0x04002BF0 RID: 11248
	public int int_1;

	// Token: 0x04002BF1 RID: 11249
	public GEnum165 genum165_0;

	// Token: 0x04002BF2 RID: 11250
	public GEnum223 genum223_0;

	// Token: 0x04002BF3 RID: 11251
	public int int_2 = 1;

	// Token: 0x04002BF4 RID: 11252
	public double double_0;

	// Token: 0x04002BF5 RID: 11253
	public GStruct88 gstruct88_0;

	// Token: 0x04002BF6 RID: 11254
	public GStruct84 gstruct84_0;

	// Token: 0x04002BF7 RID: 11255
	public int int_3;

	// Token: 0x04002BF8 RID: 11256
	public bool bool_0;
}
