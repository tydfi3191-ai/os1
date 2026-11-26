using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

// Token: 0x02000A4A RID: 2634
public static class GClass1328
{
	// Token: 0x060048D5 RID: 18645 RVA: 0x000333BF File Offset: 0x000315BF
	internal static bool smethod_0()
	{
		return GClass1328.bool_14;
	}

	// Token: 0x060048D6 RID: 18646 RVA: 0x000333C6 File Offset: 0x000315C6
	internal static void smethod_1(bool bool_31)
	{
		GClass1328.bool_14 = bool_31;
		if (!GClass1328.bool_14)
		{
			GClass1328.gclass934_0 = null;
			GClass1328.gclass1183_0 = null;
		}
	}

	// Token: 0x060048D7 RID: 18647 RVA: 0x001D9434 File Offset: 0x001D7634
	public static bool smethod_2()
	{
		GEnum208 value = GClass1486.gclass1494_25.GetValue();
		bool result;
		if (value != GEnum208.Fullscreen)
		{
			result = (value == GEnum208.Always);
		}
		else
		{
			result = GClass1486.gclass1491_124.method_0();
		}
		return result;
	}

	// Token: 0x060048D8 RID: 18648 RVA: 0x000333E1 File Offset: 0x000315E1
	public static bool smethod_3()
	{
		return GClass1328.bool_1;
	}

	// Token: 0x060048D9 RID: 18649 RVA: 0x000333E8 File Offset: 0x000315E8
	public static void smethod_4(bool bool_31)
	{
		if (GClass1328.bool_1 != bool_31)
		{
			GClass1328.bool_1 = bool_31;
			GClass1328.gclass1415_0.method_23(bool_31);
		}
	}

	// Token: 0x060048DA RID: 18650 RVA: 0x00033403 File Offset: 0x00031603
	public static bool smethod_5()
	{
		return GClass1328.ginterface60_0 is GClass1597 || GClass1328.ginterface60_0 is GClass1602;
	}

	// Token: 0x060048DB RID: 18651 RVA: 0x001D9468 File Offset: 0x001D7668
	public static List<GStruct84> smethod_6()
	{
		if (GClass1328.ginterface60_0 is GClass1597)
		{
			return new List<GStruct84>(((GClass1597)GClass1328.ginterface60_0).dictionary_0.Values);
		}
		if (GClass1340.bool_3)
		{
			return new List<GStruct84>(new GStruct84[]
			{
				GClass1340.gstruct84_0 / GClass1187.gclass1433_0.method_2()
			});
		}
		return new List<GStruct84>();
	}

	// Token: 0x060048DC RID: 18652 RVA: 0x00033420 File Offset: 0x00031620
	private static GClass1005 smethod_7()
	{
		if (GClass1187.genum113_1 != GEnum113.Play)
		{
			return GClass572.gclass572_0.gclass1095_0.gclass1005_0;
		}
		return GClass567.gclass567_0.gclass1095_0.gclass1005_0;
	}

	// Token: 0x060048DD RID: 18653 RVA: 0x001D94D0 File Offset: 0x001D76D0
	public static void smethod_8(string string_1, bool bool_31)
	{
		GClass1328.GClass1330 gclass = new GClass1328.GClass1330();
		gclass.bool_0 = bool_31;
		gclass.string_0 = string_1;
		if (gclass.string_0 == null)
		{
			gclass.string_0 = string.Empty;
		}
		GClass1187.gclass621_0.Schedule(new GDelegate130(gclass.Apply), false);
	}

	// Token: 0x060048DE RID: 18654 RVA: 0x001D951C File Offset: 0x001D771C
	internal static void smethod_9()
	{
		GDelegate130 gdelegate130_;
		if ((gdelegate130_ = GClass1328.<>O.<0>__OnWindowSizeChanged) == null)
		{
			gdelegate130_ = (GClass1328.<>O.<0>__OnWindowSizeChanged = new GDelegate130(GClass1328.smethod_11));
		}
		GClass1187.smethod_59(gdelegate130_);
		GClass1328.smethod_36();
		GClass1340.smethod_11();
		GClass1328.smethod_14();
		GClass1343.smethod_1();
		GClass1328.smethod_27(new GClass1597());
		if (GClass1486.gclass1491_71)
		{
			GClass1328.smethod_27(new GClass1602());
		}
		GClass1328.smethod_27(new GClass1594());
		GClass1328.smethod_27(new GClass1599());
		GClass1328.smethod_27(new GClass1600());
		GClass1328.smethod_27(new GClass1598());
		GClass1186 gclass1187_ = GClass1187.gclass1187_0;
		EventHandler eventHandler_;
		if ((eventHandler_ = GClass1328.<>O.<1>__OnWindowFocusChanged) == null)
		{
			eventHandler_ = (GClass1328.<>O.<1>__OnWindowFocusChanged = new EventHandler(GClass1328.smethod_12));
		}
		gclass1187_.method_4(eventHandler_);
		GClass1186 gclass1187_2 = GClass1187.gclass1187_0;
		EventHandler eventHandler_2;
		if ((eventHandler_2 = GClass1328.<>O.<1>__OnWindowFocusChanged) == null)
		{
			eventHandler_2 = (GClass1328.<>O.<1>__OnWindowFocusChanged = new EventHandler(GClass1328.smethod_12));
		}
		gclass1187_2.method_6(eventHandler_2);
	}

	// Token: 0x060048DF RID: 18655 RVA: 0x001D95F8 File Offset: 0x001D77F8
	internal static void smethod_10()
	{
		foreach (GClass1593 gclass in GClass1328.list_0)
		{
			gclass.Dispose();
		}
		GDelegate130 gdelegate130_;
		if ((gdelegate130_ = GClass1328.<>O.<0>__OnWindowSizeChanged) == null)
		{
			gdelegate130_ = (GClass1328.<>O.<0>__OnWindowSizeChanged = new GDelegate130(GClass1328.smethod_11));
		}
		GClass1187.smethod_60(gdelegate130_);
	}

	// Token: 0x060048E0 RID: 18656 RVA: 0x001D9668 File Offset: 0x001D7868
	internal static void smethod_11()
	{
		foreach (GClass1593 gclass in GClass1328.list_0)
		{
			gclass.OnWindowSizeChanged();
		}
	}

	// Token: 0x060048E1 RID: 18657 RVA: 0x00033449 File Offset: 0x00031649
	private static void smethod_12(object sender, EventArgs e)
	{
		GClass1328.smethod_13();
		if (GClass1187.gclass1187_0.method_1())
		{
			GClass1340.gstruct84_0 = GClass1328.gstruct84_0;
		}
	}

	// Token: 0x060048E2 RID: 18658 RVA: 0x001D96B8 File Offset: 0x001D78B8
	internal static void smethod_13()
	{
		if (GClass1187.bool_6)
		{
			return;
		}
		bool flag = false;
		GClass567 gclass567_ = GClass567.gclass567_0;
		if (gclass567_ != null && gclass567_.gclass722_0 != null)
		{
			flag = gclass567_.gclass722_0.CapturesCursor();
		}
		bool flag2 = GClass567.bool_7 && flag && !GClass1328.smethod_0();
		GClass1599 gclass = GClass1328.ginterface60_0 as GClass1599;
		bool flag3 = gclass != null && !gclass.method_1() && GClass1340.smethod_24(GClass1340.smethod_16(), 1);
		if (GClass1328.bool_9 && GClass1187.gclass1187_0.method_1() && (flag2 || flag3 || (GClass1328.smethod_2() && GClass1187.genum113_1 != GEnum113.Edit)))
		{
			if (Cursor.Clip != GClass1187.rectangle_0 || !GClass1328.bool_27)
			{
				Cursor.Clip = GClass1187.rectangle_0;
				GClass1328.bool_27 = true;
			}
			GClass1328.bool_26 = true;
			return;
		}
		if (GClass1328.bool_27 || (Cursor.Clip != GClass1328.rectangle_0 && GClass1187.gclass1187_0.method_1()))
		{
			Cursor.Clip = GClass1328.rectangle_0;
			GClass1328.bool_27 = false;
		}
		GClass1328.bool_26 = false;
	}

	// Token: 0x060048E3 RID: 18659 RVA: 0x001D97BC File Offset: 0x001D79BC
	private static void smethod_14()
	{
		GClass1328.gclass1415_0 = new GClass1415(12, new GStruct84(10.5f, 465f), 640f, true, 0.98f);
		GClass1328.gclass1415_0.gclass1367_0.method_53(false);
		GClass1328.textInputControl_0 = GClass1328.gclass1415_0.textInputControl_0;
		GClass1328.gclass1255_0 = GClass1328.textInputControl_0.TextBox;
		GClass1328.gclass1415_0.method_23(false);
		GClass1328.smethod_29(GClass1328.textInputControl_0);
	}

