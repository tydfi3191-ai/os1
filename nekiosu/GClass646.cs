using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

// Token: 0x02000709 RID: 1801
[Attribute2]
[Serializable]
public sealed class GClass646 : GClass645
{
	// Token: 0x06003513 RID: 13587 RVA: 0x0015E67C File Offset: 0x0015C87C
	public GClass646()
	{
	}

	// Token: 0x06003514 RID: 13588 RVA: 0x00027520 File Offset: 0x00025720
	public GClass646(GClass646 gclass646_0) : this()
	{
	}

	// Token: 0x06003515 RID: 13589 RVA: 0x00027528 File Offset: 0x00025728
	internal string method_13()
	{
		return Path.Combine(GClass651.smethod_0(), this.RawName);
	}

	// Token: 0x06003516 RID: 13590 RVA: 0x0002753A File Offset: 0x0002573A
	internal string method_14()
	{
		return this.SkinName + ".osk";
	}

	// Token: 0x06003517 RID: 13591 RVA: 0x0015E754 File Offset: 0x0015C954
	protected override void ReadSettings()
	{
		base.method_4("General");
		base.method_5<string>("Name", ref this.SkinName);
		base.method_5<string>("Author", ref this.SkinAuthor);
		base.method_5<bool>("SliderBallFlip", ref this.SliderBallFlip);
		base.method_5<bool>("SliderBallDontRotate", ref this.SliderBallFlip);
		base.method_5<bool>("CursorRotate", ref this.CursorRotate);
		base.method_5<bool>("CursorExpand", ref this.CursorExpand);
		base.method_5<bool>("CursorCentre", ref this.CursorCentre);
		base.method_5<int>("SliderBallFrames", ref this.SliderBallFrames);
		base.method_5<bool>("HitCircleOverlayAboveNumber", ref this.OverlayAboveNumber);
		base.method_5<bool>("HitCircleOverlayAboveNumer", ref this.OverlayAboveNumber);
		base.method_5<bool>("SpinnerFrequencyModulate", ref this.SpinnerFrequencyModulate);
		base.method_5<bool>("LayeredHitSounds", ref this.LayeredHitSounds);
		base.method_5<bool>("SpinnerFadePlayfield", ref this.SpinnerFadePlayfield);
		base.method_5<bool>("SpinnerNoBlink", ref this.SpinnerNoBlink);
		base.method_5<bool>("AllowSliderBallTint", ref this.AllowSliderBallTint);
		base.method_5<int>("AnimationFramerate", ref this.AnimationFramerate);
		base.method_5<bool>("CursorTrailRotate", ref this.CursorTrailRotate);
		base.method_7<int>("CustomComboBurstSounds", this.ComboSoundBursts, null);
		base.method_5<bool>("ComboBurstRandom", ref this.ComboBurstRandom);
		base.method_5<GEnum122>("SliderStyle", ref this.SliderStyle);
		string text = null;
		if (base.method_5<string>("Version", ref text))
		{
			this.isLatestVersion = (text == "latest");
			this.Version = (this.isLatestVersion ? 2.7 : Convert.ToDouble(text, GClass1187.numberFormatInfo_0));
		}
		this.AllowTransparentColours = false;
		base.method_4("Colours");
		this.Colours = base.method_8<GStruct88>();
		bool flag = this.Colours.ContainsKey("Combo1");
		foreach (KeyValuePair<string, GStruct88> keyValuePair in GClass646.defaultColours)
		{
			if (!this.Colours.ContainsKey(keyValuePair.Key) && (!flag || !keyValuePair.Key.StartsWith("Combo")))
			{
				this.Colours[keyValuePair.Key] = keyValuePair.Value;
			}
		}
		foreach (KeyValuePair<string, GStruct88> keyValuePair2 in this.Colours)
		{
			if (GClass646.regex.IsMatch(keyValuePair2.Key))
			{
				this.TriangleColours.Add(keyValuePair2.Value);
			}
		}
		this.AllowTransparentColours = true;
		base.method_4("Fonts");
		base.method_5<string>("HitCirclePrefix", ref this.FontHitCircle);
		base.method_5<int>("HitCircleOverlap", ref this.FontHitCircleOverlap);
		base.method_5<string>("ScorePrefix", ref this.FontScore);
		base.method_5<string>("ComboPrefix", ref this.FontCombo);
		base.method_5<int>("ScoreOverlap", ref this.FontScoreOverlap);
		base.method_5<int>("ComboOverlap", ref this.FontComboOverlap);
	}

