using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

// Token: 0x020008B9 RID: 2233
public sealed class GClass582 : GClass562
{
	// Token: 0x06003FF4 RID: 16372 RVA: 0x0019C968 File Offset: 0x0019AB68
	private void method_0()
	{
		GClass582.GClass1223 state = new GClass582.GClass1223();
		state.gclass582_0 = this;
		this.gclass1367_0.SetText(GClass1311.smethod_0(GEnum116.Options_Options));
		this.gclass1367_1.SetText(GClass1311.smethod_0(GEnum116.Options_HeaderBlurb));
		this.gclass1416_0.method_25(GClass1311.smethod_0(GEnum116.SongSelection_TypeToBegin));
		GClass1215 gclass;
		if (this.bool_2)
		{
			gclass = new GClass1215(GEnum116.Options_General, GEnum265.gear);
			gclass.SetChildren(new GClass1214[]
			{
				this.method_40()
			});
			this.method_16(gclass);
			this.gclass1416_0.SetEnabled(false);
			if (this.gclass1218_0 != null)
			{
				this.gclass1218_0.method_19();
			}
			return;
		}
		this.gclass1416_0.SetEnabled(true);
		gclass = new GClass1215(GEnum116.Options_General, GEnum265.gear);
		GClass1215 gclass2 = gclass;
		GClass1208[] array = new GClass1208[2];
		array[0] = this.method_40();
		GClass1208[] array2 = array;
		GClass1214 gclass3 = new GClass1214(GEnum116.Options_Graphics_Language, null);
		gclass3.method_8(true);
		gclass3.SetChildren(new GClass1208[]
		{
			new GClass1211<string>(GEnum116.Options_Graphics_SelectLanguage, new GClass1205[]
			{
				new GClass1205("English", "en"),
				new GClass1205("中文(简体)", "zh-CHS"),
				new GClass1205("中文(繁體)", "zh-CHT"),
				new GClass1205("日本語", "ja"),
				new GClass1205("한국어", "ko"),
				new GClass1205("Česky", "cs"),
				new GClass1205("Dansk", "da"),
				new GClass1205("Deutsch", "de"),
				new GClass1205("Esperanto", "eo"),
				new GClass1205("Español", "es"),
				new GClass1205("Français", "fr"),
				new GClass1205("Български", "bg"),
				new GClass1205("Ελληνικά", "el"),
				new GClass1205("Suomi", "fi"),
				new GClass1205("עברית", "he"),
				new GClass1205("Hrvatski", "hr"),
				new GClass1205("Bahasa Indonesia", "id"),
				new GClass1205("Italiano", "it"),
				new GClass1205("Magyar", "hu"),
				new GClass1205("Mongɣol kele", "mn"),
				new GClass1205("Bahasa Malaysia", "ms-MY"),
				new GClass1205("Nederlands", "nl"),
				new GClass1205("Norsk", "no"),
				new GClass1205("latviešu valoda", "lv"),
				new GClass1205("Polski", "pl"),
				new GClass1205("Português (Brasil)", "br"),
				new GClass1205("Português (Portugal)", "pt"),
				new GClass1205("Română (Romanian)", "ro"),
				new GClass1205("Русский", "ru"),
				new GClass1205("Slovenčina", "sk"),
				new GClass1205("Slovenščina", "sl"),
				new GClass1205("Svenska", "sv"),
				new GClass1205("ภาษาไทย", "th"),
				new GClass1205("Türkçe", "tr"),
				new GClass1205("Tiếng Việt", "vi-VN"),
				new GClass1205("Українська", "uk-UA")
			}, GClass1486.gclass1494_1, null)
			{
				bool_2 = true
			},
			new GClass1210(GEnum116.Option_Graphics_ShowUnicode, GClass1486.gclass1491_103, null),
			new GClass1210(GEnum116.Options_Language_Font_Override, GClass1486.gclass1491_137, null)
		});
		array2[1] = gclass3;
		gclass2.SetChildren(array2);
		this.method_16(gclass);
		GClass1217 gclass4 = new GClass1217(GEnum116.Options_Graphics_LetterboxPositionX, GClass1486.gclass1493_23, "%", false, 0f)
		{
			bool_1 = !GClass1486.gclass1491_142.method_0()
		};
		GClass1217 gclass5 = new GClass1217(GEnum116.Options_Graphics_LetterboxPositionY, GClass1486.gclass1493_24, "%", false, 0f)
		{
			bool_1 = !GClass1486.gclass1491_142.method_0()
		};
		string[] collection = new string[]
		{
			"letterboxing",
			"offset"
		};
		gclass4.list_0.AddRange(collection);
		gclass5.list_0.AddRange(collection);
		state.gclass1208_0 = new GClass1208[]
		{
			gclass4,
			gclass5
		};
		GEnum116 genum116_ = GEnum116.Options_CompatibilityModeWarning;
		if (NewGLControl.smethod_2())
		{
			genum116_ = ((!NewGLControl.smethod_6()) ? GEnum116.Options_CompatibilityModeForcedWarning : GEnum116.Options_CompatibilityModeForcedOptimusWarning);
		}
		gclass = new GClass1215(GEnum116.Options_TabGraphics, GEnum265.desktop);
		GClass1215 gclass6 = gclass;
		GClass1214[] array3 = new GClass1214[5];
		gclass3 = new GClass1214(GEnum116.Options_Graphics_Renderer, null);
		GClass1208 gclass7 = gclass3;
		GClass1208[] array4 = new GClass1208[8];
		GClass1211<GEnum209> gclass8 = new GClass1211<GEnum209>(GEnum116.Options_Graphics_FrameLimiter, GClass582.smethod_3(), GClass1486.gclass1494_29, null);
		gclass8.method_8(true);
		array4[0] = gclass8;
		GClass1212 gclass9 = new GClass1212("Using unlimited frame limiter can lead to stutters. \"Optimal\" is recommended.", null);
		gclass9.method_17(new GStruct88(byte.MaxValue, 198, 23));
		gclass9.bool_1 = !this.method_9();
		GClass1212 gclass10 = gclass9;
		this.gclass1212_2 = gclass9;
		array4[1] = gclass10;
		GClass1211<GEnum210> gclass11 = new GClass1211<GEnum210>("Frame rate outside gameplay", GClass582.smethod_2(), GClass1486.gclass1494_30, null);
		gclass11.method_8(true);
		array4[2] = gclass11;
		array4[3] = new GClass1210(GEnum116.Options_Graphics_FpsCounter, GClass1486.gclass1491_73, null);
		GClass1210 gclass12 = new GClass1210(GEnum116.Options_CompatibilityMode, GClass1486.gclass1491_144, new EventHandler(GClass582.GClass1224.instance.method_2));
		gclass12.method_20(!NewGLControl.smethod_2() || (NewGLControl.smethod_2() && NewGLControl.smethod_6()));
		GClass1210 gclass13 = gclass12;
		this.gclass1210_2 = gclass12;
		array4[4] = gclass13;
		GClass1212 gclass14 = new GClass1212(GClass1311.smethod_0(genum116_), null);
		gclass14.method_17(new GStruct88(byte.MaxValue, 198, 23));
		gclass14.bool_1 = !NewGLControl.smethod_4();
		array4[5] = gclass14;
		array4[6] = new GClass1210(GEnum116.Options_ReduceDroppedFrames, GClass1486.gclass1491_132, null);
		array4[7] = new GClass1210(GEnum116.Options_DetectPerformanceIssues, GClass1486.gclass1491_131, null);
		gclass7.SetChildren(array4);
		array3[0] = gclass3;
		gclass3 = new GClass1214(GEnum116.Options_Graphics_ScreenResolution, null);
		gclass3.method_8(true);
		GClass1214 gclass15 = gclass3;
		GClass1208[] array5 = new GClass1208[8];
		array5[0] = (this.gclass1211_0 = new GClass1211<string>(GEnum116.Options_Graphics_SelectResolution, null, null, delegate(object sender, EventArgs e)
		{
			string text = sender as string;
			if (text != null && !(text == GClass1311.smethod_0(GEnum116.Options_Graphics_CustomResolution)))
			{
				string[] array22 = text.Split(new char[]
				{
					'x'
				});
				int value = int.Parse(array22[0]);
				int value2 = int.Parse(array22[1]);
				GClass1187.smethod_22(new int?(value), new int?(value2), true, false);
				return;
			}
			GClass582.smethod_8(this.gclass1211_0.gclass1376_0);
		}));
		array5[1] = (this.gclass1210_0 = new GClass1210(GEnum116.Options_Graphics_Fullscreen, GClass1486.gclass1491_124, null));
		GClass1208[] array6 = array5;
		GClass1212 gclass16 = new GClass1212(GClass1311.smethod_0(GEnum116.Options_FullscreenLatencyWarning), null);
		gclass16.method_17(new GStruct88(byte.MaxValue, 198, 23));
		gclass16.bool_1 = !this.method_23();
		gclass10 = gclass16;
		this.gclass1212_1 = gclass16;
		array6[2] = gclass10;
		array6[3] = new GClass1210("Minimise on alt-tab during fullscreen", string.Empty, GClass1486.gclass1491_146, null);
		array6[4] = new GClass1210("Draw the mouse cursor in fullscreen replays", "For when Windows shows no cursor over fullscreen osu!.", GClass1486.gclass1491_147, null);
		array6[5] = new GClass1210("Render at native resolution", GClass1311.smethod_0(GEnum116.Options_Graphics_Letterboxing_Tooltip), GClass1486.gclass1491_142, delegate(object sender, EventArgs e)
		{
			state.gclass582_0.method_13(state.gclass1208_0, !GClass1486.gclass1491_142.method_0());
		});
		array6[6] = gclass4;
		array6[7] = gclass5;
		gclass15.SetChildren(array6);
		array3[1] = gclass3;
		gclass3 = new GClass1214(GEnum116.Options_Graphics_Detail, null);
		GClass1214 gclass17 = gclass3;
		GClass1208[] array7 = new GClass1208[10];
		array7[0] = new GClass1210(GEnum116.Options_Graphics_Snaking, GClass1486.gclass1491_106, null);
		array7[1] = new GClass1210("Snaking out sliders", "Slider bodies shrink behind the ball.", GClass1486.gclass1491_107, null);
		array7[2] = new GClass1210("High quality sliders", "Snaking sliders grow smoothly at any frame rate instead of 60 times a second. Uses more of the graphics card.", GClass1486.gclass1491_108, null);
		array7[3] = new GClass1210(GEnum116.Options_Graphics_Video, GClass1486.gclass1491_116, null);
		array7[4] = new GClass1210(GEnum116.Options_Graphics_Storyboards, GClass1486.gclass1491_101, null);
		array7[5] = new GClass1210(GEnum116.Options_Graphics_Combo, GClass1486.gclass1491_58, null);
		array7[6] = new GClass1210(GEnum116.Options_Graphics_HitLighting, GClass1486.gclass1491_75, null);
		GClass1208[] array8 = array7;
		GClass1210 gclass18 = new GClass1210(GEnum116.Options_Graphics_Shader, GClass1486.gclass1491_49, null);
		gclass18.method_20(GClass1398.smethod_0());
		array8[7] = gclass18;
		GClass1210 gclass19 = new GClass1210(GEnum116.Options_Graphics_Softening, GClass1486.gclass1491_50, null);
		gclass19.method_20(GClass1398.smethod_0());
		array8[8] = gclass19;
		array8[9] = new GClass1211<GEnum228>(GEnum116.Options_Graphics_Screenshot, new GClass1205[]
		{
			new GClass1205(GClass1311.smethod_0(GEnum116.Options_Graphics_Screenshot1), GEnum228.Png),
			new GClass1205(GClass1311.smethod_0(GEnum116.Options_Graphics_Screenshot2), GEnum228.Jpg)
		}, GClass1486.gclass1494_10, null);
		gclass17.SetChildren(array8);
		array3[2] = gclass3;
		gclass3 = new GClass1214(GEnum116.Options_Graphics_Menu, null);
		GClass1208 gclass20 = gclass3;
		GClass1208[] array9 = new GClass1208[6];
		array9[0] = new GClass1210(GEnum116.Options_Menu_Snow, GClass1486.gclass1491_127, null);
		array9[1] = new GClass1210(GEnum116.Options_Menu_Parallax, GClass1486.gclass1491_102, null);
		array9[2] = new GClass1210(GEnum116.Options_Menu_ShowTips, GClass1486.gclass1491_136, null);
		array9[3] = new GClass1210(GEnum116.Options_Menu_Voice, GClass1486.gclass1491_139, null);
		array9[4] = new GClass1210(GEnum116.Options_Menu_Music, GClass1486.gclass1491_138, null);
		array9[5] = new GClass1211<GEnum212>(GEnum116.Options_SeasonalMenuBackgrounds, new GClass1205[]
		{
			new GClass1205(GClass1311.smethod_0(GEnum116.Options_Seasonal1), GEnum212.Sometimes),
			new GClass1205(GClass1311.smethod_0(GEnum116.Options_Seasonal2), GEnum212.Never),
			new GClass1205(GClass1311.smethod_0(GEnum116.Options_Seasonal3), GEnum212.Always)
		}, GClass1486.gclass1494_9, delegate(object sender, EventArgs e)
		{
			GClass1187.gclass584_0.method_4();
		});
		gclass20.SetChildren(array9);
		array3[3] = gclass3;
		gclass3 = new GClass1214(GEnum116.Options_SongSelect, null);
		gclass3.SetChildren(new GClass1208[]
		{
			new GClass1210(GEnum116.Options_SongSelect_Thumbnails, GClass1486.gclass1491_129, null)
		});
		array3[4] = gclass3;
		gclass6.SetChildren(array3);
		this.method_16(gclass);
		if (NewGLControl.smethod_4())
		{
			this.gclass1210_2.gclass1352_0.method_6(true);
		}
		GClass582.smethod_8(this.gclass1211_0.gclass1376_0);
		gclass = new GClass1215(GEnum116.Options_TabGameplay, GEnum265.circle_o);
		GClass1215 gclass21 = gclass;
		GClass1214[] array10 = new GClass1214[2];
		gclass3 = new GClass1214(GEnum116.Options_General, null);
		gclass3.SetChildren(new GClass1208[]
		{
			new GClass1217(GEnum116.FunSpoiler_BackgroundDim, GClass1486.gclass1493_5, "%", true, 0f),
			new GClass1210(GEnum116.Options_HateFun, GClass1486.gclass1491_119, null),
			new GClass1210("Show leaderboard during gameplay", "Affects both solo and multiplayer.", GClass1486.gclass1491_98, null),
			new GClass1211<GEnum198>(GEnum116.Options_Graphics_Progress, new GClass1205[]
			{
				new GClass1205(GClass1311.smethod_0(GEnum116.Options_Graphics_Progress1), GEnum198.Pie),
				new GClass1205(GClass1311.smethod_0(GEnum116.Options_Graphics_Progress2), GEnum198.TopRight),
				new GClass1205(GClass1311.smethod_0(GEnum116.Options_Graphics_Progress3), GEnum198.BottomRight),
				new GClass1205(GClass1311.smethod_0(GEnum116.Options_Graphics_Progress4), GEnum198.Bottom)
			}, GClass1486.gclass1494_0, null),
			new GClass1211<GEnum163>(GEnum116.Options_TabSkin_ScoreMeter, new GClass1205[]
			{
				new GClass1205(GClass1311.smethod_0(GEnum116.Options_Graphics_Meter0), GEnum163.None),
				new GClass1205(GClass1311.smethod_0(GEnum116.General_Colour), GEnum163.Colour),
				new GClass1205(GClass1311.smethod_0(GEnum116.Options_Graphics_Meter2), GEnum163.Error)
			}, GClass1486.gclass1494_13, null),
			new GClass1217(GEnum116.Options_ScoreMeterScale, GClass1486.gclass1492_5, "x", true, 0f),
			new GClass1210(GEnum116.Options_KeyOverlay, GClass1486.gclass1491_79, null),
			new GClass1210(GEnum116.Options_Gameplay_Hidden_Approach, GClass1486.gclass1491_140, null),
			new GClass1210("Hide approach circles", "Circles and spinners show no approach circle.", GClass1486.gclass1491_48, null),
			new GClass1210(GEnum116.Options_ScaleManiaSpeedWithBPM, GClass1486.gclass1491_122, null),
			new GClass1210(GEnum116.Options_UsePerBeatmapManiaSpeed, GClass1486.gclass1491_121, null),
			new GClass1210("Disable kiai effects", "No star fountain, flashes or circles pulsing on the beat during kiai time.", GClass1486.gclass1491_40, null),
			new GClass1210("Ignore beatmap countdown", "Leave out the \"3, 2, 1, Go!\" before the first note.", GClass1486.gclass1491_41, null),
			new GClass1210("Skippable breaks", "Show the skip button in breaks. The Skip key skips them too.", GClass1486.gclass1491_42, null),
			new GClass1210("Change offset and scroll speed any time", "The local offset keys (+/-) and mania's scroll speed keys work during the whole play, not only near its start and in breaks.", GClass1486.gclass1491_43, null)
		});
		array10[0] = gclass3;
		gclass3 = new GClass1214(GEnum116.Options_SongSelect, new string[]
		{
			"difficulty"
		});
		gclass3.SetChildren(new GClass1208[]
		{
			new GClass1217(GEnum116.Options_Gameplay_MinimumStars, GClass1486.gclass1492_6, " " + GClass1311.smethod_0(GEnum116.Options_Gameplay_Stars), false, 0f),
			state.gclass1217_0 = new GClass1217(GEnum116.Options_Gameplay_MaximumStars, GClass1486.gclass1492_7, null, false, 0f),
			new GClass1210("Music follows speed mods", "In song select, play the music at the speed (and pitch) of Double Time, Nightcore, Half Time or a custom rate.", GClass1486.gclass1491_5, null)
		});
		array10[1] = (this.gclass1214_0 = gclass3);
		gclass21.SetChildren(array10);
		this.method_16(gclass);
		if (state.gclass1217_0 != null)
		{
			GClass1401 gclass1401_ = state.gclass1217_0.gclass1401_0;
			gclass1401_.gdelegate116_0 = (GClass1401.GDelegate116)Delegate.Combine(gclass1401_.gdelegate116_0, new GClass1401.GDelegate116(state.method_0));
			state.gclass1217_0.gclass1401_0.gdelegate116_0(false);
		}
		gclass = new GClass1215(GEnum116.Options_TabAudio, GEnum265.volume_off);
		GClass1215 gclass22 = gclass;
		GClass1214[] array11 = new GClass1214[3];
		gclass3 = new GClass1214(GEnum116.Options_Audio_Device, null);
		gclass3.SetChildren(new GClass1208[]
		{
			this.gclass1211_1 = new GClass1211<string>(GEnum116.Options_Audio_AudioDevice, null, GClass1486.gclass1494_17, null),
			new GClass1210("Low latency audio", "Plays sound with less delay (WASAPI), with osu!lazer's audio engine. Applies after a restart. Your offset may need adjusting. Not used in compatibility mode.", GClass1486.gclass1491_134, null),
			new GClass1210("Audio compatibility mode", "Use legacy audio engine (higher latency but more compatible)", GClass1486.gclass1491_133, null)
		});
		array11[0] = gclass3;
		gclass3 = new GClass1214(GEnum116.Options_Audio_Volume, null);
		string[] array12 = new string[]
		{
			GClass1311.smethod_0(GEnum116.Options_Audio_Master),
			GClass1311.smethod_0(GEnum116.Options_Audio_Music),
			GClass1311.smethod_0(GEnum116.Options_Audio_Effect),
			"Hitsound:"
		};
		float num = GClass1217.smethod_0(array12);
		gclass3.SetChildren(new GClass1208[]
		{
			new GClass1217(GEnum116.Options_Audio_Master, GClass1519.gclass1493_3, "%", true, num),
			new GClass1217(GEnum116.Options_Audio_Music, GClass1519.gclass1493_2, "%", true, num),
			new GClass1217(GEnum116.Options_Audio_Effect, GClass1519.gclass1493_0, "%", true, num),
			new GClass1217(array12[3], GClass1519.gclass1493_1, "%", true, num),
			new GClass1210(GEnum116.FunSpoiler_Hitsounds, GClass1486.gclass1491_77, null)
		});
		array11[1] = gclass3;
		gclass3 = new GClass1214(GEnum116.Options_Audio_Offset, null);
		gclass3.method_8(true);
		GClass1208 gclass23 = gclass3;
		GClass1208[] array13 = new GClass1208[2];
		array13[0] = new GClass1217(GEnum116.OptionsOffsetWizard_UniversalOffset, GClass1486.gclass1493_14, "ms", true, 0f);
		array13[1] = (this.gclass1209_0 = new GClass1209(GEnum116.Options_Audio_OffsetWizard, GClass651.gstruct88_3, delegate(object sender, EventArgs e)
		{
			if (GClass1507.smethod_4() != null && GClass1507.smethod_4().list_2 != null && GClass1507.smethod_4().list_2.Count != 0)
			{
				GClass1187.SetMode(GEnum113.OptionsOffsetWizard, false);
				return;
			}
			GClass1233.smethod_1(GClass1311.smethod_0(GEnum116.Options_OffsetWizard_NotTimed), 3000, (GEnum197)0);
		}));
		gclass23.SetChildren(array13);
		array11[2] = gclass3;
		gclass22.SetChildren(array11);
		this.method_16(gclass);
		this.method_2();
		if (!this.bool_0)
		{
			GClass1519.smethod_14(delegate
			{
				this.gclass1211_1.gclass1376_0.method_12();
				this.gclass1211_1.gclass1376_0.method_9(GClass1311.smethod_0(GEnum116.General_Default), string.Empty);
				foreach (GClass1622 gclass36 in GClass1519.list_2)
				{
					if (gclass36.method_1() && gclass36.string_0 != null)
					{
						this.gclass1211_1.gclass1376_0.method_9(gclass36.string_1, gclass36.string_1);
					}
				}
				if (!this.gclass1211_1.gclass1376_0.method_17(GClass1486.gclass1494_17.GetValue(), true))
				{
					this.gclass1211_1.gclass1376_0.method_17(string.Empty, true);
				}
			});
		}
		gclass = new GClass1215(GEnum116.Options_TabSkin, GEnum265.fa_paint_brush);
		GClass1215 gclass24 = gclass;
		GClass1214[] array14 = new GClass1214[1];
		gclass3 = new GClass1214(GEnum116.Options_Skin, null);
		GClass1214 gclass25 = gclass3;
		GClass1208[] array15 = new GClass1208[15];
		array15[0] = new GClass1216();
		array15[1] = (this.gclass1211_2 = new GClass1211<string>(GEnum116.Options_SkinSelect, null, GClass1486.gclass1494_22, new EventHandler(GClass582.GClass1224.instance.method_3)));
		GClass1208[] array16 = array15;
		GClass1209 gclass26 = new GClass1209(GEnum116.Options_SkinPreview, GClass651.gstruct88_1, new EventHandler(GClass582.GClass1224.instance.method_5));
		gclass26.method_8(true);
		array16[2] = gclass26;
		GClass1209 gclass27 = new GClass1209(GEnum116.Options_OpenSkinFolder, GClass651.gstruct88_3, new EventHandler(GClass582.GClass1224.instance.method_7));
		gclass27.method_8(true);
		array16[3] = gclass27;
		GClass1209 gclass28 = new GClass1209(GEnum116.OptionsSkin_ExportAsOsk, GClass651.gstruct88_3, new EventHandler(GClass582.GClass1224.instance.method_8));
		gclass28.method_8(true);
		array16[4] = gclass28;
		GClass1209 gclass29 = new GClass1209("Edit HUD layout", GClass651.gstruct88_1, delegate(object sender, EventArgs e)
		{
			if (!GClass565.smethod_6())
			{
				GClass1233.smethod_1("Pick a beatmap in song select (Solo), then open the HUD layout editor from there.", 4000, (GEnum197)0);
				return;
			}
			GClass582 gclass582_ = GClass1187.gclass582_0;
			if (gclass582_ == null)
			{
				return;
			}
			gclass582_.method_11(false);
		});
		gclass29.method_8(true);
		array16[5] = gclass29;
		array16[6] = new GClass1210(GEnum116.Options_TabSkin_IgnoreBeatmapSkins, GClass1486.gclass1491_78, null);
		array16[7] = new GClass1210(GEnum116.Options_UseSkinSamples, GClass1486.gclass1491_104, null);
		array16[8] = new GClass1210(GEnum116.Options_UseTaikoSkin, GClass1486.gclass1491_113, null);
		array16[9] = new GClass1210(GEnum116.Options_UseSkinCursor, GClass1486.gclass1491_112, null);
		array16[10] = new GClass1217(GEnum116.Options_CursorSize, GClass1486.gclass1492_1, "x", true, 0f);
		array16[11] = new GClass1210(GEnum116.Options_AutomaticCursorSizing, GClass1486.gclass1491_115, null);
		array16[12] = new GClass1210(GEnum116.Options_ComboColourSliderBall, GClass1486.gclass1491_53, null);
		array16[13] = new GClass1210("Instant fade", "Hit circles disappear the moment they are hit, instead of expanding and fading out.", GClass1486.gclass1491_39, null);
		array16[14] = new GClass1210("Cursor trail", "The cursor leaves a trail behind it.", GClass1486.gclass1491_44, null);
		gclass25.SetChildren(array16);
		array14[0] = (this.gclass1214_1 = gclass3);
		gclass24.SetChildren(array14);
		this.method_16(gclass);
		this.method_1();
		if (!this.bool_0)
		{
			GClass651.smethod_3(delegate
			{
				if (this.gclass1211_2 != null)
				{
					List<GClass1205> list2 = new List<GClass1205>();
					foreach (string object_ in GClass651.list_0)
					{
						list2.Add(new GClass1205(object_, object_));
					}
					this.gclass1211_2.gclass1376_0.method_12();
					foreach (GClass1205 gclass1205_ in list2)
					{
						this.gclass1211_2.gclass1376_0.method_8(gclass1205_);
					}
					if (!this.gclass1211_2.gclass1376_0.method_17(GClass1486.gclass1494_22.GetValue(), true))
					{
						this.gclass1211_2.gclass1376_0.method_17("Default", true);
					}
				}
			});
		}
		gclass = new GClass1215(GEnum116.Options_TabInput, GEnum265.gamepad);
		GClass1215 gclass30 = gclass;
		GClass1214[] array17 = new GClass1214[3];
		gclass3 = new GClass1214(GEnum116.Options_Input_Mouse, null);
		gclass3.SetChildren(new GClass1208[]
		{
			new GClass1217(GEnum116.Options_Input_MouseSensitivity, GClass1486.gclass1492_4, "x", false, 0f),
			this.gclass1210_1 = new GClass1210(GEnum116.Options_Input_RawInput, GClass1486.gclass1491_135, null),
			new GClass1210(GEnum116.Options_Input_AbsoluteToOsuWindow, GClass1486.gclass1491_141, null),
			new GClass1211<GEnum208>(GEnum116.Options_Input_ConfineMouse, new GClass1205[]
			{
				new GClass1205(GClass1311.smethod_0(GEnum116.General_Never), GEnum208.Never),
				new GClass1205(GClass1311.smethod_0(GEnum116.Options_Input_ConfineMouse_Fullscreen), GEnum208.Fullscreen),
				new GClass1205(GClass1311.smethod_0(GEnum116.General_Always), GEnum208.Always)
			}, GClass1486.gclass1494_25, null),
			new GClass1210(GEnum116.Options_Input_DisableWheel, GClass1486.gclass1491_89, null),
			new GClass1210(GEnum116.Options_Input_DisableButtons, GClass1486.gclass1491_88, null),
			new GClass1210(GEnum116.Options_Input_CursorRipples, GClass1486.gclass1491_70, null)
		});
		array17[0] = gclass3;
		gclass3 = new GClass1214(GEnum116.Options_Input_Keyboard, null);
		gclass3.SetChildren(new GClass1208[]
		{
			new GClass1209(GEnum116.Options_Input_KeyBindings, GClass651.gstruct88_3, delegate(object sender, EventArgs e)
			{
				GClass556 gclass36 = new GClass556();
				gclass36.method_2(new EventHandler(state.method_1));
				state.gclass582_0.gclass1416_0.SetEnabled(false);
				GClass1187.smethod_10(gclass36);
			}),
			new GClass1209(GEnum116.Options_OsuManiaLayout, GClass651.gstruct88_3, new EventHandler(state.method_2))
		});
		array17[1] = gclass3;
		gclass3 = new GClass1214(GEnum116.Options_Input_Other, null);
		gclass3.SetChildren(new GClass1208[]
		{
			new GClass1210(GEnum116.Options_Input_Tablet, GClass1486.gclass1491_109, null),
			new GClass1210(GEnum116.Options_Input_Wii, GClass1486.gclass1491_117, null)
		});
		array17[2] = gclass3;
		gclass30.SetChildren(array17);
		this.method_16(gclass);
		gclass = new GClass1215(GEnum116.Options_Editor, GEnum265.pencil);
		GClass1215 gclass31 = gclass;
		GClass1214[] array18 = new GClass1214[1];
		gclass3 = new GClass1214(GEnum116.Options_General, null);
		gclass3.SetChildren(new GClass1208[]
		{
			new GClass1210(GEnum116.Options_Editor_Video, GClass1486.gclass1491_63, null),
			new GClass1210(GEnum116.Options_Editor_DefaultSkin, GClass1486.gclass1491_65, null),
			new GClass1210(GEnum116.Options_Editor_Snaking_Sliders, GClass1486.gclass1491_66, null),
			new GClass1210(GEnum116.Options_Editor_Hit_Animations, GClass1486.gclass1491_67, null),
			new GClass1210(GEnum116.Options_Editor_Follow_Points, GClass1486.gclass1491_68, null),
			new GClass1210(GEnum116.Options_Editor_Stacking, GClass1486.gclass1491_69, null)
		});
		array18[0] = gclass3;
		gclass31.SetChildren(array18);
		this.method_16(gclass);
		gclass = new GClass1215(GEnum116.Options_TabOnline, GEnum265.globe);
		GClass1215 gclass32 = gclass;
		GClass1214[] array19 = new GClass1214[3];
		gclass3 = new GClass1214(GEnum116.Options_Online_Integration, null);
		GClass1205[] ienumerable_ = (from ginterface52_0 in GClass1290.All
		select new GClass1205(ginterface52_0.Name, ginterface52_0.Name)).ToArray<GClass1205>();
		if (GClass516.FullyOffline)
		{
			gclass3.SetChildren(new GClass1208[]
			{
				new GClass1212("Internet is turned off in the launcher: no osu!direct, beatmap mirror, beatmap updates, online rankings or ranks.", null)
			});
			gclass32.SetChildren(new GClass1214[]
			{
				gclass3
			});
			this.method_16(gclass);
		}
		else
		{
			gclass3.SetChildren(new GClass1208[]
			{
				new GClass1211<string>("Beatmap mirror", ienumerable_, GClass1486.gclass1494_2, null),
				new GClass1210("Check for beatmap updates", "In song select, ask the beatmap mirror whether the selected difficulty has a newer version. Only the beatmap's id is sent.", GClass1486.gclass1491_6, null),
				new GClass1210(GEnum116.Options_Online_AutomaticDownload, GClass1486.gclass1491_3, null),
				new GClass1210(GEnum116.Options_Online_AutomaticDownloadNoVideo, GClass1486.gclass1491_4, null)
			});
			array19[0] = gclass3;
			array19[1] = this.method_4();
			array19[2] = this.method_5();
			gclass32.SetChildren(array19);
			this.method_16(gclass);
		}
		List<GClass1208> list = new List<GClass1208>();
		foreach (object obj in GClass1486.list_0)
		{
			GClass1491 gclass33 = obj as GClass1491;
			if (gclass33 != null)
			{
				list.Add(new GClass1210(gclass33.GetConfigurationKey(), string.Empty, gclass33, null));
			}
		}
		gclass = new GClass1215(GEnum116.Options_TabMaintenance, GEnum265.wrench);
		gclass.method_8(true);
		GClass1215 gclass34 = gclass;
		GClass1214[] array20 = new GClass1214[1];
		gclass3 = new GClass1214(GEnum116.Options_General, null);
		GClass1208 gclass35 = gclass3;
		GClass1208[] array21 = new GClass1208[4];
		array21[0] = new GClass1209(GEnum116.Options_OpenOsuFolder, GClass651.gstruct88_3, new EventHandler(this.OpenGameFolder));
		array21[1] = new GClass1209(GEnum116.Options_DeleteAllUnrankedMaps, GClass651.gstruct88_3, delegate(object sender, EventArgs e)
		{
			GClass582.GClass1222 gclass36 = new GClass582.GClass1222();
			gclass36.list_0 = GClass1507.list_0.FindAll(new Predicate<GClass1051>(GClass582.GClass1224.instance.method_9));
			GClass1187.smethod_10(new GClass554(string.Format(GClass1311.smethod_0(GEnum116.Options_DeleteWarning), gclass36.list_0.Count), new EventHandler(gclass36.method_0), null, true));
		});
		array21[2] = new GClass1209(GEnum116.Options_ForceFolderPermissions, GClass651.gstruct88_3, new EventHandler(this.method_7));
		array21[3] = new GClass1209(GEnum116.Options_MarkMapsPlayed, GClass651.gstruct88_3, new EventHandler(this.method_6));
		gclass35.SetChildren(array21);
		array20[0] = gclass3;
		gclass34.SetChildren(array20);
		this.method_16(gclass);
		this.method_16(new GClass1219(GClass526.smethod_0()));
		this.method_3();
		if (!this.bool_0)
		{
			GClass1187.smethod_55(delegate
			{
				this.gclass1209_0.method_18(GClass1187.genum113_1 == GEnum113.Menu);
				if (GClass1187.genum113_1 - GEnum113.MatchSetup <= 1)
				{
					this.gclass1210_2.method_20(false);
				}
				else
				{
					this.gclass1210_2.method_20(!NewGLControl.smethod_2() || (NewGLControl.smethod_2() && NewGLControl.smethod_6()));
				}
				this.method_14();
			});
		}
		for (int i = this.gclass560_0.list_0.Count - 1; i >= 0; i--)
		{
			this.gclass560_0.list_0[i].method_7();
		}
		this.gclass560_0.gclass1405_0.method_7();
		this.gclass560_1.gclass1405_0.method_7();
	}

