using System;
using System.Collections.Generic;
using System.Threading;

// Token: 0x02000B18 RID: 2840
public class GClass1461
{
	// Token: 0x06004ED8 RID: 20184 RVA: 0x001F9CA8 File Offset: 0x001F7EA8
	internal GClass1461(GClass1405 gclass1405_1, int int_3, GStruct84 gstruct84_1, float float_2, bool bool_3, GStruct88 gstruct88_2, int int_4 = 0, bool bool_4 = false)
	{
		this.int_1 = int_4;
		this.gclass1405_0 = gclass1405_1;
		this.float_0 = float_2;
		this.bool_1 = bool_3;
		this.int_0 = int_3;
		this.gstruct84_0 = gstruct84_1;
		this.bool_2 = bool_4;
		this.gstruct88_0 = gstruct88_2;
		this.gstruct88_1 = new GStruct88((byte)Math.Min(255f, (float)this.gstruct88_0.R * 1.8f), (byte)Math.Min(255f, (float)this.gstruct88_0.G * 1.8f), (byte)Math.Min(255f, (float)this.gstruct88_0.B * 1.8f));
		this.gclass1413_0 = new GClass1413(this.gstruct88_0, new GStruct88((byte)Math.Min(255, (int)(this.gstruct88_0.R + 20)), (byte)Math.Min(255, (int)(this.gstruct88_0.G + 50)), (byte)Math.Min(255, (int)(this.gstruct88_0.B + 50))), 0, 80);
		this.gclass1413_1 = new GClass1413(this.gstruct88_1, new GStruct88((byte)Math.Min(255, (int)(this.gstruct88_1.R + 20)), (byte)Math.Min(255, (int)(this.gstruct88_1.G + 50)), (byte)Math.Min(255, (int)(this.gstruct88_1.B + 50))), 0, 80);
	}

	// Token: 0x06004ED9 RID: 20185 RVA: 0x001F9E4C File Offset: 0x001F804C
	internal void method_0(EventHandler eventHandler_1)
	{
		EventHandler eventHandler = this.eventHandler_0;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, eventHandler_1);
			eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_0, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x06004EDA RID: 20186 RVA: 0x00036F0F File Offset: 0x0003510F
	internal virtual GClass1457 AddTab(string string_0, object object_0, bool bool_3)
	{
		return this.AddTab(string_0, object_0, (!bool_3) ? this.list_1.Count : 0);
	}

	// Token: 0x06004EDB RID: 20187 RVA: 0x001F9E84 File Offset: 0x001F8084
	internal virtual GClass1457 AddTab(string string_0, object object_0, int int_3)
	{
		GClass1461.GClass1463 gclass = new GClass1461.GClass1463();
		gclass.object_0 = object_0;
		if (this.list_1.Find(new Predicate<GClass1457>(gclass.method_0)) != null)
		{
			return null;
		}
		GStruct84 gstruct84_ = new GStruct84(this.gstruct84_0.X + (float)(this.list_1.Count % this.int_0 * this.int_1) + (float)(this.list_1.Count / this.int_0 * 10 * ((!this.bool_2) ? 1 : -1)), this.gstruct84_0.Y + 6f - (float)(14 * (1 + this.list_1.Count / this.int_0)));
		float float_ = this.float_0 - (float)this.list_1.Count * 0.0002f - (float)(this.list_1.Count / this.int_0) * 0.0001f;
		GClass1457 gclass2 = this.CreateTab(string_0, gclass.object_0, gstruct84_, float_);
		gclass2.method_0(new EventHandler(this.OnTabClicked));
		if (this.gclass1457_0 == null)
		{
			this.gclass1457_0 = gclass2;
		}
		this.list_0.AddRange(gclass2.list_0);
		this.gclass1405_0.method_13<GClass1360>(gclass2.list_0);
		if (int_3 < 0)
		{
			int_3 = 0;
		}
		this.list_1.Insert((int_3 > this.list_1.Count) ? this.list_1.Count : int_3, gclass2);
		this.Layout();
		return gclass2;
	}

	// Token: 0x06004EDC RID: 20188 RVA: 0x00036F2A File Offset: 0x0003512A
	protected virtual GClass1457 CreateTab(string string_0, object object_0, GStruct84 gstruct84_1, float float_2)
	{
		return new GClass1457(string_0, object_0, gstruct84_1, float_2, this.bool_0, this.bool_1, this.gclass1413_0, this.float_1);
	}

	// Token: 0x06004EDD RID: 20189 RVA: 0x00036F4E File Offset: 0x0003514E
	internal void method_1(int int_3)
	{
		this.int_0 = int_3;
		this.Layout();
	}

