using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;

// Token: 0x0200050A RID: 1290
[Attribute2]
internal sealed class Class28 : Class22
{
	// Token: 0x06002785 RID: 10117 RVA: 0x000E5660 File Offset: 0x000E3860
	internal Class28(Class34 class34_1, Class49 class49_1) : base(class34_1, class49_1)
	{
		Class50 @class = class49_1.method_2(Class50.smethod_2("image", "Image", "A picture from the HUD images folder. Drop pictures on the window to add them.", string.Empty, null, null));
		Func<string[]> func_;
		if ((func_ = Class28.<>O.<0>__ListImages) == null)
		{
			func_ = (Class28.<>O.<0>__ListImages = new Func<string[]>(Class28.smethod_3));
		}
		@class.func_0 = func_;
	}

	// Token: 0x1700025B RID: 603
	// (get) Token: 0x06002786 RID: 10118 RVA: 0x0001EBB1 File Offset: 0x0001CDB1
	internal static string Folder
	{
		get
		{
			return GClass515.smethod_1("HUD images");
		}
	}

	// Token: 0x06002787 RID: 10119 RVA: 0x0001EBBD File Offset: 0x0001CDBD
	internal static bool smethod_2(string string_1)
	{
		return Array.IndexOf<string>(Class28.string_0, Path.GetExtension(string_1 ?? string.Empty).ToLowerInvariant()) >= 0;
	}

	// Token: 0x06002788 RID: 10120 RVA: 0x000E56B8 File Offset: 0x000E38B8
	internal static string[] smethod_3()
	{
		string[] result;
		try
		{
			if (!Directory.Exists(Class28.Folder))
			{
				result = new string[0];
			}
			else
			{
				List<string> list = new List<string>();
				foreach (string text in Directory.GetFiles(Class28.Folder))
				{
					if (Class28.smethod_2(text))
					{
						list.Add(Path.GetFileName(text));
					}
				}
				list.Sort(StringComparer.OrdinalIgnoreCase);
				result = list.ToArray();
			}
		}
		catch (IOException)
		{
			result = new string[0];
		}
		catch (UnauthorizedAccessException)
		{
			result = new string[0];
		}
		return result;
	}

	// Token: 0x06002789 RID: 10121 RVA: 0x000E575C File Offset: 0x000E395C
	internal static string Import(string string_1)
	{
		Directory.CreateDirectory(Class28.Folder);
		string text = Path.GetFileName(string_1);
		string text2 = Path.Combine(Class28.Folder, text);
		if (string.Equals(Path.GetFullPath(string_1), Path.GetFullPath(text2), StringComparison.OrdinalIgnoreCase))
		{
			return text;
		}
		int num = 2;
		while (File.Exists(text2))
		{
			text = string.Concat(new string[]
			{
				Path.GetFileNameWithoutExtension(string_1),
				" (",
				num++.ToString(),
				")",
				Path.GetExtension(string_1)
			});
			text2 = Path.Combine(Class28.Folder, text);
		}
		File.Copy(string_1, text2);
		return text;
	}

	// Token: 0x0600278A RID: 10122 RVA: 0x000E57FC File Offset: 0x000E39FC
	private static GClass1380 smethod_4(string string_1)
	{
		if (string.IsNullOrEmpty(string_1) || string_1.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
		{
			return null;
		}
		GClass1380 gclass;
		if (Class28.dictionary_0.TryGetValue(string_1, out gclass) && gclass != null && !gclass.method_4())
		{
			return gclass;
		}
		string path = Path.Combine(Class28.Folder, string_1);
		GClass1380 gclass2 = File.Exists(path) ? Class51.smethod_2(path) : null;
		Class28.dictionary_0[string_1] = gclass2;
		return gclass2;
	}

	// Token: 0x0600278B RID: 10123 RVA: 0x000E5868 File Offset: 0x000E3A68
	internal override void Build()
	{
		GClass1380 gclass = Class28.smethod_4(this.class49_0.method_4("image"));
		if (gclass != null)
		{
			this.gclass1360_0 = base.method_0<GClass1360>(new GClass1360(gclass, (GEnum196)6, GEnum275.Centre, (GEnum263)0, base.Pivot, 0.9f, true, GStruct88.White, null), true);
			this.gclass1367_0 = null;
			return;
		}
		this.gclass1360_0 = null;
		this.gclass1367_0 = base.method_0<GClass1367>(Class22.smethod_0((Class28.smethod_3().Length == 0) ? "Drop a picture on the window" : "Pick a picture in the settings", 12f, base.Pivot, GEnum275.Centre, new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue), true), true);
	}

	// Token: 0x0600278C RID: 10124 RVA: 0x0001EBE3 File Offset: 0x0001CDE3
	internal override void Update()
	{
		if (this.gclass1367_0 != null)
		{
			this.gclass1367_0.float_3 = (Class37.IsOpen ? 1f : 0f);
			base.method_2(this.gclass1367_0, 12f);
		}
	}

	// Token: 0x04001C84 RID: 7300
	private static readonly string[] string_0 = new string[]
	{
		".png",
		".jpg",
		".jpeg",
		".bmp",
		".gif"
	};

	// Token: 0x04001C85 RID: 7301
	private static readonly Dictionary<string, GClass1380> dictionary_0 = new Dictionary<string, GClass1380>(StringComparer.OrdinalIgnoreCase);

	// Token: 0x04001C86 RID: 7302
	private GClass1360 gclass1360_0;

	// Token: 0x04001C87 RID: 7303
	private GClass1367 gclass1367_0;

	// Token: 0x0200050B RID: 1291
	[Attribute2]
	[CompilerGenerated]
	private static class <>O
	{
		// Token: 0x04001C88 RID: 7304
		public static Func<string[]> <0>__ListImages;
	}
}
