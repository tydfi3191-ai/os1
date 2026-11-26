using System;
using System.Threading;

// Token: 0x020008A7 RID: 2215
public sealed class GClass580 : GClass562
{
	// Token: 0x06003F59 RID: 16217 RVA: 0x0019A940 File Offset: 0x00198B40
	internal GClass580(GClass1493 gclass1493_1, string string_0, GStruct84 gstruct84_0, GStruct84 gstruct84_1, float float_3, bool bool_2, EventHandler eventHandler_3, EventHandler eventHandler_4) : base(GClass1187.gclass1187_0)
	{
		this.method_8(false);
		this.gclass1493_0 = gclass1493_1;
		gclass1493_1.SubscribeChanged(eventHandler_4);
		this.method_1(eventHandler_3);
		this.method_2(eventHandler_4);
		this.float_1 = float_3;
		this.gclass1360_0 = new GClass1360(GClass1422.smethod_1("volume-circle-bg", (GEnum199)1, null), (GEnum196)14, GEnum275.Centre, (GEnum263)0, gstruct84_0, 0.968f, true, this.gstruct88_1, null);
		this.gclass1360_0.bool_1 = true;
		this.gclass1360_0.method_34(new EventHandler(this.method_5));
		this.gclass1360_0.method_2(new EventHandler(this.method_3));
		this.gclass1405_0.method_11(this.gclass1360_0);
		this.gclass1360_1 = new GClass1360(GClass1422.smethod_1("volume-circle-bg-max", (GEnum199)1, null), (GEnum196)14, GEnum275.Centre, (GEnum263)0, gstruct84_0, 0.97f, true, GStruct88.TransparentWhite, null);
		this.gclass1405_0.method_11(this.gclass1360_1);
		GClass1405 gclass = this.gclass1405_0;
		GClass1359 gclass2 = new GClass1359(true)
		{
			float_4 = 50f,
			float_5 = 8f,
			float_0 = 0.971f
		};
		GClass1359 gclass1357_ = gclass2;
		this.gclass1359_0 = gclass2;
		gclass.method_11(gclass1357_);
		this.gclass1367_0 = new GClass1367(string.Empty, 14f, gstruct84_0, 0.991f, true, GStruct88.White)
		{
			genum196_0 = (GEnum196)14,
			genum275_0 = GEnum275.Centre
		};
		this.gclass1405_1.method_11(this.gclass1367_0);
		GClass1367 gclass1357_2 = new GClass1367(string_0, 12f, new GStruct84(gstruct84_0.X + 36f * float_3, gstruct84_0.Y) - gstruct84_1, 0.991f, true, GStruct88.White)
		{
			genum196_0 = (GEnum196)14,
			genum275_0 = GEnum275.CentreRight
		};
		this.gclass1405_2.method_11(gclass1357_2);
		this.gclass1405_1.list_2.ForEach(new Action<GClass1357>(GClass580.GClass1203.volumeBarCallbacks.method_0));
		this.gclass1405_0.list_2.ForEach(new Action<GClass1357>(GClass580.GClass1203.volumeBarCallbacks.method_1));
		this.gclass1405_2.list_2.ForEach(delegate(GClass1357 gclass1357_0)
		{
			gclass1357_0.float_3 = 0f;
		});
		this.method_0(bool_2);
	}

	// Token: 0x06003F5A RID: 16218 RVA: 0x0019ABDC File Offset: 0x00198DDC
	internal void method_0(bool bool_2)
	{
		if (bool_2 == this.bool_0 && this.float_0 != 0f)
		{
			return;
		}
		this.bool_0 = bool_2;
		if (this.bool_0)
		{
			this.gclass1360_0.method_38(this.gstruct88_0, 100, false, (GEnum264)0);
			this.float_0 = 1f;
		}
		else
		{
			this.gclass1360_0.method_38(this.gstruct88_1, 100, false, (GEnum264)0);
			this.float_0 = 0.95f;
		}
		if (this.method_7())
		{
			this.gclass1405_0.list_2.ForEach(new Action<GClass1357>(this.method_13));
			this.gclass1405_1.list_2.ForEach(delegate(GClass1357 gclass1357_0)
			{
				gclass1357_0.method_24(this.float_0 * this.float_1, 600, (GEnum264)25);
			});
		}
	}