	// Token: 0x06004EDE RID: 20190 RVA: 0x001F9FF4 File Offset: 0x001F81F4
	internal virtual void Layout()
	{
		for (int i = 0; i < this.list_1.Count; i++)
		{
			GClass1457 gclass = this.list_1[i];
			GStruct84 gstruct84_ = new GStruct84(this.gstruct84_0.X + (float)(i % this.int_0 * 74 * ((!this.bool_2) ? 1 : -1)) + (float)(i / this.int_0 % 2 * this.int_1), this.gstruct84_0.Y + 6f - 14f - (float)(this.int_2 * (i / this.int_0)));
			float num = this.float_0 - (float)i * 0.0002f - (float)(i / this.int_0) * 0.0001f;
			gclass.list_0[0].float_4 = (float)((int)(-100f + num * 100f));
			for (int j = 0; j < gclass.list_0.Count; j++)
			{
				GClass1360 gclass2 = gclass.list_0[j];
				gclass2.gstruct84_0 = gstruct84_;
				gclass2.method_18(gstruct84_, 300, (GEnum264)27);
				gclass2.float_0 = num + 0.0001f * (float)j + ((this.gclass1457_1 == gclass) ? 0.001f : 0f);
			}
		}
		this.gclass1405_0.method_12();
	}

	// Token: 0x06004EDF RID: 20191 RVA: 0x00036F5D File Offset: 0x0003515D
	internal GClass1457 method_2(object object_0)
	{
		if (object_0 != null && !(object_0 is GClass1458))
		{
			return this.method_3(object_0, false, false);
		}
		return null;
	}

	// Token: 0x06004EE0 RID: 20192 RVA: 0x001FA140 File Offset: 0x001F8340
	internal GClass1457 method_3(object object_0, bool bool_3, bool bool_4)
	{
		GClass1457 gclass = this.method_4(object_0);
		if (gclass == null && !bool_4)
		{
			return null;
		}
		this.method_5(gclass, bool_3);
		return gclass;
	}

	// Token: 0x06004EE1 RID: 20193 RVA: 0x001FA168 File Offset: 0x001F8368
	internal GClass1457 method_4(object object_0)
	{
		GClass1461.GClass1465 gclass = new GClass1461.GClass1465();
		gclass.object_0 = object_0;
		return this.list_1.Find(new Predicate<GClass1457>(gclass.method_0));
	}

	// Token: 0x06004EE2 RID: 20194 RVA: 0x001FA19C File Offset: 0x001F839C
	protected virtual void OnTabClicked(object sender, EventArgs e)
	{
		GClass1519.smethod_19(null, "click-short-confirm", 1f, false);
		this.method_5((GClass1457)sender, false);
	}

	// Token: 0x06004EE3 RID: 20195 RVA: 0x001FA1D0 File Offset: 0x001F83D0
	internal void method_5(GClass1457 gclass1457_2, bool bool_3)
	{
		if (this.gclass1457_1 != gclass1457_2 && (gclass1457_2 == null || gclass1457_2.IsSelectable()))
		{
			GClass1457 gclass = this.gclass1457_1;
			this.gclass1457_1 = gclass1457_2;
			foreach (GClass1457 gclass2 in this.list_1)
			{
				if (gclass2 == this.gclass1457_1)
				{
					gclass2.gclass1360_0.method_38(GStruct88.White, 100, false, (GEnum264)0);
					gclass2.gclass1360_0.gclass1413_1 = null;
					gclass2.bool_0 = false;
					gclass2.gclass1367_0.method_38(GStruct88.Black, 20, false, (GEnum264)0);
					gclass2.gclass1367_0.method_62(false);
					gclass2.gclass1367_0.bool_21 = true;
					gclass2.list_0.ForEach(delegate(GClass1360 gclass1360_0)
					{
						gclass1360_0.float_0 += 0.001f;
					});
					this.gclass1405_0.method_19<GClass1360>(gclass2.list_0);
					this.gclass1405_0.method_13<GClass1360>(gclass2.list_0);
				}
				else if (gclass2 == gclass)
				{
					gclass2.gclass1360_0.gclass1413_1 = this.gclass1413_0;
					gclass2.gclass1360_0.method_38(this.gstruct88_0, 20, false, (GEnum264)0);
					gclass2.gclass1367_0.method_38(GStruct88.White, 20, false, (GEnum264)0);
					gclass2.gclass1367_0.method_62(true);
					gclass2.gclass1367_0.bool_21 = true;
					gclass2.list_0.ForEach(delegate(GClass1360 gclass1360_0)
					{
						gclass1360_0.float_0 -= 0.001f;
					});
					this.gclass1405_0.method_19<GClass1360>(gclass2.list_0);
					this.gclass1405_0.method_13<GClass1360>(gclass2.list_0);
				}
			}
			if (!bool_3 && this.eventHandler_0 != null)
			{
				this.eventHandler_0((this.gclass1457_1 != null) ? this.gclass1457_1.object_0 : null, null);
			}
			return;
		}
	}

	// Token: 0x06004EE4 RID: 20196 RVA: 0x00036F75 File Offset: 0x00035175
	public void method_6(object object_0)
	{
		this.RemoveTab(this.method_4(object_0));
	}

