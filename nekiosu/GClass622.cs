using System;
using System.Runtime.InteropServices;
using System.Threading;

// Token: 0x02000448 RID: 1096
[ComVisible(false)]
public sealed class GClass622 : GClass621
{
	// Token: 0x060021E7 RID: 8679 RVA: 0x0001B1D5 File Offset: 0x000193D5
	public GClass622(GClass1551 gclass1551_1)
	{
		this.gclass1551_0 = gclass1551_1;
	}

	// Token: 0x060021E8 RID: 8680 RVA: 0x000B5FF8 File Offset: 0x000B41F8
	public override bool Schedule(GDelegate130 gdelegate130_0, bool bool_0 = false)
	{
		GClass622.GClass620 gclass = new GClass622.GClass620();
		gclass.gclass622_0 = this;
		gclass.gdelegate130_0 = gdelegate130_0;
		gclass.bool_0 = bool_0;
		if (this.gclass1551_0.method_0() && !this.IsOnOwnerThread())
		{
			ThreadPool.QueueUserWorkItem(new WaitCallback(gclass.method_0));
			return false;
		}
		base.Schedule(gclass.gdelegate130_0, gclass.bool_0);
		return true;
	}

	// Token: 0x0400174F RID: 5967
	private GClass1551 gclass1551_0;

	// Token: 0x02000449 RID: 1097
	public sealed class GClass620
	{
		// Token: 0x060021E9 RID: 8681 RVA: 0x000B6060 File Offset: 0x000B4260
		internal void method_0(object object_0)
		{
			if (this.gclass622_0.gclass1551_0.method_0())
			{
				this.gclass622_0.gclass1551_0.Invoke(new GDelegate130(this.gdelegate130_0.Invoke));
				return;
			}
			this.gclass622_0.Schedule(this.gdelegate130_0, this.bool_0);
		}

		// Token: 0x04001750 RID: 5968
		public GClass622 gclass622_0;

		// Token: 0x04001751 RID: 5969
		public GDelegate130 gdelegate130_0;

		// Token: 0x04001752 RID: 5970
		public bool bool_0;
	}
}
