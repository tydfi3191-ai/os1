using System;
using System.Collections.Generic;

// Token: 0x02000777 RID: 1911
[Serializable]
public sealed class GClass647 : GClass645
{
	// Token: 0x0600381A RID: 14362 RVA: 0x00174B6C File Offset: 0x00172D6C
	public GClass647(int int_0)
	{
		this.Columns = int_0;
		GClass647.smethod_0<float>(out this.ColumnLineWidth, this.Columns + 1, 2f);
		GClass647.smethod_0<float>(out this.ColumnSpacing, this.Columns - 1, 0f);
		GClass647.smethod_0<float>(out this.ColumnWidth, this.Columns, 30f);
		GClass647.smethod_0<float>(out this.LightingNWidth, this.Columns, 0f);
		GClass647.smethod_0<float>(out this.LightingLWidth, this.Columns, 0f);
		GClass647.smethod_1<string>(out this.imageMap, new Action<Dictionary<string, string>>(this.method_24));
		GClass647.smethod_1<GStruct88>(out this.colours, new Action<Dictionary<string, GStruct88>>(this.method_25));
		GClass647.smethod_1<bool?>(out this.flip, new Action<Dictionary<string, bool?>>(this.method_26));
		GClass647.smethod_1<GEnum157?>(out this.noteBodyStyle, new Action<Dictionary<string, GEnum157?>>(this.method_27));
	}

	// Token: 0x0600381B RID: 14363 RVA: 0x0002928B File Offset: 0x0002748B
	public GClass647(GClass647 gclass647_0) : this(gclass647_0.Columns)
	{
	}

	// Token: 0x0600381C RID: 14364 RVA: 0x00174CC8 File Offset: 0x00172EC8
	internal bool method_13()
	{
		bool? splitStagesFromSkin = this.SplitStagesFromSkin;
		if (splitStagesFromSkin == null)
		{
			return this.splitStages;
		}
		return splitStagesFromSkin.GetValueOrDefault();
	}

	// Token: 0x0600381D RID: 14365 RVA: 0x00029299 File Offset: 0x00027499
	internal void method_14(bool bool_0)
	{
		this.splitStages = bool_0;
	}

	// Token: 0x0600381E RID: 14366 RVA: 0x00174CF4 File Offset: 0x00172EF4
	private static void smethod_0<T>(out List<T> list_0, int int_0, T gparam_0)
	{
		list_0 = new List<T>(Math.Max(int_0, 0));
		for (int i = 0; i < int_0; i++)
		{
			list_0.Add(gparam_0);
		}
	}

	// Token: 0x0600381F RID: 14367 RVA: 0x00174D24 File Offset: 0x00172F24
	private static void smethod_1<T>(out Dictionary<string, T> dictionary_0, Action<Dictionary<string, T>> action_0)
	{
		Dictionary<string, T> obj;
		dictionary_0 = (obj = new Dictionary<string, T>());
		action_0(obj);
	}

	// Token: 0x06003820 RID: 14368 RVA: 0x00174D44 File Offset: 0x00172F44
	protected override void ReadSettings()
	{
		base.method_4("Mania");
		base.method_7<float>("ColumnLineWidth", this.ColumnLineWidth, delegate(float float_0)
		{
			if (float_0 > 0f && float_0 < 2f)
			{
				return 2f;
			}
			return float_0;
		});
		base.method_5<float>("BarlineHeight", ref this.BarlineHeight);
		base.method_5<GEnum158>("SpecialStyle", ref this.SpecialStyle);
		base.method_7<float>("ColumnWidth", this.ColumnWidth, new GDelegate73<float>(GClass647.GClass1012.instance.method_0));
		base.method_7<float>("ColumnSpacing", this.ColumnSpacing, null);
		for (int i = 0; i < this.Columns - 1; i++)
		{
			this.ColumnSpacing[i] = GClass1614.smethod_18(this.ColumnSpacing[i], 0f - this.ColumnWidth[i + 1], float.MaxValue);
		}
		base.method_7<float>("LightingNWidth", this.LightingNWidth, null);
		base.method_7<float>("LightingLWidth", this.LightingLWidth, null);
		base.method_6<string>(this.imageMap);
		base.method_6<GStruct88>(this.colours);
		base.method_6<bool?>(this.flip);
		base.method_6<GEnum157?>(this.noteBodyStyle);
		base.method_5<float>("WidthForNoteHeightScale", ref this.WidthForNoteHeightScale);
		base.method_5<float>("StageSeparation", ref this.StageSeparation);
		this.StageSeparation = Math.Max(this.StageSeparation, 5f);
		base.method_5<bool>("SeparateScore", ref this.SeparateScore);
		base.method_5<bool?>("SplitStages", ref this.SplitStagesFromSkin);
		base.method_5<bool>("KeysUnderNotes", ref this.KeysUnderNotes);
		base.method_5<float>("ColumnStart", ref this.ColumnStart);
		base.method_5<float>("ColumnRight", ref this.ColumnRight);
		base.method_5<bool>("JudgementLine", ref this.JudgementLine);
		base.method_5<int>("HitPosition", ref this.HitPosition);
		this.HitPosition = Math.Max(240, Math.Min(this.HitPosition, 480));
		base.method_5<int>("LightPosition", ref this.LightPosition);
		base.method_5<int>("ComboPosition", ref this.ComboPosition);
		base.method_5<int>("ScorePosition", ref this.ScorePosition);
		base.method_5<bool>("UpsideDown", ref this.UpsideDown);
		base.method_5<int>("LightFramePerSecond", ref this.LightFramePerSecond);
		if (this.LightFramePerSecond <= 0)
		{
			this.LightFramePerSecond = 24;
		}
		base.method_5<GEnum156>("ComboBurstStyle", ref this.ComboBurstStyle);
	}

