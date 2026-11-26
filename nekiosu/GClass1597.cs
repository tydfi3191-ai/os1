using System;
using System.Collections.Generic;
using System.Drawing;

// Token: 0x02000A60 RID: 2656
public sealed class GClass1597 : GClass1596, GInterface60
{
	// Token: 0x06004965 RID: 18789 RVA: 0x001DDAE0 File Offset: 0x001DBCE0
	internal override bool Initialize()
	{
		if (!base.Initialize())
		{
			return false;
		}
		try
		{
			ushort num = GClass1568.GlobalAddAtom("MicrosoftTabletPenServiceProperty");
			if (num != 0)
			{
				GClass1568.SetProp(GClass1596.intptr_0, "MicrosoftTabletPenServiceProperty", 18415641);
			}
			GClass1568.GlobalDeleteAtom(num);
			GClass1568.RegisterTouchWindow(GClass1596.intptr_0, 2);
		}
		catch
		{
		}
		GClass1596.smethod_0(new GDelegate135(this.method_3));
		return true;
	}

	// Token: 0x06004966 RID: 18790 RVA: 0x000337E2 File Offset: 0x000319E2
	internal override void Dispose()
	{
		GClass1596.smethod_1(new GDelegate135(this.method_3));
		base.Dispose();
	}

	// Token: 0x06004967 RID: 18791 RVA: 0x000337FB File Offset: 0x000319FB
	internal override void Update(bool bool_2)
	{
		this.list_1.Clear();
		this.list_1.AddRange(this.list_2);
		this.list_2.Clear();
	}

	// Token: 0x06004968 RID: 18792 RVA: 0x00033824 File Offset: 0x00031A24
	private bool method_1()
	{
		return GClass567.bool_6 || GClass1328.smethod_0() || GClass1187.genum113_1 != GEnum113.Play;
	}

	// Token: 0x06004969 RID: 18793 RVA: 0x001DDB54 File Offset: 0x001DBD54
	private void method_2(GEnum103 genum103_2)
	{
		if (genum103_2 == GEnum103.Pressed)
		{
			this.bool_1 |= this.method_1();
		}
		if (this.bool_1)
		{
			this.genum103_0 = genum103_2;
		}
		else
		{
			this.genum103_1 = genum103_2;
		}
		if (genum103_2 == GEnum103.Pressed)
		{
			this.bool_1 = !this.bool_1;
		}
	}

	// Token: 0x0600496A RID: 18794 RVA: 0x001DDBA4 File Offset: 0x001DBDA4
	private void method_3(GStruct174 gstruct174_0)
	{
		Point point = GClass1187.smethod_0().PointToClient(gstruct174_0.point_2);
		GStruct82 gstruct = GClass1187.smethod_33();
		point.X -= gstruct.X;
		point.Y -= gstruct.Y;
		GStruct84 gstruct2 = new GStruct84((float)point.X, (float)point.Y);
		if ((gstruct174_0.genum254_0 & (GEnum254)65536U) != (GEnum254)0U && !this.list_0.Contains(gstruct174_0.int_0))
		{
			if (this.list_0.Count < 2)
			{
				this.method_2(GEnum103.Pressed);
			}
			this.int_1 = gstruct174_0.int_0;
			this.list_0.Add(gstruct174_0.int_0);
			this.dictionary_0.Add(gstruct174_0.int_0, gstruct2 / GClass1187.gclass1433_0.method_2());
		}
		if (this.int_1 == gstruct174_0.int_0)
		{
			this.point_0 = point;
			this.list_2.Add(gstruct2);
		}
		if ((gstruct174_0.genum254_0 & (GEnum254)262144U) == (GEnum254)0U && (gstruct174_0.genum254_0 & (GEnum254)2097152U) == (GEnum254)0U)
		{
			return;
		}
		if (this.list_0.Contains(gstruct174_0.int_0))
		{
			if (this.list_0.Count <= 2)
			{
				if (this.list_0.Count == 1)
				{
					this.genum103_0 = GEnum103.Released;
					this.genum103_1 = GEnum103.Released;
					this.bool_1 = true;
				}
				else
				{
					this.method_2(GEnum103.Released);
				}
			}
			this.list_0.Remove(gstruct174_0.int_0);
			this.dictionary_0.Remove(gstruct174_0.int_0);
		}
		this.int_1 = ((this.list_0.Count == 0) ? -1 : this.list_0[this.list_0.Count - 1]);
	}

	// Token: 0x0600496B RID: 18795 RVA: 0x00006E54 File Offset: 0x00005054
	public void SetPosition(GStruct84 gstruct84_0)
	{
	}

	// Token: 0x0600496C RID: 18796 RVA: 0x00033841 File Offset: 0x00031A41
	public GStruct84 GetPosition()
	{
		return new GStruct84((float)this.point_0.X, (float)this.point_0.Y);
	}

	// Token: 0x0600496D RID: 18797 RVA: 0x00033860 File Offset: 0x00031A60
	public GEnum103? GetLeftButton()
	{
		return new GEnum103?(this.genum103_0);
	}

	// Token: 0x0600496E RID: 18798 RVA: 0x0003386D File Offset: 0x00031A6D
	public GEnum103? GetRightButton()
	{
		return new GEnum103?(this.genum103_1);
	}

	// Token: 0x0600496F RID: 18799 RVA: 0x001DDD58 File Offset: 0x001DBF58
	public GEnum103? GetMiddleButton()
	{
		return null;
	}

	// Token: 0x06004970 RID: 18800 RVA: 0x001DDD58 File Offset: 0x001DBF58
	public GEnum103? GetBackButton()
	{
		return null;
	}

	// Token: 0x06004971 RID: 18801 RVA: 0x001DDD58 File Offset: 0x001DBF58
	public GEnum103? GetForwardButton()
	{
		return null;
	}

	// Token: 0x06004972 RID: 18802 RVA: 0x0003387A File Offset: 0x00031A7A
	public List<GStruct84> GetPositionHistory()
	{
		return this.list_1;
	}

	// Token: 0x06004973 RID: 18803 RVA: 0x001DDD70 File Offset: 0x001DBF70
	internal override bool IsActive()
	{
		bool flag;
		if (!(flag = (this.int_1 != -1)) && this.bool_0)
		{
			flag = true;
			this.bool_0 = false;
		}
		else if (flag)
		{
			this.bool_0 = true;
		}
		return flag && GClass1187.gclass1187_0.method_1() && !GClass1340.bool_5;
	}

	// Token: 0x06004974 RID: 18804 RVA: 0x0000A863 File Offset: 0x00008A63
	internal override int GetPriority()
	{
		return 2;
	}

	// Token: 0x040036BF RID: 14015
	internal Dictionary<int, GStruct84> dictionary_0 = new Dictionary<int, GStruct84>();

	// Token: 0x040036C0 RID: 14016
	private List<int> list_0 = new List<int>();

	// Token: 0x040036C1 RID: 14017
	private int int_1 = -1;

	// Token: 0x040036C2 RID: 14018
	private bool bool_0;

	// Token: 0x040036C3 RID: 14019
	private Point point_0;

	// Token: 0x040036C4 RID: 14020
	private List<GStruct84> list_1 = new List<GStruct84>();

	// Token: 0x040036C5 RID: 14021
	private List<GStruct84> list_2 = new List<GStruct84>();

	// Token: 0x040036C6 RID: 14022
	private GEnum103 genum103_0;

	// Token: 0x040036C7 RID: 14023
	private GEnum103 genum103_1;

	// Token: 0x040036C8 RID: 14024
	private bool bool_1 = true;
}
