using System;
using System.Runtime.CompilerServices;
using System.Threading;

// Token: 0x02000B3E RID: 2878
public sealed class GClass1484
{
	// Token: 0x06004F70 RID: 20336 RVA: 0x001FCA4C File Offset: 0x001FAC4C
	public GClass1484()
	{
		if (!GClass1187.bool_6 || GClass1187.bool_7)
		{
			GClass1187.smethod_55(delegate
			{
				this.int_1++;
			});
			GClass1187.gclass623_0.method_1(new GDelegate130(this.method_1), 1000, true);
		}
	}

	// Token: 0x06004F71 RID: 20337 RVA: 0x001FCAB0 File Offset: 0x001FACB0
	internal bool method_0(bool bool_2)
	{
		if (!this.bool_0)
		{
			return false;
		}
		if (!this.semaphoreSlim_0.Wait(bool_2 ? 10000 : 1000))
		{
			return false;
		}
		if (!this.bool_0)
		{
			return false;
		}
		this.bool_0 = !bool_2;
		bool result;
		try
		{
			bool flag = true;
			string string_ = "settings";
			Action action_;
			if ((action_ = GClass1484.<>O.<0>__SaveConfiguration) == null)
			{
				action_ = (GClass1484.<>O.<0>__SaveConfiguration = new Action(GClass1486.smethod_5));
			}
			bool flag2 = flag & GClass1484.smethod_0(string_, action_) & GClass1484.smethod_0("collections", delegate
			{
				GClass1496.Save(false);
			}) & GClass1484.smethod_0("scores", delegate
			{
				GClass928.smethod_16(false);
			});
			string string_2 = "beatmap list";
			Action action_2;
			if ((action_2 = GClass1484.<>O.<1>__SaveDatabase) == null)
			{
				action_2 = (GClass1484.<>O.<1>__SaveDatabase = new Action(GClass1507.smethod_12));
			}
			result = (flag2 & GClass1484.smethod_0(string_2, action_2));
		}
		finally
		{
			this.int_0 = GClass1187.int_2;
			this.int_1 = 0;
			this.semaphoreSlim_0.Release();
		}
		return result;
	}

	// Token: 0x06004F72 RID: 20338 RVA: 0x001FCBD0 File Offset: 0x001FADD0
	private void method_1()
	{
		if (!GClass1486.gclass1491_150 && (GClass1187.int_2 - this.int_0 >= 600000 || GClass1187.smethod_70() >= 60000) && this.int_1 >= (GClass1187.smethod_34() ? 2 : 10) && this.semaphoreSlim_0.CurrentCount != 0)
		{
			GEnum113 genum113_ = GClass1187.genum113_1;
			if (genum113_ - GEnum113.Play > 1 && genum113_ - GEnum113.Busy > 1 && genum113_ != GEnum113.BeatmapImport)
			{
				GClass1187.smethod_3(new GDelegate130(this.method_2));
			}
		}
	}

	// Token: 0x06004F73 RID: 20339 RVA: 0x001FCC54 File Offset: 0x001FAE54
	private static bool smethod_0(string string_0, Action action_0)
	{
		bool result;
		try
		{
			action_0();
			result = true;
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "saving the " + string_0, GEnum206.Runtime);
			result = false;
		}
		return result;
	}

	// Token: 0x06004F74 RID: 20340 RVA: 0x001FCC94 File Offset: 0x001FAE94
	internal static void smethod_1()
	{
		object obj = GClass1484.object_0;
		lock (obj)
		{
			if (GClass1484.bool_1)
			{
				return;
			}
			GClass1484.bool_1 = true;
		}
		GClass1187.gclass621_0.method_1(delegate
		{
			object obj2 = GClass1484.object_0;
			lock (obj2)
			{
				GClass1484.bool_1 = false;
			}
			GClass1187.smethod_3(delegate
			{
				GClass1484.smethod_0("scores", delegate
				{
					GClass928.smethod_16(false);
				});
				string string_ = "beatmap list";
				Action action_;
				if ((action_ = GClass1484.<>O.<1>__SaveDatabase) == null)
				{
					action_ = (GClass1484.<>O.<1>__SaveDatabase = new Action(GClass1507.smethod_12));
				}
				GClass1484.smethod_0(string_, action_);
				GClass1484.smethod_0("collections", delegate
				{
					GClass1496.Save(false);
				});
			});
		}, 1500, false);
	}

	// Token: 0x06004F75 RID: 20341 RVA: 0x0003745B File Offset: 0x0003565B
	private void method_2()
	{
		GClass1479.smethod_5("Performing background save..", GEnum206.Runtime, (GEnum245)1);
		this.method_0(false);
		GClass1479.smethod_5("Done!", GEnum206.Runtime, (GEnum245)1);
	}

	// Token: 0x04003B6D RID: 15213
	private int int_0;

	// Token: 0x04003B6E RID: 15214
	private int int_1;

	// Token: 0x04003B6F RID: 15215
	private bool bool_0 = true;

	// Token: 0x04003B70 RID: 15216
	private SemaphoreSlim semaphoreSlim_0 = new SemaphoreSlim(1);

	// Token: 0x04003B71 RID: 15217
	private static readonly object object_0 = new object();

	// Token: 0x04003B72 RID: 15218
	private static bool bool_1;

	// Token: 0x02000B3F RID: 2879
	[CompilerGenerated]
	private static class <>O
	{
		// Token: 0x04003B73 RID: 15219
		public static Action <0>__SaveConfiguration;

		// Token: 0x04003B74 RID: 15220
		public static Action <1>__SaveDatabase;
	}
}