	// Token: 0x06004EE5 RID: 20197 RVA: 0x001FA3E0 File Offset: 0x001F85E0
	public virtual void RemoveTab(GClass1457 gclass1457_2)
	{
		if (gclass1457_2 == null)
		{
			return;
		}
		int num = this.list_1.IndexOf(gclass1457_2);
		if (num >= 0 && num < this.list_1.Count)
		{
			this.list_1.Remove(gclass1457_2);
			gclass1457_2.list_0.ForEach(new Action<GClass1360>(this.method_8));
			if (this.gclass1457_1 == gclass1457_2 && this.list_1.Count > 0)
			{
				if (num < this.list_1.Count && this.list_1[num].IsSelectable())
				{
					this.method_5(this.list_1[num], false);
				}
				else if (num > 0)
				{
					this.method_5(this.list_1[num - 1], false);
				}
			}
			this.Layout();
			return;
		}
	}

	// Token: 0x06004EE6 RID: 20198 RVA: 0x001FA4A8 File Offset: 0x001F86A8
	public void method_7(object object_0)
	{
		GClass1457 gclass = this.method_4(object_0);
		if (gclass != null && gclass != this.gclass1457_1)
		{
			gclass.bool_0 = true;
			gclass.gclass1360_0.method_38(this.gstruct88_1, 100, false, (GEnum264)0);
			gclass.gclass1360_0.gclass1413_1 = this.gclass1413_1;
		}
	}

	// Token: 0x06004EE7 RID: 20199 RVA: 0x00036F84 File Offset: 0x00035184
	private void method_8(GClass1360 gclass1360_0)
	{
		this.list_0.Remove(gclass1360_0);
		gclass1360_0.bool_0 = false;
		gclass1360_0.method_15(200, (GEnum264)0, 0);
	}

	// Token: 0x04003ACC RID: 15052
	private readonly float float_0;

	// Token: 0x04003ACD RID: 15053
	protected readonly GClass1413 gclass1413_0;

	// Token: 0x04003ACE RID: 15054
	private readonly GClass1413 gclass1413_1;

	// Token: 0x04003ACF RID: 15055
	internal GStruct84 gstruct84_0;

	// Token: 0x04003AD0 RID: 15056
	protected GClass1457 gclass1457_0;

	// Token: 0x04003AD1 RID: 15057
	internal bool bool_0;

	// Token: 0x04003AD2 RID: 15058
	internal GClass1457 gclass1457_1;

	// Token: 0x04003AD3 RID: 15059
	internal int int_0;

	// Token: 0x04003AD4 RID: 15060
	protected int int_1;

	// Token: 0x04003AD5 RID: 15061
	internal bool bool_1;

	// Token: 0x04003AD6 RID: 15062
	internal GClass1405 gclass1405_0;

	// Token: 0x04003AD7 RID: 15063
	internal List<GClass1360> list_0 = new List<GClass1360>();

	// Token: 0x04003AD8 RID: 15064
	internal GStruct88 gstruct88_0;

	// Token: 0x04003AD9 RID: 15065
	internal GStruct88 gstruct88_1;

	// Token: 0x04003ADA RID: 15066
	internal bool bool_2;

	// Token: 0x04003ADB RID: 15067
	internal List<GClass1457> list_1 = new List<GClass1457>();

	// Token: 0x04003ADC RID: 15068
	private EventHandler eventHandler_0;

	// Token: 0x04003ADD RID: 15069
	protected int int_2 = 13;

	// Token: 0x04003ADE RID: 15070
	internal float float_1 = 1f;

	// Token: 0x02000B19 RID: 2841
	public sealed class GClass1463
	{
		// Token: 0x06004EE8 RID: 20200 RVA: 0x00036FA7 File Offset: 0x000351A7
		internal bool method_0(GClass1457 gclass1457_0)
		{
			return gclass1457_0.object_0 == this.object_0;
		}

		// Token: 0x04003ADF RID: 15071
		public object object_0;
	}

	// Token: 0x02000B1A RID: 2842
	[Serializable]
	public sealed class GClass1464
	{
		// Token: 0x04003AE0 RID: 15072
		public static readonly GClass1461.GClass1464 tabStripCallbacks = new GClass1461.GClass1464();

		// Token: 0x04003AE1 RID: 15073
		public static Action<GClass1360> action;

		// Token: 0x04003AE2 RID: 15074
		public static Action<GClass1360> action2;
	}

	// Token: 0x02000B1B RID: 2843
	public sealed class GClass1465
	{
		// Token: 0x06004EEC RID: 20204 RVA: 0x00036FC3 File Offset: 0x000351C3
		internal bool method_0(GClass1457 gclass1457_0)
		{
			return this.object_0.Equals(gclass1457_0.object_0);
		}

		// Token: 0x04003AE3 RID: 15075
		public object object_0;
	}
}
