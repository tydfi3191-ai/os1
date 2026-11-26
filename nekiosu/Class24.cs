using System;
using System.Text;

// Token: 0x02000500 RID: 1280
[Attribute2]
internal sealed class Class24 : Class22
{
	// Token: 0x0600272E RID: 10030 RVA: 0x000E33CC File Offset: 0x000E15CC
	internal Class24(Class34 class34_1, Class49 class49_1, Class24.Enum2 enum2_1) : base(class34_1, class49_1)
	{
		this.enum2_0 = enum2_1;
		bool flag = this.enum2_0 == Class24.Enum2.Performance;
		class49_1.method_2(Class50.smethod_0("show_label", "Show label", "The name of the value above it.", !flag));
		class49_1.method_2(Class50.smethod_1("wireframe", "Wireframe opacity", "How visible the unlit digits behind the value are.", 0f, 0f, 1f, 0.05f, "0.##")).bool_0 = true;
		class49_1.method_2(Class50.smethod_2("align", "Alignment", "How the caption and the value line up.", this.method_3(), new string[]
		{
			"left",
			"centre",
			"right"
		}, new string[]
		{
			"Left",
			"Centre",
			"Right"
		}));
		if (this.enum2_0 == Class24.Enum2.SongTime)
		{
			class49_1.method_2(Class50.smethod_2("show", "Show", "What of the song's time is counted.", "left", new string[]
			{
				"left",
				"passed",
				"progress"
			}, new string[]
			{
				"Time left",
				"Time passed",
				"Progress"
			}));
		}
	}

	// Token: 0x0600272F RID: 10031 RVA: 0x000E350C File Offset: 0x000E170C
	private string method_3()
	{
		switch (this.enum2_0)
		{
		case Class24.Enum2.UnstableRate:
		case Class24.Enum2.SongTime:
			return "centre";
		default:
			return "right";
		case Class24.Enum2.LongestCombo:
			return "left";
		}
	}

	// Token: 0x06002730 RID: 10032 RVA: 0x000E3550 File Offset: 0x000E1750
	private string method_4()
	{
		switch (this.enum2_0)
		{
		case Class24.Enum2.Performance:
			return "PP";
		case Class24.Enum2.IfFullCombo:
			return "IF FC";
		case Class24.Enum2.Stars:
			return "STARS";
		case Class24.Enum2.UnstableRate:
			return "UNSTABLE RATE";
		case Class24.Enum2.Bpm:
			return "BPM";
		case Class24.Enum2.Clicks:
			return "CLICKS/SEC";
		case Class24.Enum2.LongestCombo:
			return "LONGEST COMBO";
		}
		string a = this.class49_0.method_4("show");
		if (a == "passed")
		{
			return "TIME";
		}
		if (!(a == "progress"))
		{
			return "TIME LEFT";
		}
		return "PROGRESS";
	}

	// Token: 0x06002731 RID: 10033 RVA: 0x000E35F4 File Offset: 0x000E17F4
	private string method_5()
	{
		switch (this.enum2_0)
		{
		case Class24.Enum2.Performance:
			return this.class34_0.Performance;
		case Class24.Enum2.IfFullCombo:
			return this.class34_0.string_7;
		case Class24.Enum2.Stars:
			return this.class34_0.string_6;
		case Class24.Enum2.UnstableRate:
			return this.class34_0.string_0;
		case Class24.Enum2.Bpm:
			return this.class34_0.string_1;
		case Class24.Enum2.Clicks:
			return this.class34_0.string_2;
		case Class24.Enum2.LongestCombo:
			return this.class34_0.string_8;
		}
		string a = this.class49_0.method_4("show");
		if (a == "passed")
		{
			return this.class34_0.string_4;
		}
		if (!(a == "progress"))
		{
			return this.class34_0.string_3;
		}
		return this.class34_0.string_5;
	}

	// Token: 0x17000255 RID: 597
	// (get) Token: 0x06002732 RID: 10034 RVA: 0x0001E893 File Offset: 0x0001CA93
	private bool NeedsPerformance
	{
		get
		{
			return this.enum2_0 == Class24.Enum2.Performance || this.enum2_0 == Class24.Enum2.IfFullCombo || this.enum2_0 == Class24.Enum2.Stars;
		}
	}

