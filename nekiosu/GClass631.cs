using System;

// Token: 0x02000463 RID: 1123
public sealed class GClass631 : GClass629, IComparable<GClass631>
{
	// Token: 0x06002267 RID: 8807 RVA: 0x0001B642 File Offset: 0x00019842
	internal GClass631(int int_5)
	{
		this.int_2 = int_5;
	}

	// Token: 0x06002268 RID: 8808 RVA: 0x000B8A9C File Offset: 0x000B6C9C
	internal GClass631(int int_5, string string_1, int int_6, GEnum120 genum120_1, int int_7)
	{
		this.int_3 = int_7;
		this.genum119_0 = GEnum119.Sample;
		this.string_0 = string_1;
		this.int_4 = int_5;
		this.int_2 = int_6;
		this.genum120_0 = genum120_1;
		this.gclass1537_0 = new GClass1537(this.int_2, this.int_4, this.int_3, true);
	}

	// Token: 0x06002269 RID: 8809 RVA: 0x000090C4 File Offset: 0x000072C4
	internal override bool LoadTextures()
	{
		return false;
	}

	// Token: 0x0600226A RID: 8810 RVA: 0x0001502D File Offset: 0x0001322D
	internal override void SetStartTime(int int_5)
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600226B RID: 8811 RVA: 0x0001502D File Offset: 0x0001322D
	internal override void SetEndTime(int int_5)
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600226C RID: 8812 RVA: 0x0001B651 File Offset: 0x00019851
	internal override GClass629 Clone()
	{
		return new GClass631(this.int_4, this.string_0, this.int_2, this.genum120_0, this.int_3)
		{
			bool_2 = this.bool_2
		};
	}

	// Token: 0x0600226D RID: 8813 RVA: 0x000B8AFC File Offset: 0x000B6CFC
	public override string ToString()
	{
		int num = this.int_2 / 1000 / 60;
		int num2 = (this.int_2 - num * 1000 * 60) / 1000;
		int num3 = this.int_2 - num * 1000 * 60 - num2 * 1000;
		return string.Format("{0}:{1}:{2}  {3}@{4}%", new object[]
		{
			num,
			num2,
			num3,
			this.string_0,
			this.int_3
		});
	}

	// Token: 0x0600226E RID: 8814 RVA: 0x0001B682 File Offset: 0x00019882
	public int CompareTo(GClass631 other)
	{
		return this.int_2.CompareTo(other.int_2);
	}

	// Token: 0x040017D8 RID: 6104
	internal int int_3;

	// Token: 0x040017D9 RID: 6105
	internal GClass1537 gclass1537_0;

	// Token: 0x040017DA RID: 6106
	internal int int_4;

	// Token: 0x040017DB RID: 6107
	internal bool bool_3;
}
