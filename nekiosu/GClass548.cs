using System;
using System.Windows.Forms;

// Token: 0x020008F5 RID: 2293
public sealed class GClass548 : GClass539
{
	// Token: 0x0600415B RID: 16731 RVA: 0x001A5DF0 File Offset: 0x001A3FF0
	public GClass548() : base("Practice", true)
	{
		float num = (float)GClass1187.gclass1433_0.method_0() / 2f;
		this.float_0 += 16f;
		this.method_11("Open timeline with " + GClass548.smethod_0() + ", Tap Rclick to add a checkpoint, drag Rclick to create a segment.", this.float_0 - 54f);
		GEnum104 genum = GClass1338.smethod_7(GEnum189.Skip);
		this.method_11(string.Concat(new string[]
		{
			"Click to jump on timeline, ",
			(genum == GEnum104.Space) ? "Space" : GClass1338.smethod_10(genum),
			" to play, ",
			GClass548.smethod_1(),
			" to go between them,"
		}), this.float_0 - 38f);
		this.method_11(GClass1338.smethod_9(GEnum189.PracticeRename) + " to rename, CTRL+click to autostart at the checkpoint.", this.float_0 - 22f);
		GClass1367 gclass = new GClass1367("Checkpoint delay", 16f, new GStruct84(num - 230f, this.float_0), 0.94f, true, GStruct88.White);
		gclass.genum275_0 = GEnum275.CentreLeft;
		this.gclass1405_0.method_11(gclass);
		this.gclass1376_0 = new GClass1376(this.gclass1405_0, string.Empty, new GStruct84(num - 100f, this.float_0 - 9f), 200f, 0.96f);
		foreach (int num2 in GClass548.int_0)
		{
			this.gclass1376_0.method_9((num2 == 0) ? "None" : (((double)num2 / 1000.0).ToString("0.0", GClass1187.numberFormatInfo_0) + " s"), num2);
		}
		this.gclass1376_0.method_17(GClass548.smethod_2(GClass1486.gclass1493_1.method_5()), true);
		this.gclass1376_0.method_0(delegate(object sender, EventArgs e)
		{
			object object_ = this.gclass1376_0.object_0;
			if (object_ is int)
			{
				int num3 = (int)object_;
				GClass1486.gclass1493_1.method_6(num3);
			}
		});
		this.float_0 += 35f;
		GClass1352 gclass2 = new GClass1352("Loop segments (start one again at its end)", 0.8f, new GStruct84(num - 230f, this.float_0 - 8f), 0.94f, GClass1486.gclass1491_20.method_0(), 0f);
		gclass2.method_8(delegate(object object_0, bool bool_0)
		{
			GClass1486.gclass1491_20.method_1(bool_0);
		});
		this.gclass1405_0.method_13<GClass1360>(gclass2.list_0);
		this.float_0 += 35f;
		this.gclass1367_0 = new GClass1367(string.Empty, 14f, new GStruct84(0f, this.float_0), GStruct84.Zero, 0.94f, true, GStruct88.White, true)
		{
			genum196_0 = (GEnum196)7,
			genum275_0 = GEnum275.Centre
		};
		this.gclass1405_0.method_11(this.gclass1367_0);
		this.float_0 += 30f;
		this.gclass1349_0 = base.method_6(GClass548.smethod_4(), GClass548.smethod_5(), delegate(object sender, EventArgs e)
		{
			GClass1122.smethod_0(!GClass1122.Enabled);
			this.Refresh();
		}, false, false, true);
		base.method_6("Copy", GStruct88.DodgerBlue, delegate(object sender, EventArgs e)
		{
			GClass548.Copy();
		}, false, true, true).method_5("Copies its checkpoints so you can share them on Discord.");
		this.float_0 -= 50f;
		base.method_6("Paste", GStruct88.DodgerBlue, delegate(object sender, EventArgs e)
		{
			this.Paste();
		}, false, true, false).method_5("Adds checkpoints from your clipboard.");
		base.method_6("Clear checkpoints and segments", GStruct88.OrangeRed, delegate(object sender, EventArgs e)
		{
			this.method_12();
		}, false, false, true);
		base.method_6("Back", GStruct88.Gray, null, true, false, true);
		base.method_2(delegate(object sender, EventArgs e)
		{
			if (!this.bool_5 && GClass1187.genum113_1 == GEnum113.SelectPlay)
			{
				GClass1187.smethod_10(new GClass542());
			}
		});
	}

