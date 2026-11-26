using System;
using System.Runtime.InteropServices;

// Token: 0x02000190 RID: 400
[GAttribute18(2)]
[ComVisible(false)]
[GAttribute17(0)]
public sealed class GClass200
{
	// Token: 0x170000A1 RID: 161
	// (get) Token: 0x06000CCB RID: 3275 RVA: 0x0000E3C8 File Offset: 0x0000C5C8
	// (set) Token: 0x06000CCC RID: 3276 RVA: 0x0000E3D0 File Offset: 0x0000C5D0
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	public Predicate<object> Predicate7788
	{
		[return: GAttribute17(new byte[]
		{
			2,
			1
		})]
		get
		{
			return this.predicate;
		}
		[param: GAttribute17(new byte[]
		{
			2,
			1
		})]
		set
		{
			this.predicate = value;
		}
	}

	// Token: 0x170000A2 RID: 162
	// (get) Token: 0x06000CCD RID: 3277 RVA: 0x0000E3D9 File Offset: 0x0000C5D9
	// (set) Token: 0x06000CCE RID: 3278 RVA: 0x0000E3E1 File Offset: 0x0000C5E1
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	public Predicate<object> Predicate7789
	{
		[return: GAttribute17(new byte[]
		{
			2,
			1
		})]
		get
		{
			return this.predicate2;
		}
		[param: GAttribute17(new byte[]
		{
			2,
			1
		})]
		set
		{
			this.predicate2 = value;
		}
	}

	// Token: 0x170000A3 RID: 163
	// (get) Token: 0x06000CCF RID: 3279 RVA: 0x0000E3EA File Offset: 0x0000C5EA
	// (set) Token: 0x06000CD0 RID: 3280 RVA: 0x0000E3F2 File Offset: 0x0000C5F2
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	public Predicate<object> Predicate7790
	{
		[return: GAttribute17(new byte[]
		{
			2,
			1
		})]
		get
		{
			return this.predicate3;
		}
		[param: GAttribute17(new byte[]
		{
			2,
			1
		})]
		set
		{
			this.predicate3 = value;
		}
	}

	// Token: 0x170000A4 RID: 164
	// (get) Token: 0x06000CD1 RID: 3281 RVA: 0x0000E3FB File Offset: 0x0000C5FB
	// (set) Token: 0x06000CD2 RID: 3282 RVA: 0x0000E403 File Offset: 0x0000C603
	[GAttribute17(new byte[]
	{
		2,
		1,
		2
	})]
	public Action<object, object> Action7791
	{
		[return: GAttribute17(new byte[]
		{
			2,
			1,
			2
		})]
		get
		{
			return this.action;
		}
		[param: GAttribute17(new byte[]
		{
			2,
			1,
			2
		})]
		set
		{
			this.action = value;
		}
	}

	// Token: 0x06000CD3 RID: 3283 RVA: 0x0000E40C File Offset: 0x0000C60C
	internal GClass262 GetRecoveredType02517763_9877()
	{
		return this.serializerContractBase2;
	}

	// Token: 0x06000CD4 RID: 3284 RVA: 0x0000E414 File Offset: 0x0000C614
	internal void SetRecoveredType02517763_9878(GClass262 gclass262_0)
	{
		this.serializerContractBase2 = gclass262_0;
	}

	// Token: 0x06000CD5 RID: 3285 RVA: 0x0000E41D File Offset: 0x0000C61D
	public string GetText7760_9879()
	{
		return this.text2;
	}

	// Token: 0x06000CD6 RID: 3286 RVA: 0x0000E425 File Offset: 0x0000C625
	public void Method9880(string string_0)
	{
		this.text2 = string_0;
		this.flag4 = !GClass148.Method4461(this.text2, GClass148.flagArray4);
	}

	// Token: 0x06000CD7 RID: 3287 RVA: 0x0000E447 File Offset: 0x0000C647
	public Type GetType7764_9881()
	{
		return this.type3;
	}

	// Token: 0x06000CD8 RID: 3288 RVA: 0x0000E44F File Offset: 0x0000C64F
	public void SetType7764_9882(Type type_0)
	{
		this.type3 = type_0;
	}

	// Token: 0x06000CD9 RID: 3289 RVA: 0x0000E458 File Offset: 0x0000C658
	public int? GetNullable7765_9883()
	{
		return this.nullable3;
	}

	// Token: 0x06000CDA RID: 3290 RVA: 0x0000E460 File Offset: 0x0000C660
	public void SetNullable7765_9884(int? nullable_0)
	{
		this.nullable3 = nullable_0;
	}

