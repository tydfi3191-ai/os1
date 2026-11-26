using System;
using System.Collections.Generic;
using osu_gameplay;

// Token: 0x02000514 RID: 1300
[Attribute2]
public abstract class GClass722 : IDisposable
{
	// Token: 0x060027B0 RID: 10160 RVA: 0x000E7254 File Offset: 0x000E5454
	internal GClass722(GClass567 gclass567_1)
	{
		GClass722.gclass722_0 = this;
		Class45.smethod_0();
		this.gclass567_0 = gclass567_1;
		this.gclass1405_0 = gclass567_1.gclass1405_7;
		this.gclass1405_1 = gclass567_1.gclass1405_8;
		this.gclass1405_2 = gclass567_1.gclass1405_3;
		this.gclass1095_0 = this.CreateHitObjectManager();
		gclass567_1.method_34(new GDelegate86(this.OnHitObjectChanged));
	}

	// Token: 0x060027B1 RID: 10161 RVA: 0x0001ECE9 File Offset: 0x0001CEE9
	internal virtual GStruct84 GetScoreboardPosition()
	{
		return new GStruct84(0f, 205f);
	}

	// Token: 0x060027B2 RID: 10162 RVA: 0x000090C4 File Offset: 0x000072C4
	internal virtual bool IsScoreboardMirrored()
	{
		return false;
	}

	// Token: 0x060027B3 RID: 10163 RVA: 0x0001ECFA File Offset: 0x0001CEFA
	internal virtual bool IsSectionPassing()
	{
		return this.gclass729_0 == null || this.gclass729_0.method_2() >= 100.0;
	}

	// Token: 0x060027B4 RID: 10164 RVA: 0x00009E06 File Offset: 0x00008006
	internal virtual bool ShouldShowBeatmapMessages()
	{
		return true;
	}

	// Token: 0x060027B5 RID: 10165 RVA: 0x00009E06 File Offset: 0x00008006
	internal virtual bool ShouldShowScoreboard()
	{
		return true;
	}

	// Token: 0x060027B6 RID: 10166 RVA: 0x0001ED1F File Offset: 0x0001CF1F
	internal virtual GStruct84 GetReplayCursorPosition()
	{
		return GClass1187.gclass1387_0.method_13(GClass1328.gstruct84_0);
	}

	// Token: 0x060027B7 RID: 10167 RVA: 0x00009E06 File Offset: 0x00008006
	internal virtual bool AllowsScoreSubmission()
	{
		return true;
	}

	// Token: 0x060027B8 RID: 10168 RVA: 0x000090C4 File Offset: 0x000072C4
	internal virtual bool CanResumeWithoutCursorClick()
	{
		return false;
	}

	// Token: 0x060027B9 RID: 10169 RVA: 0x0001ED30 File Offset: 0x0001CF30
	internal virtual bool AreAllObjectsJudged()
	{
		return (int)(this.gclass934_0.ushort_1 + this.gclass934_0.ushort_0 + this.gclass934_0.ushort_2 + this.gclass934_0.ushort_5) == this.gclass1095_0.int_18;
	}

	// Token: 0x060027BA RID: 10170 RVA: 0x00009E06 File Offset: 0x00008006
	internal virtual bool ShouldPlayCountdown()
	{
		return true;
	}

	// Token: 0x060027BB RID: 10171 RVA: 0x00009E06 File Offset: 0x00008006
	internal virtual bool ShouldShowBreakSections()
	{
		return true;
	}

	// Token: 0x060027BC RID: 10172 RVA: 0x00009E06 File Offset: 0x00008006
	internal virtual bool Method5894()
	{
		return true;
	}

	// Token: 0x060027BD RID: 10173 RVA: 0x000E72F8 File Offset: 0x000E54F8
	internal virtual bool ShouldHideCursor()
	{
		if (GClass567.bool_7)
		{
			return false;
		}
		if (GStruct84.Distance(GClass1340.smethod_20(), this.gstruct84_0) < 10f)
		{
			this.double_4 += GClass1187.double_8;
		}
		else
		{
			this.double_4 = 0.0;
		}
		this.gstruct84_0 = GClass1340.smethod_20();
		return this.double_4 > 1000.0;
	}

	// Token: 0x060027BE RID: 10174 RVA: 0x00009E06 File Offset: 0x00008006
	internal virtual bool ShouldShowLowHealthEffect()
	{
		return true;
	}

	// Token: 0x060027BF RID: 10175 RVA: 0x000090C4 File Offset: 0x000072C4
	internal virtual bool UsesModeButtonInput()
	{
		return false;
	}

	// Token: 0x060027C0 RID: 10176 RVA: 0x000E7364 File Offset: 0x000E5564
	internal virtual bool IsComboBurstThreshold()
	{
		return this.gclass717_0.GetCombo() == 30 || this.gclass717_0.GetCombo() == 60 || (this.gclass717_0.GetCombo() > 99 && this.gclass717_0.GetCombo() % 50 == 0);
	}

	// Token: 0x060027C1 RID: 10177 RVA: 0x000E73B4 File Offset: 0x000E55B4
	public virtual void Dispose()
	{
		GClass722.gclass722_0 = null;
		if (this.gclass1538_0 != null)
		{
			this.gclass1538_0.method_11(true);
		}
		this.gclass567_0.method_35(new GDelegate86(this.OnHitObjectChanged));
		Class34 @class = this.class34_0;
		if (@class != null)
		{
			@class.Dispose();
		}
		this.class34_0 = null;
		if (this.gclass533_0 != null)
		{
			this.gclass533_0.method_0();
		}
		if (this.gclass1360_0 != null)
		{
			this.gclass1360_0.bool_6 = true;
		}
		if (this.gclass1405_3 != null)
		{
			this.gclass1405_3.Dispose();
		}
	}

	// Token: 0x060027C2 RID: 10178 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void OnHitObjectChanged(GClass1056 gclass1056_0)
	{
	}

	// Token: 0x060027C3 RID: 10179 RVA: 0x000E7448 File Offset: 0x000E5648
	internal virtual void Initialize()
	{
		GClass1095 gclass = this.gclass1095_0;
		GClass1405 gclass2 = (gclass != null) ? gclass.gclass1405_0 : null;
		HashSet<GClass1357> hashSet = (gclass2 == null || GClass567.smethod_0() == GEnum149.Osu) ? null : new HashSet<GClass1357>(gclass2.method_16());
		this.ApplyGameplayMods();
		this.CreateModSprites();
		this.class49_0 = Class45.smethod_5("health", "Health bar", Enum4.TopLeft, new Action(this.CreateHealthBar), null);
		Class45.smethod_5("combo", "Combo", Enum4.BottomLeft, new Action(this.CreateComboCounter), null);
		this.CreateScoreDisplay();
		if (this.gclass742_0 != null)
		{
			Class45.smethod_12("score", "Score", Enum4.TopRight, this.gclass742_0.ScoreSprite, true);
			Class49 @class = Class45.smethod_12("accuracy", "Accuracy", Enum4.TopRight, this.gclass742_0.AccuracySprite, true);
			if (@class != null && GClass567.smethod_0() == GEnum149.Osu)
			{
				@class.method_2(Class50.smethod_2("mode", "Accuracy display mode", "Which accuracy mode should be displayed.", "standard", new string[]
				{
					"standard",
					"max",
					"min"
				}, new string[]
				{
					"Standard",
					"Maximum achievable",
					"Minimum achievable"
				}));
			}
		}
		this.CreatePerformanceCounter();
		this.CreateScoreMeter();
		this.method_0();
		Class45.smethod_10();
		this.class34_0 = new Class34(this.gclass567_0, this.gclass1405_1, this.gclass742_0, this.class54_0);
		Class45.smethod_14();
		this.InitializeHealthDrain();
		this.SynchronizeSpriteManagerScale();
		if (hashSet != null)
		{
			HashSet<GClass1357> hashSet2 = new HashSet<GClass1357>(gclass2.method_16());
			hashSet2.ExceptWith(hashSet);
			foreach (GClass1056 gclass3 in this.gclass1095_0.list_3)
			{
				hashSet2.ExceptWith(gclass3.list_1);
			}
			this.gclass1095_0.hashSet_0 = hashSet2;
		}
		this.bool_0 = true;
		GClass1328.bool_11 = this.UsesModeButtonInput();
	}

	// Token: 0x060027C4 RID: 10180 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void OnReplayObjectsRebuilt()
	{
	}

	// Token: 0x060027C5 RID: 10181 RVA: 0x000E766C File Offset: 0x000E586C
	internal virtual void SynchronizeSpriteManagerScale()
	{
		float float_ = this.gclass1095_0.gclass1405_0.float_4;
		if (this.gclass1405_0 != null)
		{
			this.gclass1405_0.float_4 = float_;
		}
		if (this.gclass1405_2 != null)
		{
			this.gclass1405_2.float_4 = float_;
		}
		if (this.gclass1405_3 != null)
		{
			this.gclass1405_3.float_4 = float_;
		}
		if (this.gclass1405_1 != null)
		{
			this.gclass1405_1.float_4 = float_;
		}
	}

