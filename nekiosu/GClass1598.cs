using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x02000A64 RID: 2660
public sealed class GClass1598 : GClass1596
{
	// Token: 0x060049A9 RID: 18857 RVA: 0x001DE91C File Offset: 0x001DCB1C
	public void method_1()
	{
		if (this.bool_1)
		{
			return;
		}
		try
		{
			GStruct175 gstruct = this.method_3();
			GClass1566 gclass = GClass1187.gclass1187_0.method_3() as GClass1566;
			gstruct.genum256_0 = (GEnum256)512;
			gstruct.intptr_0 = gclass.GetWindowHandle();
			GClass1568.RegisterRawInputDevices(new GStruct175[]
			{
				gstruct
			}, 1, sizeof(GStruct175));
			this.bool_1 = true;
		}
		catch
		{
		}
	}

	// Token: 0x060049AA RID: 18858 RVA: 0x001DE99C File Offset: 0x001DCB9C
	public void method_2()
	{
		if (!this.bool_1)
		{
			return;
		}
		try
		{
			GStruct175 gstruct = this.method_3();
			gstruct.genum256_0 = (GEnum256)1;
			gstruct.intptr_0 = IntPtr.Zero;
			GClass1568.RegisterRawInputDevices(new GStruct175[]
			{
				gstruct
			}, 1, sizeof(GStruct175));
			this.bool_1 = false;
		}
		catch
		{
		}
	}

	// Token: 0x060049AB RID: 18859 RVA: 0x001DEA08 File Offset: 0x001DCC08
	private GStruct175 method_3()
	{
		return new GStruct175
		{
			genum248_0 = (GEnum248)1,
			genum247_0 = (GEnum247)6
		};
	}

	// Token: 0x060049AC RID: 18860 RVA: 0x00033A99 File Offset: 0x00031C99
	internal override void Dispose()
	{
		this.method_2();
		base.Dispose();
	}

	// Token: 0x060049AD RID: 18861
	[DllImport("user32.dll")]
	private static extern uint MapVirtualKey(uint uint_0, uint uint_1);

	// Token: 0x060049AE RID: 18862 RVA: 0x001DEA30 File Offset: 0x001DCC30
	public GStruct172 method_4()
	{
		GStruct172 result = default(GStruct172);
		for (int i = 0; i < this.bool_0.Length; i++)
		{
			if (this.bool_0[i])
			{
				result.method_0(i);
			}
		}
		return result;
	}

	// Token: 0x060049AF RID: 18863 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void Update(bool bool_2)
	{
	}

	// Token: 0x060049B0 RID: 18864 RVA: 0x000090C4 File Offset: 0x000072C4
	internal override bool IsActive()
	{
		return false;
	}

	// Token: 0x060049B1 RID: 18865 RVA: 0x0000A863 File Offset: 0x00008A63
	internal override int GetPriority()
	{
		return 2;
	}

	// Token: 0x040036F2 RID: 14066
	private Dictionary<uint, uint> dictionary_0 = new Dictionary<uint, uint>();

	// Token: 0x040036F3 RID: 14067
	private bool[] bool_0 = new bool[256];

	// Token: 0x040036F4 RID: 14068
	private bool bool_1;
}
