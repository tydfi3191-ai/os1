using System;
using System.Collections.Generic;
using System.Threading;

// Token: 0x02000A87 RID: 2695
public class GClass1357 : IDisposable, IComparable<GClass1357>
{
	// Token: 0x06004A8C RID: 19084 RVA: 0x000340E2 File Offset: 0x000322E2
	public GClass1357(bool bool_7 = true)
	{
		this.bool_0 = bool_7;
		if (bool_7)
		{
			this.float_3 = 1f;
		}
	}

	// Token: 0x06004A8D RID: 19085 RVA: 0x000090C4 File Offset: 0x000072C4
	internal virtual bool CanBatch()
	{
		return false;
	}

	// Token: 0x06004A8E RID: 19086 RVA: 0x001E36BC File Offset: 0x001E18BC
	internal bool method_0(bool bool_7)
	{
		if (this.bool_2 && !bool_7)
		{
			return false;
		}
		bool flag = this.eventHandler_0 != null;
		if (flag)
		{
			this.eventHandler_0(this, null);
		}
		if (this.gclass1413_0 != null)
		{
			int num = this.gclass1413_0.int_1 - this.gclass1413_0.int_0;
			this.gclass1413_0.int_0 = GClass1187.int_2;
			this.gclass1413_0.int_1 = GClass1187.int_2 + num;
			if (!this.list_0.Contains(this.gclass1413_0))
			{
				this.list_0.Add(this.gclass1413_0);
			}
		}
		return flag;
	}

	// Token: 0x06004A8F RID: 19087 RVA: 0x0003411C File Offset: 0x0003231C
	internal void method_1()
	{
		this.eventHandler_0 = null;
	}

	// Token: 0x06004A90 RID: 19088 RVA: 0x001E3758 File Offset: 0x001E1958
	internal void method_2(EventHandler eventHandler_1)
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

	// Token: 0x06004A91 RID: 19089 RVA: 0x001E3790 File Offset: 0x001E1990
	internal GStruct83 method_3()
	{
		if (!this.method_6())
		{
			return GControl1.smethod_17();
		}
		GStruct83? gstruct = this.nullable_0;
		if (gstruct == null)
		{
			return GClass1405.gclass1405_0.gstruct83_0;
		}
		return gstruct.GetValueOrDefault();
	}

	// Token: 0x06004A92 RID: 19090 RVA: 0x001E37D0 File Offset: 0x001E19D0
	internal GStruct182? method_4()
	{
		return new GStruct182?(this.nullable_1 ?? GClass1405.gclass1405_0.gstruct182_2);
	}

	// Token: 0x06004A93 RID: 19091 RVA: 0x001E3808 File Offset: 0x001E1A08
	internal void method_5(GStruct182? nullable_2)
	{
		this.nullable_1 = nullable_2;
		if (nullable_2 == null)
		{
			this.nullable_0 = null;
			return;
		}
		this.nullable_0 = new GStruct83?(new GStruct83((int)(nullable_2.Value.X * GClass1187.gclass1433_0.method_2()), (int)(nullable_2.Value.Y * GClass1187.gclass1433_0.method_2()), (int)Math.Ceiling((double)(nullable_2.Value.Width * GClass1187.gclass1433_0.method_2())), (int)Math.Ceiling((double)(nullable_2.Value.Height * GClass1187.gclass1433_0.method_2()))));
	}

	// Token: 0x06004A94 RID: 19092 RVA: 0x00034125 File Offset: 0x00032325
	protected bool method_6()
	{
		return GClass1405.gclass1405_0.bool_7 || this.nullable_1 != null;
	}

	// Token: 0x06004A95 RID: 19093 RVA: 0x00034140 File Offset: 0x00032340
	internal virtual bool IsHovered()
	{
		return this.bool_4;
	}

	// Token: 0x06004A96 RID: 19094 RVA: 0x00034148 File Offset: 0x00032348
	internal virtual void SetHovered(bool bool_7)
	{
		if (bool_7 != this.bool_4)
		{
			this.bool_4 = bool_7;
		}
	}

	// Token: 0x06004A97 RID: 19095 RVA: 0x0003415A File Offset: 0x0003235A
	internal bool method_7()
	{
		return this.bool_5;
	}

	// Token: 0x06004A98 RID: 19096 RVA: 0x00034162 File Offset: 0x00032362
	internal void method_8(bool bool_7)
	{
		this.bool_5 = bool_7;
		if (this.bool_5)
		{
			this.SetHovered(false);
		}
	}

