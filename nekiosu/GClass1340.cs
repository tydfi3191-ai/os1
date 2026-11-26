using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

// Token: 0x02000A61 RID: 2657
public static class GClass1340
{
	// Token: 0x06004976 RID: 18806 RVA: 0x00033882 File Offset: 0x00031A82
	internal static bool smethod_0()
	{
		return GClass1187.gstruct83_1.Contains(GClass1340.smethod_16());
	}

	// Token: 0x06004977 RID: 18807 RVA: 0x00033893 File Offset: 0x00031A93
	internal static GEnum103 smethod_1()
	{
		return GClass1340.genum103_7;
	}

	// Token: 0x06004978 RID: 18808 RVA: 0x0003389A File Offset: 0x00031A9A
	internal static void smethod_2(GEnum103 genum103_12)
	{
		if (genum103_12 == GEnum103.Pressed)
		{
			GClass1340.genum103_7 = genum103_12;
		}
		GClass1340.genum103_2 = genum103_12;
	}

	// Token: 0x06004979 RID: 18809 RVA: 0x000338AC File Offset: 0x00031AAC
	internal static GEnum103 smethod_3()
	{
		return GClass1340.genum103_8;
	}

	// Token: 0x0600497A RID: 18810 RVA: 0x000338B3 File Offset: 0x00031AB3
	internal static void smethod_4(GEnum103 genum103_12)
	{
		if (genum103_12 == GEnum103.Pressed)
		{
			GClass1340.genum103_8 = genum103_12;
		}
		GClass1340.genum103_4 = genum103_12;
	}

	// Token: 0x0600497B RID: 18811 RVA: 0x000338C5 File Offset: 0x00031AC5
	internal static GEnum103 smethod_5()
	{
		return GClass1340.genum103_9;
	}

	// Token: 0x0600497C RID: 18812 RVA: 0x000338CC File Offset: 0x00031ACC
	internal static void smethod_6(GEnum103 genum103_12)
	{
		if (genum103_12 == GEnum103.Pressed)
		{
			GClass1340.genum103_9 = genum103_12;
		}
		GClass1340.genum103_3 = genum103_12;
	}

	// Token: 0x0600497D RID: 18813 RVA: 0x000338DE File Offset: 0x00031ADE
	internal static GEnum103 smethod_7()
	{
		return GClass1340.genum103_10;
	}

	// Token: 0x0600497E RID: 18814 RVA: 0x000338E5 File Offset: 0x00031AE5
	internal static void smethod_8(GEnum103 genum103_12)
	{
		if (genum103_12 == GEnum103.Pressed)
		{
			GClass1340.genum103_10 = genum103_12;
		}
		GClass1340.genum103_0 = genum103_12;
	}

	// Token: 0x0600497F RID: 18815 RVA: 0x000338F7 File Offset: 0x00031AF7
	internal static GEnum103 smethod_9()
	{
		return GClass1340.genum103_11;
	}

	// Token: 0x06004980 RID: 18816 RVA: 0x000338FE File Offset: 0x00031AFE
	internal static void smethod_10(GEnum103 genum103_12)
	{
		if (genum103_12 == GEnum103.Pressed)
		{
			GClass1340.genum103_11 = genum103_12;
		}
		GClass1340.genum103_1 = genum103_12;
	}

	// Token: 0x06004981 RID: 18817 RVA: 0x001DDE14 File Offset: 0x001DC014
	internal static void smethod_11()
	{
		Form form = GClass1187.smethod_0();
		EventHandler value;
		if ((value = GClass1340.<>O.<0>__OnWindowDeactivated) == null)
		{
			value = (GClass1340.<>O.<0>__OnWindowDeactivated = new EventHandler(GClass1340.smethod_41));
		}
		form.Deactivate += value;
		Control control = GClass1187.smethod_0();
		MouseEventHandler value2;
		if ((value2 = GClass1340.<>O.<1>__OnMouseWheel) == null)
		{
			value2 = (GClass1340.<>O.<1>__OnMouseWheel = new MouseEventHandler(GClass1340.smethod_42));
		}
		control.MouseWheel += value2;
		Control control2 = GClass1187.smethod_0();
		MouseEventHandler value3;
		if ((value3 = GClass1340.<>O.<2>__OnMouseDown) == null)
		{
			value3 = (GClass1340.<>O.<2>__OnMouseDown = new MouseEventHandler(GClass1340.smethod_44));
		}
		control2.MouseDown += value3;
		Control control3 = GClass1187.smethod_0();
		MouseEventHandler value4;
		if ((value4 = GClass1340.<>O.<3>__OnMouseUp) == null)
		{
			value4 = (GClass1340.<>O.<3>__OnMouseUp = new MouseEventHandler(GClass1340.smethod_43));
		}
		control3.MouseUp += value4;
		Control control4 = GClass1187.smethod_0();
		MouseEventHandler value5;
		if ((value5 = GClass1340.<>O.<1>__OnMouseWheel) == null)
		{
			value5 = (GClass1340.<>O.<1>__OnMouseWheel = new MouseEventHandler(GClass1340.smethod_42));
		}
		control4.MouseWheel += value5;
	}