	// Token: 0x06002733 RID: 10035 RVA: 0x000E36D4 File Offset: 0x000E18D4
	internal override void Build()
	{
		GStruct84 pivot = base.Pivot;
		string a = this.class49_0.method_4("align");
		GEnum275 genum275_ = (a == "left") ? GEnum275.TopLeft : ((a == "centre") ? GEnum275.TopCentre : GEnum275.TopRight);
		bool flag = this.class49_0.method_5("show_label");
		float num = (this.enum2_0 == Class24.Enum2.Performance) ? this.class34_0.float_0 : 0.5f;
		GStruct84 gstruct84_ = pivot + new GStruct84(0f, flag ? 10f : 0f);
		this.string_0 = this.method_5();
		this.gclass1367_0 = (flag ? base.method_0<GClass1367>(Class22.smethod_0(this.method_4(), 8.5f, pivot, genum275_, Class24.gstruct88_0, true), true) : null);
		float num2 = this.class49_0.method_6("wireframe");
		if (num2 > 0f)
		{
			this.gclass1368_1 = Class54.smethod_0(Class24.smethod_2(this.string_0), (GEnum196)6, genum275_, gstruct84_);
			this.gclass1368_1.float_2 = num;
			this.gclass1368_1.float_0 = 0.949f;
			this.gclass1368_1.float_3 = num2;
			base.method_0<GClass1368>(this.gclass1368_1, true);
		}
		else
		{
			this.gclass1368_1 = null;
		}
		this.gclass1368_0 = base.method_0<GClass1368>(Class54.smethod_0(this.string_0, (GEnum196)6, genum275_, gstruct84_), true);
		this.gclass1368_0.float_2 = num;
	}

	// Token: 0x06002734 RID: 10036 RVA: 0x000E3840 File Offset: 0x000E1A40
	private static string smethod_2(string string_1)
	{
		StringBuilder stringBuilder = new StringBuilder(string_1.Length);
		foreach (char c in string_1)
		{
			stringBuilder.Append(char.IsDigit(c) ? '8' : c);
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06002735 RID: 10037 RVA: 0x000E3890 File Offset: 0x000E1A90
	internal override void Update()
	{
		if (this.gclass1367_0 != null)
		{
			base.method_2(this.gclass1367_0, 8.5f);
		}
		bool flag;
		float float_ = (!(flag = (!this.NeedsPerformance || this.class34_0.bool_0))) ? 0f : ((this.enum2_0 != Class24.Enum2.Performance || this.class34_0.bool_1) ? 1f : 0.3f);
		this.gclass1368_0.float_3 = float_;
		if (this.gclass1367_0 != null)
		{
			this.gclass1367_0.float_3 = (flag ? 1f : 0f);
			this.gclass1367_0.SetText(this.method_4());
		}
		if (this.gclass1368_1 != null)
		{
			this.gclass1368_1.float_3 = (flag ? this.class49_0.method_6("wireframe") : 0f);
		}
		string text = this.method_5();
		if (text != this.string_0)
		{
			this.string_0 = text;
			this.gclass1368_0.SetText(text);
			GClass1368 gclass = this.gclass1368_1;
			if (gclass == null)
			{
				return;
			}
			gclass.SetText(Class24.smethod_2(text));
		}
	}

	// Token: 0x04001C2A RID: 7210
	private const float float_0 = 8.5f;

	// Token: 0x04001C2B RID: 7211
	private const float float_1 = 10f;

	// Token: 0x04001C2C RID: 7212
	private const float float_2 = 0.3f;

	// Token: 0x04001C2D RID: 7213
	private static readonly GStruct88 gstruct88_0 = new GStruct88(200, 200, 215);

	// Token: 0x04001C2E RID: 7214
	private readonly Class24.Enum2 enum2_0;

	// Token: 0x04001C2F RID: 7215
	private GClass1367 gclass1367_0;

	// Token: 0x04001C30 RID: 7216
	private GClass1368 gclass1368_0;

	// Token: 0x04001C31 RID: 7217
	private GClass1368 gclass1368_1;

	// Token: 0x04001C32 RID: 7218
	private string string_0;

	// Token: 0x02000501 RID: 1281
	[Attribute2]
	internal enum Enum2
	{
		// Token: 0x04001C34 RID: 7220
		Performance,
		// Token: 0x04001C35 RID: 7221
		IfFullCombo,
		// Token: 0x04001C36 RID: 7222
		Stars,
		// Token: 0x04001C37 RID: 7223
		UnstableRate,
		// Token: 0x04001C38 RID: 7224
		Bpm,
		// Token: 0x04001C39 RID: 7225
		Clicks,
		// Token: 0x04001C3A RID: 7226
		SongTime,
		// Token: 0x04001C3B RID: 7227
		LongestCombo
	}
}
