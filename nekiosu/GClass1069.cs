using System;
using System.Runtime.CompilerServices;

// Token: 0x0200078D RID: 1933
public class GClass1069 : GClass1067
{
	// Token: 0x060038CF RID: 14543 RVA: 0x0017B0BC File Offset: 0x001792BC
	public GClass1069(GClass1095 gclass1095_1, int int_19, int int_20, GEnum223 genum223_1) : base(gclass1095_1)
	{
		this.int_15 = int_19;
		int_19 = ((GClass1099)gclass1095_1).method_59(int_19);
		this.gclass996_0 = gclass1095_1.gclass1005_0.list_0[int_19];
		this.gstruct84_0 = new GStruct84(this.gclass996_0.method_2() - this.gclass996_0.method_0().method_27() + this.gclass996_0.method_4() / 2f, -100f);
		this.gstruct84_1 = this.gstruct84_0;
		this.int_0 = int_20;
		this.int_1 = int_20;
		this.genum223_0 = genum223_1;
		if (!gclass1095_1.gclass1005_0.method_10())
		{
			this.gclass1362_0 = new GClass1362(this.method_8("NoteImage" + int_19.ToString(), this.gclass996_0.method_11()), (GEnum196)6, gclass1095_1.gclass1005_0.method_50(GEnum275.BottomCentre), (GEnum263)1, this.gstruct84_0, 0.8f, false, GStruct88.White);
			this.gclass1362_0.float_3 = 1f;
			this.gclass1362_0.method_42(gclass1095_1.gclass1005_0.gclass647_0.method_19(int_19, string.Empty, true));
			this.method_9(this.gclass1362_0);
			this.list_1.Add(this.gclass1362_0);
		}
	}

	// Token: 0x060038D0 RID: 14544 RVA: 0x0002963F File Offset: 0x0002783F
	protected GClass1380[] method_8(string string_2, string string_3)
	{
		return this.gclass1095_0.gclass1005_0.gclass647_0.method_17(string_2, string_3, this.gclass1095_0.gclass1005_0.method_7());
	}

	// Token: 0x060038D1 RID: 14545 RVA: 0x0017B210 File Offset: 0x00179410
	protected void method_9(GClass1360 gclass1360_0)
	{
		float num = this.gclass996_0.method_4() / (float)gclass1360_0.int_3 * 1.6f;
		float float_ = ((this.gclass996_0.method_0().gclass647_0.WidthForNoteHeightScale > 0f) ? this.gclass996_0.method_0().gclass647_0.WidthForNoteHeightScale : this.gclass996_0.method_0().method_39()) / (float)gclass1360_0.int_3 * 1.6f * (gclass1360_0.method_41() ? -1f : 1f);
		gclass1360_0.gstruct84_2 = new GStruct84(num, float_);
	}

	// Token: 0x060038D2 RID: 14546 RVA: 0x00029668 File Offset: 0x00027868
	protected override float GetSamplePan()
	{
		return (((float)this.gclass996_0 + 1f) / (float)this.gclass1095_0.gclass1005_0.list_0.Count - 0.5f) * 0.8f;
	}

	// Token: 0x060038D3 RID: 14547 RVA: 0x0017B2AC File Offset: 0x001794AC
	internal override void PlayHitSound()
	{
		GClass1539 gclass = this.gclass1095_0.gclass1051_0.method_91((double)(this.int_0 + 2));
		if (gclass != null)
		{
			base.method_6(gclass, this.genum223_0, this.genum225_0, this.genum225_1);
		}
	}

	// Token: 0x060038D4 RID: 14548 RVA: 0x0017B2F0 File Offset: 0x001794F0
	internal override GEnum162 GetOrCalculateJudgement()
	{
		if (this.bool_1)
		{
			return this.genum162_0;
		}
		this.bool_1 = true;
		this.genum162_0 = (GEnum162)(-65536);
		if (this.bool_9)
		{
			int num = Math.Abs(this.int_16 - this.int_0);
			GClass1099 gclass = this.gclass1095_0 as GClass1099;
			if (num <= gclass.int_21)
			{
				this.genum162_0 = (GEnum162)268435456;
			}
			else if (num <= gclass.int_3)
			{
				this.genum162_0 = (GEnum162)134217728;
			}
			else if (num <= gclass.int_22)
			{
				this.genum162_0 = (GEnum162)67108864;
			}
			else if (num <= gclass.int_2)
			{
				this.genum162_0 = (GEnum162)33554432;
			}
			else if (num <= gclass.int_1)
			{
				this.genum162_0 = (GEnum162)16777216;
			}
			this.PlayHitSound();
		}
		if (this.genum162_0 > (GEnum162)16777216)
		{
			this.HideSprites();
		}
		else
		{
			this.SetGrayedOut(true);
		}
		return this.genum162_0;
	}

	// Token: 0x060038D5 RID: 14549 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void OnHoldStarted()
	{
	}

	// Token: 0x060038D6 RID: 14550 RVA: 0x000090C4 File Offset: 0x000072C4
	public override int GetComboNumber()
	{
		return 0;
	}

	// Token: 0x060038D7 RID: 14551 RVA: 0x00006E54 File Offset: 0x00005054
	public override void SetComboNumber(int int_19)
	{
	}

	// Token: 0x060038D8 RID: 14552 RVA: 0x0002969F File Offset: 0x0002789F
	[CompilerGenerated]
	public override bool IsNewCombo()
	{
		return this.bool_12;
	}

	// Token: 0x060038D9 RID: 14553 RVA: 0x000296A7 File Offset: 0x000278A7
	[CompilerGenerated]
	public override void SetNewCombo(bool bool_13)
	{
		this.bool_12 = bool_13;
	}

