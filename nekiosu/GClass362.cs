using System;
using System.Runtime.CompilerServices;

// Token: 0x02000287 RID: 647
public abstract class GClass362 : GInterface28
{
	// Token: 0x060013F5 RID: 5109 RVA: 0x00012CAF File Offset: 0x00010EAF
	public GClass362()
	{
		this.SetFlag2902_3661(true);
	}

	// Token: 0x060013F6 RID: 5110 RVA: 0x00012CC9 File Offset: 0x00010EC9
	public string GetName()
	{
		return this.name;
	}

	// Token: 0x060013F7 RID: 5111 RVA: 0x00012CD1 File Offset: 0x00010ED1
	public void SetName(string string_0)
	{
		this.name = string_0;
	}

	// Token: 0x060013F8 RID: 5112
	public abstract int GetNumber6509_8337();

	// Token: 0x060013F9 RID: 5113
	public abstract void Method8338(int int_0);

	// Token: 0x060013FA RID: 5114
	public abstract int Method8340();

	// Token: 0x060013FB RID: 5115
	public abstract int GetNumber6512_8339();

	// Token: 0x060013FC RID: 5116
	public abstract object[] Method8341();

	// Token: 0x060013FD RID: 5117
	public abstract GClass347 GetRecoveredType12856513_8342();

	// Token: 0x060013FE RID: 5118
	public abstract void Method8343();

	// Token: 0x060013FF RID: 5119
	public abstract void Method8344(bool bool_0);

	// Token: 0x06001400 RID: 5120
	public abstract bool Method8345(int int_0);

	// Token: 0x06001401 RID: 5121
	[CompilerGenerated]
	public abstract void Method8346(GDelegate52 gdelegate52_0);

	// Token: 0x06001402 RID: 5122
	[CompilerGenerated]
	public abstract void Method8347(GDelegate52 gdelegate52_0);

	// Token: 0x06001403 RID: 5123
	internal abstract void Enqueue(GClass351 gclass351_0);

	// Token: 0x06001404 RID: 5124 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void OnBeforeEnqueue()
	{
	}

	// Token: 0x06001405 RID: 5125 RVA: 0x00012CDA File Offset: 0x00010EDA
	public virtual void Method8344()
	{
		this.Method8344(false);
	}

	// Token: 0x06001406 RID: 5126 RVA: 0x00012CE3 File Offset: 0x00010EE3
	public void Method8345()
	{
		this.Method8345(-1);
	}

	// Token: 0x06001407 RID: 5127 RVA: 0x00012CED File Offset: 0x00010EED
	public bool Method8345(TimeSpan timeSpan_0)
	{
		return this.Method8345((int)timeSpan_0.TotalMilliseconds);
	}

	// Token: 0x06001408 RID: 5128 RVA: 0x00012CFD File Offset: 0x00010EFD
	[CompilerGenerated]
	public bool GetFlag2902_3660()
	{
		return this.flag4;
	}

	// Token: 0x06001409 RID: 5129 RVA: 0x00012D05 File Offset: 0x00010F05
	protected void SetFlag2902_3661(bool bool_0)
	{
		this.flag4 = bool_0;
	}

	// Token: 0x0600140A RID: 5130 RVA: 0x000723A8 File Offset: 0x000705A8
	public GInterface29 Method36622(GDelegate51 gdelegate51_0)
	{
		GClass351 gclass = GClass360.Method8759(this, this.GetRecoveredType12856513_8342(), gdelegate51_0);
		this.Enqueue(gclass);
		return gclass.GetRecoveredType244710407_13468();
	}

	// Token: 0x0600140B RID: 5131 RVA: 0x000723D0 File Offset: 0x000705D0
	public GInterface29 Method36622(GDelegate51 gdelegate51_0, GEnum59 genum59_0)
	{
		this.OnBeforeEnqueue();
		GClass351 gclass = GClass360.Method8759(this, this.GetRecoveredType12856513_8342(), gdelegate51_0, genum59_0);
		this.Enqueue(gclass);
		return gclass.GetRecoveredType244710407_13468();
	}

