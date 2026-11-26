using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

// Token: 0x02000436 RID: 1078
public static class GClass607
{
	// Token: 0x06002196 RID: 8598 RVA: 0x000B4E2C File Offset: 0x000B302C
	private static ImageCodecInfo smethod_0(string string_0)
	{
		ImageCodecInfo[] imageEncoders = ImageCodecInfo.GetImageEncoders();
		for (int i = 0; i < imageEncoders.Length; i++)
		{
			if (imageEncoders[i].MimeType == string_0)
			{
				return imageEncoders[i];
			}
		}
		return null;
	}

	// Token: 0x06002197 RID: 8599 RVA: 0x000B4E64 File Offset: 0x000B3064
	internal static string smethod_1(string string_0, int int_0, int int_1)
	{
		if (GClass605.smethod_23(string_0) != (GEnum114)12)
		{
			return string_0;
		}
		ImageCodecInfo encoder = GClass607.smethod_0("image/jpeg");
		EncoderParameters encoderParameters = new EncoderParameters(1);
		encoderParameters.Param[0] = new EncoderParameter(Encoder.Quality, 90L);
		string result;
		using (Image image = Image.FromFile(string_0))
		{
			if (image.Width > int_0 || image.Height > int_1)
			{
				float num = (image.Height > image.Width) ? ((float)int_0 / (float)image.Width) : ((float)int_1 / (float)image.Height);
				int width = (int)((float)image.Width * num);
				int height = (int)((float)image.Height * num);
				Bitmap bitmap = new Bitmap(width, height);
				try
				{
					using (Graphics graphics = Graphics.FromImage(bitmap))
					{
						graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
						graphics.SmoothingMode = SmoothingMode.HighQuality;
						graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
						graphics.CompositingQuality = CompositingQuality.HighQuality;
						graphics.DrawImage(image, 0, 0, width, height);
						string text = string.Format("{0}/{1}.jpg", Path.GetDirectoryName(string_0), Path.GetFileNameWithoutExtension(string_0));
						image.Dispose();
						File.Delete(string_0);
						bitmap.Save(text, encoder, encoderParameters);
						return text;
					}
				}
				finally
				{
					((IDisposable)bitmap).Dispose();
				}
			}
			result = string_0;
		}
		return result;
	}
}