	// Token: 0x0600415C RID: 16732 RVA: 0x001A61CC File Offset: 0x001A43CC
	private static string smethod_0()
	{
		GEnum104 genum = GClass1338.smethod_7(GEnum189.PracticeHold);
		if (genum == GEnum104.RightShift)
		{
			return "Right Shift";
		}
		if (genum != GEnum104.LeftShift)
		{
			return GClass1338.smethod_10(genum);
		}
		return "Left Shift";
	}

	// Token: 0x0600415D RID: 16733 RVA: 0x001A6204 File Offset: 0x001A4404
	private static string smethod_1()
	{
		GEnum104 genum = GClass1338.smethod_7(GEnum189.PracticePreviousCheckpoint);
		GEnum104 genum2 = GClass1338.smethod_7(GEnum189.PracticeNextCheckpoint);
		if (genum == GEnum104.Left)
		{
			if (genum2 == GEnum104.Right)
			{
				return "Left/Right arrow";
			}
		}
		return GClass1338.smethod_10(genum) + "/" + GClass1338.smethod_10(genum2);
	}

	// Token: 0x0600415E RID: 16734 RVA: 0x001A624C File Offset: 0x001A444C
	private void method_11(string string_1, float float_1)
	{
		this.gclass1405_0.method_11(new GClass1367(string_1, 14f, new GStruct84(0f, float_1), GStruct84.Zero, 0.94f, true, GStruct88.LightGray, true)
		{
			genum196_0 = (GEnum196)7,
			genum275_0 = GEnum275.Centre
		});
	}

	// Token: 0x170002D7 RID: 727
	// (get) Token: 0x0600415F RID: 16735 RVA: 0x0002EC5B File Offset: 0x0002CE5B
	private static string BeatmapHash
	{
		get
		{
			GClass1051 gclass = GClass1507.smethod_4();
			if (gclass == null)
			{
				return null;
			}
			return gclass.string_8;
		}
	}

	// Token: 0x06004160 RID: 16736 RVA: 0x001A629C File Offset: 0x001A449C
	private static void Copy()
	{
		GClass1051 gclass = GClass1507.smethod_4();
		string text = (gclass == null) ? null : Class116.smethod_19(gclass.string_8, string.Concat(new string[]
		{
			gclass.string_0,
			" - ",
			gclass.string_3,
			" (",
			gclass.string_12,
			") [",
			gclass.string_21,
			"]"
		}), gclass.int_2);
		if (text == null)
		{
			GClass548.smethod_3("This beatmap has no checkpoints or segments");
			return;
		}
		try
		{
			Clipboard.SetText(text);
			GClass548.smethod_3("This beatmap's checkpoints and segments copied");
		}
		catch (Exception)
		{
			GClass548.smethod_3("The clipboard could not be used");
		}
	}

	// Token: 0x06004161 RID: 16737 RVA: 0x001A6354 File Offset: 0x001A4554
	private void Paste()
	{
		string text;
		try
		{
			text = Clipboard.GetText();
		}
		catch (Exception)
		{
			GClass548.smethod_3("The clipboard could not be used");
			return;
		}
		string text2;
		int? num = Class116.Import(GClass548.BeatmapHash, text, out text2);
		GClass548.smethod_3((num != null) ? ((num.Value == 1) ? "1 checkpoint or segment added" : (num.Value.ToString() + " checkpoints and segments added")) : text2);
		this.Refresh();
	}

	// Token: 0x06004162 RID: 16738 RVA: 0x001A63D8 File Offset: 0x001A45D8
	private void method_12()
	{
		if (Class116.Get(GClass548.BeatmapHash).Count == 0 && Class116.smethod_0(GClass548.BeatmapHash).Count == 0)
		{
			GClass548.smethod_3("This beatmap has no checkpoints or segments");
			return;
		}
		string beatmapHash = GClass548.BeatmapHash;
		this.bool_5 = true;
		this.Close(false);
		GClass1187.smethod_10(new GClass554("Clear this beatmap's checkpoints and segments (and their names)?", delegate(object sender, EventArgs e)
		{
			Class116.smethod_18(beatmapHash);
			GClass1187.smethod_10(new GClass548());
		}, delegate(object sender, EventArgs e)
		{
			GClass1187.smethod_10(new GClass548());
		}, true));
	}

