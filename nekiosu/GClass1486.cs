using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;

// Token: 0x02000B45 RID: 2885
public static class GClass1486
{
	// Token: 0x06004F8A RID: 20362 RVA: 0x00037542 File Offset: 0x00035742
	static GClass1486()
	{
		GClass1486.smethod_2();
	}

	// Token: 0x06004F8B RID: 20363 RVA: 0x0003755D File Offset: 0x0003575D
	internal static string smethod_0()
	{
		return GClass515.smethod_8("osu!." + GClass605.smethod_2(Environment.UserName) + ".cfg");
	}

	// Token: 0x06004F8C RID: 20364 RVA: 0x0003757D File Offset: 0x0003577D
	private static void smethod_1()
	{
		new GClass1486.GClass1489();
	}

	// Token: 0x06004F8D RID: 20365 RVA: 0x001FD1D8 File Offset: 0x001FB3D8
	public static void smethod_2()
	{
		if (GClass1486.dictionary_0.Count > 0)
		{
			return;
		}
		GClass1486.smethod_4(GClass515.smethod_0("osu!.cfg"));
		GClass1486.smethod_4(GClass515.smethod_1(GClass1486.smethod_0()));
		GClass1486.smethod_1();
		GClass1486.gclass1494_31 = GClass1486.smethod_11("BeatmapDirectory", "Songs");
		GClass1486.gclass1494_31.SetValue(GClass605.smethod_16(GClass1486.gclass1494_31.GetValue()));
		if (!GClass1486.gclass1494_31.method_0() && !Directory.Exists(GClass1486.gclass1494_31.GetValue()))
		{
			GClass1486.gclass1494_31.SetValue(GClass1486.gclass1494_31.gparam_1);
			GClass1233.smethod_3(GClass1311.smethod_0(GEnum116.ConfigManager_SongFolderNotFound));
		}
		GClass1507.string_0 = (GClass1486.gclass1494_31.method_0() ? Path.Combine(GClass527.smethod_3(), GClass1486.gclass1494_31.GetValue()) : GClass1486.gclass1494_31.GetValue());
		GClass1519.gclass1493_3 = GClass1486.smethod_16("VolumeUniversal", 100, 0, 100);
		GClass1519.gclass1493_0 = GClass1486.smethod_16("VolumeEffect", 80, 0, 100);
		GClass1519.gclass1493_2 = GClass1486.smethod_16("VolumeMusic", 80, 0, 100);
		bool flag = GClass1486.dictionary_0.ContainsKey("VolumeHitSound");
		GClass1519.gclass1493_1 = GClass1486.smethod_16("VolumeHitSound", 80, 0, 100);
		if (!flag)
		{
			GClass1519.gclass1493_1.method_6(GClass1519.gclass1493_0.method_5());
		}
		GClass1486.gclass1491_1 = GClass1486.smethod_13("AllowPublicInvites", true);
		GClass1486.gclass1491_2 = GClass1486.smethod_13("AutoChatHide", true);
		GClass1486.gclass1491_3 = GClass1486.smethod_13("AutomaticDownload", true);
		GClass1486.gclass1491_4 = GClass1486.smethod_13("AutomaticDownloadNoVideo", false);
		GClass1486.gclass1494_2 = GClass1486.smethod_11("BeatmapMirror", GClass1290.DefaultName);
		GClass1486.gclass1491_5 = GClass1486.smethod_13("SongSelectRateMusic", true);
		GClass1486.gclass1491_6 = GClass1486.smethod_13("CheckBeatmapUpdates", true);
		GClass1486.gclass1491_7 = GClass1486.smethod_13("ProfileCountOsuScores", false);
		GClass1486.gclass1491_8 = GClass1486.smethod_13("ProfileCountExtraMods", true);
		GClass1486.gclass1491_9 = GClass1486.smethod_13("ProfileCountRandom", true);
		GClass1486.gclass1491_10 = GClass1486.smethod_13("ProfileCountMirror", true);
		GClass1486.gclass1491_11 = GClass1486.smethod_13("ProfileCountDifficultyAdjust", true);
		GClass1486.gclass1491_12 = GClass1486.smethod_13("ProfileCountNoNotelock", true);
		GClass1486.gclass1491_13 = GClass1486.smethod_13("ProfileCountAlternate", true);
		GClass1486.gclass1491_14 = GClass1486.smethod_13("ProfileCountSingleTap", true);
		GClass1486.gclass1491_15 = GClass1486.smethod_13("ProfileCountCustomRate", true);
		GClass1486.gclass1491_16 = GClass1486.smethod_13("ProfileCountPractice", false);
		GClass1486.gclass1491_17 = GClass1486.smethod_13("ProfileExtraModsMigrated", false);
		GClass1486.gclass1491_18 = GClass1486.smethod_13("ProfileAllowExtraMods", true);
		GClass1486.gclass1491_19 = GClass1486.smethod_13("ProfileCountRelax", false);
		GClass1486.gclass1493_0 = GClass1486.smethod_16("RelaxPpSystem", 2, 0, 2);
		GClass1486.gclass1493_1 = GClass1486.smethod_16("PracticeRetryDelay", 1500, 0, 5000);
		GClass1486.gclass1491_20 = GClass1486.smethod_13("PracticeLoopSegments", false);
		GClass1486.gclass1491_21 = GClass1486.smethod_13("RelaxNormalScoreMultiplier", false);
		GClass1486.gclass1491_22 = GClass1486.smethod_13("RelaxShowMisses", false);
		GClass1486.gclass1491_23 = GClass1486.smethod_13("RelaxComboBreakSound", false);
		GClass1486.gclass1491_24 = GClass1486.smethod_13("RelaxSaveScores", false);
		GClass1486.gclass1491_25 = GClass1486.smethod_13("RelaxAllowFail", false);
		GClass1486.gclass1491_26 = GClass1486.smethod_13("RelaxNoOffset", false);
		GClass1486.gclass1493_2 = GClass1486.smethod_16("FlashlightStartCombo", 0, 0, 200);
		GClass1486.gclass1491_27 = GClass1486.smethod_13("FlashlightKeepSize", false);
		GClass1486.gclass1491_28 = GClass1486.smethod_13("ProfileStatusRanked", true);
		GClass1486.gclass1491_29 = GClass1486.smethod_13("ProfileStatusLoved", true);
		GClass1486.gclass1491_30 = GClass1486.smethod_13("ProfileStatusQualified", false);
		GClass1486.gclass1491_31 = GClass1486.smethod_13("ProfileStatusPending", false);
		GClass1486.gclass1491_32 = GClass1486.smethod_13("ProfileStatusUnknown", false);
		GClass1486.gclass1491_33 = GClass1486.smethod_13("ShowRanks", true);
		GClass1486.gclass1491_34 = GClass1486.smethod_13("ShowCountryRank", false);
		GClass1486.gclass1491_35 = GClass1486.smethod_13("RateMenuOpenedHalfTime", false);
		GClass1486.gclass1491_36 = GClass1486.smethod_13("RateMenuOpenedDoubleTime", false);
		GClass1486.gclass1493_3 = GClass1486.smethod_16("ProfileTopPlaysShown", 200, 100, 1000);
		GClass1486.gclass1492_0 = GClass1486.smethod_18("GameplayGamma", 1.0, 0.1, 3.0);
		GClass1486.gclass1494_3 = GClass1486.smethod_11("GameplayGammaByAR", string.Empty);
		GClass1486.gclass1494_4 = GClass1486.smethod_11("OsuApiClientId", string.Empty);
		GClass1486.gclass1494_5 = GClass1486.smethod_11("OsuApiClientSecret", string.Empty);
		GClass1486.gclass1491_37 = GClass1486.smethod_13("OsuApiEnabled", true);
		GClass1486.gclass1491_38 = GClass1486.smethod_13("DiscordBotEnabled", true);
		GClass1486.gclass1494_6 = GClass1486.smethod_11("DiscordBotToken", string.Empty);
		GClass1486.gclass1491_39 = GClass1486.smethod_13("InstantFade", false);
		GClass1486.gclass1491_40 = GClass1486.smethod_13("DisableKiaiEffects", false);
		GClass1486.gclass1491_41 = GClass1486.smethod_13("IgnoreCountdown", false);
		GClass1486.gclass1491_42 = GClass1486.smethod_13("SkippableBreaks", false);
		GClass1486.gclass1491_43 = GClass1486.smethod_13("AdjustDuringPlay", false);
		GClass1486.gclass1491_44 = GClass1486.smethod_13("CursorTrail", true);
		GClass1486.gclass1491_45 = GClass1486.smethod_13("ReplayTapMarkers", false);
		GClass1486.gclass1494_7 = GClass1486.smethod_11("ReplayControlsPosition", string.Empty);
		GClass1486.gclass1494_8 = GClass1486.smethod_11("DifficultyAdjust", string.Empty);
		GClass1486.gclass1491_46 = GClass1486.smethod_13("RateNoLimits", false);
		GClass1486.gclass1491_47 = GClass1486.smethod_13("HiddenOnlyApproachCircles", false);
		GClass1486.gclass1491_48 = GClass1486.smethod_13("HideApproachCircles", false);
		GClass1486.gclass1491_0 = GClass1486.smethod_13("BlockNonFriendPM", false);
		GClass1486.gclass1491_49 = GClass1486.smethod_15("Bloom", "Shaders", false);
		GClass1486.gclass1491_50 = GClass1486.smethod_13("BloomSoftening", false);
		GClass1486.gclass1491_51 = GClass1486.smethod_13("BossKeyFirstActivation", true);
		GClass1486.gclass1491_52 = GClass1486.smethod_13("ChatAudibleHighlight", true);
		GClass1486.gclass1494_14 = GClass1486.smethod_11("ChatChannels", string.Empty);
		GClass1486.gclass1491_54 = GClass1486.smethod_13("ChatFilter", false);
		GClass1486.gclass1491_55 = GClass1486.smethod_13("ChatHighlightName", true);
		GClass1486.gclass1491_56 = GClass1486.smethod_13("ChatMessageNotification", true);
		GClass1486.gclass1494_15 = GClass1486.smethod_11("ChatLastChannel", string.Empty);
		GClass1486.gclass1491_57 = GClass1486.smethod_13("ChatRemoveForeign", false);
		GClass1486.gclass1491_58 = GClass1486.smethod_13("ComboBurst", false);
		GClass1486.gclass1491_59 = GClass1486.smethod_13("ComboFire", false);
		GClass1486.gclass1492_2 = GClass1486.smethod_16("ComboFireHeight", 3, int.MinValue, int.MaxValue);
		GClass1486.gclass1491_60 = GClass1486.smethod_13("ConfirmExit", false);
		GClass1486.gclass1491_114 = GClass1486.smethod_13("AutoSendNowPlaying", true);
		GClass1486.gclass1492_1 = GClass1486.smethod_18("CursorSize", 1.0, 0.10000000149011612, 2.0);
		GClass1486.gclass1491_115 = GClass1486.smethod_13("AutomaticCursorSizing", false);
		GClass1486.gclass1493_5 = GClass1486.smethod_16("DimLevel", 80, 0, GClass1187.bool_6 ? 90 : 100);
		GClass1486.gclass1491_119 = GClass1486.smethod_13("IHateHavingFun", false);
		GClass1486.gclass1493_18 = GClass1486.smethod_16("Display", 1, int.MinValue, int.MaxValue);
		GClass1486.gclass1491_61 = GClass1486.smethod_13("DisplayCityLocation", false);
		GClass1486.gclass1491_62 = GClass1486.smethod_13("DistanceSpacingEnabled", true);
		GClass1486.gclass1493_9 = GClass1486.smethod_16("EditorTip", 0, int.MinValue, int.MaxValue);
		GClass1486.gclass1491_63 = GClass1486.smethod_13("EditorVideo", true);
		GClass1486.gclass1491_64 = GClass1486.smethod_13("EditorDim", false);
		GClass1486.gclass1491_120 = GClass1486.smethod_13("EditorGrid", false);
		GClass1486.gclass1491_65 = GClass1486.smethod_13("EditorDefaultSkin", false);
		GClass1486.gclass1491_66 = GClass1486.smethod_13("EditorSnakingSliders", true);
		GClass1486.gclass1491_66.SubscribeChanged(new EventHandler(GClass1486.GClass1487.Instance.method_0));
		GClass1486.gclass1491_67 = GClass1486.smethod_13("EditorHitAnimations", false);
		GClass1486.gclass1491_68 = GClass1486.smethod_13("EditorFollowPoints", true);
		GClass1486.gclass1491_69 = GClass1486.smethod_13("EditorStacking", true);
		GClass1486.gclass1491_72 = GClass1486.smethod_13("ForceSliderRendering", false);
		GClass1486.gclass1491_73 = GClass1486.smethod_13("FpsCounter", false);
		GClass1486.gclass1491_130 = false;
		GClass1486.gclass1494_16 = GClass1486.smethod_11("GuideTips", string.Empty);
		GClass1486.gclass1491_70 = GClass1486.smethod_13("CursorRipple", false);
		GClass1486.gclass1494_18 = GClass1486.smethod_11("HighlightWords", string.Empty);
		GClass1486.gclass1491_74 = GClass1486.smethod_13("HighResolution", false);
		GClass1486.gclass1491_75 = GClass1486.smethod_13("HitLighting", true);
		GClass1486.gclass1491_76 = GClass1486.smethod_13("IgnoreBarline", false);
		GClass1486.gclass1491_77 = GClass1486.smethod_13("IgnoreBeatmapSamples", false);
		GClass1486.gclass1491_78 = GClass1486.smethod_13("IgnoreBeatmapSkins", false);
		GClass1486.gclass1494_19 = GClass1486.smethod_11("IgnoreList", string.Empty);
		GClass1486.gclass1491_79 = GClass1486.smethod_13("KeyOverlay", false);
		GClass1486.gclass1494_1 = GClass1486.smethod_11("Language", "unknown");
		GClass565.gclass1494_0 = GClass1486.smethod_10<GEnum149>("LastPlayMode", GEnum149.Osu, false);
		GClass1486.gclass1491_143 = GClass1486.smethod_13("AllowNowPlayingHighlights", false);
		GClass1486.gclass1494_20 = GClass1486.smethod_11("LastVersion", string.Empty);
		GClass1486.gclass1494_21 = GClass1486.smethod_11("LastVersionPermissionsFailed", string.Empty);
		GClass1486.gclass1491_80 = GClass1486.smethod_13("LoadSubmittedThread", true);
		GClass1486.gclass1493_19 = GClass1486.smethod_16("LobbyPlayMode", -1, int.MinValue, int.MaxValue);
		GClass1486.gclass1491_125 = GClass1486.smethod_13("ShowInterface", true);
		GClass1486.gclass1491_126 = GClass1486.smethod_13("ShowInterfaceDuringRelax", false);
		GClass1486.gclass1491_81 = GClass1486.smethod_13("LobbyShowExistingOnly", false);
		GClass1486.gclass1491_82 = GClass1486.smethod_13("LobbyShowFriendsOnly", false);
		GClass1486.gclass1491_83 = GClass1486.smethod_13("LobbyShowFull", false);
		GClass1486.gclass1491_84 = GClass1486.smethod_13("LobbyShowInProgress", true);
		GClass1486.gclass1491_85 = GClass1486.smethod_13("LobbyShowPassworded", true);
		GClass1486.gclass1491_86 = GClass1486.smethod_13("LogPrivateMessages", false);
		GClass1486.gclass1491_87 = GClass1486.smethod_13("LowResolution", false);
		GClass1486.gclass1493_12 = GClass1486.smethod_16("ManiaSpeed", 12, 1, 40);
		if (GClass1486.gclass1493_12.method_5() == 1)
		{
			GClass1486.gclass1493_12.method_6(12);
		}
		GClass1486.gclass1491_121 = GClass1486.smethod_13("UsePerBeatmapManiaSpeed", false);
		GClass1486.gclass1491_122 = GClass1486.smethod_13("ManiaSpeedBPMScale", false);
		GClass1486.gclass1493_13 = GClass1486.smethod_16("MenuTip", 0, int.MinValue, int.MaxValue);
		GClass1486.gclass1491_88 = GClass1486.smethod_13("MouseDisableButtons", false);
		GClass1486.gclass1491_89 = GClass1486.smethod_13("MouseDisableWheel", false);
		GClass1486.gclass1492_4 = GClass1486.smethod_18("MouseSpeed", 1.0, 0.1, 6.0);
		GClass1486.gclass1493_14 = GClass1486.smethod_16("Offset", 0, -300, 300);
		GClass1486.gclass1492_5 = GClass1486.smethod_18("ScoreMeterScale", 1.0, 0.5, (double)(GClass1187.bool_6 ? 10 : 5));
		GClass1486.gclass1492_3 = GClass1486.smethod_18("DistanceSpacing", 0.8, 0.1, 6.0);
		GClass1486.gclass1493_6 = GClass1486.smethod_16("EditorBeatDivisor", 1, 1, 16);
		GClass1486.gclass1493_7 = GClass1486.smethod_16("EditorGridSize", 32, 4, 32);
		GClass1486.gclass1493_8 = GClass1486.smethod_16("EditorGridSizeDesign", 32, 4, 32);
		GClass1486.gclass1493_10 = GClass1486.smethod_16("Height", 9999, (!GClass1187.bool_6) ? 480 : 0, 9999);
		GClass1486.gclass1493_16 = GClass1486.smethod_16("Width", 9999, (!GClass1187.bool_6) ? 640 : 0, 9999);
		GClass1486.gclass1493_11 = GClass1486.smethod_16("HeightFullscreen", 9999, 480, 9999);
		GClass1486.gclass1493_17 = GClass1486.smethod_16("WidthFullscreen", 9999, 640, 9999);
		GClass1486.gclass1493_4 = (GClass1187.bool_6 ? new GClass1493(60) : GClass1486.smethod_16("CustomFrameLimit", 240, 60, 999));
		GClass1486.gclass1491_90 = GClass1486.smethod_13("MsnIntegration", false);
		GClass1486.gclass1491_91 = GClass1486.smethod_13("MyPcSucks", false);
		GClass1486.gclass1491_92 = GClass1486.smethod_13("NotifyFriends", true);
		GClass1486.gclass1491_93 = GClass1486.smethod_13("NotifySubmittedThread", true);
		GClass1486.gclass1491_95 = GClass1486.smethod_13("PopupDuringGameplay", true);
		GClass1486.gclass1494_0 = GClass1486.smethod_10<GEnum198>("ProgressBarType", GEnum198.Pie, false);
		GClass1486.gclass1494_11 = GClass1486.smethod_10<GEnum218>("RankType", GEnum218.Top, false);
		GClass1486.gclass1493_15 = GClass1486.smethod_16("RefreshRate", 60, int.MinValue, int.MaxValue);
		GClass1486.gclass1491_123 = GClass1486.smethod_13("OverrideRefreshRate", GClass1486.gclass1493_15.method_5() != 60);
		GClass1486.gclass1494_12 = GClass1486.smethod_10<GEnum211>("ScaleMode", GEnum211.WidescreenConservative, false);
		GClass1486.gclass1491_98 = GClass1486.smethod_13("ScoreboardVisible", true);
		GClass1486.gclass1494_13 = GClass1486.smethod_10<GEnum163>("ScoreMeter", GClass1187.bool_6 ? GEnum163.Colour : GEnum163.Error, false);
		GClass1486.gclass1493_20 = GClass1486.smethod_16("ScreenshotId", 0, int.MinValue, int.MaxValue);
		GClass1486.gclass1491_127 = GClass1486.smethod_13("MenuSnow", false);
		GClass1486.gclass1491_128 = GClass1486.smethod_13("MenuTriangles", true);
		GClass1486.gclass1491_129 = GClass1486.smethod_13("SongSelectThumbnails", true);
		GClass1486.gclass1494_10 = GClass1486.smethod_10<GEnum228>("ScreenshotFormat", GEnum228.Jpg, false);
		GClass1486.gclass1491_99 = GClass1486.smethod_13("ShowReplayComments", false);
		GClass1486.gclass1491_100 = GClass1486.smethod_13("ShowSpectators", true);
		GClass1486.gclass1491_101 = GClass1486.smethod_13("ShowStoryboard", true);
		GClass1486.gclass1494_22 = GClass1486.smethod_11("Skin", "Default");
		GClass1486.gclass1491_104 = GClass1486.smethod_13("SkinSamples", true);
		GClass1486.gclass1491_105 = GClass1486.smethod_13("SkipTablet", false);
		GClass1486.gclass1491_106 = GClass1486.smethod_13("SnakingSliders", true);
		GClass1486.gclass1491_107 = GClass1486.smethod_13("SnakingOutSliders", false);
		GClass1486.gclass1491_108 = GClass1486.smethod_13("HighQualitySliders", false);
		GClass1486.gclass1491_109 = GClass1486.smethod_13("Tablet", false);
		GClass1486.gclass1491_111 = GClass1486.smethod_13("UpdatePending", false);
		GClass1486.gclass1491_112 = GClass1486.smethod_13("UseSkinCursor", false);
		GClass1486.gclass1494_9 = GClass1486.smethod_10<GEnum212>("SeasonalBackgrounds", GEnum212.Sometimes, false);
		GClass1486.gclass1491_113 = GClass1486.smethod_13("UseTaikoSkin", false);
		GClass1486.gclass1491_116 = GClass1486.smethod_13("Video", true);
		GClass1486.gclass1491_117 = GClass1486.smethod_13("Wiimote", false);
		GClass1486.gclass1491_118 = GClass1486.smethod_13("YahooIntegration", false);
		GClass1486.gclass1491_132 = GClass1486.smethod_13("ForceFrameFlush", false);
		GClass1486.gclass1491_131 = GClass1486.smethod_13("DetectPerformanceIssues", true);
		GClass1486.gclass1491_131.SubscribeChanged(delegate(object sender, EventArgs e)
		{
			GClass1187.gclass1187_0.gclass1410_0.bool_0 = GClass1486.gclass1491_131;
		});
		GClass1486.gclass1491_124 = (GClass1187.bool_6 ? new GClass1491(false) : GClass1486.smethod_13("Fullscreen", true));
		GClass1486.gclass1491_138 = GClass1486.smethod_13("MenuMusic", true);
		GClass1486.gclass1491_139 = GClass1486.smethod_13("MenuVoice", true);
		GClass1486.gclass1491_102 = GClass1486.smethod_13("MenuParallax", true);
		GClass1486.gclass1491_135 = GClass1486.smethod_13("RawInput", false);
		GClass1486.gclass1491_141 = GClass1486.smethod_13("AbsoluteToOsuWindow", GClass1486.gclass1491_135.method_0());
		GClass1486.gclass1494_25 = GClass1486.smethod_10<GEnum208>("ConfineMouse", GClass1486.smethod_14("ConfineMouseToFullscreen", true) ? GEnum208.Fullscreen : GEnum208.Never, false);
		GClass1486.gclass1491_136 = GClass1486.smethod_13("ShowMenuTips", true);
		GClass1486.gclass1491_140 = GClass1486.smethod_13("HiddenShowFirstApproach", true);
		GClass1486.gclass1491_53 = GClass1486.smethod_13("ComboColourSliderBall", true);
		GClass1486.gclass1491_137 = GClass1486.smethod_13("AlternativeChatFont", false);
		GClass1486.gclass1491_137.SubscribeChanged(new EventHandler(GClass1486.GClass1487.Instance.method_1));
		GClass1486.gclass1276_0 = null;
		GClass1486.dictionary_0["Password"] = string.Empty;
		GClass1486.gclass1494_24 = GClass1486.smethod_11("CredentialEndpoint", string.Empty);
		GClass1486.gclass1494_23 = GClass1486.smethod_11("Username", string.Empty);
		GClass1486.gclass1492_7 = GClass1486.smethod_18("DisplayStarsMaximum", 10.0, 0.0, 10.0);
		GClass1486.gclass1492_7.SubscribeChanged(delegate(object sender, EventArgs e)
		{
			if (GClass1486.gclass1492_7.GetValue() < GClass1486.gclass1492_6.GetValue())
			{
				GClass1486.gclass1492_6.SetValue(GClass1486.gclass1492_7.GetValue());
			}
		});
		GClass1486.gclass1492_6 = GClass1486.smethod_18("DisplayStarsMinimum", 0.0, 0.0, 10.0);
		GClass1486.gclass1492_6.SubscribeChanged(new EventHandler(GClass1486.GClass1487.Instance.method_2));
		GClass1486.gclass1494_17 = GClass1486.smethod_11("AudioDevice", string.Empty);
		GClass1486.gclass1494_17.SubscribeChanged(new EventHandler(GClass1486.GClass1487.Instance.method_3));
		GClass1486.gclass1491_134 = GClass1486.smethod_13("LowLatencyAudio", false);
		GClass1486.gclass1491_134.SubscribeChanged(delegate(object sender, EventArgs e)
		{
			GClass1519.smethod_15(GClass1486.gclass1494_17.GetValue(), true);
			if (Class160.NeedsRestart)
			{
				GClass1233.smethod_4("Restart nekiosu to switch the audio engine.", GStruct88.Orange, 5000, null);
			}
		});
		GClass1486.gclass1491_133 = GClass1486.smethod_13("AudioCompatibility", false);
		GClass1486.gclass1491_133.SubscribeChanged(delegate(object sender, EventArgs e)
		{
			if (!GClass1519.smethod_15(GClass1486.gclass1494_17.GetValue(), true))
			{
				GClass1486.gclass1491_133.method_1(!GClass1486.gclass1491_133.method_0());
			}
		});
		GClass1486.gclass1494_28 = GClass1486.smethod_10<GEnum118>("_ReleaseStream", GEnum118.Stable40, true);
		GClass1486.gclass1493_22 = GClass1486.smethod_16("_UpdateFailCount", 0, int.MinValue, int.MaxValue);
		GClass1486.gclass1494_28.SubscribeChanged(new EventHandler(GClass1486.GClass1487.Instance.method_4));
		GClass1486.gclass1491_114.SubscribeChanged(delegate(object sender, EventArgs e)
		{
			if (GClass1486.gclass1491_114.method_0())
			{
				GClass1486.gclass1491_100.method_1(true);
			}
		});
		GClass1486.gclass1491_100.SubscribeChanged(new EventHandler(GClass1486.GClass1487.Instance.method_5));
		GClass1486.gclass1492_1.SubscribeChanged(new EventHandler(GClass1486.GClass1487.Instance.method_6));
		GClass1486.gclass1491_96 = GClass1486.smethod_13("SavePassword", GClass1486.gclass1276_0 != null);
		GClass1486.gclass1491_97 = GClass1486.smethod_13("SaveUsername", true);
		GClass1486.gclass1491_97.SubscribeChanged(delegate(object sender, EventArgs e)
		{
			GClass1486.dictionary_0["Username"] = GClass1486.gclass1494_23;
		});
		GClass1486.gclass1491_122.SubscribeChanged(new EventHandler(GClass1486.GClass1487.Instance.method_7));
		GClass1486.gclass1491_121.SubscribeChanged(delegate(object sender, EventArgs e)
		{
			if (!GClass1486.gclass1491_121.method_0())
			{
				GClass1507.list_0.ForEach(new Action<GClass1051>(GClass1486.GClass1487.Instance.method_9));
			}
		});
		if (!GClass1486.gclass1491_96)
		{
			GClass1486.dictionary_0["Password"] = string.Empty;
		}
		if (GClass1486.gclass1494_24.GetValue() != GClass527.string_3)
		{
			GClass1486.dictionary_0["Password"] = string.Empty;
			GClass1486.gclass1276_0 = null;
			GClass1486.bool_0 = true;
		}
		GClass1486.gclass1494_26 = GClass1486.smethod_10<GEnum123>("TreeSortMode", GEnum123.Search, false);
		GClass1486.gclass1494_27 = GClass1486.smethod_10<GEnum125>("TreeSortMode2", GEnum125.Title, false);
		GClass1486.gclass1494_18.SubscribeChanged(new EventHandler(GClass1486.GClass1487.Instance.method_10));
		GClass1328.smethod_33();
		GClass1486.gclass1491_0.SubscribeChanged(new EventHandler(GClass1486.GClass1487.Instance.method_11));
		GClass1486.gclass1494_1.SubscribeChanged(new EventHandler(GClass1486.GClass1487.Instance.method_12));
		GClass1486.gclass1491_135.SubscribeChanged(new EventHandler(GClass1486.GClass1487.Instance.method_14));
		GClass1486.gclass1491_109.SubscribeChanged(delegate(object sender, EventArgs e)
		{
			GClass1601 gclass3 = GClass1328.smethod_26(typeof(GClass1601)) as GClass1601;
			if (GClass1486.gclass1491_109.method_0() && gclass3 == null)
			{
				gclass3 = new GClass1601();
				if (!GClass1328.smethod_27(gclass3))
				{
					GClass1486.gclass1491_109.method_1(false);
					gclass3 = null;
				}
			}
			if (gclass3 != null)
			{
				gclass3.method_0(GClass1486.gclass1491_109.method_0());
			}
		});
		GClass1486.gclass1492_4.SubscribeChanged(new EventHandler(GClass1486.GClass1487.Instance.method_15));
		GClass1486.gclass1491_124.SubscribeChanged(new EventHandler(GClass1486.GClass1487.Instance.method_16));
		GClass1486.gclass1491_142 = (GClass1187.bool_6 ? new GClass1491(false) : GClass1486.smethod_13("Letterboxing", GClass1486.gclass1491_124.method_0()));
		GClass1486.gclass1491_142.SubscribeChanged(new EventHandler(GClass1486.GClass1487.Instance.method_17));
		GClass1486.gclass1493_23 = GClass1486.smethod_16("LetterboxPositionX", 0, -100, 100);
		GClass1492 gclass = GClass1486.gclass1493_23;
		EventHandler eventHandler_;
		if ((eventHandler_ = GClass1486.<>O.<0>__RefreshClientBounds) == null)
		{
			eventHandler_ = (GClass1486.<>O.<0>__RefreshClientBounds = new EventHandler(GClass1187.smethod_24));
		}
		gclass.SubscribeChanged(eventHandler_);
		GClass1486.gclass1493_24 = GClass1486.smethod_16("LetterboxPositionY", 0, -100, 100);
		GClass1492 gclass2 = GClass1486.gclass1493_24;
		EventHandler eventHandler_2;
		if ((eventHandler_2 = GClass1486.<>O.<0>__RefreshClientBounds) == null)
		{
			eventHandler_2 = (GClass1486.<>O.<0>__RefreshClientBounds = new EventHandler(GClass1187.smethod_24));
		}
		gclass2.SubscribeChanged(eventHandler_2);
		GClass1486.gclass1494_29 = (GClass1187.bool_6 ? new GClass1494<GEnum209>(GEnum209.Custom) : GClass1486.smethod_10<GEnum209>("FrameSync", GEnum209.Limit120, false));
		GClass1486.gclass1494_29.SubscribeChanged(new EventHandler(GClass1486.GClass1487.Instance.method_18));
		GClass1486.gclass1494_30 = GClass1486.smethod_10<GEnum210>("MenuFrameRate", GEnum210.Double, false);
		GClass1486.gclass1491_49.SubscribeChanged(new EventHandler(GClass1486.GClass1487.Instance.method_19));
		GClass1486.gclass1491_50.SubscribeChanged(new EventHandler(GClass1486.GClass1487.Instance.method_20));
		bool bool_ = false;
		string a = GClass1486.gclass1494_1;
		if (a == "zh" || a == "ja" || a == "ko")
		{
			bool_ = true;
		}
		GClass1486.gclass1491_103 = GClass1486.smethod_13("ShowUnicode", bool_);
		GClass1486.gclass1491_94 = GClass1486.smethod_13("PermanentSongInfo", false);
		GClass1486.gclass1491_110 = GClass1486.smethod_13("Ticker", false);
		GClass1486.gclass1491_110.SubscribeChanged(new EventHandler(GClass1486.GClass1487.Instance.method_21));
		GClass1486.gclass1491_2.SubscribeChanged(new EventHandler(GClass1486.GClass1487.Instance.method_22));
		GClass1486.gclass1491_144 = GClass1486.smethod_13("CompatibilityContext", false);
		GClass1486.gclass1491_145 = GClass1486.smethod_13("CanForceOptimusCompatibility", true);
		GClass1486.gclass1491_146 = GClass1486.smethod_13("MinimiseOnAltTabFullscreen", true);
		GClass1486.gclass1491_147 = GClass1486.smethod_13("DrawReplayPointer", false);
		GClass1486.smethod_3();
		GClass1338.smethod_13(false);
		if (GClass1486.bool_0)
		{
			GClass1486.smethod_5();
			GClass1486.bool_0 = false;
		}
	}