	// Token: 0x06003821 RID: 14369 RVA: 0x00174FD8 File Offset: 0x001731D8
	protected override void WriteSettings()
	{
		base.method_4("Mania");
		base.method_9<int>("Keys", this.Columns, 0, true);
		base.method_10("ColumnWidth", "ColumnWidth", false);
		base.method_10("ColumnLineWidth", "ColumnLineWidth", false);
		base.method_10("ColumnSpacing", "ColumnSpacing", false);
		base.method_10("LightingNWidth", "LightingNWidth", false);
		base.method_10("LightingLWidth", "LightingLWidth", false);
		base.method_10("SpecialStyle", "SpecialStyle", false);
		base.method_10("ColumnStart", "ColumnStart", false);
		base.method_10("ColumnRight", "ColumnRight", false);
		base.method_10("JudgementLine", "JudgementLine", false);
		base.method_10("BarlineHeight", "BarlineHeight", false);
		base.method_10("HitPosition", "HitPosition", false);
		base.method_10("LightPosition", "LightPosition", false);
		base.method_10("ComboPosition", "ComboPosition", false);
		base.method_10("ScorePosition", "ScorePosition", false);
		base.method_10("UpsideDown", "UpsideDown", false);
		base.method_10("LightFramePerSecond", "LightFramePerSecond", false);
		base.method_10("SeparateScore", "SeparateScore", false);
		base.method_10("KeysUnderNotes", "KeysUnderNotes", false);
		base.method_10("SplitStages", "SplitStagesFromSkin", false);
		base.method_10("StageSeparation", "StageSeparation", false);
		base.method_10("WidthForNoteHeightScale", "WidthForNoteHeightScale", false);
		base.method_10("ComboBurstStyle", "ComboBurstStyle", false);
		base.method_12<string>("imageMap");
		base.method_12<GStruct88>("colours");
		base.method_12<bool?>("flip");
		base.method_12<GEnum157?>("noteBodyStyle");
	}

	// Token: 0x06003822 RID: 14370 RVA: 0x000292A2 File Offset: 0x000274A2
	internal GStruct88 method_15(string string_0)
	{
		return this.colours["Colour" + string_0];
	}

	// Token: 0x06003823 RID: 14371 RVA: 0x001751A8 File Offset: 0x001733A8
	internal GClass1380 method_16(string string_0, string string_1, GEnum199 genum199_0)
	{
		GClass1380 gclass = null;
		if (this.imageMap[string_0] != null)
		{
			gclass = GClass1422.smethod_1(this.imageMap[string_0], genum199_0, null);
		}
		return gclass ?? GClass1422.smethod_1(string_1, genum199_0, null);
	}

	// Token: 0x06003824 RID: 14372 RVA: 0x001751E8 File Offset: 0x001733E8
	internal GClass1380[] method_17(string string_0, string string_1, GEnum199 genum199_0)
	{
		GClass1380[] array = null;
		if (this.imageMap[string_0] != null)
		{
			array = GClass1422.smethod_4(this.imageMap[string_0], genum199_0, true);
		}
		return array ?? GClass1422.smethod_4(string_1, genum199_0, true);
	}

	// Token: 0x06003825 RID: 14373 RVA: 0x00175228 File Offset: 0x00173428
	internal bool method_18(string string_0, int int_0, string string_1, bool bool_0)
	{
		if (!this.UpsideDown)
		{
			return false;
		}
		string key = string_0 + "FlipWhenUpsideDown" + string_1;
		string_0 = string.Format("{0}FlipWhenUpsideDown{1}{2}", string_0, int_0, string_1);
		bool? flag = this.flip[string_0];
		if (flag == null)
		{
			return this.flip[key].GetValueOrDefault(bool_0);
		}
		return flag.GetValueOrDefault();
	}