	// Token: 0x060048E4 RID: 18660 RVA: 0x001D9834 File Offset: 0x001D7A34
	internal static void smethod_15(GDelegate130 gdelegate130_0)
	{
		bool flag = GClass1328.bool_9;
		GClass1328.bool_9 = (!GClass1328.smethod_0() && (!GClass567.bool_11 || GClass567.bool_6 || (GClass635.bool_1 && (GClass567.gclass567_0 == null || GClass567.gclass567_0.bool_20))));
		GClass1328.smethod_13();
		GClass1340.smethod_27();
		GClass1328.ginterface60_0 = GClass1340.smethod_30(GClass1328.list_0);
		GClass1340.smethod_31();
		if (GClass1328.int_0 > 0)
		{
			GClass1328.int_0 = (int)Math.Max(0.0, (double)GClass1328.int_0 - GClass1187.double_8);
		}
		int num = 0;
		GClass1328.gstruct84_3 = ((GClass1328.bool_9 && flag) ? (GClass1328.gstruct84_4 - GClass1328.gstruct84_0) : GStruct84.Zero);
		GClass1328.gstruct84_4 = GClass1328.gstruct84_0;
		bool flag2 = false;
		do
		{
			GClass1519.smethod_12();
			GClass1328.bool_25 = GClass1187.bool_4;
			if (GClass1328.bool_9)
			{
				if (!GClass1187.bool_2)
				{
					GClass567.smethod_6();
					GClass1328.smethod_22();
					if (GClass1328.gstruct84_0 != GClass1340.smethod_20())
					{
						if (GClass1340.smethod_0() && GClass1187.gclass1187_0.method_1())
						{
							GClass1328.int_7 = GClass1187.int_2;
						}
						GClass1328.gstruct84_0 = GClass1340.smethod_20();
					}
					GClass1328.gstruct82_0 = GClass1340.smethod_16();
					GClass1328.gstruct84_1 = GClass1187.gclass1387_0.method_13(GClass1328.gstruct84_0);
				}
			}
			else
			{
				flag2 = GClass1328.smethod_16();
				if (!GClass1328.smethod_0() && GClass567.bool_11)
				{
					GClass567.smethod_6();
					GClass1328.smethod_22();
				}
			}
			GClass1328.int_3 = GClass1519.int_4 - GClass1328.int_5;
			GClass1328.int_5 += GClass1328.int_3;
			if (!GClass1187.bool_3)
			{
				GClass1328.gclass1360_0.gstruct84_1 = (GClass1328.bool_12 ? GClass1328.gstruct84_0 : GClass1340.smethod_20());
			}
			if (GClass1328.bool_13 && (GClass1187.gclass1187_0.method_1() || GClass1328.smethod_0()))
			{
				GClass1340.smethod_46();
				try
				{
					GClass1328.gstruct172_0 = GClass1339.smethod_0();
					goto IL_8F3;
				}
				catch (InvalidOperationException)
				{
					goto IL_8F3;
				}
				goto IL_1BA;
				IL_1D7:
				if (GClass1486.gclass1491_117)
				{
					GClass1343.smethod_4(GClass1328.list_3);
				}
				GClass1328.list_3.AddRange(GClass1594.list_0);
				if (!GClass1328.smethod_0())
				{
					GClass1328.smethod_23();
				}
				GClass1328.smethod_17(GClass1328.list_3);
				GClass1328.double_0 += GClass1187.double_8;
				if (GClass1328.double_0 >= 100.0)
				{
					GClass1328.double_0 -= 100.0;
					if (GClass1328.genum103_0 == GEnum103.Pressed && GClass1340.bool_3 && GClass1187.genum102_0 != (GEnum102)0)
					{
						Queue<GDelegate130> queue = GClass1328.queue_0;
						GDelegate130 item;
						if ((item = GClass1328.<>O.<2>__DispatchClickRepeat) == null)
						{
							item = (GClass1328.<>O.<2>__DispatchClickRepeat = new GDelegate130(GClass1340.smethod_36));
						}
						queue.Enqueue(item);
					}
				}
				GClass1328.bool_8 = (GClass1328.genum103_0 == GEnum103.Pressed && ((!GClass1328.bool_11) ? (GClass1328.genum103_1 != GClass1328.genum103_0) : (GClass1328.bool_4 || GClass1328.bool_6)));
				GClass1328.bool_23 = (GClass1328.genum103_5 == GEnum103.Pressed && ((!GClass1328.bool_11) ? (GClass1328.genum103_6 != GClass1328.genum103_5) : (GClass1328.bool_19 || GClass1328.bool_21)));
				if ((GClass1328.bool_8 || GClass1328.bool_23) && GClass967.IsActive)
				{
					bool flag3 = false;
					if (GClass1328.bool_8 && !GClass967.smethod_1(true))
					{
						GClass1328.bool_8 = false;
						flag3 = true;
					}
					if (GClass1328.bool_23 && !GClass967.smethod_1(false))
					{
						GClass1328.bool_23 = false;
						flag3 = true;
					}
					if (flag3)
					{
						GClass1340.bool_2 = true;
					}
				}
				GClass967.smethod_0();
				GClass1328.bool_10 = (GClass1340.smethod_5() == GEnum103.Pressed && GClass1328.genum103_3 != GClass1340.smethod_5());
				object obj;
				if (GClass1187.gclass1187_0.method_1())
				{
					if (GClass1340.smethod_1() != GEnum103.Pressed || GClass1328.genum103_2 == GEnum103.Pressed)
					{
						if (GClass1340.smethod_3() == GEnum103.Pressed)
						{
							if (GClass1328.genum103_4 != GEnum103.Pressed)
							{
								goto IL_393;
							}
						}
						obj = GClass1328.bool_10;
						goto IL_39E;
					}
					IL_393:
					obj = 1;
				}
				else
				{
					obj = 0;
				}
				IL_39E:
				bool flag4 = (GClass1340.smethod_1() == GEnum103.Released && GClass1328.genum103_2 != GEnum103.Released) || (GClass1340.smethod_3() == GEnum103.Released && GClass1328.genum103_4 != GEnum103.Released) || (GClass1340.smethod_5() == GEnum103.Released && GClass1328.genum103_3 > GEnum103.Released);
				object obj2 = obj;
				GClass1340.bool_4 = ((obj2 | flag4) != null);
				GClass1340.bool_0 = false;
				if (GClass1328.genum103_1 != GClass1328.genum103_0 || GClass1328.genum103_6 != GClass1328.genum103_5)
				{
					GClass1340.mouseButtons_1 = GClass1340.mouseButtons_0;
					GClass1340.mouseButtons_0 = GClass1340.mouseButtons_2;
					GClass1340.mouseButtons_2 = MouseButtons.None;
					if (GClass1328.genum103_0 == GEnum103.Pressed)
					{
						GClass1340.mouseButtons_2 |= MouseButtons.Left;
						GClass1340.mouseButtons_3 = MouseButtons.Left;
					}
					if (GClass1328.genum103_5 == GEnum103.Pressed)
					{
						GClass1340.mouseButtons_2 |= MouseButtons.Right;
						GClass1340.mouseButtons_3 = MouseButtons.Right;
					}
				}
				bool flag5 = false;
				if (obj2 != null)
				{
					GClass1340.gstruct84_0 = GClass1340.smethod_20();
					GClass1340.int_3 = GClass1187.int_2;
					GClass1328.int_7 = GClass1187.int_2;
					if (GClass1187.genum102_0 != (GEnum102)0)
					{
						if (GClass1328.int_0 > 0)
						{
							GClass1340.bool_0 = true;
							Queue<GDelegate130> queue2 = GClass1328.queue_0;
							GDelegate130 item2;
							if ((item2 = GClass1328.<>O.<3>__DispatchDoubleClick) == null)
							{
								item2 = (GClass1328.<>O.<3>__DispatchDoubleClick = new GDelegate130(GClass1340.smethod_38));
							}
							queue2.Enqueue(item2);
							GClass1328.int_0 = 0;
						}
						else
						{
							Queue<GDelegate130> queue3 = GClass1328.queue_0;
							GDelegate130 item3;
							if ((item3 = GClass1328.<>O.<4>__DispatchClick) == null)
							{
								item3 = (GClass1328.<>O.<4>__DispatchClick = new GDelegate130(GClass1340.smethod_35));
							}
							queue3.Enqueue(item3);
							flag5 = true;
							GClass1328.double_0 = 0.0;
							GClass1328.int_0 = 250;
						}
					}
				}
				GClass1340.bool_1 = false;
				if (GClass1328.bool_8 || GClass1328.bool_23)
				{
					if (GClass1328.bool_28 && (!GClass1328.smethod_0() || GClass1328.bool_12))
					{
						GClass1328.bool_30 = true;
						GClass1328.gclass1360_0.list_0.RemoveAll(new Predicate<GClass1413>(GClass1328.GClass1329.Instance.method_0));
						GClass1413 gclass = new GClass1413(GEnum201.Scale, 1f, 1.3f, GClass1187.int_2, GClass1187.int_2 + 100, (GEnum264)0);
						gclass.genum264_0 = (GEnum264)1;
						GClass1328.gclass1360_0.list_0.Add(gclass);
					}
					GClass1340.bool_2 = true;
					GClass1340.int_3 = GClass1187.int_2;
					GClass1340.bool_1 = true;
					if (GClass1187.genum102_0 != (GEnum102)0)
					{
						if (GClass1328.bool_8)
						{
							Queue<GDelegate130> queue4 = GClass1328.queue_0;
							GDelegate130 item4;
							if ((item4 = GClass1328.<>O.<5>__DispatchGameplayPress) == null)
							{
								item4 = (GClass1328.<>O.<5>__DispatchGameplayPress = new GDelegate130(GClass1340.smethod_34));
							}
							queue4.Enqueue(item4);
						}
						if (GClass1328.bool_23)
						{
							Queue<GDelegate130> queue5 = GClass1328.queue_0;
							GDelegate130 item5;
							if ((item5 = GClass1328.<>O.<5>__DispatchGameplayPress) == null)
							{
								item5 = (GClass1328.<>O.<5>__DispatchGameplayPress = new GDelegate130(GClass1340.smethod_34));
							}
							queue5.Enqueue(item5);
						}
						if (!GClass1328.smethod_0() && !flag5)
						{
							Queue<GDelegate130> queue6 = GClass1328.queue_0;
							GDelegate130 item6;
							if ((item6 = GClass1328.<>O.<4>__DispatchClick) == null)
							{
								item6 = (GClass1328.<>O.<4>__DispatchClick = new GDelegate130(GClass1340.smethod_35));
							}
							queue6.Enqueue(item6);
						}
					}
				}
				bool flag6 = GClass1328.genum103_0 == GEnum103.Released && GClass1328.genum103_5 == GEnum103.Released && GClass1340.bool_2;
				if (flag4 || flag6)
				{
					if (GClass1405.gclass1360_0 != null)
					{
						if (GClass1405.gclass1360_0.bool_2 && GStruct84.Distance(GClass1340.gstruct84_0, GClass1340.smethod_20()) * GClass1187.gclass1433_0.method_7() < 10f)
						{
							GClass1405.gclass1360_0.method_0(true);
						}
						GClass1405.gclass1360_0 = null;
					}
					GClass1328.bool_29 = false;
					if (!GClass1328.smethod_0() || flag4)
					{
						Queue<GDelegate130> queue7 = GClass1328.queue_0;
						GDelegate130 item7;
						if ((item7 = GClass1328.<>O.<6>__DispatchRelease) == null)
						{
							item7 = (GClass1328.<>O.<6>__DispatchRelease = new GDelegate130(GClass1340.smethod_37));
						}
						queue7.Enqueue(item7);
					}
				}
				if (flag6)
				{
					GClass1328.bool_30 = false;
					if (GClass1328.bool_28)
					{
						GClass1328.gclass1360_0.list_0.RemoveAll((GClass1413 gclass1413_0) => gclass1413_0.genum201_0 == GEnum201.Scale);
						GClass1413 gclass2 = new GClass1413(GEnum201.Scale, GClass1328.gclass1360_0.float_2, 1f, GClass1187.int_2, GClass1187.int_2 + 100, (GEnum264)0);
						gclass2.genum264_0 = (GEnum264)1;
						GClass1328.gclass1360_0.list_0.Add(gclass2);
					}
					GClass1340.bool_2 = false;
				}
				if (GClass1340.smethod_1() == GEnum103.Pressed && GClass1187.genum102_0 != (GEnum102)0)
				{
					GClass1340.bool_3 = true;
					if (GClass1340.smethod_20() != GClass1340.gstruct84_0)
					{
						GClass1328.queue_0.Enqueue(delegate
						{
							GClass1328.smethod_38((GEnum249)3);
							GClass1328.bool_2 = true;
						});
						goto IL_7F7;
					}
					goto IL_7F7;
				}
				else
				{
					GClass1340.bool_3 = false;
					if (GClass1328.bool_2)
					{
						Queue<GDelegate130> queue8 = GClass1328.queue_0;
						GDelegate130 item8;
						if ((item8 = GClass1328.<>O.<7>__DispatchDragEnd) == null)
						{
							item8 = (GClass1328.<>O.<7>__DispatchDragEnd = new GDelegate130(GClass1340.smethod_39));
						}
						queue8.Enqueue(item8);
						goto IL_7F7;
					}
					goto IL_7F7;
				}
				IL_1BA:
				GEnum104[] array = GClass1328.gstruct172_0.method_2();
				if (array.Length != 0)
				{
					GClass1328.list_3.AddRange(array);
					goto IL_1D7;
				}
				goto IL_1D7;
				IL_8F3:
				GClass1328.list_3.Clear();
				if (GClass1187.gclass1187_0.method_1())
				{
					goto IL_1BA;
				}
				goto IL_1D7;
			}
			else
			{
				GClass1328.genum103_0 = GEnum103.Released;
				GClass1328.genum103_5 = GEnum103.Released;
				GClass1595.bool_0 = false;
				GClass1595.bool_1 = false;
				GClass1595.bool_2 = false;
			}
			IL_7F7:
			GClass1328.bool_24 = GClass1187.gclass1187_0.method_1();
			while (GClass1328.queue_0.Count > 0)
			{
				GClass1328.queue_0.Dequeue()();
			}
			gdelegate130_0();
			GClass1328.genum103_1 = GClass1328.genum103_0;
			GClass1328.genum103_6 = GClass1328.genum103_5;
			GClass1328.bool_7 = (GClass1328.genum103_0 == GEnum103.Pressed);
			GClass1328.bool_22 = (GClass1328.genum103_5 == GEnum103.Pressed);
			GClass1328.genum103_2 = GClass1340.smethod_1();
			GClass1328.genum103_4 = GClass1340.smethod_3();
			GClass1328.genum103_3 = GClass1340.smethod_5();
			GClass1328.gstruct172_1 = GClass1328.gstruct172_0;
			if (GClass1328.bool_25)
			{
				GClass1328.int_4 = GClass1519.int_4;
			}
			if (!GClass1340.smethod_45() && ((!GClass1328.smethod_0() && GClass1328.bool_9) || !flag2))
			{
				break;
			}
		}
		while (num++ < (GClass567.bool_65 ? 1000000 : 30));
		GClass1328.smethod_25();
	}