	// Token: 0x06000CDB RID: 3291 RVA: 0x0000E469 File Offset: 0x0000C669
	public string GetText7766_9885()
	{
		return this.text3;
	}

	// Token: 0x06000CDC RID: 3292 RVA: 0x0000E471 File Offset: 0x0000C671
	public void SetText7766_9886(string string_0)
	{
		this.text3 = string_0;
	}

	// Token: 0x06000CDD RID: 3293 RVA: 0x0000E47A File Offset: 0x0000C67A
	public GInterface12 GetRecoveredType13467767_9887()
	{
		return this._recoveredType13467767;
	}

	// Token: 0x06000CDE RID: 3294 RVA: 0x0000E482 File Offset: 0x0000C682
	public void SetRecoveredType13467767_9888(GInterface12 ginterface12_0)
	{
		this._recoveredType13467767 = ginterface12_0;
	}

	// Token: 0x06000CDF RID: 3295 RVA: 0x0000E48B File Offset: 0x0000C68B
	public GInterface13 GetRecoveredType13917768_9889()
	{
		return this._recoveredType13917768;
	}

	// Token: 0x06000CE0 RID: 3296 RVA: 0x0000E493 File Offset: 0x0000C693
	public void SetRecoveredType13917768_9890(GInterface13 ginterface13_0)
	{
		this._recoveredType13917768 = ginterface13_0;
	}

	// Token: 0x06000CE1 RID: 3297 RVA: 0x0000E49C File Offset: 0x0000C69C
	public Type GetType7762_9891()
	{
		return this.type2;
	}

	// Token: 0x06000CE2 RID: 3298 RVA: 0x0000E4A4 File Offset: 0x0000C6A4
	public void Method9892(Type type_0)
	{
		if (this.type2 != type_0)
		{
			this.type2 = type_0;
			this.flag3 = false;
		}
	}

	// Token: 0x06000CE3 RID: 3299 RVA: 0x0000E4C2 File Offset: 0x0000C6C2
	public GClass470 GetJsonConverter7769_9893()
	{
		return this.jsonConverter2;
	}

	// Token: 0x06000CE4 RID: 3300 RVA: 0x0000E4CA File Offset: 0x0000C6CA
	public void SetJsonConverter7769_9894(GClass470 gclass470_0)
	{
		this.jsonConverter2 = gclass470_0;
	}

	// Token: 0x06000CE5 RID: 3301 RVA: 0x0000E4D3 File Offset: 0x0000C6D3
	public GClass470 Method9895()
	{
		return this.GetJsonConverter7769_9893();
	}

	// Token: 0x06000CE6 RID: 3302 RVA: 0x0000E4DB File Offset: 0x0000C6DB
	public void Method9896(GClass470 gclass470_0)
	{
		this.SetJsonConverter7769_9894(gclass470_0);
	}

	// Token: 0x06000CE7 RID: 3303 RVA: 0x0000E4E4 File Offset: 0x0000C6E4
	public bool GetFlag7770_9897()
	{
		return this.flag5;
	}

	// Token: 0x06000CE8 RID: 3304 RVA: 0x0000E4EC File Offset: 0x0000C6EC
	public void SetFlag7770_9898(bool bool_0)
	{
		this.flag5 = bool_0;
	}

	// Token: 0x06000CE9 RID: 3305 RVA: 0x0000E4F5 File Offset: 0x0000C6F5
	public bool GetFlag7771_9899()
	{
		return this.flag6;
	}

	// Token: 0x06000CEA RID: 3306 RVA: 0x0000E4FD File Offset: 0x0000C6FD
	public void SetFlag7771_9900(bool bool_0)
	{
		this.flag6 = bool_0;
	}

	// Token: 0x06000CEB RID: 3307 RVA: 0x0000E506 File Offset: 0x0000C706
	public bool GetFlag7772_9901()
	{
		return this.flag7;
	}

	// Token: 0x06000CEC RID: 3308 RVA: 0x0000E50E File Offset: 0x0000C70E
	public void SetFlag7772_9902(bool bool_0)
	{
		this.flag7 = bool_0;
	}

	// Token: 0x06000CED RID: 3309 RVA: 0x0000E517 File Offset: 0x0000C717
	public bool GetFlag7773_9903()
	{
		return this.flag8;
	}

	// Token: 0x06000CEE RID: 3310 RVA: 0x0000E51F File Offset: 0x0000C71F
	public void SetFlag7773_9904(bool bool_0)
	{
		this.flag8 = bool_0;
	}

	// Token: 0x06000CEF RID: 3311 RVA: 0x0000E528 File Offset: 0x0000C728
	public object Method9905()
	{
		if (!this.flag2)
		{
			return null;
		}
		return this.value2;
	}