	// Token: 0x06004F8E RID: 20366 RVA: 0x001FE760 File Offset: 0x001FC960
	private static void smethod_3()
	{
		if (GClass1486.gclass1491_91)
		{
			GClass1486.gclass1491_59 = false;
			GClass1486.gclass1491_49 = false;
			GClass1486.gclass1491_50 = false;
			GClass1486.gclass1491_75 = false;
			GClass1486.gclass1491_58 = false;
			GClass1486.gclass1491_106 = false;
		}
	}

	// Token: 0x06004F8F RID: 20367 RVA: 0x001FE7BC File Offset: 0x001FC9BC
	private static void smethod_4(string string_1)
	{
		if (!File.Exists(string_1))
		{
			return;
		}
		List<string> list = new List<string>();
		int num = 1;
		for (;;)
		{
			try
			{
				list.Clear();
				using (StreamReader streamReader = File.OpenText(string_1))
				{
					while (!streamReader.EndOfStream)
					{
						list.Add(streamReader.ReadLine());
					}
				}
				break;
			}
			catch (IOException obj) when (num < 5)
			{
				Thread.Sleep(50);
			}
			num++;
		}
		foreach (string text in list)
		{
			int num2 = text.IndexOf('=');
			if (text.Length != 0 && text[0] != '#' && num2 >= 0)
			{
				string key = text.Substring(0, num2).Trim();
				string value = text.Remove(0, num2 + 1).Trim();
				GClass1486.dictionary_0[key] = value;
			}
		}
	}

