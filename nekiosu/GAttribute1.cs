using System;
using System.Runtime.InteropServices;

// Token: 0x020000F4 RID: 244
[AttributeUsage(AttributeTargets.All, AllowMultiple = false)]
[ComVisible(false)]
public sealed class GAttribute1 : GAttribute0
{
	// Token: 0x17000076 RID: 118
	// (get) Token: 0x06000869 RID: 2153 RVA: 0x0000B536 File Offset: 0x00009736
	// (set) Token: 0x0600086A RID: 2154 RVA: 0x0000B53E File Offset: 0x0000973E
	public GEnum46 RecoveredType19324814
	{
		get
		{
			return this._recoveredType19324810;
		}
		set
		{
			this._recoveredType19324810 = value;
		}
	}

	// Token: 0x17000077 RID: 119
	// (get) Token: 0x0600086B RID: 2155 RVA: 0x0000B547 File Offset: 0x00009747
	// (set) Token: 0x0600086C RID: 2156 RVA: 0x0000B554 File Offset: 0x00009754
	public GEnum35 RecoveredType09354815
	{
		get
		{
			return this.nullable.GetValueOrDefault();
		}
		set
		{
			this.nullable = new GEnum35?(value);
		}
	}

	// Token: 0x17000078 RID: 120
	// (get) Token: 0x0600086D RID: 2157 RVA: 0x0000B562 File Offset: 0x00009762
	// (set) Token: 0x0600086E RID: 2158 RVA: 0x0000B56F File Offset: 0x0000976F
	public GEnum24 RecoveredType11884816
	{
		get
		{
			return this.nullable3.GetValueOrDefault();
		}
		set
		{
			this.nullable3 = new GEnum24?(value);
		}
	}

	// Token: 0x17000079 RID: 121
	// (get) Token: 0x0600086F RID: 2159 RVA: 0x0000B57D File Offset: 0x0000977D
	// (set) Token: 0x06000870 RID: 2160 RVA: 0x0000B58A File Offset: 0x0000978A
	public GEnum27 RecoveredType07394817
	{
		get
		{
			return this.nullable2.GetValueOrDefault();
		}
		set
		{
			this.nullable2 = new GEnum27?(value);
		}
	}

	// Token: 0x06000871 RID: 2161 RVA: 0x0000B598 File Offset: 0x00009798
	public GAttribute1()
	{
	}

	// Token: 0x06000872 RID: 2162 RVA: 0x0000B5A0 File Offset: 0x000097A0
	public GAttribute1(GEnum46 genum46_0)
	{
		this.RecoveredType19324814 = genum46_0;
	}

	// Token: 0x06000873 RID: 2163 RVA: 0x0000B5AF File Offset: 0x000097AF
	[GAttribute18(1)]
	public GAttribute1(string string_0) : base(string_0)
	{
	}

	// Token: 0x040004BB RID: 1211
	private GEnum46 _recoveredType19324810;

	// Token: 0x040004BC RID: 1212
	internal GEnum35? nullable;

	// Token: 0x040004BD RID: 1213
	internal GEnum27? nullable2;

	// Token: 0x040004BE RID: 1214
	internal GEnum24? nullable3;
}