	// Token: 0x06004982 RID: 18818 RVA: 0x001DDEDC File Offset: 0x001DC0DC
	internal static void smethod_12(GInterface60 ginterface60_0)
	{
		GClass1340.smethod_13(ginterface60_0.GetPosition());
		if (ginterface60_0.GetLeftButton() != null)
		{
			GClass1340.smethod_2(ginterface60_0.GetLeftButton().Value);
		}
		if (ginterface60_0.GetRightButton() != null)
		{
			GClass1340.smethod_4(ginterface60_0.GetRightButton().Value);
		}
		if (ginterface60_0.GetMiddleButton() != null)
		{
			GClass1340.smethod_6(ginterface60_0.GetMiddleButton().Value);
		}
		if (ginterface60_0.GetBackButton() != null)
		{
			GClass1340.smethod_8(ginterface60_0.GetBackButton().Value);
		}
		if (ginterface60_0.GetForwardButton() != null)
		{
			GClass1340.smethod_10(ginterface60_0.GetForwardButton().Value);
		}
	}

	// Token: 0x06004983 RID: 18819 RVA: 0x00033910 File Offset: 0x00031B10
	internal static void smethod_13(GStruct84 gstruct84_3)
	{
		GClass1340.smethod_21(gstruct84_3);
		GClass1328.smethod_35(gstruct84_3);
	}

	// Token: 0x06004984 RID: 18820 RVA: 0x001DDFA4 File Offset: 0x001DC1A4
	internal static void smethod_14(GStruct82 gstruct82_1, bool bool_8)
	{
		if (bool_8 || GClass1187.gclass1187_0.method_1())
		{
			GStruct82 gstruct = GClass1187.smethod_33();
			Cursor.Position = GClass1187.smethod_0().PointToScreen(new Point(gstruct82_1.X + gstruct.X, gstruct82_1.Y + gstruct.Y));
		}
	}

	// Token: 0x06004985 RID: 18821 RVA: 0x001DDFF4 File Offset: 0x001DC1F4
	internal static GStruct82 smethod_15()
	{
		Point point = GClass1187.smethod_0().PointToClient(Cursor.Position);
		GStruct82 gstruct = GClass1187.smethod_33();
		return new GStruct82(point.X - gstruct.X, point.Y - gstruct.Y);
	}

	// Token: 0x06004986 RID: 18822 RVA: 0x0003391E File Offset: 0x00031B1E
	internal static GStruct82 smethod_16()
	{
		return GClass1340.gstruct82_0;
	}

	// Token: 0x06004987 RID: 18823 RVA: 0x00033925 File Offset: 0x00031B25
	private static void smethod_17(GStruct82 gstruct82_1)
	{
		GClass1340.gstruct82_0 = gstruct82_1;
	}

	// Token: 0x06004988 RID: 18824 RVA: 0x0003392D File Offset: 0x00031B2D
	internal static GStruct84 smethod_18()
	{
		return GClass1340.gstruct84_1;
	}

	// Token: 0x06004989 RID: 18825 RVA: 0x00033934 File Offset: 0x00031B34
	private static void smethod_19(GStruct84 gstruct84_3)
	{
		GClass1340.gstruct84_1 = gstruct84_3;
	}

	// Token: 0x0600498A RID: 18826 RVA: 0x0003393C File Offset: 0x00031B3C
	internal static GStruct84 smethod_20()
	{
		return GClass1340.gstruct84_2;
	}