	// Token: 0x06003FF5 RID: 16373 RVA: 0x0019E060 File Offset: 0x0019C260
	private void method_1()
	{
		if (this.gclass1211_2 == null)
		{
			return;
		}
		List<GClass1205> list = new List<GClass1205>();
		foreach (string object_ in GClass651.list_0)
		{
			list.Add(new GClass1205(object_, object_));
		}
		this.gclass1211_2.gclass1376_0.method_12();
		foreach (GClass1205 gclass1205_ in list)
		{
			this.gclass1211_2.gclass1376_0.method_8(gclass1205_);
		}
		if (!this.gclass1211_2.gclass1376_0.method_17(GClass1486.gclass1494_22.GetValue(), true))
		{
			this.gclass1211_2.gclass1376_0.method_17("Default", true);
		}
	}

	// Token: 0x06003FF6 RID: 16374 RVA: 0x0019E158 File Offset: 0x0019C358
	private void method_2()
	{
		this.gclass1211_1.gclass1376_0.method_12();
		this.gclass1211_1.gclass1376_0.method_9(GClass1311.smethod_0(GEnum116.General_Default), string.Empty);
		foreach (GClass1622 gclass in GClass1519.list_2)
		{
			if (gclass.method_1() && gclass.string_0 != null)
			{
				this.gclass1211_1.gclass1376_0.method_9(gclass.string_1, gclass.string_1);
			}
		}
		if (!this.gclass1211_1.gclass1376_0.method_17(GClass1486.gclass1494_17.GetValue(), true))
		{
			this.gclass1211_1.gclass1376_0.method_17(string.Empty, true);
		}
	}

