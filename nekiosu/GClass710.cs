using System;
using System.Collections.Generic;
using System.Globalization;

// Token: 0x020004EC RID: 1260
[Attribute2]
public sealed class GClass710
{
	// Token: 0x0600268B RID: 9867 RVA: 0x000DE1B8 File Offset: 0x000DC3B8
	public GClass710(GClass567 gclass567_1, GClass1405 gclass1405_0)
	{
		this.gclass567_0 = gclass567_1;
		this.gstruct84_0 = GClass710.smethod_0();
		this.Box(GStruct84.Zero, new GStruct84(164f, 84f), 0.9f, new GStruct88(18, 18, 24, 220));
		this.gclass1360_0 = this.Box(GStruct84.Zero, new GStruct84(164f, 13f), 0.905f, new GStruct88(58, 62, 84, 240));
		this.gclass1360_0.bool_1 = true;
		this.gclass1360_0.string_0 = "Drag to move";
		this.Text("Replay controls", 10f, new GStruct84(5f, 6.5f), GStruct88.White);
		string[] array = new string[]
		{
			"<<",
			"<",
			"|<",
			"||",
			">|",
			">",
			">>"
		};
		string[] array2 = new string[]
		{
			"Seek back 10 seconds",
			"Seek back 1 second",
			"Step back one frame (,)",
			"Pause or play (Space)",
			"Step forward one frame (.)",
			"Seek forward 1 second",
			"Seek forward 10 seconds"
		};
		EventHandler[] array3 = new EventHandler[]
		{
			delegate(object sender, EventArgs e)
			{
				this.gclass567_0.method_113(-10.0);
			},
			delegate(object sender, EventArgs e)
			{
				this.gclass567_0.method_113(-1.0);
			},
			delegate(object sender, EventArgs e)
			{
				this.gclass567_0.method_115(-1);
			},
			delegate(object sender, EventArgs e)
			{
				this.gclass567_0.method_109();
			},
			delegate(object sender, EventArgs e)
			{
				this.gclass567_0.method_115(1);
			},
			delegate(object sender, EventArgs e)
			{
				this.gclass567_0.method_113(1.0);
			},
			delegate(object sender, EventArgs e)
			{
				this.gclass567_0.method_113(10.0);
			}
		};
		for (int i = 0; i < array.Length; i++)
		{
			GClass1349 gclass = new GClass1349(array[i], this.gstruct84_0 + new GStruct84(5f + (float)i * 22.2f, 19f), new GStruct84(20.5f, 17f), 0.92f, (i == 3) ? GStruct88.YellowGreen : new GStruct88(92, 132, 190), array3[i], true, false, null, true);
			gclass.method_5(array2[i]);
			this.list_0.AddRange(gclass.list_0);
			if (i == 3)
			{
				this.gclass1349_0 = gclass;
			}
		}
		this.Text("Speed", 11f, new GStruct84(5f, 50f), GStruct88.White);
		this.gclass1401_0 = new GClass1401(null, 0.1, 2.0, 1.0, this.gstruct84_0 + new GStruct84(43f, 50f), 74);
		this.gclass1401_0.gdelegate116_0 = delegate(bool bool_5)
		{
			this.gclass567_0.method_110(this.gclass1401_0.double_1);
		};
		this.list_0.AddRange(this.gclass1401_0.list_0);
		this.gclass1367_0 = this.Text("1.00x", 11f, new GStruct84(127f, 50f), GStruct88.White);
		this.gclass1367_1 = this.Text(string.Empty, 11f, new GStruct84(5f, 65f), GStruct88.White);
		this.gclass1360_1 = this.Box(new GStruct84(5f, 72f), new GStruct84(154f, 6f), 0.91f, new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 60));
		this.gclass1360_1.string_0 = "Click or drag to jump to a point in the replay";
		this.gclass1360_1.bool_1 = true;
		this.gclass1360_2 = this.Box(new GStruct84(5f, 72f), new GStruct84(0f, 6f), 0.915f, new GStruct88(120, 190, byte.MaxValue));
		gclass1405_0.method_13<GClass1360>(this.list_0);
	}

	// Token: 0x0600268C RID: 9868 RVA: 0x000DE5BC File Offset: 0x000DC7BC
	private GClass1360 Box(GStruct84 gstruct84_2, GStruct84 gstruct84_3, float float_5, GStruct88 gstruct88_0)
	{
		GClass1360 gclass = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, this.gstruct84_0 + gstruct84_2, float_5, true, gstruct88_0, null);
		gclass.float_2 = 1.6f;
		gclass.gstruct84_2 = gstruct84_3;
		this.list_0.Add(gclass);
		return gclass;
	}

	// Token: 0x0600268D RID: 9869 RVA: 0x000DE608 File Offset: 0x000DC808
	private GClass1367 Text(string string_0, float float_5, GStruct84 gstruct84_2, GStruct88 gstruct88_0)
	{
		GClass1367 gclass = new GClass1367(string_0, float_5, this.gstruct84_0 + gstruct84_2, 0.92f, true, gstruct88_0);
		gclass.genum275_0 = GEnum275.CentreLeft;
		this.list_0.Add(gclass);
		return gclass;
	}

	// Token: 0x0600268E RID: 9870 RVA: 0x000DE648 File Offset: 0x000DC848
	private static GStruct84 smethod_0()
	{
		string[] array = (GClass1486.gclass1494_7.GetValue() ?? string.Empty).Split(new char[]
		{
			','
		});
		float num;
		float num2;
		if (array.Length == 2 && float.TryParse(array[0], NumberStyles.Float, GClass1187.numberFormatInfo_0, out num) && float.TryParse(array[1], NumberStyles.Float, GClass1187.numberFormatInfo_0, out num2))
		{
			return GClass710.smethod_1(new GStruct84(num, num2));
		}
		return GClass710.smethod_1(new GStruct84((float)GClass1187.gclass1433_0.method_0() - 164f - 8f, 215f));
	}

	// Token: 0x0600268F RID: 9871 RVA: 0x000DE6E0 File Offset: 0x000DC8E0
	private static GStruct84 smethod_1(GStruct84 gstruct84_2)
	{
		float val = Math.Max(0f, (float)GClass1187.gclass1433_0.method_0() - 164f);
		return new GStruct84(Math.Max(0f, Math.Min(val, gstruct84_2.X)), Math.Max(0f, Math.Min(396f, gstruct84_2.Y)));
	}

	// Token: 0x06002690 RID: 9872 RVA: 0x000DE740 File Offset: 0x000DC940
	private void method_0(GStruct84 gstruct84_2)
	{
		gstruct84_2 = GClass710.smethod_1(gstruct84_2);
		GStruct84 gstruct = gstruct84_2 - this.gstruct84_0;
		if (gstruct == GStruct84.Zero)
		{
			return;
		}
		this.gstruct84_0 = gstruct84_2;
		foreach (GClass1360 gclass in this.list_0)
		{
			gclass.list_0.RemoveAll((GClass1413 gclass1413_0) => gclass1413_0.genum201_0 == GEnum201.Movement);
			gclass.gstruct84_1 += gstruct;
			gclass.gstruct84_0 += gstruct;
		}
		this.gclass1401_0.method_21(this.gclass1401_0.double_3, this.gclass1401_0.double_2, this.gclass1401_0.double_1);
	}

	// Token: 0x06002691 RID: 9873 RVA: 0x000DE830 File Offset: 0x000DCA30
	public void method_1()
	{
		if (this.gclass567_0.IsReplayViewerPaused != this.bool_4)
		{
			this.bool_4 = this.gclass567_0.IsReplayViewerPaused;
			this.gclass1349_0.gclass1367_0.SetText(this.bool_4 ? ">" : "||");
		}
		this.gclass1367_0.SetText(this.gclass567_0.ReplayUserRate.ToString("0.00", GClass1187.numberFormatInfo_0) + "x");
		int num = Math.Max(1, this.gclass567_0.ReplayEndTime);
		int num2 = Math.Max(0, Math.Min(num, GClass1519.int_4));
		GStruct84 gstruct = GClass1340.smethod_20();
		bool flag = GClass1340.smethod_1() == GEnum103.Pressed;
		GStruct182 gstruct182_ = this.gclass1360_1.gstruct182_0;
		gstruct182_.Y -= gstruct182_.Height;
		gstruct182_.Height *= 3f;
		float num3 = (gstruct182_.Width > 0f) ? Math.Max(0f, Math.Min(1f, (gstruct.X - gstruct182_.X) / gstruct182_.Width)) : 0f;
		if (flag && !this.bool_0)
		{
			this.bool_1 = this.gclass1401_0.method_24();
			this.bool_2 = (!this.bool_1 && gstruct182_.method_5(gstruct));
			this.bool_3 = (!this.bool_1 && !this.bool_2 && this.gclass1360_0.gstruct182_0.method_5(gstruct));
			this.gstruct84_1 = gstruct;
		}
		if (this.bool_3 && flag)
		{
			this.method_0(this.gstruct84_0 + (gstruct - this.gstruct84_1) * GClass1187.gclass1433_0.method_7());
			this.gstruct84_1 = gstruct;
		}
		if (this.bool_1 && flag)
		{
			this.gclass1401_0.method_26();
		}
		if (!flag)
		{
			if (this.bool_2)
			{
				this.gclass567_0.method_114((int)(num3 * (float)num));
			}
			if (this.bool_3)
			{
				GClass1486.gclass1494_7.SetValue(this.gstruct84_0.X.ToString("0", GClass1187.numberFormatInfo_0) + "," + this.gstruct84_0.Y.ToString("0", GClass1187.numberFormatInfo_0));
			}
			this.bool_1 = false;
			this.bool_2 = false;
			this.bool_3 = false;
		}
		float num4 = this.bool_2 ? num3 : ((float)num2 / (float)num);
		this.gclass1360_2.gstruct84_2.X = 154f * num4;
		this.gclass1367_1.SetText(GClass710.smethod_2((int)(num4 * (float)num)) + " / " + GClass710.smethod_2(num));
		this.bool_0 = flag;
	}

	// Token: 0x06002692 RID: 9874 RVA: 0x000DE11C File Offset: 0x000DC31C
	private static string smethod_2(int int_0)
	{
		int num = Math.Max(0, int_0) / 1000;
		return (num / 60).ToString() + ":" + (num % 60).ToString("00");
	}

	// Token: 0x04001B90 RID: 7056
	private const float float_0 = 164f;

	// Token: 0x04001B91 RID: 7057
	private const float float_1 = 84f;

	// Token: 0x04001B92 RID: 7058
	private const float float_2 = 13f;

	// Token: 0x04001B93 RID: 7059
	private const float float_3 = 5f;

	// Token: 0x04001B94 RID: 7060
	private const float float_4 = 154f;

	// Token: 0x04001B95 RID: 7061
	private readonly GClass567 gclass567_0;

	// Token: 0x04001B96 RID: 7062
	private readonly List<GClass1360> list_0 = new List<GClass1360>();

	// Token: 0x04001B97 RID: 7063
	private readonly GClass1360 gclass1360_0;

	// Token: 0x04001B98 RID: 7064
	private readonly GClass1349 gclass1349_0;

	// Token: 0x04001B99 RID: 7065
	private readonly GClass1401 gclass1401_0;

	// Token: 0x04001B9A RID: 7066
	private readonly GClass1367 gclass1367_0;

	// Token: 0x04001B9B RID: 7067
	private readonly GClass1367 gclass1367_1;

	// Token: 0x04001B9C RID: 7068
	private readonly GClass1360 gclass1360_1;

	// Token: 0x04001B9D RID: 7069
	private readonly GClass1360 gclass1360_2;

	// Token: 0x04001B9E RID: 7070
	private GStruct84 gstruct84_0;

	// Token: 0x04001B9F RID: 7071
	private bool bool_0;

	// Token: 0x04001BA0 RID: 7072
	private bool bool_1;

	// Token: 0x04001BA1 RID: 7073
	private bool bool_2;

	// Token: 0x04001BA2 RID: 7074
	private bool bool_3;

	// Token: 0x04001BA3 RID: 7075
	private GStruct84 gstruct84_1;

	// Token: 0x04001BA4 RID: 7076
	private bool bool_4;
}
