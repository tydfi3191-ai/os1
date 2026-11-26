using System;
using System.Runtime.InteropServices;
using System.Threading;

// Token: 0x0200088D RID: 2189
public sealed class GClass1190
{
	// Token: 0x06003EFA RID: 16122 RVA: 0x00198FEC File Offset: 0x001971EC
	internal void method_0(Action action_1)
	{
		Action action = this.action_0;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, action_1);
			action = Interlocked.CompareExchange<Action>(ref this.action_0, value, action2);
		}
		while (action != action2);
	}

	// Token: 0x06003EFB RID: 16123 RVA: 0x0002CED9 File Offset: 0x0002B0D9
	public void method_1()
	{
		GClass1187.smethod_3(new GDelegate130(this.method_2));
	}

	// Token: 0x06003EFC RID: 16124
	[DllImport("kernel32")]
	private static extern bool GetSystemPowerStatus(GClass1190.GClass1191 gclass1191_0);

	// Token: 0x06003EFD RID: 16125 RVA: 0x00199024 File Offset: 0x00197224
	private void method_2()
	{
		for (;;)
		{
			try
			{
				GClass1190.GClass1191 gclass = new GClass1190.GClass1191();
				GClass1190.GetSystemPowerStatus(gclass);
				if ((gclass.genum172_0 & (GClass1190.GEnum172)128) == (GClass1190.GEnum172)0 && gclass.genum173_0 == (GClass1190.GEnum173)0)
				{
					GClass1190.GEnum173? genum = this.nullable_0;
					GClass1190.GEnum173 genum173_ = gclass.genum173_0;
					if (!(genum.GetValueOrDefault() == genum173_ & genum != null))
					{
						Action action = this.action_0;
						if (action != null)
						{
							action();
						}
					}
				}
				this.nullable_0 = new GClass1190.GEnum173?(gclass.genum173_0);
				Thread.Sleep(10000);
				continue;
			}
			catch
			{
			}
			break;
		}
	}

	// Token: 0x04002E05 RID: 11781
	private Action action_0;

	// Token: 0x04002E06 RID: 11782
	private GClass1190.GEnum173? nullable_0;

	// Token: 0x0200088E RID: 2190
	[StructLayout(LayoutKind.Sequential)]
	public sealed class GClass1191
	{
		// Token: 0x04002E07 RID: 11783
		public GClass1190.GEnum173 genum173_0;

		// Token: 0x04002E08 RID: 11784
		public GClass1190.GEnum172 genum172_0;

		// Token: 0x04002E09 RID: 11785
		public byte byte_0;

		// Token: 0x04002E0A RID: 11786
		public byte byte_1;

		// Token: 0x04002E0B RID: 11787
		public int int_0;

		// Token: 0x04002E0C RID: 11788
		public int int_1;
	}

	// Token: 0x0200088F RID: 2191
	public enum GEnum172 : byte
	{

	}

	// Token: 0x02000890 RID: 2192
	public enum GEnum173 : byte
	{

	}
}