	// Token: 0x06003FF7 RID: 16375 RVA: 0x0019E238 File Offset: 0x0019C438
	private void method_3()
	{
		this.gclass1209_0.method_18(GClass1187.genum113_1 == GEnum113.Menu);
		if (GClass1187.genum113_1 - GEnum113.MatchSetup <= 1)
		{
			this.gclass1210_2.method_20(false);
		}
		else
		{
			this.gclass1210_2.method_20(!NewGLControl.smethod_2() || (NewGLControl.smethod_2() && NewGLControl.smethod_6()));
		}
		this.method_14();
	}

	// Token: 0x06003FF8 RID: 16376 RVA: 0x0019E29C File Offset: 0x0019C49C
	private GClass1214 method_4()
	{
		GClass1214 gclass = new GClass1214("Online rankings (osu! API)", new string[]
		{
			"leaderboard",
			"ranking",
			"scores",
			"oauth",
			"client",
			"api"
		});
		GClass1218 clientIdInput = new GClass1218("Client ID", false);
		GClass1218 clientSecretInput = new GClass1218("Client secret", true);
		clientIdInput.gclass1414_0.SetText(GClass1297.ClientId);
		GClass1212 statusLabel = new GClass1212(GClass1297.HasKey ? "Connected. Leave the secret empty to keep the stored one." : "Not set up.", null);
		GClass1210 gclass2 = new GClass1210("Use the osu! API", "Online rankings and Import Bancho data. Off keeps the key.", GClass1486.gclass1491_37, null);
		GClass1209 gclass3 = new GClass1209("Disconnect", GStruct88.OrangeRed, delegate(object sender, EventArgs e)
		{
			GClass1297.smethod_5(string.Empty, string.Empty, delegate(bool bool_0, string string_0)
			{
				clientIdInput.gclass1414_0.SetText(string.Empty);
				clientSecretInput.gclass1414_0.SetText(string.Empty);
				statusLabel.method_19("Not set up.");
			});
		});
		GClass1209 gclass4 = new GClass1209("Save and test", GClass651.gstruct88_3, delegate(object sender, EventArgs e)
		{
			statusLabel.method_19("Testing...");
			GClass1297.smethod_5(clientIdInput.gclass1414_0.GetText(), clientSecretInput.gclass1414_0.GetText(), delegate(bool bool_0, string string_0)
			{
				statusLabel.method_19(string_0);
				GClass1233.smethod_4(string_0, bool_0 ? GStruct88.YellowGreen : GStruct88.OrangeRed, 5000, null);
				if (bool_0)
				{
					clientSecretInput.gclass1414_0.SetText(string.Empty);
				}
			});
		});
		GClass1208 gclass5 = gclass;
		GClass1208[] array = new GClass1208[7];
		array[0] = new GClass1212("Shows global leaderboards (and mod rankings). Input your Client ID and Secret from the osu! website. Click here to see how to set it up.", delegate()
		{
			GClass582.smethod_0("osu-api");
		});
		array[1] = gclass2;
		array[2] = clientIdInput;
		array[3] = clientSecretInput;
		array[4] = gclass4;
		array[5] = gclass3;
		array[6] = statusLabel;
		gclass5.SetChildren(array);
		return gclass;
	}

