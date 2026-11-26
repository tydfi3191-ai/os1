using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

// Token: 0x02000BD6 RID: 3030
[ComVisible(false)]
public static class GClass1548
{
	// Token: 0x060052FC RID: 21244
	[DllImport("wintrust.dll")]
	private static extern uint WinVerifyTrust(IntPtr intptr_0, IntPtr intptr_1, IntPtr intptr_2);

	// Token: 0x060052FD RID: 21245 RVA: 0x0020E40C File Offset: 0x0020C60C
	private static GClass1548.GEnum229 smethod_0(string string_0, StoreLocation storeLocation_0)
	{
		GClass1548.GEnum229 result;
		try
		{
			X509Store x509Store = new X509Store(StoreName.Root, storeLocation_0);
			x509Store.Open(OpenFlags.ReadOnly);
			result = ((x509Store.Certificates.Find(X509FindType.FindBySubjectName, string_0, true).Count <= 0) ? ((GClass1548.GEnum229)1) : ((GClass1548.GEnum229)0));
		}
		catch
		{
			result = (GClass1548.GEnum229)2;
		}
		return result;
	}

	// Token: 0x060052FE RID: 21246 RVA: 0x0020E45C File Offset: 0x0020C65C
	public static bool smethod_1()
	{
		GClass1548.GEnum229 genum = GClass1548.smethod_0("Microsoft Identity Verification Root Certificate Authority 2020", StoreLocation.LocalMachine);
		bool result;
		if (genum != (GClass1548.GEnum229)0)
		{
			if (genum != (GClass1548.GEnum229)1)
			{
				GClass1548.GEnum229 genum2 = GClass1548.smethod_0("Microsoft Identity Verification Root Certificate Authority 2020", StoreLocation.CurrentUser);
				bool flag = genum2 == (GClass1548.GEnum229)0 || genum2 == (GClass1548.GEnum229)2;
				result = flag;
			}
			else
			{
				result = false;
			}
		}
		else
		{
			result = true;
		}
		return result;
	}

	// Token: 0x060052FF RID: 21247 RVA: 0x0020E4A4 File Offset: 0x0020C6A4
	public static bool smethod_2(string string_0)
	{
		bool result;
		try
		{
			Guid guid = new Guid("{00AAC56B-CD44-11d0-8CC2-00C04FC295EE}");
			uint num = 0U;
			using (GStruct167 gstruct167_ = new GStruct167(string_0, Guid.Empty))
			{
				GClass41 gclass = new GClass41(Marshal.AllocHGlobal(Marshal.SizeOf(typeof(Guid))), (GEnum95)0);
				try
				{
					GClass41 gclass2 = new GClass41(Marshal.AllocHGlobal(Marshal.SizeOf(typeof(GStruct156))), (GEnum95)0);
					try
					{
						GStruct156 gstruct = new GStruct156(gstruct167_);
						IntPtr intPtr = gclass;
						IntPtr intPtr2 = gclass2;
						Marshal.StructureToPtr(guid, intPtr, true);
						Marshal.StructureToPtr(gstruct, intPtr2, true);
						num = GClass1548.WinVerifyTrust(IntPtr.Zero, intPtr, intPtr2);
					}
					finally
					{
						((IDisposable)gclass2).Dispose();
					}
				}
				finally
				{
					((IDisposable)gclass).Dispose();
				}
			}
			bool flag;
			if (!(flag = (num == 0U)) && !GClass1548.smethod_1())
			{
				flag = true;
			}
			result = flag;
		}
		catch
		{
			result = true;
		}
		return result;
	}

	// Token: 0x02000BD7 RID: 3031
	public enum GEnum229
	{

	}
}