	// Token: 0x06004F90 RID: 20368 RVA: 0x001FE8E0 File Offset: 0x001FCAE0
	internal static void smethod_5()
	{
		object object_ = GClass1490.object_0;
		lock (object_)
		{
			GClass1486.gclass1494_24.SetValue(GClass527.string_3 ?? string.Empty);
			if (GClass1486.gclass1491_96 && GClass1486.gclass1276_0 != null)
			{
				try
				{
					GClass1486.dictionary_0["Password"] = GClass1486.gclass1276_0.method_0(GEnum180.Encrypted);
					goto IL_8C;
				}
				catch (Exception exception_)
				{
					GClass1479.smethod_3(exception_, "unable to save password", GEnum206.Runtime);
					GClass1486.dictionary_0["Password"] = string.Empty;
					goto IL_8C;
				}
			}
			GClass1486.dictionary_0["Password"] = string.Empty;
			IL_8C:
			GClass1338.smethod_14();
			if (!GClass1187.bool_6 || GClass1187.bool_7)
			{
				if (!Directory.Exists(GClass527.smethod_3()))
				{
					Directory.CreateDirectory(GClass527.smethod_3());
				}
				if (GClass1490.dictionary_0 != null)
				{
					try
					{
						foreach (KeyValuePair<string, string> keyValuePair in GClass1490.dictionary_0.ToArray<KeyValuePair<string, string>>())
						{
							if (keyValuePair.Key.StartsWith("h_", StringComparison.Ordinal))
							{
								GClass1486.dictionary_0[keyValuePair.Key] = keyValuePair.Value;
							}
						}
					}
					catch
					{
					}
				}
				GClass1486.smethod_7(GClass515.smethod_1(GClass1486.smethod_0()), false);
				GClass1486.smethod_7(GClass515.smethod_0("osu!.cfg"), true);
			}
		}
	}

