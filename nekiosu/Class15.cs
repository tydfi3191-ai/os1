using System;
using System.Collections.Generic;

// Token: 0x0200093F RID: 2367
internal sealed class Class15 : GClass539
{
	// Token: 0x0600430C RID: 17164 RVA: 0x001B19B8 File Offset: 0x001AFBB8
	internal Class15(string string_5 = null) : base((string_5 == null) ? ("Profile Manager" + ((Class62.Mode == GEnum149.Osu) ? string.Empty : (" (" + GClass944.smethod_0(Class62.Mode) + ")"))) : ("Merge " + string_5 + " into..."), true)
	{
		this.string_4 = string_5;
		this.gclass560_0 = new GClass560(new GStruct83(0, 88, 640, 290), GStruct84.Zero, false, 0f, GEnum192.Dialog);
		this.float_0 = 392f;
		if (string_5 != null)
		{
			base.method_6("Cancel", GStruct88.Gray, delegate(object sender, EventArgs e)
			{
				GClass1187.smethod_10(new Class15(null));
			}, true, false, true);
			this.method_15();
			return;
		}
		base.method_6("Import profile", GClass651.gstruct88_3, delegate(object sender, EventArgs e)
		{
			if (Class79.Import() != null)
			{
				this.method_19();
			}
		}, false, true, true);
		this.float_0 -= 50f;
		base.method_6("Close", GStruct88.Gray, null, true, true, false);
		this.method_15();
	}

	// Token: 0x0600430D RID: 17165 RVA: 0x001B1AF4 File Offset: 0x001AFCF4
	internal override void Show()
	{
		if (this.string_4 != null)
		{
			this.gclass1367_0 = new GClass1367("Choose the profile that " + this.string_4 + "'s plays go into.", 11f, new GStruct84(90f + GClass1187.gclass1433_0.method_4(), 58f), 0.95f, true, Class15.gstruct88_0);
			this.gclass1405_0.method_11(this.gclass1367_0);
			base.Show();
			return;
		}
		this.gclass1414_0 = new GClass1414("Type a name for a new profile and press Enter", 13f, new GStruct84(90f + GClass1187.gclass1433_0.method_4(), 58f), 460f, 0.94f, false);
		this.gclass1414_0.int_0 = 20;
		this.gclass1414_0.bool_5 = false;
		this.gclass1414_0.method_2(new GClass1414.GDelegate118(this.method_13));
		this.gclass1414_0.method_4(delegate(GClass1414 gclass1414_1, bool bool_7)
		{
			if (this.gclass1414_0.GetText() == "Type a name for a new profile and press Enter")
			{
				this.gclass1414_0.SetText(string.Empty);
			}
		});
		this.gclass1405_0.method_13<GClass1360>(this.gclass1414_0.list_0);
		this.gclass1367_0 = new GClass1367(string.Empty, 10f, new GStruct84(90f + GClass1187.gclass1433_0.method_4(), 44f), 0.95f, true, new GStruct88(byte.MaxValue, 204, 34));
		this.gclass1405_0.method_11(this.gclass1367_0);
		base.Show();
	}

	// Token: 0x0600430E RID: 17166 RVA: 0x001B1C60 File Offset: 0x001AFE60
	private void method_11(string string_5, string string_6)
	{
		if (this.gclass1414_0 != null && this.gclass1414_0.method_0())
		{
			this.gclass1414_0.method_17(false);
		}
		this.string_2 = string_5;
		this.string_3 = string_6;
		GClass1367 gclass = this.gclass1367_0;
		if (gclass != null)
		{
			gclass.SetText((string_5 != null) ? ("Rename " + string_5 + ": type the new name and press Enter (Esc: cancel)") : ("Clone " + string_6 + ": type a name for the new profile and press Enter (Esc: cancel)"));
		}
		if (this.gclass1414_0 != null)
		{
			this.gclass1414_0.SetText(string.Empty);
			GClass1187.gclass621_0.Schedule(delegate()
			{
				if (!this.bool_5 && (this.string_2 != null || this.string_3 != null))
				{
					GClass1414 gclass2 = this.gclass1414_0;
					if (gclass2 == null)
					{
						return;
					}
					gclass2.method_15();
				}
			}, true);
		}
	}

	// Token: 0x0600430F RID: 17167 RVA: 0x000300B3 File Offset: 0x0002E2B3
	private void method_12()
	{
		this.string_2 = null;
		this.string_3 = null;
		GClass1367 gclass = this.gclass1367_0;
		if (gclass != null)
		{
			gclass.SetText(string.Empty);
		}
		GClass1414 gclass2 = this.gclass1414_0;
		if (gclass2 == null)
		{
			return;
		}
		gclass2.SetText("Type a name for a new profile and press Enter");
	}