	// Token: 0x06000CF0 RID: 3312 RVA: 0x0000E53A File Offset: 0x0000C73A
	public void Method9906(object object_0)
	{
		this.flag2 = true;
		this.value2 = object_0;
	}

	// Token: 0x06000CF1 RID: 3313 RVA: 0x0000E54A File Offset: 0x0000C74A
	internal object Method9907()
	{
		if (this.type2 == null)
		{
			return null;
		}
		if (!this.flag2 && !this.flag3)
		{
			this.value2 = GClass279.GetDefaultValue(this.type2);
			this.flag3 = true;
		}
		return this.value2;
	}

	// Token: 0x06000CF2 RID: 3314 RVA: 0x0000E58A File Offset: 0x0000C78A
	public GEnum27 Method9908()
	{
		return this.nullable2.GetValueOrDefault();
	}

	// Token: 0x06000CF3 RID: 3315 RVA: 0x0000E597 File Offset: 0x0000C797
	public void SetNullable7756_9909(GEnum27 genum27_0)
	{
		this.nullable2 = new GEnum27?(genum27_0);
	}

	// Token: 0x06000CF4 RID: 3316 RVA: 0x0000E5A5 File Offset: 0x0000C7A5
	public bool Method9910()
	{
		return this.nullable2 != null;
	}

	// Token: 0x06000CF5 RID: 3317 RVA: 0x0000E5B2 File Offset: 0x0000C7B2
	public bool? GetNullable7774_9911()
	{
		return this.nullable4;
	}

	// Token: 0x06000CF6 RID: 3318 RVA: 0x0000E5BA File Offset: 0x0000C7BA
	public void SetNullable7774_9912(bool? nullable_0)
	{
		this.nullable4 = nullable_0;
	}

	// Token: 0x06000CF7 RID: 3319 RVA: 0x0000E5C3 File Offset: 0x0000C7C3
	public GEnum24? GetNullable7775_9913()
	{
		return this.nullable5;
	}

	// Token: 0x06000CF8 RID: 3320 RVA: 0x0000E5CB File Offset: 0x0000C7CB
	public void SetNullable7775_9914(GEnum24? nullable_0)
	{
		this.nullable5 = nullable_0;
	}

	// Token: 0x06000CF9 RID: 3321 RVA: 0x0000E5D4 File Offset: 0x0000C7D4
	public GEnum17? GetNullable7776_9915()
	{
		return this.nullable6;
	}

	// Token: 0x06000CFA RID: 3322 RVA: 0x0000E5DC File Offset: 0x0000C7DC
	public void SetNullable7776_9916(GEnum17? nullable_0)
	{
		this.nullable6 = nullable_0;
	}

	// Token: 0x06000CFB RID: 3323 RVA: 0x0000E5E5 File Offset: 0x0000C7E5
	public GEnum26? GetNullable7777_9917()
	{
		return this.nullable7;
	}

	// Token: 0x06000CFC RID: 3324 RVA: 0x0000E5ED File Offset: 0x0000C7ED
	public void SetNullable7777_9918(GEnum26? nullable_0)
	{
		this.nullable7 = nullable_0;
	}

	// Token: 0x06000CFD RID: 3325 RVA: 0x0000E5F6 File Offset: 0x0000C7F6
	public GEnum25? GetNullable7778_9919()
	{
		return this.nullable8;
	}

	// Token: 0x06000CFE RID: 3326 RVA: 0x0000E5FE File Offset: 0x0000C7FE
	public void SetNullable7778_9920(GEnum25? nullable_0)
	{
		this.nullable8 = nullable_0;
	}

	// Token: 0x06000CFF RID: 3327 RVA: 0x0000E607 File Offset: 0x0000C807
	public GEnum30? GetNullable7779_9921()
	{
		return this.nullable9;
	}

	// Token: 0x06000D00 RID: 3328 RVA: 0x0000E60F File Offset: 0x0000C80F
	public void SetNullable7779_9922(GEnum30? nullable_0)
	{
		this.nullable9 = nullable_0;
	}

	// Token: 0x06000D01 RID: 3329 RVA: 0x0000E618 File Offset: 0x0000C818
	[GAttribute18(1)]
	public override string ToString()
	{
		return this.GetText7760_9879() ?? string.Empty;
	}

	// Token: 0x06000D02 RID: 3330 RVA: 0x0000E629 File Offset: 0x0000C829
	public GClass470 GetJsonConverter7784_9923()
	{
		return this.jsonConverter3;
	}