	// Token: 0x06004F91 RID: 20369 RVA: 0x001FEA7C File Offset: 0x001FCC7C
	internal static void smethod_6()
	{
		List<string> list = new List<string>();
		foreach (string text in GClass1486.dictionary_0.Keys)
		{
			if (text.StartsWith("h_"))
			{
				list.Add(text);
			}
		}
		foreach (string key in list)
		{
			GClass1486.dictionary_0.Remove(key);
		}
		GClass1486.smethod_5();
	}

	// Token: 0x06004F92 RID: 20370 RVA: 0x001FEB34 File Offset: 0x001FCD34
	private static bool smethod_7(string string_1, bool bool_1)
	{
		bool result;
		try
		{
			Stream stream = new GStream17(string_1);
			try
			{
				StreamWriter streamWriter = new StreamWriter(stream);
				try
				{
					if (!bool_1)
					{
						string arg = string.IsNullOrEmpty(GClass1486.gclass1494_23.GetValue()) ? Environment.UserName : GClass1486.gclass1494_23.GetValue();
						streamWriter.WriteLine("# " + GClass1311.smethod_0(GEnum116.ConfigManager_OsuConfigurationFor0), arg);
						streamWriter.WriteLine("# " + GClass1311.smethod_0(GEnum116.ConfigManager_LastUpdatedOn0), DateTime.Now.ToLongDateString());
						streamWriter.WriteLine();
						streamWriter.WriteLine("# " + GClass1311.smethod_0(GEnum116.ConfigManager_DoNotShare));
						streamWriter.WriteLine("# " + GClass1311.smethod_0(GEnum116.ConfigManager_DoNotShare2));
						streamWriter.WriteLine();
					}
					foreach (KeyValuePair<string, object> keyValuePair in GClass1486.dictionary_0)
					{
						if (bool_1 == keyValuePair.Key.Contains("_"))
						{
							streamWriter.WriteLine("{0} = {1}", keyValuePair.Key, keyValuePair.Value.ToString().Replace("\n", string.Empty).Replace("\r", string.Empty));
						}
					}
				}
				finally
				{
					((IDisposable)streamWriter).Dispose();
				}
			}
			finally
			{
				((IDisposable)stream).Dispose();
			}
			return true;
		}
		catch
		{
			result = false;
		}
		return result;
	}

	// Token: 0x06004F93 RID: 20371 RVA: 0x00037585 File Offset: 0x00035785
	internal static bool smethod_8(GEnum213 genum213_0)
	{
		return GClass1486.gclass1494_16.GetValue().Length > (int)genum213_0 && GClass1486.gclass1494_16.GetValue()[(int)genum213_0] == '1';
	}

	// Token: 0x06004F94 RID: 20372 RVA: 0x001FED00 File Offset: 0x001FCF00
	internal static void smethod_9(GEnum213 genum213_0, bool bool_1)
	{
		while (GClass1486.gclass1494_16.GetValue().Length <= (int)genum213_0)
		{
			GClass1494<string> gclass = GClass1486.gclass1494_16;
			gclass.SetValue(gclass.GetValue() + "0");
		}
		GClass1486.gclass1494_16.SetValue(GClass1486.gclass1494_16.GetValue().Remove((int)genum213_0, 1).Insert((int)genum213_0, bool_1 ? "1" : "0"));
	}