	// Token: 0x06004310 RID: 17168 RVA: 0x000300EE File Offset: 0x0002E2EE
	internal override bool OnKeyDown(GEnum104 genum104_0)
	{
		return (this.gclass1414_0 == null || !this.gclass1414_0.method_0()) && base.OnKeyDown(genum104_0);
	}

	// Token: 0x06004311 RID: 17169 RVA: 0x001B1D04 File Offset: 0x001AFF04
	private void method_13(GClass1414 gclass1414_1, bool bool_7)
	{
		string name = (this.gclass1414_0.GetText() ?? string.Empty).Trim();
		string text = this.string_2;
		string text2 = this.string_3;
		if (!bool_7 || name.Length == 0 || name == "Type a name for a new profile and press Enter")
		{
			if (text != null || text2 != null)
			{
				this.method_12();
			}
			return;
		}
		if (text != null)
		{
			this.Rename(text, name);
			return;
		}
		if (text2 != null)
		{
			this.Clone(text2, name);
			return;
		}
		this.method_14(name, !Class62.smethod_54().Exists((string string_0) => string.Equals(string_0, name, StringComparison.OrdinalIgnoreCase)));
	}

	// Token: 0x06004312 RID: 17170 RVA: 0x001B1DBC File Offset: 0x001AFFBC
	private void Rename(string string_5, string string_6)
	{
		if (string_6 == string_5)
		{
			this.method_12();
			return;
		}
		if (!string.Equals(string_6, string_5, StringComparison.OrdinalIgnoreCase) && Class62.smethod_58(string_6))
		{
			GClass1233.smethod_4("The name " + string_6 + " is taken by another profile or by scores on this computer.", GStruct88.Orange, 5000, null);
			this.method_11(string_5, null);
			return;
		}
		int num = string.Equals(string_6, string_5, StringComparison.OrdinalIgnoreCase) ? 0 : Class62.smethod_59(string_5);
		this.Close(false);
		GClass1187.smethod_10(new GClass554(string.Concat(new string[]
		{
			"Rename the profile ",
			string_5,
			" to ",
			string_6,
			"?",
			(num > 0) ? string.Concat(new string[]
			{
				"\n",
				num.ToString(),
				" score(s) from osu!'s own scores.db keep the name ",
				string_5,
				" and no longer count toward this profile."
			}) : string.Empty
		}), delegate(object sender, EventArgs e)
		{
			if (Class62.smethod_60(string_5, string_6) < 0)
			{
				GClass1233.smethod_4("The profile could not be renamed now (osu!'s or nekiosu's score files could not be read). Try again in a moment.", GStruct88.OrangeRed, 5000, null);
			}
			else
			{
				GClass1233.smethod_4("Profile renamed to " + string_6 + ".", GStruct88.YellowGreen, 4000, null);
			}
			GClass1187.smethod_10(new Class15(null));
		}, delegate(object sender, EventArgs e)
		{
			GClass1187.smethod_10(new Class15(null));
		}, true));
	}

	// Token: 0x06004313 RID: 17171 RVA: 0x001B1F24 File Offset: 0x001B0124
	private void Clone(string string_5, string string_6)
	{
		if (Class62.smethod_58(string_6))
		{
			GClass1233.smethod_4("The name " + string_6 + " is taken by another profile or by scores on this computer.", GStruct88.Orange, 5000, null);
			this.method_11(null, string_5);
			return;
		}
		if (Class62.smethod_61(string_5, string_6) < 0)
		{
			GClass1233.smethod_4("The profile could not be cloned now (the profile file could not be read).", GStruct88.OrangeRed, 5000, null);
		}
		else
		{
			GClass1233.smethod_4(string.Concat(new string[]
			{
				"New profile ",
				string_6,
				", cloned from ",
				string_5,
				"."
			}), GStruct88.YellowGreen, 4000, null);
		}
		this.method_12();
		this.method_19();
	}

	// Token: 0x06004314 RID: 17172 RVA: 0x0003010E File Offset: 0x0002E30E
	private void method_14(string string_5, bool bool_7)
	{
		Class62.smethod_55(string_5);
		GClass1233.smethod_4((bool_7 ? "New profile: " : "Profile: ") + string_5, GStruct88.YellowGreen, 3000, null);
		this.Close(false);
		GClass1187.smethod_10(new Class13(false));
	}

