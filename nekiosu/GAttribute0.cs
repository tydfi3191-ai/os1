using System;
using System.Runtime.InteropServices;

// Token: 0x020000D9 RID: 217
[AttributeUsage(AttributeTargets.All, AllowMultiple = false)]
[GAttribute17(0)]
[GAttribute18(2)]
[ComVisible(false)]
public abstract class GAttribute0 : Attribute
{
	// Token: 0x17000030 RID: 48
	// (get) Token: 0x06000587 RID: 1415 RVA: 0x0000938E File Offset: 0x0000758E
	// (set) Token: 0x06000588 RID: 1416 RVA: 0x00009396 File Offset: 0x00007596
	public string Id
	{
		get
		{
			return this.id;
		}
		set
		{
			this.id = value;
		}
	}

	// Token: 0x17000031 RID: 49
	// (get) Token: 0x06000589 RID: 1417 RVA: 0x0000939F File Offset: 0x0000759F
	// (set) Token: 0x0600058A RID: 1418 RVA: 0x000093A7 File Offset: 0x000075A7
	public string Title
	{
		get
		{
			return this.title;
		}
		set
		{
			this.title = value;
		}
	}

	// Token: 0x17000032 RID: 50
	// (get) Token: 0x0600058B RID: 1419 RVA: 0x000093B0 File Offset: 0x000075B0
	// (set) Token: 0x0600058C RID: 1420 RVA: 0x000093B8 File Offset: 0x000075B8
	public string Description
	{
		get
		{
			return this.description;
		}
		set
		{
			this.description = value;
		}
	}

	// Token: 0x17000033 RID: 51
	// (get) Token: 0x0600058D RID: 1421 RVA: 0x000093C1 File Offset: 0x000075C1
	// (set) Token: 0x0600058E RID: 1422 RVA: 0x000093C9 File Offset: 0x000075C9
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

	// Token: 0x17000034 RID: 52
	// (get) Token: 0x0600058F RID: 1423 RVA: 0x000093D2 File Offset: 0x000075D2
	// (set) Token: 0x06000590 RID: 1424 RVA: 0x000093DA File Offset: 0x000075DA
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

	// Token: 0x17000035 RID: 53
	// (get) Token: 0x06000591 RID: 1425 RVA: 0x000093E3 File Offset: 0x000075E3
	// (set) Token: 0x06000592 RID: 1426 RVA: 0x000093EB File Offset: 0x000075EB
	public Type NamingStrategyType
	{
		get
		{
			return this.namingStrategyType;
		}
		set
		{
			this.namingStrategyType = value;
			this.SetNamingStrategyInstance(null);
		}
	}

	// Token: 0x17000036 RID: 54
	// (get) Token: 0x06000593 RID: 1427 RVA: 0x000093FB File Offset: 0x000075FB
	// (set) Token: 0x06000594 RID: 1428 RVA: 0x00009403 File Offset: 0x00007603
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
			this.SetNamingStrategyInstance(null);
		}
	}

	// Token: 0x17000037 RID: 55
	// (get) Token: 0x06000595 RID: 1429 RVA: 0x00009413 File Offset: 0x00007613
	// (set) Token: 0x06000596 RID: 1430 RVA: 0x00009420 File Offset: 0x00007620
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

	// Token: 0x17000038 RID: 56
	// (get) Token: 0x06000597 RID: 1431 RVA: 0x0000942E File Offset: 0x0000762E
	// (set) Token: 0x06000598 RID: 1432 RVA: 0x0000943B File Offset: 0x0000763B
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

	// Token: 0x17000039 RID: 57
	// (get) Token: 0x06000599 RID: 1433 RVA: 0x00009449 File Offset: 0x00007649
	// (set) Token: 0x0600059A RID: 1434 RVA: 0x00009456 File Offset: 0x00007656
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

	// Token: 0x1700003A RID: 58
	// (get) Token: 0x0600059B RID: 1435 RVA: 0x00009464 File Offset: 0x00007664
	// (set) Token: 0x0600059C RID: 1436 RVA: 0x00009471 File Offset: 0x00007671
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

	// Token: 0x0600059D RID: 1437 RVA: 0x000066D9 File Offset: 0x000048D9
	protected GAttribute0()
	{
	}

	// Token: 0x0600059E RID: 1438 RVA: 0x0000947F File Offset: 0x0000767F
	[GAttribute18(1)]
	protected GAttribute0(string string_0)
	{
		this.Id = string_0;
	}

	// Token: 0x0600059F RID: 1439 RVA: 0x0000948E File Offset: 0x0000768E
	internal GClass254 GetNamingStrategyInstance()
	{
		return this.namingStrategyInstance;
	}

	// Token: 0x060005A0 RID: 1440 RVA: 0x00009496 File Offset: 0x00007696
	internal void SetNamingStrategyInstance(GClass254 gclass254_0)
	{
		this.namingStrategyInstance = gclass254_0;
	}

	// Token: 0x04000423 RID: 1059
	private string id;

	// Token: 0x04000424 RID: 1060
	private string title;

	// Token: 0x04000425 RID: 1061
	private string description;

	// Token: 0x04000426 RID: 1062
	private Type itemConverterType;

	// Token: 0x04000427 RID: 1063
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	private object[] itemConverterParameters;

	// Token: 0x04000428 RID: 1064
	private GClass254 namingStrategyInstance;

	// Token: 0x04000429 RID: 1065
	internal bool? isReference;

	// Token: 0x0400042A RID: 1066
	internal bool? itemIsReference;

	// Token: 0x0400042B RID: 1067
	internal GEnum26? itemReferenceLoopHandling;

	// Token: 0x0400042C RID: 1068
	internal GEnum30? itemTypeNameHandling;

	// Token: 0x0400042D RID: 1069
	private Type namingStrategyType;

	// Token: 0x0400042E RID: 1070
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	private object[] namingStrategyParameters;
}