	// Token: 0x06004F95 RID: 20373 RVA: 0x001FED6C File Offset: 0x001FCF6C
	private static GClass1494<T> smethod_10<T>(string string_1, T gparam_0, bool bool_1) where T : IComparable
	{
		T gparam_ = gparam_0;
		int num = 0;
		object obj;
		if (GClass1486.dictionary_0.TryGetValue(string_1, out obj))
		{
			if (typeof(T).IsEnum)
			{
				if (int.TryParse(obj.ToString(), NumberStyles.Any, GClass1187.numberFormatInfo_0, out num))
				{
					if (!bool_1)
					{
						gparam_ = (T)((object)num);
						goto IL_77;
					}
					goto IL_77;
				}
				else
				{
					try
					{
						gparam_ = (T)((object)Enum.Parse(typeof(T), obj.ToString(), true));
						goto IL_77;
					}
					catch
					{
						goto IL_77;
					}
				}
			}
			gparam_ = (T)((object)obj);
		}
		IL_77:
		GClass1494<T> gclass = new GClass1494<T>(gparam_);
		gclass.SetConfigurationKey(string_1);
		gclass.gparam_1 = gparam_0;
		GClass1494<T> gclass2 = gclass;
		GClass1486.dictionary_0[string_1] = gclass2;
		return gclass2;
	}

	// Token: 0x06004F96 RID: 20374 RVA: 0x000375AF File Offset: 0x000357AF
	private static GClass1494<string> smethod_11(string string_1, string string_2)
	{
		return GClass1486.smethod_10<string>(string_1, string_2, false);
	}

	// Token: 0x06004F97 RID: 20375 RVA: 0x001FEE24 File Offset: 0x001FD024
	private static string smethod_12(string string_1, string string_2)
	{
		string result = string_2;
		object obj;
		if (GClass1486.dictionary_0.TryGetValue(string_1, out obj))
		{
			result = obj.ToString();
		}
		return result;
	}

	// Token: 0x06004F98 RID: 20376 RVA: 0x001FEE4C File Offset: 0x001FD04C
	private static GClass1491 smethod_13(string string_1, bool bool_1)
	{
		GClass1491 gclass = new GClass1491(GClass1486.smethod_14(string_1, bool_1));
		gclass.bool_1 = bool_1;
		gclass.SetConfigurationKey(string_1);
		GClass1491 gclass2 = gclass;
		GClass1486.dictionary_0[string_1] = gclass2;
		return gclass2;
	}

	// Token: 0x06004F99 RID: 20377 RVA: 0x001FEE84 File Offset: 0x001FD084
	private static bool smethod_14(string string_1, bool bool_1)
	{
		int num = 0;
		bool result = bool_1;
		object obj;
		if (GClass1486.dictionary_0.TryGetValue(string_1, out obj) && int.TryParse(obj.ToString(), NumberStyles.Any, GClass1187.numberFormatInfo_0, out num))
		{
			result = (num == 1);
		}
		return result;
	}

	// Token: 0x06004F9A RID: 20378 RVA: 0x001FEEC4 File Offset: 0x001FD0C4
	private static GClass1491 smethod_15(string string_1, string string_2, bool bool_1)
	{
		if (GClass1486.dictionary_0.ContainsKey(string_1))
		{
			bool bool_2 = GClass1486.smethod_14(string_1, bool_1);
			GClass1486.dictionary_0.Remove(string_1);
			GClass1486.dictionary_0.Remove(string_2);
			return GClass1486.smethod_13(string_2, bool_2);
		}
		return GClass1486.smethod_13(string_2, bool_1);
	}

	// Token: 0x06004F9B RID: 20379 RVA: 0x001FEF10 File Offset: 0x001FD110
	private static GClass1493 smethod_16(string string_1, int int_0, int int_1, int int_2)
	{
		GClass1493 gclass = new GClass1493(GClass1486.smethod_17(string_1, int_0));
		gclass.method_1((double)int_1);
		gclass.method_3((double)int_2);
		gclass.method_8(int_0);
		GClass1493 gclass2 = gclass;
		GClass1486.dictionary_0[string_1] = gclass2;
		return gclass2;
	}

	// Token: 0x06004F9C RID: 20380 RVA: 0x001FEF50 File Offset: 0x001FD150
	private static int smethod_17(string string_1, int int_0)
	{
		int result = int_0;
		object obj;
		if (GClass1486.dictionary_0.TryGetValue(string_1, out obj) && !int.TryParse(obj.ToString(), NumberStyles.Any, GClass1187.numberFormatInfo_0, out result))
		{
			result = int_0;
		}
		return result;
	}

	// Token: 0x06004F9D RID: 20381 RVA: 0x001FEF8C File Offset: 0x001FD18C
	private static GClass1492 smethod_18(string string_1, double double_0, double double_1, double double_2)
	{
		GClass1492 gclass = new GClass1492(GClass1486.smethod_19(string_1, double_0));
		gclass.method_1(double_1);
		gclass.method_3(double_2);
		gclass.double_3 = double_0;
		GClass1492 gclass2 = gclass;
		GClass1486.dictionary_0[string_1] = gclass2;
		return gclass2;
	}

	// Token: 0x06004F9E RID: 20382 RVA: 0x001FEFC8 File Offset: 0x001FD1C8
	private static double smethod_19(string string_1, double double_0)
	{
		double result = double_0;
		object obj;
		if (GClass1486.dictionary_0.TryGetValue(string_1, out obj) && !double.TryParse(obj.ToString(), NumberStyles.Any, GClass1187.numberFormatInfo_0, out result))
		{
			result = double_0;
		}
		return result;
	}

	// Token: 0x06004F9F RID: 20383 RVA: 0x000375B9 File Offset: 0x000357B9
	internal static void smethod_20()
	{
		GClass1486.smethod_4(GClass515.smethod_0("osu!.cfg"));
	}

	// Token: 0x06004FA0 RID: 20384 RVA: 0x001FF004 File Offset: 0x001FD204
	internal static void smethod_21()
	{
		foreach (string text in new List<string>(GClass1486.dictionary_0.Keys))
		{
			if (text.StartsWith("h_"))
			{
				GClass1486.dictionary_0.Remove(text);
			}
		}
		GClass1486.smethod_5();
	}

	// Token: 0x04003B8E RID: 15246
	internal static readonly Dictionary<string, object> dictionary_0 = new Dictionary<string, object>();

	// Token: 0x04003B8F RID: 15247
	internal static GClass1491 gclass1491_0;

	// Token: 0x04003B90 RID: 15248
	internal static GClass1494<GEnum198> gclass1494_0;

	// Token: 0x04003B91 RID: 15249
	internal static GClass1494<string> gclass1494_1;

	// Token: 0x04003B92 RID: 15250
	internal static GClass1491 gclass1491_1;

	// Token: 0x04003B93 RID: 15251
	internal static GClass1491 gclass1491_2;

	// Token: 0x04003B94 RID: 15252
	internal static GClass1491 gclass1491_3;

	// Token: 0x04003B95 RID: 15253
	internal static GClass1491 gclass1491_4;

	// Token: 0x04003B96 RID: 15254
	internal static GClass1494<string> gclass1494_2;

	// Token: 0x04003B97 RID: 15255
	internal static GClass1491 gclass1491_5;

	// Token: 0x04003B98 RID: 15256
	internal static GClass1491 gclass1491_6;

	// Token: 0x04003B99 RID: 15257
	internal static GClass1491 gclass1491_7;

	// Token: 0x04003B9A RID: 15258
	internal static GClass1491 gclass1491_8;

	// Token: 0x04003B9B RID: 15259
	internal static GClass1491 gclass1491_9;

	// Token: 0x04003B9C RID: 15260
	internal static GClass1491 gclass1491_10;

	// Token: 0x04003B9D RID: 15261
	internal static GClass1491 gclass1491_11;

	// Token: 0x04003B9E RID: 15262
	internal static GClass1491 gclass1491_12;

	// Token: 0x04003B9F RID: 15263
	internal static GClass1491 gclass1491_13;

	// Token: 0x04003BA0 RID: 15264
	internal static GClass1491 gclass1491_14;

	// Token: 0x04003BA1 RID: 15265
	internal static GClass1491 gclass1491_15;

	// Token: 0x04003BA2 RID: 15266
	internal static GClass1491 gclass1491_16;

	// Token: 0x04003BA3 RID: 15267
	internal static GClass1491 gclass1491_17;

	// Token: 0x04003BA4 RID: 15268
	internal static GClass1491 gclass1491_18;

	// Token: 0x04003BA5 RID: 15269
	internal static GClass1491 gclass1491_19;

	// Token: 0x04003BA6 RID: 15270
	internal static GClass1493 gclass1493_0;

	// Token: 0x04003BA7 RID: 15271
	internal static GClass1493 gclass1493_1;

	// Token: 0x04003BA8 RID: 15272
	internal static GClass1491 gclass1491_20;

	// Token: 0x04003BA9 RID: 15273
	internal static GClass1491 gclass1491_21;

	// Token: 0x04003BAA RID: 15274
	internal static GClass1491 gclass1491_22;

	// Token: 0x04003BAB RID: 15275
	internal static GClass1491 gclass1491_23;

	// Token: 0x04003BAC RID: 15276
	internal static GClass1491 gclass1491_24;

	// Token: 0x04003BAD RID: 15277
	internal static GClass1491 gclass1491_25;

	// Token: 0x04003BAE RID: 15278
	internal static GClass1491 gclass1491_26;

	// Token: 0x04003BAF RID: 15279
	internal static GClass1493 gclass1493_2;

	// Token: 0x04003BB0 RID: 15280
	internal static GClass1491 gclass1491_27;

	// Token: 0x04003BB1 RID: 15281
	internal static GClass1491 gclass1491_28;

	// Token: 0x04003BB2 RID: 15282
	internal static GClass1491 gclass1491_29;

	// Token: 0x04003BB3 RID: 15283
	internal static GClass1491 gclass1491_30;

	// Token: 0x04003BB4 RID: 15284
	internal static GClass1491 gclass1491_31;

