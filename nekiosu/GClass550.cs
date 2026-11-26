using System;
using System.Globalization;

// Token: 0x020008FA RID: 2298
public sealed class GClass550 : GClass539
{
	// Token: 0x06004182 RID: 16770 RVA: 0x001A67D0 File Offset: 0x001A49D0
	public GClass550() : base("Random", true)
	{
		float num = (float)GClass1187.gclass1433_0.method_0() / 2f;
		GEnum149 selectedPlayMode = GClass1116.SelectedPlayMode;
		this.bool_9 = (selectedPlayMode == GEnum149.CatchTheBeat);
		this.bool_8 = (selectedPlayMode == GEnum149.Taiko || this.bool_9);
		string string_ = this.bool_9 ? "Every jump keeps its size but may switch direction. Streams move as a whole." : (this.bool_8 ? "Shuffle around the colours! At 100% every note gets a random colour, as in lazer." : "It never gets boring! Every object is moved to a new place.");
		this.gclass1405_0.method_11(new GClass1367(string_, 14f, new GStruct84(0f, this.float_0 - 30f), GStruct84.Zero, 0.94f, true, GStruct88.LightGray, true)
		{
			genum196_0 = (GEnum196)7,
			genum275_0 = GEnum275.Centre
		});
		this.gclass1367_0 = new GClass1367(this.bool_8 ? "Randomness" : "Angle sharpness", 16f, new GStruct84(num - 230f, this.float_0), 0.94f, true, GStruct88.White);
		this.gclass1367_0.genum275_0 = GEnum275.CentreLeft;
		this.gclass1367_0.string_0 = (this.bool_9 ? "How many of the jumps may switch direction (about half of those do)." : (this.bool_8 ? "How many of the notes get a random colour (about half of those change).\nnekiosu's own setting: lazer's Random is 100%." : "How sharp angles should be"));
		this.gclass1405_0.method_11(this.gclass1367_0);
		this.gclass1401_0 = new GClass1401(this.gclass1405_0, (double)this.method_11(), (double)this.method_12(), (double)this.method_13(), new GStruct84(num - 100f, this.float_0), 200);
		this.gclass1401_0.double_5 = (this.bool_8 ? 5.0 : 0.5);
		this.list_1.Add(this.gclass1401_0);
		this.gclass1401_0.gdelegate116_0 = delegate(bool bool_10)
		{
			if (!this.bool_5 && GClass1116.RandomEnabled)
			{
				if (this.bool_8)
				{
					GClass1116.smethod_3((int)Math.Round(this.gclass1401_0.double_1));
				}
				else
				{
					GClass1116.smethod_1(true, GClass1116.SelectedRandomSeed, (float)Math.Round(this.gclass1401_0.double_1, 1));
				}
				this.Refresh();
			}
		};
		this.gclass1367_1 = new GClass1367(string.Empty, 16f, new GStruct84(num + 115f, this.float_0), 0.94f, true, GStruct88.White);
		this.gclass1367_1.genum275_0 = GEnum275.CentreLeft;
		this.gclass1405_0.method_11(this.gclass1367_1);
		this.float_0 += 35f;
		this.gclass1367_2 = new GClass1367("Seed", 16f, new GStruct84(num - 230f, this.float_0), 0.94f, true, GStruct88.White);
		this.gclass1367_2.genum275_0 = GEnum275.CentreLeft;
		this.gclass1367_2.string_0 = "Use a custom seed instead of a random one";
		this.gclass1405_0.method_11(this.gclass1367_2);
		this.string_1 = ((GClass1116.SelectedRandomSeed != null) ? GClass1116.SelectedRandomSeed.Value.ToString(GClass1187.numberFormatInfo_0) : string.Empty);
		this.gclass1414_0 = new GClass1414(this.string_1, 14f, new GStruct84(num - 100f, this.float_0 - 9f), 120f, 0.95f, false);
		this.gclass1414_0.int_0 = 11;
		this.gclass1405_0.method_13<GClass1360>(this.gclass1414_0.list_0);
		this.gclass1367_3 = new GClass1367("roll", 14f, new GStruct84(num + 30f, this.float_0), 0.94f, true, GStruct88.Gray);
		this.gclass1367_3.genum275_0 = GEnum275.CentreLeft;
		this.gclass1367_3.bool_1 = true;
		this.gclass1367_3.string_0 = "A new seed";
		this.gclass1367_3.gclass1413_1 = new GClass1413(GStruct88.Gray, GStruct88.White, 0, 100);
		this.gclass1367_3.method_2(delegate(object sender, EventArgs e)
		{
			this.gclass1414_0.SetText(GClass1116.smethod_2().ToString(GClass1187.numberFormatInfo_0));
			this.Refresh();
		});
		this.gclass1405_0.method_11(this.gclass1367_3);
		this.float_0 += 45f;
		this.gclass1349_0 = base.method_6(GClass550.smethod_1(), GClass550.smethod_2(), delegate(object sender, EventArgs e)
		{
			GClass1116.smethod_1(!GClass1116.RandomEnabled, GClass550.smethod_0(this.gclass1414_0.GetText()), GClass1116.SelectedAngleSharpness);
			this.Refresh();
		}, false, false, true);
		base.method_6("Back", GStruct88.Gray, null, true, false, true);
		base.method_2(delegate(object sender, EventArgs e)
		{
			if (GClass1187.genum113_1 == GEnum113.SelectPlay)
			{
				GClass1187.smethod_10(new GClass542());
			}
		});
	}

