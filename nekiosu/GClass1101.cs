using System;
using System.Collections.Generic;

// Token: 0x020007F5 RID: 2037
[Attribute2]
public abstract class GClass1101 : GClass1095
{
	// Token: 0x06003AEB RID: 15083 RVA: 0x0002A927 File Offset: 0x00028B27
	internal GClass1101(GClass1095 gclass1095_1) : base(true)
	{
		this.gclass1095_0 = gclass1095_1;
	}

	// Token: 0x06003AEC RID: 15084 RVA: 0x0002A94D File Offset: 0x00028B4D
	protected override void OnBeatmapChanged()
	{
		this.gclass1095_0.method_4(this.gclass1051_0, this.gclass615_0);
		base.OnBeatmapChanged();
	}

	// Token: 0x06003AED RID: 15085 RVA: 0x0002A971 File Offset: 0x00028B71
	internal override void RecalculateDifficulty(bool bool_3 = true, bool bool_4 = true, bool bool_5 = true)
	{
		this.gclass1095_0.RecalculateDifficulty(bool_3, bool_4, true);
		base.RecalculateDifficulty(bool_3, bool_4, bool_5);
	}

	// Token: 0x06003AEE RID: 15086 RVA: 0x0002A98A File Offset: 0x00028B8A
	protected internal override void PrepareHitObjects()
	{
		this.gclass1095_0.PrepareHitObjects();
		base.PrepareHitObjects();
	}

	// Token: 0x06003AEF RID: 15087 RVA: 0x0002A99D File Offset: 0x00028B9D
	internal override GClass1083 CreateHitObjectFactory()
	{
		return new GClass1101.GClass1088(this, this.gclass1095_0);
	}

	// Token: 0x06003AF0 RID: 15088 RVA: 0x0002A9AB File Offset: 0x00028BAB
	protected internal override void AddCircle(GClass1067 gclass1067_0)
	{
		this.method_58(gclass1067_0);
		this.gclass1095_0.AddCircle(gclass1067_0);
		this.method_59(gclass1067_0);
		this.method_60();
	}

	// Token: 0x06003AF1 RID: 15089 RVA: 0x0002A9CD File Offset: 0x00028BCD
	protected internal override void AddSlider(GClass1057 gclass1057_0)
	{
		this.method_58(gclass1057_0);
		this.gclass1095_0.AddSlider(gclass1057_0);
		this.method_59(gclass1057_0);
		this.method_60();
	}

	// Token: 0x06003AF2 RID: 15090 RVA: 0x0002A9EF File Offset: 0x00028BEF
	internal override void AddCircleReplacingContainingObject(GClass1056 gclass1056_3)
	{
		this.method_58(gclass1056_3);
		this.gclass1095_0.AddCircleReplacingContainingObject(gclass1056_3);
		this.method_59(gclass1056_3);
		this.method_60();
	}

	// Token: 0x06003AF3 RID: 15091 RVA: 0x0002AA11 File Offset: 0x00028C11
	protected internal override void AddSpinner(GClass1062 gclass1062_0)
	{
		this.method_58(gclass1062_0);
		this.gclass1095_0.AddSpinner(gclass1062_0);
		this.method_59(gclass1062_0);
		this.method_60();
	}

	// Token: 0x06003AF4 RID: 15092 RVA: 0x0002AA33 File Offset: 0x00028C33
	protected void method_58(GClass1056 gclass1056_3)
	{
		this.gclass1056_2 = gclass1056_3;
		this.list_7.Clear();
	}

	// Token: 0x06003AF5 RID: 15093 RVA: 0x0002AA47 File Offset: 0x00028C47
	protected void method_59(GClass1056 gclass1056_3)
	{
		this.list_7.Add(gclass1056_3);
	}

	// Token: 0x06003AF6 RID: 15094 RVA: 0x00187CB8 File Offset: 0x00185EB8
	protected void method_60()
	{
		GClass1516 gclass = this._0003_2004_2004_2005_2008_2005_2002_2002_2009_2002_2001_200A_2005_2005_2000_2005_2001_2006_2002_2008_2002();
		gclass.StartTime = (double)this.gclass1056_2.int_0;
		foreach (GClass1056 gclass1056_ in this.list_7)
		{
			gclass.Objects.Add(this._0006_200B_2002_2004_2006_2007_2005_2002_200B_2007_2008_2000_2001(gclass1056_));
		}
		this.gclass1517_0.Mappings.Add(gclass);
	}

	// Token: 0x06003AF7 RID: 15095 RVA: 0x00006E54 File Offset: 0x00005054
	protected virtual void _0008_2003_2000_2005_200B_2003_2003_2007_2009_2009_2006_2009_2007_2004_2009_2004()
	{
	}