	// Token: 0x06000D03 RID: 3331 RVA: 0x0000E631 File Offset: 0x0000C831
	public void SetJsonConverter7784_9924(GClass470 gclass470_0)
	{
		this.jsonConverter3 = gclass470_0;
	}

	// Token: 0x06000D04 RID: 3332 RVA: 0x0000E63A File Offset: 0x0000C83A
	public bool? GetNullable7785_9925()
	{
		return this.nullable10;
	}

	// Token: 0x06000D05 RID: 3333 RVA: 0x0000E642 File Offset: 0x0000C842
	public void SetNullable7785_9926(bool? nullable_0)
	{
		this.nullable10 = nullable_0;
	}

	// Token: 0x06000D06 RID: 3334 RVA: 0x0000E64B File Offset: 0x0000C84B
	public GEnum30? GetNullable7786_9927()
	{
		return this.nullable11;
	}

	// Token: 0x06000D07 RID: 3335 RVA: 0x0000E653 File Offset: 0x0000C853
	public void SetNullable7786_9928(GEnum30? nullable_0)
	{
		this.nullable11 = nullable_0;
	}

	// Token: 0x06000D08 RID: 3336 RVA: 0x0000E65C File Offset: 0x0000C85C
	public GEnum26? GetNullable7787_9929()
	{
		return this.nullable12;
	}

	// Token: 0x06000D09 RID: 3337 RVA: 0x0000E664 File Offset: 0x0000C864
	public void SetNullable7787_9930(GEnum26? nullable_0)
	{
		this.nullable12 = nullable_0;
	}

	// Token: 0x06000D0A RID: 3338 RVA: 0x0005E9DC File Offset: 0x0005CBDC
	[GAttribute18(1)]
	internal void Method9931(GClass92 gclass92_0)
	{
		string text7760_ = this.GetText7760_9879();
		if (this.flag4)
		{
			gclass92_0.WritePropertyName(text7760_, false);
			return;
		}
		gclass92_0.WritePropertyName(text7760_);
	}

	// Token: 0x04000642 RID: 1602
	internal GEnum27? nullable2;

	// Token: 0x04000643 RID: 1603
	internal bool flag2;

	// Token: 0x04000644 RID: 1604
	private object value2;

	// Token: 0x04000645 RID: 1605
	private bool flag3;

	// Token: 0x04000646 RID: 1606
	private string text2;

	// Token: 0x04000647 RID: 1607
	internal bool flag4;

	// Token: 0x04000648 RID: 1608
	private Type type2;

	// Token: 0x04000649 RID: 1609
	private GClass262 serializerContractBase2;

	// Token: 0x0400064A RID: 1610
	private Type type3;

	// Token: 0x0400064B RID: 1611
	private int? nullable3;

	// Token: 0x0400064C RID: 1612
	private string text3;

	// Token: 0x0400064D RID: 1613
	private GInterface12 _recoveredType13467767;

	// Token: 0x0400064E RID: 1614
	private GInterface13 _recoveredType13917768;

	// Token: 0x0400064F RID: 1615
	private GClass470 jsonConverter2;

	// Token: 0x04000650 RID: 1616
	private bool flag5;

	// Token: 0x04000651 RID: 1617
	private bool flag6;

	// Token: 0x04000652 RID: 1618
	private bool flag7;

	// Token: 0x04000653 RID: 1619
	private bool flag8;

	// Token: 0x04000654 RID: 1620
	private bool? nullable4;

	// Token: 0x04000655 RID: 1621
	private GEnum24? nullable5;

	// Token: 0x04000656 RID: 1622
	private GEnum17? nullable6;

	// Token: 0x04000657 RID: 1623
	private GEnum26? nullable7;

	// Token: 0x04000658 RID: 1624
	private GEnum25? nullable8;

	// Token: 0x04000659 RID: 1625
	private GEnum30? nullable9;

	// Token: 0x0400065A RID: 1626
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	private Predicate<object> predicate;

	// Token: 0x0400065B RID: 1627
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	private Predicate<object> predicate2;

	// Token: 0x0400065C RID: 1628
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	private Predicate<object> predicate3;

	// Token: 0x0400065D RID: 1629
	[GAttribute17(new byte[]
	{
		2,
		1,
		2
	})]
	private Action<object, object> action;

	// Token: 0x0400065E RID: 1630
	private GClass470 jsonConverter3;

	// Token: 0x0400065F RID: 1631
	private bool? nullable10;

	// Token: 0x04000660 RID: 1632
	private GEnum30? nullable11;

	// Token: 0x04000661 RID: 1633
	private GEnum26? nullable12;
}
