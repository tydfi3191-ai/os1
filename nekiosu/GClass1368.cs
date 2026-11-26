using System;
using System.Collections.Generic;

// Token: 0x02000A71 RID: 2673
public sealed class GClass1368 : GClass1367
{
	// Token: 0x06004A1F RID: 18975 RVA: 0x001E06CC File Offset: 0x001DE8CC
	internal GClass1368(string string_4, string string_5, float float_11, GEnum196 genum196_1, GEnum275 genum275_1, GEnum263 genum263_1, GStruct84 gstruct84_11, float float_12, bool bool_25, GStruct88 gstruct88_5, bool bool_26 = true, GEnum199 genum199_1 = (GEnum199)7) : base(null, genum196_1, genum275_1, genum263_1, gstruct84_11, float_12, bool_25, gstruct88_5)
	{
		this.SetText(string_4);
		this.genum199_0 = genum199_1;
		this.gclass1380_0 = null;
		this.string_2 = string_5;
		this.string_3 = string_5 + "-";
		this.float_10 = float_11;
		this.gclass1418_0 = GClass1368.smethod_0(string_5, genum199_1);
		if (bool_26)
		{
			for (int i = 0; i < 10; i++)
			{
				GClass1422.smethod_1(this.string_3 + i.ToString(), genum199_1, this.gclass1418_0);
			}
			GClass1422.smethod_1(this.string_3 + "dot", genum199_1, this.gclass1418_0);
			GClass1422.smethod_1(this.string_3 + "comma", genum199_1, this.gclass1418_0);
			GClass1422.smethod_1(this.string_3 + "percent", genum199_1, this.gclass1418_0);
		}
	}

	// Token: 0x06004A20 RID: 18976 RVA: 0x001E07F0 File Offset: 0x001DE9F0
	private static GClass1418 smethod_0(string string_4, GEnum199 genum199_1)
	{
		if (!GClass1368.dictionary_0.ContainsKey(genum199_1))
		{
			GClass1368.dictionary_0[genum199_1] = new Dictionary<string, GClass1418>();
		}
		Dictionary<string, GClass1418> dictionary = GClass1368.dictionary_0[genum199_1];
		if (dictionary.ContainsKey(string_4))
		{
			return dictionary[string_4];
		}
		return dictionary[string_4] = new GClass1418(512, 512);
	}

	// Token: 0x06004A21 RID: 18977 RVA: 0x00033D62 File Offset: 0x00031F62
	internal override GStruct84 GetTextSize()
	{
		if (this.bool_21)
		{
			this.RegenerateTexture();
		}
		return this.gstruct84_4;
	}

	// Token: 0x06004A22 RID: 18978 RVA: 0x001E0850 File Offset: 0x001DEA50
	public override GEnum273 Update()
	{
		GEnum273 genum = base.Update();
		if (genum != (GEnum273)0)
		{
			return genum;
		}
		if (this.bool_21)
		{
			this.RegenerateTexture();
		}
		return genum;
	}

	// Token: 0x06004A23 RID: 18979 RVA: 0x0000798A File Offset: 0x00005B8A
	internal override GClass1380 GetTexture()
	{
		return null;
	}

