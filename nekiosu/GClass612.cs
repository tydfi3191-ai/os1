using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using OpenTK.Graphics.ES20;

// Token: 0x0200043D RID: 1085
public sealed class GClass612
{
	// Token: 0x060021CE RID: 8654 RVA: 0x000B5BF8 File Offset: 0x000B3DF8
	internal unsafe static void smethod_0(bool bool_0)
	{
		try
		{
			GClass612.GClass613 captureClosure = new GClass612.GClass613();
			GClass1519.smethod_23("shutter", 100, (GEnum199)3, false);
			string text = Path.Combine(GClass527.smethod_3(), "Screenshots");
			Directory.CreateDirectory(text);
			captureClosure.string_0 = string.Empty;
			int num = GClass1486.gclass1493_20;
			do
			{
				num++;
				captureClosure.string_0 = Path.Combine(text, string.Format("screenshot{0:000}", num));
			}
			while (File.Exists(captureClosure.string_0 + ".jpg") || File.Exists(captureClosure.string_0 + ".png"));
			captureClosure.string_0 = captureClosure.string_0 + "." + GClass1486.gclass1494_10.ToString().ToLower();
			Bitmap bitmap = new Bitmap(GClass1187.gclass1433_0.int_0, GClass1187.gclass1433_0.int_1, PixelFormat.Format32bppArgb);
			try
			{
				int int_ = GClass1187.gclass1433_0.int_0;
				int int_2 = GClass1187.gclass1433_0.int_1;
				BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, bitmap.Width, bitmap.Height), ImageLockMode.ReadWrite, bitmap.PixelFormat);
				GL.ReadPixels(GControl1.rectangle_1.Left, GControl1.rectangle_1.Top, int_, int_2, 6408, 5121, bitmapData.Scan0);
				byte* ptr = (byte*)((void*)bitmapData.Scan0);
				for (int i = 0; i < int_2; i++)
				{
					byte* ptr2 = ptr + i * bitmapData.Stride;
					for (int j = 0; j < int_ * 4; j += 4)
					{
						byte* ptr3 = ptr2 + j;
						byte b = *ptr3;
						*ptr3 = ptr3[2];
						ptr3[2] = b;
					}
				}
				bitmap.UnlockBits(bitmapData);
				bitmap.RotateFlip(RotateFlipType.Rotate180FlipX);
				using (Bitmap bitmap2 = bitmap.Clone(new Rectangle(0, 0, bitmap.Width, bitmap.Height), PixelFormat.Format24bppRgb))
				{
					bitmap2.Save(captureClosure.string_0, (GClass1486.gclass1494_10 == GEnum228.Jpg) ? ImageFormat.Jpeg : ImageFormat.Png);
				}
			}
			finally
			{
				((IDisposable)bitmap).Dispose();
			}
			GClass1486.gclass1493_20.method_6(num);
			Class119.smethod_0();
			GClass1233.smethod_4("Saved screenshot to " + captureClosure.string_0, GStruct88.BlueViolet, 6000, delegate
			{
				GClass1187.smethod_50(captureClosure.string_0);
			});
		}
		catch
		{
			GClass1233.smethod_4("Screnshot capture failed!", GStruct88.Red, 3000, null);
		}
	}

	// Token: 0x0200043E RID: 1086
	public sealed class GClass613
	{
		// Token: 0x0400172E RID: 5934
		public string string_0;
	}
}