	// Token: 0x0600140C RID: 5132 RVA: 0x00072400 File Offset: 0x00070600
	public GInterface29 Method36622(GClass361 gclass361_0, GDelegate51 gdelegate51_0)
	{
		this.OnBeforeEnqueue();
		GClass351 gclass = GClass360.Method8759(this, this.GetRecoveredType12856513_8342(), gclass361_0, gdelegate51_0);
		this.Enqueue(gclass);
		return gclass.GetRecoveredType244710407_13468();
	}

	// Token: 0x0600140D RID: 5133 RVA: 0x00072430 File Offset: 0x00070630
	public GInterface29 Method36622(GDelegate51 gdelegate51_0, object object_0)
	{
		GClass351 gclass = GClass360.Method8759(this, this.GetRecoveredType12856513_8342(), gdelegate51_0, object_0);
		this.Enqueue(gclass);
		return gclass.GetRecoveredType244710407_13468();
	}

	// Token: 0x0600140E RID: 5134 RVA: 0x0007245C File Offset: 0x0007065C
	public GInterface29 Method36622(GDelegate51 gdelegate51_0, object object_0, GEnum59 genum59_0)
	{
		this.OnBeforeEnqueue();
		GClass351 gclass = GClass360.Method8759(this, this.GetRecoveredType12856513_8342(), gdelegate51_0, object_0, genum59_0);
		this.Enqueue(gclass);
		return gclass.GetRecoveredType244710407_13468();
	}

	// Token: 0x0600140F RID: 5135 RVA: 0x0007248C File Offset: 0x0007068C
	public GInterface29 Method36622(GClass361 gclass361_0, GDelegate51 gdelegate51_0, object object_0)
	{
		this.OnBeforeEnqueue();
		GClass351 gclass = GClass360.Method8759(this, this.GetRecoveredType12856513_8342(), gclass361_0, gdelegate51_0, object_0);
		this.Enqueue(gclass);
		return gclass.GetRecoveredType244710407_13468();
	}

	// Token: 0x06001410 RID: 5136 RVA: 0x000724BC File Offset: 0x000706BC
	public GInterface29 Method36622(GDelegate51 gdelegate51_0, object object_0, GDelegate53 gdelegate53_0)
	{
		this.OnBeforeEnqueue();
		GClass351 gclass = GClass360.Method8759(this, this.GetRecoveredType12856513_8342(), gdelegate51_0, object_0, gdelegate53_0);
		this.Enqueue(gclass);
		return gclass.GetRecoveredType244710407_13468();
	}

	// Token: 0x06001411 RID: 5137 RVA: 0x000724EC File Offset: 0x000706EC
	public GInterface29 Method36622(GDelegate51 gdelegate51_0, object object_0, GDelegate53 gdelegate53_0, GEnum59 genum59_0)
	{
		this.OnBeforeEnqueue();
		GClass351 gclass = GClass360.Method8759(this, this.GetRecoveredType12856513_8342(), gdelegate51_0, object_0, gdelegate53_0, genum59_0);
		this.Enqueue(gclass);
		return gclass.GetRecoveredType244710407_13468();
	}

	// Token: 0x06001412 RID: 5138 RVA: 0x00072520 File Offset: 0x00070720
	public GInterface29 Method36622(GDelegate51 gdelegate51_0, object object_0, GDelegate53 gdelegate53_0, GEnum58 genum58_0)
	{
		this.OnBeforeEnqueue();
		GClass351 gclass = GClass360.Method8759(this, this.GetRecoveredType12856513_8342(), gdelegate51_0, object_0, gdelegate53_0, genum58_0);
		this.Enqueue(gclass);
		return gclass.GetRecoveredType244710407_13468();
	}

	// Token: 0x06001413 RID: 5139 RVA: 0x00072554 File Offset: 0x00070754
	public GInterface29 Method36622(GDelegate51 gdelegate51_0, object object_0, GDelegate53 gdelegate53_0, GEnum58 genum58_0, GEnum59 genum59_0)
	{
		this.OnBeforeEnqueue();
		GClass351 gclass = GClass360.Method8759(this, this.GetRecoveredType12856513_8342(), gdelegate51_0, object_0, gdelegate53_0, genum58_0, genum59_0);
		this.Enqueue(gclass);
		return gclass.GetRecoveredType244710407_13468();
	}

