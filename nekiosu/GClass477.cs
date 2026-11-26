using System;
using System.Globalization;
using System.Runtime.InteropServices;

// Token: 0x020000CE RID: 206
[ComVisible(false)]
[GAttribute17(0)]
[GAttribute18(1)]
public sealed class GClass477 : GClass470
{
	// Token: 0x1700002E RID: 46
	// (get) Token: 0x06000549 RID: 1353 RVA: 0x00009131 File Offset: 0x00007331
	// (set) Token: 0x0600054A RID: 1354 RVA: 0x00009139 File Offset: 0x00007339
	[GAttribute17(2)]
	public GClass254 RecoveredType03732637
	{
		[GAttribute18(2)]
		get
		{
			return this.jsonNamingStrategyBase2;
		}
		[GAttribute18(2)]
		set
		{
			this.jsonNamingStrategyBase2 = value;
		}
	}

	// Token: 0x0600054B RID: 1355 RVA: 0x00009142 File Offset: 0x00007342
	public GClass477()
	{
	}

	// Token: 0x0600054C RID: 1356 RVA: 0x00009151 File Offset: 0x00007351
	[Obsolete("StringEnumConverter(bool) is obsolete. Create a converter with StringEnumConverter(NamingStrategy, bool) instead.")]
	public GClass477(bool bool_0)
	{
		if (bool_0)
		{
			this.RecoveredType03732637 = new GClass258();
		}
	}

	// Token: 0x0600054D RID: 1357 RVA: 0x0000916E File Offset: 0x0000736E
	public GClass477(GClass254 gclass254_0, bool bool_0 = true)
	{
		this.RecoveredType03732637 = gclass254_0;
		this.SetFlag2636_3312(bool_0);
	}

	// Token: 0x0600054E RID: 1358 RVA: 0x0000918B File Offset: 0x0000738B
	public GClass477(Type type_0)
	{
		GClass228.Method12216(type_0, "namingStrategyType");
		this.RecoveredType03732637 = GClass259.CreateNamingStrategyInstance(type_0, null);
	}

	// Token: 0x0600054F RID: 1359 RVA: 0x000091B2 File Offset: 0x000073B2
	public GClass477(Type type_0, object[] object_0)
	{
		GClass228.Method12216(type_0, "namingStrategyType");
		this.RecoveredType03732637 = GClass259.CreateNamingStrategyInstance(type_0, object_0);
	}

	// Token: 0x06000550 RID: 1360 RVA: 0x000091D9 File Offset: 0x000073D9
	public GClass477(Type type_0, object[] object_0, bool bool_0)
	{
		GClass228.Method12216(type_0, "namingStrategyType");
		this.RecoveredType03732637 = GClass259.CreateNamingStrategyInstance(type_0, object_0);
		this.SetFlag2636_3312(bool_0);
	}

	// Token: 0x06000551 RID: 1361 RVA: 0x00009207 File Offset: 0x00007407
	public bool Method3309()
	{
		return this.RecoveredType03732637 is GClass258;
	}

	// Token: 0x06000552 RID: 1362 RVA: 0x00009219 File Offset: 0x00007419
	public void Method3310(bool bool_0)
	{
		if (bool_0)
		{
			if (!(this.RecoveredType03732637 is GClass258))
			{
				this.RecoveredType03732637 = new GClass258();
				return;
			}
		}
		else if (this.RecoveredType03732637 is GClass258)
		{
			this.RecoveredType03732637 = null;
		}
	}

	// Token: 0x06000553 RID: 1363 RVA: 0x0000924B File Offset: 0x0000744B
	public bool GetFlag2636_3311()
	{
		return this.flag2;
	}

	// Token: 0x06000554 RID: 1364 RVA: 0x00009253 File Offset: 0x00007453
	public void SetFlag2636_3312(bool bool_0)
	{
		this.flag2 = bool_0;
	}

	// Token: 0x06000555 RID: 1365 RVA: 0x00046750 File Offset: 0x00044950
	public override void WriteJson(GClass92 gclass92_0, [GAttribute17(2)] object object_0, GClass102 gclass102_0)
	{
		if (object_0 == null)
		{
			gclass92_0.WriteNull();
			return;
		}
		Enum @enum = (Enum)object_0;
		string string_;
		if (GClass275.Method5804(@enum.GetType(), object_0, this.RecoveredType03732637, out string_))
		{
			gclass92_0.WriteValue(string_);
			return;
		}
		if (!this.GetFlag2636_3311())
		{
			throw GException3.Method1687(null, gclass92_0.GetContainerPath(), "Integer value {0} is not allowed.".Method6825(CultureInfo.InvariantCulture, @enum.ToString("D")), null);
		}
		gclass92_0.WriteValue(object_0);
	}

	// Token: 0x06000556 RID: 1366 RVA: 0x000467C4 File Offset: 0x000449C4
	[return: GAttribute17(2)]
	public override object ReadJson(GClass86 gclass86_0, Type type_0, [GAttribute17(2)] object object_0, GClass102 gclass102_0)
	{
		if (gclass86_0.GetTokenType() != GEnum108.Null)
		{
			bool flag;
			Type type_ = (flag = GClass279.IsNullableType(type_0)) ? Nullable.GetUnderlyingType(type_0) : type_0;
			try
			{
				if (gclass86_0.GetTokenType() == GEnum108.String)
				{
					object value = gclass86_0.GetValue();
					string string_ = (value != null) ? value.ToString() : null;
					if (GClass164.Method6824(string_) && flag)
					{
						return null;
					}
					return GClass275.ParseEnum(type_, this.RecoveredType03732637, string_, !this.GetFlag2636_3311());
				}
				else if (gclass86_0.GetTokenType() == GEnum108.Integer)
				{
					if (!this.GetFlag2636_3311())
					{
						throw GException3.Method1687(gclass86_0, "Integer value {0} is not allowed.".Method6825(CultureInfo.InvariantCulture, gclass86_0.GetValue()));
					}
					return GClass111.Method1501(gclass86_0.GetValue(), CultureInfo.InvariantCulture, type_);
				}
			}
			catch (Exception exception_)
			{
				throw GException3.Method1687(gclass86_0, "Error converting value {0} to type '{1}'.".Method6825(CultureInfo.InvariantCulture, GClass221.Method11630(gclass86_0.GetValue()), type_0), exception_);
			}
			throw GException3.Method1687(gclass86_0, "Unexpected token {0} when parsing enum.".Method6825(CultureInfo.InvariantCulture, gclass86_0.GetTokenType()));
		}
		if (!GClass279.IsNullableType(type_0))
		{
			throw GException3.Method1687(gclass86_0, "Cannot convert null value to {0}.".Method6825(CultureInfo.InvariantCulture, type_0));
		}
		return null;
	}

	// Token: 0x06000557 RID: 1367 RVA: 0x0000925C File Offset: 0x0000745C
	public override bool CanConvert(Type type_0)
	{
		return (GClass279.IsNullableType(type_0) ? Nullable.GetUnderlyingType(type_0) : type_0).Method6709();
	}

	// Token: 0x04000415 RID: 1045
	[GAttribute17(2)]
	private GClass254 jsonNamingStrategyBase2;

	// Token: 0x04000416 RID: 1046
	private bool flag2 = true;
}