	// Token: 0x06004A99 RID: 19097 RVA: 0x0003417A File Offset: 0x0003237A
	protected int method_9()
	{
		if (this.genum263_0 != (GEnum263)0)
		{
			return GClass1519.int_4;
		}
		return GClass1187.int_2;
	}

	// Token: 0x06004A9A RID: 19098 RVA: 0x001E38B0 File Offset: 0x001E1AB0
	public virtual bool Draw()
	{
		if (GClass1486.gclass1491_151)
		{
			GClass740 gclass740_ = GClass1187.gclass740_0;
			if (gclass740_ != null)
			{
				GClass1405 gclass1405_ = gclass740_.gclass1405_0;
				bool flag;
				if (gclass1405_ == null)
				{
					flag = true;
				}
				else
				{
					List<GClass1357> list_ = gclass1405_.list_2;
					flag = !((list_ != null) ? new bool?(list_.Contains(this)) : null).GetValueOrDefault();
				}
				if (!flag)
				{
					goto IL_50;
				}
			}
			return false;
		}
		IL_50:
		return !this.bool_5;
	}

	// Token: 0x06004A9B RID: 19099 RVA: 0x001E3918 File Offset: 0x001E1B18
	public virtual GEnum273 Update()
	{
		if (GClass1486.gclass1491_151)
		{
			GClass740 gclass740_ = GClass1187.gclass740_0;
			if (gclass740_ != null)
			{
				GClass1405 gclass1405_ = gclass740_.gclass1405_0;
				bool flag;
				if (gclass1405_ == null)
				{
					flag = true;
				}
				else
				{
					List<GClass1357> list_ = gclass1405_.list_2;
					flag = !((list_ != null) ? new bool?(list_.Contains(this)) : null).GetValueOrDefault();
				}
				if (!flag)
				{
					goto IL_50;
				}
			}
			return (GEnum273)1;
		}
		IL_50:
		if (this.bool_5)
		{
			return (GEnum273)1;
		}
		return (GEnum273)0;
	}

	// Token: 0x06004A9C RID: 19100 RVA: 0x001E3980 File Offset: 0x001E1B80
	internal void method_10()
	{
		if (this.list_1 != null && this.list_1.Count != 0)
		{
			this.list_0.RemoveAll(new Predicate<GClass1413>(GClass1357.GClass1375.drawableCallbacks.method_0));
			foreach (GClass1423 gclass1423_ in this.list_1)
			{
				this.method_11(gclass1423_);
			}
			return;
		}
	}

	// Token: 0x06004A9D RID: 19101 RVA: 0x001E3A08 File Offset: 0x001E1C08
	internal void method_11(GClass1423 gclass1423_0)
	{
		List<GClass1413> list = gclass1423_0.GenerateTransformations();
		if (list == null)
		{
			return;
		}
		foreach (GClass1413 gparam_ in list)
		{
			this.list_0.Method11157(gparam_);
		}
	}

	// Token: 0x06004A9E RID: 19102 RVA: 0x0003418F File Offset: 0x0003238F
	public int CompareTo(GClass1357 other)
	{
		return this.list_0[0].int_0.CompareTo(other.list_0[0].int_0);
	}

	// Token: 0x06004A9F RID: 19103 RVA: 0x001E3A68 File Offset: 0x001E1C68
	~GClass1357()
	{
		this.ReleaseResources(true);
	}

	// Token: 0x06004AA0 RID: 19104 RVA: 0x000341B8 File Offset: 0x000323B8
	public virtual void Dispose()
	{
		GC.SuppressFinalize(this);
		this.ReleaseResources(false);
	}

	// Token: 0x06004AA1 RID: 19105 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void ReleaseResources(bool bool_7)
	{
	}

	// Token: 0x06004AA2 RID: 19106 RVA: 0x000341C7 File Offset: 0x000323C7
	internal void method_12()
	{
		this.method_15(0, (GEnum264)0, 0);
	}

	// Token: 0x06004AA3 RID: 19107 RVA: 0x000341D2 File Offset: 0x000323D2
	internal void method_13()
	{
		this.FadeIn(0, (GEnum264)0, 0);
	}

