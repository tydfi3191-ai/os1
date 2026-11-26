using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;

// Token: 0x020001F3 RID: 499
[GAttribute17(0)]
[ComVisible(false)]
[GAttribute18(2)]
public sealed class GClass268 : GClass263
{
	// Token: 0x170000D3 RID: 211
	// (get) Token: 0x06000FCD RID: 4045 RVA: 0x000106E3 File Offset: 0x0000E8E3
	[GAttribute17(1)]
	public GClass199 RecoveredType17666960
	{
		[GAttribute18(1)]
		get
		{
			return this._recoveredType17666950;
		}
	}

	// Token: 0x170000D4 RID: 212
	// (get) Token: 0x06000FCE RID: 4046 RVA: 0x000106EB File Offset: 0x0000E8EB
	[GAttribute17(1)]
	public GClass199 RecoveredType17666961
	{
		[GAttribute18(1)]
		get
		{
			if (this._recoveredType17666958 == null)
			{
				this._recoveredType17666958 = new GClass199(base.GetUnderlyingType());
			}
			return this._recoveredType17666958;
		}
	}

	// Token: 0x170000D5 RID: 213
	// (get) Token: 0x06000FCF RID: 4047 RVA: 0x0001070C File Offset: 0x0000E90C
	// (set) Token: 0x06000FD0 RID: 4048 RVA: 0x00010714 File Offset: 0x0000E914
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	public GDelegate46<object> RecoveredType10456962
	{
		[return: GAttribute17(new byte[]
		{
			2,
			1
		})]
		get
		{
			return this._recoveredType10456956;
		}
		[param: GAttribute17(new byte[]
		{
			2,
			1
		})]
		set
		{
			this._recoveredType10456956 = value;
		}
	}

	// Token: 0x170000D6 RID: 214
	// (get) Token: 0x06000FD1 RID: 4049 RVA: 0x0001071D File Offset: 0x0000E91D
	// (set) Token: 0x06000FD2 RID: 4050 RVA: 0x00010725 File Offset: 0x0000E925
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	internal GDelegate46<object> RecoveredType10456963
	{
		[return: GAttribute17(new byte[]
		{
			2,
			1
		})]
		get
		{
			return this._recoveredType10456957;
		}
		[param: GAttribute17(new byte[]
		{
			2,
			1
		})]
		set
		{
			this._recoveredType10456957 = value;
		}
	}

	// Token: 0x170000D7 RID: 215
	// (get) Token: 0x06000FD3 RID: 4051 RVA: 0x0001072E File Offset: 0x0000E92E
	// (set) Token: 0x06000FD4 RID: 4052 RVA: 0x00010736 File Offset: 0x0000E936
	[GAttribute17(new byte[]
	{
		2,
		1,
		1
	})]
	public Func<string, string> Func6964
	{
		[return: GAttribute17(new byte[]
		{
			2,
			1,
			1
		})]
		get
		{
			return this.func2;
		}
		[param: GAttribute17(new byte[]
		{
			2,
			1,
			1
		})]
		set
		{
			this.func2 = value;
		}
	}

	// Token: 0x06000FD5 RID: 4053 RVA: 0x0001073F File Offset: 0x0000E93F
	[GAttribute18(1)]
	public GClass268(Type type_0) : base(type_0)
	{
		this._recoveredType17440783 = (GEnum44)1;
		this._recoveredType17666950 = new GClass199(base.GetUnderlyingType());
	}

	// Token: 0x06000FD6 RID: 4054 RVA: 0x00010760 File Offset: 0x0000E960
	public GEnum46 GetRecoveredType19326946_8947()
	{
		return this._recoveredType19326946;
	}

	// Token: 0x06000FD7 RID: 4055 RVA: 0x00010768 File Offset: 0x0000E968
	public void SetRecoveredType19326946_8948(GEnum46 genum46_0)
	{
		this._recoveredType19326946 = genum46_0;
	}

	// Token: 0x06000FD8 RID: 4056 RVA: 0x00010771 File Offset: 0x0000E971
	public GEnum35? GetNullable6947_8949()
	{
		return this.nullable6;
	}

	// Token: 0x06000FD9 RID: 4057 RVA: 0x00010779 File Offset: 0x0000E979
	public void SetNullable6947_8950(GEnum35? nullable_0)
	{
		this.nullable6 = nullable_0;
	}

	// Token: 0x06000FDA RID: 4058 RVA: 0x00010782 File Offset: 0x0000E982
	public GEnum27? GetNullable6948_8951()
	{
		return this.nullable7;
	}

	// Token: 0x06000FDB RID: 4059 RVA: 0x0001078A File Offset: 0x0000E98A
	public void SetNullable6948_8952(GEnum27? nullable_0)
	{
		this.nullable7 = nullable_0;
	}

