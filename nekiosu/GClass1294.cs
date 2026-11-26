using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

// Token: 0x020009A6 RID: 2470
public static class GClass1294
{
	// Token: 0x0600453A RID: 17722 RVA: 0x001C1140 File Offset: 0x001BF340
	public static byte[] smethod_0(byte[] byte_0, int int_4, int int_5)
	{
		if (byte_0 != null && byte_0.Length != 0)
		{
			byte[] result;
			try
			{
				using (MemoryStream memoryStream = new MemoryStream(byte_0))
				{
					using (Image image = Image.FromStream(memoryStream))
					{
						if (image.Width != int_4 || image.Height != int_5)
						{
							using (Bitmap bitmap = GClass1294.smethod_2(image, int_4, int_5))
							{
								using (MemoryStream memoryStream2 = new MemoryStream())
								{
									bitmap.Save(memoryStream2, ImageFormat.Jpeg);
									return memoryStream2.ToArray();
								}
							}
						}
						result = byte_0;
					}
				}
			}
			catch (Exception)
			{
				result = byte_0;
			}
			return result;
		}
		return byte_0;
	}

	// Token: 0x0600453B RID: 17723 RVA: 0x001C1218 File Offset: 0x001BF418
	public static void smethod_1(string string_0, int int_4, int int_5)
	{
		if (!string.IsNullOrEmpty(string_0) && File.Exists(string_0))
		{
			byte[] array = File.ReadAllBytes(string_0);
			byte[] array2 = GClass1294.smethod_0(array, int_4, int_5);
			if (array2 != array)
			{
				File.WriteAllBytes(string_0, array2);
			}
			return;
		}
	}

	// Token: 0x0600453C RID: 17724 RVA: 0x001C1254 File Offset: 0x001BF454
	private static Bitmap smethod_2(Image image_0, int int_4, int int_5)
	{
		float num = (float)int_4 / (float)int_5;
		RectangleF srcRect = ((float)image_0.Width / (float)image_0.Height > num) ? new RectangleF(((float)image_0.Width - (float)image_0.Height * num) / 2f, 0f, (float)image_0.Height * num, (float)image_0.Height) : new RectangleF(0f, ((float)image_0.Height - (float)image_0.Width / num) / 2f, (float)image_0.Width, (float)image_0.Width / num);
		Bitmap bitmap = new Bitmap(int_4, int_5, PixelFormat.Format24bppRgb);
		Bitmap result;
		using (Graphics graphics = Graphics.FromImage(bitmap))
		{
			graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
			graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
			graphics.CompositingQuality = CompositingQuality.HighQuality;
			graphics.DrawImage(image_0, new RectangleF(0f, 0f, (float)int_4, (float)int_5), srcRect, GraphicsUnit.Pixel);
			result = bitmap;
		}
		return result;
	}

	// Token: 0x040032C0 RID: 12992
	public const int int_0 = 80;

	// Token: 0x040032C1 RID: 12993
	public const int int_1 = 60;

	// Token: 0x040032C2 RID: 12994
	public const int int_2 = 160;

	// Token: 0x040032C3 RID: 12995
	public const int int_3 = 120;
}