	// Token: 0x06004183 RID: 16771 RVA: 0x0002EE5B File Offset: 0x0002D05B
	private float method_11()
	{
		if (!this.bool_8)
		{
			return 1f;
		}
		return 1f;
	}

	// Token: 0x06004184 RID: 16772 RVA: 0x0002EE70 File Offset: 0x0002D070
	private float method_12()
	{
		if (!this.bool_8)
		{
			return 10f;
		}
		return 100f;
	}

	// Token: 0x06004185 RID: 16773 RVA: 0x0002EE85 File Offset: 0x0002D085
	private float method_13()
	{
		if (!this.bool_8)
		{
			return GClass1116.SelectedAngleSharpness;
		}
		return (float)GClass1116.SelectedRandomStrength;
	}

	// Token: 0x06004186 RID: 16774 RVA: 0x001A6C08 File Offset: 0x001A4E08
	private static int? smethod_0(string string_2)
	{
		int value;
		if (!int.TryParse((string_2 ?? string.Empty).Trim(), NumberStyles.Integer, GClass1187.numberFormatInfo_0, out value))
		{
			return null;
		}
		return new int?(value);
	}

	// Token: 0x06004187 RID: 16775 RVA: 0x0002EE9B File Offset: 0x0002D09B
	private static string smethod_1()
	{
		if (!GClass1116.RandomEnabled)
		{
			return "Enable Random";
		}
		return "Disable Random";
	}

	// Token: 0x06004188 RID: 16776 RVA: 0x0002EEAF File Offset: 0x0002D0AF
	private static GStruct88 smethod_2()
	{
		if (!GClass1116.RandomEnabled)
		{
			return GStruct88.YellowGreen;
		}
		return GStruct88.OrangeRed;
	}

	// Token: 0x06004189 RID: 16777 RVA: 0x0002EEC3 File Offset: 0x0002D0C3
	internal override void OnShown()
	{
		base.OnShown();
		this.Refresh();
	}

	// Token: 0x0600418A RID: 16778 RVA: 0x001A6C44 File Offset: 0x001A4E44
	public override void Update()
	{
		base.Update();
		bool randomEnabled = GClass1116.RandomEnabled;
		bool flag;
		if ((flag = (GClass1340.smethod_1() == GEnum103.Pressed)) && this.bool_0 && randomEnabled)
		{
			if (!this.bool_7)
			{
				this.bool_6 = this.gclass1401_0.method_24();
			}
		}
		else
		{
			this.bool_6 = false;
		}
		if (this.bool_6)
		{
			this.gclass1401_0.method_26();
		}
		this.bool_7 = flag;
		int? selectedRandomSeed = GClass1116.SelectedRandomSeed;
		if (selectedRandomSeed != null)
		{
			int? num = selectedRandomSeed;
			int? num2 = GClass550.smethod_0(this.gclass1414_0.GetText());
			if (!(num.GetValueOrDefault() == num2.GetValueOrDefault() & num != null == (num2 != null)) && !this.gclass1414_0.method_0())
			{
				this.gclass1414_0.SetText(selectedRandomSeed.Value.ToString(GClass1187.numberFormatInfo_0));
			}
		}
		string text = this.gclass1414_0.GetText();
		if (text != this.string_1)
		{
			this.string_1 = text;
			if (randomEnabled)
			{
				GClass1116.smethod_1(true, GClass550.smethod_0(text), GClass1116.SelectedAngleSharpness);
			}
		}
	}

