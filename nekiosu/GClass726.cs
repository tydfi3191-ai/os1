using System;
using System.Collections.Generic;
using osu_gameplay;

// Token: 0x0200075C RID: 1884
public sealed class GClass726 : GClass722
{
	// Token: 0x06003754 RID: 14164 RVA: 0x00028999 File Offset: 0x00026B99
	public GClass726(GClass567 gclass567_1) : base(gclass567_1)
	{
	}

	// Token: 0x06003755 RID: 14165 RVA: 0x000289A2 File Offset: 0x00026BA2
	internal override void PreloadJudgementTextures()
	{
		base.PreloadJudgementTextures();
	}

	// Token: 0x06003756 RID: 14166 RVA: 0x000289AA File Offset: 0x00026BAA
	public override void Dispose()
	{
		base.Dispose();
	}

	// Token: 0x06003757 RID: 14167 RVA: 0x000289B2 File Offset: 0x00026BB2
	internal override bool ShouldHideCursor()
	{
		if (GClass567.bool_7)
		{
			return !GClass1328.smethod_5();
		}
		return base.ShouldHideCursor();
	}

	// Token: 0x06003758 RID: 14168 RVA: 0x00170E10 File Offset: 0x0016F010
	internal override void CreateModSprites()
	{
		base.CreateModSprites();
		this.gclass729_0 = this.gclass1095_0.gclass1005_0.gclass731_0;
		if (!GClass1486.smethod_8((GEnum213)0))
		{
			GClass1233.smethod_1(string.Format(GClass1311.smethod_0(GEnum116.Tips_ManiaSpeedChange), GClass1338.smethod_9(GEnum189.IncreaseSpeed), GClass1338.smethod_9(GEnum189.DecreaseSpeed)), 2500, (GEnum197)0);
			GClass1486.smethod_9((GEnum213)0, true);
		}
		if (GClass1486.gclass1491_58)
		{
			this.gclass1380_0 = GClass1422.smethod_4("comboburst-mania", (GEnum199)7, true);
		}
	}

	// Token: 0x06003759 RID: 14169 RVA: 0x0001EE66 File Offset: 0x0001D066
	internal override void UpdateModeState()
	{
		if (!this.bool_0)
		{
		}
	}

	// Token: 0x0600375A RID: 14170 RVA: 0x000289CA File Offset: 0x00026BCA
	protected override void CreateScoreMeter()
	{
		if (GClass1486.gclass1494_13 == GEnum163.Colour)
		{
			this.gclass533_0 = new GClass535(GClass1187.gclass1187_0, this.gclass1095_0);
			return;
		}
		base.CreateScoreMeter();
	}

	// Token: 0x0600375B RID: 14171 RVA: 0x00170E90 File Offset: 0x0016F090
	internal override void InitializeHealthDrain()
	{
		this.gclass1095_0.gclass1005_0.gclass731_0.double_1 = this.method_15();
		if ((GClass567.gclass934_0.gclass615_0 & GEnum148.HalfTime) > GEnum148.None)
		{
			this.gclass1095_0.gclass1005_0.gclass731_0.double_1 *= GClass1124.smethod_18(GEnum148.HalfTime);
		}
		base.InitializeHealthDrain();
	}

