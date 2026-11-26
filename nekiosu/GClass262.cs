using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

// Token: 0x020001F8 RID: 504
[ComVisible(false)]
[GAttribute18(1)]
[GAttribute17(0)]
public abstract class GClass262
{
	// Token: 0x170000D8 RID: 216
	// (get) Token: 0x06000FF1 RID: 4081 RVA: 0x00010862 File Offset: 0x0000EA62
	// (set) Token: 0x06000FF2 RID: 4082 RVA: 0x0001086A File Offset: 0x0000EA6A
	[GAttribute17(2)]
	public GClass470 Converter
	{
		[GAttribute18(2)]
		get
		{
			return this.converter;
		}
		[GAttribute18(2)]
		set
		{
			this.converter = value;
		}
	}

	// Token: 0x170000D9 RID: 217
	// (get) Token: 0x06000FF3 RID: 4083 RVA: 0x00010873 File Offset: 0x0000EA73
	// (set) Token: 0x06000FF4 RID: 4084 RVA: 0x0001087B File Offset: 0x0000EA7B
	[GAttribute17(2)]
	public GClass470 InternalConverter
	{
		[GAttribute18(2)]
		get
		{
			return this.internalConverter;
		}
		[GAttribute18(2)]
		internal set
		{
			this.internalConverter = value;
		}
	}

	// Token: 0x170000DA RID: 218
	// (get) Token: 0x06000FF5 RID: 4085 RVA: 0x00010884 File Offset: 0x0000EA84
	// (set) Token: 0x06000FF6 RID: 4086 RVA: 0x0001088C File Offset: 0x0000EA8C
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	public Func<object> DefaultCreator
	{
		[return: GAttribute17(new byte[]
		{
			2,
			1
		})]
		get
		{
			return this.func;
		}
		[param: GAttribute17(new byte[]
		{
			2,
			1
		})]
		set
		{
			this.func = value;
		}
	}

	// Token: 0x06000FF7 RID: 4087 RVA: 0x00064FE0 File Offset: 0x000631E0
	internal GClass262(Type type_0)
	{
		GClass228.Method12216(type_0, "underlyingType");
		this.underlyingType = type_0;
		type_0 = GClass279.GetNonByRefType(type_0);
		this.isNullable = GClass279.IsNullable(type_0);
		this.nonNullableUnderlyingType = ((!this.isNullable || !GClass279.IsNullableType(type_0)) ? type_0 : Nullable.GetUnderlyingType(type_0));
		Type type;
		this.SetCreatedType(type = this.nonNullableUnderlyingType);
		this.createdType = type;
		this.flag3 = GClass111.Method1493(this.nonNullableUnderlyingType);
		this.flag4 = this.nonNullableUnderlyingType.Method6709();
		this.internalReadType = (GEnum52)0;
	}

	// Token: 0x06000FF8 RID: 4088 RVA: 0x00010895 File Offset: 0x0000EA95
	public Type GetUnderlyingType()
	{
		return this.underlyingType;
	}

	// Token: 0x06000FF9 RID: 4089 RVA: 0x0001089D File Offset: 0x0000EA9D
	public Type GetCreatedType()
	{
		return this.createdType;
	}

	// Token: 0x06000FFA RID: 4090 RVA: 0x00065078 File Offset: 0x00063278
	public void SetCreatedType(Type type_0)
	{
		GClass228.Method12216(type_0, "value");
		this.createdType = type_0;
		this.flag6 = this.createdType.Method6711();
		this.isInstantiable = (!this.createdType.Method6704() && !this.createdType.Method6712());
	}

	// Token: 0x06000FFB RID: 4091 RVA: 0x000108A5 File Offset: 0x0000EAA5
	public bool? GetIsReference()
	{
		return this.isReference;
	}

	// Token: 0x06000FFC RID: 4092 RVA: 0x000108AD File Offset: 0x0000EAAD
	public void SetIsReference(bool? nullable_0)
	{
		this.isReference = nullable_0;
	}

	// Token: 0x06000FFD RID: 4093 RVA: 0x000108B6 File Offset: 0x0000EAB6
	public IList<GDelegate45> Method1373()
	{
		if (this.list == null)
		{
			this.list = new List<GDelegate45>();
		}
		return this.list;
	}

	// Token: 0x06000FFE RID: 4094 RVA: 0x000108D1 File Offset: 0x0000EAD1
	public IList<GDelegate45> Method1374()
	{
		if (this.list2 == null)
		{
			this.list2 = new List<GDelegate45>();
		}
		return this.list2;
	}

	// Token: 0x06000FFF RID: 4095 RVA: 0x000108EC File Offset: 0x0000EAEC
	public IList<GDelegate45> Method1375()
	{
		if (this.list3 == null)
		{
			this.list3 = new List<GDelegate45>();
		}
		return this.list3;
	}

	// Token: 0x06001000 RID: 4096 RVA: 0x00010907 File Offset: 0x0000EB07
	public IList<GDelegate45> Method1376()
	{
		if (this.list4 == null)
		{
			this.list4 = new List<GDelegate45>();
		}
		return this.list4;
	}

	// Token: 0x06001001 RID: 4097 RVA: 0x00010922 File Offset: 0x0000EB22
	public IList<GDelegate50> GetOnErrorCallbacks()
	{
		if (this.onErrorCallbacks == null)
		{
			this.onErrorCallbacks = new List<GDelegate50>();
		}
		return this.onErrorCallbacks;
	}

	// Token: 0x06001002 RID: 4098 RVA: 0x0001093D File Offset: 0x0000EB3D
	public bool GetFlag0798_1378()
	{
		return this.flag8;
	}

