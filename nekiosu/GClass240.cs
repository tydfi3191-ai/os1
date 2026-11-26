using System;
using System.Collections.Generic;

// Token: 0x020001CF RID: 463
public sealed class GClass240
{
	// Token: 0x06000E9D RID: 3741 RVA: 0x0000FAC9 File Offset: 0x0000DCC9
	public GClass240()
	{
		this.SetSchemaType(GEnum109.Any);
		this.SetAllowAdditionalProperties(true);
		this.SetAllowAdditionalItems(true);
		this.SetIsRequired(false);
	}

	// Token: 0x06000E9E RID: 3742 RVA: 0x0000FAEE File Offset: 0x0000DCEE
	public bool GetIsRequired()
	{
		return this.isRequired;
	}

	// Token: 0x06000E9F RID: 3743 RVA: 0x0000FAF6 File Offset: 0x0000DCF6
	public void SetIsRequired(bool bool_0)
	{
		this.isRequired = bool_0;
	}

	// Token: 0x06000EA0 RID: 3744 RVA: 0x0000FAFF File Offset: 0x0000DCFF
	public GEnum109 GetSchemaType()
	{
		return this.schemaType;
	}

	// Token: 0x06000EA1 RID: 3745 RVA: 0x0000FB07 File Offset: 0x0000DD07
	public void SetSchemaType(GEnum109 genum109_0)
	{
		this.schemaType = genum109_0;
	}

	// Token: 0x06000EA2 RID: 3746 RVA: 0x0000FB10 File Offset: 0x0000DD10
	public int? GetMinimumLength()
	{
		return this.minimumLength;
	}

	// Token: 0x06000EA3 RID: 3747 RVA: 0x0000FB18 File Offset: 0x0000DD18
	public void SetMinimumLength(int? nullable_0)
	{
		this.minimumLength = nullable_0;
	}

	// Token: 0x06000EA4 RID: 3748 RVA: 0x0000FB21 File Offset: 0x0000DD21
	public int? GetMaximumLength()
	{
		return this.maximumLength;
	}

	// Token: 0x06000EA5 RID: 3749 RVA: 0x0000FB29 File Offset: 0x0000DD29
	public void SetMaximumLength(int? nullable_0)
	{
		this.maximumLength = nullable_0;
	}

	// Token: 0x06000EA6 RID: 3750 RVA: 0x0000FB32 File Offset: 0x0000DD32
	public double? GetNullable4147_5310()
	{
		return this.nullable4;
	}

	// Token: 0x06000EA7 RID: 3751 RVA: 0x0000FB3A File Offset: 0x0000DD3A
	public void SetNullable4147_5311(double? nullable_0)
	{
		this.nullable4 = nullable_0;
	}

	// Token: 0x06000EA8 RID: 3752 RVA: 0x0000FB43 File Offset: 0x0000DD43
	public double? GetNullable4148_5312()
	{
		return this.nullable5;
	}

	// Token: 0x06000EA9 RID: 3753 RVA: 0x0000FB4B File Offset: 0x0000DD4B
	public void SetNullable4148_5313(double? nullable_0)
	{
		this.nullable5 = nullable_0;
	}

	// Token: 0x06000EAA RID: 3754 RVA: 0x0000FB54 File Offset: 0x0000DD54
	public double? GetNullable4149_5314()
	{
		return this.nullable6;
	}

	// Token: 0x06000EAB RID: 3755 RVA: 0x0000FB5C File Offset: 0x0000DD5C
	public void SetNullable4149_5315(double? nullable_0)
	{
		this.nullable6 = nullable_0;
	}

	// Token: 0x06000EAC RID: 3756 RVA: 0x0000FB65 File Offset: 0x0000DD65
	public bool GetExclusiveMinimum()
	{
		return this.exclusiveMinimum;
	}

	// Token: 0x06000EAD RID: 3757 RVA: 0x0000FB6D File Offset: 0x0000DD6D
	public void SetExclusiveMinimum(bool bool_0)
	{
		this.exclusiveMinimum = bool_0;
	}