	// Token: 0x06004A24 RID: 18980 RVA: 0x0001502D File Offset: 0x0001322D
	internal override void SetTexture(GClass1380 gclass1380_1)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06004A25 RID: 18981 RVA: 0x001E087C File Offset: 0x001DEA7C
	protected override GClass1380 RegenerateTexture()
	{
		this.bool_21 = false;
		this.list_5.Clear();
		this.list_4.Clear();
		float num = 0f;
		float num2 = 0f;
		string text = this.GetText();
		int num3 = (text != null) ? text.Length : 0;
		int i = 0;
		while (i < num3)
		{
			num -= ((this.bool_24 || i == 0) ? 0f : this.float_10);
			float num4 = num;
			char c = text[i];
			bool flag = true;
			GClass1380 gclass;
			if (c <= '/')
			{
				if (c != ' ')
				{
					if (c == '%')
					{
						gclass = GClass1422.smethod_1(this.string_3 + "percent", this.genum199_0, this.gclass1418_0);
						goto IL_26E;
					}
					switch (c)
					{
					case '+':
						gclass = GClass1422.smethod_1(this.string_3 + "hz", this.genum199_0, this.gclass1418_0);
						goto IL_26E;
					case ',':
						gclass = GClass1422.smethod_1(this.string_3 + "comma", this.genum199_0, this.gclass1418_0);
						goto IL_26E;
					case '-':
						goto IL_1FC;
					case '.':
						gclass = GClass1422.smethod_1(this.string_3 + "dot", this.genum199_0, this.gclass1418_0);
						goto IL_26E;
					case '/':
						gclass = GClass1422.smethod_1(this.string_3 + "slash", this.genum199_0, this.gclass1418_0);
						goto IL_26E;
					default:
						goto IL_1FC;
					}
				}
			}
			else if (c <= '=')
			{
				if (c == ':')
				{
					gclass = GClass1422.smethod_1(this.string_3 + "colon", this.genum199_0, this.gclass1418_0);
					goto IL_26E;
				}
				if (c != '=')
				{
					goto IL_1FC;
				}
				gclass = GClass1422.smethod_1(this.string_3 + "ms", this.genum199_0, this.gclass1418_0);
				goto IL_26E;
			}
			else
			{
				if (c == '\\')
				{
					gclass = GClass1422.smethod_1(this.string_3 + "fps", this.genum199_0, this.gclass1418_0);
					goto IL_26E;
				}
				if (c != '')
				{
					goto IL_1FC;
				}
				gclass = GClass1422.smethod_1(this.string_3 + "pp", this.genum199_0, this.gclass1418_0);
				goto IL_26E;
			}
			IL_369:
			i++;
			continue;
			IL_26E:
			if (gclass == null)
			{
				goto IL_369;
			}
			if (c == ' ')
			{
				if (this.int_11 < 0)
				{
					GClass1380 gclass2 = GClass1422.smethod_1(this.string_3 + "5", this.genum199_0, this.gclass1418_0);
					this.int_10 = ((gclass2 != null) ? gclass2.method_2() : 40);
					GClass1380 gclass3 = GClass1422.smethod_1(this.string_3 + "dot", this.genum199_0, this.gclass1418_0);
					this.int_11 = ((gclass3 != null) ? gclass3.method_2() : 40);
				}
				num += (float)this.int_11;
				goto IL_369;
			}
			if (!this.bool_24 || flag)
			{
				num += (float)gclass.method_2();
			}
			if (this.bool_24)
			{
				this.list_4.Add(new GStruct84(num - num4, 0f));
			}
			else
			{
				this.list_4.Add(new GStruct84(num4, 0f));
			}
			this.list_5.Add(gclass);
			if (num2 == 0f)
			{
				num2 = (float)gclass.method_3();
				goto IL_369;
			}
			goto IL_369;
			IL_1FC:
			gclass = GClass1422.smethod_1(this.string_3 + c.ToString(), this.genum199_0, this.gclass1418_0);
			flag = false;
			goto IL_26E;
		}
		if (this.bool_24)
		{
			if (this.int_11 < 0)
			{
				GClass1380 gclass4 = GClass1422.smethod_1(this.string_3 + "5", this.genum199_0, this.gclass1418_0);
				this.int_10 = ((gclass4 != null) ? gclass4.method_2() : 40);
				GClass1380 gclass5 = GClass1422.smethod_1(this.string_3 + "dot", this.genum199_0, this.gclass1418_0);
				this.int_11 = ((gclass5 != null) ? gclass5.method_2() : 40);
			}
			num = 0f;
			for (int j = 0; j < this.list_4.Count; j++)
			{
				float x = this.list_4[j].X;
				if (x == 0f)
				{
					this.list_4[j] = new GStruct84(num + (float)Math.Max(0, (this.int_10 - this.list_5[j].method_2()) / 2), 0f);
					num += (float)this.int_10 - this.float_10;
				}
				else
				{
					this.list_4[j] = new GStruct84(num, 0f);
					num += x - this.float_10;
				}
			}
		}
		float float_ = num;
		this.gstruct84_4 = new GStruct84(float_, num2);
		this.ResetSourceRectangle();
		this.UpdateOriginOffset();
		return null;
	}

