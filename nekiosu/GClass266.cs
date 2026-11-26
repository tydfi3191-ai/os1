using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;

// Token: 0x020001F0 RID: 496
[GAttribute17(0)]
[ComVisible(false)]
[GAttribute18(2)]
public sealed class GClass266 : GClass263
{
	// Token: 0x170000CF RID: 207
	// (get) Token: 0x06000FB6 RID: 4022 RVA: 0x000105F9 File Offset: 0x0000E7F9
	// (set) Token: 0x06000FB7 RID: 4023 RVA: 0x00010601 File Offset: 0x0000E801
	[GAttribute17(new byte[]
	{
		2,
		1,
		1
	})]
	public Func<string, string> Func4189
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

	// Token: 0x170000D0 RID: 208
	// (get) Token: 0x06000FB8 RID: 4024 RVA: 0x0001060A File Offset: 0x0000E80A
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	internal GDelegate46<object> RecoveredType10454190
	{
		[return: GAttribute17(new byte[]
		{
			2,
			1
		})]
		get
		{
			if (this._recoveredType10454187 == null && this.constructorInfo != null)
			{
				this._recoveredType10454187 = GClass259.GetReflectionDelegateFactory().Method9974(this.constructorInfo);
			}
			return this._recoveredType10454187;
		}
	}

	// Token: 0x170000D1 RID: 209
	// (get) Token: 0x06000FB9 RID: 4025 RVA: 0x0001063E File Offset: 0x0000E83E
	// (set) Token: 0x06000FBA RID: 4026 RVA: 0x00010646 File Offset: 0x0000E846
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	public GDelegate46<object> RecoveredType10454191
	{
		[return: GAttribute17(new byte[]
		{
			2,
			1
		})]
		get
		{
			return this._recoveredType10454186;
		}
		[param: GAttribute17(new byte[]
		{
			2,
			1
		})]
		set
		{
			this._recoveredType10454186 = value;
		}
	}

	// Token: 0x06000FBB RID: 4027 RVA: 0x00064A80 File Offset: 0x00062C80
	[GAttribute18(1)]
	public GClass266(Type type_0) : base(type_0)
	{
		this._recoveredType17440783 = (GEnum44)5;
		Type type;
		Type type2;
		if (GClass279.Method3895(this.nonNullableUnderlyingType, typeof(IDictionary<, >), out this.type10))
		{
			type = this.type10.GetGenericArguments()[0];
			type2 = this.type10.GetGenericArguments()[1];
			if (GClass279.IsGenericTypeOf(this.nonNullableUnderlyingType, typeof(IDictionary<, >)))
			{
				base.SetCreatedType(typeof(Dictionary<, >).MakeGenericType(new Type[]
				{
					type,
					type2
				}));
			}
			else if (this.nonNullableUnderlyingType.Method6705() && this.nonNullableUnderlyingType.GetGenericTypeDefinition().FullName == "System.Collections.Concurrent.ConcurrentDictionary`2")
			{
				this.flag9 = true;
			}
		}
		else
		{
			GClass279.GetDictionaryKeyValueTypes(this.nonNullableUnderlyingType, out type, out type2);
			if (this.nonNullableUnderlyingType == typeof(IDictionary))
			{
				base.SetCreatedType(typeof(Dictionary<object, object>));
			}
		}
		if (type != null && type2 != null)
		{
			this.constructorInfo = GClass131.Method3168(base.GetCreatedType(), typeof(KeyValuePair<, >).MakeGenericType(new Type[]
			{
				type,
				type2
			}), typeof(IDictionary<, >).MakeGenericType(new Type[]
			{
				type,
				type2
			}));
			if (!this.Method5372() && this.nonNullableUnderlyingType.Name == "FSharpMap`2")
			{
				GClass144.Method4454(this.nonNullableUnderlyingType.Method6708());
				this._recoveredType10454187 = GClass144.GetRecoveredType07893454_4445().Method4458(type, type2);
			}
		}
		if (!typeof(IDictionary).IsAssignableFrom(base.GetCreatedType()))
		{
			this.flag9 = true;
		}
		this.type8 = type;
		this.type9 = type2;
		Type createdType;
		GDelegate46<object> recoveredType;
		if (this.GetType4177_5365() != null && this.GetType4178_5366() != null && GClass326.Method7897(this.nonNullableUnderlyingType, this.GetType4177_5365(), this.GetType4178_5366(), out createdType, out recoveredType))
		{
			base.SetCreatedType(createdType);
			this._recoveredType10454187 = recoveredType;
			this.flag5 = true;
		}
	}

