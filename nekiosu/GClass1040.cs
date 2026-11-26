using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x020007F0 RID: 2032
[Attribute2]
public abstract class GClass1040
{
	// Token: 0x06003ADC RID: 15068 RVA: 0x0002A881 File Offset: 0x00028A81
	public GClass1040(GClass934 gclass934_1)
	{
		this.gclass934_0 = gclass934_1;
	}

	// Token: 0x06003ADD RID: 15069
	internal abstract int GetScore();

	// Token: 0x06003ADE RID: 15070 RVA: 0x00187A54 File Offset: 0x00185C54
	internal virtual void Reset(bool bool_0)
	{
		if (this.list_0.Count > 0 && bool_0)
		{
			this.BaselineCombo = this.list_0.Last<GClass1046>().int_0;
			this.BaselineJudgementCount = this.list_0.Count(new Func<GClass1046, bool>(GClass1040.GClass1045.Instance.method_0));
			this.BaselineComboScore = this.double_0;
		}
		this.double_0 = 0.0;
		this.double_1 = 0.0;
		this.list_0.Clear();
	}

	// Token: 0x170002A7 RID: 679
	// (get) Token: 0x06003ADF RID: 15071 RVA: 0x0002A89B File Offset: 0x00028A9B
	internal int EventCount
	{
		get
		{
			return this.list_0.Count;
		}
	}

	// Token: 0x06003AE0 RID: 15072 RVA: 0x0002A8A8 File Offset: 0x00028AA8
	internal void method_0(int int_0)
	{
		if (int_0 < this.list_0.Count)
		{
			this.list_0.RemoveRange(int_0, this.list_0.Count - int_0);
		}
		this.OnEventsTrimmed();
	}

	// Token: 0x06003AE1 RID: 15073 RVA: 0x00006E54 File Offset: 0x00005054
	protected virtual void OnEventsTrimmed()
	{
	}

	// Token: 0x06003AE2 RID: 15074 RVA: 0x00187AE0 File Offset: 0x00185CE0
	internal void method_1(GClass1046 gclass1046_0)
	{
		if (this.list_0.Count > 0)
		{
			gclass1046_0.int_0 = this.list_0.Last<GClass1046>().int_0;
		}
		if (gclass1046_0.bool_1)
		{
			if (gclass1046_0.genum162_0 > (GEnum162)0)
			{
				gclass1046_0.int_0++;
			}
			else
			{
				gclass1046_0.int_0 = 0;
			}
		}
		this.list_0.Add(gclass1046_0);
		this.AccumulateEvent(gclass1046_0);
	}

	// Token: 0x06003AE3 RID: 15075 RVA: 0x00187B4C File Offset: 0x00185D4C
	protected virtual void AccumulateEvent(GClass1046 gclass1046_0)
	{
		if ((gclass1046_0.genum162_0 & (GEnum162)24576) > (GEnum162)0)
		{
			this.double_1 += (double)gclass1046_0.GetBaseScore();
			return;
		}
		this.double_0 += (double)gclass1046_0.GetBaseScore() * (1.0 + (double)gclass1046_0.int_0 / 10.0);
	}

	// Token: 0x04002B98 RID: 11160
	protected GClass934 gclass934_0;

	// Token: 0x04002B99 RID: 11161
	protected int BaselineCombo;

	// Token: 0x04002B9A RID: 11162
	protected int BaselineJudgementCount;

	// Token: 0x04002B9B RID: 11163
	protected double BaselineComboScore;

	// Token: 0x04002B9C RID: 11164
	internal double double_0;

	// Token: 0x04002B9D RID: 11165
	internal double double_1;

	// Token: 0x04002B9E RID: 11166
	protected List<GClass1046> list_0 = new List<GClass1046>();

	// Token: 0x020007F1 RID: 2033
	[Attribute2]
	[Serializable]
	public sealed class GClass1045
	{
		// Token: 0x06003AE4 RID: 15076 RVA: 0x0002A8D7 File Offset: 0x00028AD7
		internal bool method_0(GClass1046 gclass1046_0)
		{
			return (gclass1046_0.genum162_0 & (GEnum162)520095488) > (GEnum162)0;
		}

		// Token: 0x04002B9F RID: 11167
		public static readonly GClass1040.GClass1045 Instance = new GClass1040.GClass1045();

		// Token: 0x04002BA0 RID: 11168
		public static Func<GClass1046, bool> func;
	}
}