	// Token: 0x060027C6 RID: 10182 RVA: 0x000E76DC File Offset: 0x000E58DC
	protected virtual void CreateScoreMeter()
	{
		if (GClass1486.gclass1494_13 == GEnum163.Colour)
		{
			this.gclass533_0 = new GClass534(GClass1187.gclass1187_0, this.gclass1095_0);
			return;
		}
		if (GClass1486.gclass1494_13 != GEnum163.Error && (GClass942.genum148_0 & GEnum148.Target) <= GEnum148.None)
		{
			return;
		}
		if (GClass567.smethod_2())
		{
			this.gclass533_0 = new GClass537(GClass1187.gclass1187_0, this.gclass1095_0);
			return;
		}
		this.gclass533_0 = new GClass536(GClass1187.gclass1187_0, this.gclass1095_0);
	}

	// Token: 0x060027C7 RID: 10183 RVA: 0x000E7760 File Offset: 0x000E5960
	private void method_0()
	{
		GClass533 gclass = this.gclass533_0;
		if (((gclass != null) ? gclass.Layer : null) == null)
		{
			if (this.gclass533_0 == null)
			{
				Class45.smethod_1("hiterror", "Hit error meter", "Hit timings on a bar, or in colours", new Func<Class49>(this.method_2));
			}
			return;
		}
		Class49 class49_ = Class45.smethod_13("hiterror", "Hit error meter", Enum4.BottomCentre, this.gclass533_0.Layer, this.method_1());
		this.method_3(class49_);
		this.gclass533_0.class49_0 = class49_;
		this.gclass533_0.method_1();
	}

	// Token: 0x060027C8 RID: 10184 RVA: 0x000E77EC File Offset: 0x000E59EC
	private GStruct84 method_1()
	{
		foreach (GClass1357 gclass in this.gclass533_0.Layer.list_2)
		{
			GClass1360 gclass2 = gclass as GClass1360;
			if (gclass2 != null && Class49.smethod_8(gclass2.genum196_0))
			{
				return Class49.smethod_4(gclass2);
			}
		}
		return new GStruct84(Class49.WindowWidth / 2f, 480f);
	}

	// Token: 0x060027C9 RID: 10185 RVA: 0x0001ED6E File Offset: 0x0001CF6E
	private Class49 method_2()
	{
		GClass1486.gclass1494_13.SetValue(GEnum163.Error);
		this.CreateScoreMeter();
		this.method_0();
		return Class45.smethod_4("hiterror");
	}

	// Token: 0x060027CA RID: 10186 RVA: 0x000E7878 File Offset: 0x000E5A78
	private void method_3(Class49 class49_1)
	{
		Func<bool> func_ = () => this.gclass533_0 is GClass534;
		Func<bool> func_2 = () => !(this.gclass533_0 is GClass534);
		Class50 @class = class49_1.method_2(Class50.smethod_2("style", "Style", "Hit timings on a bar, or the colours of the last judgements (the option of the same name).", "bar", new string[]
		{
			"bar",
			"colour"
		}, new string[]
		{
			"Bar",
			"Colour"
		}));
		@class.func_3 = delegate()
		{
			if (GClass1486.gclass1494_13 != GEnum163.Colour)
			{
				return "bar";
			}
			return "colour";
		};
		@class.action_0 = delegate(string string_0)
		{
			GClass1486.gclass1494_13.SetValue((string_0 == "colour") ? GEnum163.Colour : GEnum163.Error);
		};
		class49_1.method_2(Class50.smethod_1("line_thickness", "Judgement line thickness", "How thick the individual lines should be.", 3f, 1f, 8f, 0.1f, "0.0")).func_2 = func_2;
		class49_1.method_2(Class50.smethod_0("colour_bars", "Show colour bars", "The hit windows in their colours.", true)).func_2 = func_2;
		class49_1.method_2(Class50.smethod_0("average_arrow", "Show moving average arrow", "Whether an arrow should move along the bar showing the average error.", true)).func_2 = func_2;
		class49_1.method_2(Class50.smethod_2("centre_marker", "Centre marker style", "How to signify the centre of the display.", "none", new string[]
		{
			"none",
			"circle",
			"line"
		}, new string[]
		{
			"None",
			"Circle",
			"Line"
		})).func_2 = func_2;
		class49_1.method_2(Class50.smethod_2("labels", "Label style", "How to show early/late extremities.", "none", new string[]
		{
			"none",
			"text"
		}, new string[]
		{
			"None",
			"Text"
		})).func_2 = func_2;
		Class50 class2 = class49_1.method_2(Class50.smethod_1("count", "Judgement count", "The number of displayed judgements.", 0f, 0f, 50f, 1f, "0.##"));
		class2.string_5 = "Auto";
		class2.func_2 = func_;
		class49_1.method_2(Class50.smethod_1("spacing", "Judgement spacing", "The space between each displayed judgement (with a set count).", 2f, 0f, 10f, 0.5f, "0.0")).func_2 = func_;
		class49_1.method_2(Class50.smethod_2("shape", "Judgement shape", "The shape of each displayed judgement.", "square", new string[]
		{
			"square",
			"circle"
		}, new string[]
		{
			"Square",
			"Circle"
		})).func_2 = func_;
		class49_1.action_0 = delegate(string string_0)
		{
			if (string_0 == "style")
			{
				this.method_4(class49_1);
				return;
			}
			GClass533 gclass = this.gclass533_0;
			if (gclass == null)
			{
				return;
			}
			gclass.method_1();
		};
	}

	// Token: 0x060027CB RID: 10187 RVA: 0x000E7B88 File Offset: 0x000E5D88
	private void method_4(Class49 class49_1)
	{
		GClass533 gclass = this.gclass533_0;
		if (gclass != null)
		{
			gclass.method_0();
		}
		this.gclass533_0 = null;
		this.CreateScoreMeter();
		GClass533 gclass2 = this.gclass533_0;
		if (((gclass2 != null) ? gclass2.Layer : null) == null)
		{
			return;
		}
		GStruct84 gstruct84_ = this.method_1() - Class49.smethod_9(class49_1.enum4_0, Class49.WindowWidth, 480f);
		bool flag = class49_1.enum4_1 == class49_1.enum4_0 && class49_1.gstruct84_1 == class49_1.gstruct84_0;
		class49_1.gclass1405_0 = this.gclass533_0.Layer;
		this.gclass533_0.Layer.class49_0 = class49_1;
		class49_1.gstruct84_0 = gstruct84_;
		if (flag)
		{
			class49_1.gstruct84_1 = gstruct84_;
		}
		this.gclass533_0.class49_0 = class49_1;
		this.gclass533_0.method_1();
		class49_1.method_17();
	}

	// Token: 0x060027CC RID: 10188 RVA: 0x0001ED91 File Offset: 0x0001CF91
	protected virtual void CreateScoreDisplay()
	{
		this.gclass742_0 = new GClass742(this.gclass1405_1);
	}

	// Token: 0x060027CD RID: 10189 RVA: 0x0001EDA4 File Offset: 0x0001CFA4
	protected virtual void CreatePerformanceCounter()
	{
		this.class54_0 = new Class54(this.gclass567_0);
	}

	// Token: 0x060027CE RID: 10190 RVA: 0x000E7C5C File Offset: 0x000E5E5C
	internal virtual void PreloadJudgementTextures()
	{
		this.gclass1095_0.GetJudgementTextures("hit0");
		this.gclass1095_0.GetJudgementTextures("hit50");
		this.gclass1095_0.GetJudgementTextures("hit100");
		this.gclass1095_0.GetJudgementTextures("hit100k");
		this.gclass1095_0.GetJudgementTextures("hit300");
		this.gclass1095_0.GetJudgementTextures("hit300g");
		this.gclass1095_0.GetJudgementTextures("hit300k");
	}

	// Token: 0x060027CF RID: 10191 RVA: 0x0001EDB7 File Offset: 0x0001CFB7
	internal virtual void CreateHealthBar()
	{
		this.gclass729_0 = new GClass729(this.gclass1405_1);
	}

	// Token: 0x060027D0 RID: 10192 RVA: 0x0001EDCA File Offset: 0x0001CFCA
	internal virtual void SetPlayfieldOpacity(float float_0)
	{
		this.gclass1405_2.float_0 = float_0;
		this.gclass1095_0.gclass1405_0.float_0 = float_0;
	}

	// Token: 0x060027D1 RID: 10193 RVA: 0x000E7CE0 File Offset: 0x000E5EE0
	internal virtual void InitializeHealthDrain()
	{
		if (GClass1507.smethod_4().int_1 > 0)
		{
			this.gclass729_0.int_0 = -GClass1507.smethod_4().int_1;
		}
		if ((double)this.gclass1095_0.list_3[0].int_0 * this.gclass729_0.double_0 < 200.0)
		{
			this.gclass729_0.double_0 = 200.0 / (double)(this.gclass1095_0.list_3[0].int_0 + GClass1507.smethod_4().int_1);
		}
		else if (this.gclass1095_0.list_3[0].int_0 > 10000)
		{
			this.gclass729_0.int_0 = this.gclass1095_0.list_3[0].int_0 - 10000;
		}
		if ((GClass567.gclass934_0.gclass615_0 & GEnum148.DoubleTime) > GEnum148.None)
		{
			this.gclass729_0.double_0 *= GClass1124.smethod_18(GEnum148.DoubleTime);
		}
	}

