using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

// Token: 0x02000B2C RID: 2860
public sealed class GClass1472
{
	// Token: 0x06004F27 RID: 20263 RVA: 0x001FB1A0 File Offset: 0x001F93A0
	public GClass1472()
	{
		GClass1486.gclass1491_73.SubscribeChanged(new EventHandler(this.method_9));
		this.Reset();
		if (!GClass1187.bool_6)
		{
			this.method_1();
		}
	}

	// Token: 0x06004F28 RID: 20264 RVA: 0x001FB218 File Offset: 0x001F9418
	internal void method_0(GDelegate130 gdelegate130_2)
	{
		GDelegate130 gdelegate = this.gdelegate130_0;
		GDelegate130 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate130 value = (GDelegate130)Delegate.Combine(gdelegate2, gdelegate130_2);
			gdelegate = Interlocked.CompareExchange<GDelegate130>(ref this.gdelegate130_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06004F29 RID: 20265 RVA: 0x00006E54 File Offset: 0x00005054
	public void method_1()
	{
	}

	// Token: 0x06004F2A RID: 20266 RVA: 0x001FB250 File Offset: 0x001F9450
	internal void Reset()
	{
		this.double_1 = 99.0;
		this.double_2 = 250.0;
		this.int_0 = 0;
		this.double_3 = 0.0;
		this.double_0 = 0.0;
	}

	// Token: 0x06004F2B RID: 20267 RVA: 0x0003728A File Offset: 0x0003548A
	internal double method_2()
	{
		return (double)(GClass1187.smethod_34() ? 1000 : 30);
	}

	// Token: 0x06004F2C RID: 20268 RVA: 0x001FB2A0 File Offset: 0x001F94A0
	internal void method_3()
	{
		double num = Math.Pow(0.05, GClass1187.double_8 / 1000.0);
		this.int_0++;
		this.double_2 -= GClass1187.double_8;
		this.double_3 += GClass1187.double_8;
		if (this.double_2 <= 0.0)
		{
			this.double_2 += 250.0;
			this.double_0 = (double)((this.int_0 != 0) ? ((int)Math.Ceiling(Math.Min((double)((float)this.int_0 * 1000f) / this.double_3, GClass1187.smethod_19()))) : 0);
			this.int_0 = 0;
			this.double_3 = (double)0f;
		}
		if (GClass1187.double_8 > this.method_2())
		{
			this.method_4();
		}
		GDelegate130 gdelegate = this.gdelegate130_1;
		if (gdelegate != null)
		{
			gdelegate();
		}
		this.double_1 = num * this.double_1 + (1.0 - num) * GClass1187.double_8;
		this.dictionary_0.Clear();
		this.stack_0.Clear();
		this.dictionary_1.Clear();
		this.stackTrace_0 = null;
		this.method_7();
	}

	// Token: 0x06004F2D RID: 20269 RVA: 0x001FB3E0 File Offset: 0x001F95E0
	internal void method_4()
	{
		StackTrace stackTrace = this.stackTrace_0;
		this.gclass1479_0.method_3(string.Empty, (GEnum245)1);
		this.gclass1479_0.method_3(string.Format("---------- Slow Frame Detected at {0}s in {1} ----------", (GClass1187.int_2 / 1000).ToString("#0.00", GClass1187.numberFormatInfo_0), GClass1187.genum113_1), (GEnum245)1);
		string text = "Statuses: ";
		if (GClass1187.gclass1187_0.method_1())
		{
			text += "[Active] ";
		}
		if (GClass1328.smethod_0())
		{
			text += "[Replay] ";
		}
		if (GClass567.bool_7)
		{
			text += "[Playing] ";
		}
		if (GClass1187.smethod_34())
		{
			text += "[CanRunSlow] ";
		}
		if (GClass1187.smethod_70() > 30000)
		{
			text += "[Idle] ";
		}
		if (GClass1187.smethod_84())
		{
			text += "[Tray] ";
		}
		if (GClass1187.double_8 > Math.Min(20.0, this.double_1 * 8.0))
		{
			text += "[Severe] ";
		}
		this.gclass1479_0.method_3(text.Trim(), (GEnum245)1);
		this.gclass1479_0.method_3(string.Empty, (GEnum245)1);
		this.gclass1479_0.method_3("Game      " + GClass1187.int_2.ToString("#,0", GClass1187.numberFormatInfo_0).PadLeft(6), (GEnum245)1);
		this.gclass1479_0.method_3("Mode      " + GClass1187.double_6.ToString("#,0", GClass1187.numberFormatInfo_0).PadLeft(6), (GEnum245)1);
		this.gclass1479_0.method_3("Audio     " + GClass1519.int_4.ToString("#,0", GClass1187.numberFormatInfo_0).PadLeft(6), (GEnum245)1);
		this.gclass1479_0.method_3(string.Empty, (GEnum245)1);
		foreach (KeyValuePair<GEnum205, double> keyValuePair in this.dictionary_0)
		{
			if (keyValuePair.Value > 5E-324)
			{
				this.gclass1479_0.method_3(keyValuePair.Key.ToString().PadRight(16) + keyValuePair.Value.ToString("#0.00", GClass1187.numberFormatInfo_0).PadLeft(6), (GEnum245)1);
			}
		}
		this.gclass1479_0.method_3(string.Empty, (GEnum245)1);
		this.gclass1479_0.method_3("This Frame " + GClass1187.double_8.ToString("#0.00", GClass1187.numberFormatInfo_0).PadLeft(6), (GEnum245)1);
		this.gclass1479_0.method_3("Avg. Frame " + this.double_1.ToString("#0.00", GClass1187.numberFormatInfo_0).PadLeft(6), (GEnum245)1);
		this.gclass1479_0.method_3("Curr FPS   " + this.double_0.ToString("##.##", GClass1187.numberFormatInfo_0).PadLeft(6), (GEnum245)1);
		this.gclass1479_0.method_3(string.Empty, (GEnum245)1);
		foreach (KeyValuePair<GEnum276, int> keyValuePair2 in this.dictionary_1)
		{
			if ((double)keyValuePair2.Value > 5E-324)
			{
				this.gclass1479_0.method_3(keyValuePair2.Key.ToString().PadRight(16) + keyValuePair2.Value.ToString("#,0", GClass1187.numberFormatInfo_0).PadLeft(6), (GEnum245)1);
			}
		}
		this.gclass1479_0.method_3(string.Empty, (GEnum245)1);
		if (stackTrace != null)
		{
			this.gclass1479_0.method_3("Call stack follows:", (GEnum245)1);
			this.gclass1479_0.method_3(string.Empty, (GEnum245)1);
			foreach (StackFrame stackFrame in stackTrace.GetFrames())
			{
				this.gclass1479_0.method_3(string.Format("- {0} @ {1}", stackFrame.GetMethod(), stackFrame.GetNativeOffset()), (GEnum245)1);
			}
		}
		else
		{
			this.gclass1479_0.method_3("Call stack was not recorded.", (GEnum245)1);
		}
		GDelegate130 gdelegate = this.gdelegate130_0;
		if (gdelegate == null)
		{
			return;
		}
		gdelegate();
	}

	// Token: 0x06004F2E RID: 20270 RVA: 0x001FB84C File Offset: 0x001F9A4C
	internal void method_5(GEnum276 genum276_0)
	{
		GClass1472.GClass1473 gclass = new GClass1472.GClass1473();
		gclass.gclass1472_0 = this;
		gclass.genum276_0 = genum276_0;
		GClass1187.gclass621_0.Schedule(new GDelegate130(gclass.method_0), false);
	}

	// Token: 0x06004F2F RID: 20271 RVA: 0x001FB888 File Offset: 0x001F9A88
	internal void method_6(GEnum205 genum205_0)
	{
		if (!this.stopwatch_0.IsRunning)
		{
			this.stopwatch_0.Start();
		}
		if (this.stack_0.Count > 0)
		{
			GEnum205 genum = this.stack_0.Peek();
			if (!this.dictionary_0.ContainsKey(genum))
			{
				this.dictionary_0[genum] = 0.0;
			}
			Dictionary<GEnum205, double> dictionary = this.dictionary_0;
			GEnum205 key = genum;
			dictionary[key] += this.method_7();
		}
		this.stack_0.Push(genum205_0);
	}

	// Token: 0x06004F30 RID: 20272 RVA: 0x001FB914 File Offset: 0x001F9B14
	private double method_7()
	{
		double num = this.double_4;
		this.double_4 = this.stopwatch_0.GetElapsedMilliseconds();
		return this.double_4 - num;
	}

	// Token: 0x06004F31 RID: 20273 RVA: 0x001FB944 File Offset: 0x001F9B44
	internal void method_8(GEnum205 genum205_0)
	{
		if (this.stack_0.Count != 0)
		{
			if (this.stack_0.Peek() == genum205_0)
			{
				this.stack_0.Pop();
				if (!this.dictionary_0.ContainsKey(genum205_0))
				{
					this.dictionary_0[genum205_0] = 0.0;
				}
				Dictionary<GEnum205, double> dictionary = this.dictionary_0;
				dictionary[genum205_0] += this.method_7();
				return;
			}
		}
		this.method_3();
	}

	// Token: 0x06004F32 RID: 20274 RVA: 0x0003729D File Offset: 0x0003549D
	private void method_9(object sender, EventArgs e)
	{
		this.Reset();
	}

	// Token: 0x04003B2A RID: 15146
	private GDelegate130 gdelegate130_0;

	// Token: 0x04003B2B RID: 15147
	private GDelegate130 gdelegate130_1;

	// Token: 0x04003B2C RID: 15148
	internal Stopwatch stopwatch_0 = new Stopwatch();

	// Token: 0x04003B2D RID: 15149
	internal Dictionary<GEnum205, double> dictionary_0 = new Dictionary<GEnum205, double>();

	// Token: 0x04003B2E RID: 15150
	internal Stack<GEnum205> stack_0 = new Stack<GEnum205>();

	// Token: 0x04003B2F RID: 15151
	internal Dictionary<GEnum276, int> dictionary_1 = new Dictionary<GEnum276, int>();

	// Token: 0x04003B30 RID: 15152
	internal double double_0;

	// Token: 0x04003B31 RID: 15153
	internal double double_1;

	// Token: 0x04003B32 RID: 15154
	private double double_2;

	// Token: 0x04003B33 RID: 15155
	private double double_3;

	// Token: 0x04003B34 RID: 15156
	private int int_0;

	// Token: 0x04003B35 RID: 15157
	private double double_4;

	// Token: 0x04003B36 RID: 15158
	private GClass1479 gclass1479_0 = GClass1479.smethod_6(GEnum206.Performance, true);

	// Token: 0x04003B37 RID: 15159
	private StackTrace stackTrace_0;

	// Token: 0x02000B2D RID: 2861
	public sealed class GClass1473
	{
		// Token: 0x06004F33 RID: 20275 RVA: 0x001FB9C4 File Offset: 0x001F9BC4
		internal void method_0()
		{
			if (!this.gclass1472_0.dictionary_1.ContainsKey(this.genum276_0))
			{
				this.gclass1472_0.dictionary_1[this.genum276_0] = 1;
				return;
			}
			Dictionary<GEnum276, int> dictionary_ = this.gclass1472_0.dictionary_1;
			GEnum276 key = this.genum276_0;
			int num = dictionary_[key];
			dictionary_[key] = num + 1;
		}

		// Token: 0x04003B38 RID: 15160
		public GClass1472 gclass1472_0;

		// Token: 0x04003B39 RID: 15161
		public GEnum276 genum276_0;
	}
}
