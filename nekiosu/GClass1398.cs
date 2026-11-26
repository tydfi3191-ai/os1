using System;
using System.Collections.Generic;
using System.Text;
using OpenTK.Graphics.ES20;
using osu_ui;

// Token: 0x02000ABD RID: 2749
public static class GClass1398
{
	// Token: 0x06004C46 RID: 19526 RVA: 0x00035546 File Offset: 0x00033746
	internal static bool smethod_0()
	{
		return GControl1.version_1 >= new Version(1, 0);
	}

	// Token: 0x06004C47 RID: 19527 RVA: 0x001EADA0 File Offset: 0x001E8FA0
	private static string smethod_1(ShaderType shaderType_0)
	{
		string result;
		if (shaderType_0 != 35632)
		{
			if (shaderType_0 != 35633)
			{
				result = string.Empty;
			}
			else
			{
				result = ".vs";
			}
		}
		else
		{
			result = ".fs";
		}
		return result;
	}

	// Token: 0x06004C48 RID: 19528 RVA: 0x001EADD4 File Offset: 0x001E8FD4
	private static string smethod_2(string string_0, ShaderType shaderType_0)
	{
		string text = GClass1398.smethod_1(shaderType_0);
		if (!string_0.StartsWith("sh_"))
		{
			string_0 = "sh_" + string_0;
		}
		if (string_0.EndsWith(text))
		{
			return string_0;
		}
		return string_0 + text;
	}

	// Token: 0x06004C49 RID: 19529 RVA: 0x001EAE14 File Offset: 0x001E9014
	private static GClass1609 smethod_3(string string_0, ShaderType shaderType_0, bool bool_0)
	{
		string_0 = GClass1398.smethod_2(string_0, shaderType_0);
		GClass1609 gclass;
		if (!bool_0 && GClass1398.dictionary_0.TryGetValue(string_0, out gclass))
		{
			return gclass;
		}
		byte[] array = ResourcesStore.ResourceManager.GetObject(string_0.Replace('.', '_')) as byte[];
		if (array == null)
		{
			return null;
		}
		gclass = new GClass1609(string_0, array, shaderType_0);
		gclass.method_1();
		GClass1398.dictionary_0[string_0] = gclass;
		return gclass;
	}

	// Token: 0x06004C4A RID: 19530 RVA: 0x001EAE7C File Offset: 0x001E907C
	internal static GClass1399 smethod_4(GEnum202 genum202_0, string string_0, byte[] byte_0)
	{
		GClass1609 gclass = new GClass1609("sh_" + string_0 + ".fs", byte_0, 35632);
		gclass.method_1();
		List<GClass1609> list_ = new List<GClass1609>
		{
			GClass1398.smethod_3(genum202_0.ToString(), 35633, false),
			gclass
		};
		GClass1399 gclass2 = new GClass1399(genum202_0.ToString() + "/" + string_0, list_);
		if (!gclass2.bool_0)
		{
			string[] array = new string[6];
			array[0] = "Loading shader ";
			array[1] = genum202_0.ToString();
			array[2] = "/";
			array[3] = string_0;
			array[4] = ": ";
			int num = 5;
			StringBuilder stringBuilder_ = gclass2.stringBuilder_0;
			array[num] = ((stringBuilder_ != null) ? stringBuilder_.ToString() : null);
			GClass1479.smethod_4(string.Concat(array), GEnum206.Runtime, (GEnum245)0);
		}
		return gclass2;
	}

	// Token: 0x06004C4B RID: 19531 RVA: 0x001EAF54 File Offset: 0x001E9154
	internal static GClass1399 smethod_5(GEnum202 genum202_0, GEnum266 genum266_0, bool bool_0)
	{
		string text = string.Format("{0}/{1}", genum202_0, genum266_0);
		List<GClass1609> list = new List<GClass1609>();
		list.Add(GClass1398.smethod_3(genum202_0.ToString(), 35633, false));
		list.Add(GClass1398.smethod_3(genum266_0.ToString(), 35632, false));
		GClass1399 gclass = new GClass1399(text, list);
		if (!gclass.bool_0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Loading shader " + text + ":");
			stringBuilder.Append(gclass.stringBuilder_0);
			stringBuilder.AppendLine("Parts:");
			foreach (GClass1609 gclass2 in list)
			{
				stringBuilder.Append(gclass2.stringBuilder_0);
			}
			GClass1479.smethod_4(stringBuilder.ToString(), GEnum206.Runtime, (GEnum245)0);
		}
		return gclass;
	}

	// Token: 0x040038C4 RID: 14532
	private static Dictionary<string, GClass1609> dictionary_0 = new Dictionary<string, GClass1609>();
}
