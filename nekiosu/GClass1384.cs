using System;
using System.Drawing;
using System.IO;

// Token: 0x02000A9F RID: 2719
public static class GClass1384
{
	// Token: 0x06004B7B RID: 19323 RVA: 0x001E7988 File Offset: 0x001E5B88
	public static Bitmap smethod_0(string string_1)
	{
		Stream manifestResourceStream = typeof(GClass1384).Assembly.GetManifestResourceStream("nekiosu.Textures." + string_1 + ".png");
		if (manifestResourceStream == null)
		{
			return null;
		}
		Bitmap result;
		using (manifestResourceStream)
		{
			using (Bitmap bitmap = new Bitmap(manifestResourceStream))
			{
				result = new Bitmap(bitmap);
			}
		}
		return result;
	}

	// Token: 0x0400383F RID: 14399
	private const string string_0 = "nekiosu.Textures.";
}