	// Token: 0x06001414 RID: 5140 RVA: 0x00072588 File Offset: 0x00070788
	public GInterface29 Method36622(Action action_0, GEnum59 genum59_0 = (GEnum59)2)
	{
		GClass362.GClass371 actionClosure = new GClass362.GClass371();
		actionClosure.action = action_0;
		this.OnBeforeEnqueue();
		GClass351 gclass = GClass360.Method8759(this, this.GetRecoveredType12856513_8342(), delegate(object object_0)
		{
			actionClosure.action();
			return null;
		}, genum59_0);
		this.Enqueue(gclass);
		return gclass.GetRecoveredType244710407_13468();
	}

	// Token: 0x06001415 RID: 5141 RVA: 0x000725E0 File Offset: 0x000707E0
	public GInterface29 Method36622<T>(Action<T> action_0, T gparam_0, GEnum59 genum59_0 = (GEnum59)2)
	{
		GClass362.GClass370<T> CS_0024_003C_003E8__locals5 = new GClass362.GClass370<T>();
		CS_0024_003C_003E8__locals5._action2891 = action_0;
		CS_0024_003C_003E8__locals5._item2892 = gparam_0;
		this.OnBeforeEnqueue();
		GClass347 recoveredType12856513_ = this.GetRecoveredType12856513_8342();
		GDelegate51 gdelegate51_ = delegate(object object_0)
		{
			CS_0024_003C_003E8__locals5._action2891(CS_0024_003C_003E8__locals5._item2892);
			return null;
		};
		object[] object_;
		if (this.GetRecoveredType12856513_8342().GetFlag5794_7502())
		{
			(object_ = new object[1])[0] = CS_0024_003C_003E8__locals5._item2892;
		}
		else
		{
			object_ = null;
		}
		GClass351 gclass = GClass360.Method8759(this, recoveredType12856513_, gdelegate51_, object_, genum59_0);
		this.Enqueue(gclass);
		return gclass.GetRecoveredType244710407_13468();
	}

	// Token: 0x06001416 RID: 5142 RVA: 0x0007266C File Offset: 0x0007086C
	public GInterface29 Method36622<T1, T2>(Action<T1, T2> action_0, T1 gparam_0, T2 gparam_1, GEnum59 genum59_0 = (GEnum59)2)
	{
		GClass362.GClass373<T1, T2> CS_0024_003C_003E8__locals8 = new GClass362.GClass373<T1, T2>();
		CS_0024_003C_003E8__locals8._action2895 = action_0;
		CS_0024_003C_003E8__locals8._item2896 = gparam_0;
		CS_0024_003C_003E8__locals8._item2897 = gparam_1;
		this.OnBeforeEnqueue();
		GClass347 recoveredType12856513_ = this.GetRecoveredType12856513_8342();
		GDelegate51 gdelegate51_ = delegate(object object_0)
		{
			CS_0024_003C_003E8__locals8._action2895(CS_0024_003C_003E8__locals8._item2896, CS_0024_003C_003E8__locals8._item2897);
			return null;
		};
		object object_;
		if (this.GetRecoveredType12856513_8342().GetFlag5794_7502())
		{
			object[] array = new object[2];
			array[0] = CS_0024_003C_003E8__locals8._item2896;
			object_ = array;
			array[1] = CS_0024_003C_003E8__locals8._item2897;
		}
		else
		{
			object_ = null;
		}
		GClass351 gclass = GClass360.Method8759(this, recoveredType12856513_, gdelegate51_, object_, genum59_0);
		this.Enqueue(gclass);
		return gclass.GetRecoveredType244710407_13468();
	}

