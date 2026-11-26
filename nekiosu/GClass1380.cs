using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using OpenTK.Graphics.ES20;
using osu_gameplay;
using osu_ui;

// Token: 0x02000A90 RID: 2704
public sealed class GClass1380 : IDisposable
{
	// Token: 0x1700030E RID: 782
	// (get) Token: 0x06004AF3 RID: 19187 RVA: 0x001E5858 File Offset: 0x001E3A58
	// (set) Token: 0x06004AF4 RID: 19188 RVA: 0x000343A9 File Offset: 0x000325A9
	internal GClass1419 gpuTexture
	{
		get
		{
			GClass1380 gclass = this.gclass1380_0;
			if (gclass != null && !gclass.bool_0 && gclass.gclass1419_0 != null)
			{
				return gclass.gclass1419_0;
			}
			return this.gclass1419_0;
		}
		set
		{
			this.gclass1419_0 = value;
		}
	}

	// Token: 0x1700030F RID: 783
	// (get) Token: 0x06004AF5 RID: 19189 RVA: 0x001E588C File Offset: 0x001E3A8C
	// (set) Token: 0x06004AF6 RID: 19190 RVA: 0x000343B2 File Offset: 0x000325B2
	public int resolutionScale
	{
		get
		{
			GClass1380 gclass = this.gclass1380_0;
			if (gclass != null && !gclass.bool_0 && gclass.gclass1419_0 != null)
			{
				return gclass.int_1;
			}
			return this.int_1;
		}
		set
		{
			this.int_1 = value;
		}
	}

	// Token: 0x06004AF7 RID: 19191 RVA: 0x000343BB File Offset: 0x000325BB
	public GClass1380(GClass1419 gclass1419_1, GClass1418 gclass1418_1 = null)
	{
		this.gpuTexture = gclass1419_1;
		this.gclass1418_0 = gclass1418_1;
	}

	// Token: 0x06004AF8 RID: 19192 RVA: 0x000343DF File Offset: 0x000325DF
	public GClass1380(int int_2, int int_3) : this(new GClass1420(int_2, int_3), null)
	{
	}

	// Token: 0x06004AF9 RID: 19193 RVA: 0x000343EF File Offset: 0x000325EF
	internal int method_0()
	{
		GClass1419 gpuTexture = this.gpuTexture;
		if (gpuTexture == null)
		{
			return 0;
		}
		return gpuTexture.GetWidth_10758();
	}

	// Token: 0x06004AFA RID: 19194 RVA: 0x00034402 File Offset: 0x00032602
	internal int method_1()
	{
		GClass1419 gpuTexture = this.gpuTexture;
		if (gpuTexture == null)
		{
			return 0;
		}
		return gpuTexture.GetHeight_10756();
	}

	// Token: 0x06004AFB RID: 19195 RVA: 0x00034415 File Offset: 0x00032615
	public int method_2()
	{
		return this.method_0() / this.resolutionScale;
	}

	// Token: 0x06004AFC RID: 19196 RVA: 0x00034424 File Offset: 0x00032624
	public int method_3()
	{
		return this.method_1() / this.resolutionScale;
	}

	// Token: 0x06004AFD RID: 19197 RVA: 0x001E58C0 File Offset: 0x001E3AC0
	~GClass1380()
	{
		if (GClass1187.genum113_1 != GEnum113.Exit && GClass1187.genum113_1 != GEnum113.Update)
		{
			this.method_6(false);
		}
	}

	// Token: 0x06004AFE RID: 19198 RVA: 0x00034433 File Offset: 0x00032633
	public bool method_4()
	{
		if (this.bool_1)
		{
			this.int_0 = GClass1187.int_2;
		}
		return this.bool_0;
	}

	// Token: 0x06004AFF RID: 19199 RVA: 0x0003444E File Offset: 0x0003264E
	public void method_5(bool bool_5)
	{
		this.bool_0 = bool_5;
	}

