using System;
using System.Collections.Generic;

// Token: 0x020006D3 RID: 1747
public sealed class GClass723 : GClass722
{
	// Token: 0x060033C8 RID: 13256 RVA: 0x000268A6 File Offset: 0x00024AA6
	public GClass723(GClass567 gclass567_1) : base(gclass567_1)
	{
	}

	// Token: 0x060033C9 RID: 13257 RVA: 0x000090C4 File Offset: 0x000072C4
	internal override bool ShouldShowBeatmapMessages()
	{
		return false;
	}

	// Token: 0x060033CA RID: 13258 RVA: 0x000268C5 File Offset: 0x00024AC5
	internal override GStruct84 GetReplayCursorPosition()
	{
		return new GStruct84((float)((GClass1328.bool_3 || GClass1328.bool_18) ? 0 : ((GClass1328.bool_5 || GClass1328.bool_20) ? 640 : 320)), 9999f);
	}

	// Token: 0x060033CB RID: 13259 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool ShouldShowScoreboard()
	{
		return true;
	}

	// Token: 0x060033CC RID: 13260 RVA: 0x000268FD File Offset: 0x00024AFD
	internal override GStruct84 GetScoreboardPosition()
	{
		return new GStruct84(0f, 264f);
	}

	// Token: 0x060033CD RID: 13261 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool AllowsScoreSubmission()
	{
		return true;
	}

	// Token: 0x060033CE RID: 13262 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool CanResumeWithoutCursorClick()
	{
		return true;
	}

	// Token: 0x060033CF RID: 13263 RVA: 0x000090C4 File Offset: 0x000072C4
	internal override bool ShouldShowLowHealthEffect()
	{
		return false;
	}

	// Token: 0x060033D0 RID: 13264 RVA: 0x000090C4 File Offset: 0x000072C4
	internal override bool ShouldPlayCountdown()
	{
		return false;
	}

	// Token: 0x060033D1 RID: 13265 RVA: 0x000090C4 File Offset: 0x000072C4
	internal override bool ShouldShowBreakSections()
	{
		return false;
	}

	// Token: 0x060033D2 RID: 13266 RVA: 0x00155140 File Offset: 0x00153340
	internal override bool AreAllObjectsJudged()
	{
		GClass934 gclass934_ = this.gclass934_0;
		if (((gclass934_ != null) ? gclass934_.gclass1040_0 : null) != null)
		{
			return this.gclass934_0.GetJudgementCount() == this.int_1;
		}
		return this.gclass1095_0.list_3.FindAll(new Predicate<GClass1056>(GClass723.GClass949.instance.method_0)).Count == this.gclass934_0.GetJudgementCount();
	}

	// Token: 0x060033D3 RID: 13267 RVA: 0x0002690E File Offset: 0x00024B0E
	internal override bool ShouldHideCursor()
	{
		return GClass567.bool_7 || base.ShouldHideCursor() || GClass1328.smethod_0();
	}

	// Token: 0x060033D4 RID: 13268 RVA: 0x00026928 File Offset: 0x00024B28
	protected override void CreateScoreDisplay()
	{
		this.gclass742_0 = new GClass743(this.gclass1405_1);
	}

	// Token: 0x060033D5 RID: 13269 RVA: 0x001551A8 File Offset: 0x001533A8
	internal override void ApplyGameplayMods()
	{
		base.ApplyGameplayMods();
		if ((GClass567.gclass934_0.gclass615_0 & GEnum148.Flashlight) > GEnum148.None)
		{
			GClass1360 gclass = new GClass1360(GClass1187.gclass1380_0, (GEnum196)3, GEnum275.TopLeft, (GEnum263)0, new GStruct84(640f, 0f), 0f, true, GStruct88.Black, null);
			gclass.float_2 = 1.6f;
			gclass.gstruct84_2 = new GStruct84((float)(GClass1187.gclass1433_0.method_0() - 640), (float)GClass1187.gclass1433_0.method_1());
			this.gclass1405_3.method_11(gclass);
		}
	}

	// Token: 0x060033D6 RID: 13270 RVA: 0x0015523C File Offset: 0x0015343C
	internal static bool smethod_0(int int_7)
	{
		double num = GClass1519.smethod_75();
		return GClass1519.smethod_63() % (num * 2.0 / (double)int_7) >= num / (double)int_7;
	}

	// Token: 0x060033D7 RID: 13271 RVA: 0x0002693B File Offset: 0x00024B3B
	public override void Dispose()
	{
		if (this.bool_0)
		{
			this.gclass735_0.Dispose();
		}
		base.Dispose();
	}

	// Token: 0x060033D8 RID: 13272 RVA: 0x00026956 File Offset: 0x00024B56
	internal override void AfterObjectUpdate()
	{
		if (this.bool_0)
		{
			base.AfterObjectUpdate();
			this.gclass735_0.gclass1405_0.float_0 = this.gclass1405_0.float_0;
			this.gclass735_0.Draw();
			this.method_12();
		}
	}

	// Token: 0x060033D9 RID: 13273 RVA: 0x0015526C File Offset: 0x0015346C
	internal override void UpdateModeState()
	{
		this.gclass735_0.Update();
		if (this.list_1.Count > 1)
		{
			this.list_1.RemoveAll(new Predicate<GClass1360>(GClass723.GClass949.instance.method_1));
		}
		if (GClass1187.bool_4)
		{
			foreach (GClass1360 gclass in this.list_0)
			{
				GClass1360 gclass2 = gclass;
				gclass2.gstruct84_1.X = gclass2.gstruct84_1.X + (gclass.gstruct84_0.X - gclass.gstruct84_1.X + 2f) * 0.065f;
				gclass.float_2 *= 0.965f;
				GClass1360 gclass3 = gclass;
				gclass3.gstruct84_1.Y = gclass3.gstruct84_1.Y - (float)gclass.int_0 / 11.5f;
				gclass.int_0 -= 7;
				if (gclass.int_0 < 70 && gclass.list_0.Count < 1)
				{
					gclass.method_15(300, (GEnum264)0, 0);
				}
				if (gclass.int_0 < -32)
				{
					gclass.bool_0 = false;
				}
			}
			this.list_0.RemoveAll(new Predicate<GClass1360>(GClass723.GClass949.instance.method_2));
		}
		if (this.gclass717_0.GetCombo() >= 50)
		{
			this.int_6 = ((!((this.gclass717_0.GetCombo() >= 150) ? GClass723.smethod_0(2) : GClass723.smethod_0(1))) ? 1 : 0);
			this.gclass1095_0.list_4.ForEach(delegate(GClass1056 gclass1056_1)
			{
				GClass1059 gclass4 = gclass1056_1 as GClass1059;
				if (gclass4 != null)
				{
					gclass4.gclass1076_0.gclass1362_0.method_49(this.int_6);
					return;
				}
				GClass1077 gclass5 = gclass1056_1 as GClass1077;
				if (gclass5 != null)
				{
					gclass5.gclass1362_0.method_49(this.int_6);
				}
			});
		}
		base.UpdateModeState();
	}