	// Token: 0x060048E5 RID: 18661 RVA: 0x001DA168 File Offset: 0x001D8368
	private static bool smethod_16()
	{
		bool result = false;
		object obj = GClass1328.object_0;
		lock (obj)
		{
			if (GClass1328.gclass934_0 != null && GClass1328.gclass934_0.list_1 != null)
			{
				int count = GClass1328.gclass934_0.list_1.Count;
				GClass1328.bool_15 = false;
				GClass1328.bool_25 = false;
				GClass567 gclass567_ = GClass567.gclass567_0;
				if (!GClass1328.bool_16 && GClass1328.int_1 == count - 1)
				{
					GClass1328.bool_17 = true;
				}
				if (GClass1187.genum113_1 == GEnum113.Play && GClass567.gclass934_0 != null && gclass567_ != null && gclass567_.genum99_0 != (GEnum99)0 && GClass567.bool_36 && count > 0 && GClass1328.int_1 < count - 1 && (GClass1328.bool_17 || !GClass1187.bool_6 || !GClass1187.bool_9) && (GClass1328.bool_17 || !GClass1328.bool_16 || GClass1328.gclass934_0.list_1[count - 1].int_0 - GClass1519.int_4 > 1000))
				{
					GClass1328.bool_0 = false;
					if (GClass1328.int_1 < count - 1 && GClass1328.gclass934_0.list_1[GClass1328.int_1 + 1].int_0 <= GClass1519.int_4 && !GClass567.bool_6 && (!GClass1519.smethod_9() || GClass567.bool_65))
					{
						GClass1328.int_1++;
						GClass1328.bool_15 = true;
					}
					if ((result = (GClass1519.int_4 - GClass1328.gclass934_0.list_1[GClass1328.int_1].int_0 > 16 && GClass1328.bool_15)) && GClass1328.gclass934_0.CanSkipUnchangedReplayFrames() && !GClass567.bool_65)
					{
						while (GClass1328.int_1 < count - 1 && !GClass1328.gclass934_0.list_1[GClass1328.int_1].bool_0 && !GClass1328.gclass934_0.list_1[GClass1328.int_1].bool_1 && GClass1328.gclass934_0.list_1[GClass1328.int_1 + 1].int_0 <= GClass1519.int_4 && GClass1328.gclass934_0.list_1[GClass1328.int_1].bool_0 == GClass1328.bool_7 && GClass1328.gclass934_0.list_1[GClass1328.int_1].bool_1 == GClass1328.bool_22 && GClass1328.gclass934_0.list_1[GClass1328.int_1].genum186_0 == GClass1328.genum186_0 && !GClass567.bool_3)
						{
							GClass1328.int_1++;
						}
					}
					if (GClass1328.bool_11)
					{
						GClass1328.bool_4 = false;
						GClass1328.bool_6 = false;
						GClass1328.bool_19 = false;
						GClass1328.bool_21 = false;
						GClass1328.genum103_0 = GEnum103.Released;
						GClass1328.genum103_5 = GEnum103.Released;
					}
					GClass1328.gclass1183_0 = GClass1328.gclass934_0.list_1[GClass1328.int_1];
					if (!GClass1328.bool_15 && GClass567.bool_65)
					{
						GClass1519.int_4 = GClass1328.gclass1183_0.int_0;
					}
					GStruct84 gstruct;
					if (GClass1328.bool_15)
					{
						GClass1519.int_4 = GClass1328.gclass1183_0.int_0;
						GClass1328.bool_25 = true;
						GClass1328.bool_4 = ((!GClass1328.bool_11 || !GClass1328.bool_3) && GClass1328.gclass1183_0.bool_2);
						GClass1328.bool_3 = GClass1328.gclass1183_0.bool_2;
						GClass1328.bool_6 = ((!GClass1328.bool_11 || !GClass1328.bool_5) && GClass1328.gclass1183_0.bool_4);
						GClass1328.bool_5 = GClass1328.gclass1183_0.bool_4;
						GClass1328.bool_19 = ((!GClass1328.bool_11 || !GClass1328.bool_18) && GClass1328.gclass1183_0.bool_3);
						GClass1328.bool_18 = GClass1328.gclass1183_0.bool_3;
						GClass1328.bool_21 = ((!GClass1328.bool_11 || !GClass1328.bool_20) && GClass1328.gclass1183_0.bool_5);
						GClass1328.bool_20 = GClass1328.gclass1183_0.bool_5;
						GClass1328.genum103_0 = ((GClass1328.bool_4 || GClass1328.bool_6) ? GEnum103.Pressed : GEnum103.Released);
						GClass1328.genum103_5 = ((GClass1328.bool_19 || GClass1328.bool_21) ? GEnum103.Pressed : GEnum103.Released);
						gstruct = new GStruct84(GClass1328.gclass1183_0.float_0, GClass1328.gclass1183_0.float_1);
						if (GClass567.bool_36 && GClass1328.gclass934_0.genum149_0 == GEnum149.OsuMania)
						{
							int num = (int)GClass1328.gclass1183_0.float_0;
							double num2 = (double)GClass1328.gclass1183_0.float_1;
							GClass1099 gclass = (GClass1099)GClass567.gclass567_0.gclass1095_0;
							for (int i = 0; i < GClass1328.smethod_7().list_0.Count; i++)
							{
								bool flag2 = (num & GClass1328.smethod_7().list_0[i].method_19()) > 0;
								if (GClass1328.smethod_7().method_41())
								{
									if (i == 0)
									{
										GClass1328.smethod_7().list_0[GClass1328.smethod_7().list_0.Count - 1].method_23(flag2);
									}
									else
									{
										GClass1328.smethod_7().list_0[i - 1].method_23(flag2);
									}
								}
								else
								{
									GClass1328.smethod_7().list_0[i].method_23(flag2);
								}
							}
							if (num2 > 0.0)
							{
								GEnum161 genum161_ = (GEnum161)1;
								if (GClass1328.gclass934_0.int_7 >= 20141029 && GClass1328.gclass934_0.int_7 < 20151010)
								{
									genum161_ = (GEnum161)0;
								}
								if (GClass1004.smethod_1(num2, false, genum161_))
								{
									gclass.method_62(GClass1328.gclass1183_0.int_0);
								}
							}
							gstruct = new GStruct84(-500f, -500f);
						}
						GClass1328.genum186_0 = GClass1328.gclass1183_0.genum186_0;
					}
					else if (GClass1328.gclass934_0.genum149_0 == GEnum149.OsuMania)
					{
						for (int j = 0; j < GClass1328.smethod_7().list_0.Count; j++)
						{
							GClass1328.smethod_7().list_0[j].bool_2 = GClass1328.smethod_7().list_0[j].method_22();
						}
						gstruct = new GStruct84(-500f, -500f);
					}
					else if (GClass1328.gclass1183_0.int_0 == GClass1328.gclass934_0.list_1[GClass1328.int_1 + 1].int_0)
					{
						gstruct = new GStruct84(GClass1328.gclass1183_0.float_0, GClass1328.gclass1183_0.float_1);
					}
					else if (GClass1328.gclass1183_0.int_0 >= GClass1519.int_4)
					{
						int index = Math.Max(0, GClass1328.int_1 - 1);
						int index2 = GClass1328.int_1;
						gstruct = GStruct84.Lerp(new GStruct84(GClass1328.gclass934_0.list_1[index].float_0, GClass1328.gclass934_0.list_1[index].float_1), new GStruct84(GClass1328.gclass934_0.list_1[index2].float_0, GClass1328.gclass934_0.list_1[index2].float_1), (GClass1328.gclass934_0.list_1[index2].int_0 == GClass1328.gclass934_0.list_1[index].int_0) ? 0f : Math.Max(0f, 1f - (float)(GClass1328.gclass934_0.list_1[index2].int_0 - GClass1519.int_4) / (float)(GClass1328.gclass934_0.list_1[index2].int_0 - GClass1328.gclass934_0.list_1[index].int_0)));
					}
					else
					{
						int index3 = GClass1328.int_1;
						int index4 = Math.Min(count - 1, GClass1328.int_1 + 1);
						gstruct = GStruct84.Lerp(new GStruct84(GClass1328.gclass934_0.list_1[index3].float_0, GClass1328.gclass934_0.list_1[index3].float_1), new GStruct84(GClass1328.gclass934_0.list_1[index4].float_0, GClass1328.gclass934_0.list_1[index4].float_1), (GClass1328.gclass934_0.list_1[index4].int_0 == GClass1328.gclass934_0.list_1[index3].int_0) ? 0f : GClass1614.smethod_18(1f - (float)(GClass1328.gclass934_0.list_1[index4].int_0 - GClass1519.int_4) / (float)(GClass1328.gclass934_0.list_1[index4].int_0 - GClass1328.gclass934_0.list_1[index3].int_0), 0f, 1f));
					}
					gstruct.X = GClass1614.smethod_18(gstruct.X, -500f, 1000f);
					gstruct.Y = GClass1614.smethod_18(gstruct.Y, -500f, 1000f);
					GClass1328.gstruct84_1 = gstruct;
					GClass1328.gstruct84_0 = GClass1187.gclass1387_0.method_16(gstruct);
					GClass1328.gstruct82_0 = new GStruct82((int)GClass1328.gstruct84_0.X, (int)GClass1328.gstruct84_0.Y);
					GClass567.bool_7 = false;
				}
				else if (GClass1328.bool_16 || GClass1328.bool_17)
				{
					GClass567.bool_7 = false;
					if (GClass1328.bool_17)
					{
						GClass1328.bool_25 = true;
						if (GClass567.bool_6 && !GClass567.bool_0)
						{
							GClass1328.bool_0 = false;
						}
						if (GClass567.gclass1367_0 != null && GClass567.bool_0)
						{
							GClass567.gclass1367_0.SetText(GClass1311.smethod_0(GEnum116.InputManager_HostFailed));
						}
					}
					else
					{
						GClass1328.bool_0 = true;
						float num3 = (count != 0) ? GClass1614.smethod_18((float)(GClass1328.gclass934_0.list_1[count - 1].int_0 - GClass1519.int_4) / 10f, 0f, 100f) : 0f;
						if (GClass567.gclass1367_0 != null)
						{
							string text = string.Format(GClass1311.smethod_0(GEnum116.InputManager_Buffering), num3);
							GClass567.gclass1367_0.SetText(text);
						}
					}
				}
			}
		}
		return result;
	}

