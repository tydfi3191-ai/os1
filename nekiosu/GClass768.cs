using System;
using System.Collections.Generic;
using System.IO;

// Token: 0x02000596 RID: 1430
public sealed class GClass768 : GClass759
{
	// Token: 0x06002BF3 RID: 11251 RVA: 0x0000A863 File Offset: 0x00008A63
	public override GEnum131 _0005_2005_2000_200A_2003_2005_2004_2004_2005_2003_2000()
	{
		return GEnum131.Design;
	}

	// Token: 0x06002BF4 RID: 11252 RVA: 0x00021771 File Offset: 0x0001F971
	protected override void _000E_2000_2004_2001_2006_2006_2000_2005_2007_2009_2007_2000_2005_200B_200A_2004_2007_2002_2003_2001_2003_2005_200A_2007_200B(GClass1094 gclass1094_0)
	{
		this.method_0();
	}

	// Token: 0x06002BF5 RID: 11253 RVA: 0x0010E130 File Offset: 0x0010C330
	protected void method_0()
	{
		GClass635 gclass635_ = GClass572.gclass572_0.gclass635_0;
		if (gclass635_.gclass629_0 == null)
		{
			this.list_0.Add(new GClass789(-1, (GEnum137)2, GClass1311.smethod_0(GEnum116.AIDesign_NoBackgroundImage), -1, () => GClass572.gclass572_0.gclass635_0.gclass629_0 != null));
		}
		else if (gclass635_.gclass629_0.gclass1360_0 != null)
		{
			int int_ = gclass635_.gclass629_0.gclass1360_0.int_7;
			int int_2 = gclass635_.gclass629_0.gclass1360_0.int_6;
			if (int_ > 2560 || int_2 > 1440)
			{
				this.list_0.Add(new GClass789((GEnum137)1, GClass1311.smethod_0(GEnum116.AIDesign_BackgroundTooLarge)));
			}
		}
		if (gclass635_.list_5.Count > 0)
		{
			foreach (GClass1374 gclass in gclass635_.list_5)
			{
				if (gclass.int_7 > 1280 && gclass.int_6 > 720)
				{
					this.list_0.Add(new GClass789((GEnum137)1, GClass1311.smethod_0(GEnum116.AIDesign_VideoDimensionsTooLargeWidescreen)));
				}
				else if (gclass.int_7 > 1024 && gclass.int_6 > 768)
				{
					this.list_0.Add(new GClass789((GEnum137)1, GClass1311.smethod_0(GEnum116.AIDesign_VideoDimensionsTooLarge)));
				}
			}
		}
		if (!GClass1507.smethod_4().bool_22)
		{
			if (gclass635_.list_1.FindAll((GClass629 gclass629_0) => gclass629_0.int_0 - gclass629_0.int_2 < 100 && gclass629_0.genum119_0 != GEnum119.Sample).Count > 5)
			{
				this.list_0.Add(new GClass789((GEnum137)1, GClass1311.smethod_0(GEnum116.AIDesign_EpilepsyWarning)));
			}
		}
		this.method_1();
	}

	// Token: 0x06002BF6 RID: 11254 RVA: 0x0010E304 File Offset: 0x0010C504
	private void method_1()
	{
		string[] files = Directory.GetFiles(GClass1507.smethod_4().method_42(), "*", SearchOption.AllDirectories);
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>(files.Length);
		foreach (string string_ in files)
		{
			if (GClass605.smethod_23(string_) == (GEnum114)12)
			{
				string text = GClass605.smethod_16(GClass605.smethod_32(string_, GClass1507.smethod_4().method_42()));
				string key = text.ToLower();
				dictionary[key] = true;
				int num = 1;
				string text2 = text;
				if (text2.Contains("@2x"))
				{
					num = 2;
					text2 = text2.Replace("@2x", string.Empty);
				}
				string a = text2.ToLower();
				if (a == "hitcircle" || a == "hitcircleoverlay" || a == "approachcircle" || a == "reversearrow")
				{
					GClass1380 gclass = GClass1422.smethod_1(text, (GEnum199)4, null);
					if (gclass != null && (gclass.method_2() != 128 * num || gclass.method_3() != 128 * num))
					{
						this.method_2(text, 128 * num);
					}
				}
			}
		}
		GClass635 gclass635_ = GClass572.gclass572_0.gclass635_0;
		for (int j = 0; j < gclass635_.list_3.Length; j++)
		{
			for (int k = 0; k < gclass635_.list_3[j].Count; k++)
			{
				string string_2 = gclass635_.list_3[j][k].string_0;
				string text3 = string_2.ToLower();
				if (!dictionary.ContainsKey(text3))
				{
					if (GClass1507.smethod_4().bool_15)
					{
						if (GClass1422.smethod_1(string_2, (GEnum199)5, null) != null)
						{
							goto IL_1F0;
						}
						if (GClass1422.smethod_4(string_2, (GEnum199)5, false) != null)
						{
							goto IL_1F0;
						}
					}
					else
					{
						int num2 = string_2.LastIndexOf('.');
						if (num2 >= 0 && dictionary.ContainsKey(text3.Insert(num2, "0")) && dictionary.ContainsKey(text3.Insert(num2, "1")))
						{
							goto IL_1F0;
						}
					}
					dictionary[text3] = true;
					this.list_0.Add(new GClass789((GEnum137)2, GClass1311.smethod_0(GEnum116.AIDesign_FileMissing) + string_2));
				}
				IL_1F0:;
			}
		}
	}

	// Token: 0x06002BF7 RID: 11255 RVA: 0x00021779 File Offset: 0x0001F979
	private void method_2(string string_0, int int_0)
	{
		this.list_0.Add(new GClass789((GEnum137)2, string.Format(GClass1311.smethod_0(GEnum116.AIDesign_IncorrectDimensions), string_0, int_0)));
	}

	// Token: 0x02000597 RID: 1431
	[Serializable]
	public sealed class GClass799
	{
		// Token: 0x04002033 RID: 8243
		public static readonly GClass768.GClass799 instance = new GClass768.GClass799();

		// Token: 0x04002034 RID: 8244
		public static GDelegate79 _recoveredType244410098;

		// Token: 0x04002035 RID: 8245
		public static Predicate<GClass629> flashingEventPredicate;
	}
}
