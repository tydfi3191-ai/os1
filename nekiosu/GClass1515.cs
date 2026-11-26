using System;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x02000B8C RID: 2956
public sealed class GClass1515
{
	// Token: 0x06005123 RID: 20771
	[DllImport("Shell32.dll", CharSet = CharSet.Auto)]
	private static extern int SHFileOperation(ref GClass1515.GStruct145 gstruct145_0);

	// Token: 0x06005124 RID: 20772 RVA: 0x00207510 File Offset: 0x00205710
	public static bool smethod_0(string string_0, GClass1515.GEnum220 genum220_0)
	{
		string currentDirectory = Directory.GetCurrentDirectory();
		if (!string_0.StartsWith(currentDirectory))
		{
			string_0 = Path.Combine(currentDirectory, string_0);
		}
		bool result;
		try
		{
			GClass1515.GStruct145 gstruct = new GClass1515.GStruct145
			{
				genum221_0 = (GClass1515.GEnum221)3U,
				string_0 = string_0 + "\0\0",
				genum220_0 = ((GClass1515.GEnum220)64 | genum220_0)
			};
			GClass1515.SHFileOperation(ref gstruct);
			result = true;
		}
		catch (Exception)
		{
			result = false;
		}
		return result;
	}

	// Token: 0x06005125 RID: 20773 RVA: 0x000384C9 File Offset: 0x000366C9
	public static bool smethod_1(string string_0)
	{
		return GClass1515.smethod_0(string_0, (GClass1515.GEnum220)1044);
	}

	// Token: 0x02000B8D RID: 2957
	public enum GEnum220 : ushort
	{

	}

	// Token: 0x02000B8E RID: 2958
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto, Pack = 1)]
	public struct GStruct145
	{
		// Token: 0x04003DB8 RID: 15800
		public IntPtr intptr_0;

		// Token: 0x04003DB9 RID: 15801
		[MarshalAs(UnmanagedType.U4)]
		public GClass1515.GEnum221 genum221_0;

		// Token: 0x04003DBA RID: 15802
		public string string_0;

		// Token: 0x04003DBB RID: 15803
		public string string_1;

		// Token: 0x04003DBC RID: 15804
		public GClass1515.GEnum220 genum220_0;

		// Token: 0x04003DBD RID: 15805
		[MarshalAs(UnmanagedType.Bool)]
		public bool bool_0;

		// Token: 0x04003DBE RID: 15806
		public IntPtr intptr_1;

		// Token: 0x04003DBF RID: 15807
		public string string_2;
	}

	// Token: 0x02000B8F RID: 2959
	public enum GEnum221 : uint
	{

	}
}
