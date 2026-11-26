using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x0200011F RID: 287
public sealed class GClass128
{
	// Token: 0x06000A5C RID: 2652 RVA: 0x0000CD9E File Offset: 0x0000AF9E
	public GClass240 Method2538(GClass154 gclass154_0)
	{
		this._recoveredType10661992 = new GClass20();
		this._recoveredType22671994 = this.Method2539(null, gclass154_0);
		this.dictionary = new Dictionary<GClass229, GClass240>();
		return this.Method2545(this._recoveredType22671994);
	}

	// Token: 0x06000A5D RID: 2653 RVA: 0x0005A018 File Offset: 0x00058218
	public GClass229 Method2539(GClass229 gclass229_0, GClass154 gclass154_0)
	{
		string key;
		if (gclass229_0 != null)
		{
			if (gclass229_0.GetReadOnlyCollection9657_12361().Contains(gclass154_0))
			{
				return gclass229_0;
			}
			key = GClass229.Method12370(gclass229_0.GetReadOnlyCollection9657_12361().Union(new GClass154[]
			{
				gclass154_0
			}));
		}
		else
		{
			key = GClass229.Method12370(new GClass154[]
			{
				gclass154_0
			});
		}
		if (this._recoveredType10661992.Contains(key))
		{
			return this._recoveredType10661992[key];
		}
		GClass229 gclass = (gclass229_0 != null) ? gclass229_0.Method12369(gclass154_0) : new GClass229(gclass154_0);
		this._recoveredType10661992.Add(gclass);
		this.Method2540(gclass154_0.GetIDictionary5114_6416(), gclass.GetDictionary9658_12362());
		this.Method2540(gclass154_0.GetIDictionary5116_6420(), gclass.GetDictionary9659_12363());
		if (gclass154_0.GetIList5109_6406() != null)
		{
			for (int i = 0; i < gclass154_0.GetIList5109_6406().Count; i++)
			{
				this.Method2542(gclass, i, gclass154_0.GetIList5109_6406()[i]);
			}
		}
		if (gclass154_0.GetRecoveredType11435111_6410() != null)
		{
			this.Method2544(gclass, gclass154_0.GetRecoveredType11435111_6410());
		}
		if (gclass154_0.GetRecoveredType11435115_6418() != null)
		{
			this.Method2543(gclass, gclass154_0.GetRecoveredType11435115_6418());
		}
		if (gclass154_0.GetIList5122_6432() != null)
		{
			foreach (GClass154 gclass154_ in gclass154_0.GetIList5122_6432())
			{
				gclass = this.Method2539(gclass, gclass154_);
			}
		}
		return gclass;
	}

	// Token: 0x06000A5E RID: 2654 RVA: 0x0005A170 File Offset: 0x00058370
	public void Method2540(IDictionary<string, GClass154> idictionary_0, IDictionary<string, GClass229> idictionary_1)
	{
		if (idictionary_0 == null)
		{
			return;
		}
		foreach (KeyValuePair<string, GClass154> keyValuePair in idictionary_0)
		{
			this.Method2541(idictionary_1, keyValuePair.Key, keyValuePair.Value);
		}
	}

	// Token: 0x06000A5F RID: 2655 RVA: 0x0005A1CC File Offset: 0x000583CC
	public void Method2541(IDictionary<string, GClass229> idictionary_0, string string_0, GClass154 gclass154_0)
	{
		GClass229 gclass229_;
		idictionary_0.TryGetValue(string_0, out gclass229_);
		idictionary_0[string_0] = this.Method2539(gclass229_, gclass154_0);
	}

	// Token: 0x06000A60 RID: 2656 RVA: 0x0005A1F4 File Offset: 0x000583F4
	public void Method2542(GClass229 gclass229_0, int int_0, GClass154 gclass154_0)
	{
		GClass229 gclass229_ = (gclass229_0.GetList9660_12364().Count > int_0) ? gclass229_0.GetList9660_12364()[int_0] : null;
		GClass229 gclass = this.Method2539(gclass229_, gclass154_0);
		if (gclass229_0.GetList9660_12364().Count <= int_0)
		{
			gclass229_0.GetList9660_12364().Add(gclass);
			return;
		}
		gclass229_0.GetList9660_12364()[int_0] = gclass;
	}

	// Token: 0x06000A61 RID: 2657 RVA: 0x0000CDD0 File Offset: 0x0000AFD0
	public void Method2543(GClass229 gclass229_0, GClass154 gclass154_0)
	{
		gclass229_0.SetRecoveredType22679661_12366(this.Method2539(gclass229_0.GetRecoveredType22679661_12365(), gclass154_0));
	}

	// Token: 0x06000A62 RID: 2658 RVA: 0x0000CDE5 File Offset: 0x0000AFE5
	public void Method2544(GClass229 gclass229_0, GClass154 gclass154_0)
	{
		gclass229_0.SetRecoveredType22679662_12368(this.Method2539(gclass229_0.GetRecoveredType22679662_12367(), gclass154_0));
	}

	// Token: 0x06000A63 RID: 2659 RVA: 0x0005A250 File Offset: 0x00058450
	private GClass240 Method2545(GClass229 gclass229_0)
	{
		GClass240 gclass;
		if (this.dictionary.TryGetValue(gclass229_0, out gclass))
		{
			return gclass;
		}
		gclass = GClass240.Create(gclass229_0.GetReadOnlyCollection9657_12361());
		this.dictionary[gclass229_0] = gclass;
		foreach (KeyValuePair<string, GClass229> keyValuePair in gclass229_0.GetDictionary9658_12362())
		{
			if (gclass.GetProperties() == null)
			{
				gclass.SetProperties(new Dictionary<string, GClass240>());
			}
			gclass.GetProperties()[keyValuePair.Key] = this.Method2545(keyValuePair.Value);
		}
		foreach (KeyValuePair<string, GClass229> keyValuePair2 in gclass229_0.GetDictionary9659_12363())
		{
			if (gclass.GetPatternProperties() == null)
			{
				gclass.SetPatternProperties(new Dictionary<string, GClass240>());
			}
			gclass.GetPatternProperties()[keyValuePair2.Key] = this.Method2545(keyValuePair2.Value);
		}
		foreach (GClass229 gclass229_ in gclass229_0.GetList9660_12364())
		{
			if (gclass.GetItems() == null)
			{
				gclass.SetItems(new List<GClass240>());
			}
			gclass.GetItems().Add(this.Method2545(gclass229_));
		}
		if (gclass229_0.GetRecoveredType22679661_12365() != null)
		{
			gclass.SetAdditionalProperties(this.Method2545(gclass229_0.GetRecoveredType22679661_12365()));
		}
		if (gclass229_0.GetRecoveredType22679662_12367() != null)
		{
			gclass.SetAdditionalItems(this.Method2545(gclass229_0.GetRecoveredType22679662_12367()));
		}
		return gclass;
	}

	// Token: 0x0400051E RID: 1310
	private GClass20 _recoveredType10661992 = new GClass20();

	// Token: 0x0400051F RID: 1311
	private Dictionary<GClass229, GClass240> dictionary = new Dictionary<GClass229, GClass240>();

	// Token: 0x04000520 RID: 1312
	private GClass229 _recoveredType22671994;
}