	// Token: 0x06001417 RID: 5143 RVA: 0x00072718 File Offset: 0x00070918
	public GInterface29 Method36622<T1, T2, T3>(Action<T1, T2, T3> action_0, T1 gparam_0, T2 gparam_1, T3 gparam_2, GEnum59 genum59_0 = (GEnum59)2)
	{
		GClass362.GClass368<T1, T2, T3> CS_0024_003C_003E8__locals11 = new GClass362.GClass368<T1, T2, T3>();
		CS_0024_003C_003E8__locals11._action2883 = action_0;
		CS_0024_003C_003E8__locals11._item2884 = gparam_0;
		CS_0024_003C_003E8__locals11._item2885 = gparam_1;
		CS_0024_003C_003E8__locals11._item2886 = gparam_2;
		this.OnBeforeEnqueue();
		GClass347 recoveredType12856513_ = this.GetRecoveredType12856513_8342();
		GDelegate51 gdelegate51_ = delegate(object object_0)
		{
			CS_0024_003C_003E8__locals11._action2883(CS_0024_003C_003E8__locals11._item2884, CS_0024_003C_003E8__locals11._item2885, CS_0024_003C_003E8__locals11._item2886);
			return null;
		};
		object object_;
		if (this.GetRecoveredType12856513_8342().GetFlag5794_7502())
		{
			object[] array = new object[3];
			array[0] = CS_0024_003C_003E8__locals11._item2884;
			array[1] = CS_0024_003C_003E8__locals11._item2885;
			object_ = array;
			array[2] = CS_0024_003C_003E8__locals11._item2886;
		}
		else
		{
			object_ = null;
		}
		GClass351 gclass = GClass360.Method8759(this, recoveredType12856513_, gdelegate51_, object_, genum59_0);
		this.Enqueue(gclass);
		return gclass.GetRecoveredType244710407_13468();
	}

	// Token: 0x06001418 RID: 5144 RVA: 0x000727E4 File Offset: 0x000709E4
	public GInterface29 Method36622<T1, T2, T3, T4>(Action<T1, T2, T3, T4> action_0, T1 gparam_0, T2 gparam_1, T3 gparam_2, T4 gparam_3, GEnum59 genum59_0 = (GEnum59)2)
	{
		GClass362.GClass366<T1, T2, T3, T4> CS_0024_003C_003E8__locals14 = new GClass362.GClass366<T1, T2, T3, T4>();
		CS_0024_003C_003E8__locals14._action2876 = action_0;
		CS_0024_003C_003E8__locals14._item2877 = gparam_0;
		CS_0024_003C_003E8__locals14._item2878 = gparam_1;
		CS_0024_003C_003E8__locals14._item2879 = gparam_2;
		CS_0024_003C_003E8__locals14._item2880 = gparam_3;
		this.OnBeforeEnqueue();
		GClass347 recoveredType12856513_ = this.GetRecoveredType12856513_8342();
		GDelegate51 gdelegate51_ = delegate(object object_0)
		{
			CS_0024_003C_003E8__locals14._action2876(CS_0024_003C_003E8__locals14._item2877, CS_0024_003C_003E8__locals14._item2878, CS_0024_003C_003E8__locals14._item2879, CS_0024_003C_003E8__locals14._item2880);
			return null;
		};
		object object_;
		if (this.GetRecoveredType12856513_8342().GetFlag5794_7502())
		{
			object[] array = new object[4];
			array[0] = CS_0024_003C_003E8__locals14._item2877;
			array[1] = CS_0024_003C_003E8__locals14._item2878;
			array[2] = CS_0024_003C_003E8__locals14._item2879;
			object_ = array;
			array[3] = CS_0024_003C_003E8__locals14._item2880;
		}
		else
		{
			object_ = null;
		}
		GClass351 gclass = GClass360.Method8759(this, recoveredType12856513_, gdelegate51_, object_, genum59_0);
		this.Enqueue(gclass);
		return gclass.GetRecoveredType244710407_13468();
	}

	// Token: 0x06001419 RID: 5145 RVA: 0x000728D0 File Offset: 0x00070AD0
	public GInterface31<TResult> Method36622<TResult>(Func<TResult> func_0, GEnum59 genum59_0 = (GEnum59)2)
	{
		GClass362.GClass372<TResult> actionClosure = new GClass362.GClass372<TResult>();
		actionClosure._func2894 = func_0;
		this.OnBeforeEnqueue();
		GClass351 gclass = GClass360.Method8759(this, this.GetRecoveredType12856513_8342(), (object object_0) => actionClosure._func2894(), genum59_0);
		this.Enqueue(gclass);
		return new GClass340<TResult>(gclass.GetRecoveredType244710407_13468());
	}