	// Token: 0x060038DA RID: 14554 RVA: 0x00026CDD File Offset: 0x00024EDD
	public override GStruct84 GetEndPosition()
	{
		return this.gstruct84_0;
	}

	// Token: 0x060038DB RID: 14555 RVA: 0x0001502D File Offset: 0x0001322D
	public override void SetEndPosition(GStruct84 gstruct84_2)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060038DC RID: 14556 RVA: 0x000296B0 File Offset: 0x000278B0
	internal override bool IsActive()
	{
		return this.list_1[0].bool_3;
	}

	// Token: 0x060038DD RID: 14557 RVA: 0x000296C3 File Offset: 0x000278C3
	internal override void SetComboColour(GStruct88 gstruct88_1)
	{
		this.list_1[0].gstruct88_0 = gstruct88_1;
		this.gstruct88_0 = gstruct88_1;
	}

	// Token: 0x060038DE RID: 14558 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void ApplyJudgementAnimation(bool bool_13)
	{
	}

	// Token: 0x060038DF RID: 14559 RVA: 0x0001502D File Offset: 0x0001322D
	internal override GClass1056 Clone()
	{
		throw new NotImplementedException();
	}

	// Token: 0x060038E0 RID: 14560 RVA: 0x0001502D File Offset: 0x0001322D
	internal override void OnSelected()
	{
		throw new NotImplementedException();
	}

	// Token: 0x060038E1 RID: 14561 RVA: 0x0001502D File Offset: 0x0001322D
	internal override void OnDeselected()
	{
		throw new NotImplementedException();
	}

	// Token: 0x060038E2 RID: 14562 RVA: 0x0001502D File Offset: 0x0001322D
	internal override void SetStartTime(int int_19)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060038E3 RID: 14563 RVA: 0x0017B3DC File Offset: 0x001795DC
	internal override void SetPosition(GStruct84 gstruct84_2, bool bool_13 = false)
	{
		GClass1069.GClass1022 gclass = new GClass1069.GClass1022();
		gclass.gstruct84_0 = gstruct84_2;
		base.SetPosition(gclass.gstruct84_0, bool_13);
		this.list_1.ForEach(new Action<GClass1360>(gclass.method_0));
	}

	// Token: 0x060038E4 RID: 14564 RVA: 0x000090C4 File Offset: 0x000072C4
	internal override GEnum162 JudgeAtPosition(GStruct84 gstruct84_2)
	{
		return (GEnum162)0;
	}

	// Token: 0x060038E5 RID: 14565 RVA: 0x0001502D File Offset: 0x0001322D
	internal override void SetEndTime(int int_19)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060038E6 RID: 14566 RVA: 0x000296DE File Offset: 0x000278DE
	internal virtual void HideSprites()
	{
		this.bool_11 = true;
		this.list_1.ForEach(new Action<GClass1360>(GClass1069.GClass1020.instance.method_0));
	}

	// Token: 0x060038E7 RID: 14567 RVA: 0x0017B41C File Offset: 0x0017961C
	internal virtual void SetGrayedOut(bool bool_13)
	{
		GClass1069.GClass1021 gclass = new GClass1069.GClass1021();
		gclass.bool_0 = bool_13;
		if (gclass.bool_0 != this.bool_10)
		{
			this.bool_10 = gclass.bool_0;
			this.list_1.ForEach(new Action<GClass1360>(gclass.method_0));
		}
	}

	// Token: 0x040029FB RID: 10747
	internal GClass996 gclass996_0;

	// Token: 0x040029FC RID: 10748
	internal int int_15;

	// Token: 0x040029FD RID: 10749
	internal GEnum160 genum160_0;

	// Token: 0x040029FE RID: 10750
	internal int int_16;

	// Token: 0x040029FF RID: 10751
	internal int int_17;

	// Token: 0x04002A00 RID: 10752
	internal bool bool_9;

	// Token: 0x04002A01 RID: 10753
	internal int int_18 = 1;

	// Token: 0x04002A02 RID: 10754
	internal float float_0;

	// Token: 0x04002A03 RID: 10755
	internal GClass1362 gclass1362_0;

	// Token: 0x04002A04 RID: 10756
	internal bool bool_10;

	// Token: 0x04002A05 RID: 10757
	internal bool bool_11;

	// Token: 0x04002A06 RID: 10758
	private bool bool_12;

	// Token: 0x0200078E RID: 1934
	[Serializable]
	public sealed class GClass1020
	{
		// Token: 0x060038E8 RID: 14568 RVA: 0x00029702 File Offset: 0x00027902
		internal void method_0(GClass1360 gclass1360_0)
		{
			gclass1360_0.method_8(true);
		}

		// Token: 0x04002A07 RID: 10759
		public static readonly GClass1069.GClass1020 instance = new GClass1069.GClass1020();

		// Token: 0x04002A08 RID: 10760
		public static Action<GClass1360> action;
	}

	// Token: 0x0200078F RID: 1935
	public sealed class GClass1021
	{
		// Token: 0x060038EB RID: 14571 RVA: 0x00029717 File Offset: 0x00027917
		internal void method_0(GClass1360 gclass1360_0)
		{
			gclass1360_0.method_38(this.bool_0 ? GStruct88.Gray : GStruct88.White, 60, false, (GEnum264)0);
		}

		// Token: 0x04002A09 RID: 10761
		public bool bool_0;
	}

	// Token: 0x02000790 RID: 1936
	public sealed class GClass1022
	{
		// Token: 0x060038ED RID: 14573 RVA: 0x00029738 File Offset: 0x00027938
		internal void method_0(GClass1360 gclass1360_0)
		{
			gclass1360_0.gstruct84_1 = this.gstruct84_0;
		}

		// Token: 0x04002A0A RID: 10762
		public GStruct84 gstruct84_0;
	}
}