	// Token: 0x06003FF9 RID: 16377 RVA: 0x0019E3FC File Offset: 0x0019C5FC
	private GClass1214 method_5()
	{
		GClass1214 gclass = new GClass1214("Discord bot", new string[]
		{
			"discord",
			"bot",
			"bathbot",
			"rs",
			"recent"
		});
		GClass1218 tokenInput = new GClass1218("Bot token", true);
		GClass1212 statusLabel = new GClass1212(Class124.Status, null);
		Class124.StatusChanged += delegate()
		{
			statusLabel.method_19(Class124.Status);
		};
		GClass1209 gclass2 = new GClass1209("Save and connect", GClass651.gstruct88_3, delegate(object sender, EventArgs e)
		{
			statusLabel.method_19("Checking...");
			Class124.smethod_1(tokenInput.gclass1414_0.GetText(), delegate(bool bool_0, string string_0)
			{
				statusLabel.method_19(string_0);
				GClass1233.smethod_4(string_0, bool_0 ? GStruct88.YellowGreen : GStruct88.OrangeRed, 5000, null);
				if (bool_0)
				{
					tokenInput.gclass1414_0.SetText(string.Empty);
				}
			});
		});
		GClass1209 gclass3 = new GClass1209("Open the link to add it to your account", GClass651.gstruct88_3, delegate(object sender, EventArgs e)
		{
			string applicationId = Class124.ApplicationId;
			if (applicationId == null)
			{
				GClass1233.smethod_4("Connect the bot first.", GStruct88.OrangeRed, 4000, null);
				return;
			}
			if (!GClass516.smethod_25(applicationId))
			{
				GClass1233.smethod_4("Couldn't open the browser.", GStruct88.OrangeRed, 4000, null);
			}
		});
		GClass1209 gclass4 = new GClass1209("Remove", GStruct88.OrangeRed, delegate(object sender, EventArgs e)
		{
			Class124.smethod_1(string.Empty, delegate(bool bool_0, string string_0)
			{
				statusLabel.method_19(string_0);
			});
		});
		GClass1208 gclass5 = gclass;
		GClass1208[] array = new GClass1208[7];
		array[0] = new GClass1212("Your own Discord bot: show off your plays on Discord with commands such as /rs, /top, and more! Click here to see how to set it up.", delegate()
		{
			GClass582.smethod_0("discord-bot");
		});
		array[1] = new GClass1210("Run the Discord bot", string.Empty, GClass1486.gclass1491_38, null);
		array[2] = tokenInput;
		array[3] = gclass2;
		array[4] = gclass3;
		array[5] = gclass4;
		array[6] = statusLabel;
		gclass5.SetChildren(array);
		return gclass;
	}

	// Token: 0x06003FFA RID: 16378 RVA: 0x0002DB6A File Offset: 0x0002BD6A
	private static void smethod_0(string string_2)
	{
		if (!GClass516.smethod_24(string_2))
		{
			GClass1233.smethod_4("Couldn't open the browser. The guide is at https://nekiosu.nekiak.com/tutorial", GStruct88.OrangeRed, 6000, null);
		}
	}

	// Token: 0x06003FFB RID: 16379 RVA: 0x0002DB89 File Offset: 0x0002BD89
	private void OpenGameFolder(object sender, EventArgs e)
	{
		GClass1187.smethod_51(GClass527.smethod_3());
	}

	// Token: 0x06003FFC RID: 16380 RVA: 0x0019E554 File Offset: 0x0019C754
	private void method_6(object sender, EventArgs e)
	{
		GClass1507.list_0.ForEach(delegate(GClass1051 gclass1051_0)
		{
			gclass1051_0.bool_13 = false;
		});
		GClass1233.smethod_4(GClass1311.smethod_0(GEnum116.Options_MarkMapsPlayed_Success), GStruct88.YellowGreen, 4000, null);
		if (GClass1187.genum113_1 != GEnum113.Menu)
		{
			GClass1187.SetMode(GEnum113.Unknown, false);
		}
	}

	// Token: 0x06003FFD RID: 16381 RVA: 0x0002DB95 File Offset: 0x0002BD95
	private void method_7(object sender, EventArgs e)
	{
		GClass1187.smethod_44(false);
		GClass1233.smethod_4(GClass1311.smethod_0(GEnum116.Options_ForceFolderPermissions_Successful), GStruct88.YellowGreen, 4000, null);
		GClass1187.SetMode(GEnum113.Unknown, false);
	}

	// Token: 0x06003FFE RID: 16382 RVA: 0x0019E5B0 File Offset: 0x0019C7B0
	internal void method_8(bool bool_6)
	{
		if (this.bool_0)
		{
			this.list_0.ForEach(new Action<GClass1208>(GClass582.GClass1224.instance.method_12));
			this.list_0.Clear();
			this.list_2.Clear();
			this.gclass1405_3.method_14(true);
			this.method_0();
			this.method_14();
		}
	}

	// Token: 0x06003FFF RID: 16383 RVA: 0x0002DBBC File Offset: 0x0002BDBC
	internal static IEnumerable<GClass1205> smethod_1()
	{
		return new GClass1205[]
		{
			new GClass1205(GClass1311.smethod_0(GEnum116.Options_ReleaseStrategy_Stable), GEnum118.Stable40),
			new GClass1205(GClass1311.smethod_0(GEnum116.Options_ReleaseStrategy_CuttingEdge), GEnum118.CuttingEdge)
		};
	}

	// Token: 0x06004000 RID: 16384 RVA: 0x0019E610 File Offset: 0x0019C810
	public static IEnumerable<GClass1205> smethod_2()
	{
		return new List<GClass1205>
		{
			new GClass1205("2x refresh rate (default)", GEnum210.Double),
			new GClass1205("4x refresh rate", GEnum210.Quadruple),
			new GClass1205("8x refresh rate", GEnum210.Eightfold),
			new GClass1205("16x refresh rate", GEnum210.Sixteenfold)
		};
	}

	// Token: 0x06004001 RID: 16385 RVA: 0x0019E67C File Offset: 0x0019C87C
	public static IEnumerable<GClass1205> smethod_3()
	{
		List<GClass1205> list = new List<GClass1205>
		{
			new GClass1205(GClass1311.smethod_0(GEnum116.Options_Graphics_FrameLimiter_VSync), GEnum209.VSync),
			new GClass1205("Power Saving", GEnum209.PowerSaving),
			new GClass1205("Optimal", GEnum209.Limit120),
			new GClass1205(GClass1311.smethod_0(GEnum116.Options_Graphics_FrameLimiter_UnlimGreen), GEnum209.Unlimited)
		};
		if (GClass1486.gclass1494_29.GetValue() == GEnum209.Custom)
		{
			list.Add(new GClass1205(string.Format("Custom ({0}fps)", GClass1486.gclass1493_4.method_5()), GEnum209.Custom));
		}
		return list;
	}

	// Token: 0x06004002 RID: 16386 RVA: 0x0019E724 File Offset: 0x0019C924
	internal GClass582(GClass1186 gclass1186_1) : base(gclass1186_1)
	{
		this.gclass1405_2 = new GClass1405(true);
		this.gclass1405_3 = new GClass1405(true);
		this.gclass1405_1 = new GClass1405(true)
		{
			bool_15 = true
		};
		GClass560 gclass = new GClass560(new GStruct83(40, 0, GClass1187.gclass1433_0.method_0(), GClass1187.gclass1433_0.method_1()), GStruct84.Zero, true, 0f, GEnum192.Options);
		gclass.bool_0 = false;
		gclass.bool_2 = false;
		gclass.method_8(true);
		this.gclass560_0 = gclass;
		GClass560 gclass2 = new GClass560(new GStruct83(0, 0, 40, GClass1187.gclass1433_0.method_1()), GStruct84.Zero, true, 0f, GEnum192.Options);
		gclass2.bool_1 = true;
		gclass2.bool_2 = false;
		gclass2.method_8(true);
		this.gclass560_1 = gclass2;
		this.gclass1405_0 = this.gclass560_0.gclass1405_0;
		this.gclass1405_0.bool_1 = false;
		this.gclass1405_3 = this.gclass560_1.gclass1405_0;
		this.gclass1405_3.bool_1 = false;
		this.gclass1405_2.bool_15 = true;
	}

	// Token: 0x06004003 RID: 16387 RVA: 0x0002DBF4 File Offset: 0x0002BDF4
	private bool method_9()
	{
		return GClass1486.gclass1494_29.GetValue() == GEnum209.Unlimited;
	}

	// Token: 0x06004004 RID: 16388 RVA: 0x0002DC03 File Offset: 0x0002BE03
	internal bool method_10()
	{
		return this.bool_1;
	}

	// Token: 0x06004005 RID: 16389 RVA: 0x0019E868 File Offset: 0x0019CA68
	internal void method_11(bool bool_6)
	{
		if (this.bool_1 == bool_6)
		{
			return;
		}
		if (!this.bool_0)
		{
			this.Initialize();
		}
		this.bool_1 = bool_6;
		this.method_18(bool_6);
		if (!this.bool_1)
		{
			if (!GClass1187.smethod_6() && this.gdelegate128_0 != null)
			{
				this.gdelegate128_0(false);
			}
			this.gdelegate128_0 = null;
		}
		if (this.bool_1)
		{
			this.gclass560_0.method_13();
			this.gclass560_1.method_13();
			GClass1187.smethod_77(false, false);
			this.method_14();
		}
	}

	// Token: 0x06004006 RID: 16390 RVA: 0x0019E8F4 File Offset: 0x0019CAF4
	public bool method_12()
	{
		GEnum113 genum113_ = GClass1187.genum113_1;
		switch (genum113_)
		{
		case GEnum113.Menu:
		case GEnum113.SelectEdit:
		case GEnum113.SelectPlay:
			return true;
		case GEnum113.Edit:
		case GEnum113.Exit:
			break;
		case GEnum113.Play:
			return (GClass942.genum148_0 & GEnum148.Autoplay) > GEnum148.None;
		default:
			if (genum113_ - GEnum113.Lobby <= 2)
			{
				return true;
			}
			break;
		}
		return false;
	}