	// Token: 0x06000EAE RID: 3758 RVA: 0x0000FB76 File Offset: 0x0000DD76
	public bool GetExclusiveMaximum()
	{
		return this.exclusiveMaximum;
	}

	// Token: 0x06000EAF RID: 3759 RVA: 0x0000FB7E File Offset: 0x0000DD7E
	public void SetExclusiveMaximum(bool bool_0)
	{
		this.exclusiveMaximum = bool_0;
	}

	// Token: 0x06000EB0 RID: 3760 RVA: 0x0000FB87 File Offset: 0x0000DD87
	public int? GetMinimumItems()
	{
		return this.minimumItems;
	}

	// Token: 0x06000EB1 RID: 3761 RVA: 0x0000FB8F File Offset: 0x0000DD8F
	public void SetMinimumItems(int? nullable_0)
	{
		this.minimumItems = nullable_0;
	}

	// Token: 0x06000EB2 RID: 3762 RVA: 0x0000FB98 File Offset: 0x0000DD98
	public int? GetMaximumItems()
	{
		return this.maximumItems;
	}

	// Token: 0x06000EB3 RID: 3763 RVA: 0x0000FBA0 File Offset: 0x0000DDA0
	public void SetMaximumItems(int? nullable_0)
	{
		this.maximumItems = nullable_0;
	}

	// Token: 0x06000EB4 RID: 3764 RVA: 0x0000FBA9 File Offset: 0x0000DDA9
	public IList<string> GetPatterns()
	{
		return this.patterns;
	}

	// Token: 0x06000EB5 RID: 3765 RVA: 0x0000FBB1 File Offset: 0x0000DDB1
	public void SetPatterns(IList<string> ilist_0)
	{
		this.patterns = ilist_0;
	}

	// Token: 0x06000EB6 RID: 3766 RVA: 0x0000FBBA File Offset: 0x0000DDBA
	public IList<GClass240> GetItems()
	{
		return this.items;
	}

	// Token: 0x06000EB7 RID: 3767 RVA: 0x0000FBC2 File Offset: 0x0000DDC2
	public void SetItems(IList<GClass240> ilist_0)
	{
		this.items = ilist_0;
	}

	// Token: 0x06000EB8 RID: 3768 RVA: 0x0000FBCB File Offset: 0x0000DDCB
	public IDictionary<string, GClass240> GetProperties()
	{
		return this.properties;
	}

	// Token: 0x06000EB9 RID: 3769 RVA: 0x0000FBD3 File Offset: 0x0000DDD3
	public void SetProperties(IDictionary<string, GClass240> idictionary_0)
	{
		this.properties = idictionary_0;
	}

	// Token: 0x06000EBA RID: 3770 RVA: 0x0000FBDC File Offset: 0x0000DDDC
	public IDictionary<string, GClass240> GetPatternProperties()
	{
		return this.patternProperties;
	}

	// Token: 0x06000EBB RID: 3771 RVA: 0x0000FBE4 File Offset: 0x0000DDE4
	public void SetPatternProperties(IDictionary<string, GClass240> idictionary_0)
	{
		this.patternProperties = idictionary_0;
	}

	// Token: 0x06000EBC RID: 3772 RVA: 0x0000FBED File Offset: 0x0000DDED
	public GClass240 GetAdditionalProperties()
	{
		return this.additionalProperties;
	}

	// Token: 0x06000EBD RID: 3773 RVA: 0x0000FBF5 File Offset: 0x0000DDF5
	public void SetAdditionalProperties(GClass240 gclass240_0)
	{
		this.additionalProperties = gclass240_0;
	}

	// Token: 0x06000EBE RID: 3774 RVA: 0x0000FBFE File Offset: 0x0000DDFE
	public GClass240 GetAdditionalItems()
	{
		return this.additionalItems;
	}

	// Token: 0x06000EBF RID: 3775 RVA: 0x0000FC06 File Offset: 0x0000DE06
	public void SetAdditionalItems(GClass240 gclass240_0)
	{
		this.additionalItems = gclass240_0;
	}

	// Token: 0x06000EC0 RID: 3776 RVA: 0x0000FC0F File Offset: 0x0000DE0F
	public bool GetPositionalItemsValidation()
	{
		return this.positionalItemsValidation;
	}

