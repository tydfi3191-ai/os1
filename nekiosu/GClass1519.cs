using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using osu_gameplay;
using osu_ui;

// Token: 0x02000B9A RID: 2970
public static class GClass1519
{
	// Token: 0x06005186 RID: 20870 RVA: 0x0003860D File Offset: 0x0003680D
	internal static bool smethod_0()
	{
		return GClass1519.bool_8;
	}

	// Token: 0x06005187 RID: 20871 RVA: 0x00208AF0 File Offset: 0x00206CF0
	internal static void smethod_1(bool bool_13)
	{
		GClass1519.bool_8 = bool_13;
		if (!GClass1519.bool_8 && GClass1519.bool_2)
		{
			if (GClass1519.int_4 < 0)
			{
				GClass1519.smethod_7();
				GClass1519.smethod_3(0, false, false);
				return;
			}
			if (GClass1519.int_4 > GClass1519.smethod_8())
			{
				GClass1519.smethod_7();
				GClass1519.smethod_3(GClass1519.smethod_8(), false, false);
			}
		}
	}

	// Token: 0x06005188 RID: 20872 RVA: 0x00208B44 File Offset: 0x00206D44
	internal static void smethod_2()
	{
		if (GClass1519.gclass1531_0 == null)
		{
			return;
		}
		GClass1519.gclass1531_0.Update();
		if (GClass1519.smethod_0())
		{
			if (GClass1519.int_4 >= -GClass1519.int_8 && GClass1519.int_4 <= GClass1519.smethod_8() - GClass1519.int_8)
			{
				if (GClass1519.bool_2)
				{
					GClass1519.bool_2 = false;
					GClass1519.bool_9 = false;
					GClass1519.int_0 = -1;
					if (GClass1519.genum277_0 == (GEnum277)1)
					{
						if (!GClass1519.gclass1531_0.IsPlaying())
						{
							GClass1519.gclass1531_0.Seek((double)(GClass1519.int_4 + GClass1519.int_8));
							GClass1519.gclass1531_0.Play(true);
						}
					}
					else
					{
						GClass1519.gclass1531_0.Seek((double)(GClass1519.int_4 + GClass1519.int_8));
					}
				}
			}
			else if (!GClass1519.bool_2 && GClass1519.genum277_0 != (GEnum277)1)
			{
				GClass1519.bool_2 = true;
				GClass1519.gclass1531_0.Pause();
			}
		}
		double position = GClass1519.gclass1531_0.GetPosition();
		if (!GClass1519.bool_2 && GClass1519.genum277_0 != (GEnum277)0 && (GClass1519.gclass1531_0 == null || position == GClass1519.gclass1531_0.double_0))
		{
			GClass1519.genum277_0 = (GEnum277)0;
		}
		double num = GClass1519.smethod_37() / 100.0 * (double)(GClass1519.float_1 / GClass1519.float_0);
		double num2 = (GClass1187.long_1 == GClass1519.long_0) ? 0.0 : (GClass1187.double_8 * num);
		GClass1519.long_0 = GClass1187.long_1;
		if (GClass1519.bool_2)
		{
			if (!GClass1519.bool_3)
			{
				GClass1519.double_0 = (double)GClass1614.smethod_17(GClass1519.int_4, -GClass1519.int_8, GClass1519.smethod_8() - GClass1519.int_8);
			}
			if (GClass1519.genum277_0 == (GEnum277)1 && num2 < 60.0)
			{
				GClass1519.double_2 += num2;
				GClass1519.double_0 += num2;
			}
		}
		else if (GClass1519.bool_9)
		{
			GClass1519.double_0 = (double)GClass1519.int_0;
			GClass1519.int_13 = GClass1187.int_2;
		}
		else if (GClass1519.gclass1531_0 != null)
		{
			double num3 = position;
			bool flag;
			if (!(flag = (GClass1519.genum277_0 != (GEnum277)1 || GClass1519.double_0 == 0.0 || num3 == 0.0 || GClass567.bool_0)))
			{
				double num4 = GClass1519.double_0 + num2;
				double num5 = num4 - num3;
				num4 -= num5 / 8.0;
				num5 = num4 - num3;
				double num6 = (double)((GClass1187.int_2 - GClass1519.int_13 < 1500 || GClass1519.smethod_37() < 100.0) ? 11 : 33);
				if (Math.Abs(num5) > num6 * 2.0)
				{
					flag = true;
					if (GClass1519.float_1 == GClass1519.float_0 && GClass1187.smethod_34())
					{
					}
				}
				else if (num5 < 0.0 - num6)
				{
					GClass1519.double_0 += num2 * 2.0;
					GClass1519.int_13 = GClass1187.int_2;
				}
				else if (num5 < num6)
				{
					GClass1519.double_0 = num4;
				}
				else
				{
					GClass1519.double_0 += num2 / 2.0;
					GClass1519.int_13 = GClass1187.int_2;
				}
			}
			if (flag)
			{
				GClass1519.double_0 = num3;
				GClass1519.int_13 = GClass1187.int_2;
			}
		}
		else
		{
			GClass1519.double_0 = 0.0;
		}
		GClass1519.int_7 = (int)Math.Round(GClass1519.double_0);
		double num7 = 0.0;
		double num8;
		if (GClass1507.smethod_4() != null && GClass1507.smethod_4().int_6 < 5)
		{
			if (GClass1187.genum113_1 != GEnum113.Edit)
			{
				num8 = (double)24;
				goto IL_34A;
			}
		}
		num8 = (double)0;
		IL_34A:
		double num9 = num8;
		if (GClass1519.bool_10)
		{
			num7 -= 15.0;
		}
		if (Class160.IsLowLatency)
		{
			num7 += 25.0;
		}
		double num10 = num9 + (double)((GClass1187.genum113_1 == GEnum113.Edit || GClass1507.smethod_4() == null) ? 0 : (GClass1507.smethod_4().int_14 + GClass1507.smethod_4().int_13));
		num7 -= (double)GClass1486.gclass1493_14.method_5();
		GClass1519.int_8 = (int)(num10 + num7 * (GClass1519.smethod_37() / 100.0));
		if (!GClass1519.bool_9 && (GClass1519.genum277_0 != (GEnum277)0 || GClass1519.int_4 != 0))
		{
			GClass1519.int_4 = GClass1519.int_7 - GClass1519.int_8;
		}
		else
		{
			GClass1519.int_4 = GClass1519.int_7;
		}
		GClass1519.int_5 = GClass1519.int_4;
	}

	// Token: 0x06005189 RID: 20873 RVA: 0x00208F4C File Offset: 0x0020714C
	internal static void smethod_3(int int_20, bool bool_13, bool bool_14)
	{
		if (GClass1519.int_7 == int_20 && GClass1519.int_4 == int_20 && !bool_14)
		{
			return;
		}
		if (GClass1187.genum113_1 == GEnum113.Edit)
		{
			GClass1519.smethod_109();
		}
		GClass1519.smethod_68();
		GClass635.bool_13 = true;
		if (int_20 < -GClass1519.int_8 && !bool_13 && !GClass1519.bool_2)
		{
			int_20 = -GClass1519.int_8;
		}
		else if (int_20 > GClass1519.smethod_8() - GClass1519.int_8 && !bool_13)
		{
			int_20 = GClass1519.smethod_8() - GClass1519.int_8;
		}
		if (GClass1519.bool_2)
		{
			if ((double)int_20 > GClass1519.double_0)
			{
				GClass1519.double_2 += (double)int_20 - GClass1519.double_0;
			}
			GClass1519.double_0 = (double)(int_20 + GClass1519.int_8);
			GClass1519.int_4 = (int)Math.Round(GClass1519.double_0) - GClass1519.int_8;
			GClass1519.smethod_2();
		}
		if (!GClass1519.bool_2 || bool_14)
		{
			if (GClass1519.genum277_0 != (GEnum277)0)
			{
				if (Math.Abs(int_20 - GClass1519.int_4) > 200 || bool_14)
				{
					GClass1519.gclass1531_0.Seek((double)(int_20 + GClass1519.int_8));
				}
				GClass1519.genum277_0 = (GEnum277)2;
				GClass1519.smethod_2();
				GClass1519.int_6 = GClass1519.int_4;
			}
			else
			{
				GClass1519.int_0 = int_20;
				GClass1519.bool_9 = true;
				GClass1519.smethod_2();
			}
		}
		GClass1519.smethod_69(false);
	}

	// Token: 0x0600518A RID: 20874 RVA: 0x00038614 File Offset: 0x00036814
	internal static void smethod_4()
	{
		GClass1519.int_4 = -GClass1519.int_8;
		GClass1519.int_5 = 0;
		GClass1519.int_0 = 0;
		GClass1519.bool_9 = true;
		GClass1531 gclass = GClass1519.gclass1531_0;
		if (gclass != null)
		{
			gclass.method_2();
		}
		GClass1519.genum277_0 = (GEnum277)0;
	}

	// Token: 0x0600518B RID: 20875 RVA: 0x00038649 File Offset: 0x00036849
	internal static void smethod_5()
	{
		GClass1519.smethod_6(GClass1519.int_7, false);
	}

	// Token: 0x0600518C RID: 20876 RVA: 0x00038656 File Offset: 0x00036856
	internal static void smethod_6(int int_20, bool bool_13)
	{
		GClass1519.bool_2 = true;
		GClass1519.int_4 = int_20;
		GClass1519.int_7 = int_20;
		GClass1519.int_5 = int_20;
		GClass1519.double_0 = (double)int_20;
		GClass1519.bool_9 = false;
		GClass1519.double_2 = (double)GClass1519.int_8;
		if (!bool_13)
		{
			GClass1519.genum277_0 = (GEnum277)1;
		}
	}

	// Token: 0x0600518D RID: 20877 RVA: 0x00038691 File Offset: 0x00036891
	internal static void smethod_7()
	{
		GClass1519.bool_2 = false;
	}

	// Token: 0x0600518E RID: 20878 RVA: 0x00038699 File Offset: 0x00036899
	internal static int smethod_8()
	{
		GClass1531 gclass = GClass1519.gclass1531_0;
		return (int)((gclass != null) ? gclass.double_0 : 0.0);
	}

	// Token: 0x0600518F RID: 20879 RVA: 0x000386B5 File Offset: 0x000368B5
	internal static bool smethod_9()
	{
		return GClass1519.genum277_0 == (GEnum277)0;
	}

	// Token: 0x06005190 RID: 20880 RVA: 0x000386BF File Offset: 0x000368BF
	internal static GClass1051 smethod_10()
	{
		GClass1531 gclass = GClass1519.gclass1531_0;
		if (gclass == null)
		{
			return null;
		}
		return gclass.gclass1051_0;
	}

	// Token: 0x06005191 RID: 20881 RVA: 0x000386D1 File Offset: 0x000368D1
	internal static void SetCurrentBeatmap(GClass1051 gclass1051_0)
	{
		GClass1519.gclass1531_0.gclass1051_0 = gclass1051_0;
	}

	// Token: 0x06005192 RID: 20882 RVA: 0x00209078 File Offset: 0x00207278
	internal static void smethod_11()
	{
		if (!GClass1519.bool_7)
		{
			GClass621 gclass623_ = GClass1187.gclass623_0;
			GDelegate130 gdelegate;
			if ((gdelegate = GClass1519.<>O.<0>__CheckDeviceChanges) == null)
			{
				gdelegate = (GClass1519.<>O.<0>__CheckDeviceChanges = new GDelegate130(GClass1519.smethod_16));
			}
			gclass623_.method_1(gdelegate, 1000, true);
			GDelegate130 gdelegate130_;
			if ((gdelegate130_ = GClass1519.<>O.<0>__CheckDeviceChanges) == null)
			{
				gdelegate130_ = (GClass1519.<>O.<0>__CheckDeviceChanges = new GDelegate130(GClass1519.smethod_16));
			}
			GClass1187.smethod_55(gdelegate130_);
			GClass1519.bool_7 = true;
		}
		GClass1519.gclass1493_3.ClearChangedHandlers();
		GClass1492 gclass = GClass1519.gclass1493_3;
		EventHandler eventHandler_;
		if ((eventHandler_ = GClass1519.<>O.<1>__OnVolumeChanged) == null)
		{
			eventHandler_ = (GClass1519.<>O.<1>__OnVolumeChanged = new EventHandler(GClass1519.smethod_36));
		}
		gclass.SubscribeChanged(eventHandler_);
		GClass1492 gclass2 = GClass1519.gclass1493_3;
		EventHandler eventHandler_2;
		if ((eventHandler_2 = GClass1519.<>O.<2>__OnMusicVolumeChanged) == null)
		{
			eventHandler_2 = (GClass1519.<>O.<2>__OnMusicVolumeChanged = new EventHandler(GClass1519.smethod_35));
		}
		gclass2.SubscribeChanged(eventHandler_2);
		GClass1519.gclass1493_0.ClearChangedHandlers();
		GClass1492 gclass3 = GClass1519.gclass1493_0;
		EventHandler eventHandler_3;
		if ((eventHandler_3 = GClass1519.<>O.<1>__OnVolumeChanged) == null)
		{
			eventHandler_3 = (GClass1519.<>O.<1>__OnVolumeChanged = new EventHandler(GClass1519.smethod_36));
		}
		gclass3.SubscribeChanged(eventHandler_3);
		GClass1519.gclass1493_1.ClearChangedHandlers();
		GClass1492 gclass4 = GClass1519.gclass1493_1;
		EventHandler eventHandler_4;
		if ((eventHandler_4 = GClass1519.<>O.<1>__OnVolumeChanged) == null)
		{
			eventHandler_4 = (GClass1519.<>O.<1>__OnVolumeChanged = new EventHandler(GClass1519.smethod_36));
		}
		gclass4.SubscribeChanged(eventHandler_4);
		GClass1519.gclass1493_2.ClearChangedHandlers();
		GClass1492 gclass5 = GClass1519.gclass1493_2;
		EventHandler eventHandler_5;
		if ((eventHandler_5 = GClass1519.<>O.<2>__OnMusicVolumeChanged) == null)
		{
			eventHandler_5 = (GClass1519.<>O.<2>__OnMusicVolumeChanged = new EventHandler(GClass1519.smethod_35));
		}
		gclass5.SubscribeChanged(eventHandler_5);
		GClass1519.smethod_53();
		if (GClass1519.gclass364_0 == null)
		{
			GClass1519.gclass364_0 = new GClass364(60000, 1, 1);
		}
	}

