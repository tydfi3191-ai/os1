using System;
using System.Threading;

// Token: 0x020004FB RID: 1275
[Attribute2]
public class GClass717
{
	// Token: 0x0600270B RID: 9995 RVA: 0x0001E79E File Offset: 0x0001C99E
	public GClass717(GClass1405 gclass1405_1)
	{
		this.gclass1405_0 = gclass1405_1;
		this.CreateSprites();
	}

	// Token: 0x0600270C RID: 9996 RVA: 0x0001E7B3 File Offset: 0x0001C9B3
	internal virtual int GetCombo()
	{
		return this.int_1;
	}

	// Token: 0x0600270D RID: 9997 RVA: 0x0001E7BB File Offset: 0x0001C9BB
	internal virtual void SetCombo(int int_3)
	{
		this.int_1 = int_3;
	}

	// Token: 0x0600270E RID: 9998 RVA: 0x0001E7C4 File Offset: 0x0001C9C4
	protected virtual string FormatCombo()
	{
		return this.int_0.ToString() + "x";
	}

	// Token: 0x0600270F RID: 9999 RVA: 0x000E24EC File Offset: 0x000E06EC
	protected virtual void CreateSprites()
	{
		GClass646 hudSkin = GClass651.HudSkin;
		GStruct84 gstruct84_ = new GStruct84(2f, 472f);
		this.gclass1368_0 = new GClass1368(this.FormatCombo(), hudSkin.FontCombo, (float)hudSkin.FontComboOverlap, (GEnum196)6, GEnum275.Custom, (GEnum263)0, gstruct84_, 0.92f, true, GStruct88.TransparentWhite, true, (GEnum199)7);
		this.gclass1368_0.gstruct84_5 = new GStruct84(0f, this.gclass1368_0.GetTextSize().Y * 0.625f + 9f);
		this.gclass1368_1 = new GClass1368("0x", hudSkin.FontCombo, (float)hudSkin.FontComboOverlap, (GEnum196)6, GEnum275.Custom, (GEnum263)0, gstruct84_, 0.91f, true, GStruct88.TransparentWhite, true, (GEnum199)7);
		this.gclass1368_1.gstruct84_5 = new GStruct84(3f, this.gclass1368_1.GetTextSize().Y * 0.625f + 9f);
		this.gclass1368_1.bool_7 = true;
		GClass1357 gclass = this.gclass1368_0;
		GClass1357 gclass2 = this.gclass1368_1;
		float float_ = 1.28f;
		float float_2 = 1.28f;
		gclass2.float_2 = float_;
		gclass.float_2 = float_2;
		this.gclass1405_0.method_11(this.gclass1368_0);
		this.gclass1405_0.method_11(this.gclass1368_1);
	}

	// Token: 0x06002710 RID: 10000 RVA: 0x000E2620 File Offset: 0x000E0820
	internal virtual void Hide()
	{
		this.gclass1368_0.method_15(1000, (GEnum264)0, 0);
		this.gclass1368_0.method_18(this.gclass1368_0.gstruct84_0 - new GStruct84(80f, 0f), 1000, (GEnum264)2);
	}

	// Token: 0x06002711 RID: 10001 RVA: 0x0001E7DB File Offset: 0x0001C9DB
	internal virtual void Show()
	{
		this.gclass1368_0.FadeIn(1000, (GEnum264)0, 0);
		this.gclass1368_0.method_18(this.gclass1368_0.gstruct84_0, 1000, (GEnum264)1);
	}

	// Token: 0x06002712 RID: 10002 RVA: 0x000E2670 File Offset: 0x000E0870
	internal virtual void UpdateVisibility()
	{
		if (this.int_0 > 0 && !this.bool_0)
		{
			this.bool_0 = true;
			this.gclass1368_0.FadeIn(120, (GEnum264)0, 0);
			return;
		}
		if (this.bool_0 && this.GetCombo() == 0)
		{
			this.bool_0 = false;
			this.gclass1368_0.method_15(120, (GEnum264)0, 0);
		}
	}

	// Token: 0x06002713 RID: 10003 RVA: 0x0001E80C File Offset: 0x0001CA0C
	internal void Reset()
	{
		this.SetCombo(0);
		this.int_0 = 0;
	}

