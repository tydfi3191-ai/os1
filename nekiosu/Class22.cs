using System;
using System.Collections.Generic;

// Token: 0x02000502 RID: 1282
[Attribute2]
internal abstract class Class22 : IDisposable
{
	// Token: 0x06002737 RID: 10039 RVA: 0x0001E8CC File Offset: 0x0001CACC
	protected Class22(Class34 class34_1, Class49 class49_1)
	{
		this.class34_0 = class34_1;
		this.class49_0 = class49_1;
		class49_1.action_0 = new Action<string>(this.OnSettingChanged);
	}

	// Token: 0x17000256 RID: 598
	// (get) Token: 0x06002738 RID: 10040 RVA: 0x0001E900 File Offset: 0x0001CB00
	protected GClass1405 Layer
	{
		get
		{
			return this.class34_0.gclass1405_0;
		}
	}

	// Token: 0x17000257 RID: 599
	// (get) Token: 0x06002739 RID: 10041 RVA: 0x0001E90D File Offset: 0x0001CB0D
	protected GStruct84 Pivot
	{
		get
		{
			return this.class49_0.method_18(Class49.WindowWidth, 480f);
		}
	}

	// Token: 0x0600273A RID: 10042 RVA: 0x000E39A4 File Offset: 0x000E1BA4
	protected T method_0<T>(T gparam_0, bool bool_1 = true) where T : GClass1357
	{
		this.Layer.method_11(gparam_0);
		if (bool_1)
		{
			this.class49_0.method_14(gparam_0);
		}
		else
		{
			gparam_0.class49_0 = this.class49_0;
		}
		this.list_0.Add(gparam_0);
		this.class49_0.method_17();
		return gparam_0;
	}

	// Token: 0x0600273B RID: 10043 RVA: 0x000E3A08 File Offset: 0x000E1C08
	protected void Remove(GClass1357 gclass1357_0)
	{
		if (gclass1357_0 != null && this.list_0.Remove(gclass1357_0))
		{
			this.class49_0.method_15(gclass1357_0);
			bool bool_ = gclass1357_0.bool_6;
			this.Layer.Remove(gclass1357_0);
			if (!bool_)
			{
				gclass1357_0.Dispose();
			}
			this.class49_0.method_17();
			return;
		}
	}

	// Token: 0x0600273C RID: 10044 RVA: 0x000E3A58 File Offset: 0x000E1C58
	protected void method_1()
	{
		foreach (GClass1357 gclass1357_ in this.list_0.ToArray())
		{
			this.Remove(gclass1357_);
		}
	}

	// Token: 0x0600273D RID: 10045
	internal abstract void Build();

	// Token: 0x0600273E RID: 10046
	internal abstract void Update();

	// Token: 0x0600273F RID: 10047 RVA: 0x0001E924 File Offset: 0x0001CB24
	protected virtual void OnSettingChanged(string string_0)
	{
		if (!this.bool_0)
		{
			this.method_1();
			this.Build();
			Class45.smethod_14();
		}
	}

	// Token: 0x06002740 RID: 10048 RVA: 0x000E3A8C File Offset: 0x000E1C8C
	protected void method_2(GClass1367 gclass1367_0, float float_0)
	{
		float num = Math.Max(0.05f, this.class49_0.float_0);
		if (gclass1367_0.float_8 != num || Math.Abs(gclass1367_0.method_64() - float_0 * num) > 0.001f)
		{
			gclass1367_0.float_8 = num;
			gclass1367_0.method_65(float_0 * num);
		}
	}

	// Token: 0x06002741 RID: 10049 RVA: 0x0001E93F File Offset: 0x0001CB3F
	public virtual void Dispose()
	{
		this.bool_0 = true;
		this.method_1();
		if (this.class49_0.action_0 == new Action<string>(this.OnSettingChanged))
		{
			this.class49_0.action_0 = null;
		}
	}

	// Token: 0x06002742 RID: 10050 RVA: 0x0001E979 File Offset: 0x0001CB79
	protected static GClass1367 smethod_0(string string_0, float float_0, GStruct84 gstruct84_0, GEnum275 genum275_0, GStruct88 gstruct88_0, bool bool_1 = false)
	{
		GClass1367 gclass = new GClass1367(string_0, float_0, gstruct84_0, 0.95f, true, gstruct88_0);
		gclass.genum275_0 = genum275_0;
		gclass.method_62(bool_1);
		return gclass;
	}

	// Token: 0x06002743 RID: 10051 RVA: 0x000E3AE0 File Offset: 0x000E1CE0
	protected static GClass1360 smethod_1(GStruct84 gstruct84_0, GStruct84 gstruct84_1, GEnum275 genum275_0, GStruct88 gstruct88_0, float float_0 = 0.95f)
	{
		return new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, genum275_0, (GEnum263)0, gstruct84_0, float_0, true, gstruct88_0, null)
		{
			float_2 = 1.6f,
			gstruct84_2 = gstruct84_1
		};
	}

	// Token: 0x04001C3C RID: 7228
	protected readonly Class34 class34_0;

	// Token: 0x04001C3D RID: 7229
	internal readonly Class49 class49_0;

	// Token: 0x04001C3E RID: 7230
	private readonly List<GClass1357> list_0 = new List<GClass1357>();

	// Token: 0x04001C3F RID: 7231
	private bool bool_0;
}
