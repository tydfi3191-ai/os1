using System;
using System.Reflection;

// Token: 0x02000134 RID: 308
[GAttribute18(1)]
[GAttribute17(0)]
public sealed class GClass157 : GClass155
{
	// Token: 0x06000ADE RID: 2782 RVA: 0x0000D204 File Offset: 0x0000B404
	internal static GClass155 GetRecoveredType07673403_4375()
	{
		return GClass157._recoveredType07673403;
	}

	// Token: 0x06000ADF RID: 2783 RVA: 0x0005B2FC File Offset: 0x000594FC
	public override GDelegate46<object> Method9974(MethodBase methodBase_0)
	{
		GClass157.GClass143 gclass = new GClass157.GClass143();
		gclass.methodBase = methodBase_0;
		GClass228.Method12216(gclass.methodBase, "method");
		gclass.constructorInfo = (gclass.methodBase as ConstructorInfo);
		if (gclass.constructorInfo != null)
		{
			return new GDelegate46<object>(gclass.Method4373);
		}
		return new GDelegate46<object>(gclass.Method4374);
	}

	// Token: 0x06000AE0 RID: 2784 RVA: 0x0005B358 File Offset: 0x00059558
	[return: GAttribute17(new byte[]
	{
		1,
		1,
		2
	})]
	public override GDelegate44<T, object> Method9975<[GAttribute17(2)] T>(MethodBase methodBase_0)
	{
		GClass157.GClass139<T> gclass = new GClass157.GClass139<T>();
		gclass._methodBase3397 = methodBase_0;
		GClass228.Method12216(gclass._methodBase3397, "method");
		gclass._constructorInfo3396 = (gclass._methodBase3397 as ConstructorInfo);
		if (gclass._constructorInfo3396 != null)
		{
			return new GDelegate44<T, object>(gclass.Method4368);
		}
		return new GDelegate44<T, object>(gclass.Method4369);
	}

	// Token: 0x06000AE1 RID: 2785 RVA: 0x0005B3B4 File Offset: 0x000595B4
	public override Func<T> Method9977<[GAttribute17(2)] T>(Type type_0)
	{
		GClass157.GClass138<T> CS_0024_003C_003E8__locals9 = new GClass157.GClass138<T>();
		CS_0024_003C_003E8__locals9._type3394 = type_0;
		GClass228.Method12216(CS_0024_003C_003E8__locals9._type3394, "type");
		if (CS_0024_003C_003E8__locals9._type3394.Method6714())
		{
			return () => (T)((object)Activator.CreateInstance(CS_0024_003C_003E8__locals9._type3394));
		}
		CS_0024_003C_003E8__locals9._constructorInfo3395 = GClass279.Method3888(CS_0024_003C_003E8__locals9._type3394, true);
		if (CS_0024_003C_003E8__locals9._constructorInfo3395 == null)
		{
			throw new InvalidOperationException("Unable to find default constructor for " + CS_0024_003C_003E8__locals9._type3394.FullName);
		}
		return new Func<T>(CS_0024_003C_003E8__locals9.Method4367);
	}

	// Token: 0x06000AE2 RID: 2786 RVA: 0x0000D20B File Offset: 0x0000B40B
	[return: GAttribute17(new byte[]
	{
		1,
		1,
		2
	})]
	public override Func<T, object> Method99792<[GAttribute17(2)] T>(PropertyInfo propertyInfo_0)
	{
		GClass157.GClass140<T> obj = new GClass157.GClass140<T>
		{
			_propertyInfo3398 = propertyInfo_0
		};
		GClass228.Method12216(obj._propertyInfo3398, "propertyInfo");
		return (T gparam_0) => obj._propertyInfo3398.GetValue(gparam_0, null);
	}

	// Token: 0x06000AE3 RID: 2787 RVA: 0x0000D244 File Offset: 0x0000B444
	[return: GAttribute17(new byte[]
	{
		1,
		1,
		2
	})]
	public override Func<T, object> Method99792<[GAttribute17(2)] T>(FieldInfo fieldInfo_0)
	{
		GClass157.GClass141<T> obj = new GClass157.GClass141<T>
		{
			_fieldInfo3399 = fieldInfo_0
		};
		GClass228.Method12216(obj._fieldInfo3399, "fieldInfo");
		return (T gparam_0) => obj._fieldInfo3399.GetValue(gparam_0);
	}

	// Token: 0x06000AE4 RID: 2788 RVA: 0x0000D27D File Offset: 0x0000B47D
	[return: GAttribute17(new byte[]
	{
		1,
		1,
		2
	})]
	public override Action<T, object> Method99832<[GAttribute17(2)] T>(FieldInfo fieldInfo_0)
	{
		GClass157.GClass137<T> gclass = new GClass157.GClass137<T>();
		gclass._fieldInfo3393 = fieldInfo_0;
		GClass228.Method12216(gclass._fieldInfo3393, "fieldInfo");
		return new Action<T, object>(gclass.Method4365);
	}

	// Token: 0x06000AE5 RID: 2789 RVA: 0x0000D2A6 File Offset: 0x0000B4A6
	[return: GAttribute17(new byte[]
	{
		1,
		1,
		2
	})]
	public override Action<T, object> Method99832<[GAttribute17(2)] T>(PropertyInfo propertyInfo_0)
	{
		GClass157.GClass142<T> gclass = new GClass157.GClass142<T>();
		gclass._propertyInfo3400 = propertyInfo_0;
		GClass228.Method12216(gclass._propertyInfo3400, "propertyInfo");
		return new Action<T, object>(gclass.Method4372);
	}