	// Token: 0x06004A26 RID: 18982 RVA: 0x001E0D50 File Offset: 0x001DEF50
	public override bool Draw()
	{
		if (!base.Draw())
		{
			return false;
		}
		bool flag = this.float_7 != 0f || this.gstruct84_7.X < 0f || this.gstruct84_7.Y < 0f;
		GStruct84 gstruct84_ = new GStruct84(this.gstruct182_0.X + this.gstruct84_8.X, this.gstruct182_0.Y + this.gstruct84_8.Y);
		float num = base.method_30();
		float num2 = (float)Math.Cos((double)num);
		float num3 = (float)Math.Sin((double)num);
		for (int i = 0; i < this.list_4.Count; i++)
		{
			GClass1380 gclass = this.list_5[i];
			if (i == 0 && gclass.resolutionScale != 1)
			{
				this.gstruct84_7 *= 1f / (float)gclass.resolutionScale;
			}
			if (flag)
			{
				GStruct84 gstruct = new GStruct84(this.list_4[i].X * this.float_6 - this.gstruct84_8.X, -this.gstruct84_8.Y);
				gstruct.X *= ((this.gstruct84_7.X < 0f) ? -1f : 1f);
				gstruct.Y *= ((this.gstruct84_7.Y < 0f) ? -1f : 1f);
				this.gstruct84_3 = gstruct84_ + new GStruct84(gstruct.X * num2 - gstruct.Y * num3, gstruct.X * num3 + gstruct.Y * num2);
				GClass1419 gpuTexture = gclass.gpuTexture;
				if (gpuTexture != null)
				{
					gpuTexture.Draw(this.gstruct84_3, GStruct84.Zero, this.gstruct88_1, this.gstruct84_7, num, null, GClass1405.gclass1405_0.method_28());
				}
			}
			else
			{
				this.gstruct84_3 = new GStruct84(this.list_4[i].X * this.float_6 + this.gstruct182_0.X, this.gstruct182_0.Y);
				GClass1419 gpuTexture2 = gclass.gpuTexture;
				if (gpuTexture2 != null)
				{
					gpuTexture2.Draw(this.gstruct84_3, GStruct84.Zero, this.gstruct88_1, this.gstruct84_7, this.float_1, null, GClass1405.gclass1405_0.method_28());
				}
			}
		}
		return true;
	}

	// Token: 0x06004A27 RID: 18983 RVA: 0x001E0FD4 File Offset: 0x001DF1D4
	internal override void ResetSourceRectangle()
	{
		this.int_3 = (this.int_7 = (int)Math.Round((double)this.gstruct84_4.X));
		this.int_2 = (this.int_6 = (int)Math.Round((double)this.gstruct84_4.Y));
		this.int_5 = 0;
		this.int_4 = 0;
	}

	// Token: 0x04003732 RID: 14130
	private static Dictionary<GEnum199, Dictionary<string, GClass1418>> dictionary_0 = new Dictionary<GEnum199, Dictionary<string, GClass1418>>();

	// Token: 0x04003733 RID: 14131
	internal List<GStruct84> list_4 = new List<GStruct84>();

	// Token: 0x04003734 RID: 14132
	internal List<GClass1380> list_5 = new List<GClass1380>();

	// Token: 0x04003735 RID: 14133
	internal bool bool_24;

	// Token: 0x04003736 RID: 14134
	internal string string_2 = "default";

	// Token: 0x04003737 RID: 14135
	internal string string_3;

	// Token: 0x04003738 RID: 14136
	private GEnum199 genum199_0;

	// Token: 0x04003739 RID: 14137
	internal float float_10;

	// Token: 0x0400373A RID: 14138
	private GClass1418 gclass1418_0;

	// Token: 0x0400373B RID: 14139
	private int int_10 = -1;

	// Token: 0x0400373C RID: 14140
	private int int_11 = -1;
}
