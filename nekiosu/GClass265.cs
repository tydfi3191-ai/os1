using System;
using System.Dynamic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// Token: 0x020001EE RID: 494
[ComVisible(false)]
[GAttribute17(0)]
[GAttribute18(1)]
public sealed class GClass265 : GClass263
{
	// Token: 0x170000CE RID: 206
	// (get) Token: 0x06000FAE RID: 4014 RVA: 0x0001059E File Offset: 0x0000E79E
	// (set) Token: 0x06000FAF RID: 4015 RVA: 0x000105A6 File Offset: 0x0000E7A6
	[GAttribute17(new byte[]
	{
		2,
		1,
		1
	})]
	public Func<string, string> Func1574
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

	// Token: 0x06000FB0 RID: 4016 RVA: 0x00064984 File Offset: 0x00062B84
	public GClass265(Type type_0)
	{
		Func<string, CallSite<Func<CallSite, object, object>>> func_;
		if ((func_ = GClass265.<>O.<0>__Method2299) == null)
		{
			func_ = (GClass265.<>O.<0>__Method2299 = new Func<string, CallSite<Func<CallSite, object, object>>>(GClass265.Method2299));
		}
		this._recoveredType08381572 = new GClass151<string, CallSite<Func<CallSite, object, object>>>(func_);
		Func<string, CallSite<Func<CallSite, object, object, object>>> func_2;
		if ((func_2 = GClass265.<>O.<1>__Method2300) == null)
		{
			func_2 = (GClass265.<>O.<1>__Method2300 = new Func<string, CallSite<Func<CallSite, object, object, object>>>(GClass265.Method2300));
		}
		this._recoveredType08381573 = new GClass151<string, CallSite<Func<CallSite, object, object, object>>>(func_2);
		base..ctor(type_0);
		this._recoveredType17440783 = (GEnum44)6;
		this._recoveredType17661570 = new GClass199(base.GetUnderlyingType());
	}

	// Token: 0x06000FB1 RID: 4017 RVA: 0x000105AF File Offset: 0x0000E7AF
	public GClass199 GetRecoveredType17661570_2298()
	{
		return this._recoveredType17661570;
	}

	// Token: 0x06000FB2 RID: 4018 RVA: 0x000105B7 File Offset: 0x0000E7B7
	private static CallSite<Func<CallSite, object, object>> Method2299(string string_0)
	{
		return CallSite<Func<CallSite, object, object>>.Create(new GClass335((GetMemberBinder)GClass331.GClass332.CreateGetMemberBinder(string_0, typeof(GClass331))));
	}

	// Token: 0x06000FB3 RID: 4019 RVA: 0x000105D8 File Offset: 0x0000E7D8
	[return: GAttribute17(new byte[]
	{
		1,
		1,
		1,
		1,
		2,
		1
	})]
	private static CallSite<Func<CallSite, object, object, object>> Method2300(string string_0)
	{
		return CallSite<Func<CallSite, object, object, object>>.Create(new GClass333((SetMemberBinder)GClass331.GClass332.CreateSetMemberBinder(string_0, typeof(GClass331))));
	}

	// Token: 0x06000FB4 RID: 4020 RVA: 0x000649FC File Offset: 0x00062BFC
	internal bool Method2301(IDynamicMetaObjectProvider idynamicMetaObjectProvider_0, string string_0, [GAttribute17(2)] out object object_0)
	{
		GClass228.Method12216(idynamicMetaObjectProvider_0, "dynamicProvider");
		CallSite<Func<CallSite, object, object>> callSite = this._recoveredType08381572.Method4701(string_0);
		object obj = callSite.Target(callSite, idynamicMetaObjectProvider_0);
		if (obj != GClass334.value)
		{
			object_0 = obj;
			return true;
		}
		object_0 = null;
		return false;
	}

	// Token: 0x06000FB5 RID: 4021 RVA: 0x00064A40 File Offset: 0x00062C40
	internal bool Method2302(IDynamicMetaObjectProvider idynamicMetaObjectProvider_0, string string_0, [GAttribute17(2)] object object_0)
	{
		GClass228.Method12216(idynamicMetaObjectProvider_0, "dynamicProvider");
		CallSite<Func<CallSite, object, object, object>> callSite = this._recoveredType08381573.Method4701(string_0);
		return callSite.Target(callSite, idynamicMetaObjectProvider_0, object_0) != GClass334.value;
	}

	// Token: 0x04000795 RID: 1941
	private readonly GClass199 _recoveredType17661570;

	// Token: 0x04000796 RID: 1942
	[GAttribute17(new byte[]
	{
		2,
		1,
		1
	})]
	private Func<string, string> func2;

	// Token: 0x04000797 RID: 1943
	private readonly GClass151<string, CallSite<Func<CallSite, object, object>>> _recoveredType08381572;

	// Token: 0x04000798 RID: 1944
	[GAttribute17(new byte[]
	{
		1,
		1,
		1,
		1,
		1,
		1,
		2,
		1
	})]
	private readonly GClass151<string, CallSite<Func<CallSite, object, object, object>>> _recoveredType08381573;

	// Token: 0x020001EF RID: 495
	[CompilerGenerated]
	private static class <>O
	{
		// Token: 0x04000799 RID: 1945
		public static Func<string, CallSite<Func<CallSite, object, object>>> <0>__Method2299;

		// Token: 0x0400079A RID: 1946
		public static Func<string, CallSite<Func<CallSite, object, object, object>>> <1>__Method2300;
	}
}