	// Token: 0x06003F5B RID: 16219 RVA: 0x0019AC94 File Offset: 0x00198E94
	private void method_1(EventHandler eventHandler_3)
	{
		EventHandler eventHandler = this.eventHandler_1;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, eventHandler_3);
			eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_1, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x06003F5C RID: 16220 RVA: 0x0019ACCC File Offset: 0x00198ECC
	private void method_2(EventHandler eventHandler_3)
	{
		EventHandler eventHandler = this.eventHandler_2;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, eventHandler_3);
			eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_2, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x06003F5D RID: 16221 RVA: 0x0002D20B File Offset: 0x0002B40B
	private void method_3(object sender, EventArgs e)
	{
		this.float_2 = GClass1340.smethod_18().Y;
		GClass1328.smethod_39((GEnum249)3, new GDelegate134(this.method_4), GEnum192.Highest, (GEnum193)2);
		GClass1328.smethod_39((GEnum249)6, new GDelegate134(this.method_14), GEnum192.Highest, (GEnum193)3);
	}

	// Token: 0x06003F5E RID: 16222 RVA: 0x0019AD04 File Offset: 0x00198F04
	private bool method_4(object object_0, EventArgs eventArgs_0)
	{
		float y = GClass1340.smethod_18().Y;
		float num = this.float_2 - y;
		EventHandler eventHandler = this.eventHandler_2;
		if (eventHandler != null)
		{
			eventHandler(this, null);
		}
		if (Math.Abs(num) < 1f)
		{
			return true;
		}
		this.method_11((int)Math.Round((double)num));
		this.float_2 = y;
		return true;
	}

	// Token: 0x06003F5F RID: 16223 RVA: 0x0002D245 File Offset: 0x0002B445
	private void method_5(object sender, EventArgs e)
	{
		EventHandler eventHandler = this.eventHandler_1;
		if (eventHandler == null)
		{
			return;
		}
		eventHandler(this, null);
	}

	// Token: 0x06003F60 RID: 16224 RVA: 0x0002D259 File Offset: 0x0002B459
	internal bool method_6()
	{
		return this.method_7() && this.gclass1360_0.IsHovered();
	}

	// Token: 0x06003F61 RID: 16225 RVA: 0x0002D270 File Offset: 0x0002B470
	internal bool method_7()
	{
		return this.bool_1;
	}

	// Token: 0x06003F62 RID: 16226 RVA: 0x0019AD60 File Offset: 0x00198F60
	internal void method_8(bool bool_2)
	{
		if (bool_2)
		{
			this.int_0 = GClass1187.int_2;
		}
		if (bool_2 == this.bool_1)
		{
			return;
		}
		this.bool_1 = bool_2;
		if (bool_2)
		{
			this.gclass1405_0.list_2.ForEach(new Action<GClass1357>(this.method_15));
			this.gclass1405_1.list_2.ForEach(new Action<GClass1357>(this.method_16));
			this.gclass1360_1.method_8(this.gclass1493_0.method_5() != 100);
			this.gclass1405_2.list_2.ForEach(new Action<GClass1357>(GClass580.GClass1203.volumeBarCallbacks.method_2));
			this.gclass1359_0.float_7 = 0f;
			return;
		}
		this.gclass1405_0.list_2.ForEach(delegate(GClass1357 gclass1357_0)
		{
			gclass1357_0.method_15(200, (GEnum264)0, 0);
			gclass1357_0.method_24(0.6f * this.float_0 * this.float_1, 1000, (GEnum264)1);
		});
		this.gclass1405_1.list_2.ForEach(new Action<GClass1357>(this.method_17));
		this.gclass1405_2.list_2.ForEach(new Action<GClass1357>(GClass580.GClass1203.volumeBarCallbacks.method_3));
		this.gclass1359_0.float_7 = 0f;
	}

	// Token: 0x06003F63 RID: 16227 RVA: 0x0002D278 File Offset: 0x0002B478
	internal float method_9()
	{
		return this.gclass1405_0.list_2[0].float_3;
	}

