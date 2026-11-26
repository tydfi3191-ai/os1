using System;
using System.Threading;

// Token: 0x02000258 RID: 600
public sealed class GClass340<TItem> : GInterface31<TItem>, GInterface32, GInterface34
{
	// Token: 0x06001248 RID: 4680 RVA: 0x00011FC3 File Offset: 0x000101C3
	public GClass340(GInterface29 ginterface29_0)
	{
		this._recoveredType03461476 = ginterface29_0;
	}

	// Token: 0x06001249 RID: 4681 RVA: 0x00011FD2 File Offset: 0x000101D2
	public TItem Method134252()
	{
		return (TItem)((object)this._recoveredType03461476.Method134252());
	}

	// Token: 0x0600124A RID: 4682 RVA: 0x00011FE4 File Offset: 0x000101E4
	public TItem Method134252(int int_0, bool bool_0)
	{
		return (TItem)((object)this._recoveredType03461476.Method134252(int_0, bool_0));
	}

	// Token: 0x0600124B RID: 4683 RVA: 0x00011FF8 File Offset: 0x000101F8
	public TItem Method134252(TimeSpan timeSpan_0, bool bool_0)
	{
		return (TItem)((object)this._recoveredType03461476.Method134252(timeSpan_0, bool_0));
	}

	// Token: 0x0600124C RID: 4684 RVA: 0x0001200C File Offset: 0x0001020C
	public TItem Method134252(int int_0, bool bool_0, WaitHandle waitHandle_0)
	{
		return (TItem)((object)this._recoveredType03461476.Method134252(int_0, bool_0, waitHandle_0));
	}

	// Token: 0x0600124D RID: 4685 RVA: 0x00012021 File Offset: 0x00010221
	public TItem Method134252(TimeSpan timeSpan_0, bool bool_0, WaitHandle waitHandle_0)
	{
		return (TItem)((object)this._recoveredType03461476.Method134252(timeSpan_0, bool_0, waitHandle_0));
	}

	// Token: 0x0600124E RID: 4686 RVA: 0x00012036 File Offset: 0x00010236
	public TItem Method134252(out Exception exception_0)
	{
		return (TItem)((object)this._recoveredType03461476.Method134252(out exception_0));
	}

	// Token: 0x0600124F RID: 4687 RVA: 0x00012049 File Offset: 0x00010249
	public TItem Method134252(int int_0, bool bool_0, out Exception exception_0)
	{
		return (TItem)((object)this._recoveredType03461476.Method134252(int_0, bool_0, out exception_0));
	}

	// Token: 0x06001250 RID: 4688 RVA: 0x0001205E File Offset: 0x0001025E
	public TItem Method134252(TimeSpan timeSpan_0, bool bool_0, out Exception exception_0)
	{
		return (TItem)((object)this._recoveredType03461476.Method134252(timeSpan_0, bool_0, out exception_0));
	}

	// Token: 0x06001251 RID: 4689 RVA: 0x00012073 File Offset: 0x00010273
	public TItem Method134252(int int_0, bool bool_0, WaitHandle waitHandle_0, out Exception exception_0)
	{
		return (TItem)((object)this._recoveredType03461476.Method134252(int_0, bool_0, waitHandle_0, out exception_0));
	}

	// Token: 0x06001252 RID: 4690 RVA: 0x0001208A File Offset: 0x0001028A
	public TItem Method134252(TimeSpan timeSpan_0, bool bool_0, WaitHandle waitHandle_0, out Exception exception_0)
	{
		return (TItem)((object)this._recoveredType03461476.Method134252(timeSpan_0, bool_0, waitHandle_0, out exception_0));
	}

	// Token: 0x06001253 RID: 4691 RVA: 0x000120A1 File Offset: 0x000102A1
	public bool Method13423()
	{
		return this._recoveredType03461476.Method13423();
	}

	// Token: 0x06001254 RID: 4692 RVA: 0x000120AE File Offset: 0x000102AE
	public bool Method13424()
	{
		return this._recoveredType03461476.Method13424();
	}

	// Token: 0x06001255 RID: 4693 RVA: 0x000120BB File Offset: 0x000102BB
	public object GetValue10400_13437()
	{
		return this._recoveredType03461476.GetValue10400_13437();
	}

	// Token: 0x06001256 RID: 4694 RVA: 0x000120C8 File Offset: 0x000102C8
	public bool Method134352()
	{
		return this._recoveredType03461476.Method134352();
	}

	// Token: 0x06001257 RID: 4695 RVA: 0x000120D5 File Offset: 0x000102D5
	public bool Method134352(bool bool_0)
	{
		return this._recoveredType03461476.Method134352(bool_0);
	}

	// Token: 0x06001258 RID: 4696 RVA: 0x000120E3 File Offset: 0x000102E3
	public GEnum59 Method13438()
	{
		return this._recoveredType03461476.Method13438();
	}

	// Token: 0x06001259 RID: 4697 RVA: 0x000120F0 File Offset: 0x000102F0
	public TItem Method13439()
	{
		return (TItem)((object)this._recoveredType03461476.Method13439());
	}

	// Token: 0x0600125A RID: 4698 RVA: 0x00012102 File Offset: 0x00010302
	public object GetException10403_13440()
	{
		return this._recoveredType03461476.GetException10403_13440();
	}

	// Token: 0x0600125B RID: 4699 RVA: 0x0001210F File Offset: 0x0001030F
	public GInterface29 Method13445()
	{
		return this._recoveredType03461476.Method13445();
	}

	// Token: 0x0600125C RID: 4700 RVA: 0x0001211C File Offset: 0x0001031C
	public GInterface31<TRes> Method13446<TRes>()
	{
		return (GInterface31<TRes>)this;
	}

	// Token: 0x040008E4 RID: 2276
	private readonly GInterface29 _recoveredType03461476;
}
