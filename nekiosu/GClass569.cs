using System;
using System.Collections.Generic;

// Token: 0x020004F6 RID: 1270
[Attribute2]
public sealed class GClass569 : GClass567
{
	// Token: 0x060026C8 RID: 9928 RVA: 0x000E0438 File Offset: 0x000DE638
	protected override bool IsScoreV2()
	{
		return (GClass1328.gclass934_0.gclass615_0 & GEnum148.ScoreV2) > GEnum148.None || GClass1328.gclass934_0.gclass1040_0 != null;
	}

	// Token: 0x060026C9 RID: 9929 RVA: 0x0001E518 File Offset: 0x0001C718
	protected override void Dispose(bool bool_70)
	{
		if (this.gclass577_0 != null)
		{
			this.gclass577_0.Dispose();
		}
		Class37 @class = this.class37_0;
		if (@class != null)
		{
			@class.Dispose();
		}
		this.class37_0 = null;
		base.Dispose(bool_70);
	}

	// Token: 0x060026CA RID: 9930 RVA: 0x000E046C File Offset: 0x000DE66C
	protected override void PrepareReplayPlayback()
	{
		this.gclass577_0 = new GClass577(this);
		this.gclass577_0.Initialize();
		if (Class37.smethod_1())
		{
			if ((GClass942.genum148_0 & GEnum148.Autoplay) != GEnum148.None && this.class37_0 == null)
			{
				this.class37_0 = new Class37(this, delegate()
				{
					this.ReturnToSongSelect();
				});
				this.bool_69 = true;
			}
			else
			{
				Class37.smethod_2();
			}
		}
		GClass1187.bool_15 = false;
		GClass1328.genum128_0 = (GEnum128)0;
		GClass1328.int_1 = 0;
		GClass1328.smethod_20();
		if (GClass1328.int_2 > 0)
		{
			GClass567.gclass934_0 = GClass1328.gclass934_0;
			GClass567.gclass934_0.list_0 = new List<GStruct84>();
			GClass567.gclass934_0.list_2 = new List<int>(GClass1507.smethod_4().int_12);
			base.method_127(this.gclass1095_0.gclass1051_0, true);
		}
		if (GClass1328.gclass934_0.list_1.Count >= 2 && GClass1328.gclass934_0.list_1[1].int_0 < GClass1328.gclass934_0.list_1[0].int_0)
		{
			GClass1328.gclass934_0.list_1[1].int_0 = GClass1328.gclass934_0.list_1[0].int_0;
			GClass1328.gclass934_0.list_1[0].int_0 = 0;
		}
		if (GClass1328.gclass934_0.list_1.Count >= 3 && GClass1328.gclass934_0.list_1[0].int_0 > GClass1328.gclass934_0.list_1[2].int_0)
		{
			GClass1328.gclass934_0.list_1[0].int_0 = (GClass1328.gclass934_0.list_1[1].int_0 = GClass1328.gclass934_0.list_1[2].int_0);
		}
	}

	// Token: 0x060026CB RID: 9931 RVA: 0x000E0634 File Offset: 0x000DE834
	protected override bool HandleGameplayKeyDown(object object_0, GEnum104 genum104_0)
	{
		if (this.class37_0 != null && GClass1187.genum102_0 == (GEnum102)2 && this.class37_0.method_3(genum104_0))
		{
			return true;
		}
		if (genum104_0 <= GEnum104.Right)
		{
			if (genum104_0 != GEnum104.Space)
			{
				if (genum104_0 == GEnum104.Left)
				{
					base.method_113(-5.0 * base.ReplayUserRate);
					return true;
				}
				if (genum104_0 == GEnum104.Right)
				{
					base.method_113(5.0 * base.ReplayUserRate);
					return true;
				}
			}
			else
			{
				if (base.CanControlReplay && GClass1519.int_4 >= this.int_15)
				{
					base.method_109();
					return true;
				}
				return base.HandleGameplayKeyDown(object_0, genum104_0);
			}
		}
		else
		{
			if (genum104_0 == GEnum104.H)
			{
				this.bool_69 = !this.bool_69;
				return true;
			}
			if (genum104_0 == GEnum104.OemComma)
			{
				base.method_115(-1);
				return true;
			}
			if (genum104_0 == GEnum104.OemPeriod)
			{
				base.method_115(1);
				return true;
			}
		}
		return base.HandleGameplayKeyDown(object_0, genum104_0);
	}

	// Token: 0x060026CC RID: 9932 RVA: 0x000E0710 File Offset: 0x000DE910
	protected override bool HandleBeatmapLoadCompleted(bool bool_70)
	{
		GClass934 gclass934_ = GClass1328.gclass934_0;
		bool flag = gclass934_.gclass1118_0 != null || gclass934_.bool_6 || gclass934_.bool_8 || (gclass934_.gclass1116_0 != null && !gclass934_.gclass1116_0.IsEmpty);
		if (gclass934_.gclass615_0 > GEnum148.None || flag)
		{
			this.gclass577_0.method_18(44);
		}
		if ((GClass942.genum148_0 & GEnum148.Cinema) > GEnum148.None)
		{
			if (this.gclass722_0.gclass533_0 != null)
			{
				this.gclass722_0.gclass533_0.method_0();
				this.gclass722_0.gclass533_0 = null;
			}
			if (this.gclass576_0 != null)
			{
				this.gclass576_0.Dispose();
				this.gclass576_0 = null;
			}
		}
		return base.HandleBeatmapLoadCompleted(bool_70);
	}