	// Token: 0x0600141A RID: 5146 RVA: 0x0007292C File Offset: 0x00070B2C
	public GInterface31<TResult> Method36622<T, TResult>(Func<T, TResult> func_0, T gparam_0, GEnum59 genum59_0 = (GEnum59)2)
	{
		GClass362.GClass367<T, TResult> CS_0024_003C_003E8__locals5 = new GClass362.GClass367<T, TResult>();
		CS_0024_003C_003E8__locals5._func2881 = func_0;
		CS_0024_003C_003E8__locals5._item2882 = gparam_0;
		this.OnBeforeEnqueue();
		GClass347 recoveredType12856513_ = this.GetRecoveredType12856513_8342();
		GDelegate51 gdelegate51_ = (object object_0) => CS_0024_003C_003E8__locals5._func2881(CS_0024_003C_003E8__locals5._item2882);
		object[] object_;
		if (this.GetRecoveredType12856513_8342().GetFlag5794_7502())
		{
			(object_ = new object[1])[0] = CS_0024_003C_003E8__locals5._item2882;
		}
		else
		{
			object_ = null;
		}
		GClass351 gclass = GClass360.Method8759(this, recoveredType12856513_, gdelegate51_, object_, genum59_0);
		this.Enqueue(gclass);
		return new GClass340<TResult>(gclass.GetRecoveredType244710407_13468());
	}

	// Token: 0x0600141B RID: 5147 RVA: 0x000729C0 File Offset: 0x00070BC0
	public GInterface31<TResult> Method36622<T1, T2, TResult>(Func<T1, T2, TResult> func_0, T1 gparam_0, T2 gparam_1, GEnum59 genum59_0 = (GEnum59)2)
	{
		GClass362.GClass374<T1, T2, TResult> CS_0024_003C_003E8__locals8 = new GClass362.GClass374<T1, T2, TResult>();
		CS_0024_003C_003E8__locals8._func2898 = func_0;
		CS_0024_003C_003E8__locals8._item2899 = gparam_0;
		CS_0024_003C_003E8__locals8._item2900 = gparam_1;
		this.OnBeforeEnqueue();
		GClass347 recoveredType12856513_ = this.GetRecoveredType12856513_8342();
		GDelegate51 gdelegate51_ = (object object_0) => CS_0024_003C_003E8__locals8._func2898(CS_0024_003C_003E8__locals8._item2899, CS_0024_003C_003E8__locals8._item2900);
		object object_;
		if (this.GetRecoveredType12856513_8342().GetFlag5794_7502())
		{
			object[] array = new object[2];
			array[0] = CS_0024_003C_003E8__locals8._item2899;
			object_ = array;
			array[1] = CS_0024_003C_003E8__locals8._item2900;
		}
		else
		{
			object_ = null;
		}
		GClass351 gclass = GClass360.Method8759(this, recoveredType12856513_, gdelegate51_, object_, genum59_0);
		this.Enqueue(gclass);
		return new GClass340<TResult>(gclass.GetRecoveredType244710407_13468());
	}

	// Token: 0x0600141C RID: 5148 RVA: 0x00072A74 File Offset: 0x00070C74
	public GInterface31<TResult> Method36622<T1, T2, T3, TResult>(Func<T1, T2, T3, TResult> func_0, T1 gparam_0, T2 gparam_1, T3 gparam_2, GEnum59 genum59_0 = (GEnum59)2)
	{
		GClass362.GClass369<T1, T2, T3, TResult> CS_0024_003C_003E8__locals11 = new GClass362.GClass369<T1, T2, T3, TResult>();
		CS_0024_003C_003E8__locals11._func2887 = func_0;
		CS_0024_003C_003E8__locals11._item2888 = gparam_0;
		CS_0024_003C_003E8__locals11._item2889 = gparam_1;
		CS_0024_003C_003E8__locals11._item2890 = gparam_2;
		this.OnBeforeEnqueue();
		GClass347 recoveredType12856513_ = this.GetRecoveredType12856513_8342();
		GDelegate51 gdelegate51_ = (object object_0) => CS_0024_003C_003E8__locals11._func2887(CS_0024_003C_003E8__locals11._item2888, CS_0024_003C_003E8__locals11._item2889, CS_0024_003C_003E8__locals11._item2890);
		object object_;
		if (this.GetRecoveredType12856513_8342().GetFlag5794_7502())
		{
			object[] array = new object[3];
			array[0] = CS_0024_003C_003E8__locals11._item2888;
			array[1] = CS_0024_003C_003E8__locals11._item2889;
			object_ = array;
			array[2] = CS_0024_003C_003E8__locals11._item2890;
		}
		else
		{
			object_ = null;
		}
		GClass351 gclass = GClass360.Method8759(this, recoveredType12856513_, gdelegate51_, object_, genum59_0);
		this.Enqueue(gclass);
		return new GClass340<TResult>(gclass.GetRecoveredType244710407_13468());
	}