	// Token: 0x06004AA4 RID: 19108 RVA: 0x001E3A98 File Offset: 0x001E1C98
	internal void FadeIn(int int_2, GEnum264 genum264_0, int int_3)
	{
		if (this.list_0.Count == 0 && this.float_3 == 1f)
		{
			return;
		}
		object obj = GClass1405.object_0;
		lock (obj)
		{
			this.list_0.RemoveAll((GClass1413 gclass1413_0) => gclass1413_0.genum201_0 == GEnum201.Fade);
		}
		if (1f - this.float_3 >= 1E-45f)
		{
			if (int_2 == 0)
			{
				this.float_3 = 1f;
				return;
			}
			int num = GClass1187.smethod_28(this.genum263_0) + int_3;
			GClass1413 item = new GClass1413(GEnum201.Fade, this.float_3, 1f, num - (int)GClass1187.double_8, num + int_2, genum264_0);
			this.list_0.Add(item);
		}
	}

	// Token: 0x06004AA5 RID: 19109 RVA: 0x001E3B74 File Offset: 0x001E1D74
	internal GClass1413 method_14(int int_2)
	{
		this.float_3 = 0f;
		object obj = GClass1405.object_0;
		lock (obj)
		{
			this.list_0.RemoveAll(new Predicate<GClass1413>(GClass1357.GClass1375.drawableCallbacks.method_1));
		}
		GClass1413 gclass = new GClass1413(GEnum201.Fade, 0f, 1f, GClass1187.smethod_28(this.genum263_0) - (int)GClass1187.double_8, GClass1187.smethod_28(this.genum263_0) + int_2, (GEnum264)0);
		this.list_0.Add(gclass);
		return gclass;
	}

	// Token: 0x06004AA6 RID: 19110 RVA: 0x001E3C14 File Offset: 0x001E1E14
	internal void method_15(int int_2, GEnum264 genum264_0, int int_3)
	{
		if (this.list_0.Count == 0 && this.float_3 == 0f)
		{
			return;
		}
		object obj = GClass1405.object_0;
		lock (obj)
		{
			this.list_0.RemoveAll((GClass1413 gclass1413_0) => gclass1413_0.genum201_0 == GEnum201.Fade);
		}
		if (this.float_3 >= 1E-45f)
		{
			if (int_2 == 0)
			{
				this.float_3 = 0f;
				return;
			}
			int num = GClass1187.smethod_28(this.genum263_0) + int_3;
			GClass1413 item = new GClass1413(GEnum201.Fade, this.float_3, 0f, num - (int)GClass1187.double_8, num + int_2, genum264_0);
			this.list_0.Add(item);
		}
	}

	// Token: 0x06004AA7 RID: 19111 RVA: 0x001E3CE8 File Offset: 0x001E1EE8
	internal GClass1413 method_16(int int_2)
	{
		this.float_3 = 1f;
		object obj = GClass1405.object_0;
		lock (obj)
		{
			this.list_0.RemoveAll(new Predicate<GClass1413>(GClass1357.GClass1375.drawableCallbacks.method_2));
		}
		GClass1413 gclass = new GClass1413(GEnum201.Fade, 1f, 0f, GClass1187.smethod_28(this.genum263_0) - (int)GClass1187.double_8, GClass1187.smethod_28(this.genum263_0) + int_2, (GEnum264)0);
		this.list_0.Add(gclass);
		return gclass;
	}

	// Token: 0x06004AA8 RID: 19112 RVA: 0x000341DD File Offset: 0x000323DD
	internal void method_17(GStruct84 gstruct84_3, int int_2)
	{
		this.method_18(gstruct84_3, int_2, (GEnum264)0);
	}

	// Token: 0x06004AA9 RID: 19113 RVA: 0x001E3D88 File Offset: 0x001E1F88
	internal GClass1413 method_18(GStruct84 gstruct84_3, int int_2, GEnum264 genum264_0)
	{
		object obj = GClass1405.object_0;
		lock (obj)
		{
			this.list_0.RemoveAll(new Predicate<GClass1413>(GClass1357.GClass1375.drawableCallbacks.method_3));
		}
		if (gstruct84_3 == this.gstruct84_1)
		{
			return null;
		}
		if (int_2 == 0)
		{
			this.gstruct84_1 = gstruct84_3;
			return null;
		}
		GClass1413 gclass = new GClass1413(this.gstruct84_1, gstruct84_3, GClass1187.smethod_28(this.genum263_0) - (int)Math.Max(1.0, GClass1187.double_8), GClass1187.smethod_28(this.genum263_0) + int_2, (GEnum264)0);
		gclass.genum264_0 = genum264_0;
		this.list_0.Add(gclass);
		return gclass;
	}

