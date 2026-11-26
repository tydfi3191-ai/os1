using System;
using System.Collections.Generic;

// Token: 0x02000A6E RID: 2670
public static class GClass1343
{
	// Token: 0x06004A04 RID: 18948 RVA: 0x00033C78 File Offset: 0x00031E78
	internal static bool smethod_0()
	{
		return GClass1343.gclass1605_0 != null;
	}

	// Token: 0x06004A05 RID: 18949 RVA: 0x001DF8CC File Offset: 0x001DDACC
	internal static bool smethod_1()
	{
		if (!GClass1486.gclass1491_117)
		{
			return false;
		}
		bool result;
		try
		{
			GClass1343.gclass1605_0 = new GClass1605();
			GClass1343.gclass1605_0.method_0();
			goto IL_51;
		}
		catch
		{
			GClass1233.smethod_4("Could not find Wiimote.  Please check connection then reenable in options.", GStruct88.Red, 8000, null);
			GClass1486.gclass1491_117.method_1(false);
			GClass1343.Disconnect();
			result = false;
		}
		return result;
		IL_51:
		GClass1233.smethod_4("Found Wiimote!", GStruct88.YellowGreen, 6000, null);
		GClass1343.gclass1605_0.method_17(true, true, true, true);
		return true;
	}

	// Token: 0x06004A06 RID: 18950 RVA: 0x00033C82 File Offset: 0x00031E82
	internal static void Disconnect()
	{
		if (GClass1343.gclass1605_0 != null)
		{
			GClass1343.gclass1605_0.method_17(false, false, false, false);
			GClass1343.gclass1605_0.Disconnect();
			GClass1343.gclass1605_0 = null;
		}
	}

	// Token: 0x06004A07 RID: 18951 RVA: 0x001DF960 File Offset: 0x001DDB60
	internal static bool smethod_2()
	{
		if (GClass1343.gclass1605_0 == null)
		{
			return false;
		}
		GClass1343.gclass469_0 = GClass1343.gclass1605_0.method_27();
		if (GClass1343.int_0 > 0 && GClass1343.int_0 <= GClass1187.int_2)
		{
			GClass1343.int_0 = -1;
			GClass1343.gclass1605_0.method_18(false);
		}
		return GClass1343.gclass469_0 != null;
	}

	// Token: 0x06004A08 RID: 18952 RVA: 0x00033CA9 File Offset: 0x00031EA9
	internal static void smethod_3(int int_1)
	{
		if (GClass1343.smethod_0())
		{
			GClass1343.gclass1605_0.method_18(true);
			GClass1343.int_0 = GClass1187.int_2 + int_1;
		}
	}