	// Token: 0x06003AF8 RID: 15096 RVA: 0x0002AA55 File Offset: 0x00028C55
	protected virtual GClass1516 _0003_2004_2004_2005_2008_2005_2002_2002_2009_2002_2001_200A_2005_2005_2000_2005_2001_2006_2002_2008_2002()
	{
		return new GClass1516();
	}

	// Token: 0x06003AF9 RID: 15097
	protected abstract object _0006_200B_2002_2004_2006_2007_2005_2002_200B_2007_2008_2000_2001(GClass1056 gclass1056_3);

	// Token: 0x06003AFA RID: 15098
	internal abstract GEnum149 _0002_2006_200A_2000_2002_2001_2002_2002_2000_2008_2006_2003_200B_2005();

	// Token: 0x04002BB2 RID: 11186
	private readonly GClass1517 gclass1517_0 = new GClass1517();

	// Token: 0x04002BB3 RID: 11187
	protected readonly GClass1095 gclass1095_0;

	// Token: 0x04002BB4 RID: 11188
	private GClass1056 gclass1056_2;

	// Token: 0x04002BB5 RID: 11189
	private List<GClass1056> list_7 = new List<GClass1056>();

	// Token: 0x020007F6 RID: 2038
	[Attribute2]
	public sealed class GClass1088 : GClass1083
	{
		// Token: 0x06003AFB RID: 15099 RVA: 0x0002AA5C File Offset: 0x00028C5C
		internal GClass1088(GClass1101 gclass1101_1, GClass1095 gclass1095_1) : base(gclass1095_1)
		{
			this.gclass1101_0 = gclass1101_1;
		}

		// Token: 0x06003AFC RID: 15100 RVA: 0x00187D44 File Offset: 0x00185F44
		internal override GClass1067 CreateCircle(GStruct84 gstruct84_0, int int_0, bool bool_0, GEnum223 genum223_0, int int_1, GEnum225 genum225_0, GEnum225 genum225_1, GEnum224 genum224_0, int int_2, string string_0)
		{
			this.method_0();
			return this.gclass1095_0.gclass1083_0.CreateCircle(gstruct84_0, int_0, bool_0, genum223_0, int_1, genum225_0, genum225_1, genum224_0, int_2, string_0);
		}

		// Token: 0x06003AFD RID: 15101 RVA: 0x00187D78 File Offset: 0x00185F78
		internal override GClass1057 CreateSlider(GStruct84 gstruct84_0, int int_0, bool bool_0, GEnum223 genum223_0, GEnum167 genum167_0, int int_1, double double_0, List<GStruct84> list_0, List<GEnum223> list_1, int int_2, GEnum225 genum225_0, GEnum225 genum225_1, List<GEnum225> list_2, List<GEnum225> list_3, GEnum224 genum224_0, int int_3, string string_0)
		{
			this.method_0();
			return this.gclass1095_0.gclass1083_0.CreateSlider(gstruct84_0, int_0, bool_0, genum223_0, genum167_0, int_1, double_0, list_0, list_1, int_2, genum225_0, genum225_1, list_2, list_3, genum224_0, int_3, string_0);
		}

		// Token: 0x06003AFE RID: 15102 RVA: 0x00187DBC File Offset: 0x00185FBC
		internal override GClass1067 CreateHold(GStruct84 gstruct84_0, int int_0, int int_1, bool bool_0, GEnum223 genum223_0, int int_2, GEnum225 genum225_0, GEnum225 genum225_1, GEnum224 genum224_0, int int_3, string string_0)
		{
			this.method_0();
			return this.gclass1095_0.gclass1083_0.CreateHold(gstruct84_0, int_0, int_1, bool_0, genum223_0, int_2, genum225_0, genum225_1, genum224_0, int_3, string_0);
		}

		// Token: 0x06003AFF RID: 15103 RVA: 0x00187DF4 File Offset: 0x00185FF4
		internal override GClass1062 CreateSpinner(int int_0, int int_1, GEnum223 genum223_0, GEnum225 genum225_0, GEnum225 genum225_1, GEnum224 genum224_0, int int_2, string string_0)
		{
			this.method_0();
			return this.gclass1095_0.gclass1083_0.CreateSpinner(int_0, int_1, genum223_0, genum225_0, genum225_1, genum224_0, int_2, string_0);
		}

		// Token: 0x06003B00 RID: 15104 RVA: 0x0002AA6C File Offset: 0x00028C6C
		private void method_0()
		{
			this.gclass1095_0.list_2 = this.gclass1101_0.list_2;
		}

		// Token: 0x04002BB6 RID: 11190
		private GClass1101 gclass1101_0;
	}
}
