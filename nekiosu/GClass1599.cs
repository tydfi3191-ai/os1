using System;
using System.Collections.Generic;

// Token: 0x02000A65 RID: 2661
public sealed class GClass1599 : GClass1596, GInterface60
{
	// Token: 0x060049B3 RID: 18867 RVA: 0x00033ACA File Offset: 0x00031CCA
	internal bool method_1()
	{
		return this.bool_0;
	}

	// Token: 0x060049B4 RID: 18868 RVA: 0x00033AD2 File Offset: 0x00031CD2
	private void method_2(bool bool_1)
	{
		if (bool_1 != this.bool_0 && this.IsActive())
		{
			GClass1328.smethod_13();
		}
		this.bool_0 = bool_1;
	}

	// Token: 0x060049B5 RID: 18869 RVA: 0x001DEA6C File Offset: 0x001DCC6C
	internal override bool Initialize()
	{
		if (!base.Initialize())
		{
			return false;
		}
		try
		{
			GStruct175 gstruct = new GStruct175
			{
				genum248_0 = (GEnum248)1,
				genum247_0 = (GEnum247)2,
				genum256_0 = (GEnum256)0,
				intptr_0 = GClass1596.intptr_0
			};
			if (!GClass1568.RegisterRawInputDevices(new GStruct175[]
			{
				gstruct
			}, 1, sizeof(GStruct175)))
			{
				return false;
			}
		}
		catch
		{
		}
		GClass1596.smethod_2(new GDelegate136(this.method_3));
		return true;
	}

	// Token: 0x060049B6 RID: 18870 RVA: 0x00033AF1 File Offset: 0x00031CF1
	internal override void Dispose()
	{
		GClass1596.smethod_3(new GDelegate136(this.method_3));
		base.Dispose();
	}

	// Token: 0x060049B7 RID: 18871 RVA: 0x001DEAFC File Offset: 0x001DCCFC
	private void method_3(GStruct177 gstruct177_0)
	{
		GStruct179 gstruct179_ = gstruct177_0.gstruct179_0;
		float num = (float)GClass1486.gclass1492_4;
		this.method_2((gstruct179_.genum261_0 & (GEnum261)1) > (GEnum261)0);
		if (this.method_1())
		{
			if (GClass1486.gclass1491_141)
			{
				this.gstruct84_0.X = ((float)(gstruct179_.int_0 - 32768) * num + 32768f) / 65536f * (float)GClass1187.gclass1433_0.int_0;
				this.gstruct84_0.Y = ((float)(gstruct179_.int_1 - 32768) * num + 32768f) / 65536f * (float)GClass1187.gclass1433_0.int_1;
			}
			else
			{
				this.gstruct84_0 = GClass1599.smethod_4(gstruct179_) - new GStruct84((float)GClass1187.rectangle_0.X, (float)GClass1187.rectangle_0.Y);
				this.gstruct84_0.X = (this.gstruct84_0.X - (float)(GClass1187.gclass1433_0.int_0 / 2)) * num + (float)(GClass1187.gclass1433_0.int_0 / 2);
				this.gstruct84_0.Y = (this.gstruct84_0.Y - (float)(GClass1187.gclass1433_0.int_1 / 2)) * num + (float)(GClass1187.gclass1433_0.int_1 / 2);
			}
		}
		else
		{
			this.gstruct84_0.X = this.gstruct84_0.X + (float)gstruct179_.int_0 * num;
			this.gstruct84_0.Y = this.gstruct84_0.Y + (float)gstruct179_.int_1 * num;
		}
		if (GClass1328.bool_26)
		{
			this.gstruct84_0.X = GClass1614.smethod_18(this.gstruct84_0.X, 0f, (float)(GClass1187.gclass1433_0.int_0 - 1));
			this.gstruct84_0.Y = GClass1614.smethod_18(this.gstruct84_0.Y, 0f, (float)(GClass1187.gclass1433_0.int_1 - 1));
		}
		this.list_1.Add(this.gstruct84_0);
		this.int_1++;
		this.double_0 += (double)(GClass1187.stopwatch_0.ElapsedMilliseconds - this.long_0);
	}

	// Token: 0x060049B8 RID: 18872 RVA: 0x001DED14 File Offset: 0x001DCF14
	internal static GStruct84 smethod_4(GStruct179 gstruct179_0)
	{
		GStruct83 gstruct = ((gstruct179_0.genum261_0 & (GEnum261)2) > (GEnum261)0) ? GClass1596.gstruct83_0 : new GStruct83(GClass1187.point_0.X, GClass1187.point_0.Y, GClass1187.size_0.Width, GClass1187.size_0.Height);
		return new GStruct84((float)gstruct179_0.int_0 / 65536f * (float)gstruct.Width + (float)gstruct.X, (float)gstruct179_0.int_1 / 65536f * (float)gstruct.Height + (float)gstruct.Y);
	}