	// Token: 0x0600141D RID: 5149 RVA: 0x00072B48 File Offset: 0x00070D48
	public GInterface31<TResult> Method36622<T1, T2, T3, T4, TResult>(Func<T1, T2, T3, T4, TResult> func_0, T1 gparam_0, T2 gparam_1, T3 gparam_2, T4 gparam_3, GEnum59 genum59_0 = (GEnum59)2)
	{
		GClass362.GClass365<T1, T2, T3, T4, TResult> CS_0024_003C_003E8__locals14 = new GClass362.GClass365<T1, T2, T3, T4, TResult>();
		CS_0024_003C_003E8__locals14._func2871 = func_0;
		CS_0024_003C_003E8__locals14._item2872 = gparam_0;
		CS_0024_003C_003E8__locals14._item2873 = gparam_1;
		CS_0024_003C_003E8__locals14._item2874 = gparam_2;
		CS_0024_003C_003E8__locals14._item2875 = gparam_3;
		this.OnBeforeEnqueue();
		GClass347 recoveredType12856513_ = this.GetRecoveredType12856513_8342();
		GDelegate51 gdelegate51_ = (object object_0) => CS_0024_003C_003E8__locals14._func2871(CS_0024_003C_003E8__locals14._item2872, CS_0024_003C_003E8__locals14._item2873, CS_0024_003C_003E8__locals14._item2874, CS_0024_003C_003E8__locals14._item2875);
		object object_;
		if (this.GetRecoveredType12856513_8342().GetFlag5794_7502())
		{
			object[] array = new object[4];
			array[0] = CS_0024_003C_003E8__locals14._item2872;
			array[1] = CS_0024_003C_003E8__locals14._item2873;
			array[2] = CS_0024_003C_003E8__locals14._item2874;
			object_ = array;
			array[3] = CS_0024_003C_003E8__locals14._item2875;
		}
		else
		{
			object_ = null;
		}
		GClass351 gclass = GClass360.Method8759(this, recoveredType12856513_, gdelegate51_, object_, genum59_0);
		this.Enqueue(gclass);
		return new GClass340<TResult>(gclass.GetRecoveredType244710407_13468());
	}

	// Token: 0x0400095E RID: 2398
	private string name = "WorkItemsGroupBase";

	// Token: 0x0400095F RID: 2399
	private bool flag4;

	// Token: 0x02000288 RID: 648
	public sealed class GClass365<TItem, TItem2, TItem3, TItem4, TItem5>
	{
		// Token: 0x0600141E RID: 5150 RVA: 0x00012D0E File Offset: 0x00010F0E
		internal object Method3632(object object_0)
		{
			return this._func2871(this._item2872, this._item2873, this._item2874, this._item2875);
		}

		// Token: 0x04000960 RID: 2400
		public Func<TItem, TItem2, TItem3, TItem4, TItem5> _func2871;

		// Token: 0x04000961 RID: 2401
		public TItem _item2872;

		// Token: 0x04000962 RID: 2402
		public TItem2 _item2873;

		// Token: 0x04000963 RID: 2403
		public TItem3 _item2874;

		// Token: 0x04000964 RID: 2404
		public TItem4 _item2875;
	}

	// Token: 0x02000289 RID: 649
	public sealed class GClass366<TItem, TItem2, TItem3, TItem4>
	{
		// Token: 0x06001420 RID: 5152 RVA: 0x00012D38 File Offset: 0x00010F38
		internal object Method3633(object object_0)
		{
			this._action2876(this._item2877, this._item2878, this._item2879, this._item2880);
			return null;
		}

		// Token: 0x04000965 RID: 2405
		public Action<TItem, TItem2, TItem3, TItem4> _action2876;

		// Token: 0x04000966 RID: 2406
		public TItem _item2877;

		// Token: 0x04000967 RID: 2407
		public TItem2 _item2878;

		// Token: 0x04000968 RID: 2408
		public TItem3 _item2879;

		// Token: 0x04000969 RID: 2409
		public TItem4 _item2880;
	}