	// Token: 0x06004315 RID: 17173 RVA: 0x001B1FCC File Offset: 0x001B01CC
	private void method_15()
	{
		foreach (GClass1360 gclass in this.list_2)
		{
			this.gclass560_0.gclass1405_0.Remove(gclass);
			gclass.Dispose();
		}
		this.list_2.Clear();
		string b = GClass1486.gclass1494_23.GetValue() ?? string.Empty;
		int num = 0;
		foreach (string text in Class62.smethod_54())
		{
			if (this.string_4 == null || !string.Equals(text, this.string_4, StringComparison.OrdinalIgnoreCase))
			{
				this.method_16(text, string.Equals(text, b, StringComparison.OrdinalIgnoreCase), (float)(num * 32));
				num++;
			}
		}
		this.gclass560_0.method_16(new GStruct84(460f, (float)(num * 32)));
	}

	// Token: 0x06004316 RID: 17174 RVA: 0x001B20DC File Offset: 0x001B02DC
	private void method_16(string string_5, bool bool_7, float float_3)
	{
		Class62.Class63 @class;
		if (!this.bool_6 || !this.dictionary_0.TryGetValue(string_5, out @class))
		{
			@class = Class62.smethod_37(null, null, string_5);
			if (@class.int_3 == 0)
			{
				this.dictionary_0[string_5] = @class;
			}
		}
		this.method_18(new GClass1367(string_5, 13f, new GStruct84(90f, float_3), 0.95f, true, bool_7 ? new GStruct88(79, 179, 246) : GStruct88.White));
		int? num = (@class.int_0 == 0 || @class.int_3 > 0) ? null : (bool_7 ? Class62.smethod_75(@class.double_0, new Action(this.method_20), null) : Class70.Get(@class.double_0, new Action(this.method_20), Class62.Mode));
		string text = (@class.int_0 == 0) ? "no plays yet" : (((num != null) ? string.Format(GClass1187.numberFormatInfo_0, "#{0:#,0}  ", num.Value) : string.Empty) + string.Format(GClass1187.numberFormatInfo_0, "{0:#,0}pp  {1:0.00}%  {2:#,0} plays", @class.double_0, @class.double_1 * 100.0, @class.int_0));
		this.method_18(new GClass1367(text, 10f, new GStruct84(240f, float_3 + 3f), 0.95f, true, Class15.gstruct88_0));
		if (this.string_4 != null)
		{
			string source = this.string_4;
			this.method_18(Class15.smethod_1("merge here", new GStruct88(byte.MaxValue, 204, 34), new GStruct84(550f, float_3 + 3f), "Move " + source + "'s plays into " + string_5, delegate(object sender, EventArgs e)
			{
				this.Close(false);
				Class15.smethod_0(source, string_5);
			}));
			return;
		}
		GClass1367 gclass = Class15.smethod_1("rename", new GStruct88(byte.MaxValue, 204, 34), new GStruct84(240f, float_3 + 16f), "Give this profile another name", delegate(object sender, EventArgs e)
		{
			this.method_11(string_5, null);
		});
		gclass.genum275_0 = GEnum275.TopLeft;
		this.method_18(gclass);
		GClass1367 gclass2 = Class15.smethod_1("clone", new GStruct88(byte.MaxValue, 204, 34), new GStruct84(290f, float_3 + 16f), "Make a new profile that starts with this one's plays", delegate(object sender, EventArgs e)
		{
			this.method_11(null, string_5);
		});
		gclass2.genum275_0 = GEnum275.TopLeft;
		this.method_18(gclass2);
		GClass1367 gclass3 = Class15.smethod_1("export", new GStruct88(byte.MaxValue, 204, 34), new GStruct84(335f, float_3 + 16f), "Save this profile and its plays to a file", delegate(object sender, EventArgs e)
		{
			this.Close(false);
			GClass539 gclass5 = new GClass539("Export the profile " + string_5 + " with its replays?", true);
			gclass5.method_6("With replays", GClass651.gstruct88_3, delegate(object sender, EventArgs e)
			{
				Class79.smethod_0(string_5, true);
				GClass1187.smethod_10(new Class15(null));
			}, true, false, true);
			gclass5.method_6("Without replays (smaller)", GClass651.gstruct88_3, delegate(object sender, EventArgs e)
			{
				Class79.smethod_0(string_5, false);
				GClass1187.smethod_10(new Class15(null));
			}, true, false, true);
			gclass5.method_6("Cancel", GStruct88.Gray, delegate(object sender, EventArgs e)
			{
				GClass1187.smethod_10(new Class15(null));
			}, true, false, true);
			GClass1187.smethod_10(gclass5);
		});
		gclass3.genum275_0 = GEnum275.TopLeft;
		this.method_18(gclass3);
		GClass1367 gclass4 = Class15.smethod_1("merge", new GStruct88(byte.MaxValue, 204, 34), new GStruct84(385f, float_3 + 16f), "Move this profile's plays into another profile", delegate(object sender, EventArgs e)
		{
			this.method_17(string_5);
		});
		gclass4.genum275_0 = GEnum275.TopLeft;
		this.method_18(gclass4);
		if (bool_7)
		{
			this.method_18(new GClass1367("in use", 10f, new GStruct84(550f, float_3 + 3f), 0.95f, true, new GStruct88(79, 179, 246))
			{
				genum275_0 = GEnum275.TopRight
			});
			return;
		}
		this.method_18(Class15.smethod_1("use", new GStruct88(136, 221, 119), new GStruct84(500f, float_3 + 3f), "Switch to this profile", delegate(object sender, EventArgs e)
		{
			this.method_14(string_5, false);
		}));
		this.method_18(Class15.smethod_1("delete", new GStruct88(byte.MaxValue, 140, 140), new GStruct84(550f, float_3 + 3f), "Delete this profile (its plays can stay)", delegate(object sender, EventArgs e)
		{
			int plays = Class62.smethod_56(string_5);
			this.Close(false);
			if (plays == 0)
			{
				GClass1187.smethod_10(new GClass554("Delete the profile " + string_5 + "?", delegate(object sender, EventArgs e)
				{
					base.method_0(true);
				}, delegate(object sender, EventArgs e)
				{
					GClass1187.smethod_10(new Class15(null));
				}, true));
				return;
			}
			GClass539 gclass5 = new GClass539(string.Concat(new string[]
			{
				"Delete the profile ",
				string_5,
				"?\nIts ",
				plays.ToString(),
				" play(s) and replays can stay: they come back\nwhen a profile named ",
				string_5,
				" is made or imported again."
			}), true);
			gclass5.method_6("Delete, keep the plays", GStruct88.Orange, delegate(object sender, EventArgs e)
			{
				base.method_0(false);
			}, true, false, true);
			gclass5.method_6("Delete with the plays", GStruct88.OrangeRed, delegate(object sender, EventArgs e)
			{
				GClass1187.smethod_10(new GClass554(string.Concat(new string[]
				{
					"Delete ",
					string_5,
					"'s ",
					plays.ToString(),
					" play(s) and their replays?\nThis cannot be undone. Scores that are osu!'s own stay."
				}), delegate(object sender, EventArgs e)
				{
					base.method_0(true);
				}, delegate(object sender, EventArgs e)
				{
					GClass1187.smethod_10(new Class15(null));
				}, true));
			}, true, false, true);
			gclass5.method_6("Cancel", GStruct88.Gray, delegate(object sender, EventArgs e)
			{
				GClass1187.smethod_10(new Class15(null));
			}, true, false, true);
			GClass1187.smethod_10(gclass5);
		}));
	}