	// Token: 0x06000FDC RID: 4060 RVA: 0x00010793 File Offset: 0x0000E993
	public GEnum24? GetNullable6949_8953()
	{
		return this.nullable8;
	}

	// Token: 0x06000FDD RID: 4061 RVA: 0x0001079B File Offset: 0x0000E99B
	public void SetNullable6949_8954(GEnum24? nullable_0)
	{
		this.nullable8 = nullable_0;
	}

	// Token: 0x06000FDE RID: 4062 RVA: 0x000107A4 File Offset: 0x0000E9A4
	public GDelegate47 GetRecoveredType12256951_8955()
	{
		return this._recoveredType12256951;
	}

	// Token: 0x06000FDF RID: 4063 RVA: 0x000107AC File Offset: 0x0000E9AC
	public void SetRecoveredType12256951_8956(GDelegate47 gdelegate47_0)
	{
		this._recoveredType12256951 = gdelegate47_0;
	}

	// Token: 0x06000FE0 RID: 4064 RVA: 0x000107B5 File Offset: 0x0000E9B5
	public GDelegate1 GetRecoveredType11756952_8957()
	{
		return this._recoveredType11756952;
	}

	// Token: 0x06000FE1 RID: 4065 RVA: 0x000107BD File Offset: 0x0000E9BD
	public void SetRecoveredType11756952_8958(GDelegate1 gdelegate1_0)
	{
		this._recoveredType11756952 = gdelegate1_0;
	}

	// Token: 0x06000FE2 RID: 4066 RVA: 0x000107C6 File Offset: 0x0000E9C6
	public Type GetType6959_8959()
	{
		return this.type2;
	}

	// Token: 0x06000FE3 RID: 4067 RVA: 0x000107CE File Offset: 0x0000E9CE
	public void Method8960(Type type_0)
	{
		this.type2 = type_0;
		this.flag = (type_0 != null && typeof(GClass495).IsAssignableFrom(type_0));
	}

	// Token: 0x06000FE4 RID: 4068 RVA: 0x00064DA0 File Offset: 0x00062FA0
	internal bool Method8961()
	{
		if (this.nullable9 == null)
		{
			this.nullable9 = new bool?(false);
			if (this.GetNullable6948_8951().GetValueOrDefault() != (GEnum27)0)
			{
				this.nullable9 = new bool?(true);
			}
			else
			{
				foreach (GClass200 gclass in this.RecoveredType17666960)
				{
					if (gclass.Method9908() == (GEnum27)0)
					{
						uint? num = (uint)(gclass.GetNullable7776_9915() & (GEnum17)2);
						if (!(num.GetValueOrDefault() == 2U & num != null))
						{
							continue;
						}
					}
					this.nullable9 = new bool?(true);
					break;
				}
			}
		}
		return this.nullable9.GetValueOrDefault();
	}

	// Token: 0x06000FE5 RID: 4069 RVA: 0x000107F9 File Offset: 0x0000E9F9
	[SecuritySafeCritical]
	[GAttribute18(1)]
	internal object Method8962()
	{
		if (!GClass259.IsFullyTrusted())
		{
			throw new GException0("Insufficient permissions. Creating an uninitialized '{0}' type requires full trust.".Method6825(CultureInfo.InvariantCulture, this.nonNullableUnderlyingType));
		}
		return FormatterServices.GetUninitializedObject(this.nonNullableUnderlyingType);
	}

	// Token: 0x040007A9 RID: 1961
	private GEnum46 _recoveredType19326946;

	// Token: 0x040007AA RID: 1962
	private GEnum35? nullable6;

	// Token: 0x040007AB RID: 1963
	private GEnum27? nullable7;

	// Token: 0x040007AC RID: 1964
	private GEnum24? nullable8;

	// Token: 0x040007AD RID: 1965
	[GAttribute17(1)]
	private readonly GClass199 _recoveredType17666950;

	// Token: 0x040007AE RID: 1966
	private GDelegate47 _recoveredType12256951;

	// Token: 0x040007AF RID: 1967
	private GDelegate1 _recoveredType11756952;

	// Token: 0x040007B0 RID: 1968
	[GAttribute17(new byte[]
	{
		2,
		1,
		1
	})]
	private Func<string, string> func2;

	// Token: 0x040007B1 RID: 1969
	internal bool flag;

	// Token: 0x040007B2 RID: 1970
	private bool? nullable9;

	// Token: 0x040007B3 RID: 1971
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	private GDelegate46<object> _recoveredType10456956;

	// Token: 0x040007B4 RID: 1972
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	private GDelegate46<object> _recoveredType10456957;

	// Token: 0x040007B5 RID: 1973
	private GClass199 _recoveredType17666958;

	// Token: 0x040007B6 RID: 1974
	private Type type2;
}