	// Token: 0x06003518 RID: 13592 RVA: 0x0015EAAC File Offset: 0x0015CCAC
	protected override void WriteSettings()
	{
		base.method_4("General");
		base.method_10("Name", "SkinName", false);
		base.method_10("Author", "SkinAuthor", false);
		base.method_10("SliderBallFlip", "SliderBallFlip", false);
		base.method_10("CursorRotate", "CursorRotate", false);
		base.method_10("CursorExpand", "CursorExpand", false);
		base.method_10("CursorCentre", "CursorCentre", false);
		base.method_10("SliderBallFrames", "SliderBallFrames", false);
		base.method_10("HitCircleOverlayAboveNumber", "OverlayAboveNumber", false);
		base.method_10("SpinnerFrequencyModulate", "SpinnerFrequencyModulate", false);
		base.method_10("LayeredHitSounds", "LayeredHitSounds", false);
		base.method_10("SpinnerFadePlayfield", "SpinnerFadePlayfield", false);
		base.method_10("SpinnerNoBlink", "SpinnerNoBlink", false);
		base.method_10("AllowSliderBallTint", "AllowSliderBallTint", false);
		base.method_10("AnimationFramerate", "AnimationFramerate", false);
		base.method_10("CursorTrailRotate", "CursorTrailRotate", false);
		base.method_10("CustomComboBurstSounds", "ComboSoundBursts", false);
		base.method_10("ComboBurstRandom", "ComboBurstRandom", false);
		base.method_9<int>("SliderStyle", (int)this.SliderStyle, 2, false);
		if (this.isLatestVersion)
		{
			base.method_9<string>("Version", "latest", "latest", false);
		}
		else
		{
			base.method_10("Version", "Version", false);
		}
		base.method_4("Colours");
		this.AllowTransparentColours = false;
		foreach (KeyValuePair<string, GStruct88> keyValuePair in this.Colours)
		{
			GStruct88 gparam_;
			if (GClass646.defaultColours.TryGetValue(keyValuePair.Key, out gparam_))
			{
				base.method_9<GStruct88>(keyValuePair.Key, this.Colours[keyValuePair.Key], gparam_, false);
			}
			else
			{
				base.method_9<GStruct88?>(keyValuePair.Key, new GStruct88?(this.Colours[keyValuePair.Key]), null, false);
			}
		}
		base.method_4("Fonts");
		base.method_10("HitCirclePrefix", "FontHitCircle", false);
		base.method_10("HitCircleOverlap", "FontHitCircleOverlap", false);
		base.method_10("ScorePrefix", "FontScore", false);
		base.method_10("ComboPrefix", "FontCombo", false);
		base.method_10("ScoreOverlap", "FontScoreOverlap", false);
		base.method_10("ComboOverlap", "FontComboOverlap", false);
	}

	// Token: 0x0400274E RID: 10062
	private static Dictionary<string, GStruct88> defaultColours = new Dictionary<string, GStruct88>
	{
		{
			"Combo1",
			GClass651.gstruct88_0[0]
		},
		{
			"Combo2",
			GClass651.gstruct88_0[1]
		},
		{
			"Combo3",
			GClass651.gstruct88_0[2]
		},
		{
			"Combo4",
			GClass651.gstruct88_0[3]
		},
		{
			"Combo5",
			GClass651.gstruct88_0[4]
		},
		{
			"MenuGlow",
			new GStruct88(128, 128, 160)
		},
		{
			"SliderBall",
			new GStruct88(2, 170, byte.MaxValue)
		},
		{
			"SliderBorder",
			new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue)
		},
		{
			"SpinnerApproachCircle",
			new GStruct88(77, 139, 217)
		},
		{
			"SongSelectActiveText",
			GStruct88.Black
		},
		{
			"SongSelectInactiveText",
			GStruct88.White
		},
		{
			"StarBreakAdditive",
			GStruct88.LightPink
		},
		{
			"InputOverlayText",
			GStruct88.Black
		}
	};

	// Token: 0x0400274F RID: 10063
	internal Dictionary<string, GStruct88> Colours = new Dictionary<string, GStruct88>(GClass646.defaultColours);

	// Token: 0x04002750 RID: 10064
	internal List<GStruct88> TriangleColours = new List<GStruct88>();

	// Token: 0x04002751 RID: 10065
	internal bool CursorCentre = true;

	// Token: 0x04002752 RID: 10066
	internal bool CursorExpand = true;

	// Token: 0x04002753 RID: 10067
	internal bool CursorRotate = true;

	// Token: 0x04002754 RID: 10068
	internal string SkinAuthor = string.Empty;

	// Token: 0x04002755 RID: 10069
	internal string SkinName = "Unknown";

	// Token: 0x04002756 RID: 10070
	internal bool SliderBallFlip;

	// Token: 0x04002757 RID: 10071
	internal int SliderBallFrames = 10;

	// Token: 0x04002758 RID: 10072
	internal string RawName;

	// Token: 0x04002759 RID: 10073
	internal string FontHitCircle = "default";

	// Token: 0x0400275A RID: 10074
	internal string FontScore = "score";

	// Token: 0x0400275B RID: 10075
	internal int FontScoreOverlap;

	// Token: 0x0400275C RID: 10076
	internal string FontCombo = "score";

	// Token: 0x0400275D RID: 10077
	internal int FontComboOverlap;

	// Token: 0x0400275E RID: 10078
	internal int FontHitCircleOverlap = -2;

	// Token: 0x0400275F RID: 10079
	internal bool OverlayAboveNumber = true;

	// Token: 0x04002760 RID: 10080
	internal bool SpinnerFrequencyModulate = true;

	// Token: 0x04002761 RID: 10081
	internal bool LayeredHitSounds = true;

	// Token: 0x04002762 RID: 10082
	internal bool SpinnerFadePlayfield = !GClass651.smethod_20();

	// Token: 0x04002763 RID: 10083
	internal bool SpinnerNoBlink;

	// Token: 0x04002764 RID: 10084
	internal int AnimationFramerate = -1;

	// Token: 0x04002765 RID: 10085
	internal bool CursorTrailRotate;

	// Token: 0x04002766 RID: 10086
	internal List<int> ComboSoundBursts = new List<int>();

	// Token: 0x04002767 RID: 10087
	internal GEnum122 SliderStyle = GEnum122.MmSliders;

	// Token: 0x04002768 RID: 10088
	internal bool AllowSliderBallTint;

	// Token: 0x04002769 RID: 10089
	internal bool ComboBurstRandom;

	// Token: 0x0400276A RID: 10090
	private bool isLatestVersion;

	// Token: 0x0400276B RID: 10091
	internal double Version = 1.0;

	// Token: 0x0400276C RID: 10092
	private static readonly Regex regex = new Regex("Triangle\\d+");
}