	// Token: 0x0600498B RID: 18827 RVA: 0x001DE038 File Offset: 0x001DC238
	private static void smethod_21(GStruct84 gstruct84_3)
	{
		GClass1340.gstruct84_2 = gstruct84_3;
		GClass1340.smethod_19((GClass1340.gstruct84_2 + new GStruct84(0f, (float)GClass1187.smethod_16())) / GClass1187.gclass1433_0.method_2());
		GClass1340.smethod_17(new GStruct82((int)Math.Round((double)gstruct84_3.X), (int)Math.Round((double)gstruct84_3.Y)));
	}

	// Token: 0x0600498C RID: 18828 RVA: 0x00033943 File Offset: 0x00031B43
	internal static void smethod_22()
	{
		GClass1340.smethod_13(GClass1328.gstruct84_0);
	}

	// Token: 0x0600498D RID: 18829 RVA: 0x0003394F File Offset: 0x00031B4F
	internal static bool smethod_23(GStruct84 gstruct84_3, int int_4)
	{
		return GClass1340.smethod_24(new GStruct82((int)Math.Round((double)gstruct84_3.X), (int)Math.Round((double)gstruct84_3.Y)), int_4);
	}

	// Token: 0x0600498E RID: 18830 RVA: 0x001DE0A0 File Offset: 0x001DC2A0
	internal static bool smethod_24(GStruct82 gstruct82_1, int int_4)
	{
		return gstruct82_1.X >= int_4 && gstruct82_1.X < GClass1187.gclass1433_0.int_0 - int_4 && (gstruct82_1.Y >= int_4 & gstruct82_1.Y < GClass1187.gclass1433_0.int_1 - int_4);
	}

	// Token: 0x0600498F RID: 18831 RVA: 0x00033976 File Offset: 0x00031B76
	internal static void smethod_25()
	{
		GClass1340.smethod_26(Cursors.Arrow);
	}

	// Token: 0x06004990 RID: 18832 RVA: 0x00033982 File Offset: 0x00031B82
	internal static void smethod_26(Cursor cursor_0)
	{
		if (GClass1187.smethod_0().Cursor != cursor_0)
		{
			GClass1187.smethod_0().Cursor = cursor_0;
		}
	}

	// Token: 0x06004991 RID: 18833 RVA: 0x001DE0F0 File Offset: 0x001DC2F0
	internal static void smethod_27()
	{
		if (GClass1187.bool_6)
		{
			GClass1340.bool_7 = (GClass1187.genum113_1 == GEnum113.Play && GClass1328.smethod_0());
			GClass1340.bool_6 = true;
			GClass1340.bool_5 = true;
		}
		else
		{
			GClass1340.bool_7 = (GClass1328.bool_13 && GClass1187.genum113_1 != GEnum113.Edit);
			bool flag = GClass1340.bool_7;
			bool flag2;
			if (GClass1187.genum113_1 == GEnum113.Play)
			{
				GClass567 gclass567_ = GClass567.gclass567_0;
				flag2 = (gclass567_ != null && !gclass567_.CanHideGameplayCursor());
			}
			else
			{
				flag2 = true;
			}
			GClass1340.bool_7 = (flag && flag2);
			bool flag3 = GClass1340.bool_7;
			GClass1187 gclass1187_ = GClass1187.gclass1187_0;
			GClass1340.bool_7 = (flag3 & (gclass1187_ == null || !gclass1187_.method_1() || GClass1187.genum113_1 != GEnum113.Menu || GClass1187.smethod_70() < 5000));
			GClass1340.bool_7 &= (GClass1187.genum113_1 != GEnum113.Exit);
			GClass1340.bool_6 = (GClass1187.genum113_1 == GEnum113.Edit || (GClass1187.genum113_1 == GEnum113.Play && GClass1328.smethod_0() && GClass1328.bool_12) || GClass1187.genum113_0 == GEnum113.Exit || GClass1187.smethod_64());
			GClass1340.bool_5 = (GClass1340.bool_6 || (!GClass1340.smethod_0() && !GClass1340.smethod_24(GClass1340.smethod_15(), 0)));
		}
		bool flag4;
		GClass1340.smethod_28(flag4 = (GClass1486.gclass1491_147.method_0() && !GClass1187.bool_6 && GClass1340.bool_6 && GClass1187.bool_23 && GClass1187.genum113_1 == GEnum113.Play && GClass1328.smethod_0() && !GClass1187.smethod_64() && GClass1187.gclass1187_0.method_1() && GClass1340.smethod_0()));
		bool flag5;
		if ((flag5 = (GClass1340.bool_5 && (!flag4 || GClass1340.gclass1360_0 == null))) != GClass1187.bool_11)
		{
			GClass1187.bool_11 = flag5;
			if (flag5)
			{
				Cursor.Show();
			}
			else
			{
				Cursor.Hide();
			}
		}
		GClass1360 gclass = GClass1328.gclass1360_0;
		if (gclass != null && (!GClass1340.bool_7 || gclass.float_3 != 1f) && (GClass1340.bool_7 || gclass.float_3 != 0f))
		{
			List<GClass1413> list_ = gclass.list_0;
			if (((list_ != null) ? list_.Find(new Predicate<GClass1413>(GClass1340.GClass1341.Instance.method_0)) : null) == null)
			{
				if (GClass1340.bool_7)
				{
					gclass.FadeIn(100, (GEnum264)0, 0);
					return;
				}
				gclass.method_15(300, (GEnum264)0, 0);
			}
		}
	}

