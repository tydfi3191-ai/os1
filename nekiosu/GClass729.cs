using System;
using System.Collections.Generic;

// Token: 0x02000518 RID: 1304
[Attribute2]
public class GClass729
{
	// Token: 0x06002804 RID: 10244 RVA: 0x000EA6F0 File Offset: 0x000E88F0
	internal GClass729(GClass1405 gclass1405_1)
	{
		this.gclass1405_0 = gclass1405_1;
		GClass1380[] array = this.GetFrames("scorebar-colour");
		GClass1380[] frames = this.GetFrames("scorebar-marker");
		this.bool_2 = (array[0].genum199_0 == (GEnum199)1 || frames[0].genum199_0 == (GEnum199)2);
		if (this.bool_2)
		{
			if (array[0].string_1 == "scorebar-colour-0" && array[0].genum199_0 == (GEnum199)1)
			{
				array = new GClass1380[]
				{
					this.GetTexture("scorebar-colour")
				};
			}
			this.gclass1380_2 = frames[0];
			this.gclass1380_0 = frames[0];
			this.gclass1380_1 = frames[0];
			this.gclass1362_0 = new GClass1362(array, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(7.5f, 7.8f), 0.965f, true, GStruct88.White, null);
			this.gclass1360_1 = new GClass1360(this.gclass1380_2, (GEnum196)16, GEnum275.Centre, (GEnum263)0, new GStruct84(this.method_8(), 10.625f * GClass1187.gclass1433_0.method_2()), 0.97f, true, GStruct88.White, null);
			this.gclass1360_1.bool_7 = true;
		}
		else
		{
			this.gclass1380_2 = this.GetTexture("scorebar-ki");
			this.gclass1380_0 = this.GetTexture("scorebar-kidanger");
			this.gclass1380_1 = this.GetTexture("scorebar-kidanger2");
			this.gclass1362_0 = new GClass1362(array, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(3f, 10f), 0.965f, true, GStruct88.White, null);
			this.gclass1360_1 = new GClass1360(this.gclass1380_2, (GEnum196)16, GEnum275.Centre, (GEnum263)0, new GStruct84(0f, 10f * GClass1187.gclass1433_0.method_2()), 0.97f, true, GStruct88.White, null);
		}
		this.gclass1362_0.int_3 = 0;
		this.gclass1362_0.int_2 = 120;
		this.gclass1362_0.method_60();
		this.gclass1362_0.bool_17 = true;
		this.gclass1360_0 = new GClass1360(this.GetTexture("scorebar-bg"), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, GStruct84.Zero, 0.96f, true, GStruct88.White, null);
		this.list_0.Add(this.gclass1360_0);
		this.list_0.Add(this.gclass1362_0);
		this.list_0.Add(this.gclass1360_1);
		if (gclass1405_1 != null)
		{
			gclass1405_1.method_13<GClass1360>(this.list_0);
		}
		this.Update();
	}

	// Token: 0x06002805 RID: 10245 RVA: 0x0001EF64 File Offset: 0x0001D164
	internal double method_0()
	{
		return this.double_2;
	}

	// Token: 0x06002806 RID: 10246 RVA: 0x0001EF6C File Offset: 0x0001D16C
	private void method_1(double double_5)
	{
		this.double_2 = double_5;
	}

	// Token: 0x06002807 RID: 10247 RVA: 0x0001EF75 File Offset: 0x0001D175
	internal double method_2()
	{
		return this.double_3;
	}

	// Token: 0x06002808 RID: 10248 RVA: 0x0001EF7D File Offset: 0x0001D17D
	private void method_3(double double_5)
	{
		this.double_3 = double_5;
	}

	// Token: 0x06002809 RID: 10249 RVA: 0x0001EF86 File Offset: 0x0001D186
	internal double method_4()
	{
		return this.double_4;
	}

	// Token: 0x0600280A RID: 10250 RVA: 0x0001EF8E File Offset: 0x0001D18E
	private void method_5(double double_5)
	{
		this.double_4 = double_5;
	}

	// Token: 0x0600280B RID: 10251 RVA: 0x0001EF97 File Offset: 0x0001D197
	internal bool method_6()
	{
		return this.bool_1;
	}

	// Token: 0x0600280C RID: 10252 RVA: 0x0001EF9F File Offset: 0x0001D19F
	internal void method_7(bool bool_3)
	{
		if (this.bool_1 != bool_3)
		{
			this.OnVisibilityChanged(bool_3);
			this.bool_1 = bool_3;
		}
	}

	// Token: 0x0600280D RID: 10253 RVA: 0x000EA974 File Offset: 0x000E8B74
	protected virtual void OnVisibilityChanged(bool bool_3)
	{
		if (bool_3)
		{
			this.list_0.ForEach(new Action<GClass1360>(GClass729.GClass732.instance.method_0));
			return;
		}
		this.list_0.ForEach(delegate(GClass1360 gclass1360_0)
		{
			gclass1360_0.method_15(100, (GEnum264)0, 0);
		});
	}

