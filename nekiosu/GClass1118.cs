using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x02000835 RID: 2101
public sealed class GClass1118
{
	// Token: 0x06003D10 RID: 15632 RVA: 0x0002BBD9 File Offset: 0x00029DD9
	public GClass1118(IDictionary<GEnum170, float> idictionary_0, bool bool_0)
	{
		this.dictionary_0 = new Dictionary<GEnum170, float>(idictionary_0);
		this.ExtendedLimits = bool_0;
	}

	// Token: 0x170002C6 RID: 710
	// (get) Token: 0x06003D11 RID: 15633 RVA: 0x0002BBF4 File Offset: 0x00029DF4
	public bool ExtendedLimits { get; }

	// Token: 0x170002C7 RID: 711
	// (get) Token: 0x06003D12 RID: 15634 RVA: 0x0002BBFC File Offset: 0x00029DFC
	public bool IsEmpty
	{
		get
		{
			return this.dictionary_0.Count == 0;
		}
	}

	// Token: 0x06003D13 RID: 15635 RVA: 0x00194B54 File Offset: 0x00192D54
	public float? Get(GEnum170 genum170_0)
	{
		float value;
		if (!this.dictionary_0.TryGetValue(genum170_0, out value))
		{
			return null;
		}
		return new float?(value);
	}

	// Token: 0x06003D14 RID: 15636 RVA: 0x00194B84 File Offset: 0x00192D84
	public float Apply(GEnum170 genum170_0, float float_0)
	{
		float result;
		if (!this.dictionary_0.TryGetValue(genum170_0, out result))
		{
			return float_0;
		}
		return result;
	}

	// Token: 0x06003D15 RID: 15637 RVA: 0x00194BA4 File Offset: 0x00192DA4
	public string method_0()
	{
		return string.Join(", ", from keyValuePair_0 in this.dictionary_0
		orderby keyValuePair_0.Key
		select GClass1117.smethod_15(keyValuePair_0.Key) + " " + GClass1117.smethod_1(keyValuePair_0.Key, keyValuePair_0.Value));
	}

	// Token: 0x04002D06 RID: 11526
	private readonly Dictionary<GEnum170, float> dictionary_0;
}