	// Token: 0x06005193 RID: 20883 RVA: 0x002091DC File Offset: 0x002073DC
	internal static void smethod_12()
	{
		if (GClass1187.bool_4 && (GClass1187.genum102_0 == (GEnum102)1 || GClass1187.genum102_0 == (GEnum102)2) && GClass1519.int_14 < 100 && (GClass1187.genum113_1 != GEnum113.Rank || GClass1519.int_14 < 50))
		{
			GClass1519.smethod_45(GClass1519.int_14 + 2, false);
		}
		GClass1519.int_6 = GClass1519.int_4;
		GClass1519.smethod_2();
		if (GClass1187.genum113_1 == GEnum113.Play && GClass1519.gclass1531_0 != null)
		{
			Class160.smethod_25(GClass1519.gclass1531_0.GetPosition(), GClass1519.smethod_37() / 100.0, GClass1519.genum277_0 == (GEnum277)1 && !GClass1519.bool_2);
		}
		if (GClass1519.genum277_0 == (GEnum277)2)
		{
			GClass1519.smethod_69(false);
			GClass1519.genum277_0 = (GEnum277)1;
		}
		GClass1519.smethod_21();
		if (GClass1187.genum113_1 != GEnum113.BeatmapImport && (GClass1187.genum113_1 != GEnum113.Play || GClass567.bool_36))
		{
			GClass1519.float_2 = (float)((double)GClass1519.float_2 * 0.9 + (double)(GClass1519.int_4 - GClass1519.int_6) * 0.1);
			GClass1519.smethod_64();
			if (GClass1519.gclass1531_0 == null || (!GClass1519.gclass1531_0.IsPlaying() && !GClass1519.bool_2))
			{
				GClass1519.genum277_0 = (GEnum277)0;
			}
			GClass1519.smethod_103();
			GClass1519.double_1 = (double)(GClass1519.int_4 - GClass1519.int_6);
			GClass1519.smethod_67();
			GClass590 gclass = GClass1519.gclass590_0;
			if (gclass == null)
			{
				return;
			}
			gclass.Update();
		}
	}

	// Token: 0x06005194 RID: 20884 RVA: 0x000386DE File Offset: 0x000368DE
	internal static bool smethod_13()
	{
		if (GClass1519.bool_11)
		{
			return true;
		}
		GClass1233.smethod_4("No compatible audio device detected. You must plug in a valid audio device in order to play osu!", GStruct88.Red, 4000, null);
		return false;
	}