	// Token: 0x06004007 RID: 16391 RVA: 0x0019E940 File Offset: 0x0019CB40
	public override void Initialize()
	{
		if (this.bool_0)
		{
			return;
		}
		this.gclass1416_0 = new GClass1416(18, new GStruct84(0f, 100f), 20, (GEnum270)2);
		this.gclass1416_0.method_3(new GClass1414.GDelegate118(this.method_21));
		this.gclass1416_0.method_23(false);
		this.gclass1416_0.list_0.ForEach(delegate(GClass1360 gclass1360_0)
		{
			gclass1360_0.bool_13 = true;
			gclass1360_0.float_5 = 90f;
		});
		this.gclass1405_0.method_13<GClass1360>(this.gclass1416_0.list_0);
		this.gclass1360_2 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, GStruct84.Zero, 0.95f, true, new GStruct88(8, 8, 8), null);
		this.gclass1360_2.float_3 = 0.7f;
		this.gclass1360_2.float_2 = 1.6f;
		this.gclass1360_2.gstruct84_2 = new GStruct84(274f, 130f);
		this.gclass1360_2.bool_13 = true;
		this.gclass1360_2.float_5 = 90f;
		this.gclass1405_0.method_11(this.gclass1360_2);
		SystemEvents.DisplaySettingsChanged += delegate(object sender, EventArgs e)
		{
			GClass1187.gclass621_0.Schedule(new GDelegate130(this.method_26), false);
		};
		GClass1187.smethod_59(new GDelegate130(this.method_24));
		this.gclass1367_0 = new GClass1367(string.Empty, 20f, new GStruct84(0f, 40f), 1f, true, new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
		this.gclass1367_0.method_62(true);
		this.gclass1367_0.bool_13 = true;
		this.gclass1367_0.float_5 = 90f;
		this.gclass1367_0.genum275_0 = GEnum275.TopCentre;
		this.gclass1367_0.genum196_0 = (GEnum196)7;
		this.gclass1405_0.method_11(this.gclass1367_0);
		this.gclass1367_1 = new GClass1367(string.Empty, 14f, new GStruct84(0f, 60f), 1f, true, GClass651.gstruct88_1);
		this.gclass1367_1.bool_13 = true;
		this.gclass1367_1.method_62(true);
		this.gclass1367_1.float_5 = 90f;
		this.gclass1367_1.genum275_0 = GEnum275.TopCentre;
		this.gclass1367_1.genum196_0 = (GEnum196)7;
		this.gclass1405_0.method_11(this.gclass1367_1);
		this.method_0();
		this.gclass1360_0 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, GStruct84.Zero, 0.95f, true, new GStruct88(8, 8, 8), null);
		this.gclass1360_0.float_3 = 0.7f;
		this.gclass1360_0.float_2 = 1.6f;
		this.gclass1360_0.bool_2 = true;
		this.gclass1360_0.gstruct84_2 = new GStruct84(314f, (float)GClass1187.gclass1433_0.method_1());
		this.gclass1360_0.bool_13 = true;
		this.gclass1360_0.bool_1 = true;
		this.gclass1360_0.method_2(delegate(object sender, EventArgs e)
		{
			GClass1208 gclass6 = this.gclass1360_3.object_0 as GClass1208;
			if (gclass6 != null)
			{
				GClass1357 gclass7 = gclass6.method_12();
				if (gclass7 == null)
				{
					return;
				}
				gclass7.method_0(true);
			}
		});
		this.gclass1405_2.method_11(this.gclass1360_0);
		this.gclass1360_1 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, GStruct84.Zero, 0.951f, true, new GStruct88(8, 8, 8), null);
		this.gclass1360_1.float_3 = 1f;
		this.gclass1360_1.float_2 = 1.6f;
		this.gclass1360_1.bool_13 = true;
		this.gclass1360_1.gstruct84_2 = new GStruct84(140f, (float)GClass1187.gclass1433_0.method_1());
		this.gclass560_1.gclass1405_1.method_11(this.gclass1360_1);
		this.gclass1360_3 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, GStruct84.Zero, 0f, true, new GStruct88(8, 8, 8), null);
		this.gclass1360_3.float_3 = 0.7f;
		this.gclass1360_3.float_2 = 1.6f;
		this.gclass1360_3.gstruct84_2 = new GStruct84(274f, 0f);
		this.gclass560_0.gclass1405_1.method_11(this.gclass1360_3);
		this.gclass560_0.Hide();
		this.gclass560_0.method_18(GStruct182.rectangleF3);
		this.gclass1405_2.method_25(GStruct182.rectangleF3);
		this.method_14();
		this.gclass1405_1.method_13<GClass1360>(new GClass1345(new EventHandler(this.method_22), false, false).list_0);
		this.gclass560_0.method_19(new GStruct84(0f, 200f), 0f);
		GClass1405 gclass = this.gclass560_1.gclass1405_1;
		GClass1405 gclass2 = this.gclass1405_1;
		GClass1405 gclass3 = this.gclass1405_2;
		GClass1405 gclass4 = this.gclass1405_3;
		GClass1405 gclass5 = this.gclass1405_0;
		float num = 0f;
		float num2 = 0f;
		gclass5.float_0 = num;
		float num3 = num2;
		num2 = 0f;
		gclass4.float_0 = num3;
		float num4 = num2;
		num2 = 0f;
		gclass3.float_0 = num4;
		float num5 = num2;
		num2 = 0f;
		gclass2.float_0 = num5;
		gclass.float_0 = num2;
		base.Initialize();
		this.bool_0 = true;
	}

	// Token: 0x06004008 RID: 16392 RVA: 0x0019EE38 File Offset: 0x0019D038
	private void method_13(GClass1208[] gclass1208_0, bool bool_6)
	{
		for (int i = 0; i < gclass1208_0.Length; i++)
		{
			gclass1208_0[i].bool_1 = bool_6;
		}
		this.method_14();
	}

	// Token: 0x06004009 RID: 16393 RVA: 0x0002DC0B File Offset: 0x0002BE0B
	private void method_14()
	{
		this.bool_3 = true;
	}

	// Token: 0x0600400A RID: 16394 RVA: 0x0019EE64 File Offset: 0x0019D064
	protected override void Dispose(bool bool_6)
	{
		if (this.gclass741_0 != null)
		{
			this.gclass741_0.Dispose();
		}
		this.gclass560_0.Dispose();
		this.gclass560_1.Dispose();
		this.gclass1405_2.Dispose();
		this.gclass1405_3.Dispose();
		this.gclass1405_1.Dispose();
		if (this.gclass1416_0 != null)
		{
			this.gclass1416_0.Dispose();
		}
		this.list_0.ForEach(new Action<GClass1208>(GClass582.GClass1224.instance.method_10));
		GClass1187.smethod_60(new GDelegate130(this.method_24));
		base.Dispose(bool_6);
	}

	// Token: 0x0600400B RID: 16395 RVA: 0x0019EF04 File Offset: 0x0019D104
	internal bool method_15(object object_0, GEnum104 genum104_0, bool bool_6)
	{
		if (bool_6)
		{
			if (genum104_0 != GEnum104.Tab)
			{
				if (genum104_0 == GEnum104.Escape)
				{
					if (!this.gclass1416_0.method_27())
					{
						this.gclass1416_0.method_26();
					}
					else if (this.method_10())
					{
						this.method_11(false);
					}
					else if (this.method_17())
					{
						this.method_18(false);
					}
					return true;
				}
			}
			else
			{
				if (this.gclass1218_0 != null && this.gclass1218_1 != null)
				{
					if (this.gclass1218_0.gclass1414_0.textInputControl_0.Focused)
					{
						this.gclass1218_0.method_20();
						this.gclass1218_1.method_19();
					}
					else
					{
						this.gclass1218_1.method_20();
						this.gclass1218_0.method_19();
					}
					return true;
				}
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600400C RID: 16396 RVA: 0x0019EFBC File Offset: 0x0019D1BC
	private void method_16(GClass1208 gclass1208_0)
	{
		this.list_0.Add(gclass1208_0);
		if (gclass1208_0.GetChildren() != null)
		{
			foreach (GClass1208 gclass in gclass1208_0.GetChildren())
			{
				gclass.method_5(new EventHandler(this.method_30));
				this.method_16(gclass);
			}
		}
		GClass1215 gclass2 = gclass1208_0 as GClass1215;
		if (gclass2 != null)
		{
			GClass1227 gclass3 = new GClass1227(gclass2, new EventHandler(this.method_28));
			this.list_2.Add(gclass3);
			this.gclass1405_3.method_13<GClass1360>(gclass3.list_0);
		}
		this.gclass560_0.method_31(gclass1208_0.gclass1405_0);
	}

	// Token: 0x0600400D RID: 16397 RVA: 0x0002DC14 File Offset: 0x0002BE14
	public bool method_17()
	{
		return this.bool_5;
	}

	// Token: 0x0600400E RID: 16398 RVA: 0x0019F07C File Offset: 0x0019D27C
	public void method_18(bool bool_6)
	{
		if (bool_6 == this.bool_5)
		{
			return;
		}
		if (!this.bool_0)
		{
			this.Initialize();
		}
		this.bool_5 = bool_6;
		if (bool_6)
		{
			this.gclass560_0.Show();
			this.method_14();
			if (this.bool_4)
			{
				this.gclass560_0.method_24(-100f, 0.5f);
			}
			this.bool_4 = false;
		}
		else
		{
			this.method_11(false);
		}
		this.gclass1416_0.method_23(bool_6);
	}

	// Token: 0x0600400F RID: 16399 RVA: 0x0019F0F8 File Offset: 0x0019D2F8
	public override void Draw()
	{
		if (this.bool_0)
		{
			if (this.bool_3)
			{
				this.method_27();
			}
			if (this.gclass741_0 != null)
			{
				this.gclass741_0.Draw();
			}
			this.gclass1405_2.method_21();
			this.gclass560_0.method_20();
			this.gclass560_1.method_20();
			this.gclass1405_1.method_21();
			base.Draw();
		}
	}

	// Token: 0x06004010 RID: 16400 RVA: 0x0019F164 File Offset: 0x0019D364
	public override void Update()
	{
		if (!this.bool_0)
		{
			return;
		}
		if (this.gclass741_0 != null)
		{
			this.gclass741_0.Update();
		}
		this.gclass1360_2.float_3 = Math.Min(0.5f, this.gclass560_0.gstruct84_3.Y / this.gclass1360_2.float_5);
		float num = (float)(this.method_17() ? (this.gstruct83_0.Width + 1) : 0);
		if (GClass1187.double_0 < 4.0 && (this.float_0 > 0f || this.float_0 != num))
		{
			float num2 = this.method_17() > false;
			if (this.float_0 != num)
			{
				this.float_0 -= (this.float_0 - num) * 0.1f * (float)GClass1187.double_0;
				this.float_1 -= (this.float_1 - num2) * 0.1f * (float)GClass1187.double_0;
				if (this.float_0 < 1f)
				{
					float num3 = 0f;
					float num4 = 0f;
					this.float_1 = num3;
					this.float_0 = num4;
				}
				this.gclass560_0.method_6(this.float_1);
				this.gclass1405_1.float_0 = this.float_1;
				this.gclass560_1.method_6(this.float_1);
				this.gclass1405_2.float_0 = Math.Min(1f, this.float_1 * 4f);
				this.gclass1405_3.float_0 = Math.Min(1f, this.bool_2 ? 0f : (this.float_1 * 4f));
			}
			GStruct182 gstruct182_ = new GStruct182(40f, 0f, (float)((int)this.float_0), (float)GClass1187.gclass1433_0.method_1());
			this.gclass560_0.method_18(gstruct182_);
			GStruct182 gstruct182_2 = new GStruct182(0f, 0f, (float)((int)this.float_0 + 40), (float)GClass1187.gclass1433_0.method_1());
			this.gclass1405_2.method_25(gstruct182_2);
			if (GClass1187.smethod_70() > 30000)
			{
				this.method_18(false);
			}
			if (GClass1187.bool_4)
			{
				if (GClass1486.gclass1491_135)
				{
					this.gclass1210_1.method_19(string.Format(GClass1311.smethod_0(GEnum116.Options_Input_RawInputPoll), (GClass1340.float_0 > 0.5f) ? Math.Ceiling((double)GClass1340.float_0) : 0.0, (GClass1340.int_1 > 0) ? (GClass1340.int_1.ToString() + "ms") : "-"));
				}
				else
				{
					this.gclass1210_1.method_19(GClass1311.smethod_0(GEnum116.Options_Input_RawInput));
				}
				GClass1212 gclass = this.gclass1212_0;
				if (gclass != null)
				{
					gclass.method_19(GClass1474.smethod_2(true));
				}
			}
			bool flag = false;
			foreach (GClass1208 gclass2 in this.list_0)
			{
				if (!gclass2.gclass1405_0.bool_0 && new GStruct182(this.float_2 * GClass1187.gclass1433_0.method_2(), (gclass2.gclass1405_0.gstruct84_2.Y - gclass2.gclass1405_0.gstruct84_1.Y - 5f) * GClass1187.gclass1433_0.method_2(), (274f - this.float_2) * GClass1187.gclass1433_0.method_2(), (gclass2.method_1().Y + 10f) * GClass1187.gclass1433_0.method_2()).method_7(GClass1340.smethod_16()))
				{
					if (!(gclass2 is GClass1215) && !(gclass2 is GClass1214))
					{
						flag = true;
						this.gclass1360_0.string_0 = gclass2.method_14();
						if (this.gclass1360_3.object_0 != gclass2)
						{
							GClass1519.smethod_19(null, "click-short", 1f, false);
							this.gclass1360_3.object_0 = gclass2;
							this.gclass1360_3.list_0.Clear();
							this.gclass1360_3.FadeIn(100, (GEnum264)0, 0);
							this.gclass1360_3.method_18(new GStruct84(0f, gclass2.gclass1405_0.gstruct84_2.Y - 5f), 140, (GEnum264)30);
							this.gclass1360_3.list_0.Add(new GClass1413(GEnum201.VectorScale, this.gclass1360_3.gstruct84_2, new GStruct84(274f, gclass2.method_1().Y + 10f), GClass1187.int_2, GClass1187.int_2 + 140, (GEnum264)30));
						}
					}
					break;
				}
			}
			if (!flag)
			{
				this.method_19();
			}
		}
		this.gclass560_0.Update();
		this.method_31();
		bool flag2 = !this.method_9();
		if (this.gclass1212_1 != null && this.gclass1212_2.bool_1 != flag2)
		{
			this.gclass1212_2.bool_1 = flag2;
			this.method_14();
		}
		base.Update();
	}

	// Token: 0x06004011 RID: 16401 RVA: 0x0019F688 File Offset: 0x0019D888
	private void method_19()
	{
		if (this.gclass1360_3 != null && this.gclass1360_3.object_0 != null)
		{
			this.gclass1360_3.method_15(500, (GEnum264)0, 0);
			this.gclass1360_3.object_0 = null;
			this.gclass1360_0.string_0 = null;
		}
	}

	// Token: 0x06004012 RID: 16402 RVA: 0x0002DC1C File Offset: 0x0002BE1C
	internal void method_20()
	{
		if (this.method_17())
		{
			this.method_18(false);
			return;
		}
		if (GClass1187.genum113_1 == GEnum113.Menu)
		{
			this.method_11(true);
			return;
		}
		this.method_18(true);
	}

	// Token: 0x06004013 RID: 16403 RVA: 0x0002DC44 File Offset: 0x0002BE44
	private void method_21(GClass1414 gclass1414_0, bool bool_6)
	{
		if (bool_6)
		{
			this.method_14();
			this.gclass560_0.method_24(0f, -0.99f);
		}
	}

	// Token: 0x06004014 RID: 16404 RVA: 0x0002DC64 File Offset: 0x0002BE64
	private void method_22(object sender, EventArgs e)
	{
		this.method_11(false);
	}

	// Token: 0x06004015 RID: 16405 RVA: 0x0002DC6D File Offset: 0x0002BE6D
	private void Close()
	{
		if (this.method_10())
		{
			this.method_11(false);
		}
		if (this.method_17())
		{
			this.method_18(false);
		}
	}

	// Token: 0x06004016 RID: 16406 RVA: 0x0002DC8D File Offset: 0x0002BE8D
	private bool method_23()
	{
		return !GClass1486.gclass1491_124 && GClass1576.smethod_0();
	}

	// Token: 0x06004017 RID: 16407 RVA: 0x0002DCA2 File Offset: 0x0002BEA2
	private void method_24()
	{
		this.method_25();
	}

	// Token: 0x06004018 RID: 16408 RVA: 0x0019F6D4 File Offset: 0x0019D8D4
	private static void smethod_4(GClass1376 gclass1376_0, Size size_0, Size size_1)
	{
		if (size_0.Height <= size_1.Height)
		{
			string str = (size_0 == size_1) ? (" " + GClass1311.smethod_0(GEnum116.Options_Graphics_ResolutionNative)) : string.Empty;
			string text = size_0.ToDimensionString();
			gclass1376_0.method_9(text + str, text);
		}
	}

	// Token: 0x06004019 RID: 16409 RVA: 0x0019F72C File Offset: 0x0019D92C
	private static void smethod_5(GClass1376 gclass1376_0, Size size_0, Size size_1)
	{
		string str = (size_0 == size_1) ? (" " + GClass1311.smethod_0(GEnum116.Options_Graphics_ResolutionBorderless)) : string.Empty;
		if (size_0.Width <= size_1.Width && size_0.Height <= size_1.Height)
		{
			string text = size_0.ToDimensionString();
			gclass1376_0.method_9(text + str, text);
		}
	}

	// Token: 0x0600401A RID: 16410 RVA: 0x0019F794 File Offset: 0x0019D994
	private static void smethod_6(GClass1376 gclass1376_0, List<Size> list_3, Size size_0)
	{
		foreach (Size size_ in list_3)
		{
			if (GClass1486.gclass1491_124)
			{
				GClass582.smethod_4(gclass1376_0, size_, size_0);
			}
			else
			{
				GClass582.smethod_5(gclass1376_0, size_, GClass1187.size_0);
			}
		}
	}

	// Token: 0x0600401B RID: 16411 RVA: 0x0019F800 File Offset: 0x0019DA00
	private static void smethod_7(List<Size> list_3)
	{
		list_3.Sort(delegate(Size size_0, Size size_1)
		{
			if (size_0.Width == size_1.Width)
			{
				return size_0.Height.CompareTo(size_1.Height);
			}
			return size_0.Width.CompareTo(size_1.Width);
		});
		int i = 0;
		while (i < list_3.Count - 1)
		{
			Size sz = list_3[i];
			if (sz.Width >= 800 && sz.Height >= 600 && !(sz == list_3[i + 1]))
			{
				i++;
			}
			else
			{
				list_3.RemoveAt(i);
			}
		}
	}

	// Token: 0x0600401C RID: 16412 RVA: 0x0019F884 File Offset: 0x0019DA84
	internal void method_25()
	{
		if (this.gclass1211_0 != null && this.gclass1211_0.gclass1376_0 != null)
		{
			GClass582.smethod_8(this.gclass1211_0.gclass1376_0);
		}
		bool flag = !this.method_23();
		if (this.gclass1212_1 != null && this.gclass1212_1.bool_1 != flag)
		{
			this.gclass1212_1.bool_1 = flag;
			this.method_14();
		}
	}

	// Token: 0x0600401D RID: 16413 RVA: 0x0019F8E8 File Offset: 0x0019DAE8
	internal static void smethod_8(GClass1376 gclass1376_0)
	{
		gclass1376_0.method_12();
		List<Size> list = GClass1188.smethod_2();
		if (list.Count == 0)
		{
			return;
		}
		GClass582.smethod_7(list);
		Size size_ = list[list.Count - 1];
		if (!GClass1486.gclass1491_124 || GClass1486.gclass1491_142)
		{
			list.Add(new Size(800, 600));
			list.Add(new Size(1024, 768));
			list.Add(new Size(1280, 960));
			list.Add(new Size(1600, 1200));
			list.Add(new Size(1920, 1440));
			list.Add(new Size(2560, 1920));
			list.Add(new Size(1024, 600));
			list.Add(new Size(1280, 800));
			list.Add(new Size(1366, 768));
			list.Add(new Size(1440, 900));
			list.Add(new Size(1680, 1050));
			list.Add(new Size(1920, 1080));
			list.Add(new Size(1920, 1200));
			list.Add(new Size(2560, 1440));
			list.Add(new Size(2560, 1600));
		}
		GClass582.smethod_7(list);
		List<Size> list2 = list.FindAll(new Predicate<Size>(GClass582.GClass1224.instance.method_11));
		if (list2.Count > 0)
		{
			gclass1376_0.method_10(GClass1311.smethod_0(GEnum116.Options_Graphics_ResolutionStandard), null, GClass651.gstruct88_3);
			GClass582.smethod_6(gclass1376_0, list2, size_);
		}
		List<Size> list3 = list.FindAll((Size size_0) => (float)size_0.Width * 3f / ((float)size_0.Height * 4f) > 1f);
		if (list3.Count > 0)
		{
			gclass1376_0.method_10(GClass1311.smethod_0(GEnum116.Options_Graphics_ResolutionWidescreen), null, GClass651.gstruct88_3);
			GClass582.smethod_6(gclass1376_0, list3, size_);
		}
		Size size_2 = Size.Empty;
		size_2 = ((GClass1187.int_2 != 0) ? new Size(GClass1187.gclass1433_0.int_0, GClass1187.gclass1433_0.int_1) : ((!GClass1486.gclass1491_124) ? new Size(GClass1486.gclass1493_16, GClass1486.gclass1493_10) : new Size(GClass1486.gclass1493_17, GClass1486.gclass1493_11)));
		string text = size_2.ToDimensionString();
		if (!gclass1376_0.method_17(text, true))
		{
			if (size_2.Width == 9999)
			{
				gclass1376_0.method_17(list[list.Count - 1].ToDimensionString(), true);
				return;
			}
			gclass1376_0.method_9(text + " (" + GClass1311.smethod_0(GEnum116.Options_Graphics_CustomResolution) + ")", text);
			gclass1376_0.method_17(text, true);
		}
	}

	// Token: 0x0600401E RID: 16414 RVA: 0x0019FBD8 File Offset: 0x0019DDD8
	private void method_26()
	{
		Size sz = GClass1188.smethod_6();
		if (GClass1187.size_0 != sz && !GClass1486.gclass1491_124 && !GClass1187.bool_23)
		{
			GClass1187.smethod_30(false);
			GClass582.smethod_8(this.gclass1211_0.gclass1376_0);
		}
	}

	// Token: 0x0600401F RID: 16415 RVA: 0x0019FC24 File Offset: 0x0019DE24
	private void method_27()
	{
		this.bool_3 = false;
		this.method_19();
		this.gstruct83_0 = new GStruct83(0, 0, 274, GClass1187.gclass1433_0.method_1());
		this.list_1.Clear();
		foreach (GClass1208 gclass in this.list_0)
		{
			if (gclass.method_10(this.gclass1416_0.GetText()) && !gclass.bool_1 && !this.list_1.Contains(gclass))
			{
				GClass1208 gclass2 = gclass;
				int num = 0;
				while ((gclass2 = gclass2.gclass1208_0) != null && !this.list_1.Contains(gclass2))
				{
					this.list_1.Insert(this.list_1.Count - num++, gclass2);
				}
				this.list_1.Add(gclass);
				if (!gclass.IsHeader())
				{
					continue;
				}
				using (IEnumerator<GClass1208> enumerator2 = gclass.method_13().GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						GClass1208 gclass3 = enumerator2.Current;
						if (!gclass3.bool_1)
						{
							this.list_1.Add(gclass3);
						}
					}
					continue;
				}
			}
			gclass.Hide();
		}
		if (this.list_1.Count == 0 && this.gclass1416_0.GetText().Length > 0)
		{
			this.gclass1416_0.method_29();
			this.gclass1416_0.SetText(this.gclass1416_0.GetText().Remove(this.gclass1416_0.GetText().Length - 1));
			this.method_14();
			return;
		}
		new GStruct84(0f, 140f);
		int num2 = 0;
		float[] array = new float[1];
		for (int i = 0; i < 1; i++)
		{
			array[i] = 140f;
		}
		bool flag = true;
		float val = 0f;
		for (int j = 0; j < this.list_1.Count; j++)
		{
			GClass1208 gclass4 = this.list_1[j];
			gclass4.Show(false);
			bool flag2 = gclass4.IsHeader();
			if (gclass4.method_7() && !this.bool_1)
			{
				gclass4.gclass1405_0.bool_6 = false;
				gclass4.gclass1405_0.float_1 = 0.5f;
			}
			else
			{
				gclass4.gclass1405_0.bool_6 = true;
				gclass4.gclass1405_0.float_1 = 0f;
			}
			if (!flag)
			{
				if (flag2)
				{
					flag = true;
					num2 = 0;
				}
				else
				{
					num2 = 0;
				}
			}
			if (!flag2)
			{
				flag = false;
			}
			if (gclass4.GetSpacingBefore() > 0)
			{
				array[num2] += (float)gclass4.GetSpacingBefore();
			}
			float num3 = 10f;
			if (!flag2)
			{
				num3 *= 2f;
			}
			gclass4.gclass1405_0.gstruct84_2 = new GStruct84(0f + num3, array[num2]);
			gclass4.float_0 = array[num2] - 70f;
			if (gclass4.method_1().Y > 0f)
			{
				array[num2] += gclass4.method_1().Y + 10f;
			}
			if (gclass4.method_3() > 0f)
			{
				val = Math.Max(val, array[num2] + gclass4.method_3());
			}
			if (flag2)
			{
				for (int k = 0; k < 1; k++)
				{
					array[k] = array[num2];
				}
			}
		}
		this.list_1.ForEach(new Action<GClass1208>(GClass582.GClass1224.instance.method_0));
		float num4 = (float)(GClass1187.gclass1433_0.method_1() / 2 - this.list_2.Count * 40 / 2);
		foreach (GClass1227 gclass5 in this.list_2)
		{
			if (!this.list_1.Contains(gclass5.gclass1215_0))
			{
				gclass5.method_3();
			}
			else
			{
				gclass5.method_4();
			}
			gclass5.method_2(new GStruct84(0f, num4));
			num4 += 40f;
		}
		this.gclass560_0.method_16(new GStruct84((float)this.gstruct83_0.Width, Math.Max(val, array[num2] + (float)(this.method_10() ? 100 : 0))));
	}

	// Token: 0x06004020 RID: 16416 RVA: 0x001A008C File Offset: 0x0019E28C
	private void method_28(object sender, EventArgs e)
	{
		GClass1360 gclass = sender as GClass1360;
		if (gclass != null)
		{
			GClass1208 gclass2 = gclass.object_0 as GClass1208;
			if (gclass2 != null)
			{
				GClass1519.smethod_19(null, "select-expand", 1f, false);
				this.method_29(gclass2);
			}
		}
	}

	// Token: 0x06004021 RID: 16417 RVA: 0x001A00D4 File Offset: 0x0019E2D4
	public void method_29(GClass1208 gclass1208_0)
	{
		GClass582.GClass1225 gclass = new GClass582.GClass1225();
		gclass.gclass582_0 = this;
		gclass.gclass1208_0 = gclass1208_0;
		if (!this.list_1.Contains(gclass.gclass1208_0))
		{
			this.gclass1416_0.method_26();
		}
		GClass1187.gclass621_0.Schedule(new GDelegate130(gclass.method_0), true);
	}

	// Token: 0x06004022 RID: 16418 RVA: 0x0002DCAA File Offset: 0x0002BEAA
	private void method_30(object sender, EventArgs e)
	{
		this.method_14();
	}

	// Token: 0x06004023 RID: 16419 RVA: 0x001A012C File Offset: 0x0019E32C
	private void method_31()
	{
		float num = this.float_2;
		float num2 = (float)((GClass1340.smethod_18().X >= num || this.gclass560_1.gclass1405_0.gclass1360_1 == null) ? 40 : 140);
		if (this.float_3 > 0f)
		{
			if (num2 != num && (num2 == 40f || (!this.gclass560_0.IsScrolling() && GClass1187.smethod_70() > 200)))
			{
				this.float_3 -= (float)GClass1187.double_8;
			}
		}
		else
		{
			num = num2;
		}
		if (this.float_2 != num)
		{
			float num3 = this.float_2 - num;
			this.float_2 = num + num3 * (float)Math.Pow(0.8, GClass1187.double_0);
			if (this.float_2 < 40f)
			{
				this.float_2 = 40f;
			}
			this.gclass560_1.method_18(new GStruct182(0f, 0f, this.float_2, (float)GClass1187.gclass1433_0.method_1()));
		}
		if (Math.Abs(this.float_2 - num2) < 1f)
		{
			this.float_3 = 300f;
		}
		GClass1215 gclass = null;
		foreach (GClass1208 gclass2 in this.list_1)
		{
			GClass1215 gclass3 = gclass2 as GClass1215;
			if (gclass3 != null)
			{
				gclass = gclass3;
			}
			if (gclass2.float_0 - (float)(GClass1187.gclass1433_0.method_1() / 4) > this.gclass560_0.gstruct84_3.Y)
			{
				break;
			}
		}
		if (gclass != this.gclass1215_0)
		{
			if (this.gclass1215_0 != null)
			{
				this.gclass1215_0.method_17(false);
			}
			this.gclass1215_0 = gclass;
			if (this.gclass1215_0 != null)
			{
				this.gclass1215_0.method_17(true);
			}
		}
		foreach (GClass1227 gclass4 in this.list_2)
		{
			gclass4.method_5(gclass4.gclass1215_0 == gclass);
		}
		this.gclass560_1.Update();
	}

	// Token: 0x06004024 RID: 16420 RVA: 0x001A034C File Offset: 0x0019E54C
	private bool method_32()
	{
		bool result;
		try
		{
			result = (!Directory.Exists(GClass582.string_0) && (this.method_35() || (Environment.Is64BitOperatingSystem && this.method_36())));
		}
		catch
		{
			result = false;
		}
		return result;
	}

	// Token: 0x06004025 RID: 16421 RVA: 0x001A039C File Offset: 0x0019E59C
	private void method_33(object sender, EventArgs e)
	{
		if (this.method_35())
		{
			GClass1187.smethod_52("https://osu.offline.invalid/home/download");
			return;
		}
		GClass539 gclass = new GClass539("Before you proceed...", false);
		GClass1367 gclass2 = new GClass1367("osu!(lazer) will be downloaded, installed and opened on your PC.\nBoth osu! clients will be installed, so you have the option to return to osu! stable at any point.\nOnce the new client opens, you can import all data from your existing install.", 16f, new GStruct84(0f, 80f), GStruct84.Zero, 1f, true, GStruct88.White, true);
		gclass.AddSprite(new GClass1360(GClass1422.smethod_1("lazer-stable-shortcuts", (GEnum199)1, null), (GEnum196)10, GEnum275.Centre, (GEnum263)0, GStruct84.Zero)
		{
			gstruct84_1 = new GStruct84(0f, 100f),
			bool_0 = true
		});
		gclass2.genum196_0 = (GEnum196)7;
		gclass2.genum275_0 = GEnum275.Centre;
		gclass2.genum270_0 = (GEnum270)2;
		gclass.AddSprite(gclass2);
		gclass.float_0 = 130f;
		gclass.method_6("Sounds good!", GStruct88.Green, new EventHandler(this.method_37), true, false, true);
		gclass.method_4("I've changed my mind", GStruct88.Red, new EventHandler(GClass582.GClass1224.instance.method_14));
		GClass1187.smethod_10(gclass);
	}

	// Token: 0x06004026 RID: 16422 RVA: 0x001A04A0 File Offset: 0x0019E6A0
	private void method_34()
	{
		GClass582.GClass1226 download = new GClass582.GClass1226();
		download.gclass539_0 = new GClass539("Install progress", false);
		download.gclass1299_0 = new GClass1299(GClass582.string_1, "https://github.com/ppy/osu/releases/latest/download/install.exe");
		download.gclass1367_1 = new GClass1367("Downloading osu!(lazer)...", 24f, new GStruct84(0f, 0f), 1f, true, GStruct88.White);
		download.gclass1367_1.genum196_0 = (GEnum196)10;
		download.gclass1367_1.genum275_0 = GEnum275.Centre;
		download.gclass1367_1.genum270_0 = (GEnum270)2;
		download.gclass1360_0 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)9, GEnum275.CentreLeft, (GEnum263)0, new GStruct84(336f, 20f), 0.8f, true, new GStruct88(0, 0, 0, 150), null);
		download.gclass1360_0.float_2 = 1.6f;
		download.gclass1360_0.gclass1413_1 = new GClass1413(GEnum201.Fade, 0.4f, 0.7f, 0, 600, (GEnum264)0);
		download.gclass1360_0.gstruct84_2 = new GStruct84(185f, 5f);
		download.gclass1360_1 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)9, GEnum275.CentreLeft, (GEnum263)0, new GStruct84(336f, 20f), 0.81f, true, new GStruct88(0, 78, 192, byte.MaxValue), null);
		download.gclass1360_1.float_2 = 1.6f;
		download.gclass1360_1.gclass1413_1 = new GClass1413(GEnum201.Fade, 0.4f, 0.7f, 0, 600, (GEnum264)0);
		download.gclass1360_1.gstruct84_2 = new GStruct84(0f, 5f);
		download.genum185_0 = (GEnum185)1;
		download.gclass1367_0 = new GClass1367("Initialising download...", 9f, new GStruct84(336f, 15f), 0.82f, true, GStruct88.White);
		download.gclass1367_0.genum196_0 = (GEnum196)9;
		download.gclass1367_0.genum275_0 = GEnum275.CentreLeft;
		download.gclass539_0.AddSprite(download.gclass1367_1);
		download.gclass539_0.AddSprite(download.gclass1360_0);
		download.gclass539_0.AddSprite(download.gclass1360_1);
		download.gclass539_0.AddSprite(download.gclass1367_0);
		GClass1187.smethod_10(download.gclass539_0);
		download.gclass539_0.method_2(new EventHandler(download.method_0));
		download.gclass1299_0.method_8(new GClass1298.GDelegate105(download.method_1));
		download.gclass1299_0.method_7(delegate(GClass1298 gclass1298_0, long long_0, long long_1)
		{
			if (download.genum185_0 != (GEnum185)3)
			{
				if (download.genum185_0 == (GEnum185)1)
				{
					download.genum185_0 = (GEnum185)2;
				}
				double num = (long_1 == 0L) ? 0.0 : ((double)long_0 / (double)long_1);
				download.gclass1367_0.SetText(string.Format("{0:0.0%}", num));
				download.gclass1360_1.gstruct84_2.X = (float)num * 185f;
				download.gclass1367_0.gstruct84_1 = new GStruct84(download.gclass1360_1.gstruct84_0.X + Math.Min(download.gclass1360_1.gstruct84_2.X, 156f), download.gclass1360_1.gstruct84_1.Y);
				download.gclass1367_0.gstruct84_0 = download.gclass1367_0.gstruct84_1;
			}
		});
		download.gclass1299_0.Start();
	}

	// Token: 0x06004027 RID: 16423 RVA: 0x001A07D8 File Offset: 0x0019E9D8
	private bool method_35()
	{
		if (GClass1574.smethod_0())
		{
			return true;
		}
		bool result;
		using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Wine"))
		{
			result = (registryKey != null);
		}
		return result;
	}

	// Token: 0x06004028 RID: 16424 RVA: 0x001A0820 File Offset: 0x0019EA20
	private bool method_36()
	{
		bool result;
		try
		{
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion"))
			{
				string text = ((registryKey != null) ? registryKey.GetValue("CurrentBuild") : null) as string;
				if (text != null)
				{
					int num;
					return int.TryParse(text, out num) && num >= 9200;
				}
			}
			result = false;
		}
		catch (Exception)
		{
			result = false;
		}
		return result;
	}

	// Token: 0x06004029 RID: 16425 RVA: 0x0002DCB2 File Offset: 0x0002BEB2
	private void method_37(object sender, EventArgs e)
	{
		this.method_34();
	}

	// Token: 0x0600402A RID: 16426 RVA: 0x001A08A4 File Offset: 0x0019EAA4
	internal void method_38(GDelegate128 gdelegate128_1)
	{
		GDelegate128 gdelegate = this.gdelegate128_0;
		GDelegate128 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate128 value = (GDelegate128)Delegate.Combine(gdelegate2, gdelegate128_1);
			gdelegate = Interlocked.CompareExchange<GDelegate128>(ref this.gdelegate128_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x0600402B RID: 16427 RVA: 0x0002DCBA File Offset: 0x0002BEBA
	internal void method_39(bool bool_6)
	{
		if (this.bool_2 != bool_6)
		{
			this.bool_2 = bool_6;
			this.method_8(true);
			return;
		}
		this.bool_2 = bool_6;
	}

	// Token: 0x0600402C RID: 16428 RVA: 0x001A08DC File Offset: 0x0019EADC
	private GClass1214 method_40()
	{
		this.gclass1218_1 = null;
		GClass1214 gclass = new GClass1214("Profile", new string[]
		{
			"username",
			"name",
			"player",
			"login",
			"sign in"
		});
		this.gclass1218_0 = new GClass1218(GEnum116.Options_Username, GClass1486.gclass1494_23, false);
		gclass.SetChildren(new GClass1208[]
		{
			this.gclass1218_0,
			new GClass1212("Used as your player name on scores and replays. Press Enter to apply.", null)
		});
		this.gclass1218_0.gclass1414_0.method_2(delegate(GClass1414 gclass1414_0, bool bool_6)
		{
			GClass582.smethod_9(this.gclass1218_0.gclass1414_0.GetText());
		});
		return gclass;
	}

	// Token: 0x0600402D RID: 16429 RVA: 0x001A0980 File Offset: 0x0019EB80
	private static void smethod_9(string string_2)
	{
		string_2 = (string_2 ?? string.Empty).Trim();
		if (GClass1486.gclass1494_23.GetValue() != string_2)
		{
			GClass1486.gclass1494_23.SetValue(string_2);
		}
		if (GClass1187.gclass1279_0 != null)
		{
			GClass1187.gclass1279_0.method_1(string_2);
			GClass1187.gclass1279_0.method_22();
		}
	}

	// Token: 0x0600402E RID: 16430 RVA: 0x0002DCDB File Offset: 0x0002BEDB
	private void method_41(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			this.method_42();
		}
	}

	// Token: 0x0600402F RID: 16431 RVA: 0x0002DCED File Offset: 0x0002BEED
	private void method_42()
	{
		GClass1218 gclass = this.gclass1218_0;
		string string_ = (gclass != null) ? gclass.gclass1414_0.GetText() : null;
		GClass1218 gclass2 = this.gclass1218_1;
		this.method_43(string_, (gclass2 != null) ? gclass2.gclass1414_0.GetText() : null);
	}

	// Token: 0x06004030 RID: 16432 RVA: 0x001A09D8 File Offset: 0x0019EBD8
	internal void method_43(string string_2, string string_3)
	{
		if (this.gclass1218_1 != null && !string.IsNullOrEmpty(string_2) && !string.IsNullOrEmpty(string_3))
		{
			GClass1494<string> gclass1494_ = GClass1486.gclass1494_23;
			this.gclass1218_0.gclass1414_0.SetText(string_2);
			gclass1494_.SetValue(string_2);
			GClass1486.gclass1276_0 = new GClass1276(string_3, false);
			this.gclass1218_1.gclass1414_0.SetText(string.Empty);
			this.method_8(true);
		}
	}

	// Token: 0x06004031 RID: 16433 RVA: 0x0002DD23 File Offset: 0x0002BF23
	internal void method_44()
	{
		GClass1486.gclass1494_23.SetValue(string.Empty);
		GClass1486.gclass1276_0 = null;
		GClass1187.gclass1279_0.method_1(string.Empty);
		GClass1187.gclass1279_0.method_22();
		this.method_8(true);
	}

	// Token: 0x06004032 RID: 16434 RVA: 0x001A0A44 File Offset: 0x0019EC44
	private void method_45(object sender, EventArgs e)
	{
		if ((bool)sender)
		{
			GClass1187.gclass1279_0.method_1(GClass1486.gclass1494_23);
			GClass1187.gclass1279_0.method_22();
			if (GClass1486.gclass1494_11.GetValue() == GEnum218.Local)
			{
				GClass1486.gclass1494_11.SetValue(GEnum218.Top);
			}
			if (this.gdelegate128_0 != null)
			{
				this.gdelegate128_0(true);
			}
			if (this.bool_2)
			{
				GClass1187.gclass621_0.method_1(delegate
				{
					if (this.method_10())
					{
						this.method_11(false);
					}
					if (this.method_17())
					{
						this.method_18(false);
					}
				}, 500, false);
			}
		}
		GClass1187.gclass621_0.Schedule(new GDelegate130(this.method_46), false);
	}

	// Token: 0x06004033 RID: 16435 RVA: 0x0002DD5A File Offset: 0x0002BF5A
	private void method_46()
	{
		this.method_8(true);
		if (this.gclass1218_1 != null)
		{
			this.gclass1218_1.method_19();
		}
	}

	// Token: 0x04002EB7 RID: 11959
	private GClass560 gclass560_0;

	// Token: 0x04002EB8 RID: 11960
	private GClass560 gclass560_1;

	// Token: 0x04002EB9 RID: 11961
	private List<GClass1208> list_0 = new List<GClass1208>();

	// Token: 0x04002EBA RID: 11962
	private List<GClass1208> list_1 = new List<GClass1208>();

	// Token: 0x04002EBB RID: 11963
	private GClass1405 gclass1405_0;

	// Token: 0x04002EBC RID: 11964
	private GClass1405 gclass1405_1;

	// Token: 0x04002EBD RID: 11965
	private GClass1405 gclass1405_2;

	// Token: 0x04002EBE RID: 11966
	private GClass1405 gclass1405_3;

	// Token: 0x04002EBF RID: 11967
	private GClass1360 gclass1360_0;

	// Token: 0x04002EC0 RID: 11968
	private GClass1360 gclass1360_1;

	// Token: 0x04002EC1 RID: 11969
	private GClass741 gclass741_0;

	// Token: 0x04002EC2 RID: 11970
	private float float_0;

	// Token: 0x04002EC3 RID: 11971
	private float float_1;

	// Token: 0x04002EC4 RID: 11972
	private GStruct83 gstruct83_0;

	// Token: 0x04002EC5 RID: 11973
	private bool bool_0;

	// Token: 0x04002EC6 RID: 11974
	private GDelegate128 gdelegate128_0;

	// Token: 0x04002EC7 RID: 11975
	private bool bool_1;

	// Token: 0x04002EC8 RID: 11976
	private bool bool_2;

	// Token: 0x04002EC9 RID: 11977
	private List<GClass1227> list_2 = new List<GClass1227>();

	// Token: 0x04002ECA RID: 11978
	private bool bool_3;

	// Token: 0x04002ECB RID: 11979
	private bool bool_4 = true;

	// Token: 0x04002ECC RID: 11980
	private bool bool_5;

	// Token: 0x04002ECD RID: 11981
	private float float_2 = 40f;

	// Token: 0x04002ECE RID: 11982
	private float float_3;

	// Token: 0x04002ECF RID: 11983
	private GClass1215 gclass1215_0;

	// Token: 0x04002ED0 RID: 11984
	private GClass1211<string> gclass1211_0;

	// Token: 0x04002ED1 RID: 11985
	private GClass1210 gclass1210_0;

	// Token: 0x04002ED2 RID: 11986
	private GClass1416 gclass1416_0;

	// Token: 0x04002ED3 RID: 11987
	private GClass1360 gclass1360_2;

	// Token: 0x04002ED4 RID: 11988
	private GClass1367 gclass1367_0;

	// Token: 0x04002ED5 RID: 11989
	private GClass1367 gclass1367_1;

	// Token: 0x04002ED6 RID: 11990
	private GClass1210 gclass1210_1;

	// Token: 0x04002ED7 RID: 11991
	private GClass1218 gclass1218_0;

	// Token: 0x04002ED8 RID: 11992
	private GClass1218 gclass1218_1;

	// Token: 0x04002ED9 RID: 11993
	private GClass1360 gclass1360_3;

	// Token: 0x04002EDA RID: 11994
	private GClass1212 gclass1212_0;

	// Token: 0x04002EDB RID: 11995
	private GClass1211<string> gclass1211_1;

	// Token: 0x04002EDC RID: 11996
	private GClass1211<string> gclass1211_2;

	// Token: 0x04002EDD RID: 11997
	private GClass1212 gclass1212_1;

	// Token: 0x04002EDE RID: 11998
	private GClass1212 gclass1212_2;

	// Token: 0x04002EDF RID: 11999
	private GClass1210 gclass1210_2;

	// Token: 0x04002EE0 RID: 12000
	private GClass1209 gclass1209_0;

	// Token: 0x04002EE1 RID: 12001
	public GClass1214 gclass1214_0;

	// Token: 0x04002EE2 RID: 12002
	public GClass1214 gclass1214_1;

	// Token: 0x04002EE3 RID: 12003
	private static readonly string string_0 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "osulazer");

	// Token: 0x04002EE4 RID: 12004
	private static readonly string string_1 = Path.Combine(Path.GetTempPath(), "install.exe");

	// Token: 0x020008BA RID: 2234
	public sealed class GClass1221
	{
		// Token: 0x04002EE5 RID: 12005
		public GClass1051 gclass1051_0;
	}

	// Token: 0x020008BB RID: 2235
	public sealed class GClass1222
	{
		// Token: 0x0600403A RID: 16442 RVA: 0x001A0B14 File Offset: 0x0019ED14
		internal void method_0(object sender, EventArgs e)
		{
			this.list_0.ForEach(delegate(GClass1051 gclass1051_0)
			{
				GClass1507.smethod_18(gclass1051_0, true);
			});
			GClass571.smethod_1(false);
			GClass1507.SetCurrentBeatmap(null);
			if (GClass1187.genum113_1 != GEnum113.Menu)
			{
				GClass1187.SetMode(GEnum113.Unknown, false);
			}
		}

		// Token: 0x04002EE6 RID: 12006
		public List<GClass1051> list_0;
	}

	// Token: 0x020008BD RID: 2237
	public sealed class GClass1223
	{
		// Token: 0x0600403F RID: 16447 RVA: 0x0002DDE8 File Offset: 0x0002BFE8
		internal void method_0(bool bool_0)
		{
			this.gclass1217_0.method_18((GClass1486.gclass1492_7.method_4() ? "+ " : " ") + GClass1311.smethod_0(GEnum116.Options_Gameplay_Stars));
		}

		// Token: 0x06004040 RID: 16448 RVA: 0x0002DE1C File Offset: 0x0002C01C
		internal void method_1(object sender, EventArgs e)
		{
			this.gclass582_0.gclass1416_0.SetEnabled(true);
		}

		// Token: 0x06004041 RID: 16449 RVA: 0x0002DE2F File Offset: 0x0002C02F
		internal void method_2(object sender, EventArgs e)
		{
			GClass540 gclass = new GClass540();
			gclass.method_2(delegate(object sender, EventArgs e)
			{
				this.gclass582_0.gclass1416_0.SetEnabled(true);
			});
			this.gclass582_0.gclass1416_0.SetEnabled(false);
			GClass1187.smethod_10(gclass);
		}

		// Token: 0x04002EE9 RID: 12009
		public GClass582 gclass582_0;

		// Token: 0x04002EEA RID: 12010
		public GClass1208[] gclass1208_0;

		// Token: 0x04002EEB RID: 12011
		public GClass1217 gclass1217_0;
	}

	// Token: 0x020008BE RID: 2238
	[Serializable]
	public sealed class GClass1224
	{
		// Token: 0x06004044 RID: 16452 RVA: 0x0002DE5E File Offset: 0x0002C05E
		internal void method_0(GClass1208 gclass1208_0)
		{
			gclass1208_0.OnLayoutUpdated();
		}

		// Token: 0x06004045 RID: 16453 RVA: 0x0002DE66 File Offset: 0x0002C066
		internal void method_1()
		{
			if (GClass1474.exception_0 != null)
			{
				GClass1187.SetMode(GEnum113.Update, false);
				return;
			}
			GClass1187.smethod_77(false, true);
		}

		// Token: 0x06004046 RID: 16454 RVA: 0x0002DE7E File Offset: 0x0002C07E
		internal void method_2(object sender, EventArgs e)
		{
			GClass1486.gclass1491_145.method_1(false);
			GClass1187.smethod_76(null);
		}

		// Token: 0x06004047 RID: 16455 RVA: 0x0002DE91 File Offset: 0x0002C091
		internal void method_3(object sender, EventArgs e)
		{
			GClass1187.smethod_54(new GDelegate130(GClass582.GClass1224.instance.method_4));
			if (GClass1187.smethod_75())
			{
				GClass1187.SetMode(GClass1187.genum113_1, true);
			}
		}

		// Token: 0x06004048 RID: 16456 RVA: 0x0002DEBA File Offset: 0x0002C0BA
		internal void method_4()
		{
			GClass651.smethod_9(null, true);
		}

		// Token: 0x06004049 RID: 16457 RVA: 0x0002DEC4 File Offset: 0x0002C0C4
		internal void method_5(object sender, EventArgs e)
		{
			GClass1187.smethod_10(new GClass554("Preview your current skin in gameplay?", new EventHandler(GClass582.GClass1224.instance.method_6), null, true));
		}

		// Token: 0x0600404A RID: 16458 RVA: 0x0002DEE7 File Offset: 0x0002C0E7
		internal void method_6(object sender, EventArgs e)
		{
			GClass567.smethod_3(true);
		}

		// Token: 0x0600404B RID: 16459 RVA: 0x0002DEEF File Offset: 0x0002C0EF
		internal void method_7(object sender, EventArgs e)
		{
			GClass651.smethod_24();
			GClass1187.smethod_51(GClass651.gclass646_0.method_13());
		}

		// Token: 0x0600404C RID: 16460 RVA: 0x0002DF05 File Offset: 0x0002C105
		internal void method_8(object sender, EventArgs e)
		{
			GClass651.smethod_10();
		}

		// Token: 0x0600404D RID: 16461 RVA: 0x001A0B68 File Offset: 0x0019ED68
		internal bool method_9(GClass1051 gclass1051_0)
		{
			GClass582.GClass1221 matcher = new GClass582.GClass1221();
			matcher.gclass1051_0 = gclass1051_;
			return (matcher.gclass1051_0.genum215_0 == (GEnum215)2 || matcher.gclass1051_0.genum215_0 == (GEnum215)1) && matcher.gclass1051_0.string_12 != GClass1486.gclass1494_23 && GClass1507.list_0.FindAll((GClass1051 gclass1051_0) => gclass1051_0.string_11 == matcher.gclass1051_0.string_11 && (gclass1051_0.genum215_0 == (GEnum215)4 || gclass1051_0.string_12 == GClass1486.gclass1494_23)).Count == 0;
		}

		// Token: 0x0600404E RID: 16462 RVA: 0x0002DF0C File Offset: 0x0002C10C
		internal void method_10(GClass1208 gclass1208_0)
		{
			gclass1208_0.Dispose();
		}

		// Token: 0x0600404F RID: 16463 RVA: 0x0002DF14 File Offset: 0x0002C114
		internal bool method_11(Size size_0)
		{
			return (float)size_0.Width * 3f / ((float)size_0.Height * 4f) <= 1f;
		}

		// Token: 0x06004050 RID: 16464 RVA: 0x0002DF0C File Offset: 0x0002C10C
		internal void method_12(GClass1208 gclass1208_0)
		{
			gclass1208_0.Dispose();
		}

		// Token: 0x06004051 RID: 16465 RVA: 0x0002DF3D File Offset: 0x0002C13D
		internal void method_13(object sender, EventArgs e)
		{
			GClass1187.smethod_52(string.Format("{0}/home/password-reset", GClass526.string_2));
		}

		// Token: 0x06004052 RID: 16466 RVA: 0x00006E54 File Offset: 0x00005054
		internal void method_14(object sender, EventArgs e)
		{
		}

		// Token: 0x04002EEC RID: 12012
		public static readonly GClass582.GClass1224 instance = new GClass582.GClass1224();

		// Token: 0x04002EED RID: 12013
		public static Action<GClass1360> action;

		// Token: 0x04002EEE RID: 12014
		public static Action<GClass1208> action2;

		// Token: 0x04002EEF RID: 12015
		public static GDelegate130 voidDelegate;

		// Token: 0x04002EF0 RID: 12016
		public static EventHandler eventHandler;

		// Token: 0x04002EF1 RID: 12017
		public static EventHandler eventHandler2;

		// Token: 0x04002EF2 RID: 12018
		public static EventHandler eventHandler3;

		// Token: 0x04002EF3 RID: 12019
		public static GDelegate130 voidDelegate2;

		// Token: 0x04002EF4 RID: 12020
		public static EventHandler eventHandler4;

		// Token: 0x04002EF5 RID: 12021
		public static EventHandler eventHandler5;

		// Token: 0x04002EF6 RID: 12022
		public static EventHandler eventHandler6;

		// Token: 0x04002EF7 RID: 12023
		public static EventHandler eventHandler7;

		// Token: 0x04002EF8 RID: 12024
		public static EventHandler eventHandler8;

		// Token: 0x04002EF9 RID: 12025
		public static Func<GClass1101, bool> cachedIsConverterForCurrentMode;

		// Token: 0x04002EFA RID: 12026
		public static Action<GClass1051> action3;

		// Token: 0x04002EFB RID: 12027
		public static Predicate<GClass1051> cachedIsDeletableUnrankedMap;

		// Token: 0x04002EFC RID: 12028
		public static Action<GClass1051> action4;

		// Token: 0x04002EFD RID: 12029
		public static Action<GClass1208> action5;

		// Token: 0x04002EFE RID: 12030
		public static Comparison<Size> cachedCompareSizes;

		// Token: 0x04002EFF RID: 12031
		public static Predicate<Size> predicate;

		// Token: 0x04002F00 RID: 12032
		public static Predicate<Size> predicate2;

		// Token: 0x04002F01 RID: 12033
		public static Action<GClass1208> action6;

		// Token: 0x04002F02 RID: 12034
		public static GDelegate130 voidDelegate3;

		// Token: 0x04002F03 RID: 12035
		public static EventHandler eventHandler9;

		// Token: 0x04002F04 RID: 12036
		public static EventHandler eventHandler10;

		// Token: 0x04002F05 RID: 12037
		public static EventHandler eventHandler11;

		// Token: 0x04002F06 RID: 12038
		public static EventHandler eventHandler12;

		// Token: 0x04002F07 RID: 12039
		public static EventHandler eventHandler13;
	}

	// Token: 0x020008C0 RID: 2240
	public sealed class GClass1225
	{
		// Token: 0x06004057 RID: 16471 RVA: 0x001A0C48 File Offset: 0x0019EE48
		internal void method_0()
		{
			this.gclass582_0.gclass560_0.method_24(GClass1614.smethod_18(this.gclass1208_0.float_0 - (float)(GClass1187.gclass1433_0.method_1() / 10), 0f, Math.Max(0f, this.gclass582_0.gclass560_0.gstruct84_2.Y - this.gclass582_0.gclass560_0.method_3())), -0.99f);
		}

		// Token: 0x04002F09 RID: 12041
		public GClass582 gclass582_0;

		// Token: 0x04002F0A RID: 12042
		public GClass1208 gclass1208_0;
	}

	// Token: 0x020008C1 RID: 2241
	public sealed class GClass1226
	{
		// Token: 0x06004059 RID: 16473 RVA: 0x0002DF5F File Offset: 0x0002C15F
		internal void method_0(object sender, EventArgs e)
		{
			if (!this.gclass1299_0.method_4())
			{
				this.gclass1299_0.method_17();
			}
		}

		// Token: 0x0600405A RID: 16474 RVA: 0x001A0CC0 File Offset: 0x0019EEC0
		internal void method_1(GClass1298 gclass1298_0, Exception exception_0)
		{
			this.genum185_0 = (GEnum185)3;
			if (exception_0 != null)
			{
				GClass1233.smethod_1("osu!(lazer) failed to download. please try again later.", 5000, (GEnum197)2);
				return;
			}
			this.gclass539_0.gclass1405_0.Remove(this.gclass1360_0);
			this.gclass539_0.gclass1405_0.Remove(this.gclass1360_1);
			this.gclass539_0.gclass1405_0.Remove(this.gclass1367_0);
			this.gclass1367_1.SetText("Installation has started in the background, please wait...");
			Process process = GClass516.Start(GClass582.string_1);
			if (process != null)
			{
				process.WaitForExit();
			}
			this.gclass539_0.Close(false);
			GClass605.smethod_19(GClass582.string_1);
			GClass1187.SetMode(GEnum113.Exit, false);
		}

		// Token: 0x04002F0B RID: 12043
		public GClass1299 gclass1299_0;

		// Token: 0x04002F0C RID: 12044
		public GEnum185 genum185_0;

		// Token: 0x04002F0D RID: 12045
		public GClass539 gclass539_0;

		// Token: 0x04002F0E RID: 12046
		public GClass1360 gclass1360_0;

		// Token: 0x04002F0F RID: 12047
		public GClass1360 gclass1360_1;

		// Token: 0x04002F10 RID: 12048
		public GClass1367 gclass1367_0;

		// Token: 0x04002F11 RID: 12049
		public GClass1367 gclass1367_1;
	}
}