	// Token: 0x04003BB5 RID: 15285
	internal static GClass1491 gclass1491_32;

	// Token: 0x04003BB6 RID: 15286
	internal static GClass1491 gclass1491_33;

	// Token: 0x04003BB7 RID: 15287
	internal static GClass1491 gclass1491_34;

	// Token: 0x04003BB8 RID: 15288
	internal static GClass1491 gclass1491_35;

	// Token: 0x04003BB9 RID: 15289
	internal static GClass1491 gclass1491_36;

	// Token: 0x04003BBA RID: 15290
	internal static GClass1493 gclass1493_3;

	// Token: 0x04003BBB RID: 15291
	internal static GClass1492 gclass1492_0;

	// Token: 0x04003BBC RID: 15292
	internal static GClass1494<string> gclass1494_3;

	// Token: 0x04003BBD RID: 15293
	internal static GClass1494<string> gclass1494_4;

	// Token: 0x04003BBE RID: 15294
	internal static GClass1494<string> gclass1494_5;

	// Token: 0x04003BBF RID: 15295
	internal static GClass1491 gclass1491_37;

	// Token: 0x04003BC0 RID: 15296
	internal static GClass1491 gclass1491_38;

	// Token: 0x04003BC1 RID: 15297
	internal static GClass1494<string> gclass1494_6;

	// Token: 0x04003BC2 RID: 15298
	internal static GClass1491 gclass1491_39;

	// Token: 0x04003BC3 RID: 15299
	internal static GClass1491 gclass1491_40;

	// Token: 0x04003BC4 RID: 15300
	internal static GClass1491 gclass1491_41;

	// Token: 0x04003BC5 RID: 15301
	internal static GClass1491 gclass1491_42;

	// Token: 0x04003BC6 RID: 15302
	internal static GClass1491 gclass1491_43;

	// Token: 0x04003BC7 RID: 15303
	internal static GClass1491 gclass1491_44;

	// Token: 0x04003BC8 RID: 15304
	internal static GClass1491 gclass1491_45;

	// Token: 0x04003BC9 RID: 15305
	internal static GClass1494<string> gclass1494_7;

	// Token: 0x04003BCA RID: 15306
	internal static GClass1494<string> gclass1494_8;

	// Token: 0x04003BCB RID: 15307
	internal static GClass1491 gclass1491_46;

	// Token: 0x04003BCC RID: 15308
	internal static GClass1491 gclass1491_47;

	// Token: 0x04003BCD RID: 15309
	internal static GClass1491 gclass1491_48;

	// Token: 0x04003BCE RID: 15310
	internal static GClass1491 gclass1491_49;

	// Token: 0x04003BCF RID: 15311
	internal static GClass1491 gclass1491_50;

	// Token: 0x04003BD0 RID: 15312
	internal static GClass1491 gclass1491_51;

	// Token: 0x04003BD1 RID: 15313
	internal static GClass1491 gclass1491_52;

	// Token: 0x04003BD2 RID: 15314
	internal static GClass1491 gclass1491_53;

	// Token: 0x04003BD3 RID: 15315
	internal static GClass1491 gclass1491_54;

	// Token: 0x04003BD4 RID: 15316
	internal static GClass1491 gclass1491_55;

	// Token: 0x04003BD5 RID: 15317
	internal static GClass1491 gclass1491_56;

	// Token: 0x04003BD6 RID: 15318
	internal static GClass1491 gclass1491_57;

	// Token: 0x04003BD7 RID: 15319
	internal static GClass1491 gclass1491_58;

	// Token: 0x04003BD8 RID: 15320
	internal static GClass1491 gclass1491_59;

	// Token: 0x04003BD9 RID: 15321
	internal static GClass1491 gclass1491_60;

	// Token: 0x04003BDA RID: 15322
	internal static GClass1491 gclass1491_61;

	// Token: 0x04003BDB RID: 15323
	internal static GClass1491 gclass1491_62;

	// Token: 0x04003BDC RID: 15324
	internal static GClass1491 gclass1491_63;

	// Token: 0x04003BDD RID: 15325
	internal static GClass1491 gclass1491_64;

	// Token: 0x04003BDE RID: 15326
	internal static GClass1491 gclass1491_65;

	// Token: 0x04003BDF RID: 15327
	internal static GClass1491 gclass1491_66;

	// Token: 0x04003BE0 RID: 15328
	internal static GClass1491 gclass1491_67;

	// Token: 0x04003BE1 RID: 15329
	internal static GClass1491 gclass1491_68;

	// Token: 0x04003BE2 RID: 15330
	internal static GClass1491 gclass1491_69;

	// Token: 0x04003BE3 RID: 15331
	internal static GClass1491 gclass1491_70;

	// Token: 0x04003BE4 RID: 15332
	internal static GClass1491 gclass1491_71;

	// Token: 0x04003BE5 RID: 15333
	internal static GClass1491 gclass1491_72;

	// Token: 0x04003BE6 RID: 15334
	internal static GClass1491 gclass1491_73;

	// Token: 0x04003BE7 RID: 15335
	internal static GClass1491 gclass1491_74;

	// Token: 0x04003BE8 RID: 15336
	internal static GClass1491 gclass1491_75;

	// Token: 0x04003BE9 RID: 15337
	internal static GClass1491 gclass1491_76;

	// Token: 0x04003BEA RID: 15338
	internal static GClass1491 gclass1491_77;

	// Token: 0x04003BEB RID: 15339
	internal static GClass1491 gclass1491_78;

	// Token: 0x04003BEC RID: 15340
	internal static GClass1491 gclass1491_79;

	// Token: 0x04003BED RID: 15341
	internal static GClass1491 gclass1491_80;

	// Token: 0x04003BEE RID: 15342
	internal static GClass1491 gclass1491_81;

	// Token: 0x04003BEF RID: 15343
	internal static GClass1491 gclass1491_82;

	// Token: 0x04003BF0 RID: 15344
	internal static GClass1491 gclass1491_83;

	// Token: 0x04003BF1 RID: 15345
	internal static GClass1491 gclass1491_84;

	// Token: 0x04003BF2 RID: 15346
	internal static GClass1491 gclass1491_85;

	// Token: 0x04003BF3 RID: 15347
	internal static GClass1491 gclass1491_86;

	// Token: 0x04003BF4 RID: 15348
	internal static GClass1491 gclass1491_87;

	// Token: 0x04003BF5 RID: 15349
	internal static GClass1491 gclass1491_88;

	// Token: 0x04003BF6 RID: 15350
	internal static GClass1491 gclass1491_89;

	// Token: 0x04003BF7 RID: 15351
	internal static GClass1491 gclass1491_90;

	// Token: 0x04003BF8 RID: 15352
	internal static GClass1491 gclass1491_91;

	// Token: 0x04003BF9 RID: 15353
	internal static GClass1491 gclass1491_92;

	// Token: 0x04003BFA RID: 15354
	internal static GClass1491 gclass1491_93;

	// Token: 0x04003BFB RID: 15355
	internal static GClass1491 gclass1491_94;

	// Token: 0x04003BFC RID: 15356
	internal static GClass1491 gclass1491_95;

	// Token: 0x04003BFD RID: 15357
	internal static GClass1491 gclass1491_96;

	// Token: 0x04003BFE RID: 15358
	internal static GClass1491 gclass1491_97;

	// Token: 0x04003BFF RID: 15359
	internal static GClass1491 gclass1491_98;

	// Token: 0x04003C00 RID: 15360
	internal static GClass1491 gclass1491_99;

	// Token: 0x04003C01 RID: 15361
	internal static GClass1491 gclass1491_100;

	// Token: 0x04003C02 RID: 15362
	internal static GClass1491 gclass1491_101;

	// Token: 0x04003C03 RID: 15363
	internal static GClass1491 gclass1491_102;

	// Token: 0x04003C04 RID: 15364
	internal static GClass1491 gclass1491_103;

	// Token: 0x04003C05 RID: 15365
	internal static GClass1491 gclass1491_104;

	// Token: 0x04003C06 RID: 15366
	internal static GClass1491 gclass1491_105;

	// Token: 0x04003C07 RID: 15367
	internal static GClass1491 gclass1491_106;

	// Token: 0x04003C08 RID: 15368
	internal static GClass1491 gclass1491_107;

	// Token: 0x04003C09 RID: 15369
	internal static GClass1491 gclass1491_108;

	// Token: 0x04003C0A RID: 15370
	internal static GClass1491 gclass1491_109;

	// Token: 0x04003C0B RID: 15371
	internal static GClass1491 gclass1491_110;

	// Token: 0x04003C0C RID: 15372
	internal static GClass1491 gclass1491_111;

	// Token: 0x04003C0D RID: 15373
	internal static GClass1491 gclass1491_112;

	// Token: 0x04003C0E RID: 15374
	internal static GClass1494<GEnum212> gclass1494_9;

	// Token: 0x04003C0F RID: 15375
	internal static GClass1491 gclass1491_113;

	// Token: 0x04003C10 RID: 15376
	internal static GClass1491 gclass1491_114;

	// Token: 0x04003C11 RID: 15377
	internal static GClass1492 gclass1492_1;

	// Token: 0x04003C12 RID: 15378
	internal static GClass1491 gclass1491_115;

	// Token: 0x04003C13 RID: 15379
	internal static GClass1491 gclass1491_116;

	// Token: 0x04003C14 RID: 15380
	internal static GClass1491 gclass1491_117;

	// Token: 0x04003C15 RID: 15381
	internal static GClass1491 gclass1491_118;

	// Token: 0x04003C16 RID: 15382
	internal static GClass1492 gclass1492_2;

	// Token: 0x04003C17 RID: 15383
	internal static GClass1492 gclass1492_3;

	// Token: 0x04003C18 RID: 15384
	internal static GClass1492 gclass1492_4;

	// Token: 0x04003C19 RID: 15385
	internal static GClass1493 gclass1493_4;

	// Token: 0x04003C1A RID: 15386
	internal static GClass1493 gclass1493_5;