	// Token: 0x0600375C RID: 14172 RVA: 0x00170EFC File Offset: 0x0016F0FC
	internal override void ApplyGameplayMods()
	{
		GClass1099 gclass = (GClass1099)this.gclass1095_0;
		double num = GClass942.smethod_11(GClass567.gclass934_0.gclass615_0 & ~(GEnum148.Hidden | GEnum148.HardRock | GEnum148.DoubleTime | GEnum148.Flashlight | GEnum148.FadeIn), GClass567.smethod_0(), gclass.gclass1051_0);
		this.double_2 = (double)GClass1039.int_0 / (double)gclass.int_28 * num;
		if ((GClass567.gclass934_0.gclass615_0 & GEnum148.SuddenDeath) <= GEnum148.None && (GClass567.gclass934_0.gclass615_0 & GEnum148.Easy) > GEnum148.None)
		{
			this.int_0 = 2;
		}
		if ((GClass567.gclass934_0.gclass615_0 & GEnum148.Flashlight) > GEnum148.None)
		{
			this.gclass1405_3 = new GClass1405(true);
			this.gclass1360_0 = new GClass1360(null, (GEnum196)3, GEnum275.CentreLeft, (GEnum263)0, new GStruct84(0f, 220f), 1f, true, GStruct88.White, null);
			this.gclass1360_0.float_2 = 1.4f;
			this.gclass1405_3.method_11(this.gclass1360_0);
			this.LoadFlashlightTexture();
		}
	}

	// Token: 0x0600375D RID: 14173 RVA: 0x00170FF8 File Offset: 0x0016F1F8
	protected override void LoadFlashlightTexture()
	{
		if (this.gclass1360_0 == null)
		{
			return;
		}
		this.bool_1 = true;
		byte[] array = ResourcesStore.ResourceManager.GetObject("flashlightv2_mania") as byte[];
		if (array == null)
		{
			this.bool_1 = false;
			array = (ResourcesStore.ResourceManager.GetObject("flashlight2") as byte[]);
		}
		this.gclass1360_0.SetTexture(GClass1380.smethod_6(array));
	}

	// Token: 0x0600375E RID: 14174 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void UpdateFlashlight()
	{
	}

	// Token: 0x0600375F RID: 14175 RVA: 0x000289F6 File Offset: 0x00026BF6
	internal override void UpdateModeInputEffects()
	{
		if (this.bool_0 && !GClass567.bool_6)
		{
			this.gclass1095_0.gclass1005_0.method_20();
		}
	}

	// Token: 0x06003760 RID: 14176 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void JudgeCurrentObject()
	{
	}

	// Token: 0x06003761 RID: 14177 RVA: 0x00028A17 File Offset: 0x00026C17
	internal override GStruct84 GetScoreboardPosition()
	{
		return new GStruct84(0f, 135f);
	}

	// Token: 0x06003762 RID: 14178 RVA: 0x000090C4 File Offset: 0x000072C4
	internal override bool IsScoreboardMirrored()
	{
		return false;
	}

	// Token: 0x06003763 RID: 14179 RVA: 0x0017105C File Offset: 0x0016F25C
	internal override void FinalizeScore()
	{
		base.FinalizeScore();
		this.gclass934_0.SetRawScore((int)Math.Round(this.gclass934_0.double_0));
		if (this.gclass934_0.GetScore() == 999999)
		{
			this.gclass934_0.SetRawScore(1000000);
		}
		if (this.gclass934_0.ushort_5 + this.gclass934_0.ushort_2 + this.gclass934_0.ushort_0 == 0 && (double)((float)this.gclass934_0.ushort_4 / (float)this.gclass934_0.GetJudgementCount()) < 0.1)
		{
			this.gclass934_0.bool_3 = true;
		}
		else
		{
			this.gclass934_0.bool_3 = false;
		}
		this.gclass934_0.gclass615_0 = GClass1005.smethod_5(GClass1507.smethod_4(), this.gclass934_0.gclass615_0);
		this.int_4++;
	}

	// Token: 0x06003764 RID: 14180 RVA: 0x00028A28 File Offset: 0x00026C28
	internal override void BeforeObjectUpdate()
	{
		if (this.bool_0)
		{
			this.gclass1095_0.gclass1005_0.method_18();
		}
	}

	// Token: 0x06003765 RID: 14181 RVA: 0x00028A42 File Offset: 0x00026C42
	internal override void AfterObjectUpdate()
	{
		if (this.bool_0)
		{
			this.gclass1095_0.gclass1005_0.method_19();
		}
	}

