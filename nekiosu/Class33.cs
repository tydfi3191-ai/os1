using System;
using System.Collections.Generic;
using System.Globalization;

// Token: 0x02000513 RID: 1299
[Attribute2]
internal sealed class Class33 : Class30
{
	// Token: 0x060027AA RID: 10154 RVA: 0x000E6B20 File Offset: 0x000E4D20
	internal Class33(Class34 class34_1, Class49 class49_1) : base(class34_1, class49_1)
	{
		class49_1.method_2(Class50.smethod_2("attribute", "Attribute", "The value of the beatmap shown.", "StarRating", Class33.string_3, Class33.string_4));
		class49_1.method_2(Class50.Text("template", "Template", "Supports {Label} and {Value}, but also any attribute by name, like {StarRating} (see the attribute list).", "{Label}: {Value}", 120));
		base.method_3();
	}

	// Token: 0x060027AB RID: 10155 RVA: 0x000E6B98 File Offset: 0x000E4D98
	protected override string GetText()
	{
		if (this.dictionary_0.Count == 0 || (!this.bool_1 && Class58.IsReady))
		{
			this.method_4();
		}
		string text = this.class49_0.method_4("attribute");
		int num = Array.IndexOf<string>(Class33.string_3, text);
		string text2 = this.class49_0.method_4("template");
		string text3;
		text2 = text2.Replace("{Label}", (num >= 0) ? Class33.string_4[num] : text).Replace("{Value}", this.dictionary_0.TryGetValue(text, out text3) ? text3 : string.Empty);
		foreach (string text4 in Class33.string_3)
		{
			string text5;
			text2 = text2.Replace("{" + text4 + "}", this.dictionary_0.TryGetValue(text4, out text5) ? text5 : string.Empty);
		}
		if (text2.Length != 0)
		{
			return text2;
		}
		return " ";
	}

	// Token: 0x060027AC RID: 10156 RVA: 0x000E6C94 File Offset: 0x000E4E94
	private void method_4()
	{
		GClass1051 gclass = GClass1507.smethod_4();
		GClass1095 gclass1095_ = this.class34_0.gclass567_0.gclass1095_0;
		GClass934 gclass934_ = GClass567.gclass934_0;
		if (gclass != null && gclass1095_ != null && gclass934_ != null)
		{
			GEnum148 genum148_ = gclass934_.gclass615_0;
			double double_ = this.class34_0.double_0;
			double double_2 = GClass1095.smethod_7((double)gclass1095_.method_13(GEnum170.CircleSize, gclass.float_1), 1.3, genum148_);
			double double_3 = GClass1095.smethod_7((double)gclass1095_.method_13(GEnum170.DrainRate, gclass.float_2), 1.4, genum148_);
			double num = GClass1095.smethod_7((double)gclass1095_.method_13(GEnum170.ApproachRate, gclass.float_0), 1.4, genum148_);
			double num2 = GClass1095.smethod_7((double)gclass1095_.method_13(GEnum170.OverallDifficulty, gclass.float_3), 1.4, genum148_);
			if (double_ != 1.0)
			{
				double num3 = ((num > 5.0) ? (1200.0 - 750.0 * (num - 5.0) / 5.0) : (1200.0 + 600.0 * (5.0 - num) / 5.0)) / double_;
				num = ((num3 > 1200.0) ? (5.0 - (num3 - 1200.0) / 120.0) : (5.0 + (1200.0 - num3) / 150.0));
				num2 = (80.0 - (80.0 - 6.0 * num2) / double_) / 6.0;
			}
			this.dictionary_0["CircleSize"] = Class33.smethod_5(double_2);
			this.dictionary_0["HPDrain"] = Class33.smethod_5(double_3);
			this.dictionary_0["Accuracy"] = Class33.smethod_5(num2);
			this.dictionary_0["ApproachRate"] = (GClass1117.smethod_0(gclass1095_.method_13(GEnum170.ApproachRate, gclass.float_0)) ? "-inf" : Class33.smethod_5(num));
			this.dictionary_0["Title"] = (gclass.string_3 ?? string.Empty);
			this.dictionary_0["Artist"] = (gclass.string_0 ?? string.Empty);
			this.dictionary_0["DifficultyName"] = (gclass.string_21 ?? string.Empty);
			this.dictionary_0["Creator"] = (gclass.string_12 ?? string.Empty);
			this.dictionary_0["Source"] = (gclass.string_20 ?? string.Empty);
			this.dictionary_0["RankedStatus"] = Class33.smethod_6((int)gclass.genum215_0);
			this.dictionary_0["BPM"] = Class33.smethod_5((double)gclass.method_84().Z * double_);
			int num4 = (gclass1095_.list_3.Count > 0) ? gclass1095_.list_3[0].int_0 : 0;
			int num5 = (gclass1095_.list_3.Count > 0) ? gclass1095_.list_3[gclass1095_.list_3.Count - 1].int_1 : 0;
			this.dictionary_0["Length"] = Class34.smethod_1((int)Math.Round((double)(num5 - num4) / double_ / 1000.0));
			this.dictionary_0["StarRating"] = "0.00";
			this.dictionary_0["MaxPP"] = "0";
			this.bool_1 = false;
			GClass1127 gclass2 = Class58.IsReady ? Class58.smethod_5(double.MaxValue) : null;
			if (gclass2 != null)
			{
				this.dictionary_0["StarRating"] = Class82.StarRating(gclass2).ToString("0.00", CultureInfo.InvariantCulture);
				double value = Class82.smethod_5(gclass2, genum148_);
				this.dictionary_0["MaxPP"] = Math.Round(value, MidpointRounding.AwayFromZero).ToString("0", CultureInfo.InvariantCulture);
				this.bool_1 = true;
			}
			return;
		}
	}

	// Token: 0x060027AD RID: 10157 RVA: 0x0001ECD6 File Offset: 0x0001CED6
	private static string smethod_5(double double_0)
	{
		return double_0.ToString("0.##", CultureInfo.InvariantCulture);
	}

	// Token: 0x060027AE RID: 10158 RVA: 0x000E70E8 File Offset: 0x000E52E8
	private static string smethod_6(int int_0)
	{
		switch (int_0)
		{
		case 1:
			return "Not submitted";
		case 2:
			return "Pending";
		case 4:
			return "Ranked";
		case 5:
			return "Approved";
		case 6:
			return "Qualified";
		case 7:
			return "Loved";
		}
		return "Unknown";
	}

	// Token: 0x04001CA1 RID: 7329
	private static readonly string[] string_3 = new string[]
	{
		"CircleSize",
		"HPDrain",
		"Accuracy",
		"ApproachRate",
		"StarRating",
		"Title",
		"Artist",
		"DifficultyName",
		"Creator",
		"Length",
		"RankedStatus",
		"BPM",
		"Source",
		"MaxPP"
	};

	// Token: 0x04001CA2 RID: 7330
	private static readonly string[] string_4 = new string[]
	{
		"Circle Size",
		"HP Drain",
		"Accuracy",
		"Approach Rate",
		"Star Rating",
		"Title",
		"Artist",
		"Difficulty",
		"Creator",
		"Length",
		"Status",
		"BPM",
		"Source",
		"Max PP"
	};

	// Token: 0x04001CA3 RID: 7331
	private readonly Dictionary<string, string> dictionary_0 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	// Token: 0x04001CA4 RID: 7332
	private bool bool_1;
}