	// Token: 0x06004A09 RID: 18953 RVA: 0x001DF9B4 File Offset: 0x001DDBB4
	internal static void smethod_4(List<GEnum104> list_0)
	{
		if (!GClass1343.smethod_2())
		{
			return;
		}
		GClass1343.gstruct95_1 = GClass1343.gstruct95_0;
		GClass1343.gstruct95_0 = GClass1343.gclass469_0.ButtonState;
		GClass1343.gstruct112_1 = GClass1343.gstruct112_0;
		GClass1343.gstruct112_0 = GClass1343.gclass469_0.TaikoDrumState;
		if (GClass1519.bool_12)
		{
			GClass1343.gclass1605_0.method_17((GClass1519.int_17 & 3) == 0, GClass1519.int_17 % 4 == 1, GClass1519.int_17 % 4 == 2, GClass1519.int_17 % 4 == 3);
		}
		bool flag = (!GClass1343.gstruct112_1.InnerLeft && GClass1343.gstruct112_0.InnerLeft) || (!GClass1343.gstruct95_1.Down && GClass1343.gstruct95_0.Down);
		bool flag2 = (!GClass1343.gstruct112_1.InnerRight && GClass1343.gstruct112_0.InnerRight) || (!GClass1343.gstruct95_1.One && GClass1343.gstruct95_0.One);
		bool flag3 = (!GClass1343.gstruct112_1.OuterLeft && GClass1343.gstruct112_0.OuterLeft) || (!GClass1343.gstruct95_1.Up && GClass1343.gstruct95_0.Up);
		bool flag4 = (!GClass1343.gstruct112_1.OuterRight && GClass1343.gstruct112_0.OuterRight) || (!GClass1343.gstruct95_1.Two && GClass1343.gstruct95_0.Two);
		if (!GClass1328.smethod_0())
		{
			GClass1328.bool_4 = (GClass1328.bool_4 || flag);
			GClass1328.bool_6 = (GClass1328.bool_6 || flag2);
			GClass1328.bool_19 = (GClass1328.bool_19 || flag3);
			GClass1328.bool_21 = (GClass1328.bool_21 || flag4);
			GClass1328.bool_3 |= (GClass1343.gstruct112_0.InnerLeft || GClass1343.gstruct95_0.Down);
			GClass1328.bool_5 |= (GClass1343.gstruct112_0.InnerRight || GClass1343.gstruct95_0.One);
			GClass1328.bool_18 |= (GClass1343.gstruct112_0.OuterLeft || GClass1343.gstruct95_0.Up);
			GClass1328.bool_20 |= (GClass1343.gstruct112_0.OuterRight || GClass1343.gstruct95_0.Two);
		}
		GEnum113 genum113_ = GClass1187.genum113_1;
		if (genum113_ != GEnum113.Menu)
		{
			if (genum113_ != GEnum113.Play)
			{
				if (genum113_ == GEnum113.SelectPlay)
				{
					if (!GClass1343.gstruct112_0.InnerLeft && !GClass1343.gstruct112_0.InnerRight && !GClass1343.gstruct95_0.Two)
					{
						if (!GClass1343.gstruct112_1.OuterLeft && !GClass1343.gstruct95_0.Up && !GClass1343.gstruct95_0.Right)
						{
							if (GClass1343.gstruct112_1.OuterRight || GClass1343.gstruct95_0.Down || GClass1343.gstruct95_0.Left)
							{
								list_0.Add(GEnum104.Down);
							}
						}
						else
						{
							list_0.Add(GEnum104.Up);
						}
					}
					else
					{
						list_0.Add(GEnum104.Enter);
					}
					if (GClass1343.gstruct95_0.B || GClass1343.gstruct95_0.One)
					{
						list_0.Add(GEnum104.Escape);
					}
				}
			}
			else
			{
				if (GClass1343.gclass469_0.BalanceBoardState.CenterOfGravity.X < 0f || GClass1343.gstruct95_0.Left)
				{
					list_0.Add(GClass1338.smethod_7(GEnum189.FruitsLeft));
				}
				if (GClass1343.gclass469_0.BalanceBoardState.CenterOfGravity.X > 0f || GClass1343.gstruct95_0.Right)
				{
					list_0.Add(GClass1338.smethod_7(GEnum189.FruitsRight));
				}
				if (GClass1343.gstruct95_0.A || GClass1343.gstruct95_0.B)
				{
					list_0.Add(GClass1338.smethod_7(GEnum189.FruitsDash));
				}
			}
		}
		else
		{
			if ((flag || flag2) && GClass1187.genum102_0 == (GEnum102)2)
			{
				GClass567.smethod_1(GEnum149.Taiko);
				GClass1187.SetMode(GEnum113.SelectPlay, false);
				GClass1519.smethod_27("menuhit", 1f, (GEnum199)3);
			}
			if (GClass1343.gstruct95_0.A && GClass1187.genum102_0 == (GEnum102)2)
			{
				GClass567.smethod_1(GEnum149.Taiko);
				GClass1187.SetMode(GEnum113.SelectPlay, false);
				GClass1519.smethod_27("menuhit", 1f, (GEnum199)3);
			}
			if (GClass1343.gstruct95_0.B)
			{
				list_0.Add(GEnum104.Escape);
			}
		}
		if (GClass1343.gstruct95_0.Plus || (GClass567.bool_6 && GClass1343.gstruct95_0.Up) || GClass1343.gstruct95_0.Right)
		{
			list_0.Add(GEnum104.Up);
		}
		if (GClass1343.gstruct95_0.Minus || (GClass567.bool_6 && GClass1343.gstruct95_0.Down) || GClass1343.gstruct95_0.Left)
		{
			list_0.Add(GEnum104.Down);
		}
		if (GClass1343.gstruct95_0.Home)
		{
			list_0.Add(GEnum104.Escape);
		}
		if (GClass1343.gstruct95_0.A)
		{
			if (GClass567.bool_0 && !GClass567.bool_6)
			{
				list_0.Add(GEnum104.Escape);
				return;
			}
			if (GClass1187.genum113_1 == GEnum113.Play && !GClass567.bool_6)
			{
				list_0.Add(GClass1338.smethod_7(GEnum189.Skip));
				return;
			}
			list_0.Add(GEnum104.Enter);
		}
	}

	// Token: 0x0400371A RID: 14106
	private static int int_0;

	// Token: 0x0400371B RID: 14107
	internal static GClass1605 gclass1605_0;

	// Token: 0x0400371C RID: 14108
	private static GClass469 gclass469_0;

	// Token: 0x0400371D RID: 14109
	private static GStruct112 gstruct112_0;

	// Token: 0x0400371E RID: 14110
	private static GStruct112 gstruct112_1;

	// Token: 0x0400371F RID: 14111
	private static GStruct95 gstruct95_0;

	// Token: 0x04003720 RID: 14112
	private static GStruct95 gstruct95_1;
}