	// Token: 0x06004317 RID: 17175 RVA: 0x001B252C File Offset: 0x001B072C
	private void method_17(string string_5)
	{
		if (!Class62.smethod_54().Exists((string string_0) => !string.Equals(string_0, string_5, StringComparison.OrdinalIgnoreCase)))
		{
			GClass1233.smethod_4("There is no other profile to merge " + string_5 + " into.", GStruct88.Orange, 4000, null);
			return;
		}
		this.Close(false);
		GClass1187.smethod_10(new Class15(string_5));
	}

	// Token: 0x06004318 RID: 17176 RVA: 0x001B259C File Offset: 0x001B079C
	private static void smethod_0(string string_5, string string_6)
	{
		int num = Class62.smethod_56(string_5);
		GClass1187.smethod_10(new GClass554(string.Concat(new string[]
		{
			"Merge ",
			string_5,
			" into ",
			string_6,
			"?\n",
			string_5,
			"'s ",
			num.ToString(),
			" play(s), play time and attempts move to ",
			string_6,
			", and ",
			string_5,
			" is removed.\nThis cannot be undone."
		}), delegate(object sender, EventArgs e)
		{
			Class62.Class69 @class = Class62.smethod_62(string_5, string_6);
			if (@class == null)
			{
				GClass1233.smethod_4("The profiles could not be merged now (osu!'s or nekiosu's score files could not be read). Try again in a moment.", GStruct88.OrangeRed, 5000, null);
			}
			else
			{
				string str = string.Concat(new string[]
				{
					"Merged ",
					string_5,
					" into ",
					string_6,
					": ",
					@class.int_0.ToString(),
					" play(s) moved"
				});
				if (@class.int_1 > 0)
				{
					str = str + ", " + @class.int_1.ToString() + " already there";
				}
				if (@class.int_2 > 0)
				{
					str = str + ", " + @class.int_2.ToString() + " shared";
				}
				GClass1233.smethod_4(str + ".", GStruct88.YellowGreen, 5000, null);
			}
			GClass1187.smethod_10(new Class15(null));
		}, delegate(object sender, EventArgs e)
		{
			GClass1187.smethod_10(new Class15(null));
		}, true));
	}

