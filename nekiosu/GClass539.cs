using System;
using System.Collections.Generic;
using System.Threading;

// Token: 0x02000914 RID: 2324
public class GClass539 : GClass531
{
	// Token: 0x06004229 RID: 16937 RVA: 0x001AB184 File Offset: 0x001A9384
	internal GClass539(string string_1, bool bool_5) : base(GClass1187.gclass1187_0)
	{
		this.gclass1360_0 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)5, GEnum275.TopLeft, (GEnum263)0, GStruct84.Zero, 0.1f, true, new GStruct88(0, 0, 0, this.byte_0), null);
		this.gclass1360_0.gstruct84_2 = new GStruct84((float)GClass1187.gclass1433_0.int_0, (float)GClass1187.gclass1433_0.int_1);
		this.gclass1360_0.bool_1 = true;
		this.gclass1405_0.method_11(this.gclass1360_0);
		this.bool_1 = bool_5;
		this.string_0 = (string.IsNullOrEmpty(string_1) ? "(untitled)" : string_1);
		if (!string.IsNullOrEmpty(string_1))
		{
			GClass1367 gclass = new GClass1367(string_1, 24f, new GStruct84(2f, 2f), new GStruct84((float)(GClass1187.gclass1433_0.method_0() - 2), 0f), 0.92f, true, GStruct88.White, true);
			this.gclass1405_0.method_11(gclass);
			this.float_0 = gclass.GetTextSize().Y + gclass.gstruct84_1.Y + 50f;
		}
		this.SubscribeInput();
	}

	// Token: 0x0600422A RID: 16938 RVA: 0x000090C4 File Offset: 0x000072C4
	internal virtual bool KeepsChatOpen()
	{
		return false;
	}

	// Token: 0x0600422B RID: 16939 RVA: 0x001AB2D8 File Offset: 0x001A94D8
	protected virtual void SubscribeInput()
	{
		GClass1328.smethod_39((GEnum249)8, new GDelegate134(this.method_9), GEnum192.Dialog, (GEnum193)0);
		GClass1328.smethod_39((GEnum249)6, new GDelegate134(this.method_10), GEnum192.Dialog, (GEnum193)0);
		GClass1328.smethod_39((GEnum249)1, (object object_0, EventArgs eventArgs_0) => this.bool_0 && (this.method_0(1) || true), GEnum192.Dialog, (GEnum193)0);
		GClass1328.smethod_39((GEnum249)0, (object object_0, EventArgs eventArgs_0) => this.bool_0 && (this.method_0(-1) || true), GEnum192.Dialog, (GEnum193)0);
	}

	// Token: 0x0600422C RID: 16940 RVA: 0x001AB338 File Offset: 0x001A9538
	private bool method_0(int int_0)
	{
		using (List<GClass1401>.Enumerator enumerator = this.list_1.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.method_25(int_0))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600422D RID: 16941 RVA: 0x0002F6A8 File Offset: 0x0002D8A8
	internal virtual void AddSprite(GClass1360 gclass1360_1)
	{
		this.gclass1405_0.method_11(gclass1360_1);
	}

	// Token: 0x0600422E RID: 16942 RVA: 0x0002F6B6 File Offset: 0x0002D8B6
	internal virtual void DrawDialog()
	{
		if (this.bool_0)
		{
			this.gclass1405_0.method_21();
		}
	}

	// Token: 0x0600422F RID: 16943 RVA: 0x0002F6CC File Offset: 0x0002D8CC
	internal int method_1()
	{
		if (!this.bool_0)
		{
			return 0;
		}
		return GClass1187.int_2;
	}

	// Token: 0x06004230 RID: 16944 RVA: 0x001AB394 File Offset: 0x001A9594
	internal virtual void Show()
	{
		if (this.bool_0)
		{
			return;
		}
		for (int i = this.gclass1405_0.list_2.Count - 1; i > -1; i--)
		{
			GClass1357 gclass = this.gclass1405_0.list_2[i];
			if (gclass.list_0.Count > 0 && gclass.list_0[0].int_1 < GClass1187.int_2)
			{
				gclass.list_0.ForEach(delegate(GClass1413 gclass1413_0)
				{
					gclass1413_0.int_0 += GClass1187.int_2;
					gclass1413_0.int_1 += GClass1187.int_2;
				});
			}
			if (gclass.list_0.Count == 0 && gclass.gstruct88_0 != GStruct88.TransparentWhite)
			{
				gclass.method_14(300);
			}
		}
		this.bool_0 = true;
	}

	// Token: 0x06004231 RID: 16945 RVA: 0x001AB464 File Offset: 0x001A9664
	internal void method_2(EventHandler eventHandler_3)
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

	// Token: 0x06004232 RID: 16946 RVA: 0x001AB49C File Offset: 0x001A969C
	private void method_3(EventHandler eventHandler_3)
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

	// Token: 0x06004233 RID: 16947 RVA: 0x0002F6DD File Offset: 0x0002D8DD
	internal void method_4(string string_1, GStruct88 gstruct88_0, EventHandler eventHandler_3)
	{
		this.method_3(eventHandler_3);
		this.method_6(string_1, gstruct88_0, delegate(object sender, EventArgs e)
		{
			this.Close(true);
		}, false, false, true);
	}

	// Token: 0x06004234 RID: 16948 RVA: 0x0002F6FE File Offset: 0x0002D8FE
	internal void method_5(GClass1349 gclass1349_0)
	{
		this.list_0.Remove(gclass1349_0.list_0[0]);
	}

	// Token: 0x06004235 RID: 16949 RVA: 0x001AB4D4 File Offset: 0x001A96D4
	internal GClass1349 method_6(string string_1, GStruct88 gstruct88_0, EventHandler eventHandler_3, bool bool_5, bool bool_6, bool bool_7)
	{
		GClass1349 gclass = new GClass1349(string_1, new GStruct84((float)(GClass1187.gclass1433_0.method_0() / 2 - 230 + ((!bool_7) ? 240 : 0)), this.float_0) + this.gstruct84_0, new GStruct84((float)(bool_6 ? 220 : 460), 40f), 0.92f, gstruct88_0, eventHandler_3, this.bool_1, false, null, true);
		((GClass1367)gclass.list_0[3]).method_62(true);
		for (int i = 0; i < 4; i++)
		{
			GClass1360 gclass2 = gclass.list_0[i];
			if (i < 3 && bool_5)
			{
				gclass2.method_2(new EventHandler(this.method_7));
				gclass2.object_0 = gclass;
			}
			if (this.bool_0)
			{
				gclass2.method_14(140);
			}
			else
			{
				int num = this.list_0.Count * 60;
				gclass2.float_3 = 0f;
				gclass2.list_0.Add(new GClass1413(gclass2.gstruct84_0 + new GStruct84((float)(this.bool_3 ? -40 : 40), 0f), gclass2.gstruct84_0, num, num + 800, (GEnum264)33));
				gclass2.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, num, num + 800, (GEnum264)1));
				gclass2.gstruct84_1 += new GStruct84((float)(this.bool_3 ? -40 : 40), 0f);
			}
			this.gclass1405_0.method_11(gclass2);
		}
		this.list_0.Add(gclass.list_0[0]);
		this.bool_3 = !this.bool_3;
		this.float_0 += 50f;
		return gclass;
	}

	// Token: 0x06004236 RID: 16950 RVA: 0x001AB6B8 File Offset: 0x001A98B8
	private void method_7(object sender, EventArgs e)
	{
		this.Close(false);
		GClass1360 gclass = sender as GClass1360;
		GClass1349 gclass2;
		if (gclass == null)
		{
			if ((gclass2 = (sender as GClass1349)) != null)
			{
				goto IL_2C;
			}
		}
		else if ((gclass2 = (gclass.object_0 as GClass1349)) != null)
		{
			goto IL_2C;
		}
		return;
		IL_2C:
		gclass2.list_0.ForEach(new Action<GClass1360>(GClass539.GClass1253.dialogOverlayCallbacks.method_0));
	}

	// Token: 0x06004237 RID: 16951 RVA: 0x001AB70C File Offset: 0x001A990C
	internal virtual void Close(bool bool_5)
	{
		if (!this.bool_0)
		{
			return;
		}
		foreach (GClass1357 gclass in this.gclass1405_0.list_2)
		{
			GClass1360 gclass2 = (GClass1360)gclass;
			gclass2.method_15(120, (GEnum264)0, 0);
			gclass2.bool_1 = false;
			gclass2.bool_0 = false;
		}
		if (bool_5 && this.eventHandler_2 != null)
		{
			this.eventHandler_2(this, null);
		}
		if (this.eventHandler_1 != null)
		{
			this.eventHandler_1(this, null);
		}
		this.bool_0 = false;
		this.bool_4 = true;
		this.method_8();
	}

	// Token: 0x06004238 RID: 16952 RVA: 0x00006E54 File Offset: 0x00005054
	public override void Initialize()
	{
	}

	// Token: 0x06004239 RID: 16953 RVA: 0x001AB7C4 File Offset: 0x001A99C4
	public override void Update()
	{
		if (GClass1486.gclass1491_49 && this.bool_0)
		{
			GClass1346.bool_1 = true;
			GClass1346.float_1 = 0.004f;
			GClass1346.bool_0 = false;
			GClass1346.bool_2 = false;
			GClass1346.float_0 = this.gclass1360_0.float_3;
		}
		base.Update();
	}

	// Token: 0x0600423A RID: 16954 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void OnShown()
	{
	}

	// Token: 0x0600423B RID: 16955 RVA: 0x0001A67F File Offset: 0x0001887F
	public void method_8()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600423C RID: 16956 RVA: 0x0002F718 File Offset: 0x0002D918
	protected override void Dispose(bool bool_5)
	{
		if (bool_5)
		{
			if (this.bool_0)
			{
				this.Close(false);
			}
			this.eventHandler_1 = null;
			this.gclass1405_0.Dispose();
		}
		base.Dispose(bool_5);
	}

	// Token: 0x0600423D RID: 16957 RVA: 0x001AB818 File Offset: 0x001A9A18
	internal virtual bool OnKeyDown(GEnum104 genum104_0)
	{
		if (genum104_0 == GEnum104.Enter)
		{
			this.Close(false);
			return true;
		}
		if (genum104_0 == GEnum104.Escape)
		{
			this.Close(true);
			return true;
		}
		int num;
		if (int.TryParse(genum104_0.ToString().Replace("D", string.Empty), out num) && num < this.list_0.Count + 1 && num > 0)
		{
			this.list_0[num - 1].method_0(true);
			return true;
		}
		return false;
	}

	// Token: 0x0600423E RID: 16958 RVA: 0x0002F745 File Offset: 0x0002D945
	private bool method_9(object object_0, EventArgs eventArgs_0)
	{
		return this.bool_0;
	}

	// Token: 0x0600423F RID: 16959 RVA: 0x0002F745 File Offset: 0x0002D945
	private bool method_10(object object_0, EventArgs eventArgs_0)
	{
		return this.bool_0;
	}

	// Token: 0x04003052 RID: 12370
	internal float float_0;

	// Token: 0x04003053 RID: 12371
	internal bool bool_0;

	// Token: 0x04003054 RID: 12372
	internal bool bool_1;

	// Token: 0x04003055 RID: 12373
	internal string string_0;

	// Token: 0x04003056 RID: 12374
	internal GClass1405 gclass1405_0 = new GClass1405(true)
	{
		bool_1 = false
	};

	// Token: 0x04003057 RID: 12375
	private byte byte_0 = 240;

	// Token: 0x04003058 RID: 12376
	private bool bool_2;

	// Token: 0x04003059 RID: 12377
	private EventHandler eventHandler_1;

	// Token: 0x0400305A RID: 12378
	private EventHandler eventHandler_2;

	// Token: 0x0400305B RID: 12379
	private List<GClass1360> list_0 = new List<GClass1360>();

	// Token: 0x0400305C RID: 12380
	private bool bool_3;

	// Token: 0x0400305D RID: 12381
	internal GClass1360 gclass1360_0;

	// Token: 0x0400305E RID: 12382
	internal GStruct84 gstruct84_0;

	// Token: 0x0400305F RID: 12383
	internal bool bool_4;

	// Token: 0x04003060 RID: 12384
	internal readonly List<GClass1401> list_1 = new List<GClass1401>();

	// Token: 0x02000915 RID: 2325
	[Serializable]
	public sealed class GClass1253
	{
		// Token: 0x06004243 RID: 16963 RVA: 0x0002F786 File Offset: 0x0002D986
		internal void method_0(GClass1360 gclass1360_0)
		{
			gclass1360_0.method_15(600, (GEnum264)0, 0);
		}

		// Token: 0x04003061 RID: 12385
		public static readonly GClass539.GClass1253 dialogOverlayCallbacks = new GClass539.GClass1253();

		// Token: 0x04003062 RID: 12386
		public static Action<GClass1413> action;

		// Token: 0x04003063 RID: 12387
		public static Action<GClass1360> action2;
	}
}