	// Token: 0x06005195 RID: 20885 RVA: 0x00209328 File Offset: 0x00207528
	internal static void smethod_14(GDelegate130 gdelegate130_3)
	{
		GDelegate130 gdelegate = GClass1519.gdelegate130_1;
		GDelegate130 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate130 value = (GDelegate130)Delegate.Combine(gdelegate2, gdelegate130_3);
			gdelegate = Interlocked.CompareExchange<GDelegate130>(ref GClass1519.gdelegate130_1, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06005196 RID: 20886 RVA: 0x0020935C File Offset: 0x0020755C
	internal static bool smethod_15(string string_3, bool bool_13)
	{
		GClass1519.GClass1521 deviceMatcher = new GClass1519.GClass1521();
		GClass1519.list_2 = new List<GClass1622>(GClass1627.smethod_12());
		GDelegate130 gdelegate = GClass1519.gdelegate130_1;
		if (gdelegate != null)
		{
			gdelegate();
		}
		deviceMatcher.string_0 = string_3;
		int num = -1;
		if (!string.IsNullOrEmpty(deviceMatcher.string_0))
		{
			num = GClass1519.list_2.FindIndex((GClass1622 gclass1622_0) => gclass1622_0.string_1 == deviceMatcher.string_0);
		}
		GClass1622 gclass = GClass1627.smethod_10(GClass1627.BASS_GetDevice());
		bool flag = gclass != null && gclass.method_1() && gclass.method_2();
		if (num == GClass1519.int_15 && !bool_13 && flag)
		{
			return true;
		}
		if (flag && num > -1)
		{
			GClass1622 gclass2 = GClass1627.smethod_10(num);
			if (gclass2 == null || !gclass2.method_1())
			{
				return true;
			}
		}
		GClass1532 gclass3 = GClass1519.gclass1531_0 as GClass1532;
		bool flag2 = gclass3 != null && gclass3.genum277_0 > (GEnum277)0;
		if (GClass1519.bool_11)
		{
			if (gclass3 != null)
			{
				gclass3.Dispose();
			}
			GClass1519.smethod_54();
			Class160.smethod_22();
			GClass1627.BASS_Free();
		}
		GClass1479.smethod_4("Setting bass variables...", GEnum206.Runtime, (GEnum245)1);
		GClass1627.BASS_SetConfig((GEnum281)0, 100);
		GClass1627.BASS_SetConfig((GEnum281)1, 5);
		GClass1627.BASS_SetConfig((GEnum281)27, 10);
		GClass1627.BASS_SetConfig((GEnum281)30, 0);
		GClass1627.BASS_SetConfig((GEnum281)68, 1);
		GClass1627.BASS_SetConfig((GEnum281)40, 1);
		GClass1627.BASS_SetConfig((GEnum281)48, 0);
		Class160.smethod_17();
		GClass1479.smethod_4(string.Format("Attempting to initialise bass ({0})...", num), GEnum206.Runtime, (GEnum245)1);
		GClass1519.bool_11 = GClass1627.BASS_Init(num, 44100, GClass1486.gclass1491_133 ? ((GEnum289)262144) : ((GEnum289)4096), GClass1187.gclass1187_0.method_3().GetWindowHandle(), null);
		if (GClass1519.bool_11)
		{
			GClass1622 gclass4 = GClass1627.smethod_10(GClass1627.BASS_GetDevice());
			GClass1519.string_2 = (deviceMatcher.string_0 = ((gclass4 != null) ? gclass4.string_1 : null));
			GClass1519.int_15 = num;
			try
			{
				GClass1626 gclass5 = GClass1627.smethod_13();
				GClass1519.bool_10 = ((gclass5.genum289_0 & (GEnum289)262144) == (GEnum289)0);
				GClass1479.smethod_4(string.Format("BASS Initialised (wasapi: {0} latency: {1} minbuff: {2})", GClass1519.bool_10, gclass5.int_8, gclass5.int_6), GEnum206.Runtime, (GEnum245)1);
			}
			catch
			{
				GClass1519.bool_10 = false;
			}
			Class160.Start((gclass4 != null) ? gclass4.string_0 : null, num < 0);
			if (Class160.StartError != null)
			{
				GClass1233.smethod_4("Low latency audio could not start: " + Class160.StartError, GStruct88.Orange, 5000, null);
			}
			if (GClass1519.bool_7)
			{
				GClass1519.smethod_11();
				GClass1519.smethod_52();
				if (gclass3 != null && gclass3.gclass1051_0 != null)
				{
					GClass1519.gclass1531_0 = GClass1531.Create(gclass3.gclass1051_0, gclass3.IsDirectStream(), gclass3.bool_3, gclass3);
					GClass1519.gclass1531_0.SetVolume(gclass3.GetVolume());
					GClass1519.gclass1531_0.SetPlaybackRate(gclass3.GetPlaybackRate());
					GClass1519.gclass1531_0.Seek((double)GClass1519.int_7);
					if (flag2)
					{
						GClass1519.gclass1531_0.Play(false);
					}
				}
			}
			return true;
		}
		GClass1479.smethod_4(string.Format("BASS Initialisation failed: {0}", GClass1627.BASS_ErrorGetCode()), GEnum206.Runtime, (GEnum245)1);
		if (string_3 != null)
		{
			return GClass1519.smethod_15(null, false);
		}
		if (!GClass1486.gclass1491_133)
		{
			GClass1486.gclass1491_133 = true;
			return GClass1519.smethod_15(null, false);
		}
		GClass1519.string_2 = null;
		GClass1519.int_15 = -1;
		return false;
	}

	// Token: 0x06005197 RID: 20887 RVA: 0x002096BC File Offset: 0x002078BC
	private static void smethod_16()
	{
		if (GClass1187.genum113_1 == GEnum113.Play && !GClass567.bool_6)
		{
			return;
		}
		bool flag;
		if (flag = string.IsNullOrEmpty(GClass1486.gclass1494_17.GetValue()))
		{
			GClass1622 gclass = GClass1627.smethod_10(GClass1627.BASS_GetDevice());
			if (gclass != null && gclass.method_0() && gclass.method_1())
			{
				return;
			}
		}
		int num = 0;
		foreach (GClass1622 gclass2 in GClass1627.smethod_12())
		{
			if (gclass2 != null && gclass2.string_0 != null)
			{
				bool flag2 = gclass2.string_1 == GClass1519.string_2;
				if (gclass2.method_1())
				{
					if (flag2 && !gclass2.method_0() && flag)
					{
						GClass1187.gclass621_0.Schedule(new GDelegate130(GClass1519.GClass1520.Instance.method_10), false);
					}
					num++;
				}
				else if (flag2)
				{
					GClass1187.gclass621_0.Schedule(new GDelegate130(GClass1519.GClass1520.Instance.method_11), false);
				}
			}
		}
		if (GClass1519.int_16 != num && GClass1519.int_16 > 0)
		{
			GClass1187.gclass621_0.Schedule(delegate()
			{
				GClass1519.smethod_15(GClass1486.gclass1494_17, false);
			}, false);
			if (num > GClass1519.int_16)
			{
				GClass1233.smethod_4(GClass1311.smethod_0(GEnum116.AudioEngine_NewDeviceDetected), GStruct88.YellowGreen, 5000, null);
			}
		}
		GClass1519.int_16 = num;
	}

	// Token: 0x06005198 RID: 20888 RVA: 0x000386FF File Offset: 0x000368FF
	private static void smethod_17(Action action_0)
	{
		GClass1519.gclass364_0.Method36622(action_0, (GEnum59)2);
	}

	// Token: 0x06005199 RID: 20889 RVA: 0x0003870E File Offset: 0x0003690E
	internal static bool smethod_18()
	{
		return 1 == Class160.smethod_6(GClass1519.int_2) || 1 == Class160.smethod_6(GClass1519.int_1);
	}

	// Token: 0x0600519A RID: 20890 RVA: 0x00209814 File Offset: 0x00207A14
	internal static void smethod_19(int? nullable_0, string string_3, float float_4, bool bool_13)
	{
		if (GClass1187.gclass1187_0.method_1())
		{
			if (nullable_0 == null)
			{
				nullable_0 = new int?(100);
			}
			if (GClass1187.int_2 - GClass1519.int_12 > 50 || bool_13)
			{
				GClass1519.int_12 = GClass1187.int_2;
				GClass1519.smethod_27(string_3, float_4, (GEnum199)3);
			}
		}
	}

	// Token: 0x0600519B RID: 20891 RVA: 0x00209868 File Offset: 0x00207A68
	internal static void smethod_20(GEnum225 genum225_4, GEnum225 genum225_5, bool bool_13)
	{
		if (genum225_4 == GEnum225.None)
		{
			genum225_4 = GClass1519.genum225_0;
		}
		if (genum225_5 == GEnum225.None)
		{
			genum225_5 = genum225_4;
		}
		bool flag = GClass1519.genum224_0 != GClass1519.genum224_1 || genum225_4 != GClass1519.genum225_1;
		bool flag2 = GClass1519.genum224_0 != GClass1519.genum224_1 || genum225_5 != GClass1519.genum225_2;
		if (!bool_13 && ((!flag && !flag2) || (GClass1187.genum113_1 != GEnum113.Play && GClass1187.genum113_1 != GEnum113.Edit)))
		{
			return;
		}
		GClass1519.genum224_1 = GClass1519.genum224_0;
		if (flag)
		{
			if (GClass1519.int_1 != 0 && 1 == Class160.smethod_6(GClass1519.int_1))
			{
				Class160.smethod_5(GClass1519.int_1);
			}
			GClass1519.genum225_1 = genum225_4;
			GClass1519.int_1 = Class160.smethod_3(GClass1519.smethod_59(GEnum223.Normal, GClass1519.genum225_1, GClass1519.genum224_0, (GEnum222)2), false);
		}
		if (flag2)
		{
			if (GClass1519.int_2 != 0 && 1 == Class160.smethod_6(GClass1519.int_2))
			{
				Class160.smethod_5(GClass1519.int_2);
			}
			GClass1519.genum225_2 = genum225_5;
			GClass1519.int_2 = Class160.smethod_3(GClass1519.smethod_59(GEnum223.Whistle, GClass1519.genum225_2, GClass1519.genum224_0, (GEnum222)2), false);
		}
		float num = GClass1519.smethod_42() / 100f;
		GClass1627.BASS_ChannelSetAttribute(GClass1519.int_1, (GEnum280)11, 1f);
		GClass1627.BASS_ChannelSetAttribute(GClass1519.int_1, (GEnum280)2, num);
		GClass1627.BASS_ChannelSetAttribute(GClass1519.int_2, (GEnum280)2, num);
		GClass1627.BASS_ChannelSetAttribute(GClass1519.int_2, (GEnum280)11, 1f);
	}

	// Token: 0x0600519C RID: 20892 RVA: 0x002099B4 File Offset: 0x00207BB4
	private static void smethod_21()
	{
		List<GClass1538> obj = GClass1519.list_0;
		lock (obj)
		{
			foreach (GClass1538 gclass in GClass1519.list_0)
			{
				if (gclass.method_14())
				{
					gclass.Dispose();
				}
			}
			GClass1519.list_0.RemoveAll(new Predicate<GClass1538>(GClass1519.GClass1520.Instance.method_1));
		}
	}

	// Token: 0x0600519D RID: 20893 RVA: 0x0003872C File Offset: 0x0003692C
	internal static void smethod_22(float float_4)
	{
		if (GClass1627.smethod_2(GClass1519.int_3) > 8192L)
		{
			GClass1627.BASS_ChannelSetAttribute(GClass1519.int_3, (GEnum280)1, (float)Math.Min(100000, 20000 + (int)(40000f * float_4)));
		}
	}

	// Token: 0x0600519E RID: 20894 RVA: 0x00209A54 File Offset: 0x00207C54
	internal static GClass1538 smethod_23(string string_3, int int_20, GEnum199 genum199_0, bool bool_13 = false)
	{
		GClass1519.GClass1527 gclass = new GClass1519.GClass1527();
		GClass1538 gclass2 = new GClass1538(GClass1519.smethod_47(string_3, false, true, genum199_0));
		gclass2.bool_2 = bool_13;
		gclass2.method_1((float)int_20 / 100f);
		gclass.gclass1538_0 = gclass2;
		List<GClass1538> obj = GClass1519.list_0;
		lock (obj)
		{
			GClass1519.list_0.Add(gclass.gclass1538_0);
		}
		GClass1519.smethod_17(new Action(gclass.Play));
		return gclass.gclass1538_0;
	}

	// Token: 0x0600519F RID: 20895 RVA: 0x00038768 File Offset: 0x00036968
	internal static void smethod_24(GClass1538 gclass1538_0)
	{
		GClass1519.smethod_17(new Action(new GClass1519.GClass1525
		{
			gclass1538_0 = gclass1538_0
		}.method_0));
	}

	// Token: 0x060051A0 RID: 20896 RVA: 0x00209AE8 File Offset: 0x00207CE8
	internal static GClass1538 smethod_25(string[] string_3)
	{
		GClass1519.GClass1524 gclass = new GClass1519.GClass1524();
		int num = GClass1519.smethod_46(string_3, false, true, (GEnum199)2);
		if (num == -1)
		{
			num = GClass1519.smethod_46(string_3, false, true, (GEnum199)3);
		}
		gclass.gclass1538_0 = new GClass1538(num);
		List<GClass1538> obj = GClass1519.list_0;
		lock (obj)
		{
			GClass1519.list_0.Add(gclass.gclass1538_0);
		}
		GClass1519.smethod_17(new Action(gclass.Play));
		return gclass.gclass1538_0;
	}

	// Token: 0x060051A1 RID: 20897 RVA: 0x00209B74 File Offset: 0x00207D74
	internal static GClass1538 smethod_26(string[] string_3)
	{
		GClass1519.GClass1528 gclass = new GClass1519.GClass1528();
		int num = GClass1519.smethod_46(string_3, false, true, (GEnum199)2);
		if (num == -1)
		{
			num = GClass1519.smethod_46(string_3, false, true, (GEnum199)3);
		}
		GClass1538 gclass2 = new GClass1538(num);
		gclass2.method_3(0.4f);
		gclass.gclass1538_0 = gclass2;
		List<GClass1538> obj = GClass1519.list_0;
		lock (obj)
		{
			GClass1519.list_0.Add(gclass.gclass1538_0);
		}
		GClass1519.smethod_17(new Action(gclass.Play));
		return gclass.gclass1538_0;
	}

	// Token: 0x060051A2 RID: 20898 RVA: 0x00209C10 File Offset: 0x00207E10
	internal static GClass1538 smethod_27(string string_3, float float_4, GEnum199 genum199_0)
	{
		GClass1519.GClass1523 gclass = new GClass1519.GClass1523();
		GClass1538 gclass2 = new GClass1538(GClass1519.smethod_47(string_3, false, true, genum199_0));
		gclass2.method_3(0.4f);
		gclass2.method_4(float_4);
		gclass.gclass1538_0 = gclass2;
		List<GClass1538> obj = GClass1519.list_0;
		lock (obj)
		{
			GClass1519.list_0.Add(gclass.gclass1538_0);
		}
		GClass1519.smethod_17(new Action(gclass.Play));
		return gclass.gclass1538_0;
	}

	// Token: 0x060051A3 RID: 20899 RVA: 0x00209CA0 File Offset: 0x00207EA0
	internal static GClass1538 smethod_28(int int_20, int int_21, float float_4, bool bool_13, float float_5, bool bool_14 = false)
	{
		GClass1519.GClass1522 gclass = new GClass1519.GClass1522();
		if (int_20 == -1)
		{
			return null;
		}
		if (bool_13 && GClass1519.gclass1531_0.GetPlaybackRate() != 100.0 && GClass1519.gclass1531_0.ShouldScaleEffectsWithRate())
		{
			float_5 = 1f + ((float)GClass1519.gclass1531_0.GetPlaybackRate() - 100f) / 100f;
		}
		GClass1538 gclass2 = new GClass1538(int_20);
		gclass2.bool_2 = bool_14;
		gclass2.method_9(int_20);
		gclass2.method_1((float)int_21 / 100f);
		gclass2.method_2(float_4);
		gclass2.method_4(float_5);
		gclass.gclass1538_0 = gclass2;
		List<GClass1538> obj = GClass1519.list_0;
		lock (obj)
		{
			GClass1519.list_0.Add(gclass.gclass1538_0);
		}
		GClass1519.smethod_17(new Action(gclass.Play));
		return gclass.gclass1538_0;
	}

	// Token: 0x060051A4 RID: 20900 RVA: 0x00209D8C File Offset: 0x00207F8C
	internal static void smethod_29(GStruct146 gstruct146_0, float float_4, bool bool_13)
	{
		if (GClass567.bool_66)
		{
			return;
		}
		int num = GClass1519.smethod_43(bool_13 ? Math.Max(8, gstruct146_0.int_0) : gstruct146_0.int_0);
		GEnum225 genum225_ = (gstruct146_0.genum225_1 == GEnum225.None) ? gstruct146_0.genum225_0 : gstruct146_0.genum225_1;
		if (gstruct146_0.genum223_0.smethod_1(GEnum223.Normal))
		{
			GClass1519.smethod_28(GClass1519.smethod_59(GEnum223.Normal, gstruct146_0.genum225_0, gstruct146_0.genum224_0, (GEnum222)0), (int)((double)num * 0.8), float_4, true, 1f, true);
		}
		if (gstruct146_0.genum223_0.smethod_1(GEnum223.Finish))
		{
			GClass1519.smethod_28(GClass1519.smethod_59(GEnum223.Finish, genum225_, gstruct146_0.genum224_0, (GEnum222)0), num, float_4, true, 1f, true);
		}
		if (gstruct146_0.genum223_0.smethod_1(GEnum223.Whistle))
		{
			GClass1519.smethod_28(GClass1519.smethod_59(GEnum223.Whistle, genum225_, gstruct146_0.genum224_0, (GEnum222)0), (int)((double)num * 0.85), float_4, true, 1f, true);
		}
		if (gstruct146_0.genum223_0.smethod_1(GEnum223.Clap))
		{
			GClass1519.smethod_28(GClass1519.smethod_59(GEnum223.Clap, genum225_, gstruct146_0.genum224_0, (GEnum222)0), (int)((double)num * 0.85), float_4, true, 1f, true);
		}
	}

	// Token: 0x060051A5 RID: 20901 RVA: 0x00209EAC File Offset: 0x002080AC
	internal static void smethod_30(GEnum223 genum223_0, GEnum225 genum225_4, GEnum225 genum225_5, bool bool_13, float? nullable_0)
	{
		GClass1519.GClass1526 gclass = new GClass1519.GClass1526();
		gclass.nullable_0 = nullable_0;
		GClass1519.smethod_20(genum225_4, genum225_5, false);
		if ((bool_13 || !genum223_0.smethod_1(GEnum223.Whistle)) && 1 != Class160.smethod_6(GClass1519.int_1))
		{
			GClass1519.smethod_17(delegate
			{
				GClass1627.BASS_ChannelSetAttribute(GClass1519.int_1, (GEnum280)2, GClass1519.smethod_42() / 100f);
				Class160.Play(GClass1519.int_1, true);
			});
		}
		if (genum223_0.smethod_1(GEnum223.Whistle) && 1 != Class160.smethod_6(GClass1519.int_2))
		{
			GClass1519.smethod_17(delegate
			{
				GClass1627.BASS_ChannelSetAttribute(GClass1519.int_2, (GEnum280)2, GClass1519.smethod_42() / 100f);
				Class160.Play(GClass1519.int_2, true);
			});
		}
		if (gclass.nullable_0 != null)
		{
			GClass1519.smethod_17(new Action(gclass.Apply));
		}
	}

	// Token: 0x060051A6 RID: 20902 RVA: 0x00038786 File Offset: 0x00036986
	internal static void smethod_31(float? nullable_0)
	{
		if (nullable_0 != null)
		{
			GClass1519.smethod_22(nullable_0.Value);
		}
		GClass1519.smethod_17(delegate
		{
			GClass1627.BASS_ChannelSetAttribute(GClass1519.int_3, (GEnum280)2, GClass1519.smethod_42() / 100f);
			Class160.Play(GClass1519.int_3, false);
		});
	}

	// Token: 0x060051A7 RID: 20903 RVA: 0x000387C1 File Offset: 0x000369C1
	internal static void smethod_32(GStruct146 gstruct146_0, float float_4)
	{
		if (GClass567.bool_66)
		{
			return;
		}
		GClass1519.smethod_28(GClass1519.smethod_59(gstruct146_0.genum223_0, gstruct146_0.genum225_0, gstruct146_0.genum224_0, (GEnum222)1), GClass1519.smethod_43(gstruct146_0.int_0), float_4, true, 1f, true);
	}

	// Token: 0x060051A8 RID: 20904 RVA: 0x000387FC File Offset: 0x000369FC
	internal static void smethod_33()
	{
		GClass1519.smethod_17(new Action(GClass1519.GClass1520.Instance.method_4));
	}

	// Token: 0x060051A9 RID: 20905 RVA: 0x00038813 File Offset: 0x00036A13
	internal static void smethod_34()
	{
		GClass1519.smethod_17(new Action(GClass1519.GClass1520.Instance.method_5));
	}

	// Token: 0x060051AA RID: 20906 RVA: 0x0003882A File Offset: 0x00036A2A
	private static void smethod_35(object sender, EventArgs e)
	{
		GClass1519.smethod_45(GClass1519.int_14, false);
	}

	// Token: 0x060051AB RID: 20907 RVA: 0x00209F64 File Offset: 0x00208164
	private static void smethod_36(object sender, EventArgs e)
	{
		float num = GClass1519.smethod_42() / 100f;
		GClass1627.BASS_ChannelSetAttribute(GClass1519.int_1, (GEnum280)2, num);
		GClass1627.BASS_ChannelSetAttribute(GClass1519.int_2, (GEnum280)2, num);
		GClass1627.BASS_ChannelSetAttribute(GClass1519.int_3, (GEnum280)2, num);
		List<GClass1538> obj = GClass1519.list_0;
		lock (obj)
		{
			GClass1519.list_0.ForEach(new Action<GClass1538>(GClass1519.GClass1520.Instance.method_0));
		}
	}

	// Token: 0x060051AC RID: 20908 RVA: 0x00038837 File Offset: 0x00036A37
	internal static double smethod_37()
	{
		GClass1531 gclass = GClass1519.gclass1531_0;
		if (gclass == null)
		{
			return 100.0;
		}
		return gclass.GetPlaybackRate();
	}

	// Token: 0x060051AD RID: 20909 RVA: 0x00209FEC File Offset: 0x002081EC
	internal static void smethod_38(double double_4)
	{
		GClass1531 gclass = GClass1519.gclass1531_0;
		if (gclass != null)
		{
			GClass1519.int_13 = 0;
			gclass.SetPreservePitch(!GClass1519.bool_4 && !GClass1519.bool_5);
			gclass.SetPlaybackRate(double_4);
		}
	}

	// Token: 0x060051AE RID: 20910 RVA: 0x00038851 File Offset: 0x00036A51
	internal static float smethod_39()
	{
		return (float)(GClass1519.gclass1493_2.method_5() * GClass1519.gclass1493_3.method_5()) / 100f;
	}

	// Token: 0x060051AF RID: 20911 RVA: 0x0003886F File Offset: 0x00036A6F
	internal static float smethod_40()
	{
		return (float)(GClass1519.gclass1493_0.method_5() * GClass1519.gclass1493_3.method_5()) / 100f;
	}

	// Token: 0x060051B0 RID: 20912 RVA: 0x0003888D File Offset: 0x00036A8D
	internal static float smethod_41()
	{
		return (float)(GClass1519.gclass1493_1.method_5() * GClass1519.gclass1493_3.method_5()) / 100f;
	}

	// Token: 0x060051B1 RID: 20913 RVA: 0x000388AB File Offset: 0x00036AAB
	internal static float smethod_42()
	{
		return Math.Min(100f, (float)GClass1519.smethod_43(GClass1519.smethod_44()) * GClass1519.smethod_41() / 100f);
	}

	// Token: 0x060051B2 RID: 20914 RVA: 0x000388CE File Offset: 0x00036ACE
	internal static int smethod_43(int int_20)
	{
		if (GClass1187.genum113_1 != GEnum113.Edit)
		{
			return int_20 * Class164.Current / 100;
		}
		return int_20;
	}

	// Token: 0x060051B3 RID: 20915 RVA: 0x0020A028 File Offset: 0x00208228
	internal static int smethod_44()
	{
		if (GClass1519.smethod_10() == null)
		{
			return 100;
		}
		GClass1539 gclass = GClass1519.smethod_71();
		if (gclass != null)
		{
			return Math.Max(8, gclass.int_0);
		}
		return GClass1519.smethod_10().int_16;
	}

	// Token: 0x060051B4 RID: 20916 RVA: 0x0020A060 File Offset: 0x00208260
	internal static void smethod_45(int int_20, bool bool_13)
	{
		GClass1519.int_14 = Math.Max(Math.Min(100, int_20), (!bool_13) ? 10 : 0);
		GClass1519.float_3 = GClass1519.smethod_39() / 100f * (float)GClass1519.int_14 / 100f;
		GClass1519.list_1.ForEach(new Action<GClass1531>(GClass1519.GClass1520.Instance.method_2));
	}

	// Token: 0x060051B5 RID: 20917 RVA: 0x0020A0C0 File Offset: 0x002082C0
	internal static int smethod_46(string[] string_3, bool bool_13, bool bool_14, GEnum199 genum199_0)
	{
		int result = -1;
		int num = 0;
		while (num < string_3.Length && (result = GClass1519.smethod_47(string_3[num], bool_13, bool_14, genum199_0)) == -1)
		{
			num++;
		}
		return result;
	}

	// Token: 0x060051B6 RID: 20918 RVA: 0x0020A0F0 File Offset: 0x002082F0
	internal static int smethod_47(string string_3, bool bool_13, bool bool_14, GEnum199 genum199_0)
	{
		if (GClass1187.bool_6 && !GClass1187.bool_7 && GClass1187.short_0 != 0)
		{
			return -1;
		}
		if (string_3.ToLower().Contains("notify1") && GClass1187.genum113_1 != GEnum113.Edit && GClass1187.genum113_1 != GEnum113.Unknown && GClass1187.genum113_1 != GEnum113.PackageUpdater)
		{
			GClass1519.bool_6 = true;
		}
		GEnum286 genum = (GEnum286)131072;
		if (bool_13)
		{
			genum |= (GEnum286)4;
		}
		string text = string_3;
		if (!bool_14)
		{
			string text2 = GClass1519.genum225_0.ToString().ToLower() + "-";
			if (GClass1187.genum113_1 == GEnum113.Play && GClass567.smethod_0() == GEnum149.Taiko)
			{
				text2 = "taiko-" + text2;
				if (GClass1507.smethod_4() != null && GClass1507.smethod_4().method_2() != GEnum149.Taiko)
				{
					genum199_0 &= (GEnum199)(-5);
				}
			}
			text = text2 + text;
		}
		int num = -1;
		if ((genum199_0 & (GEnum199)4) > (GEnum199)0 && !GClass1519.bool_1 && (bool_14 || (!bool_14 && GClass1519.genum224_0 != GEnum224.Default)) && GClass1507.smethod_4() != null)
		{
			int num2 = (int)GClass1519.genum224_0;
			string text3 = text + ((bool_14 || num2 <= 1) ? string.Empty : num2.ToString());
			if (!GClass1519.dictionary_0.TryGetValue(text3, out num))
			{
				num = -1;
				for (int i = 0; i < 3; i++)
				{
					string text4;
					if (i != 0)
					{
						if (i != 1)
						{
							text4 = ".ogg";
						}
						else
						{
							text4 = ".mp3";
						}
					}
					else
					{
						text4 = ".wav";
					}
					string str = text4;
					byte[] array = GClass1507.smethod_4().method_47(text3 + str) ?? ((GClass1507.smethod_4().int_6 < 5) ? GClass1507.smethod_4().method_47(string_3 + str) : null);
					if (array != null)
					{
						num = ((array.Length >= 1024) ? GClass1627.smethod_26(array, 0L, array.Length, 8, genum) : GClass1627.BASS_SampleCreate(0, 44100, 2, 8, genum));
						IL_1D2:
						GClass1519.dictionary_0[text3] = num;
						goto IL_1DF;
					}
				}
				goto IL_1D2;
			}
		}
		IL_1DF:
		if (num != -1)
		{
			return num;
		}
		if ((genum199_0 & (GEnum199)2) > (GEnum199)0 && !GClass651.smethod_19() && GClass1486.gclass1491_104 && !GClass1519.dictionary_2.TryGetValue(text, out num))
		{
			num = -1;
			for (int j = 0; j < 3; j++)
			{
				string text4;
				if (j != 0)
				{
					if (j != 1)
					{
						text4 = "ogg";
					}
					else
					{
						text4 = "mp3";
					}
				}
				else
				{
					text4 = "wav";
				}
				string str2 = text4;
				string text5 = Path.Combine(GClass651.gclass646_0.method_13(), text + "." + str2);
				if (File.Exists(text5))
				{
					num = GClass1627.smethod_28(text5, 0L, 0, 8, genum);
					IL_28E:
					GClass1519.dictionary_2[text] = num;
					goto IL_29A;
				}
			}
			goto IL_28E;
		}
		IL_29A:
		if (num != -1)
		{
			return num;
		}
		if ((genum199_0 & (GEnum199)1) == (GEnum199)0)
		{
			return -1;
		}
		if (text.StartsWith("taiko-drum"))
		{
			if (!(text == "taiko-drum-hitnormal"))
			{
				if (!(text == "taiko-drum-hitclap"))
				{
					if (!(text == "taiko-drum-hitfinish"))
					{
						if (text == "taiko-drum-hitwhistle")
						{
							text = "drum-hitwhistle";
						}
					}
					else
					{
						text = "drum-hitnormal";
					}
				}
				else
				{
					text = "drum-hitclap";
				}
			}
			else
			{
				text = "drum-hitfinish";
			}
		}
		if (GClass1519.dictionary_1.TryGetValue(text, out num))
		{
			return num;
		}
		byte[] array2 = osu_ui.ResourcesStore.ResourceManager.GetObject(text) as byte[];
		if (array2 == null)
		{
			array2 = (osu_gameplay.ResourcesStore.ResourceManager.GetObject(text) as byte[]);
		}
		if (array2 == null)
		{
			GClass1519.dictionary_1[text] = -1;
			return -1;
		}
		int num3 = GClass1627.smethod_26(array2, 0L, array2.Length, 5, genum);
		return GClass1519.dictionary_1[text] = ((num3 != 0) ? num3 : -1);
	}

	// Token: 0x060051B7 RID: 20919 RVA: 0x0020A480 File Offset: 0x00208680
	internal static int smethod_48(string string_3, bool bool_13, bool bool_14, bool bool_15)
	{
		GEnum286 genum = (GEnum286)131072;
		if (bool_13)
		{
			genum |= (GEnum286)4;
		}
		int num = -1;
		string text = string_3;
		string str = string.Empty;
		bool flag = false;
		if (string_3.IndexOf('.') > 0)
		{
			text = string_3.Substring(0, string_3.LastIndexOf('.'));
		}
		else
		{
			flag = true;
		}
		if (bool_14 && text.Contains("slider"))
		{
			genum &= (GEnum286)(-5);
			str = "$slider$";
		}
		if (GClass1519.dictionary_0.TryGetValue(str + text, out num) && !bool_15)
		{
			return num;
		}
		byte[] array = null;
		if (!flag && GClass1507.smethod_4().method_50(string_3))
		{
			array = (GClass1507.smethod_4().method_47(string_3) ?? ((GClass1507.smethod_4().int_6 < 5) ? GClass1507.smethod_4().method_47(string_3) : null));
		}
		else
		{
			string str2 = ".wav";
			for (int i = 0; i < 3; i++)
			{
				if (i != 1)
				{
					if (i == 2)
					{
						str2 = ".mp3";
					}
				}
				else
				{
					str2 = ".ogg";
				}
				array = (GClass1507.smethod_4().method_47(text + str2) ?? ((GClass1507.smethod_4().int_6 < 5) ? GClass1507.smethod_4().method_47(string_3 + str2) : null));
				if (array != null)
				{
					break;
				}
			}
		}
		if (array != null)
		{
			num = ((array.Length >= 1024) ? GClass1627.smethod_26(array, 0L, array.Length, 8, genum) : GClass1627.BASS_SampleCreate(0, 44100, 2, 8, genum));
		}
		string key = str + text;
		int num2 = -1;
		if (GClass1519.dictionary_0.TryGetValue(key, out num2) && num2 != -1)
		{
			Class160.smethod_4(num2);
		}
		GClass1519.dictionary_0[key] = num;
		return num;
	}

	// Token: 0x060051B8 RID: 20920 RVA: 0x0020A61C File Offset: 0x0020881C
	internal static void smethod_49(string string_3)
	{
		int num = -1;
		if (GClass1519.dictionary_0.TryGetValue(string_3, out num))
		{
			if (num != -1)
			{
				Class160.smethod_4(num);
			}
			GClass1519.dictionary_0.Remove(string_3);
		}
	}

	// Token: 0x060051B9 RID: 20921 RVA: 0x0020A650 File Offset: 0x00208850
	internal static List<string> smethod_50()
	{
		List<string> list = new List<string>(GClass1519.dictionary_0.Count);
		foreach (string path in Directory.GetFiles(GClass1507.smethod_4().method_42()))
		{
			string fileName = Path.GetFileName(path);
			if (GClass605.smethod_23(path) - (GEnum114)7 <= 1)
			{
				list.Add(fileName);
			}
		}
		return list;
	}

	// Token: 0x060051BA RID: 20922 RVA: 0x0020A6A8 File Offset: 0x002088A8
	internal static void smethod_51(GEnum224 genum224_3)
	{
		GClass1519.genum224_0 = genum224_3;
		GEnum225[] array = GClass1519.genum225_3;
		for (int i = 0; i < array.Length; i++)
		{
			GClass1519.genum225_0 = array[i];
			GClass1519.smethod_47("hitnormal", false, false, (GEnum199)7);
			GClass1519.smethod_47("hitfinish", false, false, (GEnum199)7);
			GClass1519.smethod_47("hitwhistle", false, false, (GEnum199)7);
			GClass1519.smethod_47("hitclap", false, false, (GEnum199)7);
			GClass1519.smethod_47("sliderslide", true, false, (GEnum199)7);
			GClass1519.smethod_47("sliderwhistle", true, false, (GEnum199)7);
			GClass1519.smethod_47("slidertick", false, false, (GEnum199)7);
		}
	}

	// Token: 0x060051BB RID: 20923 RVA: 0x0020A73C File Offset: 0x0020893C
	internal static void smethod_52()
	{
		GEnum225 genum = GClass1519.genum225_0;
		GEnum224[] array = new GEnum224[]
		{
			GEnum224.Default,
			GEnum224.Custom1,
			GEnum224.Custom2
		};
		for (int i = 0; i < array.Length; i++)
		{
			GEnum224 genum2 = GClass1519.genum224_0 = array[i];
			int num = 0;
			GEnum225[] array2 = GClass1519.genum225_3;
			for (int j = 0; j < array2.Length; j++)
			{
				GClass1519.genum225_0 = array2[j];
				GClass1519.int_9[0, num, (int)genum2] = GClass1519.smethod_47("hitnormal", false, false, (GEnum199)7);
				GClass1519.int_9[2, num, (int)genum2] = GClass1519.smethod_47("hitfinish", false, false, (GEnum199)7);
				GClass1519.int_9[1, num, (int)genum2] = GClass1519.smethod_47("hitwhistle", false, false, (GEnum199)7);
				GClass1519.int_9[3, num, (int)genum2] = GClass1519.smethod_47("hitclap", false, false, (GEnum199)7);
				GClass1519.int_10[0, num, (int)genum2] = GClass1519.smethod_47("slidertick", false, false, (GEnum199)7);
				GClass1519.int_11[0, num, (int)genum2] = GClass1519.smethod_47("sliderslide", true, false, (GEnum199)7);
				GClass1519.int_11[1, num, (int)genum2] = GClass1519.smethod_47("sliderwhistle", true, false, (GEnum199)7);
				num++;
			}
		}
		GClass1519.genum225_0 = GEnum225.Soft;
		GClass1519.genum224_0 = GEnum224.Custom1;
		GClass1519.smethod_47("failsound", false, true, (GEnum199)7);
		GClass1519.smethod_47("spinnerspin", true, true, (GEnum199)7);
		GClass1519.smethod_47("spinnerbonus", false, true, (GEnum199)7);
		GClass1519.smethod_47("spinner-osu", false, true, (GEnum199)7);
		GClass1519.smethod_47("sectionpass", false, true, (GEnum199)7);
		GClass1519.smethod_47("sectionfail", false, true, (GEnum199)7);
		GClass1519.smethod_47("readys", false, true, (GEnum199)7);
		GClass1519.smethod_47("count3s", false, true, (GEnum199)7);
		GClass1519.smethod_47("count2s", false, true, (GEnum199)7);
		GClass1519.smethod_47("count1s", false, true, (GEnum199)7);
		GClass1519.smethod_47("gos", false, true, (GEnum199)7);
		GClass1519.smethod_47("combobreak", false, true, (GEnum199)7);
		int num2 = 0;
		while (GClass1519.smethod_47("comboburst-" + num2.ToString(), false, true, (GEnum199)7) != -1)
		{
			num2++;
		}
		if (num2 == 0)
		{
			GClass1519.smethod_47("comboburst", false, true, (GEnum199)7);
		}
		GClass1519.smethod_47("applause", false, true, (GEnum199)7);
		GClass1519.genum224_0 = GEnum224.Default;
		GClass1519.genum224_1 = GClass1519.genum224_0;
		GClass1519.genum225_1 = GEnum225.None;
		GClass1519.genum225_2 = GEnum225.None;
		GClass1519.smethod_53();
		GClass1519.genum225_0 = genum;
	}

	// Token: 0x060051BC RID: 20924 RVA: 0x0020A994 File Offset: 0x00208B94
	internal static void smethod_53()
	{
		GClass1519.smethod_47("menuback", false, true, (GEnum199)3);
		GClass1519.smethod_47("menuhit", false, true, (GEnum199)3);
		GClass1519.smethod_47("menuclick", false, true, (GEnum199)3);
		GClass1519.smethod_47("metronomehigh", false, true, (GEnum199)3);
		GClass1519.smethod_47("metronomelow", false, true, (GEnum199)3);
	}

	// Token: 0x060051BD RID: 20925 RVA: 0x000388E4 File Offset: 0x00036AE4
	internal static void smethod_54()
	{
		GClass1519.smethod_55(GClass1519.dictionary_2);
		GClass1519.smethod_55(GClass1519.dictionary_0);
		GClass1519.smethod_55(GClass1519.dictionary_1);
	}

	// Token: 0x060051BE RID: 20926 RVA: 0x0020A9E8 File Offset: 0x00208BE8
	private static void smethod_55(Dictionary<string, int> dictionary_5)
	{
		foreach (int num in dictionary_5.Values)
		{
			Class160.smethod_4(num);
		}
		dictionary_5.Clear();
	}

	// Token: 0x060051BF RID: 20927 RVA: 0x00038904 File Offset: 0x00036B04
	internal static void smethod_56()
	{
		GClass1519.smethod_55(GClass1519.dictionary_0);
	}

	// Token: 0x060051C0 RID: 20928 RVA: 0x00038910 File Offset: 0x00036B10
	internal static void smethod_57()
	{
		GClass1519.smethod_55(GClass1519.dictionary_2);
	}

	// Token: 0x060051C1 RID: 20929 RVA: 0x0020AA40 File Offset: 0x00208C40
	internal static void smethod_58(GEnum225 genum225_4, bool bool_13)
	{
		if (bool_13 || ((genum225_4 != GClass1519.genum225_0 || GClass1519.smethod_60() != GClass1519.genum224_0) && (GClass1187.genum113_1 == GEnum113.Play || GClass1187.genum113_1 == GEnum113.Edit)))
		{
			if (genum225_4 == GEnum225.None)
			{
				genum225_4 = GEnum225.Normal;
			}
			GClass1519.genum225_0 = genum225_4;
			GClass1519.genum224_0 = GClass1519.smethod_60();
			GClass1519.smethod_47("hitnormal", false, false, (GEnum199)7);
			GClass1519.smethod_47("hitfinish", false, false, (GEnum199)7);
			GClass1519.smethod_47("hitwhistle", false, false, (GEnum199)7);
			GClass1519.smethod_47("hitclap", false, false, (GEnum199)7);
			GClass1519.smethod_47("slidertick", false, false, (GEnum199)7);
			if (GClass1519.int_3 != 0 && 1 == Class160.smethod_6(GClass1519.int_3))
			{
				Class160.smethod_5(GClass1519.int_3);
			}
			GClass1519.int_3 = Class160.smethod_3(GClass1519.smethod_47("spinnerspin", true, true, (GEnum199)7), false);
			float num = GClass1519.smethod_42() / 100f;
			GClass1627.BASS_ChannelSetAttribute(GClass1519.int_3, (GEnum280)11, 1f);
			GClass1627.BASS_ChannelSetAttribute(GClass1519.int_3, (GEnum280)2, num);
			if (bool_13 || GClass1519.genum225_1 == GEnum225.None)
			{
				GClass1519.smethod_20(genum225_4, genum225_4, bool_13);
			}
		}
	}

	// Token: 0x060051C2 RID: 20930 RVA: 0x0020AB4C File Offset: 0x00208D4C
	private static int smethod_59(GEnum223 genum223_0, GEnum225 genum225_4, GEnum224 genum224_3, GEnum222 genum222_0)
	{
		int num = 0;
		if (genum222_0 != (GEnum222)1)
		{
			switch (genum223_0)
			{
			case GEnum223.Normal:
				num = 0;
				break;
			case GEnum223.Whistle:
				num = 1;
				break;
			case GEnum223.Normal | GEnum223.Whistle:
				break;
			case GEnum223.Finish:
				num = 2;
				break;
			default:
				if (genum223_0 == GEnum223.Clap)
				{
					num = 3;
				}
				break;
			}
		}
		int num2;
		switch (genum225_4)
		{
		case GEnum225.None:
		case GEnum225.Soft:
			num2 = 1;
			break;
		default:
			num2 = 0;
			break;
		case GEnum225.Drum:
			num2 = 2;
			break;
		}
		int num3 = Math.Max((int)genum224_3, 0);
		if (num3 <= 2)
		{
			int result;
			switch (genum222_0)
			{
			case (GEnum222)0:
				result = GClass1519.int_9[num, num2, num3];
				break;
			case (GEnum222)1:
				result = GClass1519.int_10[num, num2, num3];
				break;
			case (GEnum222)2:
				result = GClass1519.int_11[num, num2, num3];
				break;
			default:
				result = -1;
				break;
			}
			return result;
		}
		string key = string.Empty;
		string text;
		if (GClass1187.genum113_1 == GEnum113.Play)
		{
			if (GClass567.smethod_0() == GEnum149.Taiko)
			{
				text = "taiko-";
				goto IL_CF;
			}
		}
		text = string.Empty;
		IL_CF:
		string text2 = text;
		switch (genum222_0)
		{
		case (GEnum222)0:
			key = string.Format("{0}{1}-hit{2}{3}", new object[]
			{
				text2,
				genum225_4.ToString().ToLower(),
				genum223_0.ToString().ToLower(),
				num3
			});
			break;
		case (GEnum222)1:
			key = string.Format("{0}{1}-slidertick{2}", text2, genum225_4.ToString().ToLower(), num3);
			break;
		case (GEnum222)2:
		{
			string text3 = (genum223_0 == GEnum223.Normal) ? "slide" : genum223_0.ToString().ToLower();
			key = string.Format("{0}{1}-slider{2}{3}", new object[]
			{
				text2,
				genum225_4.ToString().ToLower(),
				text3,
				num3
			});
			break;
		}
		}
		int num4 = -1;
		if (GClass1519.dictionary_0.TryGetValue(key, out num4) && num4 != -1)
		{
			return num4;
		}
		if (num <= 3)
		{
			switch (genum222_0)
			{
			case (GEnum222)0:
				return GClass1519.int_9[num, num2, 0];
			case (GEnum222)1:
				return GClass1519.int_10[num, num2, 0];
			case (GEnum222)2:
				return GClass1519.int_11[num, num2, 0];
			}
		}
		return -1;
	}

	// Token: 0x060051C3 RID: 20931 RVA: 0x0020AD68 File Offset: 0x00208F68
	internal static GEnum224 smethod_60()
	{
		GClass1539 gclass = GClass1519.smethod_71();
		if (gclass != null && GClass1519.smethod_10() != null && GClass1519.smethod_10().int_6 > 3)
		{
			return gclass.genum224_0;
		}
		return GClass1519.genum224_2;
	}

	// Token: 0x060051C4 RID: 20932 RVA: 0x0003891C File Offset: 0x00036B1C
	internal static void smethod_61(GEnum224 genum224_3)
	{
		GClass1519.genum224_2 = genum224_3;
	}

	// Token: 0x060051C5 RID: 20933 RVA: 0x00038924 File Offset: 0x00036B24
	internal static bool smethod_62()
	{
		GClass1539 gclass = GClass1519.smethod_72();
		return gclass != null && gclass.method_2();
	}

	// Token: 0x060051C6 RID: 20934 RVA: 0x00038936 File Offset: 0x00036B36
	internal static double smethod_63()
	{
		return (double)GClass1519.int_4 - GClass1519.smethod_78();
	}

	// Token: 0x060051C7 RID: 20935 RVA: 0x0020ADA0 File Offset: 0x00208FA0
	internal static void smethod_64()
	{
		GClass1519.smethod_69(false);
		GClass1539 gclass = GClass1519.smethod_71();
		if (gclass != null && GClass1507.smethod_4() != null && GClass1507.smethod_4().int_6 > 3)
		{
			GClass1519.smethod_58(gclass.genum225_0, false);
		}
	}

	// Token: 0x060051C8 RID: 20936 RVA: 0x0020ADDC File Offset: 0x00208FDC
	internal static void smethod_65(GDelegate130 gdelegate130_3)
	{
		GDelegate130 gdelegate = GClass1519.gdelegate130_2;
		GDelegate130 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate130 value = (GDelegate130)Delegate.Combine(gdelegate2, gdelegate130_3);
			gdelegate = Interlocked.CompareExchange<GDelegate130>(ref GClass1519.gdelegate130_2, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x060051C9 RID: 20937 RVA: 0x0020AE10 File Offset: 0x00209010
	internal static void smethod_66(GDelegate130 gdelegate130_3)
	{
		GDelegate130 gdelegate = GClass1519.gdelegate130_2;
		GDelegate130 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate130 value = (GDelegate130)Delegate.Remove(gdelegate2, gdelegate130_3);
			gdelegate = Interlocked.CompareExchange<GDelegate130>(ref GClass1519.gdelegate130_2, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x060051CA RID: 20938 RVA: 0x0020AE44 File Offset: 0x00209044
	private static void smethod_67()
	{
		double num = GClass1519.smethod_75();
		GClass1519.double_3 = GClass1519.smethod_63() % num / num;
		int num2 = (int)(GClass1519.smethod_63() / num) + (((double)GClass1519.int_4 < GClass1519.smethod_78()) ? -1 : 0);
		if (num2 != GClass1519.int_17)
		{
			GClass1519.bool_12 = true;
			GDelegate130 gdelegate = GClass1519.gdelegate130_2;
			if (gdelegate != null)
			{
				gdelegate();
			}
			GClass1519.int_17 = num2;
			return;
		}
		GClass1519.bool_12 = false;
	}

	// Token: 0x060051CB RID: 20939 RVA: 0x00038944 File Offset: 0x00036B44
	internal static void smethod_68()
	{
		GClass1519.int_18 = -1;
		GClass1519.int_19 = -1;
	}

	// Token: 0x060051CC RID: 20940 RVA: 0x0020AEAC File Offset: 0x002090AC
	internal static void smethod_69(bool bool_13)
	{
		try
		{
			GClass1519.GClass1529 timeFilter = new GClass1519.GClass1529();
			List<GClass1539> list = GClass1519.smethod_80();
			timeFilter.int_0 = GClass1519.int_4 + 5;
			if (list != null && list.Count > 0)
			{
				if (bool_13)
				{
					list.Sort();
				}
				if (!bool_13 && GClass1519.int_18 >= 0)
				{
					if (GClass1519.genum277_0 == (GEnum277)1)
					{
						int count = list.Count;
						for (int i = GClass1519.int_19 + 1; i < count; i++)
						{
							GClass1539 gclass = list[i];
							if (gclass.double_1 > (double)timeFilter.int_0)
							{
								break;
							}
							GClass1519.int_19 = i;
							GClass1519.smethod_93(gclass);
							if (gclass.method_0())
							{
								GClass1519.int_18 = i;
								GClass1519.smethod_90(gclass);
							}
						}
						goto IL_14A;
					}
				}
				int num = GClass1519.int_18;
				int num2 = GClass1519.int_19;
				GClass1519.int_18 = Math.Max(0, list.FindLastIndex(new Predicate<GClass1539>(timeFilter.method_0)));
				GClass1519.int_19 = Math.Max(0, list.FindLastIndex((GClass1539 gclass1539_0) => gclass1539_0.double_1 < (double)timeFilter.int_0));
				if (num != GClass1519.int_18)
				{
					GClass1519.smethod_90(GClass1519.smethod_70());
				}
				if (num2 != GClass1519.int_19)
				{
					GClass1519.smethod_93(GClass1519.smethod_71());
					GClass1519.int_17 = -999;
				}
			}
			else
			{
				GClass1519.smethod_68();
				GClass1519.int_17 = -999;
			}
			IL_14A:;
		}
		catch
		{
			GClass1519.smethod_68();
			GClass1519.int_17 = -999;
		}
	}

	// Token: 0x060051CD RID: 20941 RVA: 0x00038952 File Offset: 0x00036B52
	internal static GClass1539 smethod_70()
	{
		return GClass1519.smethod_73(GClass1519.int_18);
	}

	// Token: 0x060051CE RID: 20942 RVA: 0x0003895E File Offset: 0x00036B5E
	internal static GClass1539 smethod_71()
	{
		return GClass1519.smethod_73(GClass1519.int_19);
	}

	// Token: 0x060051CF RID: 20943 RVA: 0x0003896A File Offset: 0x00036B6A
	internal static GClass1539 smethod_72()
	{
		return GClass1519.smethod_71() ?? GClass1519.smethod_73(0);
	}

	// Token: 0x060051D0 RID: 20944 RVA: 0x0003897B File Offset: 0x00036B7B
	private static GClass1539 smethod_73(int int_20)
	{
		List<GClass1539> list = GClass1519.smethod_80();
		if (list == null)
		{
			return null;
		}
		return list.GetAtIndexOrDefault(int_20);
	}

	// Token: 0x060051D1 RID: 20945 RVA: 0x0003898E File Offset: 0x00036B8E
	internal static bool smethod_74()
	{
		return GClass1519.smethod_75() > 0.0;
	}

	// Token: 0x060051D2 RID: 20946 RVA: 0x000389A0 File Offset: 0x00036BA0
	internal static double smethod_75()
	{
		GClass1539 gclass = GClass1519.smethod_70();
		if (gclass == null)
		{
			return 0.0;
		}
		return gclass.double_0;
	}

	// Token: 0x060051D3 RID: 20947 RVA: 0x0020B034 File Offset: 0x00209234
	internal static void smethod_76(double double_4)
	{
		List<GClass1539> list = GClass1519.smethod_80();
		if (list != null)
		{
			if (list.Count > 0)
			{
				int index = Math.Max(0, GClass1519.int_18);
				list[index].double_0 = double_4;
				return;
			}
			list.Add(new GClass1539(0.0, double_4));
		}
	}

	// Token: 0x060051D4 RID: 20948 RVA: 0x000389BA File Offset: 0x00036BBA
	internal static double smethod_77()
	{
		if (GClass1519.smethod_74())
		{
			return 1000.0 / GClass1519.smethod_75() * 60.0;
		}
		return 0.0;
	}

	// Token: 0x060051D5 RID: 20949 RVA: 0x000389E6 File Offset: 0x00036BE6
	internal static double smethod_78()
	{
		GClass1539 gclass = GClass1519.smethod_70();
		if (gclass == null)
		{
			return 0.0;
		}
		return gclass.double_1;
	}

	// Token: 0x060051D6 RID: 20950 RVA: 0x0020B084 File Offset: 0x00209284
	internal static void smethod_79(double double_4)
	{
		List<GClass1539> list = GClass1519.smethod_80();
		if (list != null)
		{
			if (list.Count > 0)
			{
				int index = Math.Max(0, GClass1519.int_18);
				list[index].double_1 = double_4;
			}
			else
			{
				list.Add(new GClass1539(double_4, 0.0));
			}
			list.Sort();
		}
	}

	// Token: 0x060051D7 RID: 20951 RVA: 0x00038A00 File Offset: 0x00036C00
	internal static List<GClass1539> smethod_80()
	{
		GClass1051 gclass = GClass1519.smethod_10();
		if (gclass == null)
		{
			return null;
		}
		return gclass.list_2;
	}

	// Token: 0x060051D8 RID: 20952 RVA: 0x00038A12 File Offset: 0x00036C12
	internal static void smethod_81(List<GClass1539> list_4)
	{
		GClass1519.smethod_10().list_2 = list_4;
		GClass1519.int_18 = 0;
		GClass1519.int_19 = 0;
	}

	// Token: 0x060051D9 RID: 20953 RVA: 0x00038A2B File Offset: 0x00036C2B
	internal static List<GClass1539> smethod_82()
	{
		GClass1051 gclass = GClass1519.smethod_10();
		if (gclass == null)
		{
			return null;
		}
		return gclass.method_82();
	}

	// Token: 0x060051DA RID: 20954 RVA: 0x00038A3D File Offset: 0x00036C3D
	internal static GEnum226 smethod_83()
	{
		GClass1539 gclass = GClass1519.smethod_70();
		if (gclass == null)
		{
			return (GEnum226)4;
		}
		return gclass.genum226_0;
	}

	// Token: 0x060051DB RID: 20955 RVA: 0x0020B0DC File Offset: 0x002092DC
	internal static void smethod_84(GEnum226 genum226_0)
	{
		GClass1539 gclass = GClass1519.smethod_70();
		if (gclass != null)
		{
			gclass.genum226_0 = genum226_0;
		}
	}

	// Token: 0x060051DC RID: 20956 RVA: 0x00038A4F File Offset: 0x00036C4F
	internal static double smethod_85(double double_4)
	{
		GClass1051 gclass = GClass1519.smethod_10();
		if (gclass == null)
		{
			return 0.0;
		}
		return gclass.method_85(double_4);
	}

	// Token: 0x060051DD RID: 20957 RVA: 0x00038A6A File Offset: 0x00036C6A
	internal static double smethod_86(double double_4)
	{
		GClass1051 gclass = GClass1519.smethod_10();
		if (gclass == null)
		{
			return 0.0;
		}
		return gclass.method_86(double_4);
	}

	// Token: 0x060051DE RID: 20958 RVA: 0x00038A85 File Offset: 0x00036C85
	internal static double smethod_87(double double_4, bool bool_13)
	{
		GClass1051 gclass = GClass1519.smethod_10();
		if (gclass == null)
		{
			return 0.0;
		}
		return gclass.method_87(double_4, bool_13);
	}

	// Token: 0x060051DF RID: 20959 RVA: 0x00038AA1 File Offset: 0x00036CA1
	internal static GClass1539 smethod_88(double double_4)
	{
		GClass1051 gclass = GClass1519.smethod_10();
		if (gclass == null)
		{
			return null;
		}
		return gclass.method_89(double_4);
	}

	// Token: 0x060051E0 RID: 20960 RVA: 0x00038AB4 File Offset: 0x00036CB4
	internal static GClass1539 smethod_89(double double_4, List<GClass1539> list_4)
	{
		return GClass1051.smethod_2(double_4, list_4);
	}

	// Token: 0x060051E1 RID: 20961 RVA: 0x00038ABD File Offset: 0x00036CBD
	private static void smethod_90(GClass1539 gclass1539_0)
	{
		GClass1519.GDelegate125 gdelegate = GClass1519.gdelegate125_0;
		if (gdelegate == null)
		{
			return;
		}
		gdelegate(gclass1539_0);
	}

	// Token: 0x060051E2 RID: 20962 RVA: 0x0020B0FC File Offset: 0x002092FC
	internal static void smethod_91(GClass1519.GDelegate125 gdelegate125_2)
	{
		GClass1519.GDelegate125 gdelegate = GClass1519.gdelegate125_1;
		GClass1519.GDelegate125 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass1519.GDelegate125 value = (GClass1519.GDelegate125)Delegate.Combine(gdelegate2, gdelegate125_2);
			gdelegate = Interlocked.CompareExchange<GClass1519.GDelegate125>(ref GClass1519.gdelegate125_1, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x060051E3 RID: 20963 RVA: 0x0020B130 File Offset: 0x00209330
	internal static void smethod_92(GClass1519.GDelegate125 gdelegate125_2)
	{
		GClass1519.GDelegate125 gdelegate = GClass1519.gdelegate125_1;
		GClass1519.GDelegate125 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass1519.GDelegate125 value = (GClass1519.GDelegate125)Delegate.Remove(gdelegate2, gdelegate125_2);
			gdelegate = Interlocked.CompareExchange<GClass1519.GDelegate125>(ref GClass1519.gdelegate125_1, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x060051E4 RID: 20964 RVA: 0x00038ACF File Offset: 0x00036CCF
	private static void smethod_93(GClass1539 gclass1539_0)
	{
		GClass1519.GDelegate125 gdelegate = GClass1519.gdelegate125_1;
		if (gdelegate == null)
		{
			return;
		}
		gdelegate(gclass1539_0);
	}

	// Token: 0x060051E5 RID: 20965 RVA: 0x0020B164 File Offset: 0x00209364
	internal static void smethod_94(GDelegate130 gdelegate130_3)
	{
		GDelegate130 gdelegate = GClass1519.gdelegate130_0;
		GDelegate130 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate130 value = (GDelegate130)Delegate.Combine(gdelegate2, gdelegate130_3);
			gdelegate = Interlocked.CompareExchange<GDelegate130>(ref GClass1519.gdelegate130_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x060051E6 RID: 20966 RVA: 0x00038AE1 File Offset: 0x00036CE1
	internal static GClass1531 smethod_95(byte[] byte_0, bool bool_13)
	{
		if (byte_0 == null)
		{
			return null;
		}
		GClass1532 gclass = new GClass1532(new MemoryStream(byte_0), false, bool_13);
		gclass.SetVolume(GClass1519.smethod_39() / 100f);
		return gclass;
	}

	// Token: 0x060051E7 RID: 20967 RVA: 0x00038B06 File Offset: 0x00036D06
	internal static int smethod_96()
	{
		GClass1051 gclass = GClass1519.smethod_10();
		if (gclass == null)
		{
			return 0;
		}
		return gclass.int_15;
	}

	// Token: 0x060051E8 RID: 20968 RVA: 0x00038B18 File Offset: 0x00036D18
	internal static void smethod_97()
	{
		GClass1519.bool_4 = false;
		GClass1519.bool_5 = false;
		GClass1519.smethod_38(100.0);
		GClass1519.float_1 = GClass1519.float_0;
		GClass1519.smethod_68();
		GClass1531 gclass = GClass1519.gclass1531_0;
		if (gclass == null)
		{
			return;
		}
		gclass.ApplyChannelSettings();
	}

	// Token: 0x060051E9 RID: 20969 RVA: 0x0020B198 File Offset: 0x00209398
	internal static bool smethod_98(GClass1051 gclass1051_0, bool bool_13, bool bool_14, bool bool_15, bool bool_16)
	{
		if (!gclass1051_0.bool_8)
		{
			gclass1051_0.method_63();
		}
		if (GClass1519.bool_4)
		{
			if (GClass1519.gclass590_0 == null)
			{
				GClass1519.gclass590_0 = new GClass590();
			}
			GClass1519.gclass590_0.Reset();
		}
		else
		{
			GClass590 gclass = GClass1519.gclass590_0;
			if (gclass != null)
			{
				gclass.Dispose();
			}
			GClass1519.gclass590_0 = null;
		}
		if (GClass1519.gclass1531_0 != null && !GClass1519.gclass1531_0.bool_0 && (!GClass1519.gclass1531_0.IsDirectStream() || bool_14) && GClass1519.gclass1531_0.gclass1051_0 != null && gclass1051_0.string_11 == GClass1519.gclass1531_0.gclass1051_0.string_11 && gclass1051_0.string_6 == GClass1519.gclass1531_0.gclass1051_0.string_6)
		{
			GClass1519.gclass1531_0.gclass1051_0 = gclass1051_0;
			return false;
		}
		try
		{
			GClass1531 gclass2 = GClass1531.Create(gclass1051_0, bool_14, bool_16, GClass1519.gclass1531_0);
			if (bool_15)
			{
				GClass1519.smethod_102();
			}
			GClass1519.gclass1531_0 = gclass2;
		}
		catch (NullReferenceException)
		{
			throw new GException25();
		}
		GDelegate130 gdelegate = GClass1519.gdelegate130_0;
		if (gdelegate != null)
		{
			gdelegate();
		}
		if (bool_13)
		{
			try
			{
				GClass1631 gclass3 = new GClass1631();
				if (GClass1630.smethod_0(GClass1519.gclass1531_0.int_1, gclass3))
				{
					GClass1519.string_1 = gclass3.string_2;
					GClass1519.string_0 = gclass3.string_11;
				}
				else
				{
					GClass1519.string_1 = GClass1311.smethod_0(GEnum116.AudioEngine_Unknown);
					GClass1519.string_0 = GClass1311.smethod_0(GEnum116.AudioEngine_Unknown);
				}
			}
			catch
			{
				GClass1519.string_1 = GClass1311.smethod_0(GEnum116.AudioEngine_Unknown);
				GClass1519.string_0 = GClass1311.smethod_0(GEnum116.AudioEngine_Unknown);
			}
		}
		GClass1627.BASS_ChannelGetAttribute(GClass1519.gclass1531_0.method_0(), (GEnum280)1, ref GClass1519.float_1);
		if (GClass1519.float_1 <= 0f)
		{
			GClass1519.float_1 = 44100f;
		}
		GClass1519.float_0 = GClass1519.float_1;
		GClass1519.smethod_97();
		return true;
	}

	// Token: 0x060051EA RID: 20970 RVA: 0x0020B364 File Offset: 0x00209564
	internal static GClass1631 smethod_99()
	{
		if (GClass1519.gclass1531_0.method_0() != 0)
		{
			GClass1631 result;
			try
			{
				GClass1631 gclass = new GClass1631();
				if (!GClass1630.smethod_0(GClass1519.gclass1531_0.method_0(), gclass))
				{
					goto IL_31;
				}
				result = gclass;
			}
			catch
			{
				result = null;
			}
			return result;
		}
		IL_31:
		return null;
	}

	// Token: 0x060051EB RID: 20971 RVA: 0x00038B52 File Offset: 0x00036D52
	internal static void smethod_100(GClass1532 gclass1532_0)
	{
		GClass1519.list_1.Add(gclass1532_0);
	}

	// Token: 0x060051EC RID: 20972 RVA: 0x00038B5F File Offset: 0x00036D5F
	internal static void smethod_101(GClass1532 gclass1532_0)
	{
		GClass1519.list_1.Remove(gclass1532_0);
	}

	// Token: 0x060051ED RID: 20973 RVA: 0x0020B3B4 File Offset: 0x002095B4
	internal static void smethod_102()
	{
		GClass1531 gclass = GClass1519.gclass1531_0;
		if (gclass != null)
		{
			GClass1519.gclass1531_0 = null;
			GClass1519.bool_9 = false;
			gclass.Dispose();
		}
	}

	// Token: 0x060051EE RID: 20974 RVA: 0x0020B3DC File Offset: 0x002095DC
	private static void smethod_103()
	{
		if (GClass1519.genum277_0 != (GEnum277)1)
		{
			if (GClass1519.list_3.Count > 0)
			{
				GClass1519.list_3.Clear();
			}
			return;
		}
		int num = GClass1519.int_4;
		object object_ = GClass1519.gclass1550_0.object_0;
		lock (object_)
		{
			GClass1519.list_3.Clear();
			GClass1519.list_3.AddRange(GClass1519.gclass1550_0);
		}
		for (int i = 0; i < GClass1519.list_3.Count; i++)
		{
			GClass1537 gclass = GClass1519.list_3[i];
			if (gclass.int_1 <= num && gclass.int_1 > num - 400)
			{
				if (!gclass.bool_0)
				{
					gclass.gclass1538_0 = GClass1519.smethod_28(gclass.int_0, gclass.int_2, 0f, true, 1f, false);
					gclass.bool_0 = true;
				}
			}
			else if (GClass1187.genum113_1 == GEnum113.Edit)
			{
				gclass.bool_0 = false;
			}
		}
	}

	// Token: 0x060051EF RID: 20975 RVA: 0x0020B4E4 File Offset: 0x002096E4
	private static void smethod_104()
	{
		if (GClass1519.bool_9)
		{
			GClass1519.gclass1531_0.Seek((double)(GClass1519.int_0 + ((GClass1519.int_0 != 0) ? GClass1519.int_8 : 0)));
			GClass1519.bool_9 = false;
			GClass1519.bool_2 = false;
			GClass1519.smethod_2();
			GClass1519.int_6 = GClass1519.int_4;
		}
	}

	// Token: 0x060051F0 RID: 20976 RVA: 0x0020B534 File Offset: 0x00209734
	internal static bool smethod_105(GClass1051 gclass1051_0, bool bool_13, bool bool_14, bool bool_15)
	{
		GClass1519.bool_2 = false;
		GClass1519.smethod_68();
		bool flag;
		bool result;
		try
		{
			flag = !GClass1519.smethod_98(gclass1051_0, false, bool_15, true, false);
			goto IL_31;
		}
		catch (UnauthorizedAccessException)
		{
			GClass1233.smethod_3(GClass1311.smethod_0(GEnum116.AudioEngine_NoPermissions));
			result = false;
		}
		return result;
		IL_31:
		if (flag && bool_13 && GClass1519.double_0 / (double)GClass1519.smethod_8() < 0.9800000190734863 && (GClass1519.smethod_37() == 100.0 || GClass1187.genum113_1 == GEnum113.SelectPlay))
		{
			GClass1519.smethod_45(GClass1519.int_14 / 3, false);
		}
		else
		{
			if (bool_14)
			{
				GClass1519.gclass1531_0.Seek((double)((GClass1519.smethod_96() == -1) ? ((int)((double)GClass1519.smethod_8() * 0.4)) : GClass1519.smethod_96()));
			}
			GClass1519.smethod_45(0, true);
		}
		GClass1519.gclass1531_0.Play(false);
		GClass1519.genum277_0 = (GEnum277)1;
		return flag;
	}

	// Token: 0x060051F1 RID: 20977 RVA: 0x00038B6D File Offset: 0x00036D6D
	internal static void Pause()
	{
		if (GClass1519.gclass1531_0 != null)
		{
			GClass1519.smethod_104();
			GClass1519.gclass1531_0.Play(true);
			GClass1519.genum277_0 = (GEnum277)2;
		}
	}

	// Token: 0x060051F2 RID: 20978 RVA: 0x0020B60C File Offset: 0x0020980C
	internal static bool smethod_106()
	{
		if (GClass1519.bool_2)
		{
			if (GClass1519.genum277_0 != (GEnum277)1)
			{
				GClass1519.genum277_0 = (GEnum277)1;
				GClass1519.smethod_111();
				return false;
			}
			GClass1519.genum277_0 = (GEnum277)0;
			GClass1519.smethod_110();
			return true;
		}
		else
		{
			if (GClass1519.gclass1531_0 != null && !GClass1519.gclass1531_0.IsPlaying())
			{
				GClass1519.smethod_104();
				GClass1519.smethod_111();
				GClass1519.genum277_0 = (GEnum277)2;
				GClass1519.gclass1531_0.Play(false);
				return false;
			}
			GClass1519.genum277_0 = (GEnum277)0;
			GClass1519.smethod_110();
			GClass1531 gclass = GClass1519.gclass1531_0;
			if (gclass != null)
			{
				gclass.Pause();
			}
			return true;
		}
	}

	// Token: 0x060051F3 RID: 20979 RVA: 0x00038B8C File Offset: 0x00036D8C
	internal static void smethod_107()
	{
		GClass1519.smethod_109();
		GClass1519.smethod_17(delegate
		{
			GClass1519.gclass1550_0.method_2(new Action<GClass1537>(GClass1519.GClass1520.Instance.method_3));
			GClass1519.gclass1550_0.method_3();
		});
	}

	// Token: 0x060051F4 RID: 20980 RVA: 0x00038BB7 File Offset: 0x00036DB7
	internal static void smethod_108()
	{
		if (GClass1519.bool_2)
		{
			if (GClass1519.genum277_0 != (GEnum277)1)
			{
				GClass1519.genum277_0 = (GEnum277)1;
				GClass1519.smethod_111();
				return;
			}
		}
		else
		{
			GClass1519.smethod_104();
			GClass1519.gclass1531_0.Play(false);
			GClass1519.genum277_0 = (GEnum277)2;
		}
	}

	// Token: 0x060051F5 RID: 20981 RVA: 0x00038BEA File Offset: 0x00036DEA
	internal static void smethod_109()
	{
		GClass1519.smethod_17(new Action(GClass1519.GClass1520.Instance.method_6));
	}

	// Token: 0x060051F6 RID: 20982 RVA: 0x00038C01 File Offset: 0x00036E01
	internal static void smethod_110()
	{
		GClass1519.smethod_17(new Action(GClass1519.GClass1520.Instance.method_7));
	}

	// Token: 0x060051F7 RID: 20983 RVA: 0x00038C18 File Offset: 0x00036E18
	internal static void smethod_111()
	{
		GClass1519.smethod_17(delegate
		{
			GClass1519.gclass1550_0.method_2(new Action<GClass1537>(GClass1519.GClass1520.Instance.method_9));
		});
	}

	// Token: 0x060051F8 RID: 20984 RVA: 0x0020B690 File Offset: 0x00209890
	internal static bool smethod_112()
	{
		GClass1531 gclass = GClass1519.gclass1531_0;
		if (gclass != null && gclass.IsPlaying())
		{
			GClass1519.smethod_106();
			return true;
		}
		return false;
	}

	// Token: 0x04003E27 RID: 15911
	internal static bool bool_0 = true;

	// Token: 0x04003E28 RID: 15912
	internal static bool bool_1;

	// Token: 0x04003E29 RID: 15913
	private static GClass364 gclass364_0;

	// Token: 0x04003E2A RID: 15914
	internal static bool bool_2;

	// Token: 0x04003E2B RID: 15915
	internal static bool bool_3;

	// Token: 0x04003E2C RID: 15916
	private static readonly Dictionary<string, int> dictionary_0 = new Dictionary<string, int>();

	// Token: 0x04003E2D RID: 15917
	private static readonly Dictionary<string, int> dictionary_1 = new Dictionary<string, int>();

	// Token: 0x04003E2E RID: 15918
	private static readonly Dictionary<string, int> dictionary_2 = new Dictionary<string, int>();

	// Token: 0x04003E2F RID: 15919
	private static List<GClass1538> list_0 = new List<GClass1538>();

	// Token: 0x04003E30 RID: 15920
	private static double double_0 = 0.0;

	// Token: 0x04003E31 RID: 15921
	internal static int int_0;

	// Token: 0x04003E32 RID: 15922
	private static int int_1;

	// Token: 0x04003E33 RID: 15923
	private static int int_2;

	// Token: 0x04003E34 RID: 15924
	private static int int_3;

	// Token: 0x04003E35 RID: 15925
	internal static GClass1550<GClass1537> gclass1550_0 = new GClass1550<GClass1537>();

	// Token: 0x04003E36 RID: 15926
	internal static int int_4 = 0;

	// Token: 0x04003E37 RID: 15927
	internal static int int_5 = 0;

	// Token: 0x04003E38 RID: 15928
	internal static int int_6 = 0;

	// Token: 0x04003E39 RID: 15929
	internal static int int_7 = 0;

	// Token: 0x04003E3A RID: 15930
	internal static int int_8;

	// Token: 0x04003E3B RID: 15931
	internal static double double_1;

	// Token: 0x04003E3C RID: 15932
	internal static double double_2;

	// Token: 0x04003E3D RID: 15933
	private static GDelegate130 gdelegate130_0;

	// Token: 0x04003E3E RID: 15934
	private static GEnum224 genum224_0;

	// Token: 0x04003E3F RID: 15935
	internal static GEnum225 genum225_0 = GEnum225.None;

	// Token: 0x04003E40 RID: 15936
	private static GEnum224 genum224_1;

	// Token: 0x04003E41 RID: 15937
	private static GEnum225 genum225_1 = GEnum225.None;

	// Token: 0x04003E42 RID: 15938
	private static GEnum225 genum225_2 = GEnum225.None;

	// Token: 0x04003E43 RID: 15939
	internal static float float_0;

	// Token: 0x04003E44 RID: 15940
	internal static float float_1;

	// Token: 0x04003E45 RID: 15941
	internal static GClass1531 gclass1531_0;

	// Token: 0x04003E46 RID: 15942
	internal static GEnum277 genum277_0;

	// Token: 0x04003E47 RID: 15943
	internal static string string_0;

	// Token: 0x04003E48 RID: 15944
	internal static string string_1;

	// Token: 0x04003E49 RID: 15945
	private static GEnum224 genum224_2;

	// Token: 0x04003E4A RID: 15946
	internal static GClass1493 gclass1493_0;

	// Token: 0x04003E4B RID: 15947
	internal static GClass1493 gclass1493_1;

	// Token: 0x04003E4C RID: 15948
	internal static GClass1493 gclass1493_2;

	// Token: 0x04003E4D RID: 15949
	internal static GClass1493 gclass1493_3;

	// Token: 0x04003E4E RID: 15950
	internal static bool bool_4;

	// Token: 0x04003E4F RID: 15951
	internal static bool bool_5;

	// Token: 0x04003E50 RID: 15952
	private static GClass590 gclass590_0;

	// Token: 0x04003E51 RID: 15953
	internal static float float_2;

	// Token: 0x04003E52 RID: 15954
	internal static Dictionary<string, string> dictionary_3 = new Dictionary<string, string>();

	// Token: 0x04003E53 RID: 15955
	internal static Dictionary<int, long> dictionary_4 = new Dictionary<int, long>();

	// Token: 0x04003E54 RID: 15956
	private static int[,,] int_9 = new int[4, 3, 3];

	// Token: 0x04003E55 RID: 15957
	private static int[,,] int_10 = new int[1, 3, 3];

	// Token: 0x04003E56 RID: 15958
	private static int[,,] int_11 = new int[2, 3, 3];

	// Token: 0x04003E57 RID: 15959
	private static int int_12;

	// Token: 0x04003E58 RID: 15960
	internal static bool bool_6;

	// Token: 0x04003E59 RID: 15961
	private static GEnum225[] genum225_3 = new GEnum225[]
	{
		GEnum225.Normal,
		GEnum225.Soft,
		GEnum225.Drum
	};

	// Token: 0x04003E5A RID: 15962
	private static bool bool_7;

	// Token: 0x04003E5B RID: 15963
	private static bool bool_8;

	// Token: 0x04003E5C RID: 15964
	private static int int_13;

	// Token: 0x04003E5D RID: 15965
	private static long long_0;

	// Token: 0x04003E5E RID: 15966
	internal static int int_14;

	// Token: 0x04003E5F RID: 15967
	internal static float float_3;

	// Token: 0x04003E60 RID: 15968
	internal static bool bool_9;

	// Token: 0x04003E61 RID: 15969
	private static List<GClass1531> list_1 = new List<GClass1531>();

	// Token: 0x04003E62 RID: 15970
	private static GDelegate130 gdelegate130_1;

	// Token: 0x04003E63 RID: 15971
	internal static List<GClass1622> list_2 = new List<GClass1622>();

	// Token: 0x04003E64 RID: 15972
	internal static string string_2;

	// Token: 0x04003E65 RID: 15973
	internal static int int_15;

	// Token: 0x04003E66 RID: 15974
	private static int int_16;

	// Token: 0x04003E67 RID: 15975
	private static bool bool_10;

	// Token: 0x04003E68 RID: 15976
	private static bool bool_11;

	// Token: 0x04003E69 RID: 15977
	internal static int int_17;

	// Token: 0x04003E6A RID: 15978
	internal static double double_3;

	// Token: 0x04003E6B RID: 15979
	internal static bool bool_12;

	// Token: 0x04003E6C RID: 15980
	internal static int int_18 = -1;

	// Token: 0x04003E6D RID: 15981
	internal static int int_19 = -1;

	// Token: 0x04003E6E RID: 15982
	private static GDelegate130 gdelegate130_2;

	// Token: 0x04003E6F RID: 15983
	private static GClass1519.GDelegate125 gdelegate125_0;

	// Token: 0x04003E70 RID: 15984
	private static GClass1519.GDelegate125 gdelegate125_1;

	// Token: 0x04003E71 RID: 15985
	private static readonly List<GClass1537> list_3 = new List<GClass1537>();

	// Token: 0x02000B9B RID: 2971
	[Serializable]
	public sealed class GClass1520
	{
		// Token: 0x060051FA RID: 20986 RVA: 0x00038C3E File Offset: 0x00036E3E
		internal void method_0(GClass1538 gclass1538_0)
		{
			gclass1538_0.method_5();
		}

		// Token: 0x060051FB RID: 20987 RVA: 0x00038C46 File Offset: 0x00036E46
		internal bool method_1(GClass1538 gclass1538_0)
		{
			return gclass1538_0.bool_1;
		}

		// Token: 0x060051FC RID: 20988 RVA: 0x00038C4E File Offset: 0x00036E4E
		internal void method_2(GClass1531 gclass1531_0)
		{
			gclass1531_0.SetVolume(GClass1519.float_3);
		}

		// Token: 0x060051FD RID: 20989 RVA: 0x00038C5B File Offset: 0x00036E5B
		internal void method_3(GClass1537 gclass1537_0)
		{
			if (gclass1537_0.bool_2)
			{
				Class160.smethod_4(gclass1537_0.int_0);
			}
		}

		// Token: 0x060051FE RID: 20990 RVA: 0x00038C70 File Offset: 0x00036E70
		internal void method_4()
		{
			Class160.Pause(GClass1519.int_1);
			Class160.Pause(GClass1519.int_2);
		}

		// Token: 0x060051FF RID: 20991 RVA: 0x00038C88 File Offset: 0x00036E88
		internal void method_5()
		{
			Class160.Pause(GClass1519.int_3);
		}

		// Token: 0x06005200 RID: 20992 RVA: 0x00038C95 File Offset: 0x00036E95
		internal void method_6()
		{
			GClass1519.gclass1550_0.method_2(delegate(GClass1537 gclass1537_0)
			{
				GClass1538 gclass1538_ = gclass1537_0.gclass1538_0;
				if (gclass1538_ == null)
				{
					return;
				}
				gclass1538_.method_11(true);
			});
		}

		// Token: 0x06005201 RID: 20993 RVA: 0x00038CC0 File Offset: 0x00036EC0
		internal void method_7()
		{
			GClass1519.gclass1550_0.method_2(new Action<GClass1537>(GClass1519.GClass1520.Instance.method_8));
		}

		// Token: 0x06005202 RID: 20994 RVA: 0x00038CDC File Offset: 0x00036EDC
		internal void method_8(GClass1537 gclass1537_0)
		{
			if (gclass1537_0.gclass1538_0 != null && gclass1537_0.gclass1538_0.method_13())
			{
				gclass1537_0.gclass1538_0.Pause();
				gclass1537_0.bool_1 = true;
			}
		}

		// Token: 0x06005203 RID: 20995 RVA: 0x00038D05 File Offset: 0x00036F05
		internal void method_9(GClass1537 gclass1537_0)
		{
			if (gclass1537_0.bool_1)
			{
				gclass1537_0.gclass1538_0.Play(false, false);
				gclass1537_0.bool_1 = false;
			}
		}

		// Token: 0x06005204 RID: 20996 RVA: 0x00038D23 File Offset: 0x00036F23
		internal void method_10()
		{
			GClass1519.smethod_15(null, true);
		}

		// Token: 0x06005205 RID: 20997 RVA: 0x00038D2D File Offset: 0x00036F2D
		internal void method_11()
		{
			GClass1519.smethod_15(GClass1486.gclass1494_17, true);
		}

		// Token: 0x04003E72 RID: 15986
		public static readonly GClass1519.GClass1520 Instance = new GClass1519.GClass1520();

		// Token: 0x04003E73 RID: 15987
		public static Action<GClass1538> action;

		// Token: 0x04003E74 RID: 15988
		public static Predicate<GClass1538> predicate;

		// Token: 0x04003E75 RID: 15989
		public static Action action2;

		// Token: 0x04003E76 RID: 15990
		public static Action action3;

		// Token: 0x04003E77 RID: 15991
		public static Action action4;

		// Token: 0x04003E78 RID: 15992
		public static GDelegate130 voidDelegate;

		// Token: 0x04003E79 RID: 15993
		public static Action<GClass1531> action5;

		// Token: 0x04003E7A RID: 15994
		public static Action<GClass1537> action6;

		// Token: 0x04003E7B RID: 15995
		public static Action action7;

		// Token: 0x04003E7C RID: 15996
		public static Action action8;

		// Token: 0x04003E7D RID: 15997
		public static Action action9;

		// Token: 0x04003E7E RID: 15998
		public static Action<GClass1537> action10;

		// Token: 0x04003E7F RID: 15999
		public static Action action11;

		// Token: 0x04003E80 RID: 16000
		public static Action<GClass1537> action12;

		// Token: 0x04003E81 RID: 16001
		public static Action action13;

		// Token: 0x04003E82 RID: 16002
		public static Action<GClass1537> action14;

		// Token: 0x04003E83 RID: 16003
		public static Action action15;

		// Token: 0x04003E84 RID: 16004
		public static GDelegate130 voidDelegate2;

		// Token: 0x04003E85 RID: 16005
		public static GDelegate130 voidDelegate3;

		// Token: 0x04003E86 RID: 16006
		public static GDelegate130 voidDelegate4;
	}

	// Token: 0x02000B9D RID: 2973
	public sealed class GClass1521
	{
		// Token: 0x04003E89 RID: 16009
		public string string_0;
	}

	// Token: 0x02000B9E RID: 2974
	public sealed class GClass1522
	{
		// Token: 0x0600520C RID: 21004 RVA: 0x00038D6B File Offset: 0x00036F6B
		internal void Play()
		{
			this.gclass1538_0.Play(true, false);
		}

		// Token: 0x04003E8A RID: 16010
		public GClass1538 gclass1538_0;
	}

	// Token: 0x02000B9F RID: 2975
	public sealed class GClass1523
	{
		// Token: 0x0600520E RID: 21006 RVA: 0x00038D7A File Offset: 0x00036F7A
		internal void Play()
		{
			this.gclass1538_0.Play(true, false);
		}

		// Token: 0x04003E8B RID: 16011
		public GClass1538 gclass1538_0;
	}

	// Token: 0x02000BA0 RID: 2976
	public sealed class GClass1524
	{
		// Token: 0x06005210 RID: 21008 RVA: 0x00038D89 File Offset: 0x00036F89
		internal void Play()
		{
			this.gclass1538_0.Play(true, false);
		}

		// Token: 0x04003E8C RID: 16012
		public GClass1538 gclass1538_0;
	}

	// Token: 0x02000BA1 RID: 2977
	public sealed class GClass1525
	{
		// Token: 0x06005212 RID: 21010 RVA: 0x00038D98 File Offset: 0x00036F98
		internal void method_0()
		{
			GClass1538 gclass = this.gclass1538_0;
			if (gclass == null)
			{
				return;
			}
			gclass.method_11(true);
		}

		// Token: 0x04003E8D RID: 16013
		public GClass1538 gclass1538_0;
	}

	// Token: 0x02000BA2 RID: 2978
	public sealed class GClass1526
	{
		// Token: 0x06005214 RID: 21012 RVA: 0x00038DAB File Offset: 0x00036FAB
		internal void Apply()
		{
			GClass1627.BASS_ChannelSetAttribute(GClass1519.int_1, (GEnum280)3, this.nullable_0.Value);
			GClass1627.BASS_ChannelSetAttribute(GClass1519.int_2, (GEnum280)3, this.nullable_0.Value);
		}

		// Token: 0x04003E8E RID: 16014
		public float? nullable_0;
	}

	// Token: 0x02000BA3 RID: 2979
	public sealed class GClass1527
	{
		// Token: 0x06005216 RID: 21014 RVA: 0x00038DDB File Offset: 0x00036FDB
		internal void Play()
		{
			this.gclass1538_0.Play(true, false);
		}

		// Token: 0x04003E8F RID: 16015
		public GClass1538 gclass1538_0;
	}

	// Token: 0x02000BA4 RID: 2980
	public sealed class GClass1528
	{
		// Token: 0x06005218 RID: 21016 RVA: 0x00038DEA File Offset: 0x00036FEA
		internal void Play()
		{
			this.gclass1538_0.Play(true, false);
		}

		// Token: 0x04003E90 RID: 16016
		public GClass1538 gclass1538_0;
	}

	// Token: 0x02000BA5 RID: 2981
	public sealed class GClass1529
	{
		// Token: 0x0600521A RID: 21018 RVA: 0x00038DF9 File Offset: 0x00036FF9
		internal bool method_0(GClass1539 gclass1539_0)
		{
			return gclass1539_0.method_0() && gclass1539_0.double_1 < (double)this.int_0;
		}

		// Token: 0x04003E91 RID: 16017
		public int int_0;
	}

	// Token: 0x02000BA6 RID: 2982
	// (Invoke) Token: 0x0600521D RID: 21021
	public delegate void GDelegate125(GClass1539 gclass1539_0);

	// Token: 0x02000BA7 RID: 2983
	public sealed class GClass1530
	{
		// Token: 0x04003E92 RID: 16018
		public int int_0;
	}

	// Token: 0x02000BA8 RID: 2984
	[CompilerGenerated]
	private static class <>O
	{
		// Token: 0x04003E93 RID: 16019
		public static GDelegate130 <0>__CheckDeviceChanges;

		// Token: 0x04003E94 RID: 16020
		public static EventHandler <1>__OnVolumeChanged;

		// Token: 0x04003E95 RID: 16021
		public static EventHandler <2>__OnMusicVolumeChanged;
	}
}