	// Token: 0x060033DA RID: 13274 RVA: 0x00155418 File Offset: 0x00153618
	private void method_12()
	{
		if (this.gclass1360_10 != null && this.gclass1360_10.int_3 >= 50)
		{
			float num;
			while ((num = (this.gclass1360_10.gstruct84_1.X + (float)this.gclass1360_10.int_3 * this.gclass1360_10.float_2 * 0.625f) * GClass1187.gclass1433_0.method_2()) <= (float)GClass1187.gclass1433_0.int_0)
			{
				GClass1360 gclass = this.gclass1360_10;
				this.gclass1360_10 = this.gclass1360_10.Clone();
				this.list_1.Add(this.gclass1360_10);
				float num2 = num / GClass1187.gclass1433_0.method_2();
				float x = gclass.list_0[0].gstruct84_1.X;
				this.gclass1360_10.gstruct84_1.X = num2;
				this.gclass1360_10.list_0[0].gstruct84_0.X = num2;
				this.gclass1360_10.list_0[0].gstruct84_1.X = x;
				this.gclass1360_10.list_0[0].int_0 = GClass1519.int_4;
				this.gclass1360_10.list_0[0].int_1 = (int)((float)GClass1519.int_4 + (x - num2) / (gclass.list_0[0].gstruct84_1.X - gclass.list_0[0].gstruct84_0.X) * (float)gclass.list_0[0].method_0());
				this.gclass567_0.gclass1405_4.method_11(this.gclass1360_10);
			}
		}
	}

	// Token: 0x060033DB RID: 13275 RVA: 0x0000A863 File Offset: 0x00008A63
	internal override GEnum164 GetHitAttemptDisposition(GClass1056 gclass1056_1)
	{
		return (GEnum164)2;
	}

	// Token: 0x060033DC RID: 13276 RVA: 0x00026992 File Offset: 0x00024B92
	internal override void OnJudgementApplied(GEnum162 genum162_0, double double_5, bool bool_2, GClass1056 gclass1056_1)
	{
		if (genum162_0 == (GEnum162)2097152)
		{
			this.gclass735_0.method_2((GEnum150)4, true);
		}
		base.OnJudgementApplied(genum162_0, double_5, bool_2, gclass1056_1);
	}