	// Token: 0x06003826 RID: 14374 RVA: 0x000292BA File Offset: 0x000274BA
	internal bool method_19(int int_0, string string_0, bool bool_0)
	{
		return GClass651.gclass646_0.Version >= 2.5 && this.method_18("Note", int_0, string_0, bool_0);
	}

	// Token: 0x06003827 RID: 14375 RVA: 0x00175294 File Offset: 0x00173494
	internal GEnum157 method_20(int int_0)
	{
		if (GClass651.gclass646_0.Version < 2.5)
		{
			return GEnum157.Stretch;
		}
		GEnum157? genum = this.noteBodyStyle[string.Format("NoteBodyStyle{0}", int_0)];
		if (genum == null)
		{
			return this.noteBodyStyle["NoteBodyStyle"].GetValueOrDefault(GEnum157.RepeatBottom);
		}
		return genum.GetValueOrDefault();
	}

	// Token: 0x06003828 RID: 14376 RVA: 0x000292E1 File Offset: 0x000274E1
	internal float method_21(int int_0)
	{
		return this.method_23(int_0, this.LightingNWidth);
	}

	// Token: 0x06003829 RID: 14377 RVA: 0x000292F0 File Offset: 0x000274F0
	internal float method_22(int int_0)
	{
		return this.method_23(int_0, this.LightingLWidth);
	}

	// Token: 0x0600382A RID: 14378 RVA: 0x00175300 File Offset: 0x00173500
	private float method_23(int int_0, List<float> list_0)
	{
		if (GClass651.gclass646_0.Version < 2.5)
		{
			return 1f;
		}
		return ((list_0[int_0] > 0f) ? list_0[int_0] : this.ColumnWidth[int_0]) / 30f;
	}

	// Token: 0x0600382B RID: 14379 RVA: 0x00175354 File Offset: 0x00173554
	internal GClass647 Clone()
	{
		GClass647 gclass = (GClass647)base.MemberwiseClone();
		gclass.imageMap = new Dictionary<string, string>(this.imageMap);
		gclass.colours = new Dictionary<string, GStruct88>(this.colours);
		gclass.flip = new Dictionary<string, bool?>(this.flip);
		gclass.noteBodyStyle = new Dictionary<string, GEnum157?>(this.noteBodyStyle);
		gclass.ColumnLineWidth = new List<float>(this.ColumnLineWidth);
		gclass.ColumnWidth = new List<float>(this.ColumnWidth);
		gclass.ColumnSpacing = new List<float>(this.ColumnSpacing);
		gclass.LightingNWidth = new List<float>(this.LightingNWidth);
		gclass.LightingLWidth = new List<float>(this.LightingLWidth);
		return gclass;
	}

	// Token: 0x0600382C RID: 14380 RVA: 0x00175408 File Offset: 0x00173608
	private void method_24(Dictionary<string, string> dictionary_0)
	{
		for (int i = 0; i < this.Columns; i++)
		{
			string key = string.Format("KeyImage{0}", i);
			string value = dictionary_0[string.Format("KeyImage{0}D", i)] = null;
			dictionary_0[key] = value;
			string key2 = string.Format("NoteImage{0}", i);
			string key3 = string.Format("NoteImage{0}H", i);
			string key4 = string.Format("NoteImage{0}L", i);
			string value2 = dictionary_0[string.Format("NoteImage{0}T", i)] = null;
			string value3 = dictionary_0[key4] = value2;
			value = (dictionary_0[key3] = value3);
			dictionary_0[key2] = value;
		}
		dictionary_0["StageLeft"] = null;
		dictionary_0["StageRight"] = null;
		dictionary_0["StageBottom"] = null;
		dictionary_0["StageHint"] = null;
		dictionary_0["StageLight"] = null;
		dictionary_0["Hit0"] = null;
		dictionary_0["Hit50"] = null;
		dictionary_0["Hit100"] = null;
		dictionary_0["Hit200"] = null;
		dictionary_0["Hit300"] = null;
		dictionary_0["Hit300g"] = null;
		dictionary_0["LightingN"] = null;
		dictionary_0["LightingL"] = null;
		dictionary_0["WarningArrow"] = null;
	}

	// Token: 0x0600382D RID: 14381 RVA: 0x00175588 File Offset: 0x00173788
	private void method_25(Dictionary<string, GStruct88> dictionary_0)
	{
		for (int i = 1; i <= this.Columns; i++)
		{
			dictionary_0[string.Format("Colour{0}", i)] = GStruct88.Black;
			dictionary_0[string.Format("ColourLight{0}", i)] = GStruct88.White;
		}
		dictionary_0["ColourColumnLine"] = GStruct88.White;
		dictionary_0["ColourJudgementLine"] = GStruct88.White;
		dictionary_0["ColourBarline"] = GStruct88.White;
		dictionary_0["ColourBreak"] = GStruct88.Red;
		dictionary_0["ColourHold"] = new GStruct88(byte.MaxValue, 199, 51);
		dictionary_0["ColourKeyWarning"] = GStruct88.Black;
	}