	// Token: 0x06004B00 RID: 19200 RVA: 0x00034457 File Offset: 0x00032657
	public void Dispose()
	{
		this.method_6(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06004B01 RID: 19201 RVA: 0x00034466 File Offset: 0x00032666
	private void method_6(bool bool_5)
	{
		if (!this.bool_0)
		{
			this.bool_0 = true;
			this.gclass1380_0 = null;
			if (this.gclass1419_0 != null)
			{
				this.gclass1419_0.Dispose();
				this.gclass1419_0 = null;
			}
		}
	}

	// Token: 0x06004B02 RID: 19202 RVA: 0x001E5900 File Offset: 0x001E3B00
	private unsafe static bool smethod_0(byte[] byte_0, int int_2)
	{
		bool flag = true;
		fixed (byte* ptr = &byte_0[0])
		{
			byte* ptr3;
			byte* ptr2 = (ptr3 = ptr) + int_2;
			if (GClass1380.bool_4)
			{
				while (ptr3 < ptr2)
				{
					byte b = *ptr3;
					byte b2 = ptr3[1];
					byte b3 = ptr3[2];
					byte b4 = (byte)(0.299 * (double)b3 + 0.587 * (double)b2 + 0.114 * (double)b);
					*(int*)ptr3 = ((int)b4 | (int)b4 << 8 | (int)b4 << 16 | (int)ptr3[3] << 24);
					flag &= (ptr3[3] == 0);
					ptr3 += 4;
				}
			}
			else
			{
				while (ptr3 < ptr2)
				{
					*(int*)ptr3 = ((int)ptr3[2] | (int)ptr3[1] << 8 | (int)(*ptr3) << 16 | (int)ptr3[3] << 24);
					flag &= (ptr3[3] == 0);
					ptr3 += 4;
				}
			}
		}
		return flag;
	}

	// Token: 0x06004B03 RID: 19203 RVA: 0x00034498 File Offset: 0x00032698
	public void method_7(byte[] byte_0, int int_2, PixelFormat pixelFormat_0)
	{
		if (this.gpuTexture != null)
		{
			if (pixelFormat_0 != null)
			{
				this.gpuTexture.UploadPixels(byte_0, int_2, pixelFormat_0);
				return;
			}
			this.gpuTexture.UploadPixels(byte_0, int_2, 6408);
		}
	}

	// Token: 0x06004B04 RID: 19204 RVA: 0x001E59C4 File Offset: 0x001E3BC4
	public unsafe void method_8(Bitmap bitmap_0)
	{
		if (this.gpuTexture != null)
		{
			int num = Math.Min(bitmap_0.Width, this.method_0());
			int num2 = Math.Min(bitmap_0.Height, this.method_1());
			BitmapData bitmapData = bitmap_0.LockBits(new Rectangle(0, 0, num, num2), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
			byte[] array = GClass1419.smethod_4(num * num2 * 4);
			int num3 = 4;
			byte* ptr = (byte*)((void*)bitmapData.Scan0);
			for (int i = 0; i < num2; i++)
			{
				Marshal.Copy(new IntPtr((void*)(ptr + i * bitmapData.Stride)), array, num * num3 * i, num * num3);
			}
			bitmap_0.UnlockBits(bitmapData);
			bool flag = GClass1380.smethod_0(array, num * num2 * 4);
			this.gpuTexture.bool_0 = flag;
			if (!flag)
			{
				this.method_7(array, 0, 0);
				return;
			}
			GClass1419.smethod_5(array);
		}
	}

	// Token: 0x06004B05 RID: 19205 RVA: 0x001E5A98 File Offset: 0x001E3C98
	public static GClass1380 smethod_1(string string_2, GClass1418 gclass1418_1)
	{
		bool flag;
		if (flag = GClass1187.smethod_37())
		{
			string_2 += "@2x";
		}
		using (Bitmap bitmap = osu_gameplay.ResourcesStore.ResourceManager.GetObject(string_2) as Bitmap)
		{
			if (bitmap != null)
			{
				GClass1380 gclass = GClass1380.smethod_5(bitmap, gclass1418_1);
				if (flag)
				{
					gclass.resolutionScale = 2;
				}
				return gclass;
			}
		}
		using (Bitmap bitmap2 = osu_ui.ResourcesStore.ResourceManager.GetObject(string_2) as Bitmap)
		{
			if (bitmap2 != null)
			{
				GClass1380 gclass2 = GClass1380.smethod_5(bitmap2, gclass1418_1);
				if (flag)
				{
					gclass2.resolutionScale = 2;
				}
				return gclass2;
			}
		}
		using (Bitmap bitmap3 = GClass1384.smethod_0(string_2))
		{
			if (bitmap3 != null)
			{
				GClass1380 gclass3 = GClass1380.smethod_5(bitmap3, gclass1418_1);
				if (flag)
				{
					gclass3.resolutionScale = 2;
				}
				return gclass3;
			}
		}
		return null;
	}

	// Token: 0x06004B06 RID: 19206 RVA: 0x001E5B94 File Offset: 0x001E3D94
	public static GClass1380 smethod_2(string string_2, GClass1418 gclass1418_1)
	{
		if (!GClass1187.bool_20)
		{
			throw new Exception("Missing required DLLs!");
		}
		GClass1380 gclass = GClass1380.smethod_1(string_2, gclass1418_1);
		if (gclass != null)
		{
			gclass.string_0 = string_2;
		}
		return gclass;
	}

	// Token: 0x06004B07 RID: 19207 RVA: 0x001E5BC8 File Offset: 0x001E3DC8
	public static GClass1380 smethod_3(string string_2, GClass1418 gclass1418_1)
	{
		if (!File.Exists(string_2))
		{
			return null;
		}
		GClass1380 result;
		try
		{
			Stream stream = new FileStream(string_2, FileMode.Open, FileAccess.Read, FileShare.Read);
			try
			{
				GClass1380 gclass = GClass1380.smethod_4(stream, gclass1418_1);
				if (gclass != null)
				{
					gclass.string_0 = string_2;
					if (string_2.Contains("@2x"))
					{
						gclass.resolutionScale = 2;
					}
				}
				result = gclass;
			}
			finally
			{
				((IDisposable)stream).Dispose();
			}
		}
		catch
		{
			result = null;
		}
		return result;
	}

	// Token: 0x06004B08 RID: 19208 RVA: 0x001E5C40 File Offset: 0x001E3E40
	public static GClass1380 smethod_4(Stream stream_0, GClass1418 gclass1418_1)
	{
		if (stream_0 != null && stream_0.Length != 0L)
		{
			GClass1380 result;
			try
			{
				using (Bitmap bitmap = (Bitmap)Image.FromStream(stream_0, false, false))
				{
					result = GClass1380.smethod_5(bitmap, gclass1418_1);
				}
			}
			catch (ArgumentException)
			{
				result = null;
			}
			return result;
		}
		return null;
	}

	// Token: 0x06004B09 RID: 19209 RVA: 0x001E5CA0 File Offset: 0x001E3EA0
	public static GClass1380 smethod_5(Bitmap bitmap_0, GClass1418 gclass1418_1)
	{
		if (bitmap_0 == null)
		{
			return null;
		}
		int num = Math.Min(GControl1.int_2, bitmap_0.Width);
		int num2 = Math.Min(GControl1.int_2, bitmap_0.Height);
		GClass1380 gclass = (gclass1418_1 == null) ? new GClass1380(num, num2) : gclass1418_1.method_1(num, num2);
		gclass.method_8(bitmap_0);
		return gclass;
	}

	// Token: 0x06004B0A RID: 19210 RVA: 0x001E5CF0 File Offset: 0x001E3EF0
	public static GClass1380 smethod_6(byte[] byte_0)
	{
		MemoryStream memoryStream = new MemoryStream(byte_0);
		GClass1380 result;
		try
		{
			result = GClass1380.smethod_4(memoryStream, null);
		}
		finally
		{
			((IDisposable)memoryStream).Dispose();
		}
		return result;
	}

	// Token: 0x06004B0B RID: 19211 RVA: 0x000344C6 File Offset: 0x000326C6
	public static GClass1380 smethod_7(byte[] byte_0, int int_2, int int_3)
	{
		GClass1380 gclass = new GClass1380(int_2, int_3);
		gclass.method_7(byte_0, 0, 0);
		return gclass;
	}

	// Token: 0x06004B0C RID: 19212 RVA: 0x001E5D28 File Offset: 0x001E3F28
	public void method_9()
	{
		List<GClass1419> obj = GClass1380.list_0;
		lock (obj)
		{
			GClass1380.list_0.Add(this.gpuTexture);
			if (!GClass1380.bool_3)
			{
				GClass1187.gclass621_1.Schedule(new GDelegate130(GClass1380.GClass1381.Instance.method_0), true);
				GClass1380.bool_3 = true;
			}
		}
	}

	// Token: 0x040037F0 RID: 14320
	public string string_0;

	// Token: 0x040037F1 RID: 14321
	public string string_1;

	// Token: 0x040037F2 RID: 14322
	public GClass1418 gclass1418_0;

	// Token: 0x040037F3 RID: 14323
	internal int int_0;

	// Token: 0x040037F4 RID: 14324
	private bool bool_0;

	// Token: 0x040037F5 RID: 14325
	public GEnum199 genum199_0;

	// Token: 0x040037F6 RID: 14326
	internal GClass1419 gclass1419_0;

	// Token: 0x040037F7 RID: 14327
	private int int_1 = 1;

	// Token: 0x040037F8 RID: 14328
	internal GClass1380 gclass1380_0;

	// Token: 0x040037F9 RID: 14329
	internal bool bool_1;

	// Token: 0x040037FA RID: 14330
	public bool bool_2 = true;

	// Token: 0x040037FB RID: 14331
	private static List<GClass1419> list_0 = new List<GClass1419>();

	// Token: 0x040037FC RID: 14332
	private static bool bool_3;

	// Token: 0x040037FD RID: 14333
	public static bool bool_4;

	// Token: 0x02000A91 RID: 2705
	[Serializable]
	public sealed class GClass1381
	{
		// Token: 0x06004B0E RID: 19214 RVA: 0x001E5D9C File Offset: 0x001E3F9C
		internal void method_0()
		{
			List<GClass1419> list_ = GClass1380.list_0;
			lock (list_)
			{
				long num = Stopwatch.GetTimestamp() + Stopwatch.Frequency * 4L / 1000L;
				int i = 0;
				try
				{
					while (i < GClass1380.list_0.Count)
					{
						GClass1380.list_0[i++].FlushPendingUpload();
						if (Stopwatch.GetTimestamp() >= num)
						{
							break;
						}
					}
				}
				finally
				{
					GClass1380.list_0.RemoveRange(0, i);
					GClass1380.bool_3 = (GClass1380.list_0.Count > 0);
					if (GClass1380.bool_3)
					{
						GClass1187.gclass621_1.Schedule(new GDelegate130(this.method_0), true);
					}
				}
			}
		}

		// Token: 0x040037FE RID: 14334
		public static readonly GClass1380.GClass1381 Instance = new GClass1380.GClass1381();

		// Token: 0x040037FF RID: 14335
		public static GDelegate130 voidDelegate;
	}
}
