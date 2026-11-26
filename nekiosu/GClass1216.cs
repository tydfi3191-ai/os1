using System;
using System.Collections.Generic;

// Token: 0x020008C9 RID: 2249
public sealed class GClass1216 : GClass1208
{
	// Token: 0x06004088 RID: 16520 RVA: 0x001A1804 File Offset: 0x0019FA04
	public GClass1216()
	{
		GClass1360 gclass = new GClass1360(null, GStruct84.Zero, (GEnum199)7, GEnum275.Centre, (GEnum196)6);
		gclass.bool_1 = true;
		gclass.method_2(new EventHandler(this.method_20));
		this.gclass1405_0.method_11(gclass);
		this.method_19();
		base.method_2(new GStruct84(244f, this.float_2));
		GClass651.smethod_1(new GDelegate130(this.method_17));
	}

	// Token: 0x06004089 RID: 16521 RVA: 0x0002E1DD File Offset: 0x0002C3DD
	public override void Dispose()
	{
		GClass651.smethod_2(new GDelegate130(this.method_17));
		base.Dispose();
	}

	// Token: 0x0600408A RID: 16522 RVA: 0x0002E1F6 File Offset: 0x0002C3F6
	private void method_17()
	{
		this.method_19();
	}

	// Token: 0x0600408B RID: 16523 RVA: 0x0002E1FE File Offset: 0x0002C3FE
	private void method_18()
	{
		this.int_0 = (this.int_0 + 1) % this.string_0.Length;
		this.method_19();
	}

	// Token: 0x0600408C RID: 16524 RVA: 0x001A1958 File Offset: 0x0019FB58
	private void method_19()
	{
		foreach (GClass1360 gclass in this.list_1)
		{
			gclass.method_15(100, (GEnum264)0, 0);
			gclass.bool_0 = false;
		}
		this.list_1.Clear();
		int num = this.string_0[this.int_0].Length;
		for (int i = 0; i < num; i++)
		{
			GClass1216.GClass1228 rowScale = new GClass1216.GClass1228();
			rowScale.float_0 = 1f;
			List<GClass1360> list = new List<GClass1360>();
			float num2 = 0f;
			foreach (string text in this.string_0[this.int_0][i].Split(new char[]
			{
				'|'
			}))
			{
				GStruct88 white = GStruct88.White;
				string text2 = text;
				if (text2.IndexOf('(') > 0)
				{
					int num3 = text2.IndexOf('(');
					text2 = text2.Remove(num3);
					string[] array2 = text.Substring(num3 + 1).TrimEnd(new char[]
					{
						')'
					}).Split(new char[]
					{
						','
					});
					white = new GStruct88(byte.Parse(array2[0]), byte.Parse(array2[1]), byte.Parse(array2[2]));
				}
				text2 = text2.Replace("{default}", GClass651.gclass646_0.FontHitCircle);
				text2 = text2.Replace("{score}", GClass651.gclass646_0.FontScore);
				GClass1360 gclass2 = new GClass1360(text2, new GStruct84((float)((i + 1) * 244 / (num + 1)), this.float_2 / 2f), (GEnum199)3, GEnum275.Centre, (GEnum196)6);
				float num4 = num2;
				num2 = num4 + 1f;
				gclass2.float_0 = num4 / 100f;
				gclass2.gstruct88_0 = white;
				GClass1360 gclass3 = gclass2;
				rowScale.float_0 = Math.Min(rowScale.float_0, Math.Min((float)(244 / (num + 1)) / ((float)gclass3.int_3 / 1.6f), this.float_2 / ((float)gclass3.int_2 / 1.6f)));
				list.Add(gclass3);
				gclass3.method_14(50);
			}
			list.ForEach(delegate(GClass1360 gclass1360_0)
			{
				gclass1360_0.float_2 = rowScale.float_0;
			});
			this.list_1.AddRange(list);
			this.gclass1405_0.method_13<GClass1360>(list);
		}
	}

	// Token: 0x0600408D RID: 16525 RVA: 0x0002E21D File Offset: 0x0002C41D
	private void method_20(object sender, EventArgs e)
	{
		this.method_18();
	}

	// Token: 0x04002F32 RID: 12082
	private float float_2 = 80f;

	// Token: 0x04002F33 RID: 12083
	private List<GClass1360> list_1 = new List<GClass1360>();

	// Token: 0x04002F34 RID: 12084
	private int int_0;

	// Token: 0x04002F35 RID: 12085
	private string[][] string_0 = new string[][]
	{
		new string[]
		{
			"hitcircle(0,78,155)|hitcircleoverlay|{default}-1",
			"hit50",
			"hit100",
			"hit300"
		},
		new string[]
		{
			"hit0",
			"hit100k",
			"hit300g"
		},
		new string[]
		{
			"{default}-0",
			"{default}-1",
			"{default}-2",
			"{default}-3",
			"{default}-4",
			"{default}-5"
		},
		new string[]
		{
			"{score}-0",
			"{score}-1",
			"{score}-2",
			"{score}-3",
			"{score}-4",
			"{score}-5"
		}
	};

	// Token: 0x020008CA RID: 2250
	public sealed class GClass1228
	{
		// Token: 0x04002F36 RID: 12086
		public float float_0;
	}
}
