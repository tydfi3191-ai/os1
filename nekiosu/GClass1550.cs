using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x02000BE0 RID: 3040
[ComVisible(false)]
public sealed class GClass1550<TItem> : List<TItem>
{
	// Token: 0x0600530F RID: 21263 RVA: 0x0003991A File Offset: 0x00037B1A
	public GClass1550()
	{
	}

	// Token: 0x06005310 RID: 21264 RVA: 0x0003992D File Offset: 0x00037B2D
	public GClass1550(List<TItem> list_0) : base(list_0)
	{
	}

	// Token: 0x06005311 RID: 21265 RVA: 0x0020E870 File Offset: 0x0020CA70
	public bool method_0(TItem gparam_0)
	{
		object obj = this.object_0;
		bool result;
		lock (obj)
		{
			result = base.Remove(gparam_0);
		}
		return result;
	}

	// Token: 0x06005312 RID: 21266 RVA: 0x0020E8B4 File Offset: 0x0020CAB4
	public void method_1(TItem gparam_0)
	{
		object obj = this.object_0;
		lock (obj)
		{
			base.Add(gparam_0);
		}
	}

	// Token: 0x06005313 RID: 21267 RVA: 0x00039941 File Offset: 0x00037B41
	public void method_2(Action<TItem> action_0)
	{
		this.method_4().ForEach(action_0);
	}

	// Token: 0x06005314 RID: 21268 RVA: 0x0020E8F8 File Offset: 0x0020CAF8
	public void method_3()
	{
		object obj = this.object_0;
		lock (obj)
		{
			base.Clear();
		}
	}

	// Token: 0x06005315 RID: 21269 RVA: 0x0020E938 File Offset: 0x0020CB38
	public List<TItem> method_4()
	{
		object obj = this.object_0;
		List<TItem> result;
		lock (obj)
		{
			result = new List<TItem>(this);
		}
		return result;
	}

	// Token: 0x04003F36 RID: 16182
	public object object_0 = new object();
}