	// Token: 0x0200028A RID: 650
	public sealed class GClass367<TItem, TItem2>
	{
		// Token: 0x06001422 RID: 5154 RVA: 0x00012D5E File Offset: 0x00010F5E
		internal object Method3634(object object_0)
		{
			return this._func2881(this._item2882);
		}

		// Token: 0x0400096A RID: 2410
		public Func<TItem, TItem2> _func2881;

		// Token: 0x0400096B RID: 2411
		public TItem _item2882;
	}

	// Token: 0x0200028B RID: 651
	public sealed class GClass368<TItem, TItem2, TItem3>
	{
		// Token: 0x06001424 RID: 5156 RVA: 0x00012D76 File Offset: 0x00010F76
		internal object Method3635(object object_0)
		{
			this._action2883(this._item2884, this._item2885, this._item2886);
			return null;
		}

		// Token: 0x0400096C RID: 2412
		public Action<TItem, TItem2, TItem3> _action2883;

		// Token: 0x0400096D RID: 2413
		public TItem _item2884;

		// Token: 0x0400096E RID: 2414
		public TItem2 _item2885;

		// Token: 0x0400096F RID: 2415
		public TItem3 _item2886;
	}

	// Token: 0x0200028C RID: 652
	public sealed class GClass369<TItem, TItem2, TItem3, TItem4>
	{
		// Token: 0x06001426 RID: 5158 RVA: 0x00012D96 File Offset: 0x00010F96
		internal object Method3636(object object_0)
		{
			return this._func2887(this._item2888, this._item2889, this._item2890);
		}

		// Token: 0x04000970 RID: 2416
		public Func<TItem, TItem2, TItem3, TItem4> _func2887;

		// Token: 0x04000971 RID: 2417
		public TItem _item2888;

		// Token: 0x04000972 RID: 2418
		public TItem2 _item2889;

		// Token: 0x04000973 RID: 2419
		public TItem3 _item2890;
	}

	// Token: 0x0200028D RID: 653
	public sealed class GClass370<TItem>
	{
		// Token: 0x06001428 RID: 5160 RVA: 0x00012DBA File Offset: 0x00010FBA
		internal object Method3637(object object_0)
		{
			this._action2891(this._item2892);
			return null;
		}

		// Token: 0x04000974 RID: 2420
		public Action<TItem> _action2891;

		// Token: 0x04000975 RID: 2421
		public TItem _item2892;
	}

	// Token: 0x0200028E RID: 654
	public sealed class GClass371
	{
		// Token: 0x0600142A RID: 5162 RVA: 0x00012DCE File Offset: 0x00010FCE
		internal object InvokeAction(object object_0)
		{
			this.action();
			return null;
		}

		// Token: 0x04000976 RID: 2422
		public Action action;
	}

	// Token: 0x0200028F RID: 655
	public sealed class GClass372<TItem>
	{
		// Token: 0x0600142C RID: 5164 RVA: 0x00012DDC File Offset: 0x00010FDC
		internal object Method3639(object object_0)
		{
			return this._func2894();
		}

		// Token: 0x04000977 RID: 2423
		public Func<TItem> _func2894;
	}

	// Token: 0x02000290 RID: 656
	public sealed class GClass373<TItem, TItem2>
	{
		// Token: 0x0600142E RID: 5166 RVA: 0x00012DEE File Offset: 0x00010FEE
		internal object Method3640(object object_0)
		{
			this._action2895(this._item2896, this._item2897);
			return null;
		}

		// Token: 0x04000978 RID: 2424
		public Action<TItem, TItem2> _action2895;

		// Token: 0x04000979 RID: 2425
		public TItem _item2896;

		// Token: 0x0400097A RID: 2426
		public TItem2 _item2897;
	}

	// Token: 0x02000291 RID: 657
	public sealed class GClass374<TItem, TItem2, TItem3>
	{
		// Token: 0x06001430 RID: 5168 RVA: 0x00012E08 File Offset: 0x00011008
		internal object Method3641(object object_0)
		{
			return this._func2898(this._item2899, this._item2900);
		}

		// Token: 0x0400097B RID: 2427
		public Func<TItem, TItem2, TItem3> _func2898;

		// Token: 0x0400097C RID: 2428
		public TItem _item2899;

		// Token: 0x0400097D RID: 2429
		public TItem2 _item2900;
	}
}