	// Token: 0x06001003 RID: 4099 RVA: 0x00010945 File Offset: 0x0000EB45
	public void SetFlag0798_1379(bool bool_0)
	{
		this.flag8 = bool_0;
	}

	// Token: 0x06001004 RID: 4100 RVA: 0x000650CC File Offset: 0x000632CC
	internal void Method1380(object object_0, StreamingContext streamingContext_0)
	{
		if (this.list4 == null)
		{
			return;
		}
		foreach (GDelegate45 gdelegate in this.list4)
		{
			gdelegate(object_0, streamingContext_0);
		}
	}

	// Token: 0x06001005 RID: 4101 RVA: 0x00065128 File Offset: 0x00063328
	internal void Method1381(object object_0, StreamingContext streamingContext_0)
	{
		if (this.list3 == null)
		{
			return;
		}
		foreach (GDelegate45 gdelegate in this.list3)
		{
			gdelegate(object_0, streamingContext_0);
		}
	}

	// Token: 0x06001006 RID: 4102 RVA: 0x00065184 File Offset: 0x00063384
	internal void Method1382(object object_0, StreamingContext streamingContext_0)
	{
		if (this.list2 == null)
		{
			return;
		}
		foreach (GDelegate45 gdelegate in this.list2)
		{
			gdelegate(object_0, streamingContext_0);
		}
	}

	// Token: 0x06001007 RID: 4103 RVA: 0x000651E0 File Offset: 0x000633E0
	internal void Method1383(object object_0, StreamingContext streamingContext_0)
	{
		if (this.list == null)
		{
			return;
		}
		foreach (GDelegate45 gdelegate in this.list)
		{
			gdelegate(object_0, streamingContext_0);
		}
	}

	// Token: 0x06001008 RID: 4104 RVA: 0x0006523C File Offset: 0x0006343C
	internal void InvokeErrorCallbacks(object object_0, StreamingContext streamingContext_0, GClass489 gclass489_0)
	{
		if (this.onErrorCallbacks == null)
		{
			return;
		}
		foreach (GDelegate50 gdelegate in this.onErrorCallbacks)
		{
			gdelegate(object_0, streamingContext_0, gclass489_0);
		}
	}

	// Token: 0x06001009 RID: 4105 RVA: 0x0001094E File Offset: 0x0000EB4E
	internal static GDelegate45 CreateSerializationCallback(MethodInfo methodInfo_0)
	{
		return new GDelegate45(new GClass262.GClass272
		{
			methodInfo = methodInfo_0
		}.InvokeCallback);
	}

	// Token: 0x0600100A RID: 4106 RVA: 0x00010967 File Offset: 0x0000EB67
	internal static GDelegate50 CreateErrorCallback(MethodInfo methodInfo_0)
	{
		return new GDelegate50(new GClass262.GClass273
		{
			methodInfo = methodInfo_0
		}.InvokeCallback);
	}

	// Token: 0x040007B9 RID: 1977
	internal bool isNullable;

	// Token: 0x040007BA RID: 1978
	internal bool flag3;

	// Token: 0x040007BB RID: 1979
	internal bool flag4;

	// Token: 0x040007BC RID: 1980
	internal Type nonNullableUnderlyingType;

	// Token: 0x040007BD RID: 1981
	internal GEnum52 internalReadType;

	// Token: 0x040007BE RID: 1982
	internal GEnum44 _recoveredType17440783;

	// Token: 0x040007BF RID: 1983
	internal bool flag5;

	// Token: 0x040007C0 RID: 1984
	internal bool flag6;

	// Token: 0x040007C1 RID: 1985
	internal bool isInstantiable;

	// Token: 0x040007C2 RID: 1986
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	private List<GDelegate45> list;

	// Token: 0x040007C3 RID: 1987
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	private List<GDelegate45> list2;

	// Token: 0x040007C4 RID: 1988
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	private List<GDelegate45> list3;

	// Token: 0x040007C5 RID: 1989
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	private List<GDelegate45> list4;

	// Token: 0x040007C6 RID: 1990
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	private List<GDelegate50> onErrorCallbacks;

	// Token: 0x040007C7 RID: 1991
	private Type createdType;

	// Token: 0x040007C8 RID: 1992
	private readonly Type underlyingType;

	// Token: 0x040007C9 RID: 1993
	private bool? isReference;

	// Token: 0x040007CA RID: 1994
	[GAttribute17(2)]
	private GClass470 converter;

	// Token: 0x040007CB RID: 1995
	[GAttribute17(2)]
	private GClass470 internalConverter;

	// Token: 0x040007CC RID: 1996
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	private Func<object> func;

	// Token: 0x040007CD RID: 1997
	private bool flag8;

	// Token: 0x020001F9 RID: 505
	public sealed class GClass272
	{
		// Token: 0x0600100B RID: 4107 RVA: 0x00010980 File Offset: 0x0000EB80
		internal void InvokeCallback(object object_0, StreamingContext streamingContext_0)
		{
			this.methodInfo.Invoke(object_0, new object[]
			{
				streamingContext_0
			});
		}

		// Token: 0x040007CE RID: 1998
		[GAttribute17(0)]
		public MethodInfo methodInfo;
	}

	// Token: 0x020001FA RID: 506
	public sealed class GClass273
	{
		// Token: 0x0600100D RID: 4109 RVA: 0x0001099E File Offset: 0x0000EB9E
		internal void InvokeCallback(object object_0, StreamingContext streamingContext_0, GClass489 gclass489_0)
		{
			this.methodInfo.Invoke(object_0, new object[]
			{
				streamingContext_0,
				gclass489_0
			});
		}

		// Token: 0x040007CF RID: 1999
		[GAttribute17(0)]
		public MethodInfo methodInfo;
	}
}