	// Token: 0x0600280E RID: 10254 RVA: 0x0001EFB8 File Offset: 0x0001D1B8
	internal float method_8()
	{
		return (this.gclass1362_0.gstruct84_1.X + (float)this.gclass1362_0.int_3 / 1.6f) * GClass1187.gclass1433_0.method_2();
	}

	// Token: 0x0600280F RID: 10255 RVA: 0x0001EFE8 File Offset: 0x0001D1E8
	protected virtual GClass1380[] GetFrames(string string_0)
	{
		return GClass1422.smethod_4(string_0, (GEnum199)7, true);
	}

	// Token: 0x06002810 RID: 10256 RVA: 0x0001EFF2 File Offset: 0x0001D1F2
	protected virtual GClass1380 GetTexture(string string_0)
	{
		return GClass1422.smethod_1(string_0, (GEnum199)7, null);
	}

	// Token: 0x06002811 RID: 10257 RVA: 0x000EA9CC File Offset: 0x000E8BCC
	internal virtual void Hide()
	{
		this.gclass1362_0.method_15(500, (GEnum264)0, 0);
		this.gclass1360_0.method_15(500, (GEnum264)0, 0);
		this.gclass1360_1.method_15(500, (GEnum264)0, 0);
		if (this.gclass1360_2 != null)
		{
			this.gclass1360_2.method_15(50, (GEnum264)0, 0);
		}
		GStruct84 gstruct84_ = new GStruct84(0f, 20f);
		this.gclass1362_0.method_17(this.gclass1362_0.gstruct84_0 - gstruct84_, 500);
		this.gclass1360_0.method_17(this.gclass1360_0.gstruct84_0 - gstruct84_, 500);
		this.gclass1360_1.gstruct84_0 = new GStruct84(this.gclass1360_1.gstruct84_1.X, this.gclass1360_1.gstruct84_0.Y);
		this.gclass1360_1.list_0.Add(new GClass1413(GEnum201.Scale, 1f, 1.6f, GClass1187.int_2, GClass1187.int_2 + 500, (GEnum264)0));
	}

	// Token: 0x06002812 RID: 10258 RVA: 0x000EAADC File Offset: 0x000E8CDC
	internal virtual void Show()
	{
		this.gclass1362_0.FadeIn(500, (GEnum264)0, 0);
		this.gclass1360_0.FadeIn(500, (GEnum264)0, 0);
		this.gclass1360_1.FadeIn(500, (GEnum264)0, 0);
		this.gclass1362_0.method_17(this.gclass1362_0.gstruct84_0, 500);
		this.gclass1360_0.method_17(this.gclass1360_0.gstruct84_0, 500);
		this.gclass1360_1.list_0.Add(new GClass1413(GEnum201.Scale, 1.6f, 1f, GClass1187.int_2, GClass1187.int_2 + 500, (GEnum264)0));
	}