	// Token: 0x06000EC1 RID: 3777 RVA: 0x0000FC17 File Offset: 0x0000DE17
	public void SetPositionalItemsValidation(bool bool_0)
	{
		this.positionalItemsValidation = bool_0;
	}

	// Token: 0x06000EC2 RID: 3778 RVA: 0x0000FC20 File Offset: 0x0000DE20
	public bool GetAllowAdditionalProperties()
	{
		return this.allowAdditionalProperties;
	}

	// Token: 0x06000EC3 RID: 3779 RVA: 0x0000FC28 File Offset: 0x0000DE28
	public void SetAllowAdditionalProperties(bool bool_0)
	{
		this.allowAdditionalProperties = bool_0;
	}

	// Token: 0x06000EC4 RID: 3780 RVA: 0x0000FC31 File Offset: 0x0000DE31
	public bool GetAllowAdditionalItems()
	{
		return this.allowAdditionalItems;
	}

	// Token: 0x06000EC5 RID: 3781 RVA: 0x0000FC39 File Offset: 0x0000DE39
	public void SetAllowAdditionalItems(bool bool_0)
	{
		this.allowAdditionalItems = bool_0;
	}

	// Token: 0x06000EC6 RID: 3782 RVA: 0x0000FC42 File Offset: 0x0000DE42
	public bool GetUniqueItems()
	{
		return this.uniqueItems;
	}

	// Token: 0x06000EC7 RID: 3783 RVA: 0x0000FC4A File Offset: 0x0000DE4A
	public void SetUniqueItems(bool bool_0)
	{
		this.uniqueItems = bool_0;
	}

	// Token: 0x06000EC8 RID: 3784 RVA: 0x0000FC53 File Offset: 0x0000DE53
	public IList<GClass495> GetEnumValues()
	{
		return this.enumValues;
	}

	// Token: 0x06000EC9 RID: 3785 RVA: 0x0000FC5B File Offset: 0x0000DE5B
	public void SetEnumValues(IList<GClass495> ilist_0)
	{
		this.enumValues = ilist_0;
	}

	// Token: 0x06000ECA RID: 3786 RVA: 0x0000FC64 File Offset: 0x0000DE64
	public GEnum109 GetDisallow()
	{
		return this.disallow;
	}

	// Token: 0x06000ECB RID: 3787 RVA: 0x0000FC6C File Offset: 0x0000DE6C
	public void SetDisallow(GEnum109 genum109_0)
	{
		this.disallow = genum109_0;
	}

	// Token: 0x06000ECC RID: 3788 RVA: 0x00060CBC File Offset: 0x0005EEBC
	public static GClass240 Create(IList<GClass154> ilist_0)
	{
		GClass240 gclass = new GClass240();
		foreach (GClass154 gclass154_ in ilist_0)
		{
			GClass240.Combine(gclass, gclass154_);
		}
		return gclass;
	}