	// Token: 0x060027D2 RID: 10194 RVA: 0x000E7DEC File Offset: 0x000E5FEC
	internal virtual void ApplyGameplayMods()
	{
		GClass567.bool_10 = ((GClass567.gclass934_0.gclass615_0 & GEnum148.Relax) > GEnum148.None);
		GClass567.bool_11 = ((GClass567.gclass934_0.gclass615_0 & GEnum148.Relax2) > GEnum148.None);
		this.double_2 = (double)GClass1507.smethod_4().method_14() * GClass942.smethod_11(this.gclass934_0.gclass615_0, GClass567.smethod_0(), this.gclass1095_0.gclass1051_0);
		if ((GClass567.gclass934_0.gclass615_0 & GEnum148.SuddenDeath) <= GEnum148.None && (GClass567.gclass934_0.gclass615_0 & GEnum148.Easy) > GEnum148.None)
		{
			this.int_0 = 2;
		}
		if ((GClass567.gclass934_0.gclass615_0 & GEnum148.Flashlight) > GEnum148.None)
		{
			this.gclass1405_3 = new GClass1405(true);
			this.gclass1360_0 = new GClass1360(null, (GEnum196)3, GEnum275.Centre, (GEnum263)0, GStruct84.Zero, 1f, true, GStruct88.Black, null);
			this.LoadFlashlightTexture();
			this.gclass1405_3.method_11(this.gclass1360_0);
			this.gclass1360_1 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, GStruct84.Zero, 0.989f, true, GStruct88.TransparentBlack, null);
			this.gclass1360_1.bool_15 = false;
			this.gclass1360_1.gstruct84_2 = new GStruct84((float)GClass1187.gclass1433_0.int_0, (float)GClass1187.gclass1433_0.int_1);
			this.gclass1405_3.method_11(this.gclass1360_1);
		}
	}

	// Token: 0x060027D3 RID: 10195 RVA: 0x000E7F60 File Offset: 0x000E6160
	protected virtual void LoadFlashlightTexture()
	{
		if (this.gclass1360_0 == null)
		{
			return;
		}
		string name = "flashlightv2";
		byte[] array = ResourcesStore.ResourceManager.GetObject(name) as byte[];
		if (array == null)
		{
			throw new Exception("Couldn't load flashlight!");
		}
		this.gclass1360_0.SetTexture(GClass1380.smethod_6(array));
	}

	// Token: 0x060027D4 RID: 10196 RVA: 0x000E7FAC File Offset: 0x000E61AC
	internal virtual void ApplyBeatmapSkinPreference()
	{
		if (GClass567.bool_21)
		{
			return;
		}
		if (!string.IsNullOrEmpty(GClass1507.smethod_4().string_18) && GClass1507.smethod_4().method_0())
		{
			if (!GClass651.smethod_9(GClass1507.smethod_4().string_18, false) && !GClass567.bool_21)
			{
				GClass1233.smethod_4("This beatmap is requesting a skin preference of '" + GClass1507.smethod_4().string_18 + "'.  Please download this skin for the intended experience", GStruct88.OrangeRed, 6000, null);
				return;
			}
		}
		else
		{
			GClass651.smethod_9(null, false);
		}
	}

	// Token: 0x060027D5 RID: 10197 RVA: 0x000E802C File Offset: 0x000E622C
	internal virtual void CreateModSprites()
	{
		if (this.AllowsScoreSubmission() && !GClass942.smethod_3(GClass567.gclass934_0.gclass615_0))
		{
			GClass1360 gclass = new GClass1360(GClass1422.smethod_1("play-unranked", (GEnum199)7, null), (GEnum196)7, GEnum275.Centre, (GEnum263)0, new GStruct84(0f, 45f), 0f, true, GStruct88.White, null);
			gclass.method_14(2000);
			this.gclass567_0.gclass1405_8.method_11(gclass);
		}
	}

	// Token: 0x060027D6 RID: 10198
	internal abstract GClass1095 CreateHitObjectManager();

	// Token: 0x060027D7 RID: 10199 RVA: 0x0001EDE9 File Offset: 0x0001CFE9
	internal virtual void CreateComboCounter()
	{
		this.gclass717_0 = new GClass717(this.gclass1405_1);
	}

	// Token: 0x060027D8 RID: 10200
	internal abstract void GenerateAutoplayReplay();

	// Token: 0x060027D9 RID: 10201 RVA: 0x0001EDFC File Offset: 0x0001CFFC
	internal void method_5()
	{
		if (this.gclass729_0 != null)
		{
			this.gclass729_0.Hide();
		}
		if (this.gclass717_0 != null)
		{
			this.gclass717_0.Hide();
		}
	}

	// Token: 0x060027DA RID: 10202 RVA: 0x0001EE24 File Offset: 0x0001D024
	internal void method_6()
	{
		if (this.gclass729_0 != null)
		{
			this.gclass729_0.Show();
		}
		if (this.gclass717_0 != null)
		{
			this.gclass717_0.Show();
		}
	}

	// Token: 0x060027DB RID: 10203 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void BeforeObjectUpdate()
	{
	}

	// Token: 0x060027DC RID: 10204 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void AfterObjectUpdate()
	{
	}

	// Token: 0x060027DD RID: 10205 RVA: 0x000E80A4 File Offset: 0x000E62A4
	internal virtual void Draw()
	{
		if (this.bool_0)
		{
			if (this.gclass729_0 != null)
			{
				this.gclass729_0.Method3946();
			}
			if ((GClass567.gclass934_0.gclass615_0 & GEnum148.Flashlight) > GEnum148.None)
			{
				this.gclass1405_3.method_21();
			}
			if (this.gclass533_0 != null)
			{
				this.gclass533_0.method_4();
			}
		}
	}

	// Token: 0x060027DE RID: 10206 RVA: 0x000E8104 File Offset: 0x000E6304
	internal virtual void UpdateFlashlight()
	{
		if (this.gclass1360_0.GetTexture() != null && this.gclass1405_3.list_2.Count != 0 && this.gclass1360_0.GetTexture().gpuTexture.HasContent())
		{
			if (GClass567.bool_6)
			{
				return;
			}
			if (GClass567.bool_23 && this.gclass567_0.gclass1360_0 != null)
			{
				this.gclass1360_0.gstruct84_1 = new GStruct84(Math.Max(0f, Math.Min(640f, this.gclass567_0.gclass1360_0.gstruct84_1.X / GClass1187.gclass1433_0.method_2())), Math.Max(0f, Math.Min(480f, this.gclass567_0.gclass1360_0.gstruct84_1.Y / GClass1187.gclass1433_0.method_2())));
			}
			GClass1058 gclass = this.gclass567_0.gclass1056_0 as GClass1058;
			if (gclass != null && gclass.bool_16)
			{
				if (!this.gclass1360_1.bool_3)
				{
					this.gclass1360_1.float_3 = 0.8f;
				}
			}
			else if (this.gclass1360_1.bool_3)
			{
				this.gclass1360_1.float_3 = 0f;
			}
			float num = 8f;
			if (!GClass635.bool_1)
			{
				int num2 = this.gclass717_0.GetCombo() + GClass1486.gclass1493_2.method_5();
				if (GClass1486.gclass1491_27.method_0())
				{
					this.int_3 = Math.Max(this.int_3, num2);
					num2 = this.int_3;
				}
				num = ((num2 < 100) ? 3.2f : ((num2 >= 200) ? 2f : 2.6f));
			}
			if (this.gclass1360_0.float_2 > num)
			{
				this.gclass1360_0.float_2 = (float)Math.Max((double)this.gclass1360_0.float_2 - 0.1 * GClass1187.double_0, (double)num);
				return;
			}
			if (this.gclass1360_0.float_2 < num)
			{
				this.gclass1360_0.float_2 = (float)Math.Min((double)this.gclass1360_0.float_2 + 0.1 * GClass1187.double_0, (double)num);
			}
		}
	}

	// Token: 0x060027DF RID: 10207 RVA: 0x000E8324 File Offset: 0x000E6524
	internal void method_7()
	{
		if (this.bool_0)
		{
			this.UpdateModeState();
			this.UpdateHealthDrain();
			if (this.gclass729_0 != null)
			{
				using (Class49.smethod_6(this.class49_0))
				{
					this.gclass729_0.Update();
				}
			}
			this.UpdateComboDisplay();
			if (this.gclass533_0 != null)
			{
				this.gclass533_0.Update();
			}
			this.gclass742_0.method_2();
			Class54 @class = this.class54_0;
			if (@class != null)
			{
				@class.method_0(GClass567.gclass934_0);
			}
			Class58.smethod_1(GClass567.gclass934_0, Class54.smethod_1(GClass567.gclass567_0));
			Class34 class2 = this.class34_0;
			if (class2 == null)
			{
				return;
			}
			class2.method_7();
		}
	}

	// Token: 0x060027E0 RID: 10208 RVA: 0x000E83E8 File Offset: 0x000E65E8
	internal virtual void JudgeCurrentObject()
	{
		if (this.gclass567_0.gclass1056_0 != null)
		{
			bool flag = this.gclass567_0.gclass1056_0 is GClass1058 && ((GClass1058)this.gclass567_0.gclass1056_0).bool_16;
			this.ApplyJudgement(this.gclass567_0.gclass1056_0.JudgeAtPosition(GClass1328.gstruct84_0), this.gclass567_0.gclass1056_0);
			bool flag2 = this.gclass567_0.gclass1056_0 is GClass1058 && ((GClass1058)this.gclass567_0.gclass1056_0).bool_16;
			this.gclass567_0.bool_15 |= (flag != flag2);
		}
	}

	// Token: 0x060027E1 RID: 10209 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void UpdateModeState()
	{
	}

	// Token: 0x060027E2 RID: 10210 RVA: 0x000E849C File Offset: 0x000E669C
	internal virtual void UpdateHealthDrain()
	{
		if (this.gclass729_0 != null && (this.gclass934_0.gclass615_0 & GEnum148.SuddenDeath) > GEnum148.None && this.gclass934_0.ushort_5 > 0)
		{
			this.gclass729_0.SetHealth(0.0);
		}
	}

	// Token: 0x060027E3 RID: 10211 RVA: 0x0001EE4C File Offset: 0x0001D04C
	internal virtual void UpdateComboDisplay()
	{
		this.gclass717_0.UpdateDisplay();
	}

	// Token: 0x060027E4 RID: 10212 RVA: 0x0001EE59 File Offset: 0x0001D059
	internal virtual void ResetCombo()
	{
		this.gclass717_0.Reset();
	}

	// Token: 0x060027E5 RID: 10213 RVA: 0x0001EE66 File Offset: 0x0001D066
	internal virtual void UpdateModeInputEffects()
	{
		if (!this.bool_0)
		{
		}
	}

	// Token: 0x060027E6 RID: 10214 RVA: 0x000E84EC File Offset: 0x000E66EC
	internal virtual bool HandleFailure(bool bool_2)
	{
		if (!bool_2)
		{
			if (this.int_0 > 0)
			{
				this.method_8(false);
				return false;
			}
			if (!GClass567.bool_0)
			{
				foreach (GClass1056 gclass in this.gclass1095_0.list_4)
				{
					gclass.StopHitSounds();
				}
				GClass1519.smethod_109();
				GClass567.bool_0 = true;
				GClass567.int_0 = GClass1519.int_4;
				if (!GClass1328.smethod_0() && GClass567.smethod_0() == GEnum149.Osu && (this.gclass934_0.gclass615_0 & (GEnum148.Autoplay | GEnum148.Cinema)) == GEnum148.None)
				{
					GClass1051 gclass2 = GClass1507.smethod_4();
					Class62.smethod_13((gclass2 != null) ? gclass2.string_8 : null);
				}
				if (GClass567.smethod_0() != GEnum149.OsuMania)
				{
					GClass567.gclass934_0.list_1.Add(new GClass1183(GClass1519.int_4 + 5, this.GetReplayCursorPosition().X, this.GetReplayCursorPosition().Y, GEnum186.None));
				}
				if ((this.gclass934_0.gclass615_0 & GEnum148.Perfect) > GEnum148.None)
				{
					GClass567.smethod_14(false);
				}
				else
				{
					this.gclass1538_0 = GClass1519.smethod_23("failsound", 100, (GEnum199)7, false);
				}
			}
			return true;
		}
		else
		{
			if (this.int_0 > 0)
			{
				this.method_8(true);
				return false;
			}
			if (GClass567.smethod_0() != GEnum149.OsuMania)
			{
				if (GClass567.smethod_0() != GEnum149.Taiko)
				{
					this.gclass567_0.method_0(true);
					return true;
				}
			}
			return true;
		}
	}

	// Token: 0x060027E7 RID: 10215 RVA: 0x000E865C File Offset: 0x000E685C
	internal void method_8(bool bool_2)
	{
		if (this.gclass729_0.method_2() < 160.0)
		{
			this.gclass729_0.AddHealth(160.0);
			this.gclass729_0.bool_0 = true;
			this.gclass729_0.double_0 = 0.07999999821186066;
			this.gclass729_0.FadeMarkerColour(GStruct88.Red);
			this.gclass729_0.FadeMarkerColour(GStruct88.White);
		}
		if (!bool_2)
		{
			GClass567.bool_8 = true;
			GClass1519.smethod_106();
			GClass1519.smethod_23("readys", 100, (GEnum199)7, false);
		}
		this.gclass567_0.method_0(false);
		this.int_0--;
	}

	// Token: 0x060027E8 RID: 10216 RVA: 0x000E870C File Offset: 0x000E690C
	internal virtual void FinalizeScore()
	{
		this.gclass567_0.bool_20 = true;
		this.gclass934_0.bool_1 = !GClass567.bool_0;
		this.gclass934_0.bool_3 = (this.int_1 - this.gclass934_0.int_0 <= 0);
		if (this.gclass729_0 != null && this.gclass729_0.method_6())
		{
			List<GClass1357> list_ = this.gclass1405_0.list_2;
			lock (list_)
			{
				foreach (GClass1357 gclass in this.gclass1405_0.list_2)
				{
					((GClass1360)gclass).method_15(700, (GEnum264)0, 0);
				}
			}
			list_ = this.gclass1405_2.list_2;
			lock (list_)
			{
				foreach (GClass1357 gclass2 in this.gclass1405_2.list_2)
				{
					((GClass1360)gclass2).method_15(700, (GEnum264)0, 0);
				}
			}
			this.gclass729_0.method_7(false);
			return;
		}
	}

	// Token: 0x060027E9 RID: 10217 RVA: 0x000E8884 File Offset: 0x000E6A84
	internal void method_9(bool bool_2)
	{
		this.gclass934_0 = GClass567.gclass934_0;
		this.gclass934_0.ResetJudgements(bool_2);
		if (this.bool_0)
		{
			if (this.gclass717_0 != null)
			{
				this.gclass717_0.Reset();
			}
			if (this.gclass729_0 != null)
			{
				this.gclass729_0.ResetToFull();
			}
		}
	}

	// Token: 0x060027EA RID: 10218 RVA: 0x000E88D8 File Offset: 0x000E6AD8
	private void method_10()
	{
		if (GClass651.gclass646_0.ComboSoundBursts.Count != 0 && this.int_5 != this.gclass717_0.GetCombo())
		{
			int num = GClass651.gclass646_0.ComboSoundBursts.BinarySearch(this.gclass717_0.GetCombo());
			if (num >= 0)
			{
				GClass1519.smethod_23("comboburst-" + num.ToString(), 100, (GEnum199)7, true);
			}
			this.int_5 = this.gclass717_0.GetCombo();
		}
	}

	// Token: 0x060027EB RID: 10219 RVA: 0x000E8954 File Offset: 0x000E6B54
	internal virtual void OnJudgementApplied(GEnum162 genum162_0, double double_5, bool bool_2, GClass1056 gclass1056_0)
	{
		if (bool_2)
		{
			this.method_10();
		}
		if (double_5 > 0.0 && this.gclass729_0 != null)
		{
			this.gclass729_0.PulseMarker();
			if (this.gclass729_0.method_2() > 180.0)
			{
				using (Class49.smethod_6(this.class49_0))
				{
					this.gclass729_0.AddMarkerBurst();
				}
			}
		}
	}

	// Token: 0x060027EC RID: 10220 RVA: 0x000E89D8 File Offset: 0x000E6BD8
	internal virtual bool ShouldProcessHitInput()
	{
		return !GClass635.bool_1 && ((GClass567.bool_2 && GClass567.bool_10) || (GClass1187.bool_4 && (GClass1328.genum103_0 == GEnum103.Pressed || GClass1328.genum103_5 == GEnum103.Pressed)) || GClass1328.genum103_0 != GClass1328.genum103_1 || GClass1328.genum103_5 != GClass1328.genum103_6);
	}

	// Token: 0x060027ED RID: 10221 RVA: 0x000E8A30 File Offset: 0x000E6C30
	internal virtual void ApplyJudgement(GEnum162 genum162_0, GClass1056 gclass1056_0)
	{
		if (genum162_0 == (GEnum162)0)
		{
			return;
		}
		this.gclass567_0.gclass1056_1 = gclass1056_0;
		this.gclass567_0.method_119(genum162_0, gclass1056_0);
		bool bool_ = gclass1056_0.bool_7;
		bool flag = true;
		int num = 0;
		double num2 = 0.0;
		bool flag2 = false;
		GEnum162 genum = genum162_0;
		if (genum > (GEnum162)0)
		{
			genum &= (GEnum162)(-12648449);
		}
		GClass934 gclass = this.gclass934_0;
		if (((gclass != null) ? gclass.gclass1040_0 : null) != null && genum > (GEnum162)0)
		{
			genum &= (GEnum162)(-14745601);
		}
		double num3;
		if (genum <= (GEnum162)257)
		{
			if (genum <= (GEnum162)7)
			{
				if (genum <= (GEnum162)(-262144))
				{
					if (genum == (GEnum162)(-1048576))
					{
						num3 = 0.0;
						goto IL_CCF;
					}
					if (genum == (GEnum162)(-524288))
					{
						num3 = this.gclass1095_0.GetDifficultyRange((double)GClass1117.smethod_4(GEnum170.DrainRate, GClass1507.smethod_4().float_2), -4.0, -15.0, -28.0);
						flag = false;
						goto IL_CCF;
					}
					if (genum == (GEnum162)(-262144))
					{
						num3 = this.gclass1095_0.GetDifficultyRange((double)GClass1117.smethod_4(GEnum170.DrainRate, GClass1507.smethod_4().float_2), -4.0, -15.0, -28.0);
						goto IL_CCF;
					}
				}
				else if (genum != (GEnum162)(-131072))
				{
					if (genum != (GEnum162)(-65536))
					{
						if (genum == (GEnum162)7)
						{
							num3 = 0.5 - (double)GClass1117.smethod_4(GEnum170.DrainRate, GClass1507.smethod_4().float_2) * 0.05;
							num = 0;
							if (this.gclass934_0.genum149_0 == GEnum149.OsuMania && this.gclass934_0.gclass1040_0 != null)
							{
								flag = false;
								goto IL_CCF;
							}
							goto IL_CCF;
						}
					}
					else
					{
						num3 = ((this.gclass934_0.gclass1040_0 == null || !(gclass1056_0 is GClass1070)) ? ((double)(0f - (GClass1117.smethod_4(GEnum170.DrainRate, GClass1507.smethod_4().float_2) + 1f)) * 1.5) : ((double)(0f - (GClass1117.smethod_4(GEnum170.DrainRate, GClass1507.smethod_4().float_2) + 1f)) * 0.75));
						if (bool_)
						{
							GClass934 gclass2 = this.gclass934_0;
							gclass2.ushort_5 += 1;
							goto IL_CCF;
						}
						goto IL_CCF;
					}
				}
				else
				{
					num3 = this.gclass1095_0.GetDifficultyRange((double)GClass1117.smethod_4(GEnum170.DrainRate, GClass1507.smethod_4().float_2), -6.0, -25.0, -40.0);
					if (bool_)
					{
						GClass934 gclass3 = this.gclass934_0;
						gclass3.ushort_5 += 1;
						goto IL_CCF;
					}
					goto IL_CCF;
				}
			}
			else if (genum <= (GEnum162)32)
			{
				if (genum != (GEnum162)8)
				{
					if (genum != (GEnum162)16)
					{
						if (genum == (GEnum162)32)
						{
							if (bool_)
							{
								GClass934 gclass4 = this.gclass934_0;
								gclass4.ushort_4 += 1;
							}
							if (this.bool_0)
							{
								this.int_4++;
							}
							return;
						}
					}
					else
					{
						num = 10;
						flag = false;
						num3 = this.double_1 * 3.0 * 0.10000000149011612;
						if (bool_)
						{
							GClass934 gclass5 = this.gclass934_0;
							gclass5.ushort_2 += 1;
							goto IL_CCF;
						}
						goto IL_CCF;
					}
				}
				else
				{
					num = 10;
					num3 = this.double_1 * 3.0;
					GClass1058 gclass6 = this.gclass567_0.gclass1056_0 as GClass1058;
					if (gclass6 != null && !GClass651.smethod_20())
					{
						GClass1360 gclass7 = new GClass1360(GClass1422.smethod_1("sliderpoint10", (GEnum199)7, null), (GEnum196)1, GEnum275.Centre, (GEnum263)1, gclass6.gclass1362_0.gstruct84_1, 1f, false, GStruct88.White, null);
						gclass7.method_21(new GStruct84(0f, -10f), 300, (GEnum264)1);
						gclass7.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1519.int_4 + 300, GClass1519.int_4 + 360, (GEnum264)0));
						this.gclass1095_0.gclass1405_0.method_11(gclass7);
						goto IL_CCF;
					}
					goto IL_CCF;
				}
			}
			else if (genum <= (GEnum162)128)
			{
				if (genum != (GEnum162)64)
				{
					if (genum == (GEnum162)128)
					{
						num = 30;
						num3 = this.double_1 * 4.0;
						goto IL_CCF;
					}
				}
				else
				{
					num = 30;
					num3 = this.double_1 * 4.0;
					GClass1058 gclass8 = this.gclass567_0.gclass1056_0 as GClass1058;
					if (gclass8 != null && !GClass651.smethod_20())
					{
						GClass1360 gclass9 = new GClass1360(GClass1422.smethod_1("sliderpoint30", (GEnum199)7, null), (GEnum196)1, GEnum275.Centre, (GEnum263)1, gclass8.gclass1362_0.gstruct84_1, 1f, false, GStruct88.White, null);
						gclass9.method_21(new GStruct84(0f, -10f), 300, (GEnum264)1);
						gclass9.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1519.int_4 + 300, GClass1519.int_4 + 360, (GEnum264)0));
						this.gclass1095_0.gclass1405_0.method_11(gclass9);
						goto IL_CCF;
					}
					goto IL_CCF;
				}
			}
			else if (genum != (GEnum162)256)
			{
				if (genum == (GEnum162)257)
				{
					num = 50;
					flag = !gclass1056_0.HasObjectType(GEnum165.Slider);
					flag2 = true;
					num3 = this.double_0 * 6.0 + this.double_1 * this.gclass1095_0.GetDifficultyRange((double)GClass1117.smethod_4(GEnum170.DrainRate, GClass1507.smethod_4().float_2), 3.2, 0.4, 0.4);
					if (bool_)
					{
						GClass934 gclass10 = this.gclass934_0;
						gclass10.ushort_2 += 1;
						goto IL_CCF;
					}
					goto IL_CCF;
				}
			}
			else
			{
				num = 50;
				flag = !gclass1056_0.HasObjectType(GEnum165.Slider);
				flag2 = true;
				num3 = this.double_1 * this.gclass1095_0.GetDifficultyRange((double)GClass1117.smethod_4(GEnum170.DrainRate, GClass1507.smethod_4().float_2), 3.2, 0.4, 0.4);
				if (bool_)
				{
					GClass934 gclass11 = this.gclass934_0;
					gclass11.ushort_2 += 1;
					goto IL_CCF;
				}
				goto IL_CCF;
			}
		}
		else if (genum <= (GEnum162)32768)
		{
			if (genum <= (GEnum162)2048)
			{
				switch (genum)
				{
				case (GEnum162)512:
				{
					num = ((this is GClass723) ? 150 : 100);
					flag = !gclass1056_0.HasObjectType(GEnum165.Slider);
					GClass934 gclass12 = this.gclass934_0;
					if (gclass12 != null && gclass12.genum149_0 == GEnum149.Taiko)
					{
						GClass934 gclass13 = this.gclass934_0;
						if (((gclass13 != null) ? gclass13.gclass1040_0 : null) != null)
						{
							flag = true;
						}
					}
					flag2 = true;
					num3 = this.double_1 * this.gclass1095_0.GetDifficultyRange((double)GClass1117.smethod_4(GEnum170.DrainRate, GClass1507.smethod_4().float_2), 17.6, 2.2, 2.2);
					if (bool_)
					{
						GClass934 gclass14 = this.gclass934_0;
						gclass14.ushort_0 += 1;
						goto IL_CCF;
					}
					goto IL_CCF;
				}
				case (GEnum162)513:
					num = 100;
					flag = !gclass1056_0.HasObjectType(GEnum165.Slider);
					flag2 = true;
					num3 = this.double_0 * 6.0 + this.double_1 * this.gclass1095_0.GetDifficultyRange((double)GClass1117.smethod_4(GEnum170.DrainRate, GClass1507.smethod_4().float_2), 17.6, 2.2, 2.2);
					if (bool_)
					{
						GClass934 gclass15 = this.gclass934_0;
						gclass15.ushort_0 += 1;
						goto IL_CCF;
					}
					goto IL_CCF;
				case (GEnum162)514:
					num = 100;
					flag = !gclass1056_0.HasObjectType(GEnum165.Slider);
					flag2 = true;
					num3 = this.double_0 * 10.0 + this.double_1 * this.gclass1095_0.GetDifficultyRange((double)GClass1117.smethod_4(GEnum170.DrainRate, GClass1507.smethod_4().float_2), 17.6, 2.2, 2.2);
					if (bool_)
					{
						GClass934 gclass16 = this.gclass934_0;
						gclass16.ushort_0 += 1;
						GClass934 gclass17 = this.gclass934_0;
						gclass17.ushort_4 += 1;
						goto IL_CCF;
					}
					goto IL_CCF;
				default:
					switch (genum)
					{
					case (GEnum162)1024:
					{
						num = 300;
						flag = !gclass1056_0.HasObjectType(GEnum165.Slider);
						GClass934 gclass18 = this.gclass934_0;
						if (gclass18 != null && gclass18.genum149_0 == GEnum149.Taiko)
						{
							GClass934 gclass19 = this.gclass934_0;
							if (((gclass19 != null) ? gclass19.gclass1040_0 : null) != null)
							{
								flag = true;
							}
						}
						flag2 = true;
						num3 = this.double_1 * 6.0;
						if (bool_)
						{
							GClass934 gclass20 = this.gclass934_0;
							gclass20.ushort_1 += 1;
							goto IL_CCF;
						}
						goto IL_CCF;
					}
					case (GEnum162)1025:
						num = 300;
						flag = !gclass1056_0.HasObjectType(GEnum165.Slider);
						flag2 = true;
						num3 = this.double_0 * 6.0 + this.double_1 * 6.0;
						if (bool_)
						{
							GClass934 gclass21 = this.gclass934_0;
							gclass21.ushort_1 += 1;
							goto IL_CCF;
						}
						goto IL_CCF;
					case (GEnum162)1026:
						num = 300;
						flag = !gclass1056_0.HasObjectType(GEnum165.Slider);
						flag2 = true;
						num3 = this.double_0 * 10.0 + this.double_1 * 6.0;
						if (bool_)
						{
							GClass934 gclass22 = this.gclass934_0;
							gclass22.ushort_1 += 1;
							GClass934 gclass23 = this.gclass934_0;
							gclass23.ushort_4 += 1;
							goto IL_CCF;
						}
						goto IL_CCF;
					case (GEnum162)1027:
						break;
					case (GEnum162)1028:
						num = 300;
						flag = !gclass1056_0.HasObjectType(GEnum165.Slider);
						flag2 = true;
						num3 = this.double_0 * 14.0 + this.double_1 * 6.0;
						if (bool_)
						{
							GClass934 gclass24 = this.gclass934_0;
							gclass24.ushort_1 += 1;
							GClass934 gclass25 = this.gclass934_0;
							gclass25.ushort_3 += 1;
							goto IL_CCF;
						}
						goto IL_CCF;
					default:
						if (genum == (GEnum162)2048)
						{
							num = 100;
							num3 = this.double_1 * 3.0;
							if (bool_)
							{
								GClass934 gclass26 = this.gclass934_0;
								gclass26.ushort_0 += 1;
								goto IL_CCF;
							}
							goto IL_CCF;
						}
						break;
					}
					break;
				}
			}
			else if (genum <= (GEnum162)8192)
			{
				if (genum == (GEnum162)4096)
				{
					num = 0;
					num3 = this.double_1 * 1.7;
					flag = false;
					goto IL_CCF;
				}
				if (genum == (GEnum162)8192)
				{
					num = 100;
					num3 = this.double_1 * 1.7;
					flag = false;
					goto IL_CCF;
				}
			}
			else
			{
				if (genum == (GEnum162)16384)
				{
					num = 1100;
					num3 = this.double_1 * 2.0;
					flag = false;
					goto IL_CCF;
				}
				if (genum == (GEnum162)32768)
				{
					num = 300;
					flag = false;
					num3 = 0.0001;
					if (gclass1056_0.bool_3)
					{
						num = (int)((float)num * 1.2f);
						goto IL_CCF;
					}
					goto IL_CCF;
				}
			}
		}
		else if (genum <= (GEnum162)16777216)
		{
			if (genum == (GEnum162)1048576)
			{
				num = 300;
				num3 = 0.0;
				flag = false;
				goto IL_CCF;
			}
			if (genum != (GEnum162)2097152)
			{
				if (genum == (GEnum162)16777216)
				{
					num = 50;
					flag2 = true;
					num3 = (double)(0f - (GClass1117.smethod_4(GEnum170.DrainRate, GClass1507.smethod_4().float_2) + 1f)) * 0.32;
					if (bool_)
					{
						GClass934 gclass27 = this.gclass934_0;
						gclass27.ushort_2 += 1;
						goto IL_CCF;
					}
					goto IL_CCF;
				}
			}
			else
			{
				num = 300;
				flag2 = true;
				num3 = 0.0;
				GClass934 gclass28 = this.gclass934_0;
				if (((gclass28 != null) ? gclass28.gclass1040_0 : null) == null)
				{
					flag = false;
					goto IL_CCF;
				}
				goto IL_CCF;
			}
		}
		else if (genum <= (GEnum162)67108864)
		{
			if (genum != (GEnum162)33554432)
			{
				if (genum == (GEnum162)67108864)
				{
					num = 200;
					flag2 = true;
					num3 = this.double_1 * (0.8 - (double)GClass1117.smethod_4(GEnum170.DrainRate, GClass1507.smethod_4().float_2) * 0.08);
					if (bool_)
					{
						GClass934 gclass29 = this.gclass934_0;
						gclass29.ushort_4 += 1;
						goto IL_CCF;
					}
					goto IL_CCF;
				}
			}
			else
			{
				num = 100;
				flag2 = true;
				num3 = 0.0;
				if (bool_)
				{
					GClass934 gclass30 = this.gclass934_0;
					gclass30.ushort_0 += 1;
					goto IL_CCF;
				}
				goto IL_CCF;
			}
		}
		else if (genum != (GEnum162)134217728)
		{
			if (genum == (GEnum162)268435456)
			{
				num = GClass1039.int_1;
				flag2 = true;
				num3 = this.double_1 * (1.1 - (double)GClass1117.smethod_4(GEnum170.DrainRate, GClass1507.smethod_4().float_2) * 0.1);
				if (bool_)
				{
					GClass934 gclass31 = this.gclass934_0;
					gclass31.ushort_3 += 1;
					goto IL_CCF;
				}
				goto IL_CCF;
			}
		}
		else
		{
			num = 300;
			flag2 = true;
			num3 = this.double_1 * (1.0 - (double)GClass1117.smethod_4(GEnum170.DrainRate, GClass1507.smethod_4().float_2) * 0.1);
			if (bool_)
			{
				GClass934 gclass32 = this.gclass934_0;
				gclass32.ushort_1 += 1;
				goto IL_CCF;
			}
			goto IL_CCF;
		}
		num3 = 0.0;
		flag = false;
		IL_CCF:
		if (this.gclass934_0.genum149_0 == GEnum149.OsuMania)
		{
			int num4 = 0;
			double num5 = GClass942.smethod_11(GClass567.gclass934_0.gclass615_0 & GEnum148.ScoreIncreaseMods, GClass567.smethod_0(), this.gclass1095_0.gclass1051_0);
			if (genum <= (GEnum162)33554432)
			{
				if (genum != (GEnum162)(-65536))
				{
					if (genum != (GEnum162)16777216)
					{
						if (genum == (GEnum162)33554432)
						{
							this.double_3 -= 24.0 / num5;
							num4 = 8;
						}
					}
					else
					{
						this.double_3 -= 44.0 / num5;
						num4 = 4;
					}
				}
				else
				{
					this.double_3 = -56.0 / num5;
					num4 = 0;
				}
			}
			else if (genum != (GEnum162)67108864)
			{
				if (genum != (GEnum162)134217728)
				{
					if (genum == (GEnum162)268435456)
					{
						this.double_3 += 2.0;
						num4 = 32;
					}
				}
				else
				{
					this.double_3 += 1.0;
					num4 = 32;
				}
			}
			else
			{
				this.double_3 -= 8.0 / num5;
				num4 = 16;
			}
			if (this.gclass934_0.ushort_6 != 0 && (int)this.gclass934_0.ushort_6 % GClass1039.int_4 == 0)
			{
				this.double_3 = (double)GClass1039.int_3;
			}
			this.double_3 = Math.Max(0.0, Math.Min(this.double_3, (double)GClass1039.int_3));
			num2 = Math.Sqrt(this.double_3) * (double)num4 * this.double_2 / (double)GClass1039.int_1;
		}
		int num6 = 0;
		if (genum162_0 > (GEnum162)0 && (genum162_0 & (GEnum162)12648448) > (GEnum162)0)
		{
			if (num > 0)
			{
				if (!flag)
				{
					num += num / 5;
				}
			}
			else
			{
				num = gclass1056_0.int_14 / 50 * 50;
			}
			if ((genum162_0 & (GEnum162)8388608) > (GEnum162)0)
			{
				num6 = -1;
			}
		}
		gclass1056_0.int_14 = num;
		if (flag2)
		{
			GEnum149 genum2 = GClass567.smethod_0();
			if (genum2 != GEnum149.Taiko)
			{
				if (genum2 != GEnum149.OsuMania)
				{
					num += (int)((double)Math.Max(0, this.gclass717_0.GetCombo() - 1) * ((double)(num / 25) * this.double_2));
				}
				else
				{
					if (this.gclass934_0.gclass1040_0 == null)
					{
						this.gclass934_0.SetRawScore((int)this.gclass934_0.double_0);
					}
					num2 += (double)num * this.double_2 / (double)GClass1039.int_1;
					num = (int)num2;
				}
			}
			else
			{
				num += (int)((double)(num / 35 * 2 * (GClass1507.smethod_4().method_14() + 1)) * GClass942.smethod_11(this.gclass934_0.gclass615_0, GClass567.smethod_0(), this.gclass1095_0.gclass1051_0)) * (Math.Min(100, this.gclass717_0.GetCombo() + num6) / 10);
				if ((genum == (GEnum162)2097152 && GClass567.bool_33) || gclass1056_0.bool_3)
				{
					num = (int)((float)num * 1.2f);
				}
			}
		}
		if (genum162_0 > (GEnum162)0)
		{
			if ((genum162_0 & (GEnum162)12582912) > (GEnum162)0)
			{
				if (num > 0)
				{
					if (!flag)
					{
						num += num / 5;
					}
				}
				else
				{
					num = gclass1056_0.int_14 / 50 * 50;
				}
				if ((genum162_0 & (GEnum162)8388608) > (GEnum162)0)
				{
					flag = false;
				}
			}
			if ((genum162_0 & (GEnum162)2162688) > (GEnum162)0)
			{
				if (flag)
				{
					if (gclass1056_0.int_14 == 300)
					{
						GClass934 gclass33 = this.gclass934_0;
						gclass33.ushort_3 += 1;
					}
					else if (gclass1056_0.int_14 == 150)
					{
						GClass934 gclass34 = this.gclass934_0;
						gclass34.ushort_4 += 1;
					}
				}
				num *= 2;
			}
		}
		if (flag)
		{
			if (genum162_0 > (GEnum162)0)
			{
				GClass934 gclass35 = this.gclass934_0;
				int val = this.gclass934_0.int_0;
				GClass717 gclass36 = this.gclass717_0;
				int num7 = gclass36.GetCombo() + 1;
				gclass36.SetCombo(num7);
				gclass35.int_0 = Math.Max(val, num7);
				this.gclass934_0.ushort_6 = (ushort)this.gclass717_0.GetCombo();
			}
			else
			{
				if (this.gclass717_0.GetCombo() > 20 && (!GClass567.bool_10 || GClass1486.gclass1491_23.method_0()) && !GClass567.bool_11 && !GClass567.bool_66)
				{
					GClass1519.smethod_28(GClass1519.smethod_47("combobreak", false, true, (GEnum199)7), 100, 0f, false, 1f, true);
					if (GClass1187.bool_6)
					{
						GClass1187.gclass1367_0.method_39(GStruct88.Red, 2000);
						GClass1187.gclass1367_0.float_2 = 0.8f;
						GClass1187.gclass1367_0.method_24(1f, 2000, (GEnum264)25);
					}
				}
				GClass934 gclass37 = this.gclass934_0;
				this.gclass717_0.SetCombo(0);
				gclass37.ushort_6 = 0;
				if ((this.gclass934_0.gclass615_0 & GEnum148.SuddenDeath) > GEnum148.None)
				{
					this.gclass729_0.SetHealth(0.0);
				}
			}
		}
		if (this.gclass567_0.genum99_0 != (GEnum99)0)
		{
			this.OnJudgementApplied(genum162_0, num3, flag, gclass1056_0);
		}
		if (num3 > 0.0)
		{
			this.gclass729_0.AddHealth(num3);
		}
		else
		{
			this.gclass729_0.Drain(0.0 - num3);
		}
		if (bool_ || (genum162_0 & (GEnum162)8388608) > (GEnum162)0)
		{
			GClass1040 gclass1040_ = this.gclass934_0.gclass1040_0;
			if (gclass1040_ != null)
			{
				switch (this.gclass934_0.genum149_0)
				{
				case GEnum149.Taiko:
					gclass1040_.method_1(new GClass1047(genum162_0, flag, flag2));
					break;
				case GEnum149.CatchTheBeat:
					gclass1040_.method_1(new GClass1049(genum162_0, flag, flag2));
					break;
				case GEnum149.OsuMania:
					gclass1040_.method_1(new GClass1048(genum162_0, flag, flag2));
					break;
				default:
					gclass1040_.method_1(new GClass1046(genum162_0, flag, flag2));
					break;
				}
			}
			else
			{
				GClass934 gclass38 = this.gclass934_0;
				gclass38.SetRawScore(gclass38.GetScore() + num);
				this.gclass934_0.double_0 += num2;
			}
		}
		if (this.gclass567_0.genum99_0 == (GEnum99)2 && this.gclass533_0 != null)
		{
			this.gclass533_0.OnJudged(genum162_0);
		}
		if (this.bool_0)
		{
			this.int_4++;
		}
		this.gclass567_0.method_1();
	}

	// Token: 0x060027EE RID: 10222 RVA: 0x0001EE70 File Offset: 0x0001D070
	internal virtual void RecoverHealthForBreak()
	{
		if (this.gclass729_0 != null)
		{
			this.gclass729_0.method_9(190.0);
		}
	}

	// Token: 0x060027EF RID: 10223 RVA: 0x000E9CEC File Offset: 0x000E7EEC
	internal virtual void CreateComboParticles()
	{
		double num = GClass1545.smethod_2();
		for (int i = 0; i < Math.Min(16, this.gclass717_0.GetCombo() / 6); i++)
		{
			int int_ = GClass1187.int_2 + GClass1545.smethod_1(300, 1000);
			if (num > 0.5 || this.gclass717_0.GetCombo() >= 100)
			{
				GStruct84 gstruct84_ = new GStruct84(-10f, (float)GClass1545.smethod_1(0, 480));
				GClass1360 gclass = new GClass1360(this.gclass567_0.gclass1380_0, (GEnum196)6, GEnum275.Centre, (GEnum263)0, gstruct84_, 0.05f, false, GStruct88.White, null);
				GClass1413 gclass2 = new GClass1413(GEnum201.Scale, 1f, GClass1545.smethod_6(1f, 3f), GClass1187.int_2, int_, (GEnum264)0);
				GClass1413 gclass3 = new GClass1413(GEnum201.Fade, 1f, 0f, GClass1187.int_2, int_, (GEnum264)0);
				GClass1413 gclass4 = new GClass1413(GEnum201.Rotation, GClass1545.smethod_6(-2f, 2f), GClass1545.smethod_6(-2f, 2f), GClass1187.int_2, int_, (GEnum264)0);
				gclass2.genum264_0 = (GEnum264)1;
				gclass3.genum264_0 = (GEnum264)1;
				gclass4.genum264_0 = (GEnum264)1;
				gclass.list_0.Add(gclass2);
				gclass.list_0.Add(gclass3);
				gclass.list_0.Add(gclass4);
				this.gclass1405_2.method_11(gclass);
				GClass1187.gclass1385_0.method_1(gclass, null, false).gstruct84_0 = new GStruct84((float)GClass1545.smethod_1(100, 500), (float)GClass1545.smethod_1(-120, 0));
			}
			if (num <= 0.5 || this.gclass717_0.GetCombo() >= 100)
			{
				GStruct84 gstruct84_ = new GStruct84((float)(GClass1187.gclass1433_0.method_0() + 10), (float)GClass1545.smethod_1(0, 480));
				GClass1360 gclass5 = new GClass1360(this.gclass567_0.gclass1380_0, (GEnum196)6, GEnum275.Centre, (GEnum263)0, gstruct84_, 0.05f, false, GStruct88.White, null);
				GClass1413 gclass6 = new GClass1413(GEnum201.Scale, 1f, GClass1545.smethod_6(1f, 2.5f), GClass1187.int_2, int_, (GEnum264)0);
				GClass1413 gclass7 = new GClass1413(GEnum201.Fade, 1f, 0f, GClass1187.int_2, int_, (GEnum264)0);
				GClass1413 gclass8 = new GClass1413(GEnum201.Rotation, GClass1545.smethod_6(-2f, 2f), GClass1545.smethod_6(-2f, 2f), GClass1187.int_2, int_, (GEnum264)0);
				gclass6.genum264_0 = (GEnum264)1;
				gclass7.genum264_0 = (GEnum264)1;
				gclass8.genum264_0 = (GEnum264)1;
				gclass5.list_0.Add(gclass6);
				gclass5.list_0.Add(gclass7);
				gclass5.list_0.Add(gclass8);
				this.gclass1405_2.method_11(gclass5);
				GClass1187.gclass1385_0.method_1(gclass5, null, false).gstruct84_0 = new GStruct84((float)GClass1545.smethod_1(-500, -100), (float)GClass1545.smethod_1(-120, 0));
			}
		}
	}

	// Token: 0x060027F0 RID: 10224 RVA: 0x000E9FD0 File Offset: 0x000E81D0
	internal virtual void ShowComboBurst()
	{
		double num = GClass1545.smethod_2();
		if (this.gclass1380_0 != null && this.gclass1380_0.Length != 0)
		{
			if (GClass651.gclass646_0.ComboBurstRandom)
			{
				this.int_2 = GClass1545.smethod_1(0, this.gclass1380_0.Length);
			}
			GClass1360 gclass = new GClass1360(this.gclass1380_0[this.int_2], (GEnum196)6, GEnum275.BottomLeft, (GEnum263)0, GStruct84.Zero, 1f, false, GStruct88.White, null);
			GStruct84 gstruct84_ = (num > 0.5) ? new GStruct84((float)GClass1187.gclass1433_0.method_0(), 480f) : new GStruct84((float)(-(float)this.gclass1380_0[this.int_2].method_2()) * 0.625f, 480f);
			GStruct84 gstruct84_2 = (num > 0.5) ? new GStruct84((float)GClass1187.gclass1433_0.method_0() - (float)this.gclass1380_0[this.int_2].method_2() * 0.625f, 480f) : new GStruct84(0f, 480f);
			if (num > 0.5)
			{
				gclass.method_44(true);
			}
			GClass1413 item = new GClass1413(gstruct84_, gstruct84_2, GClass1187.int_2, GClass1187.int_2 + 700, (GEnum264)1);
			gclass.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1187.int_2 + 200, GClass1187.int_2 + 1200, (GEnum264)2));
			gclass.list_0.Add(item);
			this.gclass567_0.gclass1405_4.method_11(gclass);
			this.int_2 = (this.int_2 + 1) % this.gclass1380_0.Length;
		}
		this.CreateComboParticles();
	}

	// Token: 0x060027F1 RID: 10225 RVA: 0x000EA170 File Offset: 0x000E8370
	internal void method_11()
	{
		this.gclass567_0.float_0 = 1f;
		this.gclass567_0.gclass635_0.method_13(1f);
		for (int i = 0; i < 50; i++)
		{
			int num = GClass1519.int_4 + i * 10;
			int int_ = num + GClass1545.smethod_1(300, 1000);
			GClass1413 gclass = new GClass1413(GEnum201.Scale, 1f, GClass1545.smethod_6(1f, GClass1486.gclass1491_91 ? 2.1f : 2.8f), num, int_, (GEnum264)0);
			GClass1413 gclass2 = new GClass1413(GEnum201.Fade, 1f, 0f, num, int_, (GEnum264)0);
			GClass1413 gclass3 = new GClass1413(GEnum201.Rotation, GClass1545.smethod_6(-2f, 2f), GClass1545.smethod_6(-2f, 2f), num, int_, (GEnum264)0);
			gclass.genum264_0 = (GEnum264)1;
			gclass2.genum264_0 = (GEnum264)1;
			gclass3.genum264_0 = (GEnum264)1;
			GStruct84 gstruct84_ = new GStruct84(30f, 490f);
			GClass1360 gclass4 = new GClass1360(this.gclass567_0.gclass1380_0, (GEnum196)6, GEnum275.Centre, (GEnum263)1, gstruct84_, 0.05f, false, GStruct88.White, null);
			gclass4.list_0.Add(gclass);
			gclass4.list_0.Add(gclass2);
			gclass4.list_0.Add(gclass3);
			this.gclass1405_2.method_11(gclass4);
			GClass1187.gclass1385_0.method_1(gclass4, new GStruct84?(new GStruct84((float)GClass1545.smethod_1(300, 450), (float)GClass1545.smethod_1(-800, -700))), false).float_0 = 60f;
			gstruct84_ = new GStruct84((float)(GClass1187.gclass1433_0.method_0() - 30), 490f);
			GClass1360 gclass5 = new GClass1360(this.gclass567_0.gclass1380_0, (GEnum196)6, GEnum275.Centre, (GEnum263)1, gstruct84_, 0.05f, false, GStruct88.White, null);
			gclass5.list_0.Add(gclass);
			gclass5.list_0.Add(gclass2);
			gclass5.list_0.Add(gclass3);
			this.gclass1405_2.method_11(gclass5);
			GClass1187.gclass1385_0.method_1(gclass5, new GStruct84?(new GStruct84((float)GClass1545.smethod_1(-450, -300), (float)GClass1545.smethod_1(-800, -700))), false).float_0 = 60f;
		}
	}

	// Token: 0x060027F2 RID: 10226 RVA: 0x000EA3B8 File Offset: 0x000E85B8
	internal virtual void ApplyKiaiHitLighting()
	{
		if (!this.gclass567_0.bool_32)
		{
			return;
		}
		int num = (int)(GClass1519.smethod_75() * 0.75 * 100.0 / GClass1519.smethod_37());
		foreach (GClass1056 gclass in this.gclass567_0.gclass1095_0.list_4)
		{
			int num2 = num;
			if (num2 + GClass1519.int_4 > gclass.int_1)
			{
				num2 = gclass.int_1 - GClass1519.int_4;
			}
			if (num2 >= 0 && !gclass.bool_1 && gclass.IsActive() && gclass.list_1.Count != 0)
			{
				float num3 = 0f;
				int num4 = Math.Max(25, 300 - (int)gclass.gstruct88_0.R - (int)gclass.gstruct88_0.G - (int)gclass.gstruct88_0.B);
				GStruct88 gstruct88_ = new GStruct88((byte)Math.Min((int)gclass.gstruct88_0.R + num4, 255), (byte)Math.Min((int)gclass.gstruct88_0.G + num4, 255), (byte)Math.Min((int)gclass.gstruct88_0.B + num4, 255));
				if (GClass1486.gclass1491_75)
				{
					GClass1360 gclass2 = new GClass1360(GClass1422.smethod_1("lighting", (GEnum199)7, null), gclass.list_1[0].genum196_0, GEnum275.Centre, (GEnum263)2, gclass.gstruct84_0, 0f, false, gclass.gstruct88_0, null);
					gclass2.float_2 = 1.2f;
					gclass2.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 0.5f, GClass1519.int_4, GClass1519.int_4 + 50, (GEnum264)0));
					gclass2.list_0.Add(new GClass1413(GEnum201.Fade, 0.5f, num3, GClass1519.int_4 + 50, GClass1519.int_4 + num2 * 2, (GEnum264)0));
					gclass2.bool_7 = true;
					this.gclass567_0.gclass1095_0.gclass1405_0.method_11(gclass2);
				}
				foreach (GClass1360 gclass3 in gclass.CreateLightingSprites())
				{
					if (gclass3 != null && gclass3.bool_3)
					{
						gclass3.genum263_0 = (GEnum263)2;
						gclass3.float_0 += 0.1f;
						gclass3.bool_7 = true;
						gclass3.bool_0 = false;
						gclass3.gstruct88_0 = gstruct88_;
						gclass3.list_0.RemoveAll(new Predicate<GClass1413>(GClass722.GClass728.Instance.method_0));
						gclass3.list_0.Add(new GClass1413(GEnum201.Fade, gclass3.float_3 * 0.3f, num3 * gclass3.float_3, GClass1519.int_4, GClass1519.int_4 + num2, (GEnum264)0));
						this.gclass567_0.gclass1095_0.gclass1405_0.method_11(gclass3);
					}
				}
			}
		}
	}

	// Token: 0x060027F3 RID: 10227 RVA: 0x0001EE8E File Offset: 0x0001D08E
	internal virtual void OnKiaiStateChanged(bool bool_2)
	{
		if (bool_2)
		{
			this.method_11();
		}
	}

	// Token: 0x060027F4 RID: 10228 RVA: 0x0001EE99 File Offset: 0x0001D099
	internal virtual GEnum164 GetHitAttemptDisposition(GClass1056 gclass1056_0)
	{
		return GClass966.smethod_0(this.gclass1095_0, gclass1056_0);
	}

	// Token: 0x060027F5 RID: 10229 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void OnSectionPassStateChanged(bool bool_2)
	{
	}

	// Token: 0x060027F6 RID: 10230 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void OnModDisplayShown()
	{
	}

	// Token: 0x060027F7 RID: 10231 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void AdjustStoryboardSprite(GClass1360 gclass1360_2)
	{
	}

	// Token: 0x060027F8 RID: 10232 RVA: 0x000090C4 File Offset: 0x000072C4
	internal virtual bool CapturesCursor()
	{
		return false;
	}

	// Token: 0x04001CA5 RID: 7333
	protected readonly GClass1405 gclass1405_0;

	// Token: 0x04001CA6 RID: 7334
	protected readonly GClass1405 gclass1405_1;

	// Token: 0x04001CA7 RID: 7335
	internal GClass717 gclass717_0;

	// Token: 0x04001CA8 RID: 7336
	internal GClass934 gclass934_0;

	// Token: 0x04001CA9 RID: 7337
	internal GClass1095 gclass1095_0;

	// Token: 0x04001CAA RID: 7338
	internal GClass729 gclass729_0;

	// Token: 0x04001CAB RID: 7339
	internal bool bool_0;

	// Token: 0x04001CAC RID: 7340
	protected GClass567 gclass567_0;

	// Token: 0x04001CAD RID: 7341
	internal int int_0;

	// Token: 0x04001CAE RID: 7342
	protected internal GClass742 gclass742_0;

	// Token: 0x04001CAF RID: 7343
	internal GClass533 gclass533_0;

	// Token: 0x04001CB0 RID: 7344
	internal Class54 class54_0;

	// Token: 0x04001CB1 RID: 7345
	internal Class34 class34_0;

	// Token: 0x04001CB2 RID: 7346
	private Class49 class49_0;

	// Token: 0x04001CB3 RID: 7347
	protected GClass1405 gclass1405_2;

	// Token: 0x04001CB4 RID: 7348
	protected GClass1405 gclass1405_3;

	// Token: 0x04001CB5 RID: 7349
	internal int int_1;

	// Token: 0x04001CB6 RID: 7350
	protected int int_2;

	// Token: 0x04001CB7 RID: 7351
	protected GClass1380[] gclass1380_0;

	// Token: 0x04001CB8 RID: 7352
	internal GClass1360 gclass1360_0;

	// Token: 0x04001CB9 RID: 7353
	private int int_3;

	// Token: 0x04001CBA RID: 7354
	internal GClass1360 gclass1360_1;

	// Token: 0x04001CBB RID: 7355
	private GClass1538 gclass1538_0;

	// Token: 0x04001CBC RID: 7356
	internal double double_0 = 1.0;

	// Token: 0x04001CBD RID: 7357
	internal double double_1 = 1.0;

	// Token: 0x04001CBE RID: 7358
	internal double double_2 = 1.0;

	// Token: 0x04001CBF RID: 7359
	private double double_3 = (double)GClass1039.int_3;

	// Token: 0x04001CC0 RID: 7360
	public static GClass722 gclass722_0;

	// Token: 0x04001CC1 RID: 7361
	protected double double_4;

	// Token: 0x04001CC2 RID: 7362
	protected GStruct84 gstruct84_0;

	// Token: 0x04001CC3 RID: 7363
	internal int int_4;

	// Token: 0x04001CC4 RID: 7364
	protected bool bool_1;

	// Token: 0x04001CC5 RID: 7365
	private int int_5;

	// Token: 0x02000515 RID: 1301
	[Attribute2]
	[Serializable]
	public sealed class GClass728
	{
		// Token: 0x060027F9 RID: 10233 RVA: 0x0001EEA7 File Offset: 0x0001D0A7
		internal bool method_0(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Fade;
		}

		// Token: 0x04001CC6 RID: 7366
		public static readonly GClass722.GClass728 Instance = new GClass722.GClass728();

		// Token: 0x04001CC7 RID: 7367
		public static GDelegate130 voidDelegate;

		// Token: 0x04001CC8 RID: 7368
		public static Predicate<GClass1413> predicate;
	}
}
