using System;
using System.Runtime.InteropServices;

// Token: 0x020002BE RID: 702
public static class GClass394
{
	// Token: 0x06001520 RID: 5408
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	internal static extern IntPtr aglChoosePixelFormat(ref IntPtr intptr_0, int int_0, int[] int_1);

	// Token: 0x06001521 RID: 5409
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	internal static extern IntPtr aglChoosePixelFormat(IntPtr intptr_0, int int_0, int[] int_1);

	// Token: 0x06001522 RID: 5410
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	internal static extern void aglDestroyPixelFormat(IntPtr intptr_0);

	// Token: 0x06001523 RID: 5411
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	internal static extern IntPtr aglNextPixelFormat(IntPtr intptr_0);

	// Token: 0x06001524 RID: 5412
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	internal static extern bool aglDescribePixelFormat(IntPtr intptr_0, GClass394.GEnum67 genum67_0, out int int_0);

	// Token: 0x06001525 RID: 5413
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	private unsafe static extern IntPtr* aglDevicesOfPixelFormat(IntPtr intptr_0, int* pInt_0);

	// Token: 0x06001526 RID: 5414
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	private static extern IntPtr aglQueryRendererInfo(IntPtr[] intptr_0, int int_0);

	// Token: 0x06001527 RID: 5415
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	private static extern void aglDestroyRendererInfo(IntPtr intptr_0);

	// Token: 0x06001528 RID: 5416
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	private static extern IntPtr aglNextRendererInfo(IntPtr intptr_0);

	// Token: 0x06001529 RID: 5417
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	private static extern byte aglDescribeRenderer(IntPtr intptr_0, int int_0, out int int_1);

	// Token: 0x0600152A RID: 5418
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	internal static extern IntPtr aglCreateContext(IntPtr intptr_0, IntPtr intptr_1);

	// Token: 0x0600152B RID: 5419
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	private static extern byte aglDestroyContext(IntPtr intptr_0);

	// Token: 0x0600152C RID: 5420 RVA: 0x000136F3 File Offset: 0x000118F3
	internal static bool Method9030(IntPtr intptr_0)
	{
		return GClass394.aglDestroyContext(intptr_0) != 0;
	}

	// Token: 0x0600152D RID: 5421
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	private static extern byte aglCopyContext(IntPtr intptr_0, IntPtr intptr_1, uint uint_0);

	// Token: 0x0600152E RID: 5422
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	internal static extern byte aglUpdateContext(IntPtr intptr_0);

	// Token: 0x0600152F RID: 5423
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	private static extern byte aglSetCurrentContext(IntPtr intptr_0);

	// Token: 0x06001530 RID: 5424 RVA: 0x00013700 File Offset: 0x00011900
	internal static bool Method9031(IntPtr intptr_0)
	{
		return GClass394.aglSetCurrentContext(intptr_0) != 0;
	}

	// Token: 0x06001531 RID: 5425
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	internal static extern IntPtr aglGetCurrentContext();

	// Token: 0x06001532 RID: 5426
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	private static extern byte aglSetDrawable(IntPtr intptr_0, IntPtr intptr_1);

	// Token: 0x06001533 RID: 5427 RVA: 0x0001370D File Offset: 0x0001190D
	internal static void Method9032(IntPtr intptr_0, IntPtr intptr_1)
	{
		if (GClass394.aglSetDrawable(intptr_0, intptr_1) == 0)
		{
			throw new Exception(GClass394.Method9034(GClass394.aglGetError()));
		}
	}

	// Token: 0x06001534 RID: 5428
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	private static extern byte aglSetOffScreen(IntPtr intptr_0, int int_0, int int_1, int int_2, IntPtr intptr_1);

	// Token: 0x06001535 RID: 5429
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	private static extern IntPtr aglGetDrawable(IntPtr intptr_0);

	// Token: 0x06001536 RID: 5430
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	private static extern byte aglSetFullScreen(IntPtr intptr_0, int int_0, int int_1, int int_2, int int_3);

	// Token: 0x06001537 RID: 5431 RVA: 0x00013728 File Offset: 0x00011928
	internal static void Method9033(IntPtr intptr_0, int int_0, int int_1, int int_2, int int_3)
	{
		if (GClass394.aglSetFullScreen(intptr_0, int_0, int_1, int_2, int_3) == 0)
		{
			throw new Exception(GClass394.Method9034(GClass394.aglGetError()));
		}
	}

	// Token: 0x06001538 RID: 5432
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	private static extern byte aglSetVirtualScreen(IntPtr intptr_0, int int_0);

	// Token: 0x06001539 RID: 5433
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	private static extern int aglGetVirtualScreen(IntPtr intptr_0);

	// Token: 0x0600153A RID: 5434
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	private unsafe static extern void aglGetVersion(int* pInt_0, int* pInt_1);

	// Token: 0x0600153B RID: 5435
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	private static extern byte aglConfigure(uint uint_0, uint uint_1);

	// Token: 0x0600153C RID: 5436
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	internal static extern void aglSwapBuffers(IntPtr intptr_0);

	// Token: 0x0600153D RID: 5437
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	internal static extern bool aglEnable(IntPtr intptr_0, GClass394.GEnum66 genum66_0);

	// Token: 0x0600153E RID: 5438
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	internal static extern bool aglDisable(IntPtr intptr_0, GClass394.GEnum66 genum66_0);