	// Token: 0x060026CD RID: 9933 RVA: 0x0001D437 File Offset: 0x0001B637
	public override void Initialize()
	{
		base.Initialize();
	}

	// Token: 0x060026CE RID: 9934 RVA: 0x000E07D0 File Offset: 0x000DE9D0
	protected override void DrawAdditionalOverlay()
	{
		if ((GClass942.genum148_0 & GEnum148.Cinema) <= GEnum148.None && !this.bool_69)
		{
			if (GClass1328.smethod_0())
			{
				this.gclass577_0.Draw();
			}
			base.DrawAdditionalOverlay();
		}
	}

	// Token: 0x060026CF RID: 9935 RVA: 0x000E080C File Offset: 0x000DEA0C
	public override void Update()
	{
		if (!this.gclass734_0.bool_1)
		{
			base.Update();
			return;
		}
		if (GClass1328.bool_16)
		{
			if (GClass1328.bool_0 && !GClass567.bool_6)
			{
				this.RequestPauseToggle();
			}
			else if (!GClass1328.bool_0 && GClass567.bool_6)
			{
				this.RequestPauseToggle();
			}
		}
		this.gclass577_0.Update();
		base.Update();
		base.method_136();
		Class37 @class = this.class37_0;
		if (@class == null)
		{
			return;
		}
		@class.method_0();
	}

	// Token: 0x060026D0 RID: 9936 RVA: 0x000E0888 File Offset: 0x000DEA88
	public override void Draw()
	{
		if (this.gclass1095_0 != null && (GClass942.genum148_0 & GEnum148.Cinema) > GEnum148.None)
		{
			this.gclass1095_0.gclass1405_0.float_0 = 0.01f;
			this.gclass1405_2.float_0 = 0f;
			this.gclass1405_10.float_0 = 0f;
			this.gclass1405_8.float_0 = 0f;
			this.gclass1405_7.float_0 = 0f;
			this.gclass1405_3.float_0 = 0f;
			this.gclass1405_4.float_0 = 0f;
		}
		base.Draw();
		if (this.gclass734_0.bool_1 && this.gclass577_0 != null && GClass1328.smethod_0() && !this.bool_69 && !GClass567.bool_6 && (GClass942.genum148_0 & GEnum148.Cinema) <= GEnum148.None)
		{
			this.gclass577_0.method_17();
		}
		if (this.gclass734_0.bool_1)
		{
			Class37 @class = this.class37_0;
			if (@class == null)
			{
				return;
			}
			@class.method_1();
		}
	}

	// Token: 0x060026D1 RID: 9937 RVA: 0x000E098C File Offset: 0x000DEB8C
	protected override void DrawGameplay()
	{
		if ((GClass942.genum148_0 & GEnum148.Cinema) > GEnum148.None)
		{
			this.gclass1095_0.method_6();
			return;
		}
		base.DrawGameplay();
	}

	// Token: 0x060026D2 RID: 9938 RVA: 0x000E09BC File Offset: 0x000DEBBC
	public override bool CanHideGameplayCursor()
	{
		return (GClass942.genum148_0 & GEnum148.Cinema) > GEnum148.None || base.CanHideGameplayCursor();
	}

	// Token: 0x060026D3 RID: 9939 RVA: 0x000E09E0 File Offset: 0x000DEBE0
	protected override void DrawScoreboard()
	{
		if ((GClass942.genum148_0 & GEnum148.Cinema) <= GEnum148.None && !this.bool_69)
		{
			base.DrawScoreboard();
		}
	}

	// Token: 0x060026D4 RID: 9940 RVA: 0x000E0A0C File Offset: 0x000DEC0C
	protected override bool CanFadePlayfieldForSpinner()
	{
		return (GClass942.genum148_0 & GEnum148.Cinema) <= GEnum148.None && base.CanFadePlayfieldForSpinner();
	}

	// Token: 0x060026D5 RID: 9941 RVA: 0x000E0A30 File Offset: 0x000DEC30
	internal override void ShowResultsScreen(bool bool_70 = false)
	{
		if ((GClass942.genum148_0 & GEnum148.Cinema) > GEnum148.None)
		{
			GClass1187.SetMode(GEnum113.SelectPlay, false);
			return;
		}
		base.ShowResultsScreen(bool_70);
	}

	// Token: 0x04001BD4 RID: 7124
	private GClass577 gclass577_0;

	// Token: 0x04001BD5 RID: 7125
	private bool bool_69;

	// Token: 0x04001BD6 RID: 7126
	private Class37 class37_0;
}
