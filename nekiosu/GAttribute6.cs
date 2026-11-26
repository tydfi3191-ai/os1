using System;
using System.Runtime.InteropServices;

// Token: 0x020000DF RID: 223
[AttributeUsage(AttributeTargets.All, AllowMultiple = false)]
[GAttribute17(0)]
[ComVisible(false)]
[GAttribute18(2)]
public sealed class GAttribute6 : Attribute
{
	// Token: 0x1700003C RID: 60
	// (get) Token: 0x060005B2 RID: 1458 RVA: 0x00009561 File Offset: 0x00007761
	// (set) Token: 0x060005B3 RID: 1459 RVA: 0x00009569 File Offset: 0x00007769
	public Type ItemConverterType
	{
		get
		{
			return this.itemConverterType;
		}
		set
		{
			this.itemConverterType = value;
		}
	}

	// Token: 0x1700003D RID: 61
	// (get) Token: 0x060005B4 RID: 1460 RVA: 0x00009572 File Offset: 0x00007772
	// (set) Token: 0x060005B5 RID: 1461 RVA: 0x0000957A File Offset: 0x0000777A
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	public object[] ItemConverterParameters
	{
		[return: GAttribute17(new byte[]
		{
			2,
			1
		})]
		get
		{
			return this.itemConverterParameters;
		}
		[param: GAttribute17(new byte[]
		{
			2,
			1
		})]
		set
		{
			this.itemConverterParameters = value;
		}
	}

	// Token: 0x1700003E RID: 62
	// (get) Token: 0x060005B6 RID: 1462 RVA: 0x00009583 File Offset: 0x00007783
	// (set) Token: 0x060005B7 RID: 1463 RVA: 0x0000958B File Offset: 0x0000778B
	public Type NamingStrategyType
	{
		get
		{
			return this.namingStrategyType;
		}
		set
		{
			this.namingStrategyType = value;
		}
	}

	// Token: 0x1700003F RID: 63
	// (get) Token: 0x060005B8 RID: 1464 RVA: 0x00009594 File Offset: 0x00007794
	// (set) Token: 0x060005B9 RID: 1465 RVA: 0x0000959C File Offset: 0x0000779C
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	public object[] NamingStrategyParameters
	{
		[return: GAttribute17(new byte[]
		{
			2,
			1
		})]
		get
		{
			return this.namingStrategyParameters;
		}
		[param: GAttribute17(new byte[]
		{
			2,
			1
		})]
		set
		{
			this.namingStrategyParameters = value;
		}
	}

	// Token: 0x17000040 RID: 64
	// (get) Token: 0x060005BA RID: 1466 RVA: 0x000095A5 File Offset: 0x000077A5
	// (set) Token: 0x060005BB RID: 1467 RVA: 0x000095B2 File Offset: 0x000077B2
	public GEnum24 NullValueHandling
	{
		get
		{
			return this.nullValueHandling.GetValueOrDefault();
		}
		set
		{
			this.nullValueHandling = new GEnum24?(value);
		}
	}

	// Token: 0x17000041 RID: 65
	// (get) Token: 0x060005BC RID: 1468 RVA: 0x000095C0 File Offset: 0x000077C0
	// (set) Token: 0x060005BD RID: 1469 RVA: 0x000095CD File Offset: 0x000077CD
	public GEnum17 DefaultValueHandling
	{
		get
		{
			return this.defaultValueHandling.GetValueOrDefault();
		}
		set
		{
			this.defaultValueHandling = new GEnum17?(value);
		}
	}

	// Token: 0x17000042 RID: 66
	// (get) Token: 0x060005BE RID: 1470 RVA: 0x000095DB File Offset: 0x000077DB
	// (set) Token: 0x060005BF RID: 1471 RVA: 0x000095E8 File Offset: 0x000077E8
	public GEnum26 ReferenceLoopHandling
	{
		get
		{
			return this.referenceLoopHandling.GetValueOrDefault();
		}
		set
		{
			this.referenceLoopHandling = new GEnum26?(value);
		}
	}

	// Token: 0x17000043 RID: 67
	// (get) Token: 0x060005C0 RID: 1472 RVA: 0x000095F6 File Offset: 0x000077F6
	// (set) Token: 0x060005C1 RID: 1473 RVA: 0x00009603 File Offset: 0x00007803
	public GEnum25 ObjectCreationHandling
	{
		get
		{
			return this.objectCreationHandling.GetValueOrDefault();
		}
		set
		{
			this.objectCreationHandling = new GEnum25?(value);
		}
	}

	// Token: 0x17000044 RID: 68
	// (get) Token: 0x060005C2 RID: 1474 RVA: 0x00009611 File Offset: 0x00007811
	// (set) Token: 0x060005C3 RID: 1475 RVA: 0x0000961E File Offset: 0x0000781E
	public GEnum30 TypeNameHandling
	{
		get
		{
			return this.typeNameHandling.GetValueOrDefault();
		}
		set
		{
			this.typeNameHandling = new GEnum30?(value);
		}
	}