	// Token: 0x06002813 RID: 10259 RVA: 0x000EAB88 File Offset: 0x000E8D88
	internal virtual void Update()
	{
		if (GClass567.bool_0)
		{
			this.gclass1362_0.int_3 = 0;
		}
		if (!this.bool_0 || this.int_0 > 0)
		{
			if (this.bool_2 && GClass567.smethod_0() == GEnum149.Osu)
			{
				if (this.method_0() < 40.0)
				{
					this.gclass1360_1.gstruct88_0 = (this.gclass1362_0.gstruct88_0 = GClass1607.smethod_3(GStruct88.Black, GStruct88.Red, Math.Max(0f, (float)((40.0 - this.method_0()) / 40.0))));
					this.gclass1360_1.method_8(true);
				}
				else if (this.method_0() < 100.0)
				{
					this.gclass1360_1.gstruct88_0 = (this.gclass1362_0.gstruct88_0 = GClass1607.smethod_3(GStruct88.White, GStruct88.Black, Math.Max(0f, (float)((100.0 - this.method_0()) / 100.0))));
					this.gclass1360_1.bool_7 = false;
					this.gclass1360_1.method_8(false);
				}
				else
				{
					this.gclass1362_0.gstruct88_0 = GStruct88.White;
					this.gclass1360_1.gstruct88_0 = GStruct88.White;
					this.gclass1360_1.bool_7 = true;
					this.gclass1360_1.method_8(false);
				}
			}
			if (this.method_0() < 40.0)
			{
				if (this.gclass1360_1.gclass1380_0 != this.gclass1380_1)
				{
					this.gclass1360_1.gclass1380_0 = this.gclass1380_1;
				}
			}
			else if (this.method_0() < 100.0)
			{
				if (this.gclass1360_1.gclass1380_0 != this.gclass1380_0)
				{
					this.gclass1360_1.gclass1380_0 = this.gclass1380_0;
				}
			}
			else if (this.gclass1360_1.gclass1380_0 != this.gclass1380_2)
			{
				this.gclass1360_1.gclass1380_0 = this.gclass1380_2;
			}
		}
		if (this.method_0() < this.method_2())
		{
			if (this.bool_0)
			{
				if (this.int_0 < GClass1519.int_4 && (GClass567.bool_8 || GClass1519.genum277_0 == (GEnum277)1))
				{
					this.method_1(Math.Min(200.0, this.method_0() + this.double_0 * (GClass567.bool_8 ? GClass1187.double_8 : GClass1519.double_1)));
					if (this.gclass1360_1.list_0.Count == 0)
					{
						this.gclass1360_1.list_0.Add(new GClass1413(GEnum201.Scale, 1.2f, 0.8f, GClass1187.int_2, GClass1187.int_2 + 150, (GEnum264)0));
					}
				}
			}
			else
			{
				this.method_1(Math.Min(200.0, this.method_0() + Math.Abs(this.method_2() - this.method_0()) / 4.0 * GClass1187.double_0));
			}
		}
		else if (this.method_0() > this.method_2())
		{
			this.bool_0 = false;
			this.method_1(Math.Max(0.0, this.method_0() - Math.Abs(this.method_0() - this.method_2()) / 6.0 * GClass1187.double_0));
		}
		this.gclass1362_0.int_3 = (int)Math.Min((double)this.gclass1362_0.int_7, Math.Max(0.0, (double)this.gclass1362_0.int_7 * (this.method_0() / 200.0)));
		this.UpdateMarkerPosition();
	}

	// Token: 0x06002814 RID: 10260 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void Method3946()
	{
	}

	// Token: 0x06002815 RID: 10261 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void SetAlpha(float float_0)
	{
	}

	// Token: 0x06002816 RID: 10262 RVA: 0x0001EFFC File Offset: 0x0001D1FC
	protected virtual void UpdateMarkerPosition()
	{
		this.gclass1360_1.gstruct84_1 = new GStruct84(this.method_8(), this.gclass1360_1.gstruct84_1.Y);
	}

	// Token: 0x06002817 RID: 10263 RVA: 0x000EAF20 File Offset: 0x000E9120
	internal virtual void FadeMarkerColour(GStruct88 gstruct88_0)
	{
		GClass1413 gclass = this.gclass1360_1.list_0.Find(new Predicate<GClass1413>(GClass729.GClass732.instance.method_1));
		if (gclass != null)
		{
			this.gclass1360_1.gstruct88_0 = gclass.gstruct88_1;
			this.gclass1360_1.list_0.Remove(gclass);
		}
		GClass1413 item = new GClass1413(this.gclass1360_1.gstruct88_0, gstruct88_0, GClass1187.int_2, GClass1187.int_2 + 400);
		this.gclass1360_1.list_0.Add(item);
	}

	// Token: 0x06002818 RID: 10264 RVA: 0x000EAFA8 File Offset: 0x000E91A8
	internal virtual void PulseMarker()
	{
		this.gclass1360_1.list_0.RemoveAll((GClass1413 gclass1413_0) => gclass1413_0.genum201_0 == GEnum201.Scale);
		this.gclass1360_1.list_0.Add(new GClass1413(GEnum201.Scale, 1.2f, 0.8f, GClass1187.int_2, GClass1187.int_2 + 150, (GEnum264)0));
	}

	// Token: 0x06002819 RID: 10265 RVA: 0x000EB018 File Offset: 0x000E9218
	internal virtual void AddMarkerBurst()
	{
		if (this.bool_1)
		{
			this.gclass1360_2 = new GClass1360(this.gclass1380_2, (GEnum196)16, GEnum275.Centre, (GEnum263)0, this.gclass1360_1.gstruct84_1, 1f, false, GStruct88.White, null);
			GClass1413 gclass;
			GClass1413 gclass2;
			if (this.gclass1360_1.bool_7)
			{
				this.gclass1360_2.bool_7 = this.gclass1360_1.bool_7;
				gclass = new GClass1413(GEnum201.Fade, 0.5f, 0f, GClass1187.int_2, GClass1187.int_2 + 120, (GEnum264)0);
				gclass2 = new GClass1413(GEnum201.Scale, 1f, 2f, GClass1187.int_2, GClass1187.int_2 + 120, (GEnum264)0);
			}
			else
			{
				gclass = new GClass1413(GEnum201.Fade, 1f, 0f, GClass1187.int_2, GClass1187.int_2 + 120, (GEnum264)0);
				gclass2 = new GClass1413(GEnum201.Scale, 1f, 1.6f, GClass1187.int_2, GClass1187.int_2 + 120, (GEnum264)0);
			}
			gclass2.genum264_0 = (GEnum264)1;
			gclass.genum264_0 = (GEnum264)1;
			this.gclass1360_2.list_0.Add(gclass2);
			this.gclass1360_2.list_0.Add(gclass);
			if (this.gclass1405_0 != null)
			{
				this.gclass1405_0.method_11(this.gclass1360_2);
			}
		}
	}