	// Token: 0x0600153F RID: 5439
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	private static extern bool aglIsEnabled(IntPtr intptr_0, uint uint_0);

	// Token: 0x06001540 RID: 5440
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	internal static extern bool aglSetInteger(IntPtr intptr_0, GClass394.GEnum66 genum66_0, ref int int_0);

	// Token: 0x06001541 RID: 5441
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	internal static extern bool aglSetInteger(IntPtr intptr_0, GClass394.GEnum66 genum66_0, int[] int_0);

	// Token: 0x06001542 RID: 5442
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	internal static extern bool aglGetInteger(IntPtr intptr_0, GClass394.GEnum66 genum66_0, out int int_0);

	// Token: 0x06001543 RID: 5443
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	private static extern byte aglUseFont(IntPtr intptr_0, int int_0, int int_1, int int_2, int int_3, int int_4, int int_5);

	// Token: 0x06001544 RID: 5444
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	internal static extern GClass394.GEnum72 aglGetError();

	// Token: 0x06001545 RID: 5445
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	private static extern IntPtr aglErrorString(GClass394.GEnum72 genum72_0);

	// Token: 0x06001546 RID: 5446 RVA: 0x00013747 File Offset: 0x00011947
	internal static string Method9034(GClass394.GEnum72 genum72_0)
	{
		return Marshal.PtrToStringAnsi(GClass394.aglErrorString(genum72_0));
	}

	// Token: 0x06001547 RID: 5447
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	private static extern void aglResetLibrary();

	// Token: 0x06001548 RID: 5448
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	private static extern void aglSurfaceTexture(IntPtr intptr_0, uint uint_0, uint uint_1, IntPtr intptr_1);

	// Token: 0x06001549 RID: 5449
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	private unsafe static extern byte aglCreatePBuffer(int int_0, int int_1, uint uint_0, uint uint_1, long long_0, IntPtr* pIntPtr_0);

	// Token: 0x0600154A RID: 5450
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	private static extern byte aglDestroyPBuffer(IntPtr intptr_0);

	// Token: 0x0600154B RID: 5451
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	private unsafe static extern byte aglDescribePBuffer(IntPtr intptr_0, int* pInt_0, int* pInt_1, uint* pUint_0, uint* pUint_1, int* pInt_2);

	// Token: 0x0600154C RID: 5452
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	private static extern byte aglTexImagePBuffer(IntPtr intptr_0, IntPtr intptr_1, int int_0);

	// Token: 0x0600154D RID: 5453
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	private static extern byte aglSetPBuffer(IntPtr intptr_0, IntPtr intptr_1, int int_0, int int_1, int int_2);

	// Token: 0x0600154E RID: 5454
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	private unsafe static extern byte aglGetPBuffer(IntPtr intptr_0, IntPtr* pIntPtr_0, int* pInt_0, int* pInt_1, int* pInt_2);

	// Token: 0x0600154F RID: 5455
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	private unsafe static extern byte aglGetCGLContext(IntPtr intptr_0, void** ppVoid_0);

	// Token: 0x06001550 RID: 5456
	[DllImport("/System/Library/Frameworks/AGL.framework/Versions/Current/AGL")]
	private unsafe static extern byte aglGetCGLPixelFormat(IntPtr intptr_0, void** ppVoid_0);

	// Token: 0x020002BF RID: 703
	public enum GEnum63
	{

	}

	// Token: 0x020002C0 RID: 704
	public enum GEnum64
	{

	}

	// Token: 0x020002C1 RID: 705
	public enum GEnum65
	{

	}

	// Token: 0x020002C2 RID: 706
	public enum GEnum66
	{

	}

	// Token: 0x020002C3 RID: 707
	public enum GEnum67
	{

	}

	// Token: 0x020002C4 RID: 708
	public enum GEnum68
	{

	}

	// Token: 0x020002C5 RID: 709
	public enum GEnum69
	{

	}

	// Token: 0x020002C6 RID: 710
	public enum GEnum70
	{

	}

	// Token: 0x020002C7 RID: 711
	public enum GEnum71
	{

	}

	// Token: 0x020002C8 RID: 712
	public enum GEnum72
	{
		// Token: 0x040009F7 RID: 2551
		NoError,
		// Token: 0x040009F8 RID: 2552
		BadAttribute = 10000,
		// Token: 0x040009F9 RID: 2553
		BadProperty,
		// Token: 0x040009FA RID: 2554
		BadPixelFormat,
		// Token: 0x040009FB RID: 2555
		BadRendererInfo,
		// Token: 0x040009FC RID: 2556
		BadContext,
		// Token: 0x040009FD RID: 2557
		BadDrawable,
		// Token: 0x040009FE RID: 2558
		BadGraphicsDevice,
		// Token: 0x040009FF RID: 2559
		BadState,
		// Token: 0x04000A00 RID: 2560
		BadValue,
		// Token: 0x04000A01 RID: 2561
		BadMatch,
		// Token: 0x04000A02 RID: 2562
		BadEnum,
		// Token: 0x04000A03 RID: 2563
		BadOffscreen,
		// Token: 0x04000A04 RID: 2564
		BadFullscreen,
		// Token: 0x04000A05 RID: 2565
		BadWindow,
		// Token: 0x04000A06 RID: 2566
		BadPointer,
		// Token: 0x04000A07 RID: 2567
		BadModule,
		// Token: 0x04000A08 RID: 2568
		BadAlloc,
		// Token: 0x04000A09 RID: 2569
		BadConnection
	}
}