	// Token: 0x06003F64 RID: 16228 RVA: 0x0019AE80 File Offset: 0x00199080
	public override void Update()
	{
		this.gclass1360_0.bool_1 = (!GClass567.bool_7 || GClass567.bool_23);
		if (this.method_7() && (float)(GClass1187.int_2 - this.int_0) > 1000f)
		{
			this.method_8(false);
		}
		if (this.method_7())
		{
			if (this.gclass1360_0.float_3 > 0.98f)
			{
				float num = (float)this.gclass1493_0.method_5() / 100f;
				if (this.gclass1359_0.float_7 != num)
				{
					float num2 = this.gclass1359_0.float_7 - num;
					if ((double)Math.Abs(num2) < 0.0001)
					{
						this.gclass1359_0.float_7 = num;
					}
					else
					{
						this.gclass1359_0.float_7 = GClass1614.smethod_18(num + num2 * (float)Math.Pow(0.99, GClass1187.double_8), 0f, 1f);
					}
				}
				this.gclass1367_0.SetText(Math.Round((double)(this.gclass1359_0.float_7 * 100f)).ToString() + "%");
			}
		}
		else if (this.gclass1367_0.float_3 == 0f)
		{
			this.gclass1367_0.SetText(string.Empty);
		}
		base.Update();
	}

	// Token: 0x06003F65 RID: 16229 RVA: 0x0019AFCC File Offset: 0x001991CC
	public override void Draw()
	{
		this.gclass1359_0.float_3 = (float)Math.Pow((double)this.gclass1360_0.float_3, 8.0);
		if (this.gclass1359_0.float_3 > 0f)
		{
			this.gclass1359_0.float_2 = this.gclass1360_0.float_2;
			this.gclass1359_0.gstruct84_1 = new GStruct84((float)GClass1187.gclass1433_0.int_0 / GClass1187.gclass1433_0.method_2(), (float)GClass1187.gclass1433_0.int_1 / GClass1187.gclass1433_0.method_2()) - this.gclass1360_0.gstruct84_1;
		}
		this.gclass1405_0.method_21();
		this.gclass1405_1.method_21();
		this.gclass1405_2.method_21();
		base.Draw();
	}

	// Token: 0x06003F66 RID: 16230 RVA: 0x0002D290 File Offset: 0x0002B490
	internal void method_10()
	{
		this.gclass1405_0.Dispose();
		this.gclass1405_1.Dispose();
		this.gclass1405_2.Dispose();
	}

	// Token: 0x06003F67 RID: 16231 RVA: 0x0002D2B3 File Offset: 0x0002B4B3
	internal void method_11(int int_1)
	{
		this.method_12(this.gclass1493_0.method_5() + int_1);
	}

	// Token: 0x06003F68 RID: 16232 RVA: 0x0019B0A0 File Offset: 0x001992A0
	internal void method_12(int int_1)
	{
		if (int_1 != this.gclass1493_0.method_5())
		{
			this.method_8(true);
			int num = this.gclass1493_0.method_5();
			this.gclass1493_0.method_6(int_1);
			if (this.gclass1493_0.method_5() == 100)
			{
				this.gclass1360_1.method_8(false);
				this.gclass1360_1.FadeIn(150, (GEnum264)0, 0);
			}
			else
			{
				this.gclass1360_1.method_15(150, (GEnum264)0, 0);
			}
			GClass1519.smethod_19(null, "sliderbar", 1.1f - (0.5f - (float)this.gclass1493_0.method_5() / 100f) * 0.15f * (float)((this.gclass1493_0.method_5() != num) ? 1 : 4), false);
		}
	}

	// Token: 0x06003F69 RID: 16233 RVA: 0x0002D2C8 File Offset: 0x0002B4C8
	private void method_13(GClass1357 gclass1357_0)
	{
		gclass1357_0.method_24(this.float_0 * this.float_1, 600, (GEnum264)25);
	}

	// Token: 0x06003F6A RID: 16234 RVA: 0x0002D2E5 File Offset: 0x0002B4E5
	private bool method_14(object object_0, EventArgs eventArgs_0)
	{
		GClass1328.smethod_40((GEnum249)3, new GDelegate134(this.method_4), GEnum192.Highest);
		return false;
	}

	// Token: 0x06003F6B RID: 16235 RVA: 0x0002D2FB File Offset: 0x0002B4FB
	private void method_15(GClass1357 gclass1357_0)
	{
		gclass1357_0.FadeIn(80, (GEnum264)0, 0);
		gclass1357_0.method_24(this.float_0 * this.float_1, 600, (GEnum264)25);
	}