	// Token: 0x060033DD RID: 13277 RVA: 0x001555C4 File Offset: 0x001537C4
	internal override void OnHitObjectChanged(GClass1056 gclass1056_1)
	{
		GClass1077 gclass = gclass1056_1 as GClass1077;
		GClass1059 gclass2 = gclass1056_1 as GClass1059;
		if (!GClass567.bool_65)
		{
			if (gclass != null && gclass.int_14 > 0)
			{
				GClass934 gclass934_ = GClass567.gclass934_0;
				if (((gclass934_ != null) ? gclass934_.gclass1040_0 : null) == null || gclass1056_1.genum162_0 > (GEnum162)0)
				{
					goto IL_51;
				}
			}
			if (gclass2 == null || !gclass2.bool_20)
			{
				goto IL_242;
			}
			IL_51:
			GClass1380 texture;
			GClass1380 texture2;
			if (gclass != null)
			{
				texture = gclass.gclass1360_1.GetTexture();
				texture2 = gclass.gclass1362_0.GetTexture();
			}
			else
			{
				texture = gclass2.gclass1076_0.gclass1360_1.GetTexture();
				texture2 = gclass2.gclass1076_0.gclass1362_0.GetTexture();
			}
			float num = 1f - 0.03f * GClass1405.smethod_4((gclass1056_1 != null) ? ((float)gclass1056_1.int_0) : 0.1f) / 0.8f;
			GClass1360 gclass3 = new GClass1360(texture, (GEnum196)2, GEnum275.Centre, (GEnum263)1, GClass1096.gstruct84_0, num, true, (gclass1056_1 != null) ? gclass1056_1.gstruct88_0 : new GStruct88(252, 184, 6), null);
			gclass3.float_2 = ((gclass1056_1 != null) ? gclass1056_1.list_1[0].float_2 : 0.7f);
			this.gclass1405_1.method_11(gclass3);
			gclass3.gstruct84_0.X = GClass1187.gclass1387_0.method_12(this.gclass729_0.method_8());
			gclass3.int_0 = 169;
			this.list_0.Add(gclass3);
			gclass3 = new GClass1360(texture2, (GEnum196)2, GEnum275.Centre, (GEnum263)1, GClass1096.gstruct84_0, num + 0.0006f, true, GStruct88.White, null);
			gclass3.float_2 = ((gclass1056_1 != null) ? gclass1056_1.list_1[0].float_2 : 0.7f);
			gclass3.gstruct84_0.X = GClass1187.gclass1387_0.method_12(this.gclass729_0.method_8());
			gclass3.int_0 = 169;
			this.gclass1405_1.method_11(gclass3);
			this.list_0.Add(gclass3);
			if (GClass567.bool_33 && !GClass1486.gclass1491_40.method_0())
			{
				this.gclass1360_6.list_0.RemoveAll(new Predicate<GClass1413>(GClass723.GClass949.instance.method_3));
				this.gclass1360_6.list_0.Add(new GClass1413(GEnum201.Scale, 0.85f, 0.7f, GClass1187.int_2, GClass1187.int_2 + 80, (GEnum264)1));
			}
		}
		IL_242:
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		if (GClass567.bool_10 && gclass != null)
		{
			flag = GClass1328.bool_4;
			flag2 = GClass1328.bool_6;
			flag3 = GClass1328.bool_19;
			flag4 = GClass1328.bool_21;
			GClass1328.bool_4 = (gclass.method_9() && (flag3 || flag));
			GClass1328.bool_6 = (gclass.method_9() && (flag4 || flag2));
			GClass1328.bool_19 = (!gclass.method_9() && (flag3 || flag));
			GClass1328.bool_21 = (!gclass.method_9() && (flag4 || flag2));
		}
		if (GClass1328.bool_4 || GClass1328.bool_6)
		{
			GClass1539 gclass4 = this.gclass1095_0.gclass1051_0.method_89((double)(GClass1519.int_4 + 2));
			GClass1519.smethod_29(new GStruct146(GEnum223.Normal, GClass1519.genum225_0, GClass1519.smethod_60(), gclass4.int_0, GClass1519.genum225_0), GClass1328.bool_4 ? -0.2f : 0.2f, true);
			if (GClass1328.bool_4)
			{
				this.gclass1360_2.list_0.Clear();
				this.gclass1360_2.list_0.Add(new GClass1413(GEnum201.Fade, this.gclass1360_2.float_3, 1f, GClass1187.int_2, GClass1187.int_2 + (int)((1f - this.gclass1360_2.float_3) * 80f), (GEnum264)1));
				this.gclass1360_2.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1187.int_2 + 100, GClass1187.int_2 + 150, (GEnum264)0));
			}
			if (GClass1328.bool_6)
			{
				this.gclass1360_3.list_0.Clear();
				this.gclass1360_3.list_0.Add(new GClass1413(GEnum201.Fade, this.gclass1360_3.float_3, 1f, GClass1187.int_2, GClass1187.int_2 + (int)((1f - this.gclass1360_3.float_3) * 80f), (GEnum264)1));
				this.gclass1360_3.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1187.int_2 + 100, GClass1187.int_2 + 150, (GEnum264)0));
			}
		}
		if (GClass1328.bool_19 || GClass1328.bool_21)
		{
			GClass1539 gclass5 = this.gclass1095_0.gclass1051_0.method_89((double)(GClass1519.int_4 + 2));
			GClass1519.smethod_29(new GStruct146(GEnum223.Clap, GClass1519.genum225_0, GClass1519.smethod_60(), gclass5.int_0, GClass1519.genum225_0), GClass1328.bool_19 ? -0.2f : 0.2f, true);
			if (GClass1328.bool_19)
			{
				this.gclass1360_4.list_0.Clear();
				this.gclass1360_4.list_0.Add(new GClass1413(GEnum201.Fade, this.gclass1360_4.float_3, 1f, GClass1187.int_2, GClass1187.int_2 + (int)((1f - this.gclass1360_4.float_3) * 80f), (GEnum264)1));
				this.gclass1360_4.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1187.int_2 + 100, GClass1187.int_2 + 150, (GEnum264)0));
			}
			if (GClass1328.bool_21)
			{
				this.gclass1360_5.list_0.Clear();
				this.gclass1360_5.list_0.Add(new GClass1413(GEnum201.Fade, this.gclass1360_5.float_3, 1f, GClass1187.int_2, GClass1187.int_2 + (int)((1f - this.gclass1360_5.float_3) * 80f), (GEnum264)1));
				this.gclass1360_5.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1187.int_2 + 100, GClass1187.int_2 + 150, (GEnum264)0));
			}
		}
		if (GClass567.bool_10 && gclass != null)
		{
			GClass1328.bool_4 = flag;
			GClass1328.bool_6 = flag2;
			GClass1328.bool_19 = flag3;
			GClass1328.bool_21 = flag4;
		}
	}

	// Token: 0x060033DE RID: 13278 RVA: 0x000269B4 File Offset: 0x00024BB4
	internal override GClass1095 CreateHitObjectManager()
	{
		return new GClass1096(true);
	}

	// Token: 0x060033DF RID: 13279 RVA: 0x000269BC File Offset: 0x00024BBC
	internal override void InitializeHealthDrain()
	{
		this.method_14();
		base.InitializeHealthDrain();
	}

	// Token: 0x060033E0 RID: 13280 RVA: 0x000269CB File Offset: 0x00024BCB
	internal override void CreateComboCounter()
	{
		this.gclass717_0 = new GClass718(this.gclass1405_1);
	}

	// Token: 0x060033E1 RID: 13281 RVA: 0x000269DE File Offset: 0x00024BDE
	internal override void CreateHealthBar()
	{
		this.gclass729_0 = new GClass730(this.gclass1405_1);
	}

	// Token: 0x060033E2 RID: 13282 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool UsesModeButtonInput()
	{
		return true;
	}

	// Token: 0x060033E3 RID: 13283 RVA: 0x000090C4 File Offset: 0x000072C4
	internal override bool ShouldProcessHitInput()
	{
		return false;
	}

	// Token: 0x060033E4 RID: 13284 RVA: 0x00155BD8 File Offset: 0x00153DD8
	internal override void FinalizeScore()
	{
		this.gclass934_0.bool_1 = (this.gclass729_0.method_2() > 100.0);
		if (!this.gclass934_0.bool_1 && (this.gclass934_0.gclass615_0 & (GEnum148.NoFail | GEnum148.Relax)) <= GEnum148.None && !GClass1187.bool_15 && !this.gclass934_0.bool_8)
		{
			this.gclass729_0.SetHealth(0.0);
			return;
		}
		this.gclass735_0.method_2((GEnum150)4, true);
		base.FinalizeScore();
	}

	// Token: 0x060033E5 RID: 13285 RVA: 0x00155C68 File Offset: 0x00153E68
	internal override bool HandleFailure(bool bool_2)
	{
		GClass1056 gclass = this.gclass1056_0;
		if ((gclass != null && !gclass.bool_1) || (!this.gclass1095_0.method_42().bool_1 && (this.gclass934_0.gclass615_0 & GEnum148.SuddenDeath) <= GEnum148.None))
		{
			return false;
		}
		int num = (this.gclass934_0.GetJudgementCount() > 0 && this.gclass934_0.GetSuccessfulJudgementCount() == 0) ? 1 : 0;
		int num2 = (this.gclass934_0.double_1 < 100.0 && (this.gclass934_0.gclass615_0 & GEnum148.NoFail) <= GEnum148.None) ? 1 : 0;
		return (((num != 0) ? 1 : 0) | num2) != 0 && base.HandleFailure(bool_2);
	}

	// Token: 0x060033E6 RID: 13286 RVA: 0x00155D14 File Offset: 0x00153F14
	internal override void UpdateFlashlight()
	{
		if ((GClass567.gclass934_0.gclass615_0 & GEnum148.Flashlight) > GEnum148.None)
		{
			this.gclass1360_0.gstruct84_1 = new GStruct84(208f, 208f);
		}
		base.UpdateFlashlight();
	}

	// Token: 0x060033E7 RID: 13287 RVA: 0x000269F1 File Offset: 0x00024BF1
	internal override bool IsSectionPassing()
	{
		return this.gclass934_0.CalculateAccuracy() > 0.8f;
	}

	// Token: 0x060033E8 RID: 13288 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void RecoverHealthForBreak()
	{
	}

	// Token: 0x060033E9 RID: 13289 RVA: 0x00026A05 File Offset: 0x00024C05
	internal override void Initialize()
	{
		base.Initialize();
		this.gclass1056_0 = this.gclass1095_0.list_3.Find((GClass1056 gclass1056_0) => gclass1056_0.HasObjectType(GEnum165.Normal));
	}

	// Token: 0x060033EA RID: 13290 RVA: 0x00155D5C File Offset: 0x00153F5C
	internal override void OnReplayObjectsRebuilt()
	{
		this.gclass1056_0 = this.gclass1095_0.list_3.Find((GClass1056 gclass1056_0) => gclass1056_0.HasObjectType(GEnum165.Normal));
		foreach (GClass1360 gclass1357_ in this.list_0)
		{
			this.gclass1405_1.Remove(gclass1357_);
		}
		this.list_0.Clear();
	}

	// Token: 0x060033EB RID: 13291 RVA: 0x00026A42 File Offset: 0x00024C42
	internal override void ApplyBeatmapSkinPreference()
	{
		if (GClass1486.gclass1491_113)
		{
			GClass651.smethod_9("taiko", false);
			return;
		}
		GClass651.smethod_9(null, false);
	}

	// Token: 0x060033EC RID: 13292 RVA: 0x00155DF8 File Offset: 0x00153FF8
	internal override void OnKiaiStateChanged(bool bool_2)
	{
		if (bool_2)
		{
			this.gclass1360_6.list_0.Clear();
			this.gclass1360_6.FadeIn(100, (GEnum264)0, 0);
			this.gclass1360_6.list_0.Add(new GClass1413(GEnum201.Scale, 0.1f, 0.7f, GClass1187.int_2, GClass1187.int_2 + 120, (GEnum264)1));
			this.gclass1360_8.FadeIn(150, (GEnum264)0, 0);
			this.gclass735_0.method_2((GEnum150)3, false);
		}
		else
		{
			this.gclass1360_6.list_0.Clear();
			this.gclass1360_6.method_15(600, (GEnum264)0, 0);
			this.gclass1360_8.method_15(150, (GEnum264)0, 0);
			this.gclass735_0.method_2((GEnum150)1, false);
		}
		base.OnKiaiStateChanged(bool_2);
	}

	// Token: 0x060033ED RID: 13293 RVA: 0x00155EC0 File Offset: 0x001540C0
	internal override void CreateModSprites()
	{
		this.gclass1095_0.gclass1405_0.bool_8 = false;
		this.gclass735_0 = new GClass735();
		this.gclass735_0.Initialize();
		this.gclass735_0.method_1(new GStruct84(0f, 160f));
		this.gclass1360_7 = new GClass1360(GClass1422.smethod_1("approachcircle", (GEnum199)3, null), (GEnum196)2, GEnum275.Centre, (GEnum263)0, GClass1096.gstruct84_0, 0.021f, true, new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 180), null);
		this.gclass1360_7.float_2 = 0.73f;
		this.gclass1095_0.gclass1405_0.method_11(this.gclass1360_7);
		if (this.gclass1360_7 != null)
		{
			this.gclass1360_7.int_7 = Math.Min(256, this.gclass1360_7.int_7);
			this.gclass1360_7.UpdateOriginOffset();
		}
		this.gclass1360_7 = new GClass1360(GClass1422.smethod_1("taikobigcircle", (GEnum199)3, null), (GEnum196)2, GEnum275.Centre, (GEnum263)0, GClass1096.gstruct84_0, 0.021f, true, new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 120), null);
		this.gclass1360_7.float_2 = 0.7f;
		this.gclass1095_0.gclass1405_0.method_11(this.gclass1360_7);
		if (this.gclass1360_7 != null)
		{
			this.gclass1360_7.int_7 = Math.Min(256, this.gclass1360_7.int_7);
			this.gclass1360_7.UpdateOriginOffset();
		}
		this.gclass1360_6 = new GClass1360(GClass1422.smethod_1("taiko-glow", (GEnum199)3, null), (GEnum196)2, GEnum275.Centre, (GEnum263)0, GClass1096.gstruct84_0, 0.02f, true, new GStruct88(byte.MaxValue, 228, 0, 0), null);
		this.gclass1360_6.float_2 = 0.7f;
		this.gclass1095_0.gclass1405_0.method_11(this.gclass1360_6);
		this.gclass1360_9 = new GClass1360(GClass1422.smethod_1("taiko-bar-left", (GEnum199)3, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(0f, 135f), 0.95f, true, GStruct88.White, null);
		this.method_13(this.gclass1360_9);
		this.gclass1095_0.gclass1405_0.method_11(this.gclass1360_9);
		GClass1360 gclass = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(0f, 143f), 0.0003f, true, GStruct88.Black, null)
		{
			float_2 = 1.6f,
			gstruct84_2 = new GStruct84(1024f, 109f)
		};
		if (GClass651.gclass646_0.Version >= 2.1)
		{
			this.gclass1360_7 = new GClass1360(GClass1422.smethod_1("taiko-bar-right", (GEnum199)3, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(0f, 135f), 0.0004f, true, GStruct88.White, null);
			this.gclass1360_8 = new GClass1360(GClass1422.smethod_1("taiko-bar-right-glow", (GEnum199)3, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(0f, 135f), 0.0005f, true, GStruct88.TransparentWhite, null);
		}
		else
		{
			this.gclass1360_7 = new GClass1360(GClass1422.smethod_1("taiko-bar-right", (GEnum199)3, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(113f, 135f), 0.0004f, true, GStruct88.White, null);
			this.gclass1360_8 = new GClass1360(GClass1422.smethod_1("taiko-bar-right-glow", (GEnum199)3, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(113f, 135f), 0.0005f, true, GStruct88.TransparentWhite, null);
		}
		if (GClass1187.gclass1433_0.method_6())
		{
			gclass.gstruct84_2 *= this.gclass1360_7.gstruct84_2;
			this.gclass1360_8.gstruct84_2 = (this.gclass1360_7.gstruct84_2 = new GStruct84(2f + (float)(2 * GClass1187.gclass1433_0.method_3()) / GClass1187.gclass1433_0.method_8() / (float)this.gclass1360_7.GetTexture().method_2(), 1f));
		}
		this.gclass1095_0.gclass1405_0.method_11(gclass);
		this.gclass1095_0.gclass1405_0.method_11(this.gclass1360_7);
		this.gclass1095_0.gclass1405_0.method_11(this.gclass1360_8);
		if ((GClass942.genum148_0 & GEnum148.Cinema) <= GEnum148.None)
		{
			GClass1360 gclass2 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(0f, 253f), 0f, true, GStruct88.Black, null);
			gclass2.bool_15 = false;
			gclass2.float_3 = 0.9f;
			gclass2.gstruct84_2 = new GStruct84((float)GClass1187.gclass1433_0.int_0, 36f * GClass1187.gclass1433_0.method_2());
			this.gclass567_0.gclass1405_5.method_11(gclass2);
			GClass1367 gclass3 = new GClass1367(GClass1507.smethod_4().method_10(), 19f, new GStruct84(-20f, 271f), 8E-05f, true, GStruct88.TransparentWhite);
			gclass3.genum275_0 = GEnum275.CentreRight;
			gclass3.genum196_0 = (GEnum196)8;
			gclass3.method_53(true);
			gclass3.method_66((GEnum272)12);
			this.gclass1367_0 = gclass3;
			this.gclass567_0.gclass1405_5.method_11(this.gclass1367_0);
		}
		if (GClass1187.gclass1433_0.method_6() && (GClass567.gclass934_0.gclass615_0 & GEnum148.Hidden) > GEnum148.None)
		{
			GClass1360 gclass4 = new GClass1360(GClass1422.smethod_1("taiko-bar-right", (GEnum199)3, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84((float)GClass1187.gclass1433_0.method_0() - (float)(2 * GClass1187.gclass1433_0.method_3()) / GClass1187.gclass1433_0.method_2(), 135f), 0.1f, true, new GStruct88(0, 0, 0, byte.MaxValue), null);
			gclass4.int_3 = (int)((float)(2 * GClass1187.gclass1433_0.method_3()) / GClass1187.gclass1433_0.method_8()) + 1;
			this.gclass567_0.gclass1405_4.method_11(gclass4);
		}
		int num = (GClass651.gclass646_0.Version >= 2.1) ? 5 : 0;
		GClass1367 gclass5 = new GClass1367(GClass1338.smethod_9(GEnum189.TaikoInnerLeft), 18f, new GStruct84((float)(25 + num), 185f), GStruct84.Zero, 0.98f, false, GStruct88.White, true);
		gclass5.method_53(true);
		gclass5.method_15(5000, (GEnum264)0, 0);
		this.gclass1095_0.gclass1405_0.method_11(gclass5);
		gclass5 = new GClass1367(GClass1338.smethod_9(GEnum189.TaikoInnerRight), 18f, new GStruct84((float)(64 + num), 185f), GStruct84.Zero, 0.98f, false, GStruct88.White, true);
		gclass5.method_53(true);
		gclass5.method_15(5000, (GEnum264)0, 0);
		this.gclass1095_0.gclass1405_0.method_11(gclass5);
		gclass5 = new GClass1367(GClass1338.smethod_9(GEnum189.TaikoOuterLeft), 18f, new GStruct84((float)(8 + num), 158f), GStruct84.Zero, 0.98f, false, GStruct88.White, true);
		gclass5.method_53(true);
		gclass5.method_15(5000, (GEnum264)0, 0);
		this.gclass1095_0.gclass1405_0.method_11(gclass5);
		gclass5 = new GClass1367(GClass1338.smethod_9(GEnum189.TaikoOuterRight), 18f, new GStruct84((float)(75 + num), 158f), GStruct84.Zero, 0.98f, false, GStruct88.White, true);
		gclass5.method_53(true);
		gclass5.method_15(5000, (GEnum264)0, 0);
		this.gclass1095_0.gclass1405_0.method_11(gclass5);
		if (GClass651.gclass646_0.Version >= 2.1)
		{
			this.gclass1360_2 = new GClass1360(GClass1422.smethod_1("taiko-drum-inner", (GEnum199)3, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(0f, 135f), 0.96f, true, GStruct88.TransparentWhite, null);
			this.method_13(this.gclass1360_2);
			this.gclass1095_0.gclass1405_0.method_11(this.gclass1360_2);
			this.gclass1360_3 = new GClass1360(GClass1422.smethod_1("taiko-drum-inner", (GEnum199)3, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(56f, 135f), 0.96f, true, GStruct88.TransparentWhite, null);
			this.method_13(this.gclass1360_3);
			this.gclass1360_3.method_44(true);
			this.gclass1095_0.gclass1405_0.method_11(this.gclass1360_3);
			this.gclass1360_4 = new GClass1360(GClass1422.smethod_1("taiko-drum-outer", (GEnum199)3, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(0f, 135f), 0.96f, true, GStruct88.TransparentWhite, null);
			this.method_13(this.gclass1360_4);
			this.gclass1360_4.method_44(true);
			this.gclass1095_0.gclass1405_0.method_11(this.gclass1360_4);
			this.gclass1360_5 = new GClass1360(GClass1422.smethod_1("taiko-drum-outer", (GEnum199)3, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(56f, 135f), 0.96f, true, GStruct88.TransparentWhite, null);
			this.method_13(this.gclass1360_5);
			this.gclass1095_0.gclass1405_0.method_11(this.gclass1360_5);
		}
		else
		{
			this.gclass1360_2 = new GClass1360(GClass1422.smethod_1("taiko-drum-inner", (GEnum199)3, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(18f, 166f), 0.96f, true, GStruct88.TransparentWhite, null);
			this.method_13(this.gclass1360_2);
			this.gclass1095_0.gclass1405_0.method_11(this.gclass1360_2);
			this.gclass1360_3 = new GClass1360(GClass1422.smethod_1("taiko-drum-inner", (GEnum199)3, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(54f, 166f), 0.96f, true, GStruct88.TransparentWhite, null);
			this.method_13(this.gclass1360_3);
			this.gclass1360_3.method_44(true);
			this.gclass1095_0.gclass1405_0.method_11(this.gclass1360_3);
			this.gclass1360_4 = new GClass1360(GClass1422.smethod_1("taiko-drum-outer", (GEnum199)3, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(8f, 158f), 0.96f, true, GStruct88.TransparentWhite, null);
			this.method_13(this.gclass1360_4);
			this.gclass1360_4.method_44(true);
			this.gclass1095_0.gclass1405_0.method_11(this.gclass1360_4);
			this.gclass1360_5 = new GClass1360(GClass1422.smethod_1("taiko-drum-outer", (GEnum199)3, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(53f, 158f), 0.96f, true, GStruct88.TransparentWhite, null);
			this.method_13(this.gclass1360_5);
			this.gclass1095_0.gclass1405_0.method_11(this.gclass1360_5);
		}
		if (!this.gclass567_0.gclass635_0.bool_11 || this.gclass567_0.gclass635_0.gclass1405_0.method_3() + this.gclass567_0.gclass635_0.gclass1405_2.method_3() < 10)
		{
			this.gclass1360_10 = new GClass1360(GClass1422.smethod_1("taiko-slider", (GEnum199)3, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)1, new GStruct84(0f, 0f), 0f, false, GStruct88.White, null);
			this.gclass567_0.gclass1405_4.method_11(this.gclass1360_10);
			this.gclass1360_10.float_2 = 1.4f;
			this.gclass1360_10.list_0.Add(new GClass1413(GStruct84.Zero, new GStruct84(-1400f, 0f), -this.gclass567_0.int_25, -this.gclass567_0.int_25 + 34400, (GEnum264)0));
			this.list_1.Add(this.gclass1360_10);
		}
		if (GClass1486.gclass1491_58)
		{
			this.gclass1380_0 = GClass1422.smethod_4("taiko-flower-group", (GEnum199)7, true);
		}
		GClass1422.smethod_1("taiko-bar-right-glow", (GEnum199)3, null);
		this.gclass1380_1 = GClass1422.smethod_1("taiko-slider", (GEnum199)3, null);
		this.gclass1380_2 = GClass1422.smethod_1("taiko-slider-fail", (GEnum199)3, null);
		base.CreateModSprites();
	}

	// Token: 0x060033EE RID: 13294 RVA: 0x00026A65 File Offset: 0x00024C65
	private void method_13(GClass1360 gclass1360_11)
	{
		gclass1360_11.int_3 = Math.Min(220, gclass1360_11.int_3);
	}

	// Token: 0x060033EF RID: 13295 RVA: 0x00156A5C File Offset: 0x00154C5C
	internal override void OnModDisplayShown()
	{
		base.OnModDisplayShown();
		if (this.gclass1367_0 != null)
		{
			this.gclass1367_0.method_14(200);
			this.gclass1367_0.method_18(this.gclass1367_0.gstruct84_1 + new GStruct84(25f, 0f), 500, (GEnum264)1);
		}
	}

	// Token: 0x060033F0 RID: 13296 RVA: 0x00156ABC File Offset: 0x00154CBC
	internal override void AdjustStoryboardSprite(GClass1360 gclass1360_11)
	{
		if ((GClass942.genum148_0 & GEnum148.Cinema) <= GEnum148.None && this.gclass567_0.gclass635_0.gclass629_0 != null && this.gclass567_0.gclass635_0.gclass629_0.gclass1360_0 != null)
		{
			GClass1360 gclass1360_12 = this.gclass567_0.gclass635_0.gclass629_0.gclass1360_0;
			gclass1360_11.gstruct84_1.Y = gclass1360_11.gstruct84_1.Y + ((float)GClass1187.gclass1433_0.method_1() - (float)(GClass1187.gclass1433_0.method_1() - 289) / 2f - 240f);
			gclass1360_11.gstruct84_5.Y = gclass1360_12.gstruct84_5.Y + 15f * ((float)gclass1360_11.int_7 / (float)gclass1360_11.int_6 / 1.333f);
		}
	}

	// Token: 0x060033F1 RID: 13297 RVA: 0x00026A7D File Offset: 0x00024C7D
	internal override void ApplyJudgement(GEnum162 genum162_0, GClass1056 gclass1056_1)
	{
		if (genum162_0 != (GEnum162)0)
		{
			this.gclass567_0.method_10(genum162_0 != (GEnum162)(-131072));
		}
		base.ApplyJudgement(genum162_0, gclass1056_1);
	}

	// Token: 0x060033F2 RID: 13298 RVA: 0x00026AA0 File Offset: 0x00024CA0
	internal override bool IsComboBurstThreshold()
	{
		return this.gclass717_0.GetCombo() == 50 || (this.gclass717_0.GetCombo() > 99 && this.gclass717_0.GetCombo() % 100 == 0);
	}

	// Token: 0x060033F3 RID: 13299 RVA: 0x00156B8C File Offset: 0x00154D8C
	internal override void ShowComboBurst()
	{
		this.gclass735_0.method_2((GEnum150)4, true);
		if (this.gclass1380_0 != null && this.gclass1380_0.Length != 0)
		{
			GClass1360 gclass = new GClass1360(this.gclass1380_0[this.int_2], GEnum275.BottomCentre, new GStruct84(54f, 141f), 0.05f, false, GStruct88.White);
			gclass.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, GClass1187.int_2, GClass1187.int_2 + 200, (GEnum264)0));
			gclass.list_0.Add(new GClass1413(GEnum201.Scale, 0.6f, 1f, GClass1187.int_2, GClass1187.int_2 + 800, (GEnum264)1));
			gclass.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1187.int_2 + 1600, GClass1187.int_2 + 1900, (GEnum264)2));
			this.gclass567_0.gclass1405_4.method_11(gclass);
			this.int_2 = (this.int_2 + 1) % this.gclass1380_0.Length;
		}
		this.CreateComboParticles();
	}

	// Token: 0x060033F4 RID: 13300 RVA: 0x00156CA4 File Offset: 0x00154EA4
	internal override void OnSectionPassStateChanged(bool bool_2)
	{
		GClass723.GClass948 gclass = new GClass723.GClass948();
		gclass.bool_0 = bool_2;
		gclass.gclass723_0 = this;
		if (gclass.bool_0)
		{
			this.gclass735_0.method_2((!GClass567.bool_33 || GClass1486.gclass1491_40.method_0()) ? ((GEnum150)1) : ((GEnum150)3), false);
		}
		else
		{
			this.gclass735_0.method_2((GEnum150)2, false);
		}
		gclass.list_0 = new List<GClass1360>();
		this.list_1.ForEach(new Action<GClass1360>(gclass.method_0));
		this.gclass567_0.gclass1405_4.method_13<GClass1360>(gclass.list_0);
		this.list_1 = gclass.list_0;
		if (gclass.list_0.Count > 0)
		{
			this.gclass1360_10 = gclass.list_0[gclass.list_0.Count - 1];
		}
		base.OnSectionPassStateChanged(gclass.bool_0);
	}

	// Token: 0x060033F5 RID: 13301 RVA: 0x00156D7C File Offset: 0x00154F7C
	internal override void GenerateAutoplayReplay()
	{
		GClass1328.gclass934_0.list_1 = new List<GClass1183>();
		List<GClass1183> list = GClass1328.gclass934_0.list_1;
		bool flag = true;
		list.Add(new GClass1183(-100000, 320f, 240f, GEnum186.None));
		list.Add(new GClass1183(this.gclass1095_0.list_3[0].int_0 - 1000, 320f, 240f, GEnum186.None));
		for (int i = 0; i < this.gclass1095_0.int_18; i++)
		{
			GClass1056 gclass = this.gclass1095_0.list_3[i];
			if (gclass.int_1 < GClass1328.int_2)
			{
				gclass.bool_1 = true;
			}
			else
			{
				GClass1064 gclass2 = gclass as GClass1064;
				if (gclass2 != null)
				{
					int num = 0;
					int num2 = 0;
					int num3 = gclass2.int_16 + 1;
					int num4 = gclass.GetDuration() / num3;
					for (int j = gclass.int_0; j < gclass.int_1; j += num4)
					{
						List<GClass1183> list2 = list;
						int int_ = j;
						float x = gclass.gstruct84_0.X;
						float y = gclass.gstruct84_0.Y;
						GEnum186 genum186_;
						switch (num)
						{
						case 1:
							genum186_ = GEnum186.Right1;
							break;
						case 2:
							genum186_ = GEnum186.Left2;
							break;
						case 3:
							genum186_ = GEnum186.Right2;
							break;
						default:
							genum186_ = GEnum186.Left1;
							break;
						}
						list2.Add(new GClass1183(int_, x, y, genum186_));
						num = (num + 1) % 4;
						if (++num2 > num3)
						{
							break;
						}
					}
				}
				else if (gclass is GClass1059)
				{
					GClass1059 gclass3 = gclass as GClass1059;
					double num5 = gclass3.method_46();
					double num6 = (double)gclass3.int_0;
					for (int k = 0; k < gclass3.list_13.Count; k++)
					{
						list.Add(new GClass1183((int)num6, gclass.gstruct84_0.X, gclass.gstruct84_0.Y, flag ? GEnum186.Left1 : GEnum186.Left2));
						num6 += num5;
						flag = !flag;
					}
				}
				else
				{
					List<GClass1183> list3 = list;
					GEnum186 genum186_ = (gclass.HasWhistle() || gclass.HasClap()) ? ((!gclass.HasFinish()) ? (flag ? GEnum186.Right1 : GEnum186.Right2) : (GEnum186.Right1 | GEnum186.Right2)) : ((!gclass.HasFinish()) ? (flag ? GEnum186.Left1 : GEnum186.Left2) : (GEnum186.Left1 | GEnum186.Left2));
					list3.Add(new GClass1183(gclass.int_0, gclass.gstruct84_0.X, gclass.gstruct84_0.Y, genum186_));
				}
				list.Add(new GClass1183(gclass._0003_2002_200A_2007_2007_2004_200A_2006_200A_2005_2005_2007_2009_2008_2002_2001_2005_2003_2001_200B() + 1, gclass.GetEndPosition().X, gclass.GetEndPosition().Y, GEnum186.None));
				if (i < this.gclass1095_0.int_18 - 1)
				{
					int num7 = this.gclass1095_0.list_3[i + 1].int_0 - 1000;
					if (num7 > gclass.int_1)
					{
						list.Add(new GClass1183(num7, gclass.GetEndPosition().X, gclass.GetEndPosition().Y, GEnum186.None));
					}
				}
				GClass934 gclass934_ = this.gclass934_0;
				if (((gclass934_ != null) ? gclass934_.gclass1040_0 : null) != null && i == this.gclass1095_0.int_18 - 1)
				{
					list.Add(new GClass1183(this.gclass1095_0.list_3[i].int_1 + 1000, gclass.GetEndPosition().X, gclass.GetEndPosition().Y, GEnum186.None));
				}
				flag = !flag;
			}
		}
		GClass567.gclass934_0.list_1 = GClass1328.gclass934_0.list_1;
		GClass567.gclass934_0.string_1 = "mekkadosu!";
		GClass1328.gclass934_0.list_1.ForEach(new Action<GClass1183>(GClass723.GClass949.instance.method_4));
	}

	// Token: 0x060033F6 RID: 13302 RVA: 0x00157104 File Offset: 0x00155304
	internal double method_14()
	{
		this.double_1 = 200.0 / (0.36 * (double)this.gclass1095_0.list_3.FindAll(new Predicate<GClass1056>(GClass723.GClass949.instance.method_5)).Count * this.gclass1095_0.GetDifficultyRange((double)this.gclass1095_0.method_13(GEnum170.DrainRate, this.gclass1095_0.gclass1051_0.float_2), 0.5, 0.75, 0.9800000190734863));
		this.double_0 = 0.0;
		this.gclass1095_0.list_3.ForEach(delegate(GClass1056 gclass1056_0)
		{
			gclass1056_0.double_1 = 200.0;
		});
		GClass934 gclass934_ = this.gclass934_0;
		if (((gclass934_ != null) ? gclass934_.gclass1040_0 : null) == null)
		{
			this.int_1 = this.gclass1095_0.list_3.FindAll((GClass1056 gclass1056_0) => !(gclass1056_0 is GClass1059)).Count;
		}
		else
		{
			GClass567.gclass934_0.ResetJudgements(false);
			for (int i = 0; i < this.gclass1095_0.int_18; i++)
			{
				GClass1056 gclass = this.gclass1095_0.list_3[i];
				if (gclass is GClass1077)
				{
					GEnum162 genum162_;
					if (gclass.HasFinish())
					{
						genum162_ = (GEnum162)66560;
					}
					else
					{
						genum162_ = (GEnum162)1024;
					}
					this.ApplyJudgement(genum162_, gclass);
				}
				else if (gclass is GClass1059)
				{
					GClass1059 gclass2 = (GClass1059)gclass;
					GEnum162 genum = (GEnum162)32768;
					if (gclass2.HasFinish())
					{
						genum |= (GEnum162)65536;
					}
					for (int j = 0; j < gclass2.list_13.Count; j++)
					{
						this.ApplyJudgement(genum, gclass);
					}
					genum = (GEnum162)1024;
					if (gclass2.HasFinish())
					{
						genum |= (GEnum162)65536;
					}
					this.ApplyJudgement(genum, gclass);
				}
				else if (gclass is GClass1064)
				{
					GClass1064 gclass3 = (GClass1064)gclass;
					for (int k = 0; k < gclass3.int_16 + 1; k++)
					{
						this.ApplyJudgement((GEnum162)1048576, gclass);
					}
					this.ApplyJudgement((GEnum162)2098176, gclass);
				}
				this.int_1++;
			}
		}
		return 0.0;
	}

	// Token: 0x040026A7 RID: 9895
	private readonly List<GClass1360> list_0 = new List<GClass1360>();

	// Token: 0x040026A8 RID: 9896
	private GClass1360 gclass1360_2;

	// Token: 0x040026A9 RID: 9897
	private GClass1360 gclass1360_3;

	// Token: 0x040026AA RID: 9898
	private GClass1360 gclass1360_4;

	// Token: 0x040026AB RID: 9899
	private GClass1360 gclass1360_5;

	// Token: 0x040026AC RID: 9900
	private GClass735 gclass735_0;

	// Token: 0x040026AD RID: 9901
	private GClass1056 gclass1056_0;

	// Token: 0x040026AE RID: 9902
	private int int_6;

	// Token: 0x040026AF RID: 9903
	private List<GClass1360> list_1 = new List<GClass1360>();

	// Token: 0x040026B0 RID: 9904
	private GClass1360 gclass1360_6;

	// Token: 0x040026B1 RID: 9905
	private GClass1360 gclass1360_7;

	// Token: 0x040026B2 RID: 9906
	private GClass1360 gclass1360_8;

	// Token: 0x040026B3 RID: 9907
	private GClass1360 gclass1360_9;

	// Token: 0x040026B4 RID: 9908
	private GClass1360 gclass1360_10;

	// Token: 0x040026B5 RID: 9909
	private GClass1380 gclass1380_1;

	// Token: 0x040026B6 RID: 9910
	private GClass1380 gclass1380_2;

	// Token: 0x040026B7 RID: 9911
	private GClass1367 gclass1367_0;

	// Token: 0x020006D4 RID: 1748
	public sealed class GClass948
	{
		// Token: 0x060033F8 RID: 13304 RVA: 0x001573A4 File Offset: 0x001555A4
		internal void method_0(GClass1360 gclass1360_0)
		{
			GClass1360 gclass = gclass1360_0.Clone();
			gclass.float_0 += 0.0006f;
			gclass.method_14(200);
			gclass1360_0.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1519.int_4 + 200, GClass1519.int_4 + 200, (GEnum264)0));
			if (this.bool_0)
			{
				gclass.SetTexture(this.gclass723_0.gclass1380_1);
			}
			else
			{
				gclass.SetTexture(this.gclass723_0.gclass1380_2);
			}
			this.list_0.Add(gclass);
		}

		// Token: 0x040026B8 RID: 9912
		public bool bool_0;

		// Token: 0x040026B9 RID: 9913
		public GClass723 gclass723_0;

		// Token: 0x040026BA RID: 9914
		public List<GClass1360> list_0;
	}

	// Token: 0x020006D5 RID: 1749
	[Serializable]
	public sealed class GClass949
	{
		// Token: 0x060033FA RID: 13306 RVA: 0x00026AD5 File Offset: 0x00024CD5
		internal bool method_0(GClass1056 gclass1056_0)
		{
			return gclass1056_0 is GClass1077;
		}

		// Token: 0x060033FB RID: 13307 RVA: 0x00026AE0 File Offset: 0x00024CE0
		internal bool method_1(GClass1360 gclass1360_0)
		{
			return gclass1360_0.list_0[0].int_1 < GClass1519.int_4;
		}

		// Token: 0x060033FC RID: 13308 RVA: 0x00026AFA File Offset: 0x00024CFA
		internal bool method_2(GClass1360 gclass1360_0)
		{
			return !gclass1360_0.bool_0;
		}

		// Token: 0x060033FD RID: 13309 RVA: 0x0001D37E File Offset: 0x0001B57E
		internal bool method_3(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Scale;
		}

		// Token: 0x060033FE RID: 13310 RVA: 0x00026B05 File Offset: 0x00024D05
		internal void method_4(GClass1183 gclass1183_0)
		{
			gclass1183_0.float_0 = -150f;
			gclass1183_0.float_1 = -150f;
		}

		// Token: 0x060033FF RID: 13311 RVA: 0x00026AD5 File Offset: 0x00024CD5
		internal bool method_5(GClass1056 gclass1056_0)
		{
			return gclass1056_0 is GClass1077;
		}

		// Token: 0x040026BB RID: 9915
		public static readonly GClass723.GClass949 instance = new GClass723.GClass949();

		// Token: 0x040026BC RID: 9916
		public static Predicate<GClass1056> predicate;

		// Token: 0x040026BD RID: 9917
		public static Predicate<GClass1360> predicate2;

		// Token: 0x040026BE RID: 9918
		public static Predicate<GClass1360> predicate3;

		// Token: 0x040026BF RID: 9919
		public static Predicate<GClass1413> predicate4;

		// Token: 0x040026C0 RID: 9920
		public static Predicate<GClass1056> predicate5;

		// Token: 0x040026C1 RID: 9921
		public static Action<GClass1183> action;

		// Token: 0x040026C2 RID: 9922
		public static Predicate<GClass1056> predicate6;

		// Token: 0x040026C3 RID: 9923
		public static Action<GClass1056> action2;

		// Token: 0x040026C4 RID: 9924
		public static Predicate<GClass1056> predicate7;
	}
}
