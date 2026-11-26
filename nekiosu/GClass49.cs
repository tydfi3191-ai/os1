using System;
using System.Collections.Generic;
using System.Xml.Linq;

// Token: 0x02000161 RID: 353
[GAttribute17(0)]
[GAttribute18(1)]
public sealed class GClass49 : GClass47, GInterface14, GInterface17
{
	// Token: 0x06000C15 RID: 3093 RVA: 0x0000DD9E File Offset: 0x0000BF9E
	[GAttribute17(2)]
	[GAttribute18(2)]
	public override string Method13406()
	{
		return this.Method7756().Value;
	}

	// Token: 0x06000C16 RID: 3094 RVA: 0x0000DDAB File Offset: 0x0000BFAB
	[GAttribute18(2)]
	[GAttribute17(2)]
	public override void Method13407(string string_0)
	{
		this.Method7756().Value = (string_0 ?? string.Empty);
	}

	// Token: 0x06000C17 RID: 3095 RVA: 0x0000DDC2 File Offset: 0x0000BFC2
	[GAttribute17(2)]
	[GAttribute18(2)]
	public override string Method13408()
	{
		return this.Method7756().Name.LocalName;
	}

	// Token: 0x06000C18 RID: 3096 RVA: 0x0000DDD4 File Offset: 0x0000BFD4
	[GAttribute18(2)]
	[GAttribute17(2)]
	public override string Method13409()
	{
		return this.Method7756().Name.NamespaceName;
	}

	// Token: 0x06000C19 RID: 3097 RVA: 0x00007658 File Offset: 0x00005858
	public GClass49(XElement xelement_0) : base(xelement_0)
	{
	}

	// Token: 0x06000C1A RID: 3098 RVA: 0x0000DDE6 File Offset: 0x0000BFE6
	private XElement Method7756()
	{
		return (XElement)base.GetXmlNode5349_6752();
	}

	// Token: 0x06000C1B RID: 3099 RVA: 0x0005D39C File Offset: 0x0005B59C
	public void Method7757(GInterface17 ginterface17_0)
	{
		GClass44 gclass = (GClass44)ginterface17_0;
		this.Method7756().Add(gclass.GetXmlNode5349_6752());
		this.list = null;
	}

	// Token: 0x06000C1C RID: 3100 RVA: 0x0005D3C8 File Offset: 0x0005B5C8
	public List<GInterface17> Method7758()
	{
		if (this.list == null)
		{
			if (!this.Method7756().HasAttributes && !this.Method7759(this.Method13409()))
			{
				this.list = GClass479.list4;
			}
			else
			{
				this.list = new List<GInterface17>();
				foreach (XAttribute xattribute_ in this.Method7756().Attributes())
				{
					this.list.Add(new GClass52(xattribute_));
				}
				string text = this.Method13409();
				if (this.Method7759(text))
				{
					this.list.Insert(0, new GClass52(new XAttribute("xmlns", text)));
				}
			}
		}
		return this.list;
	}

	// Token: 0x06000C1D RID: 3101 RVA: 0x0005D49C File Offset: 0x0005B69C
	private bool Method7759(string string_0)
	{
		if (!GClass164.Method6824(string_0))
		{
			GInterface17 ginterface = this.Method13410();
			if (string_0 != ((ginterface != null) ? ginterface.Method13409() : null) && GClass164.Method6824(this.Method7761(string_0)))
			{
				bool flag = false;
				if (this.Method7756().HasAttributes)
				{
					foreach (XAttribute xattribute in this.Method7756().Attributes())
					{
						if (xattribute.Name.LocalName == "xmlns" && GClass164.Method6824(xattribute.Name.NamespaceName) && xattribute.Value == string_0)
						{
							flag = true;
						}
					}
				}
				if (!flag)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06000C1E RID: 3102 RVA: 0x0000DDF3 File Offset: 0x0000BFF3
	public override GInterface17 Method11617(GInterface17 ginterface17_0)
	{
		GInterface17 result = base.Method11617(ginterface17_0);
		this.list = null;
		return result;
	}

	// Token: 0x06000C1F RID: 3103 RVA: 0x0000DE03 File Offset: 0x0000C003
	[return: GAttribute17(2)]
	public string Method7761(string string_0)
	{
		return this.Method7756().GetPrefixOfNamespace(string_0);
	}

	// Token: 0x06000C20 RID: 3104 RVA: 0x0000DE16 File Offset: 0x0000C016
	public bool Method7762()
	{
		return this.Method7756().IsEmpty;
	}

	// Token: 0x040005F0 RID: 1520
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	private List<GInterface17> list;
}
