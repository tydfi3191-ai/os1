using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

// Token: 0x0200013F RID: 319
[GAttribute17(0)]
[GAttribute18(1)]
public sealed class GClass144
{
	// Token: 0x1700008C RID: 140
	// (get) Token: 0x06000AFF RID: 2815 RVA: 0x0000D3D7 File Offset: 0x0000B5D7
	// (set) Token: 0x06000B00 RID: 2816 RVA: 0x0000D3DF File Offset: 0x0000B5DF
	[GAttribute17(new byte[]
	{
		1,
		2,
		1
	})]
	public GDelegate44<object, object> RecoveredType06223467
	{
		[return: GAttribute17(new byte[]
		{
			1,
			2,
			1
		})]
		get
		{
			return this._recoveredType06223458;
		}
		[param: GAttribute17(new byte[]
		{
			1,
			2,
			1
		})]
		private set
		{
			this._recoveredType06223458 = value;
		}
	}

	// Token: 0x1700008D RID: 141
	// (get) Token: 0x06000B01 RID: 2817 RVA: 0x0000D3E8 File Offset: 0x0000B5E8
	// (set) Token: 0x06000B02 RID: 2818 RVA: 0x0000D3F0 File Offset: 0x0000B5F0
	[GAttribute17(new byte[]
	{
		1,
		2,
		1
	})]
	public GDelegate44<object, object> RecoveredType06223468
	{
		[return: GAttribute17(new byte[]
		{
			1,
			2,
			1
		})]
		get
		{
			return this._recoveredType06223459;
		}
		[param: GAttribute17(new byte[]
		{
			1,
			2,
			1
		})]
		private set
		{
			this._recoveredType06223459 = value;
		}
	}

	// Token: 0x1700008E RID: 142
	// (get) Token: 0x06000B03 RID: 2819 RVA: 0x0000D3F9 File Offset: 0x0000B5F9
	// (set) Token: 0x06000B04 RID: 2820 RVA: 0x0000D401 File Offset: 0x0000B601
	[GAttribute17(new byte[]
	{
		1,
		2,
		1
	})]
	public GDelegate44<object, object> RecoveredType06223469
	{
		[return: GAttribute17(new byte[]
		{
			1,
			2,
			1
		})]
		get
		{
			return this._recoveredType06223460;
		}
		[param: GAttribute17(new byte[]
		{
			1,
			2,
			1
		})]
		private set
		{
			this._recoveredType06223460 = value;
		}
	}

	// Token: 0x1700008F RID: 143
	// (get) Token: 0x06000B05 RID: 2821 RVA: 0x0000D40A File Offset: 0x0000B60A
	// (set) Token: 0x06000B06 RID: 2822 RVA: 0x0000D412 File Offset: 0x0000B612
	[GAttribute17(new byte[]
	{
		1,
		2,
		1
	})]
	public GDelegate44<object, object> RecoveredType06223470
	{
		[return: GAttribute17(new byte[]
		{
			1,
			2,
			1
		})]
		get
		{
			return this._recoveredType06223461;
		}
		[param: GAttribute17(new byte[]
		{
			1,
			2,
			1
		})]
		private set
		{
			this._recoveredType06223461 = value;
		}
	}

	// Token: 0x17000090 RID: 144
	// (get) Token: 0x06000B07 RID: 2823 RVA: 0x0000D41B File Offset: 0x0000B61B
	// (set) Token: 0x06000B08 RID: 2824 RVA: 0x0000D423 File Offset: 0x0000B623
	[GAttribute17(new byte[]
	{
		1,
		2,
		1
	})]
	public GDelegate44<object, object> RecoveredType06223471
	{
		[return: GAttribute17(new byte[]
		{
			1,
			2,
			1
		})]
		get
		{
			return this._recoveredType06223462;
		}
		[param: GAttribute17(new byte[]
		{
			1,
			2,
			1
		})]
		private set
		{
			this._recoveredType06223462 = value;
		}
	}