	// Token: 0x0400055D RID: 1373
	private static readonly GClass157 _recoveredType07673403 = new GClass157();

	// Token: 0x02000135 RID: 309
	public sealed class GClass137<TItem>
	{
		// Token: 0x06000AE8 RID: 2792 RVA: 0x0000D2DB File Offset: 0x0000B4DB
		[GAttribute18(0)]
		internal void Method4365(TItem gparam_0, [GAttribute17(2)] object object_0)
		{
			this._fieldInfo3393.SetValue(gparam_0, object_0);
		}

		// Token: 0x0400055E RID: 1374
		[GAttribute17(0)]
		public FieldInfo _fieldInfo3393;
	}

	// Token: 0x02000136 RID: 310
	public sealed class GClass138<TItem>
	{
		// Token: 0x06000AEA RID: 2794 RVA: 0x0000D2EF File Offset: 0x0000B4EF
		[GAttribute18(0)]
		internal TItem Method4366()
		{
			return (TItem)((object)Activator.CreateInstance(this._type3394));
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x0000D301 File Offset: 0x0000B501
		[GAttribute18(0)]
		internal TItem Method4367()
		{
			return (TItem)((object)this._constructorInfo3395.Invoke(null));
		}

		// Token: 0x0400055F RID: 1375
		[GAttribute17(0)]
		public Type _type3394;

		// Token: 0x04000560 RID: 1376
		[GAttribute17(0)]
		public ConstructorInfo _constructorInfo3395;
	}

	// Token: 0x02000137 RID: 311
	public sealed class GClass139<TItem>
	{
		// Token: 0x06000AED RID: 2797 RVA: 0x0000D314 File Offset: 0x0000B514
		[GAttribute18(0)]
		[return: GAttribute17(2)]
		internal object Method4368(TItem gparam_0, [GAttribute17(new byte[]
		{
			1,
			2
		})] object[] object_0)
		{
			return this._constructorInfo3396.Invoke(object_0);
		}

		// Token: 0x06000AEE RID: 2798 RVA: 0x0000D322 File Offset: 0x0000B522
		[GAttribute18(0)]
		[return: GAttribute17(2)]
		internal object Method4369(TItem gparam_0, [GAttribute17(new byte[]
		{
			1,
			2
		})] object[] object_0)
		{
			return this._methodBase3397.Invoke(gparam_0, object_0);
		}

		// Token: 0x04000561 RID: 1377
		[GAttribute17(0)]
		public ConstructorInfo _constructorInfo3396;

		// Token: 0x04000562 RID: 1378
		[GAttribute17(0)]
		public MethodBase _methodBase3397;
	}

	// Token: 0x02000138 RID: 312
	public sealed class GClass140<TItem>
	{
		// Token: 0x06000AF0 RID: 2800 RVA: 0x0000D336 File Offset: 0x0000B536
		[GAttribute18(0)]
		[return: GAttribute17(2)]
		internal object Method4370(TItem gparam_0)
		{
			return this._propertyInfo3398.GetValue(gparam_0, null);
		}

		// Token: 0x04000563 RID: 1379
		[GAttribute17(0)]
		public PropertyInfo _propertyInfo3398;
	}

	// Token: 0x02000139 RID: 313
	public sealed class GClass141<TItem>
	{
		// Token: 0x06000AF2 RID: 2802 RVA: 0x0000D34A File Offset: 0x0000B54A
		[GAttribute18(0)]
		[return: GAttribute17(2)]
		internal object Method4371(TItem gparam_0)
		{
			return this._fieldInfo3399.GetValue(gparam_0);
		}

		// Token: 0x04000564 RID: 1380
		[GAttribute17(0)]
		public FieldInfo _fieldInfo3399;
	}

	// Token: 0x0200013A RID: 314
	public sealed class GClass142<TItem>
	{
		// Token: 0x06000AF4 RID: 2804 RVA: 0x0000D35D File Offset: 0x0000B55D
		[GAttribute18(0)]
		internal void Method4372(TItem gparam_0, [GAttribute17(2)] object object_0)
		{
			this._propertyInfo3400.SetValue(gparam_0, object_0, null);
		}

		// Token: 0x04000565 RID: 1381
		[GAttribute17(0)]
		public PropertyInfo _propertyInfo3400;
	}

	// Token: 0x0200013B RID: 315
	public sealed class GClass143
	{
		// Token: 0x06000AF6 RID: 2806 RVA: 0x0000D372 File Offset: 0x0000B572
		internal object Method4373([GAttribute17(new byte[]
		{
			1,
			2
		})] object[] object_0)
		{
			return this.constructorInfo.Invoke(object_0);
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x0000D380 File Offset: 0x0000B580
		internal object Method4374([GAttribute17(new byte[]
		{
			1,
			2
		})] object[] object_0)
		{
			return this.methodBase.Invoke(null, object_0);
		}

		// Token: 0x04000566 RID: 1382
		[GAttribute17(0)]
		public ConstructorInfo constructorInfo;

		// Token: 0x04000567 RID: 1383
		[GAttribute17(0)]
		public MethodBase methodBase;
	}
}
