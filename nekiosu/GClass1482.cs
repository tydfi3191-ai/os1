using System;
using System.IO;

// Token: 0x02000B3A RID: 2874
public static class GClass1482
{
	// Token: 0x06004F62 RID: 20322 RVA: 0x001FC83C File Offset: 0x001FAA3C
	internal static bool smethod_0(string string_0, GClass1482.GDelegate120 gdelegate120_0, GDelegate130 gdelegate130_0, GDelegate130 gdelegate130_1 = null)
	{
		string text = GClass605.smethod_30(string_0);
		if (!File.Exists(string_0) && !File.Exists(text))
		{
			return false;
		}
		GClass1482.smethod_2();
		if (File.Exists(string_0))
		{
			if (GClass1482.smethod_1(string_0, gdelegate120_0))
			{
				return true;
			}
			try
			{
				GClass605.smethod_31(string_0);
			}
			catch
			{
			}
		}
		if (File.Exists(text))
		{
			if (gdelegate130_1 != null)
			{
				gdelegate130_1();
			}
			if (GClass1482.smethod_1(text, gdelegate120_0))
			{
				GClass1479.smethod_4("The database " + Path.GetFileName(string_0) + " was damaged; its last good copy was read instead.", GEnum206.Runtime, (GEnum245)2);
				return true;
			}
		}
		if (gdelegate130_1 != null)
		{
			gdelegate130_1();
		}
		if (gdelegate130_0 != null)
		{
			gdelegate130_0();
		}
		return false;
	}

	// Token: 0x06004F63 RID: 20323 RVA: 0x001FC8E4 File Offset: 0x001FAAE4
	internal static bool smethod_1(string string_0, GClass1482.GDelegate120 gdelegate120_0)
	{
		bool result;
		try
		{
			using (Stream stream = File.Open(string_0, FileMode.Open, FileAccess.Read, FileShare.Read))
			{
				GClass1288 gclass = new GClass1288(stream);
				try
				{
					gdelegate120_0(gclass);
					result = true;
				}
				finally
				{
					((IDisposable)gclass).Dispose();
				}
			}
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "database file read failure (" + string_0 + ")", GEnum206.Runtime);
			result = false;
		}
		return result;
	}

	// Token: 0x06004F64 RID: 20324 RVA: 0x001FC964 File Offset: 0x001FAB64
	private static bool smethod_2()
	{
		ulong num;
		ulong num2;
		ulong num3;
		GClass1568.GetDiskFreeSpaceEx(Environment.CurrentDirectory, out num, out num2, out num3);
		if (num < 134217728UL)
		{
			GClass1233.smethod_4(GClass1311.smethod_0(GEnum116.DatabaseHelper_LowDiskSpace), GStruct88.Red, 60000, null);
			return false;
		}
		return true;
	}

	// Token: 0x06004F65 RID: 20325 RVA: 0x001FC9AC File Offset: 0x001FABAC
	internal static bool smethod_3(string string_0, GClass1482.GDelegate121 gdelegate121_0)
	{
		bool result;
		try
		{
			GClass1482.smethod_2();
			GStream17 gstream = new GStream17(string_0);
			try
			{
				GClass1289 gclass = new GClass1289(gstream);
				try
				{
					gdelegate121_0(gclass);
				}
				catch
				{
					gstream.method_1();
					throw;
				}
				finally
				{
					((IDisposable)gclass).Dispose();
				}
			}
			finally
			{
				((IDisposable)gstream).Dispose();
			}
			result = gstream.Committed;
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "database file write failure (" + string_0 + ")", GEnum206.Runtime);
			result = false;
		}
		return result;
	}

	// Token: 0x02000B3B RID: 2875
	// (Invoke) Token: 0x06004F67 RID: 20327
	public delegate void GDelegate120(GClass1288 gclass1288_0);

	// Token: 0x02000B3C RID: 2876
	// (Invoke) Token: 0x06004F6B RID: 20331
	public delegate void GDelegate121(GClass1289 gclass1289_0);
}