	// Token: 0x06000FBC RID: 4028 RVA: 0x0001064F File Offset: 0x0000E84F
	public Type GetType4177_5365()
	{
		return this.type8;
	}

	// Token: 0x06000FBD RID: 4029 RVA: 0x00010657 File Offset: 0x0000E857
	public Type GetType4178_5366()
	{
		return this.type9;
	}

	// Token: 0x06000FBE RID: 4030 RVA: 0x0001065F File Offset: 0x0000E85F
	internal GClass262 GetRecoveredType02514179_5367()
	{
		return this.serializerContractBase2;
	}

	// Token: 0x06000FBF RID: 4031 RVA: 0x00010667 File Offset: 0x0000E867
	internal void SetRecoveredType02514179_5368(GClass262 gclass262_0)
	{
		this.serializerContractBase2 = gclass262_0;
	}

	// Token: 0x06000FC0 RID: 4032 RVA: 0x00010670 File Offset: 0x0000E870
	internal bool GetFlag4184_5369()
	{
		return this.flag9;
	}

	// Token: 0x06000FC1 RID: 4033 RVA: 0x00010678 File Offset: 0x0000E878
	public bool GetFlag4188_5370()
	{
		return this.flag10;
	}

	// Token: 0x06000FC2 RID: 4034 RVA: 0x00010680 File Offset: 0x0000E880
	public void SetFlag4188_5371(bool bool_0)
	{
		this.flag10 = bool_0;
	}

	// Token: 0x06000FC3 RID: 4035 RVA: 0x00010689 File Offset: 0x0000E889
	internal bool Method5372()
	{
		return this.GetFlag4188_5370() || this._recoveredType10454187 != null || this.constructorInfo != null;
	}

	// Token: 0x06000FC4 RID: 4036 RVA: 0x00064C9C File Offset: 0x00062E9C
	[GAttribute18(1)]
	internal GInterface8 Method5373(object object_0)
	{
		if (this._recoveredType10454182 == null)
		{
			this.type11 = typeof(GClass204<, >).MakeGenericType(new Type[]
			{
				this.GetType4177_5365(),
				this.GetType4178_5366()
			});
			ConstructorInfo constructor = this.type11.GetConstructor(new Type[]
			{
				this.type10
			});
			this._recoveredType10454182 = GClass259.GetReflectionDelegateFactory().Method9974(constructor);
		}
		return (GInterface8)this._recoveredType10454182(new object[]
		{
			object_0
		});
	}

	// Token: 0x06000FC5 RID: 4037 RVA: 0x00064D24 File Offset: 0x00062F24
	[GAttribute18(1)]
	internal IDictionary Method5374()
	{
		if (this.func3 == null)
		{
			Type type_ = typeof(Dictionary<, >).MakeGenericType(new Type[]
			{
				this.GetType4177_5365() ?? typeof(object),
				this.GetType4178_5366() ?? typeof(object)
			});
			this.func3 = GClass259.GetReflectionDelegateFactory().Method9977<object>(type_);
		}
		return (IDictionary)this.func3();
	}

	// Token: 0x0400079B RID: 1947
	[GAttribute17(new byte[]
	{
		2,
		1,
		1
	})]
	private Func<string, string> func2;

	// Token: 0x0400079C RID: 1948
	private readonly Type type8;

	// Token: 0x0400079D RID: 1949
	private readonly Type type9;

	// Token: 0x0400079E RID: 1950
	private GClass262 serializerContractBase2;

	// Token: 0x0400079F RID: 1951
	private readonly Type type10;

	// Token: 0x040007A0 RID: 1952
	private Type type11;

	// Token: 0x040007A1 RID: 1953
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	private GDelegate46<object> _recoveredType10454182;

	// Token: 0x040007A2 RID: 1954
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	private Func<object> func3;

	// Token: 0x040007A3 RID: 1955
	private readonly bool flag9;

	// Token: 0x040007A4 RID: 1956
	private readonly ConstructorInfo constructorInfo;

	// Token: 0x040007A5 RID: 1957
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	private GDelegate46<object> _recoveredType10454186;

	// Token: 0x040007A6 RID: 1958
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	private GDelegate46<object> _recoveredType10454187;

	// Token: 0x040007A7 RID: 1959
	private bool flag10;
}