	// Token: 0x06003F6C RID: 16236 RVA: 0x0002D322 File Offset: 0x0002B522
	private void method_16(GClass1357 gclass1357_0)
	{
		gclass1357_0.FadeIn(150, (GEnum264)0, 0);
		gclass1357_0.method_24(this.float_0 * this.float_1, 600, (GEnum264)25);
	}

	// Token: 0x06003F6D RID: 16237 RVA: 0x0002D34C File Offset: 0x0002B54C
	private void method_17(GClass1357 gclass1357_0)
	{
		gclass1357_0.method_15(50, (GEnum264)0, 0);
		gclass1357_0.method_24(0.6f * this.float_0 * this.float_1, 1000, (GEnum264)1);
	}

	// Token: 0x04002E5D RID: 11869
	private readonly GClass1360 gclass1360_0;

	// Token: 0x04002E5E RID: 11870
	private readonly GClass1360 gclass1360_1;

	// Token: 0x04002E5F RID: 11871
	private GStruct88 gstruct88_0 = GStruct88.White;

	// Token: 0x04002E60 RID: 11872
	private GStruct88 gstruct88_1 = new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 80);

	// Token: 0x04002E61 RID: 11873
	private GClass1367 gclass1367_0;

	// Token: 0x04002E62 RID: 11874
	private GClass1405 gclass1405_0 = new GClass1405(true)
	{
		bool_15 = true
	};

	// Token: 0x04002E63 RID: 11875
	private GClass1405 gclass1405_1 = new GClass1405(true)
	{
		bool_15 = true
	};

	// Token: 0x04002E64 RID: 11876
	private GClass1405 gclass1405_2 = new GClass1405(true)
	{
		bool_15 = true
	};

	// Token: 0x04002E65 RID: 11877
	private GClass1359 gclass1359_0;

	// Token: 0x04002E66 RID: 11878
	private int int_0;

	// Token: 0x04002E67 RID: 11879
	private float float_0;

	// Token: 0x04002E68 RID: 11880
	private bool bool_0;

	// Token: 0x04002E69 RID: 11881
	private GClass1493 gclass1493_0;

	// Token: 0x04002E6A RID: 11882
	private EventHandler eventHandler_1;

	// Token: 0x04002E6B RID: 11883
	private EventHandler eventHandler_2;

	// Token: 0x04002E6C RID: 11884
	private float float_1;

	// Token: 0x04002E6D RID: 11885
	private float float_2;

	// Token: 0x04002E6E RID: 11886
	private bool bool_1;

	// Token: 0x020008A8 RID: 2216
	[Serializable]
	public sealed class GClass1203
	{
		// Token: 0x06003F70 RID: 16240 RVA: 0x0002CFDD File Offset: 0x0002B1DD
		internal void method_0(GClass1357 gclass1357_0)
		{
			gclass1357_0.float_3 = 0f;
		}

		// Token: 0x06003F71 RID: 16241 RVA: 0x0002CFDD File Offset: 0x0002B1DD
		internal void method_1(GClass1357 gclass1357_0)
		{
			gclass1357_0.float_3 = 0f;
		}

		// Token: 0x06003F72 RID: 16242 RVA: 0x0002D3A7 File Offset: 0x0002B5A7
		internal void method_2(GClass1357 gclass1357_0)
		{
			gclass1357_0.FadeIn(250, (GEnum264)0, 0);
		}

		// Token: 0x06003F73 RID: 16243 RVA: 0x0002D3B6 File Offset: 0x0002B5B6
		internal void method_3(GClass1357 gclass1357_0)
		{
			gclass1357_0.method_15(250, (GEnum264)0, 0);
		}

		// Token: 0x04002E6F RID: 11887
		public static readonly GClass580.GClass1203 volumeBarCallbacks = new GClass580.GClass1203();

		// Token: 0x04002E70 RID: 11888
		public static Action<GClass1357> action;

		// Token: 0x04002E71 RID: 11889
		public static Action<GClass1357> action2;

		// Token: 0x04002E72 RID: 11890
		public static Action<GClass1357> action3;

		// Token: 0x04002E73 RID: 11891
		public static Action<GClass1357> action4;

		// Token: 0x04002E74 RID: 11892
		public static Action<GClass1357> action5;
	}
}