	// Token: 0x0600281A RID: 10266 RVA: 0x0001F024 File Offset: 0x0001D224
	internal virtual void SetHealth(double double_5)
	{
		this.method_3(Math.Max(0.0, Math.Min(200.0, double_5)));
		this.method_5(double_5);
	}

	// Token: 0x0600281B RID: 10267 RVA: 0x000EB148 File Offset: 0x000E9348
	internal virtual void Drain(double double_5)
	{
		if (GClass567.bool_7 && this.bool_0)
		{
			this.bool_0 = false;
		}
		this.method_5(Math.Max(0.0, this.method_4() - double_5));
		this.method_3(Math.Max(0.0, this.method_2() - double_5));
	}

	// Token: 0x0600281C RID: 10268 RVA: 0x000EB1A4 File Offset: 0x000E93A4
	internal virtual void AddHealth(double double_5)
	{
		if (GClass567.bool_7 && this.bool_0)
		{
			this.bool_0 = false;
		}
		this.method_5(this.method_4() + double_5);
		this.method_3(Math.Max(0.0, Math.Min(200.0, this.method_2() + double_5)));
	}

	// Token: 0x0600281D RID: 10269 RVA: 0x0001F050 File Offset: 0x0001D250
	internal void method_9(double double_5)
	{
		this.method_1(double_5);
	}

	// Token: 0x0600281E RID: 10270 RVA: 0x0001F059 File Offset: 0x0001D259
	internal virtual void ResetToFull()
	{
		this.method_3(200.0);
		this.method_5(200.0);
		this.method_1(0.0);
	}

	// Token: 0x04001CCE RID: 7374
	protected readonly GClass1362 gclass1362_0;

	// Token: 0x04001CCF RID: 7375
	protected internal readonly GClass1360 gclass1360_0;

	// Token: 0x04001CD0 RID: 7376
	protected readonly GClass1360 gclass1360_1;

	// Token: 0x04001CD1 RID: 7377
	protected readonly GClass1380 gclass1380_0;

	// Token: 0x04001CD2 RID: 7378
	protected readonly GClass1380 gclass1380_1;

	// Token: 0x04001CD3 RID: 7379
	protected readonly GClass1380 gclass1380_2;

	// Token: 0x04001CD4 RID: 7380
	protected readonly GClass1405 gclass1405_0;

	// Token: 0x04001CD5 RID: 7381
	protected readonly List<GClass1360> list_0 = new List<GClass1360>();

	// Token: 0x04001CD6 RID: 7382
	internal bool bool_0 = true;

	// Token: 0x04001CD7 RID: 7383
	internal int int_0;

	// Token: 0x04001CD8 RID: 7384
	internal double double_0 = 0.02;

	// Token: 0x04001CD9 RID: 7385
	internal double double_1;

	// Token: 0x04001CDA RID: 7386
	private double double_2;

	// Token: 0x04001CDB RID: 7387
	private double double_3;

	// Token: 0x04001CDC RID: 7388
	private double double_4;

	// Token: 0x04001CDD RID: 7389
	private bool bool_1 = true;

	// Token: 0x04001CDE RID: 7390
	private GClass1360 gclass1360_2;

	// Token: 0x04001CDF RID: 7391
	protected bool bool_2;

	// Token: 0x02000519 RID: 1305
	[Attribute2]
	[Serializable]
	public sealed class GClass732
	{
		// Token: 0x0600281F RID: 10271 RVA: 0x0001E50C File Offset: 0x0001C70C
		internal void method_0(GClass1360 gclass1360_0)
		{
			gclass1360_0.FadeIn(100, (GEnum264)0, 0);
		}

		// Token: 0x06002820 RID: 10272 RVA: 0x0001F088 File Offset: 0x0001D288
		internal bool method_1(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Colour;
		}

		// Token: 0x04001CE0 RID: 7392
		public static readonly GClass729.GClass732 instance = new GClass729.GClass732();

		// Token: 0x04001CE1 RID: 7393
		public static Action<GClass1360> action;

		// Token: 0x04001CE2 RID: 7394
		public static Action<GClass1360> action2;

		// Token: 0x04001CE3 RID: 7395
		public static Predicate<GClass1413> predicate;

		// Token: 0x04001CE4 RID: 7396
		public static Predicate<GClass1413> predicate2;
	}
}