	// Token: 0x06004AAA RID: 19114 RVA: 0x001E3E48 File Offset: 0x001E2048
	internal void method_19(float float_4, int int_2, GEnum264 genum264_0)
	{
		object obj = GClass1405.object_0;
		lock (obj)
		{
			this.list_0.RemoveAll(new Predicate<GClass1413>(GClass1357.GClass1375.drawableCallbacks.method_4));
		}
		if (float_4 != this.gstruct84_1.X)
		{
			if (int_2 == 0)
			{
				this.gstruct84_1.X = float_4;
				return;
			}
			GClass1413 gclass = new GClass1413(GEnum201.MovementX, this.gstruct84_1.X, float_4, GClass1187.smethod_28(this.genum263_0) - (int)Math.Max(1.0, GClass1187.double_8), GClass1187.smethod_28(this.genum263_0) + int_2, (GEnum264)0);
			gclass.genum264_0 = genum264_0;
			this.list_0.Add(gclass);
		}
	}

	// Token: 0x06004AAB RID: 19115 RVA: 0x001E3F14 File Offset: 0x001E2114
	internal void method_20(float float_4, int int_2, GEnum264 genum264_0)
	{
		object obj = GClass1405.object_0;
		lock (obj)
		{
			this.list_0.RemoveAll(new Predicate<GClass1413>(GClass1357.GClass1375.drawableCallbacks.method_5));
		}
		if (float_4 != this.gstruct84_1.Y)
		{
			if (int_2 == 0)
			{
				this.gstruct84_1.Y = float_4;
				return;
			}
			GClass1413 gclass = new GClass1413(GEnum201.MovementY, this.gstruct84_1.Y, float_4, GClass1187.smethod_28(this.genum263_0) - (int)Math.Max(1.0, GClass1187.double_8), GClass1187.smethod_28(this.genum263_0) + int_2, (GEnum264)0);
			gclass.genum264_0 = genum264_0;
			this.list_0.Add(gclass);
		}
	}

	// Token: 0x06004AAC RID: 19116 RVA: 0x001E3FE0 File Offset: 0x001E21E0
	internal void method_21(GStruct84 gstruct84_3, int int_2, GEnum264 genum264_0)
	{
		GClass1413 gclass = this.list_0.Find(new Predicate<GClass1413>(GClass1357.GClass1375.drawableCallbacks.method_6));
		if (gclass != null)
		{
			this.gstruct84_1 = gclass.gstruct84_1;
		}
		object obj = GClass1405.object_0;
		lock (obj)
		{
			this.list_0.RemoveAll(new Predicate<GClass1413>(GClass1357.GClass1375.drawableCallbacks.method_7));
		}
		GClass1413 item = new GClass1413(this.gstruct84_1, this.gstruct84_1 + gstruct84_3, GClass1187.smethod_28(this.genum263_0), GClass1187.smethod_28(this.genum263_0) + int_2, (GEnum264)0)
		{
			genum264_0 = genum264_0,
			byte_0 = 125
		};
		this.list_0.Add(item);
	}

	// Token: 0x06004AAD RID: 19117 RVA: 0x001E40AC File Offset: 0x001E22AC
	internal void method_22(int int_2)
	{
		if (int_2 == 0)
		{
			return;
		}
		foreach (GClass1413 gclass in this.list_0)
		{
			gclass.int_0 += int_2;
			gclass.int_1 += int_2;
		}
	}

	// Token: 0x06004AAE RID: 19118 RVA: 0x001E4118 File Offset: 0x001E2318
	public void method_23(float float_4, int int_2, GEnum264 genum264_0)
	{
		if (this.list_0.Count == 1)
		{
			GClass1413 gclass = this.list_0[0];
			if (gclass.genum201_0 == GEnum201.Fade && gclass.float_1 == float_4 && gclass.int_1 - gclass.int_0 == int_2)
			{
				return;
			}
		}
		object obj = GClass1405.object_0;
		lock (obj)
		{
			this.list_0.RemoveAll((GClass1413 gclass1413_0) => gclass1413_0.genum201_0 == GEnum201.Fade);
		}
		if (this.float_3 != float_4)
		{
			GClass1413 gclass2 = new GClass1413(GEnum201.Fade, this.float_3, (this.gstruct88_0.A != 0) ? ((float)this.gstruct88_0.A / 255f * float_4) : float_4, GClass1187.smethod_28(this.genum263_0) - (int)GClass1187.double_8, GClass1187.smethod_28(this.genum263_0) + int_2, (GEnum264)0);
			gclass2.genum264_0 = genum264_0;
			this.list_0.Add(gclass2);
		}
	}