	// Token: 0x060049B9 RID: 18873 RVA: 0x001DEDA0 File Offset: 0x001DCFA0
	private void method_4()
	{
		if (this.int_1 > 0)
		{
			this.double_0 /= (double)this.int_1;
		}
		float num = (float)Math.Pow(0.9, GClass1187.double_0);
		GClass1340.float_0 = GClass1340.float_0 * num + (1f - num) * ((float)this.int_1 / (float)GClass1187.double_8 * 1000f);
		GClass1340.int_0 = this.int_1;
		GClass1340.int_1 = (int)Math.Round(this.double_0);
		GClass1340.long_0 = this.long_0;
		this.int_1 = 0;
		this.double_0 = 0.0;
		this.long_0 = GClass1187.stopwatch_0.ElapsedMilliseconds;
	}

	// Token: 0x060049BA RID: 18874 RVA: 0x001DEE58 File Offset: 0x001DD058
	internal override void Update(bool bool_1)
	{
		this.method_4();
		this.list_0.Clear();
		this.list_0.AddRange(this.list_1);
		this.list_1.Clear();
		GStruct82 gstruct82_ = new GStruct82((int)Math.Round((double)this.gstruct84_0.X), (int)Math.Round((double)this.gstruct84_0.Y));
		if (bool_1 && !this.method_1() && !GClass1340.smethod_24(gstruct82_, 1))
		{
			GStruct82 gstruct = GClass1340.smethod_15();
			if (!GClass1340.smethod_24(gstruct, 0))
			{
				this.gstruct84_0.X = (float)gstruct.X;
				this.gstruct84_0.Y = (float)gstruct.Y;
				return;
			}
			GClass1340.smethod_14(gstruct82_, false);
		}
	}

	// Token: 0x060049BB RID: 18875 RVA: 0x00033B0A File Offset: 0x00031D0A
	public void SetPosition(GStruct84 gstruct84_1)
	{
		this.gstruct84_0 = gstruct84_1;
	}

	// Token: 0x060049BC RID: 18876 RVA: 0x00033B13 File Offset: 0x00031D13
	public GStruct84 GetPosition()
	{
		return this.gstruct84_0;
	}

	// Token: 0x060049BD RID: 18877 RVA: 0x001DDD58 File Offset: 0x001DBF58
	public GEnum103? GetLeftButton()
	{
		return null;
	}

	// Token: 0x060049BE RID: 18878 RVA: 0x001DDD58 File Offset: 0x001DBF58
	public GEnum103? GetRightButton()
	{
		return null;
	}

	// Token: 0x060049BF RID: 18879 RVA: 0x001DDD58 File Offset: 0x001DBF58
	public GEnum103? GetMiddleButton()
	{
		return null;
	}

	// Token: 0x060049C0 RID: 18880 RVA: 0x001DDD58 File Offset: 0x001DBF58
	public GEnum103? GetBackButton()
	{
		return null;
	}

	// Token: 0x060049C1 RID: 18881 RVA: 0x001DDD58 File Offset: 0x001DBF58
	public GEnum103? GetForwardButton()
	{
		return null;
	}

	// Token: 0x060049C2 RID: 18882 RVA: 0x00033B1B File Offset: 0x00031D1B
	public List<GStruct84> GetPositionHistory()
	{
		return this.list_0;
	}

	// Token: 0x060049C3 RID: 18883 RVA: 0x001DEF0C File Offset: 0x001DD10C
	internal override bool IsActive()
	{
		return GClass1486.gclass1491_135 && GClass1187.gclass1187_0.method_1() && !GClass1340.bool_6 && (this.method_1() || (!GClass1340.bool_5 && GClass1340.smethod_24(GClass1340.smethod_16(), 1)));
	}

	// Token: 0x060049C4 RID: 18884 RVA: 0x00009E06 File Offset: 0x00008006
	internal override int GetPriority()
	{
		return 1;
	}

	// Token: 0x040036F5 RID: 14069
	private bool bool_0;

	// Token: 0x040036F6 RID: 14070
	private long long_0;

	// Token: 0x040036F7 RID: 14071
	private double double_0;

	// Token: 0x040036F8 RID: 14072
	private int int_1;

	// Token: 0x040036F9 RID: 14073
	private GStruct84 gstruct84_0 = GStruct84.One;

	// Token: 0x040036FA RID: 14074
	private List<GStruct84> list_0 = new List<GStruct84>();

	// Token: 0x040036FB RID: 14075
	private List<GStruct84> list_1 = new List<GStruct84>();
}
