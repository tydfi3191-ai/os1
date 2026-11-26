using System;
using System.Collections.Generic;

// Token: 0x02000A68 RID: 2664
public sealed class GClass1600 : GClass1593, GInterface60
{
	// Token: 0x060049D7 RID: 18903 RVA: 0x00033B8A File Offset: 0x00031D8A
	internal override bool Initialize()
	{
		this.gstruct82_0 = GClass1340.smethod_15();
		return true;
	}

	// Token: 0x060049D8 RID: 18904 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void Dispose()
	{
	}

	// Token: 0x060049D9 RID: 18905 RVA: 0x001DEF58 File Offset: 0x001DD158
	internal override void Update(bool bool_1)
	{
		GStruct82 gstruct = GClass1340.smethod_15();
		if (!bool_1)
		{
			this.bool_0 = false;
			this.gstruct84_0.X = this.gstruct84_0.X + (float)(gstruct.X - this.gstruct82_0.X);
			this.gstruct84_0.Y = this.gstruct84_0.Y + (float)(gstruct.Y - this.gstruct82_0.Y);
			this.gstruct82_0 = gstruct;
			return;
		}
		this.gstruct82_0 = gstruct;
		if (!this.bool_0)
		{
			if (GClass1187.long_1 != 0L && GClass1340.smethod_24(gstruct, 0))
			{
				GClass1340.smethod_14(new GStruct82((int)Math.Round((double)this.gstruct84_0.X), (int)Math.Round((double)this.gstruct84_0.Y)), true);
				gstruct = GClass1340.smethod_15();
			}
			else
			{
				this.gstruct84_0.X = (float)gstruct.X;
				this.gstruct84_0.Y = (float)gstruct.Y;
			}
		}
		this.bool_0 = true;
		if (GClass1486.gclass1492_4 != 1.0 && !GClass1340.bool_5 && !GClass1486.gclass1491_135)
		{
			GStruct82 gstruct2 = new GStruct82((int)Math.Round((double)this.gstruct84_0.X), (int)Math.Round((double)this.gstruct84_0.Y));
			if (GClass1340.smethod_24(new GStruct82(gstruct.X, gstruct.Y), 0))
			{
				this.gstruct84_0.X = this.gstruct84_0.X + (float)(gstruct.X - gstruct2.X) * (float)GClass1486.gclass1492_4;
				this.gstruct84_0.Y = this.gstruct84_0.Y + (float)(gstruct.Y - gstruct2.Y) * (float)GClass1486.gclass1492_4;
				gstruct2 = new GStruct82((int)Math.Round((double)this.gstruct84_0.X), (int)Math.Round((double)this.gstruct84_0.Y));
			}
			else
			{
				this.gstruct84_0.X = (float)gstruct.X;
				this.gstruct84_0.Y = (float)gstruct.Y;
				gstruct2 = new GStruct82(gstruct.X, gstruct.Y);
			}
			GClass1340.smethod_14(gstruct2, false);
			gstruct = GClass1340.smethod_15();
			if (gstruct2.X != gstruct.X)
			{
				this.gstruct84_0.X = this.gstruct84_0.X + (float)(gstruct.X - gstruct2.X);
			}
			if (gstruct2.Y != gstruct.Y)
			{
				this.gstruct84_0.Y = this.gstruct84_0.Y + (float)(gstruct.Y - gstruct2.Y);
				return;
			}
		}
		else
		{
			this.gstruct84_0.X = (float)gstruct.X;
			this.gstruct84_0.Y = (float)gstruct.Y;
		}
	}

	// Token: 0x060049DA RID: 18906 RVA: 0x00033B98 File Offset: 0x00031D98
	public void SetPosition(GStruct84 gstruct84_1)
	{
		this.gstruct84_0 = gstruct84_1;
		this.bool_0 = false;
	}

	// Token: 0x060049DB RID: 18907 RVA: 0x00033BA8 File Offset: 0x00031DA8
	public GStruct84 GetPosition()
	{
		return this.gstruct84_0;
	}

	// Token: 0x060049DC RID: 18908 RVA: 0x001DDD58 File Offset: 0x001DBF58
	public GEnum103? GetLeftButton()
	{
		return null;
	}

	// Token: 0x060049DD RID: 18909 RVA: 0x001DDD58 File Offset: 0x001DBF58
	public GEnum103? GetRightButton()
	{
		return null;
	}

	// Token: 0x060049DE RID: 18910 RVA: 0x001DDD58 File Offset: 0x001DBF58
	public GEnum103? GetMiddleButton()
	{
		return null;
	}

	// Token: 0x060049DF RID: 18911 RVA: 0x001DDD58 File Offset: 0x001DBF58
	public GEnum103? GetBackButton()
	{
		return null;
	}

	// Token: 0x060049E0 RID: 18912 RVA: 0x001DDD58 File Offset: 0x001DBF58
	public GEnum103? GetForwardButton()
	{
		return null;
	}

	// Token: 0x060049E1 RID: 18913 RVA: 0x00033BB0 File Offset: 0x00031DB0
	public List<GStruct84> GetPositionHistory()
	{
		return new List<GStruct84>();
	}

	// Token: 0x060049E2 RID: 18914 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool IsActive()
	{
		return true;
	}

	// Token: 0x060049E3 RID: 18915 RVA: 0x000090C4 File Offset: 0x000072C4
	internal override int GetPriority()
	{
		return 0;
	}

	// Token: 0x040036FE RID: 14078
	private bool bool_0;

	// Token: 0x040036FF RID: 14079
	private GStruct84 gstruct84_0 = GStruct84.One;

	// Token: 0x04003700 RID: 14080
	private GStruct82 gstruct82_0;
}