	// Token: 0x04003C1B RID: 15387
	internal static GClass1491 gclass1491_119;

	// Token: 0x04003C1C RID: 15388
	internal static GClass1491 gclass1491_120;

	// Token: 0x04003C1D RID: 15389
	internal static GClass1493 gclass1493_6;

	// Token: 0x04003C1E RID: 15390
	internal static GClass1493 gclass1493_7;

	// Token: 0x04003C1F RID: 15391
	internal static GClass1493 gclass1493_8;

	// Token: 0x04003C20 RID: 15392
	internal static GClass1493 gclass1493_9;

	// Token: 0x04003C21 RID: 15393
	internal static GClass1493 gclass1493_10;

	// Token: 0x04003C22 RID: 15394
	internal static GClass1493 gclass1493_11;

	// Token: 0x04003C23 RID: 15395
	internal static GClass1493 gclass1493_12;

	// Token: 0x04003C24 RID: 15396
	internal static GClass1491 gclass1491_121;

	// Token: 0x04003C25 RID: 15397
	internal static GClass1491 gclass1491_122;

	// Token: 0x04003C26 RID: 15398
	internal static GClass1493 gclass1493_13;

	// Token: 0x04003C27 RID: 15399
	internal static GClass1493 gclass1493_14;

	// Token: 0x04003C28 RID: 15400
	internal static GClass1493 gclass1493_15;

	// Token: 0x04003C29 RID: 15401
	internal static GClass1491 gclass1491_123;

	// Token: 0x04003C2A RID: 15402
	internal static GClass1493 gclass1493_16;

	// Token: 0x04003C2B RID: 15403
	internal static GClass1493 gclass1493_17;

	// Token: 0x04003C2C RID: 15404
	internal static GClass1494<GEnum228> gclass1494_10;

	// Token: 0x04003C2D RID: 15405
	internal static GClass1493 gclass1493_18;

	// Token: 0x04003C2E RID: 15406
	internal static GClass1493 gclass1493_19;

	// Token: 0x04003C2F RID: 15407
	internal static GClass1493 gclass1493_20;

	// Token: 0x04003C30 RID: 15408
	internal static GClass1493 gclass1493_21;

	// Token: 0x04003C31 RID: 15409
	internal static GClass1494<GEnum218> gclass1494_11;

	// Token: 0x04003C32 RID: 15410
	internal static GClass1494<GEnum211> gclass1494_12;

	// Token: 0x04003C33 RID: 15411
	internal static GClass1494<GEnum163> gclass1494_13;

	// Token: 0x04003C34 RID: 15412
	internal static GClass1491 gclass1491_124;

	// Token: 0x04003C35 RID: 15413
	internal static GClass1491 gclass1491_125;

	// Token: 0x04003C36 RID: 15414
	internal static GClass1491 gclass1491_126;

	// Token: 0x04003C37 RID: 15415
	internal static GClass1491 gclass1491_127;

	// Token: 0x04003C38 RID: 15416
	internal static GClass1491 gclass1491_128;

	// Token: 0x04003C39 RID: 15417
	internal static GClass1491 gclass1491_129;

	// Token: 0x04003C3A RID: 15418
	internal static GClass1491 gclass1491_130;

	// Token: 0x04003C3B RID: 15419
	internal static GClass1491 gclass1491_131;

	// Token: 0x04003C3C RID: 15420
	internal static GClass1491 gclass1491_132;

	// Token: 0x04003C3D RID: 15421
	internal static GClass1494<string> gclass1494_14;

	// Token: 0x04003C3E RID: 15422
	internal static GClass1494<string> gclass1494_15;

	// Token: 0x04003C3F RID: 15423
	internal static GClass1494<string> gclass1494_16;

	// Token: 0x04003C40 RID: 15424
	internal static GClass1494<string> gclass1494_17;

	// Token: 0x04003C41 RID: 15425
	internal static GClass1491 gclass1491_133;

	// Token: 0x04003C42 RID: 15426
	internal static GClass1491 gclass1491_134;

	// Token: 0x04003C43 RID: 15427
	internal static GClass1494<string> gclass1494_18;

	// Token: 0x04003C44 RID: 15428
	internal static GClass1494<string> gclass1494_19;

	// Token: 0x04003C45 RID: 15429
	internal static GClass1494<string> gclass1494_20;

	// Token: 0x04003C46 RID: 15430
	internal static GClass1494<string> gclass1494_21;

	// Token: 0x04003C47 RID: 15431
	internal static GClass1276 gclass1276_0;

	// Token: 0x04003C48 RID: 15432
	internal static GClass1494<string> gclass1494_22;

	// Token: 0x04003C49 RID: 15433
	internal static string string_0;

	// Token: 0x04003C4A RID: 15434
	internal static GClass1494<string> gclass1494_23;

	// Token: 0x04003C4B RID: 15435
	internal static GClass1494<string> gclass1494_24;

	// Token: 0x04003C4C RID: 15436
	internal static GClass1491 gclass1491_135;

	// Token: 0x04003C4D RID: 15437
	internal static GClass1494<GEnum208> gclass1494_25;

	// Token: 0x04003C4E RID: 15438
	internal static GClass1494<GEnum123> gclass1494_26;

	// Token: 0x04003C4F RID: 15439
	internal static GClass1494<GEnum125> gclass1494_27;

	// Token: 0x04003C50 RID: 15440
	internal static GClass1492 gclass1492_5;

	// Token: 0x04003C51 RID: 15441
	internal static GClass1491 gclass1491_136;

	// Token: 0x04003C52 RID: 15442
	internal static GClass1491 gclass1491_137;

	// Token: 0x04003C53 RID: 15443
	public static GClass1494<GEnum118> gclass1494_28;

	// Token: 0x04003C54 RID: 15444
	public static GClass1491 gclass1491_138;

	// Token: 0x04003C55 RID: 15445
	public static GClass1491 gclass1491_139;

	// Token: 0x04003C56 RID: 15446
	internal static GClass1493 gclass1493_22;

	// Token: 0x04003C57 RID: 15447
	public static GClass1491 gclass1491_140;

	// Token: 0x04003C58 RID: 15448
	internal static GClass1494<GEnum209> gclass1494_29;

	// Token: 0x04003C59 RID: 15449
	internal static GClass1494<GEnum210> gclass1494_30;

	// Token: 0x04003C5A RID: 15450
	internal static GClass1491 gclass1491_141;

	// Token: 0x04003C5B RID: 15451
	internal static GClass1492 gclass1492_6;

	// Token: 0x04003C5C RID: 15452
	internal static GClass1492 gclass1492_7;

	// Token: 0x04003C5D RID: 15453
	internal static GClass1491 gclass1491_142;

	// Token: 0x04003C5E RID: 15454
	internal static GClass1493 gclass1493_23;

	// Token: 0x04003C5F RID: 15455
	internal static GClass1493 gclass1493_24;

	// Token: 0x04003C60 RID: 15456
	internal static GClass1491 gclass1491_143;

	// Token: 0x04003C61 RID: 15457
	internal static GClass1494<string> gclass1494_31;

	// Token: 0x04003C62 RID: 15458
	internal static GClass1491 gclass1491_144;

	// Token: 0x04003C63 RID: 15459
	internal static GClass1491 gclass1491_145;

	// Token: 0x04003C64 RID: 15460
	internal static GClass1491 gclass1491_146;

	// Token: 0x04003C65 RID: 15461
	internal static GClass1491 gclass1491_147;

	// Token: 0x04003C66 RID: 15462
	internal static GClass1491 gclass1491_148;

	// Token: 0x04003C67 RID: 15463
	internal static GClass1491 gclass1491_149;

	// Token: 0x04003C68 RID: 15464
	internal static GClass1491 gclass1491_150;

	// Token: 0x04003C69 RID: 15465
	internal static GClass1491 gclass1491_151;

	// Token: 0x04003C6A RID: 15466
	internal static GClass1491 gclass1491_152;

	// Token: 0x04003C6B RID: 15467
	internal static GClass1491 gclass1491_153;

	// Token: 0x04003C6C RID: 15468
	internal static GClass1491 gclass1491_154;

	// Token: 0x04003C6D RID: 15469
	internal static GClass1491 gclass1491_155;

	// Token: 0x04003C6E RID: 15470
	internal static GClass1491 gclass1491_156;

	// Token: 0x04003C6F RID: 15471
	internal static GClass1491 gclass1491_157;

	// Token: 0x04003C70 RID: 15472
	internal static GClass1491 gclass1491_158;

	// Token: 0x04003C71 RID: 15473
	internal static List<object> list_0 = new List<object>();

	// Token: 0x04003C72 RID: 15474
	private static bool bool_0;

	// Token: 0x02000B46 RID: 2886
	[Serializable]
	public sealed class GClass1487
	{
		// Token: 0x06004FA1 RID: 20385 RVA: 0x001FF078 File Offset: 0x001FD278
		internal void method_0(object sender, EventArgs e)
		{
			foreach (GClass1095 gclass in GClass1095.list_0)
			{
				gclass.method_14(true, false);
			}
		}

		// Token: 0x06004FA2 RID: 20386 RVA: 0x00006E54 File Offset: 0x00005054
		internal void method_1(object sender, EventArgs e)
		{
		}

		// Token: 0x06004FA3 RID: 20387 RVA: 0x000375CA File Offset: 0x000357CA
		internal void method_2(object sender, EventArgs e)
		{
			if (GClass1486.gclass1492_6.GetValue() > GClass1486.gclass1492_7.GetValue())
			{
				GClass1486.gclass1492_7.SetValue(GClass1486.gclass1492_6.GetValue());
			}
		}

		// Token: 0x06004FA4 RID: 20388 RVA: 0x000375F6 File Offset: 0x000357F6
		internal void method_3(object sender, EventArgs e)
		{
			if (!GClass1519.smethod_15(GClass1486.gclass1494_17.GetValue(), false))
			{
				GClass1486.gclass1494_17.SetValue(GClass1519.string_2);
			}
		}