	// Token: 0x17000091 RID: 145
	// (get) Token: 0x06000B09 RID: 2825 RVA: 0x0000D42C File Offset: 0x0000B62C
	// (set) Token: 0x06000B0A RID: 2826 RVA: 0x0000D434 File Offset: 0x0000B634
	[GAttribute17(new byte[]
	{
		1,
		1,
		2
	})]
	public GDelegate44<object, object> RecoveredType06223472
	{
		[return: GAttribute17(new byte[]
		{
			1,
			1,
			2
		})]
		get
		{
			return this._recoveredType06223466;
		}
		[param: GAttribute17(new byte[]
		{
			1,
			1,
			2
		})]
		private set
		{
			this._recoveredType06223466 = value;
		}
	}

	// Token: 0x06000B0B RID: 2827 RVA: 0x0005B474 File Offset: 0x00059674
	private GClass144(Assembly assembly_0)
	{
		this.SetAssembly3457_4447(assembly_0);
		Type type = assembly_0.GetType("Microsoft.FSharp.Reflection.FSharpType");
		MethodInfo methodBase_ = GClass144.Method4455(type, "IsUnion", BindingFlags.Static | BindingFlags.Public);
		this.RecoveredType06223467 = GClass259.GetReflectionDelegateFactory().Method9975<object>(methodBase_);
		MethodInfo methodBase_2 = GClass144.Method4455(type, "GetUnionCases", BindingFlags.Static | BindingFlags.Public);
		this.RecoveredType06223468 = GClass259.GetReflectionDelegateFactory().Method9975<object>(methodBase_2);
		Type type2 = assembly_0.GetType("Microsoft.FSharp.Reflection.FSharpValue");
		this.RecoveredType06223469 = GClass144.Method4456(type2, "PreComputeUnionTagReader");
		this.RecoveredType06223470 = GClass144.Method4456(type2, "PreComputeUnionReader");
		this.RecoveredType06223471 = GClass144.Method4456(type2, "PreComputeUnionConstructor");
		Type type3 = assembly_0.GetType("Microsoft.FSharp.Reflection.UnionCaseInfo");
		this.SetFunc3464_4451(GClass259.GetReflectionDelegateFactory().Method99792<object>(type3.GetProperty("Name")));
		this.SetFunc3465_4453(GClass259.GetReflectionDelegateFactory().Method99792<object>(type3.GetProperty("Tag")));
		this.SetFunc3463_4449(GClass259.GetReflectionDelegateFactory().Method99792<object>(type3.GetProperty("DeclaringType")));
		this.RecoveredType06223472 = GClass259.GetReflectionDelegateFactory().Method9975<object>(type3.GetMethod("GetFields"));
		Type type4 = assembly_0.GetType("Microsoft.FSharp.Collections.ListModule");
		this.methodInfo3 = type4.GetMethod("OfSeq");
		this.type5 = assembly_0.GetType("Microsoft.FSharp.Collections.FSharpMap`2");
	}

	// Token: 0x06000B0C RID: 2828 RVA: 0x0000D43D File Offset: 0x0000B63D
	public static GClass144 GetRecoveredType07893454_4445()
	{
		return GClass144._recoveredType07893454;
	}

	// Token: 0x06000B0D RID: 2829 RVA: 0x0000D444 File Offset: 0x0000B644
	public Assembly GetAssembly3457_4446()
	{
		return this.assembly2;
	}

	// Token: 0x06000B0E RID: 2830 RVA: 0x0000D44C File Offset: 0x0000B64C
	private void SetAssembly3457_4447(Assembly assembly_0)
	{
		this.assembly2 = assembly_0;
	}

	// Token: 0x06000B0F RID: 2831 RVA: 0x0000D455 File Offset: 0x0000B655
	public Func<object, object> GetFunc3463_4448()
	{
		return this.func2;
	}

	// Token: 0x06000B10 RID: 2832 RVA: 0x0000D45D File Offset: 0x0000B65D
	private void SetFunc3463_4449(Func<object, object> func_0)
	{
		this.func2 = func_0;
	}

	// Token: 0x06000B11 RID: 2833 RVA: 0x0000D466 File Offset: 0x0000B666
	public Func<object, object> GetFunc3464_4450()
	{
		return this.func3;
	}

	// Token: 0x06000B12 RID: 2834 RVA: 0x0000D46E File Offset: 0x0000B66E
	private void SetFunc3464_4451(Func<object, object> func_0)
	{
		this.func3 = func_0;
	}

