using System;
using System.Globalization;

// Token: 0x02000550 RID: 1360
[Attribute2]
public class GClass533 : GClass531
{
	// Token: 0x17000270 RID: 624
	// (get) Token: 0x060029BE RID: 10686 RVA: 0x00020193 File Offset: 0x0001E393
	internal GClass1405 Layer
	{
		get
		{
			return this.gclass1405_0;
		}
	}

	// Token: 0x060029BF RID: 10687 RVA: 0x000F7A14 File Offset: 0x000F5C14
	internal GClass533(GClass1186 gclass1186_1, GClass1095 gclass1095_1) : base(gclass1186_1)
	{
		this.gclass1095_0 = gclass1095_1;
		this.gclass1405_0 = new GClass1405(true);
		this.gclass1405_0.float_0 = 0f;
		this.BuildLayout();
	}

	// Token: 0x060029C0 RID: 10688 RVA: 0x0002019B File Offset: 0x0001E39B
	protected virtual float GetMeterScale()
	{
		return (float)GClass1486.gclass1492_5.GetValue();
	}

	// Token: 0x060029C1 RID: 10689 RVA: 0x000201A8 File Offset: 0x0001E3A8
	internal void method_0()
	{
		this.gclass1405_0.Dispose();
	}

	// Token: 0x060029C2 RID: 10690 RVA: 0x000201B5 File Offset: 0x0001E3B5
	internal void method_1()
	{
		this.gclass1405_0.method_14(true);
		this.BuildLayout();
		if (Class37.IsOpen)
		{
			this.int_0 = GClass1519.int_4 + 4000;
			this.method_5();
		}
	}

	// Token: 0x060029C3 RID: 10691 RVA: 0x000201E7 File Offset: 0x0001E3E7
	protected string method_2(string string_0, string string_1)
	{
		Class49 @class = this.class49_0;
		if (((@class != null) ? @class.method_3(string_0) : null) == null)
		{
			return string_1;
		}
		return this.class49_0.method_4(string_0);
	}

	// Token: 0x060029C4 RID: 10692 RVA: 0x000F7A94 File Offset: 0x000F5C94
	protected float method_3(string string_0, float float_0)
	{
		float result;
		if (!float.TryParse(this.method_2(string_0, null), NumberStyles.Float, CultureInfo.InvariantCulture, out result))
		{
			return float_0;
		}
		return result;
	}

	// Token: 0x060029C5 RID: 10693 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void BuildLayout()
	{
	}

	// Token: 0x060029C6 RID: 10694 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void OnJudged(GEnum162 genum162_0)
	{
	}

	// Token: 0x060029C7 RID: 10695 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void OnHitOffset(GClass1056 gclass1056_0, int? nullable_0)
	{
	}

	// Token: 0x060029C8 RID: 10696 RVA: 0x0002020C File Offset: 0x0001E40C
	internal void method_4()
	{
		this.gclass1405_0.method_21();
	}

	// Token: 0x060029C9 RID: 10697 RVA: 0x0002021A File Offset: 0x0001E41A
	protected void method_5()
	{
		this.gclass1405_0.float_1 = 0f;
		this.gclass1405_0.float_0 = 1f;
	}

	// Token: 0x060029CA RID: 10698 RVA: 0x000F7AC0 File Offset: 0x000F5CC0
	public override void Update()
	{
		if ((GClass567.bool_3 || GClass1519.int_4 > this.int_0 || (GClass567.gclass567_0.genum99_0 != (GEnum99)2 && GClass567.gclass567_0.genum99_0 != (GEnum99)3)) && this.gclass1405_0.float_0 > 0f)
		{
			this.gclass1405_0.float_1 = (float)Math.Max(0.0, (double)(1f - 4f * this.gclass1405_0.float_0) - 0.03999999910593033 * GClass1187.double_0);
			this.gclass1405_0.float_0 = (float)Math.Max(0.0, (double)this.gclass1405_0.float_0 - 0.03999999910593033 * GClass1187.double_0);
		}
	}

	// Token: 0x04001E5C RID: 7772
	protected GClass1095 gclass1095_0;

	// Token: 0x04001E5D RID: 7773
	protected GClass1405 gclass1405_0;

	// Token: 0x04001E5E RID: 7774
	internal Class49 class49_0;

	// Token: 0x04001E5F RID: 7775
	protected int int_0;

	// Token: 0x04001E60 RID: 7776
	protected GStruct88 gstruct88_0 = new GStruct88(50, 188, 231);

	// Token: 0x04001E61 RID: 7777
	protected GStruct88 gstruct88_1 = new GStruct88(87, 227, 19);

	// Token: 0x04001E62 RID: 7778
	protected GStruct88 gstruct88_2 = new GStruct88(218, 174, 70);
}