	// Token: 0x060048E6 RID: 18662 RVA: 0x001DAB58 File Offset: 0x001D8D58
	private static void smethod_17(List<GEnum104> list_5)
	{
		if (list_5 == null)
		{
			list_5 = new List<GEnum104>();
		}
		List<GEnum104> list = new List<GEnum104>(list_5);
		GClass1595.bool_0 = (GClass1328.gstruct172_0.method_1(GEnum104.LeftControl) || GClass1328.gstruct172_0.method_1(GEnum104.RightControl));
		GClass1595.bool_1 = (GClass1328.gstruct172_0.method_1(GEnum104.LeftAlt) || GClass1328.gstruct172_0.method_1(GEnum104.RightAlt));
		GClass1595.bool_2 = (GClass1328.gstruct172_0.method_1(GEnum104.LeftShift) || GClass1328.gstruct172_0.method_1(GEnum104.RightShift));
		if (list_5 == null || list_5.Count == 0 || !GClass1328.bool_24)
		{
			GClass1328.double_1 = -120.0;
		}
		if (!GClass1595.bool_0)
		{
			bool flag = GClass1595.bool_1;
		}
		int num = 0;
		while (num != GClass1328.list_1.Count)
		{
			GEnum104 genum = GClass1328.list_1[num];
			if (!list_5.Contains(genum))
			{
				GClass1328.list_1.RemoveAt(num);
				GClass1328.int_7 = GClass1187.int_2;
				GClass1595.smethod_7(genum);
			}
			else
			{
				num++;
			}
		}
		TextInputControl textInputControl = GClass1328.smethod_32();
		if (textInputControl != null && textInputControl.method_2())
		{
			bool flag2 = false;
			if (list_5.Count >= 2 && list_5.Contains(GEnum104.LeftControl) && list_5.Contains(GEnum104.RightAlt))
			{
				flag2 = false;
			}
			else if (list_5.Count > 1 && (list_5.Contains(GEnum104.LeftAlt) || list_5.Contains(GEnum104.LeftControl) || list_5.Contains(GEnum104.RightAlt) || list_5.Contains(GEnum104.RightControl)))
			{
				flag2 = true;
			}
			else if (list_5.Count == 1 && GClass1338.smethod_16(list_5[0], GEnum189.BossKey))
			{
				flag2 = true;
			}
			else
			{
				for (int i = 0; i < list_5.Count; i++)
				{
					GEnum104 genum2 = list_5[i];
					if (genum2 >= (GEnum104)300)
					{
						flag2 = true;
					}
					else
					{
						if (genum2 <= GEnum104.Escape)
						{
							if (genum2 == GEnum104.Tab || genum2 == GEnum104.Enter || genum2 == GEnum104.Escape)
							{
								goto IL_284;
							}
						}
						else
						{
							switch (genum2)
							{
							case GEnum104.PageUp:
							case GEnum104.PageDown:
							case GEnum104.Up:
							case GEnum104.Down:
								goto IL_284;
							case GEnum104.End:
							case GEnum104.Home:
								break;
							case GEnum104.Left:
							case GEnum104.Right:
								flag2 = textInputControl.bool_0;
								goto IL_287;
							default:
								if (genum2 == GEnum104.Delete)
								{
									goto IL_284;
								}
								if (genum2 - GEnum104.LeftControl <= 3)
								{
									flag2 = true;
									goto IL_287;
								}
								break;
							}
						}
						string text = genum2.ToString();
						if (text[0] == 'F')
						{
							text = text.Substring(1);
							int genum102_;
							if (int.TryParse(text, out genum102_))
							{
								flag2 = true;
								goto IL_287;
							}
						}
						list_5.Remove(genum2);
						i--;
						goto IL_287;
						IL_284:
						flag2 = true;
					}
					IL_287:;
				}
			}
			if (!flag2)
			{
				GClass1328.double_1 = -120.0;
				GClass1328.list_1 = list;
				return;
			}
		}
		for (int j = 0; j < list_5.Count; j++)
		{
			GEnum104 genum3 = list_5[j];
			bool flag3 = false;
			if (GClass1328.list_1 != null)
			{
				for (int k = 0; k < GClass1328.list_1.Count; k++)
				{
					if (genum3 == GClass1328.list_1[k])
					{
						flag3 = true;
						break;
					}
				}
			}
			if (!flag3 && genum3 == GEnum104.Escape && GClass1187.genum113_1 == GEnum113.Play && GClass1328.smethod_0())
			{
				GClass539 gclass539_ = GClass1187.gclass539_0;
				string[] array = new string[16];
				array[0] = "Escape pressed: screen transition ";
				int num2 = 1;
				int genum102_ = (int)GClass1187.genum102_0;
				array[num2] = genum102_.ToString();
				array[2] = " at ";
				array[3] = GClass1187.double_7.ToString("0.#", CultureInfo.InvariantCulture);
				array[4] = ", input enabled ";
				array[5] = GClass1328.bool_13.ToString();
				array[6] = ", window active ";
				array[7] = GClass1187.gclass1187_0.method_1().ToString();
				array[8] = ", text box ";
				array[9] = (GClass1328.smethod_32() != null).ToString();
				array[10] = ", dialog ";
				array[11] = ((gclass539_ != null) ? ("\"" + gclass539_.string_0 + "\"") : "none");
				array[12] = ", cursor forced ";
				array[13] = GClass1187.smethod_64().ToString();
				array[14] = ", ";
				int num3 = 15;
				GClass567 gclass567_ = GClass567.gclass567_0;
				if (gclass567_ == null)
				{
					goto IL_423;
				}
				string text2;
				if ((text2 = gclass567_.method_13()) == null)
				{
					goto IL_423;
				}
				IL_429:
				array[num3] = text2;
				GClass1328.smethod_37(string.Concat(array));
				goto IL_434;
				IL_423:
				text2 = "no play screen";
				goto IL_429;
			}
			IL_434:
			if (GClass1187.genum102_0 != (GEnum102)0)
			{
				if (!flag3)
				{
					GClass1328.double_0 = -100.0;
					GClass1328.double_1 = -120.0;
					string text3 = null;
					bool flag4;
					if (flag4 = GClass1187.smethod_66(null, genum3))
					{
						text3 = "a global shortcut";
					}
					if (!flag4 && textInputControl != null && textInputControl.gclass1414_0 != null && (flag4 = textInputControl.gclass1414_0.HandleKey(null, genum3, true)))
					{
						string str = "a text box";
						TextInputControl textInputControl2 = textInputControl.gclass1414_0.textInputControl_0;
						text3 = str + ((((textInputControl2 != null) ? textInputControl2.TextBox : null) == null || !textInputControl.gclass1414_0.textInputControl_0.TextBox.bool_0) ? string.Empty : " (IME composition in progress)");
					}
					if (!flag4 && GClass1187.gclass581_0 != null && (flag4 = GClass1187.gclass581_0.method_11(null, genum3, true)))
					{
						text3 = "the volume control";
					}
					if (!flag4 && GClass1187.gclass539_0 != null)
					{
						text3 = "the dialog \"" + GClass1187.gclass539_0.string_0 + "\"";
						flag4 = GClass1187.gclass539_0.OnKeyDown(genum3);
						flag4 = true;
					}
					if (GClass1187.smethod_64())
					{
						flag4 = true;
						text3 = "the forced cursor (a message box or setup)";
					}
					if (text3 != null && GClass1187.genum113_1 == GEnum113.Play && GClass1328.smethod_0())
					{
						GClass1328.smethod_37("key " + genum3.ToString() + " taken by " + text3);
					}
					if (!flag4 && GClass1187.gclass582_0.method_17())
					{
						flag4 = GClass1187.gclass582_0.method_15(null, genum3, true);
					}
					if (!flag4)
					{
						GClass1328.int_7 = GClass1187.int_2;
						GClass1595.smethod_6(genum3);
					}
				}
				else
				{
					for (int l = 0; l < GClass1328.list_1.Count; l++)
					{
						if (genum3 == GClass1328.list_1[l])
						{
							break;
						}
					}
				}
			}
		}
		int num4 = 0;
		for (int m = 0; m < GClass1328.list_1.Count; m++)
		{
			if (GClass1328.list_1[m] - GEnum104.LeftShift > 5)
			{
				num4++;
			}
		}
		if (num4 > 0)
		{
			if (GClass1328.double_1 >= 100.0)
			{
				GClass1328.double_1 -= 100.0;
				if (GClass1328.list_1 != null)
				{
					foreach (GEnum104 genum4 in list_5)
					{
						using (List<GEnum104>.Enumerator enumerator2 = GClass1328.list_1.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								GEnum104 genum5 = enumerator2.Current;
								if (genum4 == genum5)
								{
									break;
								}
							}
							goto IL_75A;
						}
						IL_6CA:
						if (genum4 == GEnum104.Zoom)
						{
							continue;
						}
						bool flag5 = false;
						if (textInputControl != null && textInputControl.gclass1414_0 != null)
						{
							flag5 = textInputControl.gclass1414_0.HandleKey(null, genum4, false);
						}
						if (!flag5 && GClass1187.gclass581_0 != null)
						{
							flag5 = GClass1187.gclass581_0.method_11(null, genum4, false);
						}
						if (!flag5 && GClass1187.gclass582_0.method_17())
						{
							flag5 = GClass1187.gclass582_0.method_15(null, genum4, false);
						}
						if (!flag5 && GClass1187.gclass539_0 != null)
						{
							flag5 = true;
						}
						if (!flag5)
						{
							GClass1328.int_7 = GClass1187.int_2;
							GClass1595.smethod_8(genum4, false);
							continue;
						}
						continue;
						IL_75A:
						if (genum4 != GEnum104.Attn)
						{
							goto IL_6CA;
						}
					}
				}
			}
			GClass1328.double_1 += GClass1187.double_8;
		}
		else
		{
			GClass1328.double_1 = -120.0;
		}
		GClass1328.list_1 = list;
	}

	// Token: 0x060048E7 RID: 18663 RVA: 0x00033466 File Offset: 0x00031666
	internal static void smethod_18()
	{
		if (GClass1328.bool_2)
		{
			GClass1340.bool_3 = false;
			GClass1340.gstruct84_0 = GClass1328.gstruct84_0;
			GClass1328.bool_2 = false;
			GClass1340.smethod_39();
		}
	}

	// Token: 0x060048E8 RID: 18664 RVA: 0x001DB324 File Offset: 0x001D9524
	internal static void smethod_19()
	{
		GClass1328.smethod_20();
		GClass1328.genum103_1 = GEnum103.Released;
		GClass1328.genum103_6 = GEnum103.Released;
		GClass1328.bool_7 = false;
		GClass1328.bool_22 = false;
		GClass1328.bool_8 = false;
		GClass1328.bool_23 = false;
		GClass1340.bool_2 = false;
		GClass1340.bool_1 = false;
		GClass1340.mouseButtons_2 = MouseButtons.None;
		GClass1340.mouseButtons_0 = MouseButtons.None;
		GClass1340.mouseButtons_1 = MouseButtons.None;
	}

	// Token: 0x060048E9 RID: 18665 RVA: 0x0003348A File Offset: 0x0003168A
	internal static void smethod_20()
	{
		GClass1328.genum103_0 = GEnum103.Released;
		GClass1328.bool_4 = false;
		GClass1328.bool_3 = false;
		GClass1328.bool_6 = false;
		GClass1328.bool_5 = false;
		GClass1328.genum103_5 = GEnum103.Released;
		GClass1328.bool_19 = false;
		GClass1328.bool_18 = false;
		GClass1328.bool_21 = false;
		GClass1328.bool_20 = false;
	}

	// Token: 0x060048EA RID: 18666 RVA: 0x001DB378 File Offset: 0x001D9578
	internal static int smethod_21()
	{
		int num = 0;
		for (int i = 0; i < GClass1328.smethod_7().list_0.Count; i++)
		{
			if (GClass1328.smethod_7().list_0[i].method_22())
			{
				num = ((!(GClass567.gclass567_0.gclass1095_0 is GClass1099) || !GClass1328.smethod_7().method_41()) ? (num + GClass1328.smethod_7().list_0[i].method_19()) : ((i != GClass1328.smethod_7().list_0.Count - 1) ? (num + GClass1328.smethod_7().list_0[i + 1].method_19()) : (num + GClass1328.smethod_7().list_0[0].method_19())));
			}
		}
		return num;
	}

	// Token: 0x060048EB RID: 18667 RVA: 0x001DB43C File Offset: 0x001D963C
	internal static void smethod_22()
	{
		GClass1328.genum103_0 = GClass1340.smethod_1();
		GClass1328.bool_4 = (GClass1328.genum103_0 == GEnum103.Pressed && (!GClass1328.bool_11 || !GClass1328.bool_7));
		GClass1328.bool_3 = (GClass1328.genum103_0 == GEnum103.Pressed);
		GClass1328.bool_6 = false;
		GClass1328.bool_5 = false;
		GClass1328.genum103_5 = GClass1340.smethod_3();
		GClass1328.bool_19 = (GClass1328.genum103_5 == GEnum103.Pressed && (!GClass1328.bool_11 || !GClass1328.bool_22));
		GClass1328.bool_18 = (GClass1328.genum103_5 == GEnum103.Pressed);
		GClass1328.bool_21 = false;
		GClass1328.bool_20 = false;
	}

	// Token: 0x060048EC RID: 18668 RVA: 0x001DB4D4 File Offset: 0x001D96D4
	private static void smethod_23()
	{
		if (GClass1187.genum113_1 == GEnum113.Play)
		{
			GEnum104 genum104_;
			if ((genum104_ = GClass1338.smethod_12((GEnum191)0)) != GEnum104.None)
			{
				bool flag;
				GClass1328.bool_3 |= (flag = (GClass1328.gstruct172_0.method_1(genum104_) || GClass1594.smethod_2(genum104_)));
				GClass1328.bool_4 |= (flag && (!GClass1328.bool_11 || (!GClass1328.gstruct172_1.method_1(genum104_) && !GClass1594.smethod_3(genum104_))));
			}
			if ((genum104_ = GClass1338.smethod_12((GEnum191)1)) != GEnum104.None)
			{
				bool flag2;
				GClass1328.bool_5 |= (flag2 = (GClass1328.gstruct172_0.method_1(genum104_) || GClass1594.smethod_2(genum104_)));
				GClass1328.bool_6 |= (flag2 && (!GClass1328.bool_11 || (!GClass1328.gstruct172_1.method_1(genum104_) && !GClass1594.smethod_3(genum104_))));
			}
			if ((genum104_ = GClass1338.smethod_12((GEnum191)2)) != GEnum104.None)
			{
				bool flag3;
				GClass1328.bool_18 |= (flag3 = (GClass1328.gstruct172_0.method_1(genum104_) || GClass1594.smethod_2(genum104_)));
				GClass1328.bool_19 |= (flag3 && (!GClass1328.bool_11 || (!GClass1328.gstruct172_1.method_1(genum104_) && !GClass1594.smethod_3(genum104_))));
			}
			if (GClass1338.smethod_12((GEnum191)3) != GEnum104.None)
			{
				genum104_ = GClass1338.smethod_12((GEnum191)3);
				bool flag4;
				GClass1328.bool_20 |= (flag4 = (GClass1328.gstruct172_0.method_1(genum104_) || GClass1594.smethod_2(genum104_)));
				GClass1328.bool_21 |= (flag4 && (!GClass1328.bool_11 || (!GClass1328.gstruct172_1.method_1(genum104_) && !GClass1594.smethod_3(genum104_))));
			}
			if ((GClass1328.bool_6 || GClass1328.bool_4) && !GClass1328.smethod_0())
			{
				GClass1328.genum103_0 = GEnum103.Pressed;
			}
			if ((GClass1328.bool_19 || GClass1328.bool_21) && !GClass1328.smethod_0())
			{
				GClass1328.genum103_5 = GEnum103.Pressed;
			}
		}
	}

	// Token: 0x060048ED RID: 18669 RVA: 0x000334C8 File Offset: 0x000316C8
	internal static bool smethod_24()
	{
		return (GClass1328.smethod_0() && GClass1328.bool_12) || GClass567.bool_11;
	}

	// Token: 0x060048EE RID: 18670 RVA: 0x001DB6B4 File Offset: 0x001D98B4
	private static void smethod_25()
	{
		if (GClass1328.gclass1360_0 == null || GClass1328.gclass1360_1 == null)
		{
			return;
		}
		GClass1328.gclass1360_1.gstruct84_1 = GClass1328.gclass1360_0.gstruct84_1;
		GClass1328.gclass1360_1.float_3 = GClass1328.gclass1360_0.float_3;
		if (!GClass1328.gclass1360_0.bool_3)
		{
			return;
		}
		GClass1380 gclass1380_ = GClass651.gclass1380_0;
		if (gclass1380_ == null || gclass1380_.method_4() || gclass1380_.method_2() < 5 || !GClass1486.gclass1491_44.method_0())
		{
			GClass1328.gstruct84_2 = -GStruct84.One;
			return;
		}
		if (GClass1328.gstruct84_2 == -GStruct84.One || (GClass1328.smethod_24() && (!GClass1340.smethod_23(GClass1328.gstruct84_2, -100) || !GClass1340.smethod_23(GClass1328.gclass1360_0.gstruct84_1, -100))))
		{
			GClass1328.gstruct84_2 = GClass1328.gclass1360_0.gstruct84_1;
		}
		GClass646 gclass = GClass651.smethod_4();
		if (gclass == null)
		{
			return;
		}
		if (GClass1328.gclass1360_1.GetTexture() != null)
		{
			float num = (float)gclass1380_.method_2() * 0.625f * GClass1187.gclass1433_0.method_2() * GClass1328.gclass1360_0.float_2 / 2.5f;
			if (GStruct84.Distance(GClass1328.gstruct84_2, GClass1328.gclass1360_0.gstruct84_1) < num)
			{
				return;
			}
			List<GStruct84> list = (GClass1328.smethod_24() || GClass1328.ginterface60_0 == null) ? new List<GStruct84>() : GClass1328.ginterface60_0.GetPositionHistory();
			list.Add(GClass1328.gclass1360_0.gstruct84_1);
			foreach (GStruct84 gstruct in list)
			{
				float num2 = GStruct84.Distance(GClass1328.gstruct84_2, gstruct) / num;
				for (int i = 0; i < (int)num2; i++)
				{
					GClass1187.gclass1355_0.method_0(GStruct84.Lerp(GClass1328.gstruct84_2, gstruct, (float)i / num2));
				}
				if (num2 > 0f)
				{
					GClass1328.gstruct84_2 = GStruct84.Lerp(GClass1328.gstruct84_2, gstruct, (float)((int)num2) / num2);
				}
			}
			list.RemoveAt(list.Count - 1);
		}
		else
		{
			if (!GClass1187.bool_4 && (double)(GClass1187.int_2 - GClass1328.int_6) < 16.666666666666668)
			{
				return;
			}
			GClass1360 gclass2 = new GClass1360(gclass1380_, (GEnum196)16, gclass.CursorCentre ? GEnum275.Centre : GEnum275.TopLeft, (GEnum263)0, GClass1328.gclass1360_0.gstruct84_1, GClass1328.gclass1360_0.float_0 - 0.001f, false, GClass1328.gclass1360_0.gstruct88_1, null)
			{
				float_2 = GClass1328.gclass1360_0.float_2,
				gstruct84_2 = GClass1328.gclass1360_0.gstruct84_2,
				float_1 = (gclass.CursorTrailRotate ? GClass1328.gclass1360_0.float_1 : 0f)
			};
			if (GClass1187.gclass1405_1 != null)
			{
				GClass1187.gclass1405_1.method_11(gclass2);
			}
			gclass2.method_15(150, (GEnum264)0, 0);
		}
		GClass1328.int_6 = GClass1187.int_2;
	}

	// Token: 0x060048EF RID: 18671 RVA: 0x001DB99C File Offset: 0x001D9B9C
	public static GClass1593 smethod_26(Type type_0)
	{
		GClass1328.GClass1331 gclass = new GClass1328.GClass1331();
		gclass.type_0 = type_0;
		return GClass1328.list_0.Find(new Predicate<GClass1593>(gclass.method_0));
	}

	// Token: 0x060048F0 RID: 18672 RVA: 0x001DB9CC File Offset: 0x001D9BCC
	public static bool smethod_27(GClass1593 gclass1593_0)
	{
		try
		{
			if (gclass1593_0.Initialize())
			{
				int num = GClass1328.list_0.BinarySearch(gclass1593_0, new GClass1603());
				if (num < 0)
				{
					num = ~num;
				}
				GClass1328.list_0.Insert(num, gclass1593_0);
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	// Token: 0x060048F1 RID: 18673 RVA: 0x001DBA24 File Offset: 0x001D9C24
	internal static void smethod_28()
	{
		GEnum148 genum148_ = (GClass567.gclass934_0 != null) ? GClass567.gclass934_0.gclass615_0.method_0() : GClass942.genum148_0;
		float float_ = 1f;
		if (GClass1187.genum113_1 == GEnum113.Play && GClass1486.gclass1491_115.method_0() && GClass567.smethod_0() == GEnum149.Osu)
		{
			float_ = 1f - 0.7f * (float)(GClass1095.smethod_7((double)GClass1117.smethod_4(GEnum170.CircleSize, GClass1507.smethod_4().float_1), 1.3, genum148_) - 4.0) / 5f;
		}
		if (GClass1328.gclass1360_0 != null)
		{
			GClass1328.gclass1360_0.gstruct84_2 = float_ * GStruct84.One * (float)GClass1486.gclass1492_1.GetValue();
		}
		if (GClass1328.gclass1360_1 != null)
		{
			GClass1328.gclass1360_1.gstruct84_2 = GClass1328.gclass1360_0.gstruct84_2;
		}
	}

	// Token: 0x060048F2 RID: 18674 RVA: 0x000334DF File Offset: 0x000316DF
	internal static void smethod_29(TextInputControl textInputControl_1)
	{
		if (!GClass1328.list_2.Remove(textInputControl_1))
		{
			GClass1187.smethod_0().Controls.Add(textInputControl_1);
		}
		GClass1328.list_2.Add(textInputControl_1);
		textInputControl_1.SendToBack();
		GClass1328.smethod_31(true);
	}

	// Token: 0x060048F3 RID: 18675 RVA: 0x00033516 File Offset: 0x00031716
	internal static void smethod_30(TextInputControl textInputControl_1)
	{
		if (textInputControl_1 != GClass1328.textInputControl_0)
		{
			GClass1187.smethod_0().Controls.Remove(textInputControl_1);
			GClass1328.list_2.Remove(textInputControl_1);
			GClass1328.smethod_31(true);
		}
	}

	// Token: 0x060048F4 RID: 18676 RVA: 0x001DBAF8 File Offset: 0x001D9CF8
	internal static TextInputControl smethod_31(bool bool_31)
	{
		TextInputControl textInputControl = GClass1328.smethod_32();
		if (textInputControl == null)
		{
			return null;
		}
		if (!GClass1187.smethod_64() && GClass1187.gclass1187_0.method_1() && (!textInputControl.Focused || bool_31))
		{
			textInputControl.Focus();
		}
		return textInputControl;
	}

	// Token: 0x060048F5 RID: 18677 RVA: 0x001DBB38 File Offset: 0x001D9D38
	internal static TextInputControl smethod_32()
	{
		if (GClass1328.list_2.Count == 0)
		{
			return null;
		}
		for (int i = GClass1328.list_2.Count - 1; i >= 0; i--)
		{
			TextInputControl textInputControl = GClass1328.list_2[i];
			if (textInputControl.method_2())
			{
				return textInputControl;
			}
		}
		return null;
	}

	// Token: 0x060048F6 RID: 18678 RVA: 0x001DBB84 File Offset: 0x001D9D84
	internal static bool smethod_33()
	{
		if (GClass1486.gclass1492_4 != 1.0 && !GClass1486.gclass1491_135 && GClass1187.smethod_38())
		{
			GClass1486.gclass1491_135.method_1(true);
			GClass1233.smethod_4(GClass1311.smethod_0(GEnum116.Options_Input_RawInputRequired), GStruct88.OrangeRed, 10000, null);
			return true;
		}
		return false;
	}

	// Token: 0x060048F7 RID: 18679 RVA: 0x001DBBE4 File Offset: 0x001D9DE4
	internal static void smethod_34(GStruct84 gstruct84_5)
	{
		GClass1340.smethod_14(new GStruct82((int)Math.Round((double)gstruct84_5.X), (int)Math.Round((double)gstruct84_5.Y)), false);
		GClass1328.gstruct84_0 = gstruct84_5;
		GClass1328.gstruct84_4 = GClass1328.gstruct84_0;
		GClass1328.ginterface60_0 = null;
		GClass1340.smethod_22();
	}

	// Token: 0x060048F8 RID: 18680 RVA: 0x001DBC34 File Offset: 0x001D9E34
	internal static void smethod_35(GStruct84 gstruct84_5)
	{
		foreach (GClass1593 gclass in GClass1328.list_0)
		{
			if (gclass != GClass1328.ginterface60_0 && gclass is GInterface60)
			{
				((GInterface60)gclass).SetPosition(gstruct84_5);
			}
		}
	}

	// Token: 0x060048F9 RID: 18681 RVA: 0x001DBC9C File Offset: 0x001D9E9C
	private static void smethod_36()
	{
		GClass1187.smethod_55(new GDelegate130(GClass1328.GClass1329.Instance.method_1));
		List<GEnum192> list = new List<GEnum192>((GEnum192[])Enum.GetValues(typeof(GEnum192)));
		list.Reverse();
		foreach (GEnum192 genum192_ in list)
		{
			GClass1328.list_4.Add(new GClass1335(genum192_, true));
		}
	}

	// Token: 0x060048FA RID: 18682 RVA: 0x00033543 File Offset: 0x00031743
	internal static void smethod_37(string string_1)
	{
		if (GClass1187.int_2 - GClass1328.int_8 < 1000)
		{
			return;
		}
		GClass1328.int_8 = GClass1187.int_2;
		GClass1479.smethod_4("Replay input: " + string_1, GEnum206.Runtime, (GEnum245)2);
	}

	// Token: 0x060048FB RID: 18683 RVA: 0x001DBD28 File Offset: 0x001D9F28
	internal static void smethod_38(GEnum249 genum249_0)
	{
		using (List<GClass1335>.Enumerator enumerator = GClass1328.list_4.GetEnumerator())
		{
			while (enumerator.MoveNext() && !enumerator.Current.method_2(genum249_0))
			{
			}
		}
	}

	// Token: 0x060048FC RID: 18684 RVA: 0x001DBD78 File Offset: 0x001D9F78
	internal static void smethod_39(GEnum249 genum249_0, GDelegate134 gdelegate134_0, GEnum192 genum192_0, GEnum193 genum193_0)
	{
		GClass1328.GClass1332 subscription = new GClass1328.GClass1332();
		subscription.genum192_0 = genum192_0;
		subscription.genum249_0 = genum249_0;
		subscription.gdelegate134_0 = gdelegate134_0;
		subscription.gclass1335_0 = GClass1328.list_4.Find((GClass1335 gclass1335_0) => gclass1335_0.genum192_0 == subscription.genum192_0);
		GClass1328.GClass1333 gclass = new GClass1328.GClass1333();
		gclass.gclass1332_0 = subscription;
		if (genum193_0 != (GEnum193)0)
		{
			if (genum193_0 == (GEnum193)3)
			{
				gclass.gdelegate134_0 = null;
				gclass.gdelegate134_0 = new GDelegate134(gclass.method_0);
				gclass.gclass1332_0.gclass1335_0.method_0(gclass.gclass1332_0.genum249_0, gclass.gdelegate134_0);
			}
		}
		else
		{
			GClass1328.queue_1.Enqueue(new GDelegate130(gclass.gclass1332_0.method_0));
		}
		subscription.gclass1335_0.method_0(subscription.genum249_0, subscription.gdelegate134_0);
	}

	// Token: 0x060048FD RID: 18685 RVA: 0x001DBE74 File Offset: 0x001DA074
	internal static void smethod_40(GEnum249 genum249_0, GDelegate134 gdelegate134_0, GEnum192 genum192_0)
	{
		GClass1328.GClass1334 gclass = new GClass1328.GClass1334();
		gclass.genum192_0 = genum192_0;
		GClass1328.list_4.Find(new Predicate<GClass1335>(gclass.method_0)).method_1(genum249_0, gdelegate134_0);
	}

	// Token: 0x04003620 RID: 13856
	internal static readonly Rectangle rectangle_0 = Cursor.Clip;

	// Token: 0x04003621 RID: 13857
	private static readonly List<GClass1593> list_0 = new List<GClass1593>();

	// Token: 0x04003622 RID: 13858
	private static readonly Queue<GDelegate130> queue_0 = new Queue<GDelegate130>();

	// Token: 0x04003623 RID: 13859
	internal static bool bool_0;

	// Token: 0x04003624 RID: 13860
	internal static GStruct82 gstruct82_0;

	// Token: 0x04003625 RID: 13861
	internal static GStruct84 gstruct84_0;

	// Token: 0x04003626 RID: 13862
	internal static int int_0;

	// Token: 0x04003627 RID: 13863
	internal static string string_0;

	// Token: 0x04003628 RID: 13864
	private static bool bool_1;

	// Token: 0x04003629 RID: 13865
	internal static bool bool_2;

	// Token: 0x0400362A RID: 13866
	internal static GStruct172 gstruct172_0;

	// Token: 0x0400362B RID: 13867
	private static GStruct172 gstruct172_1;

	// Token: 0x0400362C RID: 13868
	internal static GEnum186 genum186_0;

	// Token: 0x0400362D RID: 13869
	internal static GEnum103 genum103_0;

	// Token: 0x0400362E RID: 13870
	internal static bool bool_3;

	// Token: 0x0400362F RID: 13871
	internal static bool bool_4;

	// Token: 0x04003630 RID: 13872
	internal static bool bool_5;

	// Token: 0x04003631 RID: 13873
	internal static bool bool_6;

	// Token: 0x04003632 RID: 13874
	internal static GEnum103 genum103_1;

	// Token: 0x04003633 RID: 13875
	internal static bool bool_7;

	// Token: 0x04003634 RID: 13876
	internal static bool bool_8;

	// Token: 0x04003635 RID: 13877
	internal static bool bool_9 = true;

	// Token: 0x04003636 RID: 13878
	private static bool bool_10;

	// Token: 0x04003637 RID: 13879
	internal static bool bool_11;

	// Token: 0x04003638 RID: 13880
	private static GEnum103 genum103_2;

	// Token: 0x04003639 RID: 13881
	private static GEnum103 genum103_3;

	// Token: 0x0400363A RID: 13882
	private static GEnum103 genum103_4;

	// Token: 0x0400363B RID: 13883
	internal static List<GEnum104> list_1 = new List<GEnum104>();

	// Token: 0x0400363C RID: 13884
	private static double double_0;

	// Token: 0x0400363D RID: 13885
	private static double double_1;

	// Token: 0x0400363E RID: 13886
	internal static bool bool_12 = true;

	// Token: 0x0400363F RID: 13887
	internal static bool bool_13 = true;

	// Token: 0x04003640 RID: 13888
	internal static int int_1;

	// Token: 0x04003641 RID: 13889
	internal static GStruct84 gstruct84_1;

	// Token: 0x04003642 RID: 13890
	private static bool bool_14;

	// Token: 0x04003643 RID: 13891
	internal static GEnum128 genum128_0;

	// Token: 0x04003644 RID: 13892
	internal static readonly object object_0 = new object();

	// Token: 0x04003645 RID: 13893
	internal static bool bool_15;

	// Token: 0x04003646 RID: 13894
	internal static GClass934 gclass934_0;

	// Token: 0x04003647 RID: 13895
	internal static bool bool_16;

	// Token: 0x04003648 RID: 13896
	internal static int int_2;

	// Token: 0x04003649 RID: 13897
	internal static bool bool_17;

	// Token: 0x0400364A RID: 13898
	internal static GEnum103 genum103_5;

	// Token: 0x0400364B RID: 13899
	internal static bool bool_18;

	// Token: 0x0400364C RID: 13900
	internal static bool bool_19;

	// Token: 0x0400364D RID: 13901
	internal static bool bool_20;

	// Token: 0x0400364E RID: 13902
	internal static bool bool_21;

	// Token: 0x0400364F RID: 13903
	internal static GEnum103 genum103_6;

	// Token: 0x04003650 RID: 13904
	internal static bool bool_22;

	// Token: 0x04003651 RID: 13905
	internal static bool bool_23;

	// Token: 0x04003652 RID: 13906
	internal static GClass1360 gclass1360_0;

	// Token: 0x04003653 RID: 13907
	internal static GClass1255 gclass1255_0;

	// Token: 0x04003654 RID: 13908
	internal static GClass1415 gclass1415_0;

	// Token: 0x04003655 RID: 13909
	internal static TextInputControl textInputControl_0;

	// Token: 0x04003656 RID: 13910
	private static bool bool_24;

	// Token: 0x04003657 RID: 13911
	internal static bool bool_25;

	// Token: 0x04003658 RID: 13912
	internal static bool bool_26 = false;

	// Token: 0x04003659 RID: 13913
	private static bool bool_27 = false;

	// Token: 0x0400365A RID: 13914
	internal static GInterface60 ginterface60_0;

	// Token: 0x0400365B RID: 13915
	internal static int int_3 = 0;

	// Token: 0x0400365C RID: 13916
	internal static int int_4;

	// Token: 0x0400365D RID: 13917
	private static int int_5 = 0;

	// Token: 0x0400365E RID: 13918
	private static GStruct84 gstruct84_2 = -GStruct84.One;

	// Token: 0x0400365F RID: 13919
	internal static GClass1360 gclass1360_1;

	// Token: 0x04003660 RID: 13920
	private static int int_6 = 0;

	// Token: 0x04003661 RID: 13921
	internal static List<TextInputControl> list_2 = new List<TextInputControl>();

	// Token: 0x04003662 RID: 13922
	public static bool bool_28;

	// Token: 0x04003663 RID: 13923
	public static int int_7;

	// Token: 0x04003664 RID: 13924
	private static List<GEnum104> list_3 = new List<GEnum104>();

	// Token: 0x04003665 RID: 13925
	public static bool bool_29;

	// Token: 0x04003666 RID: 13926
	internal static GClass1183 gclass1183_0;

	// Token: 0x04003667 RID: 13927
	private static bool bool_30;

	// Token: 0x04003668 RID: 13928
	internal static GStruct84 gstruct84_3;

	// Token: 0x04003669 RID: 13929
	internal static GStruct84 gstruct84_4;

	// Token: 0x0400366A RID: 13930
	private static List<GClass1335> list_4 = new List<GClass1335>();

	// Token: 0x0400366B RID: 13931
	private static Queue<GDelegate130> queue_1 = new Queue<GDelegate130>();

	// Token: 0x0400366C RID: 13932
	private static int int_8 = -10000;

	// Token: 0x02000A4B RID: 2635
	[Serializable]
	public sealed class GClass1329
	{
		// Token: 0x060048FF RID: 18687 RVA: 0x0001D37E File Offset: 0x0001B57E
		internal bool method_0(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Scale;
		}

		// Token: 0x06004900 RID: 18688 RVA: 0x00033574 File Offset: 0x00031774
		internal void method_1()
		{
			while (GClass1328.queue_1.Count != 0)
			{
				GClass1328.queue_1.Dequeue()();
			}
		}

		// Token: 0x0400366D RID: 13933
		public static readonly GClass1328.GClass1329 Instance = new GClass1328.GClass1329();

		// Token: 0x0400366E RID: 13934
		public static Predicate<GClass1413> predicate;

		// Token: 0x0400366F RID: 13935
		public static Predicate<GClass1413> predicate2;

		// Token: 0x04003670 RID: 13936
		public static GDelegate130 voidDelegate;
	}

	// Token: 0x02000A4C RID: 2636
	public sealed class GClass1330
	{
		// Token: 0x06004903 RID: 18691 RVA: 0x001DBF5C File Offset: 0x001DA15C
		internal void Apply()
		{
			bool flag = !GClass1328.textInputControl_0.method_2();
			if (this.bool_0 && flag)
			{
				GClass1328.textInputControl_0.method_3(true);
			}
			GClass1328.textInputControl_0.TextBox.Text = this.string_0;
			GClass1328.textInputControl_0.TextBox.Select(Math.Max(0, this.string_0.Length), 0);
			if (flag)
			{
				GClass1328.textInputControl_0.method_3(false);
			}
		}

		// Token: 0x04003671 RID: 13937
		public bool bool_0;

		// Token: 0x04003672 RID: 13938
		public string string_0;
	}

	// Token: 0x02000A4D RID: 2637
	public sealed class GClass1331
	{
		// Token: 0x06004905 RID: 18693 RVA: 0x000335A0 File Offset: 0x000317A0
		internal bool method_0(GClass1593 gclass1593_0)
		{
			return gclass1593_0.GetType() == this.type_0;
		}

		// Token: 0x04003673 RID: 13939
		public Type type_0;
	}

	// Token: 0x02000A4E RID: 2638
	public sealed class GClass1332
	{
		// Token: 0x06004907 RID: 18695 RVA: 0x000335B3 File Offset: 0x000317B3
		internal void method_0()
		{
			GClass1328.list_4.Find(new Predicate<GClass1335>(this.method_1)).method_1(this.genum249_0, this.gdelegate134_0);
		}

		// Token: 0x06004908 RID: 18696 RVA: 0x000335DC File Offset: 0x000317DC
		internal bool method_1(GClass1335 gclass1335_1)
		{
			return gclass1335_1.genum192_0 == this.genum192_0;
		}

		// Token: 0x04003674 RID: 13940
		public GEnum192 genum192_0;

		// Token: 0x04003675 RID: 13941
		public GEnum249 genum249_0;

		// Token: 0x04003676 RID: 13942
		public GDelegate134 gdelegate134_0;

		// Token: 0x04003677 RID: 13943
		public GClass1335 gclass1335_0;
	}

	// Token: 0x02000A4F RID: 2639
	public sealed class GClass1333
	{
		// Token: 0x0600490A RID: 18698 RVA: 0x000335EC File Offset: 0x000317EC
		internal bool method_0(object object_0, EventArgs eventArgs_0)
		{
			GClass1187.gclass621_0.Schedule(new GDelegate130(this.method_1), true);
			return false;
		}

		// Token: 0x0600490B RID: 18699 RVA: 0x001DBFD0 File Offset: 0x001DA1D0
		internal void method_1()
		{
			this.gclass1332_0.gclass1335_0.method_1(this.gclass1332_0.genum249_0, this.gclass1332_0.gdelegate134_0);
			this.gclass1332_0.gclass1335_0.method_1(this.gclass1332_0.genum249_0, this.gdelegate134_0);
		}

		// Token: 0x04003678 RID: 13944
		public GDelegate134 gdelegate134_0;

		// Token: 0x04003679 RID: 13945
		public GClass1328.GClass1332 gclass1332_0;
	}

	// Token: 0x02000A50 RID: 2640
	public sealed class GClass1334
	{
		// Token: 0x0600490D RID: 18701 RVA: 0x00033607 File Offset: 0x00031807
		internal bool method_0(GClass1335 gclass1335_0)
		{
			return gclass1335_0.genum192_0 == this.genum192_0;
		}

		// Token: 0x0400367A RID: 13946
		public GEnum192 genum192_0;
	}

	// Token: 0x02000A51 RID: 2641
	[CompilerGenerated]
	private static class <>O
	{
		// Token: 0x0400367B RID: 13947
		public static GDelegate130 <0>__OnWindowSizeChanged;

		// Token: 0x0400367C RID: 13948
		public static EventHandler <1>__OnWindowFocusChanged;

		// Token: 0x0400367D RID: 13949
		public static GDelegate130 <2>__DispatchClickRepeat;

		// Token: 0x0400367E RID: 13950
		public static GDelegate130 <3>__DispatchDoubleClick;

		// Token: 0x0400367F RID: 13951
		public static GDelegate130 <4>__DispatchClick;

		// Token: 0x04003680 RID: 13952
		public static GDelegate130 <5>__DispatchGameplayPress;

		// Token: 0x04003681 RID: 13953
		public static GDelegate130 <6>__DispatchRelease;

		// Token: 0x04003682 RID: 13954
		public static GDelegate130 <7>__DispatchDragEnd;
	}
}