	// Token: 0x06000B13 RID: 2835 RVA: 0x0000D477 File Offset: 0x0000B677
	public Func<object, object> GetFunc3465_4452()
	{
		return this.func4;
	}

	// Token: 0x06000B14 RID: 2836 RVA: 0x0000D47F File Offset: 0x0000B67F
	private void SetFunc3465_4453(Func<object, object> func_0)
	{
		this.func4 = func_0;
	}

	// Token: 0x06000B15 RID: 2837 RVA: 0x0005B5C0 File Offset: 0x000597C0
	public static void Method4454(Assembly assembly_0)
	{
		if (GClass144._recoveredType07893454 != null)
		{
			return;
		}
		object obj = GClass144.value2;
		lock (obj)
		{
			if (GClass144._recoveredType07893454 == null)
			{
				GClass144._recoveredType07893454 = new GClass144(assembly_0);
			}
		}
	}

	// Token: 0x06000B16 RID: 2838 RVA: 0x0005B614 File Offset: 0x00059814
	private static MethodInfo Method4455(Type type_0, string string_0, BindingFlags bindingFlags_0)
	{
		MethodInfo method = type_0.GetMethod(string_0, bindingFlags_0);
		if (method == null && (bindingFlags_0 & BindingFlags.NonPublic) != BindingFlags.NonPublic)
		{
			method = type_0.GetMethod(string_0, bindingFlags_0 | BindingFlags.NonPublic);
		}
		return method;
	}

	// Token: 0x06000B17 RID: 2839 RVA: 0x0005B648 File Offset: 0x00059848
	[return: GAttribute17(new byte[]
	{
		1,
		2,
		1
	})]
	private static GDelegate44<object, object> Method4456(Type type_0, string string_0)
	{
		GClass144.GClass145 gclass = new GClass144.GClass145();
		MethodInfo methodInfo = GClass144.Method4455(type_0, string_0, BindingFlags.Static | BindingFlags.Public);
		MethodInfo method = methodInfo.ReturnType.GetMethod("Invoke", BindingFlags.Instance | BindingFlags.Public);
		gclass._recoveredType06223448 = GClass259.GetReflectionDelegateFactory().Method9975<object>(methodInfo);
		gclass._recoveredType06223449 = GClass259.GetReflectionDelegateFactory().Method9975<object>(method);
		return new GDelegate44<object, object>(gclass.Method4442);
	}

	// Token: 0x06000B18 RID: 2840 RVA: 0x0005B6A4 File Offset: 0x000598A4
	public GDelegate46<object> Method4457(Type type_0)
	{
		MethodInfo methodBase_ = this.methodInfo3.MakeGenericMethod(new Type[]
		{
			type_0
		});
		return GClass259.GetReflectionDelegateFactory().Method9974(methodBase_);
	}

	// Token: 0x06000B19 RID: 2841 RVA: 0x0000D488 File Offset: 0x0000B688
	public GDelegate46<object> Method4458(Type type_0, Type type_1)
	{
		return (GDelegate46<object>)typeof(GClass144).GetMethod("Method4459", BindingFlags.Instance | BindingFlags.Public).MakeGenericMethod(new Type[]
		{
			type_0,
			type_1
		}).Invoke(this, null);
	}

	// Token: 0x06000B1A RID: 2842 RVA: 0x0005B6D4 File Offset: 0x000598D4
	[GAttribute18(2)]
	[return: GAttribute17(1)]
	public GDelegate46<object> Method4459<TKey, TValue>()
	{
		GClass144.GClass146<TKey, TValue> gclass = new GClass144.GClass146<TKey, TValue>();
		ConstructorInfo constructor = this.type5.MakeGenericType(new Type[]
		{
			typeof(TKey),
			typeof(TValue)
		}).GetConstructor(new Type[]
		{
			typeof(IEnumerable<Tuple<TKey, TValue>>)
		});
		gclass._recoveredType10453450 = GClass259.GetReflectionDelegateFactory().Method9974(constructor);
		return new GDelegate46<object>(gclass.Method4443);
	}

	// Token: 0x0400056B RID: 1387
	private static readonly object value2 = new object();

	// Token: 0x0400056C RID: 1388
	[GAttribute17(2)]
	private static GClass144 _recoveredType07893454;

	// Token: 0x0400056D RID: 1389
	private MethodInfo methodInfo3;