	// Token: 0x06004992 RID: 18834 RVA: 0x001DE30C File Offset: 0x001DC50C
	private static void smethod_28(bool bool_8)
	{
		if (bool_8 && GClass1340.gclass1360_0 == null && GClass1187.gclass1405_1 != null)
		{
			GClass1380 gclass = GClass1340.smethod_29();
			if (gclass != null)
			{
				GClass1340.gclass1360_0 = new GClass1360(gclass, (GEnum196)16, GEnum275.TopLeft, (GEnum263)0, GStruct84.Zero, 1f, true, GStruct88.White, null)
				{
					float_3 = 0f
				};
				GClass1187.gclass1405_1.method_11(GClass1340.gclass1360_0);
			}
		}
		if (GClass1340.gclass1360_0 != null)
		{
			GClass1340.gclass1360_0.float_3 = (bool_8 ? 1f : 0f);
			GClass1340.gclass1360_0.gstruct84_1 = GClass1340.smethod_20();
		}
	}

	// Token: 0x06004993 RID: 18835 RVA: 0x001DE39C File Offset: 0x001DC59C
	private static GClass1380 smethod_29()
	{
		GClass1380 result;
		try
		{
			int num = Math.Max(32, SystemInformation.CursorSize.Width);
			float num2 = (float)num / 32f;
			PointF[] array = new PointF[]
			{
				new PointF(0.5f, 0.5f),
				new PointF(0.5f, 17.5f),
				new PointF(4.5f, 13.5f),
				new PointF(7.5f, 20.5f),
				new PointF(10f, 19.5f),
				new PointF(7f, 12.5f),
				new PointF(12.5f, 12.5f)
			};
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new PointF(array[i].X * num2, array[i].Y * num2);
			}
			using (Bitmap bitmap = new Bitmap(num, num, PixelFormat.Format32bppArgb))
			{
				using (Graphics graphics = Graphics.FromImage(bitmap))
				{
					using (Pen pen = new Pen(Color.Black, num2)
					{
						LineJoin = LineJoin.Miter
					})
					{
						graphics.SmoothingMode = SmoothingMode.AntiAlias;
						graphics.Clear(Color.Transparent);
						graphics.FillPolygon(Brushes.White, array);
						graphics.DrawPolygon(pen, array);
					}
				}
				result = GClass1380.smethod_5(bitmap, null);
			}
		}
		catch (Exception)
		{
			result = null;
		}
		return result;
	}

	// Token: 0x06004994 RID: 18836 RVA: 0x001DE598 File Offset: 0x001DC798
	internal static GInterface60 smethod_30(List<GClass1593> list_0)
	{
		GInterface60 ginterface = null;
		foreach (GClass1593 gclass in list_0)
		{
			if (ginterface == null && gclass.IsActive() && gclass is GInterface60)
			{
				ginterface = (GInterface60)gclass;
			}
			if (!(gclass is GClass1600))
			{
			}
			if (!(gclass is GClass1599))
			{
			}
			gclass.Update(ginterface == gclass);
		}
		if (ginterface != null)
		{
			GClass1340.smethod_12(ginterface);
		}
		return ginterface;
	}

	// Token: 0x06004995 RID: 18837 RVA: 0x001DE620 File Offset: 0x001DC820
	internal static void smethod_31()
	{
		if (GClass567.bool_7 && GClass1486.gclass1491_88)
		{
			GClass1340.smethod_47();
			return;
		}
		if (GClass1187.gclass1187_0.method_1() && GClass1187.genum113_1 != GEnum113.Edit && GClass1187.genum113_1 != GEnum113.Menu)
		{
			if (GClass1340.smethod_7() == GEnum103.Pressed && GClass1340.genum103_6 != GClass1340.smethod_7())
			{
				GClass1595.smethod_6(GEnum104.Escape);
			}
			GClass1340.genum103_6 = GClass1340.smethod_7();
			if (GClass1340.smethod_9() == GEnum103.Pressed && GClass1340.genum103_5 != GClass1340.smethod_9())
			{
				GClass1595.smethod_6(GClass1338.smethod_7(GEnum189.Skip));
			}
			GClass1340.genum103_5 = GClass1340.smethod_9();
		}
	}

	// Token: 0x06004996 RID: 18838 RVA: 0x000339A1 File Offset: 0x00031BA1
	internal static void smethod_32()
	{
		GClass1328.int_7 = GClass1187.int_2;
		GClass1328.smethod_38((GEnum249)1);
	}

	// Token: 0x06004997 RID: 18839 RVA: 0x000339B3 File Offset: 0x00031BB3
	internal static void smethod_33()
	{
		GClass1328.int_7 = GClass1187.int_2;
		GClass1328.smethod_38((GEnum249)0);
	}

	// Token: 0x06004998 RID: 18840 RVA: 0x001DE6B4 File Offset: 0x001DC8B4
	internal static void smethod_34()
	{
		if (GClass1486.gclass1491_70 && (GClass1187.genum113_1 != GEnum113.Play || (GClass942.genum148_0 & GEnum148.Cinema) <= GEnum148.None) && (GClass567.gclass567_0 == null || !GClass567.gclass567_0.CanHideGameplayCursor()))
		{
			GClass1380 gclass = GClass1422.smethod_1("cursor-ripple", (GEnum199)7, null);
			if (gclass == null)
			{
				gclass = GClass1422.smethod_1("menu-osu-shockwave", (GEnum199)1, null);
			}
			GClass1360 gclass2 = new GClass1360(gclass, (GEnum196)5, GEnum275.Centre, (GEnum263)0, GClass1328.gstruct84_0, 0.2f, false, GStruct88.White, null);
			gclass2.bool_7 = true;
			gclass2.float_3 = 0.2f;
			gclass2.method_15(700, (GEnum264)0, 0);
			gclass2.list_0.Add(new GClass1413(GEnum201.Scale, 0.05f, 0.5f, GClass1187.int_2, GClass1187.int_2 + 700, (GEnum264)1));
			GClass1187.gclass1405_2.method_11(gclass2);
		}
		GClass1328.smethod_38((GEnum249)7);
	}

	// Token: 0x06004999 RID: 18841 RVA: 0x000339C5 File Offset: 0x00031BC5
	internal static void smethod_35()
	{
		if (GClass1340.bool_4)
		{
			GClass1405.gclass1360_0 = null;
		}
		GClass1405.smethod_8(false);
		GClass1328.smethod_38((GEnum249)8);
	}

	// Token: 0x0600499A RID: 18842 RVA: 0x000339E0 File Offset: 0x00031BE0
	internal static void smethod_36()
	{
		GClass1405.smethod_8(true);
	}

	// Token: 0x0600499B RID: 18843 RVA: 0x000339E8 File Offset: 0x00031BE8
	internal static void smethod_37()
	{
		GClass1328.smethod_38((GEnum249)6);
		GClass1405.smethod_7();
	}

	// Token: 0x0600499C RID: 18844 RVA: 0x000339F5 File Offset: 0x00031BF5
	internal static void smethod_38()
	{
		GClass1328.smethod_38((GEnum249)5);
		GClass1328.int_0 = 0;
	}

	// Token: 0x0600499D RID: 18845 RVA: 0x00033A03 File Offset: 0x00031C03
	internal static void smethod_39()
	{
		GClass1328.smethod_38((GEnum249)2);
		GClass1328.bool_2 = false;
	}

	// Token: 0x0600499E RID: 18846 RVA: 0x001DE794 File Offset: 0x001DC994
	public static GEnum186 smethod_40(bool bool_8, bool bool_9, bool bool_10, bool bool_11, bool bool_12)
	{
		GEnum186 genum = GEnum186.None;
		if (bool_8)
		{
			genum |= GEnum186.Left1;
		}
		if (bool_9)
		{
			genum |= GEnum186.Left2;
		}
		if (bool_10)
		{
			genum |= GEnum186.Right1;
		}
		if (bool_11)
		{
			genum |= GEnum186.Right2;
		}
		if (bool_12)
		{
			genum |= GEnum186.Smoke;
		}
		return genum;
	}

	// Token: 0x0600499F RID: 18847 RVA: 0x00033A11 File Offset: 0x00031C11
	private static void smethod_41(object sender, EventArgs e)
	{
		GClass1340.smethod_2(GEnum103.Released);
		GClass1340.smethod_4(GEnum103.Released);
		GClass1340.smethod_6(GEnum103.Released);
		GClass1340.smethod_8(GEnum103.Released);
		GClass1340.smethod_10(GEnum103.Released);
	}

	// Token: 0x060049A0 RID: 18848 RVA: 0x00033A31 File Offset: 0x00031C31
	private static void smethod_42(object sender, MouseEventArgs e)
	{
		GClass1340.int_2 += e.Delta;
	}

	// Token: 0x060049A1 RID: 18849 RVA: 0x001DE7CC File Offset: 0x001DC9CC
	private static void smethod_43(object sender, MouseEventArgs e)
	{
		MouseButtons button = e.Button;
		if (button <= MouseButtons.Right)
		{
			if (button == MouseButtons.Left)
			{
				GClass1340.smethod_2(GEnum103.Released);
				return;
			}
			if (button != MouseButtons.Right)
			{
				return;
			}
			GClass1340.smethod_4(GEnum103.Released);
			return;
		}
		else
		{
			if (button == MouseButtons.Middle)
			{
				GClass1340.smethod_6(GEnum103.Released);
				return;
			}
			if (button == MouseButtons.XButton1)
			{
				GClass1340.smethod_8(GEnum103.Released);
				return;
			}
			if (button != MouseButtons.XButton2)
			{
				return;
			}
			GClass1340.smethod_10(GEnum103.Released);
			return;
		}
	}

	// Token: 0x060049A2 RID: 18850 RVA: 0x001DE834 File Offset: 0x001DCA34
	private static void smethod_44(object sender, MouseEventArgs e)
	{
		MouseButtons button = e.Button;
		if (button <= MouseButtons.Right)
		{
			if (button == MouseButtons.Left)
			{
				GClass1340.smethod_2(GEnum103.Pressed);
				return;
			}
			if (button != MouseButtons.Right)
			{
				return;
			}
			GClass1340.smethod_4(GEnum103.Pressed);
			return;
		}
		else
		{
			if (button == MouseButtons.Middle)
			{
				GClass1340.smethod_6(GEnum103.Pressed);
				return;
			}
			if (button == MouseButtons.XButton1)
			{
				GClass1340.smethod_8(GEnum103.Pressed);
				return;
			}
			if (button != MouseButtons.XButton2)
			{
				return;
			}
			GClass1340.smethod_10(GEnum103.Pressed);
			return;
		}
	}

	// Token: 0x060049A3 RID: 18851 RVA: 0x001DE89C File Offset: 0x001DCA9C
	internal static bool smethod_45()
	{
		if (GClass1340.genum103_7 == GClass1340.genum103_2 && GClass1340.genum103_8 == GClass1340.genum103_4 && GClass1340.genum103_9 == GClass1340.genum103_3 && GClass1340.genum103_10 == GClass1340.genum103_0)
		{
			if (GClass1340.genum103_11 == GClass1340.genum103_1)
			{
				return false;
			}
		}
		GClass1340.genum103_7 = GClass1340.genum103_2;
		GClass1340.genum103_8 = GClass1340.genum103_4;
		GClass1340.genum103_9 = GClass1340.genum103_3;
		GClass1340.genum103_10 = GClass1340.genum103_0;
		GClass1340.genum103_11 = GClass1340.genum103_1;
		return true;
	}

	// Token: 0x060049A4 RID: 18852 RVA: 0x00033A44 File Offset: 0x00031C44
	internal static void smethod_46()
	{
		if (GClass1340.int_2 != 0)
		{
			if (GClass1340.int_2 > 0)
			{
				GClass1340.smethod_32();
			}
			else
			{
				GClass1340.smethod_33();
			}
			GClass1340.int_2 = 0;
		}
	}

	// Token: 0x060049A5 RID: 18853 RVA: 0x00033A67 File Offset: 0x00031C67
	internal static void smethod_47()
	{
		GClass1340.genum103_7 = GEnum103.Released;
		GClass1340.genum103_2 = GEnum103.Released;
		GClass1340.genum103_8 = GEnum103.Released;
		GClass1340.genum103_4 = GEnum103.Released;
		GClass1340.genum103_9 = GEnum103.Released;
		GClass1340.genum103_3 = GEnum103.Released;
	}

	// Token: 0x040036C9 RID: 14025
	internal static long long_0;

	// Token: 0x040036CA RID: 14026
	internal static int int_0;

	// Token: 0x040036CB RID: 14027
	internal static int int_1;

	// Token: 0x040036CC RID: 14028
	internal static float float_0;

	// Token: 0x040036CD RID: 14029
	private static GEnum103 genum103_0;

	// Token: 0x040036CE RID: 14030
	private static GEnum103 genum103_1;

	// Token: 0x040036CF RID: 14031
	private static GEnum103 genum103_2;

	// Token: 0x040036D0 RID: 14032
	private static GEnum103 genum103_3;

	// Token: 0x040036D1 RID: 14033
	private static GEnum103 genum103_4;

	// Token: 0x040036D2 RID: 14034
	private static int int_2;

	// Token: 0x040036D3 RID: 14035
	internal static GStruct84 gstruct84_0;

	// Token: 0x040036D4 RID: 14036
	internal static int int_3;

	// Token: 0x040036D5 RID: 14037
	public static bool bool_0;

	// Token: 0x040036D6 RID: 14038
	public static bool bool_1;

	// Token: 0x040036D7 RID: 14039
	internal static bool bool_2;

	// Token: 0x040036D8 RID: 14040
	public static MouseButtons mouseButtons_0;

	// Token: 0x040036D9 RID: 14041
	public static MouseButtons mouseButtons_1;

	// Token: 0x040036DA RID: 14042
	internal static GEnum103 genum103_5;

	// Token: 0x040036DB RID: 14043
	internal static GEnum103 genum103_6;

	// Token: 0x040036DC RID: 14044
	internal static bool bool_3;

	// Token: 0x040036DD RID: 14045
	internal static MouseButtons mouseButtons_2;

	// Token: 0x040036DE RID: 14046
	internal static MouseButtons mouseButtons_3;

	// Token: 0x040036DF RID: 14047
	private static GEnum103 genum103_7;

	// Token: 0x040036E0 RID: 14048
	private static GEnum103 genum103_8;

	// Token: 0x040036E1 RID: 14049
	private static GEnum103 genum103_9;

	// Token: 0x040036E2 RID: 14050
	private static GEnum103 genum103_10;

	// Token: 0x040036E3 RID: 14051
	private static GEnum103 genum103_11;

	// Token: 0x040036E4 RID: 14052
	private static GStruct82 gstruct82_0;

	// Token: 0x040036E5 RID: 14053
	private static GStruct84 gstruct84_1;

	// Token: 0x040036E6 RID: 14054
	private static GStruct84 gstruct84_2;

	// Token: 0x040036E7 RID: 14055
	internal static bool bool_4;

	// Token: 0x040036E8 RID: 14056
	internal static bool bool_5;

	// Token: 0x040036E9 RID: 14057
	internal static bool bool_6;

	// Token: 0x040036EA RID: 14058
	internal static bool bool_7;

	// Token: 0x040036EB RID: 14059
	private static GClass1360 gclass1360_0;

	// Token: 0x02000A62 RID: 2658
	[Serializable]
	public sealed class GClass1341
	{
		// Token: 0x060049A6 RID: 18854 RVA: 0x0001EEA7 File Offset: 0x0001D0A7
		internal bool method_0(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Fade;
		}

		// Token: 0x040036EC RID: 14060
		public static readonly GClass1340.GClass1341 Instance = new GClass1340.GClass1341();

		// Token: 0x040036ED RID: 14061
		public static Predicate<GClass1413> predicate;
	}

	// Token: 0x02000A63 RID: 2659
	[CompilerGenerated]
	private static class <>O
	{
		// Token: 0x040036EE RID: 14062
		public static EventHandler <0>__OnWindowDeactivated;

		// Token: 0x040036EF RID: 14063
		public static MouseEventHandler <1>__OnMouseWheel;

		// Token: 0x040036F0 RID: 14064
		public static MouseEventHandler <2>__OnMouseDown;

		// Token: 0x040036F1 RID: 14065
		public static MouseEventHandler <3>__OnMouseUp;
	}
}