	// Token: 0x06000ECD RID: 3789 RVA: 0x00060D0C File Offset: 0x0005EF0C
	private static void Combine(GClass240 gclass240_0, GClass154 gclass154_0)
	{
		gclass240_0.SetIsRequired(gclass240_0.GetIsRequired() || gclass154_0.GetNullable5093_6374().GetValueOrDefault());
		gclass240_0.SetSchemaType(gclass240_0.GetSchemaType() & gclass154_0.GetNullable5098_6384().GetValueOrDefault(GEnum109.Any));
		gclass240_0.SetMinimumLength(GClass134.Method3214(gclass240_0.GetMinimumLength(), gclass154_0.GetNullable5100_6388()));
		gclass240_0.SetMaximumLength(GClass134.Method3213(gclass240_0.GetMaximumLength(), gclass154_0.GetNullable5101_6390()));
		gclass240_0.SetNullable4147_5311(GClass134.Method3214(gclass240_0.GetNullable4147_5310(), gclass154_0.GetNullable5102_6392()));
		gclass240_0.SetNullable4148_5313(GClass134.Method3214(gclass240_0.GetNullable4148_5312(), gclass154_0.GetNullable5103_6394()));
		gclass240_0.SetNullable4149_5315(GClass134.Method3214(gclass240_0.GetNullable4149_5314(), gclass154_0.GetNullable5104_6396()));
		gclass240_0.SetExclusiveMinimum(gclass240_0.GetExclusiveMinimum() || gclass154_0.GetNullable5105_6398().GetValueOrDefault());
		gclass240_0.SetExclusiveMaximum(gclass240_0.GetExclusiveMaximum() || gclass154_0.GetNullable5106_6400().GetValueOrDefault());
		gclass240_0.SetMinimumItems(GClass134.Method3214(gclass240_0.GetMinimumItems(), gclass154_0.GetNullable5107_6402()));
		gclass240_0.SetMaximumItems(GClass134.Method3213(gclass240_0.GetMaximumItems(), gclass154_0.GetNullable5108_6404()));
		gclass240_0.SetPositionalItemsValidation(gclass240_0.GetPositionalItemsValidation() || gclass154_0.GetFlag5110_6408());
		gclass240_0.SetAllowAdditionalProperties(gclass240_0.GetAllowAdditionalProperties() && gclass154_0.GetFlag5117_6422());
		gclass240_0.SetAllowAdditionalItems(gclass240_0.GetAllowAdditionalItems() && gclass154_0.GetFlag5112_6412());
		gclass240_0.SetUniqueItems(gclass240_0.GetUniqueItems() || gclass154_0.GetFlag5113_6414());
		if (gclass154_0.GetIList5119_6426() != null)
		{
			if (gclass240_0.GetEnumValues() == null)
			{
				gclass240_0.SetEnumValues(new List<GClass495>());
			}
			gclass240_0.GetEnumValues().Method3173(gclass154_0.GetIList5119_6426(), GClass495.EqualityComparer);
		}
		gclass240_0.SetDisallow(gclass240_0.GetDisallow() | gclass154_0.GetNullable5120_6428().GetValueOrDefault());
		if (gclass154_0.GetText5099_6386() != null)
		{
			if (gclass240_0.GetPatterns() == null)
			{
				gclass240_0.SetPatterns(new List<string>());
			}
			gclass240_0.GetPatterns().Method3170(gclass154_0.GetText5099_6386());
		}
	}

	// Token: 0x04000723 RID: 1827
	private bool isRequired;

	// Token: 0x04000724 RID: 1828
	private GEnum109 schemaType;

	// Token: 0x04000725 RID: 1829
	private int? minimumLength;

	// Token: 0x04000726 RID: 1830
	private int? maximumLength;

	// Token: 0x04000727 RID: 1831
	private double? nullable4;

	// Token: 0x04000728 RID: 1832
	private double? nullable5;

	// Token: 0x04000729 RID: 1833
	private double? nullable6;

	// Token: 0x0400072A RID: 1834
	private bool exclusiveMinimum;

	// Token: 0x0400072B RID: 1835
	private bool exclusiveMaximum;

	// Token: 0x0400072C RID: 1836
	private int? minimumItems;

	// Token: 0x0400072D RID: 1837
	private int? maximumItems;

	// Token: 0x0400072E RID: 1838
	private IList<string> patterns;

	// Token: 0x0400072F RID: 1839
	private IList<GClass240> items;

	// Token: 0x04000730 RID: 1840
	private IDictionary<string, GClass240> properties;

	// Token: 0x04000731 RID: 1841
	private IDictionary<string, GClass240> patternProperties;

	// Token: 0x04000732 RID: 1842
	private GClass240 additionalProperties;

	// Token: 0x04000733 RID: 1843
	private GClass240 additionalItems;

	// Token: 0x04000734 RID: 1844
	private bool positionalItemsValidation;

	// Token: 0x04000735 RID: 1845
	private bool allowAdditionalProperties;

	// Token: 0x04000736 RID: 1846
	private bool allowAdditionalItems;

	// Token: 0x04000737 RID: 1847
	private bool uniqueItems;

	// Token: 0x04000738 RID: 1848
	private IList<GClass495> enumValues;

	// Token: 0x04000739 RID: 1849
	private GEnum109 disallow;
}