	// Token: 0x0400056E RID: 1390
	private Type type5;

	// Token: 0x0400056F RID: 1391
	private Assembly assembly2;

	// Token: 0x04000570 RID: 1392
	[GAttribute17(new byte[]
	{
		1,
		2,
		1
	})]
	private GDelegate44<object, object> _recoveredType06223458;

	// Token: 0x04000571 RID: 1393
	[GAttribute17(new byte[]
	{
		1,
		2,
		1
	})]
	private GDelegate44<object, object> _recoveredType06223459;

	// Token: 0x04000572 RID: 1394
	[GAttribute17(new byte[]
	{
		1,
		2,
		1
	})]
	private GDelegate44<object, object> _recoveredType06223460;

	// Token: 0x04000573 RID: 1395
	[GAttribute17(new byte[]
	{
		1,
		2,
		1
	})]
	private GDelegate44<object, object> _recoveredType06223461;

	// Token: 0x04000574 RID: 1396
	[GAttribute17(new byte[]
	{
		1,
		2,
		1
	})]
	private GDelegate44<object, object> _recoveredType06223462;

	// Token: 0x04000575 RID: 1397
	private Func<object, object> func2;

	// Token: 0x04000576 RID: 1398
	private Func<object, object> func3;

	// Token: 0x04000577 RID: 1399
	private Func<object, object> func4;

	// Token: 0x04000578 RID: 1400
	[GAttribute17(new byte[]
	{
		1,
		1,
		2
	})]
	private GDelegate44<object, object> _recoveredType06223466;

	// Token: 0x02000140 RID: 320
	public sealed class GClass145
	{
		// Token: 0x06000B1C RID: 2844 RVA: 0x0000D4CB File Offset: 0x0000B6CB
		internal object Method4442([GAttribute17(2)] object object_0, [GAttribute17(new byte[]
		{
			1,
			2
		})] object[] object_1)
		{
			return new GClass170(this._recoveredType06223448(object_0, object_1), this._recoveredType06223449);
		}

		// Token: 0x04000579 RID: 1401
		[GAttribute17(new byte[]
		{
			0,
			2,
			2
		})]
		public GDelegate44<object, object> _recoveredType06223448;

		// Token: 0x0400057A RID: 1402
		[GAttribute17(new byte[]
		{
			0,
			2,
			1
		})]
		public GDelegate44<object, object> _recoveredType06223449;
	}

	// Token: 0x02000141 RID: 321
	public sealed class GClass146<TItem, TItem2>
	{
		// Token: 0x06000B1E RID: 2846 RVA: 0x0005B748 File Offset: 0x00059948
		internal object Method4443([GAttribute17(new byte[]
		{
			1,
			2
		})] object[] object_0)
		{
			IEnumerable<Tuple<TItem, TItem2>> enumerable = ((IEnumerable<KeyValuePair<TItem, TItem2>>)object_0[0]).Select(new Func<KeyValuePair<TItem, TItem2>, Tuple<TItem, TItem2>>(GClass144.GClass147<TItem, TItem2>._recoveredType07923451.Method4444));
			return this._recoveredType10453450(new object[]
			{
				enumerable
			});
		}

		// Token: 0x0400057B RID: 1403
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		public GDelegate46<object> _recoveredType10453450;
	}

	// Token: 0x02000142 RID: 322
	[Serializable]
	public sealed class GClass147<TItem, TItem2>
	{
		// Token: 0x06000B20 RID: 2848 RVA: 0x0000D4E5 File Offset: 0x0000B6E5
		[GAttribute18(0)]
		internal Tuple<TItem, TItem2> Method4444(KeyValuePair<TItem, TItem2> keyValuePair_0)
		{
			return new Tuple<TItem, TItem2>(keyValuePair_0.Key, keyValuePair_0.Value);
		}

		// Token: 0x0400057C RID: 1404
		[GAttribute17(0)]
		public static readonly GClass144.GClass147<TItem, TItem2> _recoveredType07923451 = new GClass144.GClass147<TItem, TItem2>();

		// Token: 0x0400057D RID: 1405
		[GAttribute17(0)]
		public static Func<KeyValuePair<TItem, TItem2>, Tuple<TItem, TItem2>> _func3452;
	}
}