		// Token: 0x06004FA5 RID: 20389 RVA: 0x00037619 File Offset: 0x00035819
		internal void method_4(object sender, EventArgs e)
		{
			GClass1474.smethod_9(true);
			GClass1187.genum117_0 = GEnum117.NoUpdate;
			if (GClass1187.int_2 > 0)
			{
				GClass1187.smethod_77(false, true);
			}
		}

		// Token: 0x06004FA6 RID: 20390 RVA: 0x00037636 File Offset: 0x00035836
		internal void method_5(object sender, EventArgs e)
		{
			if (!GClass1486.gclass1491_100.method_0())
			{
				GClass1486.gclass1491_114.method_1(false);
			}
		}

		// Token: 0x06004FA7 RID: 20391 RVA: 0x0003764F File Offset: 0x0003584F
		internal void method_6(object sender, EventArgs e)
		{
			GClass1328.smethod_28();
		}

		// Token: 0x06004FA8 RID: 20392 RVA: 0x00037656 File Offset: 0x00035856
		internal void method_7(object sender, EventArgs e)
		{
			if (GClass1486.gclass1491_121.method_0())
			{
				GClass1507.list_0.ForEach(new Action<GClass1051>(GClass1486.GClass1487.Instance.method_8));
			}
		}

		// Token: 0x06004FA9 RID: 20393 RVA: 0x0003767E File Offset: 0x0003587E
		internal void method_8(GClass1051 gclass1051_0)
		{
			gclass1051_0.int_19 = 0;
		}

		// Token: 0x06004FAA RID: 20394 RVA: 0x0003767E File Offset: 0x0003587E
		internal void method_9(GClass1051 gclass1051_0)
		{
			gclass1051_0.int_19 = 0;
		}

		// Token: 0x06004FAB RID: 20395 RVA: 0x00006E54 File Offset: 0x00005054
		internal void method_10(object sender, EventArgs e)
		{
		}

		// Token: 0x06004FAC RID: 20396 RVA: 0x00037687 File Offset: 0x00035887
		internal void method_11(object sender, EventArgs e)
		{
			if (GClass1486.gclass1491_0)
			{
				GClass1233.smethod_1(GClass1311.smethod_0(GEnum116.Options_Online_BlockNonFriendPM_Toggle_On), 5000, (GEnum197)0);
				return;
			}
			GClass1233.smethod_1(GClass1311.smethod_0(GEnum116.Options_Online_BlockNonFriendPM_Toggle_Off), 5000, (GEnum197)0);
		}

		// Token: 0x06004FAD RID: 20397 RVA: 0x001FF0CC File Offset: 0x001FD2CC
		internal void method_12(object sender, EventArgs e)
		{
			GClass1486.GClass1488 gclass = new GClass1486.GClass1488();
			gclass.bool_0 = (GClass1187.gclass582_0 != null && GClass1187.gclass582_0.method_10());
			if (GClass1187.gclass582_0 != null)
			{
				GClass1187.gclass582_0.method_11(false);
			}
			GClass1187.smethod_54(new GDelegate130(gclass.method_0));
			if (GClass1187.int_2 > 0)
			{
				GClass1311.smethod_1(GClass1486.gclass1494_1.GetValue(), GClass1486.gclass1494_20 != GClass526.smethod_0(), new GDelegate130(GClass1486.GClass1487.Instance.method_13), GClass466.GetEnglishLocalisation());
			}
		}

		// Token: 0x06004FAE RID: 20398 RVA: 0x000376BA File Offset: 0x000358BA
		internal void method_13()
		{
			GClass1187.gclass621_0.Schedule(delegate()
			{
				GClass1187.SetMode(GClass1187.genum113_1, true);
				GClass1486.gclass1494_1.SetValue(GClass1311.string_0);
			}, false);
		}

		// Token: 0x06004FAF RID: 20399 RVA: 0x001FF15C File Offset: 0x001FD35C
		internal void method_14(object sender, EventArgs e)
		{
			if (!GClass1486.gclass1491_135)
			{
				if (GClass1187.smethod_38())
				{
					GClass1486.gclass1492_4.SetValue(1.0);
					return;
				}
			}
			else if ((GClass1599)GClass1328.smethod_26(typeof(GClass1599)) == null)
			{
				GClass1599 gclass = new GClass1599();
				gclass.SetPosition(GClass1340.smethod_20());
				if (!GClass1328.smethod_27(gclass))
				{
					GClass1233.smethod_1(GClass1311.smethod_0(GEnum116.Options_Input_RawInputFailed), 5000, (GEnum197)0);
					GClass1486.gclass1491_135.method_1(false);
				}
			}
		}

		// Token: 0x06004FB0 RID: 20400 RVA: 0x000376E7 File Offset: 0x000358E7
		internal void method_15(object sender, EventArgs e)
		{
			GClass1328.smethod_33();
		}

		// Token: 0x06004FB1 RID: 20401 RVA: 0x001FF1E0 File Offset: 0x001FD3E0
		internal void method_16(object sender, EventArgs e)
		{
			if ((NewGLControl.smethod_6() && GClass1486.gclass1491_145 && GClass1486.gclass1491_124.method_0() && !NewGLControl.smethod_4()) || (!GClass1486.gclass1491_124.method_0() && NewGLControl.smethod_2()))
			{
				GClass1187.smethod_76(null);
				return;
			}
			if (GClass1187.int_2 > 0)
			{
				if (GClass1486.gclass1491_142.method_0() != GClass1486.gclass1491_124.method_0())
				{
					GClass1486.gclass1491_142.method_1(GClass1486.gclass1491_124.method_0());
					return;
				}
				GClass1187.smethod_22(null, null, true, false);
			}
		}

		// Token: 0x06004FB2 RID: 20402 RVA: 0x001FF27C File Offset: 0x001FD47C
		internal void method_17(object sender, EventArgs e)
		{
			if (GClass1486.gclass1491_124.method_0() && !GClass1486.gclass1491_142.method_0())
			{
				GClass1486.gclass1493_17.method_6(GClass1187.size_0.Width);
				GClass1486.gclass1493_11.method_6(GClass1187.size_0.Height);
			}
			GClass1187.smethod_22(null, null, true, false);
		}

		// Token: 0x06004FB3 RID: 20403 RVA: 0x001FF2E4 File Offset: 0x001FD4E4
		internal void method_18(object sender, EventArgs e)
		{
			if (GClass1187.int_2 > 0)
			{
				GClass1187.bool_5 = true;
				string str = string.Empty;
				switch (GClass1486.gclass1494_29.GetValue())
				{
				case GEnum209.Limit120:
					str = string.Format("Optimal ({0}fps)", GClass1187.smethod_18());
					break;
				case GEnum209.VSync:
					str = GClass1311.smethod_0(GEnum116.Options_Graphics_FrameLimiter_VSync);
					break;
				case GEnum209.Unlimited:
					str = GClass1311.smethod_0(GEnum116.Options_Graphics_FrameLimiter_UnlimGreen);
					break;
				case GEnum209.PowerSaving:
					str = string.Format("Power Saving ({0}fps)", GClass1187.smethod_18());
					break;
				case GEnum209.Custom:
				{
					GClass1493 gclass1493_ = GClass1486.gclass1493_4;
					str = ((gclass1493_ != null) ? gclass1493_.ToString() : null) + "fps";
					break;
				}
				}
				GClass1233.smethod_1(GClass1311.smethod_0(GEnum116.Options_Graphics_FrameLimiter) + " " + str, 1000, (GEnum197)0);
			}
			if (GClass1187.gclass1187_0 != null)
			{
				GClass1187.gclass1187_0.method_0().Flag1276 = (GClass1486.gclass1494_29 == GEnum209.VSync);
			}
		}

		// Token: 0x06004FB4 RID: 20404 RVA: 0x001FF3D4 File Offset: 0x001FD5D4
		internal void method_19(object sender, EventArgs e)
		{
			if (!GClass1398.smethod_0())
			{
				GClass1233.smethod_3("No shader support - disabling shader effects.");
				if (GClass1486.gclass1491_49)
				{
					GClass1486.gclass1491_49.method_1(false);
				}
			}
			if (!GClass1486.gclass1491_49)
			{
				GClass1486.gclass1491_50.method_1(false);
			}
		}

		// Token: 0x06004FB5 RID: 20405 RVA: 0x000376EF File Offset: 0x000358EF
		internal void method_20(object sender, EventArgs e)
		{
			if (GClass1486.gclass1491_50)
			{
				if (!GClass1486.gclass1491_49)
				{
					GClass1486.gclass1491_49.method_1(true);
				}
				if (!GClass1486.gclass1491_49)
				{
					GClass1486.gclass1491_50.method_1(false);
				}
			}
		}

		// Token: 0x06004FB6 RID: 20406 RVA: 0x00006E54 File Offset: 0x00005054
		internal void method_21(object sender, EventArgs e)
		{
		}

		// Token: 0x06004FB7 RID: 20407 RVA: 0x00006E54 File Offset: 0x00005054
		internal void method_22(object sender, EventArgs e)
		{
		}

		// Token: 0x04003C73 RID: 15475
		public static readonly GClass1486.GClass1487 Instance = new GClass1486.GClass1487();
	}

	// Token: 0x02000B48 RID: 2888
	public sealed class GClass1488
	{
		// Token: 0x06004FBD RID: 20413 RVA: 0x0003775F File Offset: 0x0003595F
		internal void method_0()
		{
			if (GClass1187.gclass582_0 != null)
			{
				GClass1187.gclass582_0.method_8(true);
				GClass1187.gclass582_0.method_11(this.bool_0);
			}
		}

		// Token: 0x04003C76 RID: 15478
		public bool bool_0;
	}

	// Token: 0x02000B49 RID: 2889
	public sealed class GClass1489
	{
	}

	// Token: 0x02000B4A RID: 2890
	[CompilerGenerated]
	private static class <>O
	{
		// Token: 0x04003C77 RID: 15479
		public static EventHandler <0>__RefreshClientBounds;
	}
}