	// Token: 0x06002714 RID: 10004 RVA: 0x000E26CC File Offset: 0x000E08CC
	internal virtual void UpdateDisplay()
	{
		if (this.GetCombo() < this.int_0)
		{
			if (this.GetCombo() == 0)
			{
				if (GClass1187.bool_4)
				{
					this.int_0--;
				}
			}
			else
			{
				this.int_0 = this.GetCombo();
			}
			this.OnDisplayedComboDecreased();
		}
		else if (this.GetCombo() > this.int_0)
		{
			this.int_0++;
			bool bool_ = this.gclass1368_0.GetText() != this.gclass1368_1.GetText();
			this.gclass1368_0.SetText(this.gclass1368_1.GetText());
			this.AnimateComboIncrement(bool_);
			if (this.gdelegate130_0 != null)
			{
				this.gdelegate130_0();
			}
		}
		this.gclass1368_1.SetText(this.FormatCombo());
		if (!(this.gclass1368_0.GetText() != this.gclass1368_1.GetText()))
		{
			return;
		}
		if (this.gclass1368_1.list_0.Count > 0)
		{
			if (this.gclass1368_1.list_0[0].int_1 < GClass1187.int_2 + 140)
			{
				this.method_0();
				return;
			}
		}
		else
		{
			this.gclass1368_0.SetText(this.gclass1368_1.GetText());
		}
	}

	// Token: 0x06002715 RID: 10005 RVA: 0x000E2804 File Offset: 0x000E0A04
	private void method_0()
	{
		this.gclass1368_0.SetText(this.gclass1368_1.GetText());
		this.gclass1368_0.list_0.RemoveAll(new Predicate<GClass1413>(GClass717.GClass721.Instance.method_0));
		this.gclass1368_0.list_0.Add(new GClass1413(GEnum201.Scale, 1.28f, 1.4f, GClass1187.int_2, GClass1187.int_2 + 50, (GEnum264)0)
		{
			genum264_0 = (GEnum264)2
		});
		this.gclass1368_0.list_0.Add(new GClass1413(GEnum201.Scale, 1.4f, 1.28f, GClass1187.int_2 + 50, GClass1187.int_2 + 100, (GEnum264)0)
		{
			genum264_0 = (GEnum264)1
		});
	}

	// Token: 0x06002716 RID: 10006 RVA: 0x00006E54 File Offset: 0x00005054
	protected virtual void OnDisplayedComboDecreased()
	{
	}

	// Token: 0x06002717 RID: 10007 RVA: 0x000E28B8 File Offset: 0x000E0AB8
	protected virtual void AnimateComboIncrement(bool bool_1)
	{
		if (bool_1)
		{
			this.method_0();
		}
		this.gclass1368_1.list_0.RemoveAll((GClass1413 gclass1413_0) => gclass1413_0.byte_0 == 1);
		this.gclass1368_1.list_0.Add(new GClass1413(GEnum201.Scale, 2f, 1.28f, GClass1187.int_2, GClass1187.int_2 + 300, (GEnum264)0)
		{
			byte_0 = 1
		});
		this.gclass1368_1.list_0.Add(new GClass1413(GEnum201.Fade, 0.6f, 0f, GClass1187.int_2, GClass1187.int_2 + 300, (GEnum264)0)
		{
			byte_0 = 1
		});
	}

	// Token: 0x06002718 RID: 10008 RVA: 0x0001E81C File Offset: 0x0001CA1C
	internal void method_1(int int_3)
	{
		if (int_3 > 0 && Math.Abs(this.GetCombo() - int_3) > 10)
		{
			this.int_0 = int_3;
		}
		this.SetCombo(int_3);
	}

	// Token: 0x06002719 RID: 10009 RVA: 0x000E2970 File Offset: 0x000E0B70
	internal void method_2(GDelegate130 gdelegate130_1)
	{
		GDelegate130 gdelegate = this.gdelegate130_0;
		GDelegate130 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate130 value = (GDelegate130)Delegate.Combine(gdelegate2, gdelegate130_1);
			gdelegate = Interlocked.CompareExchange<GDelegate130>(ref this.gdelegate130_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x04001C06 RID: 7174
	protected readonly GClass1405 gclass1405_0;

	// Token: 0x04001C07 RID: 7175
	protected GClass1368 gclass1368_0;

	// Token: 0x04001C08 RID: 7176
	protected GClass1368 gclass1368_1;

	// Token: 0x04001C09 RID: 7177
	internal int int_0;

	// Token: 0x04001C0A RID: 7178
	private int int_1;

	// Token: 0x04001C0B RID: 7179
	internal int int_2;

	// Token: 0x04001C0C RID: 7180
	private bool bool_0;

	// Token: 0x04001C0D RID: 7181
	private GDelegate130 gdelegate130_0;

	// Token: 0x020004FC RID: 1276
	[Attribute2]
	[Serializable]
	public sealed class GClass721
	{
		// Token: 0x0600271A RID: 10010 RVA: 0x0001D37E File Offset: 0x0001B57E
		internal bool method_0(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Scale;
		}

		// Token: 0x04001C0E RID: 7182
		public static readonly GClass717.GClass721 Instance = new GClass717.GClass721();

		// Token: 0x04001C0F RID: 7183
		public static Predicate<GClass1413> predicate;

		// Token: 0x04001C10 RID: 7184
		public static Predicate<GClass1413> predicate2;
	}
}
