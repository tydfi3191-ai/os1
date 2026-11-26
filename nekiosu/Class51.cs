using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

// Token: 0x02000547 RID: 1351
[Attribute2]
internal static class Class51
{
	// Token: 0x06002990 RID: 10640 RVA: 0x000F6B64 File Offset: 0x000F4D64
	internal static GClass1380 Circle(int int_0)
	{
		return Class51.smethod_3("circle" + int_0.ToString(), () => Class51.smethod_4(int_0, int_0, delegate(Graphics graphics_0)
		{
			graphics_0.FillEllipse(Brushes.White, 0.5f, 0.5f, (float)int_0 - 1f, (float)int_0 - 1f);
		}));
	}

	// Token: 0x06002991 RID: 10641 RVA: 0x000F6BA4 File Offset: 0x000F4DA4
	internal static GClass1380 smethod_0(int int_0, float float_0)
	{
		return Class51.smethod_3("ring" + int_0.ToString() + "/" + float_0.ToString(), () => Class51.smethod_4(int_0, int_0, delegate(Graphics graphics_0)
		{
			using (Pen pen = new Pen(Color.White, float_0))
			{
				float num = float_0 / 2f + 0.5f;
				graphics_0.DrawEllipse(pen, num, num, (float)int_0 - num * 2f, (float)int_0 - num * 2f);
			}
		}));
	}

	// Token: 0x06002992 RID: 10642 RVA: 0x000F6BFC File Offset: 0x000F4DFC
	internal static GClass1380 smethod_1(int int_0, int int_1, float float_0)
	{
		int_0 = Math.Max(1, int_0);
		int_1 = Math.Max(1, int_1);
		float cornerSize = Math.Max(0f, Math.Min(0.5f, float_0)) * (float)Math.Min(int_0, int_1) * 2f;
		return Class51.smethod_4(int_0, int_1, delegate(Graphics graphics_0)
		{
			if (cornerSize < 1f)
			{
				graphics_0.FillRectangle(Brushes.White, 0, 0, int_0, int_1);
				return;
			}
			using (GraphicsPath graphicsPath = new GraphicsPath())
			{
				RectangleF rectangleF = new RectangleF(0f, 0f, (float)int_0, (float)int_1);
				graphicsPath.AddArc(rectangleF.X, rectangleF.Y, cornerSize, cornerSize, 180f, 90f);
				graphicsPath.AddArc(rectangleF.Right - cornerSize, rectangleF.Y, cornerSize, cornerSize, 270f, 90f);
				graphicsPath.AddArc(rectangleF.Right - cornerSize, rectangleF.Bottom - cornerSize, cornerSize, cornerSize, 0f, 90f);
				graphicsPath.AddArc(rectangleF.X, rectangleF.Bottom - cornerSize, cornerSize, cornerSize, 90f, 90f);
				graphicsPath.CloseFigure();
				graphics_0.FillPath(Brushes.White, graphicsPath);
			}
		});
	}

	// Token: 0x06002993 RID: 10643 RVA: 0x000F6C94 File Offset: 0x000F4E94
	internal static GClass1380 smethod_2(string string_0)
	{
		GClass1380 result;
		try
		{
			using (FileStream fileStream = new FileStream(string_0, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
			{
				using (Image image = Image.FromStream(fileStream, false, false))
				{
					using (Bitmap bitmap = new Bitmap(image))
					{
						result = GClass1380.smethod_5(bitmap, null);
					}
				}
			}
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "loading a HUD image", GEnum206.Runtime);
			result = null;
		}
		return result;
	}

	// Token: 0x06002994 RID: 10644 RVA: 0x000F6D28 File Offset: 0x000F4F28
	private static GClass1380 smethod_3(string string_0, Func<GClass1380> func_0)
	{
		GClass1380 gclass;
		if (Class51.dictionary_0.TryGetValue(string_0, out gclass) && gclass != null && !gclass.method_4())
		{
			return gclass;
		}
		gclass = func_0();
		Class51.dictionary_0[string_0] = gclass;
		return gclass;
	}

	// Token: 0x06002995 RID: 10645 RVA: 0x000F6D68 File Offset: 0x000F4F68
	internal static GClass1380 smethod_4(int int_0, int int_1, Action<Graphics> action_0)
	{
		int_0 = Math.Min(Math.Max(1, int_0), 2048);
		int_1 = Math.Min(Math.Max(1, int_1), 2048);
		GClass1380 result;
		using (Bitmap bitmap = new Bitmap(int_0, int_1, PixelFormat.Format32bppArgb))
		{
			using (Graphics graphics = Graphics.FromImage(bitmap))
			{
				graphics.SmoothingMode = SmoothingMode.AntiAlias;
				graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
				graphics.Clear(Color.Transparent);
				action_0(graphics);
			}
			result = GClass1380.smethod_5(bitmap, null);
		}
		return result;
	}

	// Token: 0x04001E36 RID: 7734
	private static readonly Dictionary<string, GClass1380> dictionary_0 = new Dictionary<string, GClass1380>();
}