	// Token: 0x0600418B RID: 16779 RVA: 0x001A6D5C File Offset: 0x001A4F5C
	private void Refresh()
	{
		bool randomEnabled = GClass1116.RandomEnabled;
		this.bool_5 = true;
		this.gclass1401_0.method_21((double)this.method_11(), (double)this.method_12(), (double)this.method_13());
		this.gclass1401_0.method_1(!randomEnabled);
		for (int i = 0; i < this.gclass1401_0.list_0.Count; i++)
		{
			float num = (i == this.gclass1401_0.list_0.Count - 1) ? 0.5f : 1f;
			this.gclass1401_0.list_0[i].method_23(num * (randomEnabled ? 1f : 0.35f), 140, (GEnum264)0);
		}
		this.bool_5 = false;
		if (this.bool_8)
		{
			int selectedRandomStrength = GClass1116.SelectedRandomStrength;
			this.gclass1367_1.SetText(selectedRandomStrength.ToString() + "%" + ((selectedRandomStrength != 100 || this.bool_9) ? string.Empty : " (lazer)"));
		}
		else
		{
			bool flag = Math.Abs(GClass1116.SelectedAngleSharpness - 7f) < 0.05f;
			string text = GClass1116.SelectedAngleSharpness.ToString("0.0", GClass1187.numberFormatInfo_0);
			this.gclass1367_1.SetText(flag ? (text + " (default)") : text);
		}
		float float_ = randomEnabled ? 1f : 0.35f;
		this.gclass1367_1.method_23(float_, 140, (GEnum264)0);
		this.gclass1367_0.method_23(float_, 140, (GEnum264)0);
		this.gclass1367_2.method_23(float_, 140, (GEnum264)0);
		this.gclass1414_0.SetEnabled(randomEnabled);
		foreach (GClass1360 gclass in this.gclass1414_0.list_0)
		{
			gclass.method_23(float_, 140, (GEnum264)0);
		}
		this.gclass1349_0.gclass1367_0.SetText(GClass550.smethod_1());
		this.gclass1349_0.method_3(GClass550.smethod_2());
	}

	// Token: 0x0600418C RID: 16780 RVA: 0x0002EED1 File Offset: 0x0002D0D1
	protected override void Dispose(bool bool_10)
	{
		this.gclass1414_0.Dispose();
		base.Dispose(bool_10);
	}

	// Token: 0x04002FD1 RID: 12241
	private const float float_1 = 0.35f;

	// Token: 0x04002FD2 RID: 12242
	private readonly GClass1349 gclass1349_0;

	// Token: 0x04002FD3 RID: 12243
	private readonly GClass1401 gclass1401_0;

	// Token: 0x04002FD4 RID: 12244
	private readonly GClass1367 gclass1367_0;

	// Token: 0x04002FD5 RID: 12245
	private readonly GClass1367 gclass1367_1;

	// Token: 0x04002FD6 RID: 12246
	private readonly GClass1367 gclass1367_2;

	// Token: 0x04002FD7 RID: 12247
	private readonly GClass1367 gclass1367_3;

	// Token: 0x04002FD8 RID: 12248
	private readonly GClass1414 gclass1414_0;

	// Token: 0x04002FD9 RID: 12249
	private string string_1;

	// Token: 0x04002FDA RID: 12250
	private bool bool_5;

	// Token: 0x04002FDB RID: 12251
	private bool bool_6;

	// Token: 0x04002FDC RID: 12252
	private bool bool_7;

	// Token: 0x04002FDD RID: 12253
	private readonly bool bool_8;

	// Token: 0x04002FDE RID: 12254
	private readonly bool bool_9;
}