	// Token: 0x06004AAF RID: 19119 RVA: 0x001E4228 File Offset: 0x001E2428
	public GClass1413 method_24(float float_4, int int_2, GEnum264 genum264_0)
	{
		if (this.list_0.Count == 1)
		{
			GClass1413 gclass = this.list_0[0];
			if (gclass.genum201_0 == GEnum201.Scale && gclass.float_1 == float_4 && gclass.int_1 - gclass.int_0 == int_2)
			{
				return null;
			}
		}
		object obj = GClass1405.object_0;
		lock (obj)
		{
			this.list_0.RemoveAll(new Predicate<GClass1413>(GClass1357.GClass1375.drawableCallbacks.method_8));
		}
		if (this.float_2 == float_4)
		{
			return null;
		}
		GClass1413 gclass2 = new GClass1413(GEnum201.Scale, this.float_2, float_4, GClass1187.smethod_28(this.genum263_0) - (int)GClass1187.double_8, GClass1187.smethod_28(this.genum263_0) + int_2, (GEnum264)0);
		gclass2.genum264_0 = genum264_0;
		this.list_0.Add(gclass2);
		return gclass2;
	}

	// Token: 0x06004AB0 RID: 19120 RVA: 0x001E430C File Offset: 0x001E250C
	public void method_25(float float_4, int int_2, GEnum264 genum264_0)
	{
		if (this.list_0.Count == 1)
		{
			GClass1413 gclass = this.list_0[0];
			if (gclass.genum201_0 == GEnum201.Rotation && gclass.float_1 == float_4 && gclass.int_1 - gclass.int_0 == int_2)
			{
				return;
			}
		}
		object obj = GClass1405.object_0;
		lock (obj)
		{
			this.list_0.RemoveAll(new Predicate<GClass1413>(GClass1357.GClass1375.drawableCallbacks.method_9));
		}
		if (this.float_1 != float_4)
		{
			GClass1413 gclass2 = new GClass1413(GEnum201.Rotation, this.float_1, float_4, GClass1187.smethod_28(this.genum263_0) - (int)GClass1187.double_8, GClass1187.smethod_28(this.genum263_0) + int_2, (GEnum264)0);
			gclass2.genum264_0 = genum264_0;
			this.list_0.Add(gclass2);
		}
	}

	// Token: 0x04003796 RID: 14230
	internal GEnum263 genum263_0;

	// Token: 0x04003797 RID: 14231
	internal float float_0;

	// Token: 0x04003798 RID: 14232
	internal readonly List<GClass1413> list_0 = new List<GClass1413>();

	// Token: 0x04003799 RID: 14233
	internal List<GClass1423> list_1;

	// Token: 0x0400379A RID: 14234
	internal bool bool_0;

	// Token: 0x0400379B RID: 14235
	internal GStruct88 gstruct88_0;

	// Token: 0x0400379C RID: 14236
	internal GStruct84 gstruct84_0;

	// Token: 0x0400379D RID: 14237
	internal object object_0;

	// Token: 0x0400379E RID: 14238
	internal int int_0;

	// Token: 0x0400379F RID: 14239
	internal bool bool_1;

	// Token: 0x040037A0 RID: 14240
	internal bool bool_2;

	// Token: 0x040037A1 RID: 14241
	internal GClass1413 gclass1413_0;

	// Token: 0x040037A2 RID: 14242
	private EventHandler eventHandler_0;

	// Token: 0x040037A3 RID: 14243
	internal float float_1;

	// Token: 0x040037A4 RID: 14244
	internal float float_2;

	// Token: 0x040037A5 RID: 14245
	internal float float_3;

	// Token: 0x040037A6 RID: 14246
	internal GStruct84 gstruct84_1;

	// Token: 0x040037A7 RID: 14247
	internal Class49 class49_0;

	// Token: 0x040037A8 RID: 14248
	internal bool bool_3;

	// Token: 0x040037A9 RID: 14249
	internal GStruct84 gstruct84_2 = GStruct84.One;

	// Token: 0x040037AA RID: 14250
	private GStruct83? nullable_0;