	// Token: 0x06003766 RID: 14182 RVA: 0x0017114C File Offset: 0x0016F34C
	internal override void Draw()
	{
		if (this.bool_0)
		{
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

	// Token: 0x06003767 RID: 14183 RVA: 0x00171198 File Offset: 0x0016F398
	internal override void CreateComboParticles()
	{
		foreach (GClass1005 gclass in this.gclass1095_0.gclass1005_0)
		{
			for (int i = 0; i < Math.Min(16, this.gclass717_0.GetCombo() / 16); i++)
			{
				int num = GClass1187.int_2 + GClass1545.smethod_1(300, 1000);
				GStruct84 gstruct84_ = new GStruct84(gclass.method_27() + 10f, (float)GClass1545.smethod_1((int)Math.Ceiling((double)gclass.method_25()), (int)Math.Floor((double)gclass.method_30())));
				GStruct84 gstruct84_2 = new GStruct84(gclass.method_29() - 10f, (float)GClass1545.smethod_1((int)Math.Ceiling((double)gclass.method_25()), (int)Math.Floor((double)gclass.method_30())));
				GClass1360 gclass2 = new GClass1360(this.gclass567_0.gclass1380_0, (GEnum196)6, GEnum275.Centre, (GEnum263)0, gstruct84_, 0.05f, false, GStruct88.White, null);
				GClass1360 gclass3 = gclass2.Clone();
				gclass3.gstruct84_1 = (gclass3.gstruct84_0 = gstruct84_2);
				gclass2.list_0.Add(new GClass1413(GEnum201.Scale, 1f, GClass1545.smethod_6(1f, 3f), GClass1187.int_2, num, (GEnum264)0)
				{
					genum264_0 = (GEnum264)1
				});
				gclass2.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1187.int_2, num, (GEnum264)0)
				{
					genum264_0 = (GEnum264)1
				});
				gclass2.list_0.Add(new GClass1413(GEnum201.Rotation, GClass1545.smethod_6(-2f, 2f), GClass1545.smethod_6(-2f, 2f), GClass1187.int_2, num, (GEnum264)0)
				{
					genum264_0 = (GEnum264)1
				});
				gclass3.list_0.Add(new GClass1413(GEnum201.Scale, 1f, GClass1545.smethod_6(1f, 3f), GClass1187.int_2, num, (GEnum264)0)
				{
					genum264_0 = (GEnum264)1
				});
				gclass3.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1187.int_2, num, (GEnum264)0)
				{
					genum264_0 = (GEnum264)1
				});
				gclass3.list_0.Add(new GClass1413(GEnum201.Rotation, GClass1545.smethod_6(-2f, 2f), GClass1545.smethod_6(-2f, 2f), GClass1187.int_2, num, (GEnum264)0)
				{
					genum264_0 = (GEnum264)1
				});
				this.gclass1405_2.method_11(gclass2);
				this.gclass1405_2.method_11(gclass3);
				GClass1187.gclass1385_0.method_1(gclass2, null, false).gstruct84_0 = new GStruct84((float)GClass1545.smethod_1(-500, -100), (float)GClass1545.smethod_1(-120, 0));
				GClass1187.gclass1385_0.method_1(gclass3, null, false).gstruct84_0 = new GStruct84((float)GClass1545.smethod_1(100, 500), (float)GClass1545.smethod_1(-120, 0));
			}
		}
	}

	// Token: 0x06003768 RID: 14184 RVA: 0x0017149C File Offset: 0x0016F69C
	internal override void ShowComboBurst()
	{
		switch (this.gclass1095_0.gclass1005_0.gclass647_0.ComboBurstStyle)
		{
		case GEnum156.Left:
			break;
		case GEnum156.Right:
			goto IL_4E;
		case GEnum156.Both:
			if (GClass1545.smethod_2() > 0.5)
			{
				goto IL_4E;
			}
			break;
		default:
			goto IL_73;
		}
		this.method_12(this.gclass1095_0.gclass1005_0, false);
		goto IL_73;
		IL_4E:
		GClass1005 gclass = this.gclass1095_0.gclass1005_0;
		while (gclass.method_3() != null)
		{
			gclass = gclass.method_3();
		}
		this.method_12(gclass, true);
		IL_73:
		this.CreateComboParticles();
		this.int_6 = this.gclass717_0.GetCombo() - this.gclass717_0.GetCombo() % 100;
	}

	// Token: 0x06003769 RID: 14185 RVA: 0x00171544 File Offset: 0x0016F744
	private void method_12(GClass1005 gclass1005_0, bool bool_2)
	{
		if (this.gclass1380_0 != null && this.gclass1380_0.Length != 0)
		{
			if (GClass651.gclass646_0.ComboBurstRandom)
			{
				this.int_2 = GClass1545.smethod_1(0, this.gclass1380_0.Length);
			}
			GClass1360 gclass = new GClass1360(this.gclass1380_0[this.int_2], (GEnum196)6, bool_2 ? GEnum275.BottomLeft : GEnum275.BottomRight, (GEnum263)0, GStruct84.Zero, 1f, false, GStruct88.White, null);
			GStruct84 gstruct84_ = new GStruct84(bool_2 ? gclass1005_0.method_27() : gclass1005_0.method_29(), gclass1005_0.method_30());
			GStruct84 gstruct84_2 = new GStruct84(bool_2 ? gclass1005_0.method_29() : gclass1005_0.method_27(), gclass1005_0.method_30());
			gclass.method_44(bool_2);
			gclass.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, GClass1187.int_2, GClass1187.int_2 + 250, (GEnum264)2));
			gclass.list_0.Add(new GClass1413(gstruct84_, gstruct84_2, GClass1187.int_2, GClass1187.int_2 + 1400, (GEnum264)22));
			gclass.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1187.int_2 + 400, GClass1187.int_2 + 1400, (GEnum264)2));
			this.gclass567_0.gclass1405_4.method_11(gclass);
			this.int_2 = (this.int_2 + 1) % this.gclass1380_0.Length;
		}
	}

	// Token: 0x0600376A RID: 14186 RVA: 0x00028A5C File Offset: 0x00026C5C
	internal override void SetPlayfieldOpacity(float float_1)
	{
		this.gclass1095_0.gclass1005_0.method_34(float_1);
		base.SetPlayfieldOpacity(float_1);
	}

	// Token: 0x0600376B RID: 14187 RVA: 0x00028A76 File Offset: 0x00026C76
	internal override bool IsSectionPassing()
	{
		return this.gclass1095_0.gclass1005_0.gclass731_0.method_2() >= 160.0;
	}

	// Token: 0x0600376C RID: 14188 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool AllowsScoreSubmission()
	{
		return true;
	}

	// Token: 0x0600376D RID: 14189 RVA: 0x00028A9B File Offset: 0x00026C9B
	internal override bool AreAllObjectsJudged()
	{
		return this.gclass934_0.GetJudgementCount() == this.int_1;
	}

	// Token: 0x0600376E RID: 14190 RVA: 0x001716A4 File Offset: 0x0016F8A4
	internal override bool ShouldProcessHitInput()
	{
		GClass1005 gclass1005_ = this.gclass1095_0.gclass1005_0;
		for (int i = 0; i < gclass1005_.list_0.Count; i++)
		{
			if (gclass1005_.list_0[i].method_22() != gclass1005_.list_0[i].bool_2)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600376F RID: 14191 RVA: 0x00028AB0 File Offset: 0x00026CB0
	internal override GClass1095 CreateHitObjectManager()
	{
		return new GClass1099(true);
	}

	// Token: 0x06003770 RID: 14192 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool CanResumeWithoutCursorClick()
	{
		return true;
	}

	// Token: 0x06003771 RID: 14193 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void CreateHealthBar()
	{
	}

	// Token: 0x06003772 RID: 14194 RVA: 0x00028AB8 File Offset: 0x00026CB8
	internal override void CreateComboCounter()
	{
		this.gclass717_0 = new GClass719(this.gclass1405_1, this.gclass1095_0.gclass1005_0, true);
	}

	// Token: 0x06003773 RID: 14195 RVA: 0x00028AD7 File Offset: 0x00026CD7
	internal override bool IsComboBurstThreshold()
	{
		return this.gclass717_0.GetCombo() - this.int_6 >= 100;
	}

	// Token: 0x06003774 RID: 14196 RVA: 0x000090C4 File Offset: 0x000072C4
	internal override bool ShouldShowBreakSections()
	{
		return false;
	}

	// Token: 0x06003775 RID: 14197 RVA: 0x001716FC File Offset: 0x0016F8FC
	internal override void ApplyJudgement(GEnum162 genum162_0, GClass1056 gclass1056_0)
	{
		if ((gclass1056_0.bool_1 && genum162_0 != (GEnum162)0) || genum162_0 == (GEnum162)(-1048576))
		{
			if (genum162_0 == (GEnum162)(-65536) || genum162_0 == (GEnum162)(-1048576))
			{
				this.int_6 = 0;
			}
			this.gclass567_0.method_10(genum162_0 != (GEnum162)(-65536) && genum162_0 != (GEnum162)(-1048576));
		}
		base.ApplyJudgement(genum162_0, gclass1056_0);
	}

	// Token: 0x06003776 RID: 14198 RVA: 0x0017175C File Offset: 0x0016F95C
	internal override void GenerateAutoplayReplay()
	{
		GClass1328.gclass934_0.list_1 = new List<GClass1183>();
		List<GClass1183> list_ = GClass1328.gclass934_0.list_1;
		list_.Add(new GClass1183(0, 0f, this.float_0, GEnum186.None));
		for (int i = 0; i < this.gclass1095_0.int_18; i++)
		{
			GClass726.GClass999 generateAutoplayReplayClosure = new GClass726.GClass999();
			generateAutoplayReplayClosure.gclass726_0 = this;
			generateAutoplayReplayClosure.gclass1069_0 = (GClass1069)this.gclass1095_0.list_3[i];
			if (generateAutoplayReplayClosure.gclass1069_0.int_1 < GClass1328.int_2)
			{
				generateAutoplayReplayClosure.gclass1069_0.bool_1 = true;
			}
			else
			{
				generateAutoplayReplayClosure.int_0 = 0;
				if (this.gclass1095_0.gclass1005_0.method_41())
				{
					generateAutoplayReplayClosure.int_0 = this.gclass1095_0.gclass1005_0.list_0[(generateAutoplayReplayClosure.gclass1069_0.gclass996_0 != this.gclass1095_0.gclass1005_0.list_0.Count - 1) ? (generateAutoplayReplayClosure.gclass1069_0.gclass996_0 + 1) : 0].method_19();
				}
				else
				{
					generateAutoplayReplayClosure.int_0 = generateAutoplayReplayClosure.gclass1069_0.gclass996_0.method_19();
				}
				this.method_14(list_, generateAutoplayReplayClosure.gclass1069_0.int_0, generateAutoplayReplayClosure.int_0);
				if (generateAutoplayReplayClosure.gclass1069_0.genum160_0 == (GEnum160)1)
				{
					list_.ForEach(delegate(GClass1183 gclass1183_0)
					{
						if (gclass1183_0.int_0 > generateAutoplayReplayClosure.gclass1069_0.int_0 && gclass1183_0.int_0 < generateAutoplayReplayClosure.gclass1069_0.int_1)
						{
							gclass1183_0.float_0 = (float)generateAutoplayReplayClosure.gclass726_0.method_13((int)gclass1183_0.float_0, generateAutoplayReplayClosure.int_0);
						}
					});
					this.method_14(list_, generateAutoplayReplayClosure.gclass1069_0.int_1 - 1, -generateAutoplayReplayClosure.int_0);
				}
				else
				{
					this.method_14(list_, generateAutoplayReplayClosure.gclass1069_0.int_0 + 1, -generateAutoplayReplayClosure.int_0);
				}
			}
		}
		GClass567.gclass934_0.list_1 = GClass1328.gclass934_0.list_1;
		GClass567.gclass934_0.string_1 = "osu!topus!";
	}

	// Token: 0x06003777 RID: 14199 RVA: 0x00028AF2 File Offset: 0x00026CF2
	private int method_13(int int_8, int int_9)
	{
		if (int_9 > 0)
		{
			int_8 = (((int_8 & int_9) <= 0) ? (int_8 | int_9) : (int_8 & ~int_9));
		}
		else if ((int_8 & -int_9) > 0)
		{
			int_8 &= ~(-int_9);
		}
		return int_8;
	}

	// Token: 0x06003778 RID: 14200 RVA: 0x00171988 File Offset: 0x0016FB88
	private void method_14(List<GClass1183> list_0, int int_8, int int_9)
	{
		GClass726.GClass1000 addKeyChangeFrameClosure = new GClass726.GClass1000();
		addKeyChangeFrameClosure.int_0 = int_8;
		int num = list_0.FindLastIndex((GClass1183 gclass1183_0) => gclass1183_0.int_0 <= addKeyChangeFrameClosure.int_0);
		if (num < 0)
		{
			list_0.Add(new GClass1183(addKeyChangeFrameClosure.int_0, (float)this.method_13(0, int_9), this.float_0, GEnum186.None));
			return;
		}
		if (addKeyChangeFrameClosure.int_0 == 0)
		{
			list_0.Insert(num + 1, new GClass1183(0, (float)this.method_13((int)list_0[num].float_0, int_9), this.float_0, GEnum186.None));
			return;
		}
		if (list_0[num].int_0 == addKeyChangeFrameClosure.int_0)
		{
			list_0[num].float_0 = (float)this.method_13((int)list_0[num].float_0, int_9);
			return;
		}
		list_0.Insert(num + 1, new GClass1183(addKeyChangeFrameClosure.int_0, (float)this.method_13((int)list_0[num].float_0, int_9), this.float_0, GEnum186.None));
	}

	// Token: 0x06003779 RID: 14201 RVA: 0x00171A9C File Offset: 0x0016FC9C
	internal double method_15()
	{
		double num = 0.05;
		double difficultyRange = this.gclass1095_0.GetDifficultyRange((double)GClass1117.smethod_4(GEnum170.DrainRate, GClass1507.smethod_4().float_2), 195.0, 160.0, 60.0);
		this.gclass1095_0.GetDifficultyRange((double)GClass1117.smethod_4(GEnum170.DrainRate, GClass1507.smethod_4().float_2), 198.0, 170.0, 80.0);
		double difficultyRange2 = this.gclass1095_0.GetDifficultyRange((double)GClass1117.smethod_4(GEnum170.DrainRate, GClass1507.smethod_4().float_2), 198.0, 180.0, 80.0);
		double difficultyRange3 = this.gclass1095_0.GetDifficultyRange((double)GClass1117.smethod_4(GEnum170.DrainRate, GClass1507.smethod_4().float_2), 8.0, 4.0, 0.0);
		int num2;
		for (;;)
		{
			IL_378:
			this.int_1 = 0;
			num2 = 0;
			this.gclass729_0.ResetToFull();
			this.gclass717_0.SetCombo(0);
			GClass567.gclass934_0.ResetJudgements(false);
			double num3 = this.gclass729_0.method_2();
			int num4 = this.gclass1095_0.list_3[0].int_0 - this.gclass1095_0.int_0;
			bool flag = false;
			int count = this.gclass567_0.gclass635_0.list_0.Count;
			int num5 = 0;
			int i = 0;
			while (i < this.gclass1095_0.int_18)
			{
				GClass1056 gclass = this.gclass1095_0.list_3[i];
				int num6 = num4;
				int num7 = 0;
				if (count > 0 && num5 < count)
				{
					GClass629 gclass2 = this.gclass567_0.gclass635_0.list_0[num5];
					if (gclass2.int_2 >= num6 && gclass2.int_0 <= gclass.int_0)
					{
						num7 = gclass2.GetDuration();
						num5++;
					}
				}
				this.gclass729_0.Drain(num * (double)(gclass.int_0 - num4 - num7));
				num4 = gclass.int_1;
				if (this.gclass729_0.method_2() < num3)
				{
					num3 = this.gclass729_0.method_2();
				}
				if (this.gclass729_0.method_2() > difficultyRange)
				{
					double num8 = num * (double)(gclass.int_1 - gclass.int_0);
					double num9 = Math.Max(0.0, num8 - this.gclass729_0.method_2());
					this.gclass729_0.Drain(num8);
					if (gclass is GClass1070)
					{
						if (GClass567.gclass934_0.gclass1040_0 != null)
						{
							this.ApplyJudgement((GEnum162)268435456, gclass);
							this.int_1++;
						}
						else
						{
							num2 += (gclass.int_1 - gclass.int_0) / GClass1039.int_2;
						}
					}
					if (num9 <= 0.0 || this.gclass729_0.method_2() - num9 > difficultyRange)
					{
						this.ApplyJudgement((GEnum162)268435456, gclass);
						gclass.double_1 = this.gclass729_0.method_2();
						this.int_1++;
						i++;
						continue;
					}
					flag = true;
					num *= 0.96;
				}
				else
				{
					flag = true;
					num *= 0.96;
				}
				IL_2BC:
				if (!flag && this.gclass729_0.method_2() < difficultyRange2)
				{
					flag = true;
					num *= 0.94;
					this.double_0 *= 1.01;
					this.double_1 *= 1.01;
				}
				double num10 = (this.gclass729_0.method_4() - 200.0) / (double)this.gclass1095_0.int_18;
				if (!flag && num10 < difficultyRange3)
				{
					flag = true;
					num *= 0.96;
					this.double_0 *= 1.02;
					this.double_1 *= 1.01;
				}
				if (flag)
				{
					goto IL_378;
				}
				goto IL_3FA;
			}
			goto IL_2BC;
		}
		IL_3FA:
		this.int_7 = num2;
		if (GClass1187.bool_15)
		{
			GClass568 gclass3 = this.gclass567_0 as GClass568;
			if (gclass3 != null)
			{
				gclass3.int_43 = GClass567.gclass934_0.GetScore();
				gclass3.int_42 = this.gclass717_0.GetCombo() + num2;
			}
		}
		return num;
	}

	// Token: 0x04002924 RID: 10532
	private int int_6;

	// Token: 0x04002925 RID: 10533
	private float float_0;

	// Token: 0x04002926 RID: 10534
	internal int int_7;

	// Token: 0x0200075D RID: 1885
	[Serializable]
	public sealed class GClass998
	{
		// Token: 0x04002927 RID: 10535
		public static readonly GClass726.GClass998 instance = new GClass726.GClass998();

		// Token: 0x04002928 RID: 10536
		public static GDelegate130 voidDelegate;
	}

	// Token: 0x0200075E RID: 1886
	public sealed class GClass999
	{
		// Token: 0x04002929 RID: 10537
		public GClass1069 gclass1069_0;

		// Token: 0x0400292A RID: 10538
		public int int_0;

		// Token: 0x0400292B RID: 10539
		public GClass726 gclass726_0;
	}

	// Token: 0x0200075F RID: 1887
	public sealed class GClass1000
	{
		// Token: 0x0400292C RID: 10540
		public int int_0;
	}
}