	// Token: 0x06004319 RID: 17177 RVA: 0x001B2680 File Offset: 0x001B0880
	private static GClass1367 smethod_1(string string_5, GStruct88 gstruct88_1, GStruct84 gstruct84_1, string string_6, EventHandler eventHandler_3)
	{
		GClass1367 gclass = new GClass1367(string_5, 10f, gstruct84_1, 0.95f, true, gstruct88_1);
		gclass.genum275_0 = GEnum275.TopRight;
		gclass.bool_1 = true;
		gclass.string_0 = string_6;
		gclass.gclass1413_1 = new GClass1413(GEnum201.Fade, 0.7f, 1f, 0, 100, (GEnum264)0);
		gclass.method_2(eventHandler_3);
		return gclass;
	}

	// Token: 0x0600431A RID: 17178 RVA: 0x0003014D File Offset: 0x0002E34D
	private void method_18(GClass1360 gclass1360_1)
	{
		this.list_2.Add(gclass1360_1);
		this.gclass560_0.gclass1405_0.method_11(gclass1360_1);
	}

	// Token: 0x0600431B RID: 17179 RVA: 0x0003016C File Offset: 0x0002E36C
	public override void Update()
	{
		this.gclass560_0.Update();
		base.Update();
	}

	// Token: 0x0600431C RID: 17180 RVA: 0x0003017F File Offset: 0x0002E37F
	internal override void DrawDialog()
	{
		base.DrawDialog();
		this.gclass560_0.method_20();
	}

	// Token: 0x0600431D RID: 17181 RVA: 0x00030192 File Offset: 0x0002E392
	private void method_19()
	{
		if (!this.bool_5)
		{
			this.method_15();
		}
	}

	// Token: 0x0600431E RID: 17182 RVA: 0x001B26D8 File Offset: 0x001B08D8
	private void method_20()
	{
		if (this.bool_5)
		{
			return;
		}
		this.bool_6 = true;
		try
		{
			this.method_15();
		}
		finally
		{
			this.bool_6 = false;
		}
	}

	// Token: 0x0600431F RID: 17183 RVA: 0x000301A2 File Offset: 0x0002E3A2
	protected override void Dispose(bool bool_7)
	{
		this.bool_5 = true;
		GClass1414 gclass = this.gclass1414_0;
		if (gclass != null)
		{
			gclass.Dispose();
		}
		this.gclass560_0.Dispose();
		base.Dispose(bool_7);
	}

	// Token: 0x0400311F RID: 12575
	private const int int_0 = 32;

	// Token: 0x04003120 RID: 12576
	private const float float_1 = 90f;

	// Token: 0x04003121 RID: 12577
	private const float float_2 = 460f;

	// Token: 0x04003122 RID: 12578
	private const int int_1 = 20;

	// Token: 0x04003123 RID: 12579
	private const string string_1 = "Type a name for a new profile and press Enter";

	// Token: 0x04003124 RID: 12580
	private static readonly GStruct88 gstruct88_0 = new GStruct88(170, 176, 192);

	// Token: 0x04003125 RID: 12581
	private readonly GClass560 gclass560_0;

	// Token: 0x04003126 RID: 12582
	private readonly List<GClass1360> list_2 = new List<GClass1360>();

	// Token: 0x04003127 RID: 12583
	private GClass1414 gclass1414_0;

	// Token: 0x04003128 RID: 12584
	private bool bool_5;

	// Token: 0x04003129 RID: 12585
	private string string_2;

	// Token: 0x0400312A RID: 12586
	private string string_3;

	// Token: 0x0400312B RID: 12587
	private GClass1367 gclass1367_0;

	// Token: 0x0400312C RID: 12588
	private readonly string string_4;

	// Token: 0x0400312D RID: 12589
	private readonly Dictionary<string, Class62.Class63> dictionary_0 = new Dictionary<string, Class62.Class63>(StringComparer.OrdinalIgnoreCase);

	// Token: 0x0400312E RID: 12590
	private bool bool_6;
}