	// Token: 0x17000045 RID: 69
	// (get) Token: 0x060005C4 RID: 1476 RVA: 0x0000962C File Offset: 0x0000782C
	// (set) Token: 0x060005C5 RID: 1477 RVA: 0x00009639 File Offset: 0x00007839
	public bool IsReference
	{
		get
		{
			return this.isReference.GetValueOrDefault();
		}
		set
		{
			this.isReference = new bool?(value);
		}
	}

	// Token: 0x17000046 RID: 70
	// (get) Token: 0x060005C6 RID: 1478 RVA: 0x00009647 File Offset: 0x00007847
	// (set) Token: 0x060005C7 RID: 1479 RVA: 0x00009654 File Offset: 0x00007854
	public int Order
	{
		get
		{
			return this.order.GetValueOrDefault();
		}
		set
		{
			this.order = new int?(value);
		}
	}

	// Token: 0x17000047 RID: 71
	// (get) Token: 0x060005C8 RID: 1480 RVA: 0x00009662 File Offset: 0x00007862
	// (set) Token: 0x060005C9 RID: 1481 RVA: 0x0000966F File Offset: 0x0000786F
	public GEnum27 Required
	{
		get
		{
			return this.required.GetValueOrDefault();
		}
		set
		{
			this.required = new GEnum27?(value);
		}
	}

	// Token: 0x17000048 RID: 72
	// (get) Token: 0x060005CA RID: 1482 RVA: 0x0000967D File Offset: 0x0000787D
	// (set) Token: 0x060005CB RID: 1483 RVA: 0x00009685 File Offset: 0x00007885
	public string PropertyName
	{
		get
		{
			return this.propertyName;
		}
		set
		{
			this.propertyName = value;
		}
	}

	// Token: 0x17000049 RID: 73
	// (get) Token: 0x060005CC RID: 1484 RVA: 0x0000968E File Offset: 0x0000788E
	// (set) Token: 0x060005CD RID: 1485 RVA: 0x0000969B File Offset: 0x0000789B
	public GEnum26 ItemReferenceLoopHandling
	{
		get
		{
			return this.itemReferenceLoopHandling.GetValueOrDefault();
		}
		set
		{
			this.itemReferenceLoopHandling = new GEnum26?(value);
		}
	}

	// Token: 0x1700004A RID: 74
	// (get) Token: 0x060005CE RID: 1486 RVA: 0x000096A9 File Offset: 0x000078A9
	// (set) Token: 0x060005CF RID: 1487 RVA: 0x000096B6 File Offset: 0x000078B6
	public GEnum30 ItemTypeNameHandling
	{
		get
		{
			return this.itemTypeNameHandling.GetValueOrDefault();
		}
		set
		{
			this.itemTypeNameHandling = new GEnum30?(value);
		}
	}

	// Token: 0x1700004B RID: 75
	// (get) Token: 0x060005D0 RID: 1488 RVA: 0x000096C4 File Offset: 0x000078C4
	// (set) Token: 0x060005D1 RID: 1489 RVA: 0x000096D1 File Offset: 0x000078D1
	public bool ItemIsReference
	{
		get
		{
			return this.itemIsReference.GetValueOrDefault();
		}
		set
		{
			this.itemIsReference = new bool?(value);
		}
	}

	// Token: 0x060005D2 RID: 1490 RVA: 0x000066D9 File Offset: 0x000048D9
	public GAttribute6()
	{
	}

	// Token: 0x060005D3 RID: 1491 RVA: 0x000096DF File Offset: 0x000078DF
	[GAttribute18(1)]
	public GAttribute6(string string_0)
	{
		this.PropertyName = string_0;
	}

	// Token: 0x0400043B RID: 1083
	internal GEnum24? nullValueHandling;

	// Token: 0x0400043C RID: 1084
	internal GEnum17? defaultValueHandling;

	// Token: 0x0400043D RID: 1085
	internal GEnum26? referenceLoopHandling;

	// Token: 0x0400043E RID: 1086
	internal GEnum25? objectCreationHandling;

	// Token: 0x0400043F RID: 1087
	internal GEnum30? typeNameHandling;

	// Token: 0x04000440 RID: 1088
	internal bool? isReference;

	// Token: 0x04000441 RID: 1089
	internal int? order;

	// Token: 0x04000442 RID: 1090
	internal GEnum27? required;

	// Token: 0x04000443 RID: 1091
	internal bool? itemIsReference;

	// Token: 0x04000444 RID: 1092
	internal GEnum26? itemReferenceLoopHandling;

	// Token: 0x04000445 RID: 1093
	internal GEnum30? itemTypeNameHandling;

	// Token: 0x04000446 RID: 1094
	private Type itemConverterType;

	// Token: 0x04000447 RID: 1095
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	private object[] itemConverterParameters;

	// Token: 0x04000448 RID: 1096
	private Type namingStrategyType;

	// Token: 0x04000449 RID: 1097
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	private object[] namingStrategyParameters;

	// Token: 0x0400044A RID: 1098
	private string propertyName;
}