	// Token: 0x0600382E RID: 14382 RVA: 0x00175648 File Offset: 0x00173848
	private void method_26(Dictionary<string, bool?> dictionary_0)
	{
		for (int i = -1; i < this.Columns; i++)
		{
			string str = (i < 0) ? string.Empty : i.ToString();
			dictionary_0["KeyFlipWhenUpsideDown" + str] = null;
			string key = "NoteFlipWhenUpsideDown" + str;
			string key2 = "NoteFlipWhenUpsideDown" + str + "H";
			string key3 = "NoteFlipWhenUpsideDown" + str + "L";
			string key4 = "NoteFlipWhenUpsideDown" + str + "T";
			bool? flag = null;
			dictionary_0[key4] = flag;
			bool? value = flag;
			bool? value2 = dictionary_0[key3] = value;
			bool? value3 = dictionary_0[key2] = value2;
			dictionary_0[key] = value3;
		}
	}

	// Token: 0x0600382F RID: 14383 RVA: 0x00175718 File Offset: 0x00173918
	private void method_27(Dictionary<string, GEnum157?> dictionary_0)
	{
		for (int i = -1; i < this.Columns; i++)
		{
			string str = (i < 0) ? string.Empty : i.ToString();
			dictionary_0["NoteBodyStyle" + str] = null;
		}
	}

	// Token: 0x04002986 RID: 10630
	internal List<float> ColumnLineWidth;

	// Token: 0x04002987 RID: 10631
	internal List<float> ColumnSpacing;

	// Token: 0x04002988 RID: 10632
	internal List<float> ColumnWidth;

	// Token: 0x04002989 RID: 10633
	internal List<float> LightingNWidth;

	// Token: 0x0400298A RID: 10634
	internal List<float> LightingLWidth;

	// Token: 0x0400298B RID: 10635
	internal GEnum158 SpecialStyle;

	// Token: 0x0400298C RID: 10636
	internal GEnum156 ComboBurstStyle = GEnum156.Right;

	// Token: 0x0400298D RID: 10637
	internal float BarlineHeight = 1.2f;

	// Token: 0x0400298E RID: 10638
	internal bool JudgementLine = true;

	// Token: 0x0400298F RID: 10639
	internal bool UpsideDown;

	// Token: 0x04002990 RID: 10640
	internal bool SeparateScore = true;

	// Token: 0x04002991 RID: 10641
	internal bool KeysUnderNotes;

	// Token: 0x04002992 RID: 10642
	private bool splitStages;

	// Token: 0x04002993 RID: 10643
	internal bool? SplitStagesFromSkin;

	// Token: 0x04002994 RID: 10644
	internal float ColumnStart = 136f;

	// Token: 0x04002995 RID: 10645
	internal float ColumnRight = 19f;

	// Token: 0x04002996 RID: 10646
	internal int HitPosition = 402;

	// Token: 0x04002997 RID: 10647
	internal int LightPosition = 413;

	// Token: 0x04002998 RID: 10648
	internal int ComboPosition = 111;

	// Token: 0x04002999 RID: 10649
	internal int ScorePosition = 325;

	// Token: 0x0400299A RID: 10650
	internal float StageSeparation = 40f;

	// Token: 0x0400299B RID: 10651
	internal float WidthForNoteHeightScale;

	// Token: 0x0400299C RID: 10652
	internal readonly int Columns;

	// Token: 0x0400299D RID: 10653
	internal int LightFramePerSecond = 60;

	// Token: 0x0400299E RID: 10654
	private Dictionary<string, string> imageMap;

	// Token: 0x0400299F RID: 10655
	private Dictionary<string, GStruct88> colours;

	// Token: 0x040029A0 RID: 10656
	private Dictionary<string, bool?> flip;

	// Token: 0x040029A1 RID: 10657
	private Dictionary<string, GEnum157?> noteBodyStyle;

	// Token: 0x02000778 RID: 1912
	[Serializable]
	public sealed class GClass1012
	{
		// Token: 0x06003830 RID: 14384 RVA: 0x000292FF File Offset: 0x000274FF
		internal float method_0(float float_0)
		{
			return GClass1614.smethod_18(float_0, 5f, 100f);
		}

		// Token: 0x040029A2 RID: 10658
		public static readonly GClass647.GClass1012 instance = new GClass647.GClass1012();

		// Token: 0x040029A3 RID: 10659
		public static GDelegate73<float> _recoveredType078611117;

		// Token: 0x040029A4 RID: 10660
		public static GDelegate73<float> _recoveredType078611118;
	}
}