	// Token: 0x06004163 RID: 16739 RVA: 0x001A646C File Offset: 0x001A466C
	private static int smethod_2(int int_1)
	{
		int num = GClass548.int_0[0];
		foreach (int num2 in GClass548.int_0)
		{
			if (Math.Abs(num2 - int_1) < Math.Abs(num - int_1))
			{
				num = num2;
			}
		}
		return num;
	}

	// Token: 0x06004164 RID: 16740 RVA: 0x0002EC6D File Offset: 0x0002CE6D
	private static void smethod_3(string string_1)
	{
		GClass1233.smethod_1(string_1, 1500, (GEnum197)0);
	}

	// Token: 0x06004165 RID: 16741 RVA: 0x0002EC7B File Offset: 0x0002CE7B
	private static string smethod_4()
	{
		if (!GClass1122.Enabled)
		{
			return "Enable Practice";
		}
		return "Disable Practice";
	}

	// Token: 0x06004166 RID: 16742 RVA: 0x0002EC8F File Offset: 0x0002CE8F
	private static GStruct88 smethod_5()
	{
		if (!GClass1122.Enabled)
		{
			return GStruct88.YellowGreen;
		}
		return GStruct88.OrangeRed;
	}

	// Token: 0x06004167 RID: 16743 RVA: 0x0002ECA3 File Offset: 0x0002CEA3
	internal override void OnShown()
	{
		base.OnShown();
		this.Refresh();
	}

	// Token: 0x06004168 RID: 16744 RVA: 0x001A64B0 File Offset: 0x001A46B0
	private void Refresh()
	{
		this.gclass1349_0.gclass1367_0.SetText(GClass548.smethod_4());
		this.gclass1349_0.method_3(GClass548.smethod_5());
		int count = Class116.Get(GClass548.BeatmapHash).Count;
		int count2 = Class116.smethod_0(GClass548.BeatmapHash).Count;
		Struct15? @struct = Class116.smethod_12(GClass548.BeatmapHash);
		string text;
		if (@struct != null)
		{
			string str = ", plays start at ";
			Struct15 value = @struct.Value;
			string str2;
			if (value.nullable_0 == null)
			{
				str2 = Class20.smethod_3(@struct.Value.int_0);
			}
			else
			{
				value = @struct.Value;
				string str3 = Class20.smethod_3(value.nullable_0.Value.int_0);
				string str4 = " - ";
				value = @struct.Value;
				str2 = str3 + str4 + Class20.smethod_3(value.nullable_0.Value.int_1);
			}
			text = str + str2;
		}
		else
		{
			text = string.Empty;
		}
		string text2 = text;
		this.gclass1367_0.SetText(string.Concat(new string[]
		{
			"This beatmap: ",
			(count == 1) ? "1 checkpoint" : (count.ToString() + " checkpoints"),
			", ",
			(count2 == 1) ? "1 segment" : (count2.ToString() + " segments"),
			text2
		}));
	}

	// Token: 0x06004169 RID: 16745 RVA: 0x0002ECB1 File Offset: 0x0002CEB1
	protected override void Dispose(bool bool_6)
	{
		this.gclass1376_0.method_16();
		base.Dispose(bool_6);
	}

	// Token: 0x04002FC1 RID: 12225
	private static readonly int[] int_0 = new int[]
	{
		0,
		500,
		1000,
		1500,
		2000,
		3000
	};

	// Token: 0x04002FC2 RID: 12226
	private readonly GClass1349 gclass1349_0;

	// Token: 0x04002FC3 RID: 12227
	private readonly GClass1376 gclass1376_0;

	// Token: 0x04002FC4 RID: 12228
	private readonly GClass1367 gclass1367_0;

	// Token: 0x04002FC5 RID: 12229
	private bool bool_5;
}