	// Token: 0x040037AB RID: 14251
	private GStruct182? nullable_1;

	// Token: 0x040037AC RID: 14252
	internal int int_1;

	// Token: 0x040037AD RID: 14253
	internal GEnum268 genum268_0 = (GEnum268)2;

	// Token: 0x040037AE RID: 14254
	protected bool bool_4;

	// Token: 0x040037AF RID: 14255
	protected bool bool_5;

	// Token: 0x040037B0 RID: 14256
	internal bool bool_6;

	// Token: 0x02000A88 RID: 2696
	[Serializable]
	public sealed class GClass1375
	{
		// Token: 0x06004AB1 RID: 19121 RVA: 0x000341E9 File Offset: 0x000323E9
		internal bool method_0(GClass1413 gclass1413_0)
		{
			return gclass1413_0.bool_1;
		}

		// Token: 0x06004AB2 RID: 19122 RVA: 0x0001EEA7 File Offset: 0x0001D0A7
		internal bool method_1(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Fade;
		}

		// Token: 0x06004AB3 RID: 19123 RVA: 0x0001EEA7 File Offset: 0x0001D0A7
		internal bool method_2(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Fade;
		}

		// Token: 0x06004AB4 RID: 19124 RVA: 0x000341F1 File Offset: 0x000323F1
		internal bool method_3(GClass1413 gclass1413_0)
		{
			return (gclass1413_0.genum201_0 & GEnum201.Movement) > GEnum201.None;
		}

		// Token: 0x06004AB5 RID: 19125 RVA: 0x000341FE File Offset: 0x000323FE
		internal bool method_4(GClass1413 gclass1413_0)
		{
			return (gclass1413_0.genum201_0 & GEnum201.MovementX) > GEnum201.None;
		}

		// Token: 0x06004AB6 RID: 19126 RVA: 0x0003420F File Offset: 0x0003240F
		internal bool method_5(GClass1413 gclass1413_0)
		{
			return (gclass1413_0.genum201_0 & GEnum201.MovementY) > GEnum201.None;
		}

		// Token: 0x06004AB7 RID: 19127 RVA: 0x00034220 File Offset: 0x00032420
		internal bool method_6(GClass1413 gclass1413_0)
		{
			return gclass1413_0.byte_0 == 125;
		}

		// Token: 0x06004AB8 RID: 19128 RVA: 0x000341F1 File Offset: 0x000323F1
		internal bool method_7(GClass1413 gclass1413_0)
		{
			return (gclass1413_0.genum201_0 & GEnum201.Movement) > GEnum201.None;
		}

		// Token: 0x06004AB9 RID: 19129 RVA: 0x0001D37E File Offset: 0x0001B57E
		internal bool method_8(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Scale;
		}

		// Token: 0x06004ABA RID: 19130 RVA: 0x00020535 File Offset: 0x0001E735
		internal bool method_9(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Rotation;
		}

		// Token: 0x040037B1 RID: 14257
		public static readonly GClass1357.GClass1375 drawableCallbacks = new GClass1357.GClass1375();

		// Token: 0x040037B2 RID: 14258
		public static Predicate<GClass1413> predicate;

		// Token: 0x040037B3 RID: 14259
		public static Predicate<GClass1413> predicate2;

		// Token: 0x040037B4 RID: 14260
		public static Predicate<GClass1413> predicate3;

		// Token: 0x040037B5 RID: 14261
		public static Predicate<GClass1413> predicate4;

		// Token: 0x040037B6 RID: 14262
		public static Predicate<GClass1413> predicate5;

		// Token: 0x040037B7 RID: 14263
		public static Predicate<GClass1413> predicate6;

		// Token: 0x040037B8 RID: 14264
		public static Predicate<GClass1413> predicate7;

		// Token: 0x040037B9 RID: 14265
		public static Predicate<GClass1413> predicate8;

		// Token: 0x040037BA RID: 14266
		public static Predicate<GClass1413> predicate9;

		// Token: 0x040037BB RID: 14267
		public static Predicate<GClass1413> predicate10;

		// Token: 0x040037BC RID: 14268
		public static Predicate<GClass1413> predicate11;

		// Token: 0x040037BD RID: 14269
		public static Predicate<GClass1413> predicate12;

		// Token: 0x040037BE RID: 14270
		public static Predicate<GClass1413> predicate13;

		// Token: 0x040037BF RID: 14271
		public static Predicate<GClass1413> predicate14;
	}
}
