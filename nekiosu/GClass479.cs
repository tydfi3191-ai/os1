using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.Linq;

// Token: 0x020000D0 RID: 208
[GAttribute17(0)]
[ComVisible(false)]
[GAttribute18(1)]
public sealed class GClass479 : GClass470
{
	// Token: 0x1700002F RID: 47
	// (get) Token: 0x0600055C RID: 1372 RVA: 0x000092B1 File Offset: 0x000074B1
	// (set) Token: 0x0600055D RID: 1373 RVA: 0x000092B9 File Offset: 0x000074B9
	[GAttribute17(2)]
	public string Text3314
	{
		[GAttribute18(2)]
		get
		{
			return this.text7;
		}
		[GAttribute18(2)]
		set
		{
			this.text7 = value;
		}
	}

	// Token: 0x0600055E RID: 1374 RVA: 0x000092C2 File Offset: 0x000074C2
	public bool GetFlag3311_4229()
	{
		return this.flag2;
	}

	// Token: 0x0600055F RID: 1375 RVA: 0x000092CA File Offset: 0x000074CA
	public void SetFlag3311_4230(bool bool_0)
	{
		this.flag2 = bool_0;
	}

	// Token: 0x06000560 RID: 1376 RVA: 0x000092D3 File Offset: 0x000074D3
	public bool GetFlag3312_4231()
	{
		return this.flag3;
	}

	// Token: 0x06000561 RID: 1377 RVA: 0x000092DB File Offset: 0x000074DB
	public void SetFlag3312_4232(bool bool_0)
	{
		this.flag3 = bool_0;
	}

	// Token: 0x06000562 RID: 1378 RVA: 0x000092E4 File Offset: 0x000074E4
	public bool GetFlag3313_4233()
	{
		return this.flag4;
	}

	// Token: 0x06000563 RID: 1379 RVA: 0x000092EC File Offset: 0x000074EC
	public void SetFlag3313_4234(bool bool_0)
	{
		this.flag4 = bool_0;
	}

	// Token: 0x06000564 RID: 1380 RVA: 0x00046984 File Offset: 0x00044B84
	public override void WriteJson(GClass92 gclass92_0, [GAttribute17(2)] object object_0, GClass102 gclass102_0)
	{
		if (object_0 == null)
		{
			gclass92_0.WriteNull();
			return;
		}
		GInterface17 ginterface17_ = this.Method4235(object_0);
		XmlNamespaceManager xmlNamespaceManager_ = new XmlNamespaceManager(new NameTable());
		this.Method4236(ginterface17_, xmlNamespaceManager_);
		if (!this.GetFlag3312_4231())
		{
			gclass92_0.WriteStartObject();
		}
		this.Method4243(gclass92_0, ginterface17_, xmlNamespaceManager_, !this.GetFlag3312_4231());
		if (!this.GetFlag3312_4231())
		{
			gclass92_0.WriteEndObject();
		}
	}

	// Token: 0x06000565 RID: 1381 RVA: 0x000469E4 File Offset: 0x00044BE4
	private GInterface17 Method4235(object object_0)
	{
		XObject xobject = object_0 as XObject;
		if (xobject != null)
		{
			return GClass47.Method6996(xobject);
		}
		XmlNode xmlNode = object_0 as XmlNode;
		if (xmlNode == null)
		{
			throw new ArgumentException("Value must be an XML object.", "value");
		}
		return GClass159.Method6756(xmlNode);
	}

	// Token: 0x06000566 RID: 1382 RVA: 0x00046A24 File Offset: 0x00044C24
	private void Method4236(GInterface17 ginterface17_0, XmlNamespaceManager xmlNamespaceManager_0)
	{
		List<GInterface17> list = null;
		GInterface17 ginterface = ginterface17_0;
		while ((ginterface = ginterface.Method13410()) != null)
		{
			if (ginterface.GetXmlDeclaration_11618() == XmlNodeType.Element)
			{
				if (list == null)
				{
					list = new List<GInterface17>();
				}
				list.Add(ginterface);
			}
		}
		if (list == null)
		{
			return;
		}
		list.Reverse();
		foreach (GInterface17 ginterface2 in list)
		{
			xmlNamespaceManager_0.PushScope();
			foreach (GInterface17 ginterface3 in ginterface2.List5353)
			{
				if (ginterface3.Method13409() == "http://www.w3.org/2000/xmlns/" && ginterface3.Method13408() != "xmlns")
				{
					xmlNamespaceManager_0.AddNamespace(ginterface3.Method13408(), ginterface3.Method13406());
				}
			}
		}
	}

	// Token: 0x06000567 RID: 1383 RVA: 0x00046B1C File Offset: 0x00044D1C
	private string Method4237(GInterface17 ginterface17_0, XmlNamespaceManager xmlNamespaceManager_0)
	{
		string text = (ginterface17_0.Method13409() == null || (ginterface17_0.Method13408() == "xmlns" && ginterface17_0.Method13409() == "http://www.w3.org/2000/xmlns/")) ? null : xmlNamespaceManager_0.LookupPrefix(ginterface17_0.Method13409());
		if (!GClass164.Method6824(text))
		{
			return text + ":" + XmlConvert.DecodeName(ginterface17_0.Method13408());
		}
		return XmlConvert.DecodeName(ginterface17_0.Method13408());
	}

	// Token: 0x06000568 RID: 1384 RVA: 0x00046B90 File Offset: 0x00044D90
	private string Method4238(GInterface17 ginterface17_0, XmlNamespaceManager xmlNamespaceManager_0)
	{
		switch (ginterface17_0.GetXmlDeclaration_11618())
		{
		case XmlNodeType.Element:
			if (ginterface17_0.Method13409() == "http://james.newtonking.com/projects/json")
			{
				return "$" + ginterface17_0.Method13408();
			}
			return this.Method4237(ginterface17_0, xmlNamespaceManager_0);
		case XmlNodeType.Attribute:
			if (ginterface17_0.Method13409() == "http://james.newtonking.com/projects/json")
			{
				return "$" + ginterface17_0.Method13408();
			}
			return "@" + this.Method4237(ginterface17_0, xmlNamespaceManager_0);
		case XmlNodeType.Text:
			return "#text";
		case XmlNodeType.CDATA:
			return "#cdata-section";
		case XmlNodeType.ProcessingInstruction:
			return "?" + this.Method4237(ginterface17_0, xmlNamespaceManager_0);
		case XmlNodeType.Comment:
			return "#comment";
		case XmlNodeType.DocumentType:
			return "!" + this.Method4237(ginterface17_0, xmlNamespaceManager_0);
		case XmlNodeType.Whitespace:
			return "#whitespace";
		case XmlNodeType.SignificantWhitespace:
			return "#significant-whitespace";
		case XmlNodeType.XmlDeclaration:
			return "?xml";
		}
		throw new GException3("Unexpected XmlNodeType when getting node name: " + ginterface17_0.GetXmlDeclaration_11618().ToString());
	}

	// Token: 0x06000569 RID: 1385 RVA: 0x00046CC4 File Offset: 0x00044EC4
	private bool Method4239(GInterface17 ginterface17_0)
	{
		foreach (GInterface17 ginterface in ginterface17_0.List5353)
		{
			if (ginterface.Method13408() == "Array" && ginterface.Method13409() == "http://james.newtonking.com/projects/json")
			{
				return XmlConvert.ToBoolean(ginterface.Method13406());
			}
		}
		return false;
	}

	// Token: 0x0600056A RID: 1386 RVA: 0x00046D48 File Offset: 0x00044F48
	private void Method4240(GClass92 gclass92_0, GInterface17 ginterface17_0, XmlNamespaceManager xmlNamespaceManager_0, bool bool_0)
	{
		int count = ginterface17_0.List5352.Count;
		if (count == 0)
		{
			return;
		}
		if (count == 1)
		{
			string string_ = this.Method4238(ginterface17_0.List5352[0], xmlNamespaceManager_0);
			this.Method4241(gclass92_0, xmlNamespaceManager_0, bool_0, ginterface17_0.List5352, string_);
			return;
		}
		Dictionary<string, object> dictionary = null;
		string text = null;
		for (int i = 0; i < ginterface17_0.List5352.Count; i++)
		{
			GInterface17 ginterface = ginterface17_0.List5352[i];
			string text2 = this.Method4238(ginterface, xmlNamespaceManager_0);
			object obj;
			if (dictionary == null)
			{
				if (text == null)
				{
					text = text2;
				}
				else if (!(text2 == text))
				{
					dictionary = new Dictionary<string, object>();
					if (i > 1)
					{
						List<GInterface17> list = new List<GInterface17>(i);
						for (int j = 0; j < i; j++)
						{
							list.Add(ginterface17_0.List5352[j]);
						}
						dictionary.Add(text, list);
					}
					else
					{
						dictionary.Add(text, ginterface17_0.List5352[0]);
					}
					dictionary.Add(text2, ginterface);
				}
			}
			else if (!dictionary.TryGetValue(text2, out obj))
			{
				dictionary.Add(text2, ginterface);
			}
			else
			{
				List<GInterface17> list2 = obj as List<GInterface17>;
				if (list2 == null)
				{
					Dictionary<string, object> dictionary2 = dictionary;
					string key = text2;
					List<GInterface17> list3 = new List<GInterface17>();
					list3.Add((GInterface17)obj);
					object obj2 = list3;
					dictionary2[key] = list3;
					list2 = (List<GInterface17>)obj2;
				}
				list2.Add(ginterface);
			}
		}
		if (dictionary == null)
		{
			this.Method4241(gclass92_0, xmlNamespaceManager_0, bool_0, ginterface17_0.List5352, text);
			return;
		}
		foreach (KeyValuePair<string, object> keyValuePair in dictionary)
		{
			List<GInterface17> list4 = keyValuePair.Value as List<GInterface17>;
			if (list4 != null)
			{
				this.Method4241(gclass92_0, xmlNamespaceManager_0, bool_0, list4, keyValuePair.Key);
			}
			else
			{
				this.Method4241(gclass92_0, xmlNamespaceManager_0, bool_0, (GInterface17)keyValuePair.Value, keyValuePair.Key);
			}
		}
	}

	// Token: 0x0600056B RID: 1387 RVA: 0x00046F38 File Offset: 0x00045138
	private void Method4241(GClass92 gclass92_0, XmlNamespaceManager xmlNamespaceManager_0, bool bool_0, List<GInterface17> list_0, string string_0)
	{
		if (list_0.Count == 1 && !this.Method4239(list_0[0]))
		{
			this.Method4243(gclass92_0, list_0[0], xmlNamespaceManager_0, bool_0);
			return;
		}
		if (bool_0)
		{
			gclass92_0.WritePropertyName(string_0);
		}
		gclass92_0.WriteStartArray();
		for (int i = 0; i < list_0.Count; i++)
		{
			this.Method4243(gclass92_0, list_0[i], xmlNamespaceManager_0, false);
		}
		gclass92_0.WriteEndArray();
	}

	// Token: 0x0600056C RID: 1388 RVA: 0x000092F5 File Offset: 0x000074F5
	private void Method4241(GClass92 gclass92_0, XmlNamespaceManager xmlNamespaceManager_0, bool bool_0, GInterface17 ginterface17_0, string string_0)
	{
		if (!this.Method4239(ginterface17_0))
		{
			this.Method4243(gclass92_0, ginterface17_0, xmlNamespaceManager_0, bool_0);
			return;
		}
		if (bool_0)
		{
			gclass92_0.WritePropertyName(string_0);
		}
		gclass92_0.WriteStartArray();
		this.Method4243(gclass92_0, ginterface17_0, xmlNamespaceManager_0, false);
		gclass92_0.WriteEndArray();
	}

	// Token: 0x0600056D RID: 1389 RVA: 0x00046FAC File Offset: 0x000451AC
	private void Method4243(GClass92 gclass92_0, GInterface17 ginterface17_0, XmlNamespaceManager xmlNamespaceManager_0, bool bool_0)
	{
		switch (ginterface17_0.GetXmlDeclaration_11618())
		{
		case XmlNodeType.Element:
			if (this.Method4239(ginterface17_0) && GClass479.Method4244(ginterface17_0) && ginterface17_0.List5352.Count > 0)
			{
				this.Method4240(gclass92_0, ginterface17_0, xmlNamespaceManager_0, false);
				return;
			}
			xmlNamespaceManager_0.PushScope();
			foreach (GInterface17 ginterface in ginterface17_0.List5353)
			{
				if (ginterface.Method13409() == "http://www.w3.org/2000/xmlns/")
				{
					string prefix = (ginterface.Method13408() != "xmlns") ? XmlConvert.DecodeName(ginterface.Method13408()) : string.Empty;
					string text = ginterface.Method13406();
					if (text == null)
					{
						throw new GException3("Namespace attribute must have a value.");
					}
					xmlNamespaceManager_0.AddNamespace(prefix, text);
				}
			}
			if (bool_0)
			{
				gclass92_0.WritePropertyName(this.Method4238(ginterface17_0, xmlNamespaceManager_0));
			}
			if (!this.Method4259(ginterface17_0.List5353) && ginterface17_0.List5352.Count == 1 && ginterface17_0.List5352[0].GetXmlDeclaration_11618() == XmlNodeType.Text)
			{
				gclass92_0.WriteValue(ginterface17_0.List5352[0].Method13406());
			}
			else if (ginterface17_0.List5352.Count == 0 && ginterface17_0.List5353.Count == 0)
			{
				if (((GInterface14)ginterface17_0).Method7762())
				{
					gclass92_0.WriteNull();
				}
				else
				{
					gclass92_0.WriteValue(string.Empty);
				}
			}
			else
			{
				gclass92_0.WriteStartObject();
				for (int i = 0; i < ginterface17_0.List5353.Count; i++)
				{
					this.Method4243(gclass92_0, ginterface17_0.List5353[i], xmlNamespaceManager_0, true);
				}
				this.Method4240(gclass92_0, ginterface17_0, xmlNamespaceManager_0, true);
				gclass92_0.WriteEndObject();
			}
			xmlNamespaceManager_0.PopScope();
			return;
		case XmlNodeType.Attribute:
		case XmlNodeType.Text:
		case XmlNodeType.CDATA:
		case XmlNodeType.ProcessingInstruction:
		case XmlNodeType.Whitespace:
		case XmlNodeType.SignificantWhitespace:
			if ((!(ginterface17_0.Method13409() == "http://www.w3.org/2000/xmlns/") || !(ginterface17_0.Method13406() == "http://james.newtonking.com/projects/json")) && (!(ginterface17_0.Method13409() == "http://james.newtonking.com/projects/json") || !(ginterface17_0.Method13408() == "Array")))
			{
				if (bool_0)
				{
					gclass92_0.WritePropertyName(this.Method4238(ginterface17_0, xmlNamespaceManager_0));
				}
				gclass92_0.WriteValue(ginterface17_0.Method13406());
				return;
			}
			break;
		case XmlNodeType.EntityReference:
		case XmlNodeType.Entity:
		case XmlNodeType.Notation:
		case XmlNodeType.EndElement:
		case XmlNodeType.EndEntity:
			goto IL_33C;
		case XmlNodeType.Comment:
			if (bool_0)
			{
				gclass92_0.WriteComment(ginterface17_0.Method13406());
				return;
			}
			break;
		case XmlNodeType.Document:
		case XmlNodeType.DocumentFragment:
			this.Method4240(gclass92_0, ginterface17_0, xmlNamespaceManager_0, bool_0);
			return;
		case XmlNodeType.DocumentType:
		{
			GInterface10 ginterface2 = (GInterface10)ginterface17_0;
			gclass92_0.WritePropertyName(this.Method4238(ginterface17_0, xmlNamespaceManager_0));
			gclass92_0.WriteStartObject();
			if (!GClass164.Method6824(ginterface2.Text3100))
			{
				gclass92_0.WritePropertyName("@name");
				gclass92_0.WriteValue(ginterface2.Text3100);
			}
			if (!GClass164.Method6824(ginterface2.Method4005()))
			{
				gclass92_0.WritePropertyName("@public");
				gclass92_0.WriteValue(ginterface2.Method4005());
			}
			if (!GClass164.Method6824(ginterface2.Method4004()))
			{
				gclass92_0.WritePropertyName("@system");
				gclass92_0.WriteValue(ginterface2.Method4004());
			}
			if (!GClass164.Method6824(ginterface2.Method4006()))
			{
				gclass92_0.WritePropertyName("@internalSubset");
				gclass92_0.WriteValue(ginterface2.Method4006());
			}
			gclass92_0.WriteEndObject();
			return;
		}
		case XmlNodeType.XmlDeclaration:
		{
			GInterface15 ginterface3 = (GInterface15)ginterface17_0;
			gclass92_0.WritePropertyName(this.Method4238(ginterface17_0, xmlNamespaceManager_0));
			gclass92_0.WriteStartObject();
			if (!GClass164.Method6824(ginterface3.Method11619()))
			{
				gclass92_0.WritePropertyName("@version");
				gclass92_0.WriteValue(ginterface3.Method11619());
			}
			if (!GClass164.Method6824(ginterface3.Method11620()))
			{
				gclass92_0.WritePropertyName("@encoding");
				gclass92_0.WriteValue(ginterface3.Method11620());
			}
			if (!GClass164.Method6824(ginterface3.Method11622()))
			{
				gclass92_0.WritePropertyName("@standalone");
				gclass92_0.WriteValue(ginterface3.Method11622());
			}
			gclass92_0.WriteEndObject();
			return;
		}
		default:
			goto IL_33C;
		}
		return;
		IL_33C:
		throw new GException3("Unexpected XmlNodeType when serializing nodes: " + ginterface17_0.GetXmlDeclaration_11618().ToString());
	}

	// Token: 0x0600056E RID: 1390 RVA: 0x000473C0 File Offset: 0x000455C0
	private static bool Method4244(GInterface17 ginterface17_0)
	{
		using (List<GInterface17>.Enumerator enumerator = ginterface17_0.List5352.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Method13408() != ginterface17_0.Method13408())
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x0600056F RID: 1391 RVA: 0x00047428 File Offset: 0x00045628
	[return: GAttribute17(2)]
	public override object ReadJson(GClass86 gclass86_0, Type type_0, [GAttribute17(2)] object object_0, GClass102 gclass102_0)
	{
		GEnum108 tokenType = gclass86_0.GetTokenType();
		if (tokenType != GEnum108.StartObject)
		{
			if (tokenType == GEnum108.Null)
			{
				return null;
			}
			throw GException3.Method1687(gclass86_0, "XmlNodeConverter can only convert JSON that begins with an object.");
		}
		else
		{
			XmlNamespaceManager xmlNamespaceManager_ = new XmlNamespaceManager(new NameTable());
			GInterface7 ginterface = null;
			GInterface17 ginterface2 = null;
			if (typeof(XObject).IsAssignableFrom(type_0))
			{
				if (type_0 != typeof(XContainer) && type_0 != typeof(XDocument) && type_0 != typeof(XElement) && type_0 != typeof(XNode) && type_0 != typeof(XObject))
				{
					throw GException3.Method1687(gclass86_0, "XmlNodeConverter only supports deserializing XDocument, XElement, XContainer, XNode or XObject.");
				}
				ginterface = new GClass48(new XDocument());
				ginterface2 = ginterface;
			}
			if (typeof(XmlNode).IsAssignableFrom(type_0))
			{
				if (type_0 != typeof(XmlDocument) && type_0 != typeof(XmlElement) && type_0 != typeof(XmlNode))
				{
					throw GException3.Method1687(gclass86_0, "XmlNodeConverter only supports deserializing XmlDocument, XmlElement or XmlNode.");
				}
				ginterface = new GClass160(new XmlDocument
				{
					XmlResolver = null
				});
				ginterface2 = ginterface;
			}
			if (ginterface == null || ginterface2 == null)
			{
				throw GException3.Method1687(gclass86_0, "Unexpected type when converting XML: " + ((type_0 != null) ? type_0.ToString() : null));
			}
			if (!GClass164.Method6824(this.Text3314))
			{
				this.Method4246(gclass86_0, ginterface, ginterface2, this.Text3314, xmlNamespaceManager_);
			}
			else
			{
				gclass86_0.Method2843();
				this.Method4257(gclass86_0, ginterface, xmlNamespaceManager_, ginterface2);
			}
			if (type_0 == typeof(XElement))
			{
				XElement xelement = (XElement)ginterface.RecoveredType15909193.GetXmlNode5349_6752();
				xelement.Remove();
				return xelement;
			}
			if (type_0 == typeof(XmlElement))
			{
				return ginterface.RecoveredType15909193.GetXmlNode5349_6752();
			}
			return ginterface.GetXmlNode5349_6752();
		}
	}

	// Token: 0x06000570 RID: 1392 RVA: 0x000475F0 File Offset: 0x000457F0
	private void Method4245(GClass86 gclass86_0, GInterface7 ginterface7_0, XmlNamespaceManager xmlNamespaceManager_0, string string_0, GInterface17 ginterface17_0)
	{
		if (!this.GetFlag3313_4233())
		{
			if (string_0 == "#text")
			{
				ginterface17_0.Method11617(ginterface7_0.CreateTextNode(GClass479.Method4249(gclass86_0)));
				return;
			}
			if (string_0 == "#cdata-section")
			{
				ginterface17_0.Method11617(ginterface7_0.CreateCDataSection(GClass479.Method4249(gclass86_0)));
				return;
			}
			if (string_0 == "#whitespace")
			{
				ginterface17_0.Method11617(ginterface7_0.CreateWhitespace(GClass479.Method4249(gclass86_0)));
				return;
			}
			if (string_0 == "#significant-whitespace")
			{
				ginterface17_0.Method11617(ginterface7_0.CreateSignificantWhitespace(GClass479.Method4249(gclass86_0)));
				return;
			}
			if (!GClass164.Method6824(string_0) && string_0[0] == '?')
			{
				this.Method4254(gclass86_0, ginterface7_0, ginterface17_0, string_0);
				return;
			}
			if (string.Equals(string_0, "!DOCTYPE", StringComparison.OrdinalIgnoreCase))
			{
				this.Method4255(gclass86_0, ginterface7_0, ginterface17_0);
				return;
			}
		}
		if (gclass86_0.GetTokenType() == GEnum108.StartArray)
		{
			this.Method4250(gclass86_0, ginterface7_0, string_0, ginterface17_0, xmlNamespaceManager_0);
			return;
		}
		this.Method4246(gclass86_0, ginterface7_0, ginterface17_0, string_0, xmlNamespaceManager_0);
	}

	// Token: 0x06000571 RID: 1393 RVA: 0x000476F4 File Offset: 0x000458F4
	private void Method4246(GClass86 gclass86_0, GInterface7 ginterface7_0, GInterface17 ginterface17_0, string string_0, XmlNamespaceManager xmlNamespaceManager_0)
	{
		if (GClass164.Method6824(string_0))
		{
			throw GException3.Method1687(gclass86_0, "XmlNodeConverter cannot convert JSON with an empty property name to XML.");
		}
		Dictionary<string, string> dictionary_ = null;
		string string_ = null;
		if (!this.GetFlag3313_4233())
		{
			dictionary_ = (this.Method4252(gclass86_0) ? this.Method4253(gclass86_0, xmlNamespaceManager_0) : null);
			string_ = GClass221.Method11632(string_0);
			if (string_0.Method6843('@'))
			{
				string text = string_0.Substring(1);
				string string_2 = GClass221.Method11632(text);
				GClass479.Method4248(gclass86_0, ginterface7_0, ginterface17_0, string_0, text, xmlNamespaceManager_0, string_2);
				return;
			}
			if (string_0.Method6843('$'))
			{
				if (string_0 == "$values")
				{
					string_0 = string_0.Substring(1);
					string_ = xmlNamespaceManager_0.LookupPrefix("http://james.newtonking.com/projects/json");
					this.Method4247(gclass86_0, ginterface7_0, ginterface17_0, string_0, xmlNamespaceManager_0, string_, dictionary_);
					return;
				}
				if (string_0 == "$id" || string_0 == "$ref" || string_0 == "$type" || string_0 == "$value")
				{
					string string_3 = string_0.Substring(1);
					string string_4 = xmlNamespaceManager_0.LookupPrefix("http://james.newtonking.com/projects/json");
					GClass479.Method4248(gclass86_0, ginterface7_0, ginterface17_0, string_0, string_3, xmlNamespaceManager_0, string_4);
					return;
				}
			}
		}
		else if (this.Method4252(gclass86_0))
		{
			gclass86_0.Method2843();
		}
		this.Method4247(gclass86_0, ginterface7_0, ginterface17_0, string_0, xmlNamespaceManager_0, string_, dictionary_);
	}

	// Token: 0x06000572 RID: 1394 RVA: 0x00047830 File Offset: 0x00045A30
	private void Method4247(GClass86 gclass86_0, GInterface7 ginterface7_0, GInterface17 ginterface17_0, string string_0, XmlNamespaceManager xmlNamespaceManager_0, [GAttribute17(2)] string string_1, [GAttribute17(new byte[]
	{
		2,
		1,
		2
	})] Dictionary<string, string> dictionary_0)
	{
		GInterface14 ginterface = this.Method4247(string_0, ginterface7_0, string_1, xmlNamespaceManager_0);
		ginterface17_0.Method11617(ginterface);
		if (dictionary_0 != null)
		{
			foreach (KeyValuePair<string, string> keyValuePair in dictionary_0)
			{
				string string_2 = XmlConvert.EncodeName(keyValuePair.Key);
				string text = GClass221.Method11632(keyValuePair.Key);
				GInterface17 ginterface17_ = (!GClass164.Method6824(text)) ? ginterface7_0.Method116152(string_2, xmlNamespaceManager_0.LookupNamespace(text) ?? string.Empty, keyValuePair.Value) : ginterface7_0.Method116152(string_2, keyValuePair.Value);
				ginterface.Method7757(ginterface17_);
			}
		}
		switch (gclass86_0.GetTokenType())
		{
		case GEnum108.Integer:
		case GEnum108.Float:
		case GEnum108.String:
		case GEnum108.Boolean:
		case GEnum108.Date:
		case GEnum108.Bytes:
		{
			string text2 = GClass479.Method4249(gclass86_0);
			if (text2 != null)
			{
				ginterface.Method11617(ginterface7_0.CreateTextNode(text2));
				return;
			}
			return;
		}
		case GEnum108.Null:
			return;
		case GEnum108.EndObject:
			xmlNamespaceManager_0.RemoveNamespace(string.Empty, xmlNamespaceManager_0.DefaultNamespace);
			return;
		}
		xmlNamespaceManager_0.PushScope();
		this.Method4257(gclass86_0, ginterface7_0, xmlNamespaceManager_0, ginterface);
		xmlNamespaceManager_0.PopScope();
		xmlNamespaceManager_0.RemoveNamespace(string.Empty, xmlNamespaceManager_0.DefaultNamespace);
	}

	// Token: 0x06000573 RID: 1395 RVA: 0x00047994 File Offset: 0x00045B94
	private static void Method4248(GClass86 gclass86_0, GInterface7 ginterface7_0, GInterface17 ginterface17_0, string string_0, string string_1, XmlNamespaceManager xmlNamespaceManager_0, [GAttribute17(2)] string string_2)
	{
		if (ginterface17_0.GetXmlDeclaration_11618() == XmlNodeType.Document)
		{
			throw GException3.Method1687(gclass86_0, "JSON root object has property '{0}' that will be converted to an attribute. A root object cannot have any attribute properties. Consider specifying a DeserializeRootElementName.".Method6825(CultureInfo.InvariantCulture, string_0));
		}
		string string_3 = XmlConvert.EncodeName(string_1);
		string text = GClass479.Method4249(gclass86_0);
		GInterface17 ginterface17_ = (!GClass164.Method6824(string_2)) ? ginterface7_0.Method116152(string_3, xmlNamespaceManager_0.LookupNamespace(string_2), text) : ginterface7_0.Method116152(string_3, text);
		((GInterface14)ginterface17_0).Method7757(ginterface17_);
	}

	// Token: 0x06000574 RID: 1396 RVA: 0x00047A04 File Offset: 0x00045C04
	[return: GAttribute17(2)]
	private static string Method4249(GClass86 gclass86_0)
	{
		switch (gclass86_0.GetTokenType())
		{
		case GEnum108.Integer:
		{
			object value = gclass86_0.GetValue();
			if (value is BigInteger)
			{
				return ((BigInteger)value).ToString(CultureInfo.InvariantCulture);
			}
			return XmlConvert.ToString(Convert.ToInt64(gclass86_0.GetValue(), CultureInfo.InvariantCulture));
		}
		case GEnum108.Float:
		{
			object value = gclass86_0.GetValue();
			if (value is decimal)
			{
				decimal value2 = (decimal)value;
				return XmlConvert.ToString(value2);
			}
			value = gclass86_0.GetValue();
			if (value is float)
			{
				float value3 = (float)value;
				return XmlConvert.ToString(value3);
			}
			return XmlConvert.ToString(Convert.ToDouble(gclass86_0.GetValue(), CultureInfo.InvariantCulture));
		}
		case GEnum108.String:
		{
			object value4 = gclass86_0.GetValue();
			if (value4 == null)
			{
				return null;
			}
			return value4.ToString();
		}
		case GEnum108.Boolean:
			return XmlConvert.ToString(Convert.ToBoolean(gclass86_0.GetValue(), CultureInfo.InvariantCulture));
		case GEnum108.Null:
			return null;
		case GEnum108.Date:
		{
			object value = gclass86_0.GetValue();
			if (value is DateTimeOffset)
			{
				DateTimeOffset value5 = (DateTimeOffset)value;
				return XmlConvert.ToString(value5);
			}
			DateTime value6 = Convert.ToDateTime(gclass86_0.GetValue(), CultureInfo.InvariantCulture);
			return XmlConvert.ToString(value6, GClass125.Method2107(value6.Kind));
		}
		case GEnum108.Bytes:
			return Convert.ToBase64String((byte[])gclass86_0.GetValue());
		}
		throw GException3.Method1687(gclass86_0, "Cannot get an XML string value from token type '{0}'.".Method6825(CultureInfo.InvariantCulture, gclass86_0.GetTokenType()));
	}

	// Token: 0x06000575 RID: 1397 RVA: 0x00047B88 File Offset: 0x00045D88
	private void Method4250(GClass86 gclass86_0, GInterface7 ginterface7_0, string string_0, GInterface17 ginterface17_0, XmlNamespaceManager xmlNamespaceManager_0)
	{
		string string_ = GClass221.Method11632(string_0);
		GInterface14 ginterface = this.Method4247(string_0, ginterface7_0, string_, xmlNamespaceManager_0);
		ginterface17_0.Method11617(ginterface);
		int num = 0;
		while (gclass86_0.Read())
		{
			if (gclass86_0.GetTokenType() == GEnum108.EndArray)
			{
				break;
			}
			this.Method4245(gclass86_0, ginterface7_0, xmlNamespaceManager_0, string_0, ginterface);
			num++;
		}
		if (this.GetFlag3311_4229())
		{
			this.Method4251(ginterface, ginterface7_0);
		}
		if (num == 1 && this.GetFlag3311_4229())
		{
			foreach (GInterface17 ginterface2 in ginterface.List5352)
			{
				GInterface14 ginterface3 = ginterface2 as GInterface14;
				if (ginterface3 != null && ginterface3.Method13408() == string_0)
				{
					this.Method4251(ginterface3, ginterface7_0);
					break;
				}
			}
			return;
		}
	}

	// Token: 0x06000576 RID: 1398 RVA: 0x00047C5C File Offset: 0x00045E5C
	private void Method4251(GInterface14 ginterface14_0, GInterface7 ginterface7_0)
	{
		ginterface14_0.Method7757(ginterface7_0.Method116152("json:Array", "http://james.newtonking.com/projects/json", "true"));
		if (ginterface14_0 is GClass49 && ginterface14_0.Method7761("http://james.newtonking.com/projects/json") == null)
		{
			ginterface14_0.Method7757(ginterface7_0.Method116152("xmlns:json", "http://www.w3.org/2000/xmlns/", "http://james.newtonking.com/projects/json"));
		}
	}

	// Token: 0x06000577 RID: 1399 RVA: 0x00047CB4 File Offset: 0x00045EB4
	private bool Method4252(GClass86 gclass86_0)
	{
		switch (gclass86_0.GetTokenType())
		{
		case GEnum108.StartConstructor:
		case GEnum108.Integer:
		case GEnum108.Float:
		case GEnum108.String:
		case GEnum108.Boolean:
		case GEnum108.Null:
		case GEnum108.Date:
		case GEnum108.Bytes:
			return false;
		default:
			return true;
		}
	}

	// Token: 0x06000578 RID: 1400 RVA: 0x00047D10 File Offset: 0x00045F10
	[return: GAttribute17(new byte[]
	{
		2,
		1,
		2
	})]
	private Dictionary<string, string> Method4253(GClass86 gclass86_0, XmlNamespaceManager xmlNamespaceManager_0)
	{
		Dictionary<string, string> dictionary = null;
		bool flag = false;
		while (!flag && gclass86_0.Read())
		{
			GEnum108 tokenType = gclass86_0.GetTokenType();
			if (tokenType != GEnum108.PropertyName)
			{
				if (tokenType != GEnum108.Comment && tokenType != GEnum108.EndObject)
				{
					throw GException3.Method1687(gclass86_0, "Unexpected JsonToken: " + gclass86_0.GetTokenType().ToString());
				}
				flag = true;
			}
			else
			{
				string text = gclass86_0.GetValue().ToString();
				if (!GClass164.Method6824(text))
				{
					char c = text[0];
					if (c != '$')
					{
						if (c == '@')
						{
							if (dictionary == null)
							{
								dictionary = new Dictionary<string, string>();
							}
							text = text.Substring(1);
							gclass86_0.Method2843();
							string text2 = GClass479.Method4249(gclass86_0);
							dictionary.Add(text, text2);
							string prefix;
							if (this.Method4258(text, out prefix))
							{
								xmlNamespaceManager_0.AddNamespace(prefix, text2);
							}
						}
						else
						{
							flag = true;
						}
					}
					else if (!(text == "$values") && !(text == "$id") && !(text == "$ref") && !(text == "$type") && !(text == "$value"))
					{
						flag = true;
					}
					else
					{
						string text3 = xmlNamespaceManager_0.LookupPrefix("http://james.newtonking.com/projects/json");
						if (text3 == null)
						{
							if (dictionary == null)
							{
								dictionary = new Dictionary<string, string>();
							}
							int? num = null;
							int? num2;
							int? num3;
							for (;;)
							{
								string text4 = "json";
								num2 = num;
								string str = text4;
								num3 = num2;
								if (xmlNamespaceManager_0.LookupNamespace(str + num3.ToString()) == null)
								{
									break;
								}
								num = new int?(num.GetValueOrDefault() + 1);
							}
							string str2 = "json";
							num2 = num;
							num3 = num2;
							text3 = str2 + num3.ToString();
							dictionary.Add("xmlns:" + text3, "http://james.newtonking.com/projects/json");
							xmlNamespaceManager_0.AddNamespace(text3, "http://james.newtonking.com/projects/json");
						}
						if (text == "$values")
						{
							flag = true;
						}
						else
						{
							text = text.Substring(1);
							gclass86_0.Method2843();
							if (!GClass71.IsPrimitiveToken(gclass86_0.GetTokenType()))
							{
								throw GException3.Method1687(gclass86_0, "Unexpected JsonToken: " + gclass86_0.GetTokenType().ToString());
							}
							if (dictionary == null)
							{
								dictionary = new Dictionary<string, string>();
							}
							object value = gclass86_0.GetValue();
							string value2 = (value != null) ? value.ToString() : null;
							dictionary.Add(text3 + ":" + text, value2);
						}
					}
				}
				else
				{
					flag = true;
				}
			}
		}
		return dictionary;
	}

	// Token: 0x06000579 RID: 1401 RVA: 0x00047F70 File Offset: 0x00046170
	private void Method4254(GClass86 gclass86_0, GInterface7 ginterface7_0, GInterface17 ginterface17_0, string string_0)
	{
		if (!(string_0 == "?xml"))
		{
			GInterface17 ginterface17_ = ginterface7_0.CreateProcessingInstruction(string_0.Substring(1), GClass479.Method4249(gclass86_0));
			ginterface17_0.Method11617(ginterface17_);
			return;
		}
		string text = null;
		string string_ = null;
		string string_2 = null;
		while (gclass86_0.Read())
		{
			if (gclass86_0.GetTokenType() == GEnum108.EndObject)
			{
				break;
			}
			object value = gclass86_0.GetValue();
			string a = (value != null) ? value.ToString() : null;
			if (!(a == "@version"))
			{
				if (!(a == "@encoding"))
				{
					if (!(a == "@standalone"))
					{
						string str = "Unexpected property name encountered while deserializing XmlDeclaration: ";
						object value2 = gclass86_0.GetValue();
						throw GException3.Method1687(gclass86_0, str + ((value2 != null) ? value2.ToString() : null));
					}
					gclass86_0.Method2843();
					string_2 = GClass479.Method4249(gclass86_0);
				}
				else
				{
					gclass86_0.Method2843();
					string_ = GClass479.Method4249(gclass86_0);
				}
			}
			else
			{
				gclass86_0.Method2843();
				text = GClass479.Method4249(gclass86_0);
			}
		}
		if (text == null)
		{
			throw GException3.Method1687(gclass86_0, "Version not specified for XML declaration.");
		}
		GInterface17 ginterface17_2 = ginterface7_0.CreateXmlDeclaration(text, string_, string_2);
		ginterface17_0.Method11617(ginterface17_2);
	}

	// Token: 0x0600057A RID: 1402 RVA: 0x00048080 File Offset: 0x00046280
	private void Method4255(GClass86 gclass86_0, GInterface7 ginterface7_0, GInterface17 ginterface17_0)
	{
		string text = null;
		string string_ = null;
		string string_2 = null;
		string string_3 = null;
		while (gclass86_0.Read())
		{
			if (gclass86_0.GetTokenType() == GEnum108.EndObject)
			{
				break;
			}
			object value = gclass86_0.GetValue();
			string a = (value != null) ? value.ToString() : null;
			if (!(a == "@name"))
			{
				if (!(a == "@public"))
				{
					if (!(a == "@system"))
					{
						if (!(a == "@internalSubset"))
						{
							string str = "Unexpected property name encountered while deserializing XmlDeclaration: ";
							object value2 = gclass86_0.GetValue();
							throw GException3.Method1687(gclass86_0, str + ((value2 != null) ? value2.ToString() : null));
						}
						gclass86_0.Method2843();
						string_3 = GClass479.Method4249(gclass86_0);
					}
					else
					{
						gclass86_0.Method2843();
						string_2 = GClass479.Method4249(gclass86_0);
					}
				}
				else
				{
					gclass86_0.Method2843();
					string_ = GClass479.Method4249(gclass86_0);
				}
			}
			else
			{
				gclass86_0.Method2843();
				text = GClass479.Method4249(gclass86_0);
			}
		}
		if (text == null)
		{
			throw GException3.Method1687(gclass86_0, "Name not specified for XML document type.");
		}
		GInterface17 ginterface17_ = ginterface7_0.CreateXmlDocumentType(text, string_, string_2, string_3);
		ginterface17_0.Method11617(ginterface17_);
	}

	// Token: 0x0600057B RID: 1403 RVA: 0x00048184 File Offset: 0x00046384
	private GInterface14 Method4247(string string_0, GInterface7 ginterface7_0, [GAttribute17(2)] string string_1, XmlNamespaceManager xmlNamespaceManager_0)
	{
		string string_2 = this.GetFlag3313_4233() ? XmlConvert.EncodeLocalName(string_0) : XmlConvert.EncodeName(string_0);
		string text = GClass164.Method6824(string_1) ? xmlNamespaceManager_0.DefaultNamespace : xmlNamespaceManager_0.LookupNamespace(string_1);
		if (GClass164.Method6824(text))
		{
			return ginterface7_0.Method116132(string_2);
		}
		return ginterface7_0.Method116132(string_2, text);
	}

	// Token: 0x0600057C RID: 1404 RVA: 0x000481DC File Offset: 0x000463DC
	private void Method4257(GClass86 gclass86_0, GInterface7 ginterface7_0, XmlNamespaceManager xmlNamespaceManager_0, GInterface17 ginterface17_0)
	{
		GEnum108 tokenType;
		for (;;)
		{
			tokenType = gclass86_0.GetTokenType();
			switch (tokenType)
			{
			case GEnum108.StartConstructor:
			{
				string string_ = gclass86_0.GetValue().ToString();
				while (gclass86_0.Read())
				{
					if (gclass86_0.GetTokenType() == GEnum108.EndConstructor)
					{
						break;
					}
					this.Method4245(gclass86_0, ginterface7_0, xmlNamespaceManager_0, string_, ginterface17_0);
				}
				goto IL_174;
			}
			case GEnum108.PropertyName:
				if (ginterface17_0.GetXmlDeclaration_11618() != XmlNodeType.Document || ginterface7_0.RecoveredType15909193 == null)
				{
					string string_2 = gclass86_0.GetValue().ToString();
					gclass86_0.Method2843();
					if (gclass86_0.GetTokenType() == GEnum108.StartArray)
					{
						int num = 0;
						while (gclass86_0.Read())
						{
							if (gclass86_0.GetTokenType() == GEnum108.EndArray)
							{
								break;
							}
							this.Method4245(gclass86_0, ginterface7_0, xmlNamespaceManager_0, string_2, ginterface17_0);
							num++;
						}
						if (num != 1 || !this.GetFlag3311_4229())
						{
							goto IL_174;
						}
						string text;
						string b;
						GClass221.Method11634(string_2, out text, out b);
						string b2 = GClass164.Method6824(text) ? xmlNamespaceManager_0.DefaultNamespace : xmlNamespaceManager_0.LookupNamespace(text);
						using (List<GInterface17>.Enumerator enumerator = ginterface17_0.List5352.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								GInterface17 ginterface = enumerator.Current;
								GInterface14 ginterface2 = ginterface as GInterface14;
								if (ginterface2 != null && ginterface2.Method13408() == b && ginterface2.Method13409() == b2)
								{
									this.Method4251(ginterface2, ginterface7_0);
									break;
								}
							}
							goto IL_174;
						}
					}
					this.Method4245(gclass86_0, ginterface7_0, xmlNamespaceManager_0, string_2, ginterface17_0);
					goto IL_174;
				}
				goto IL_1AF;
			case GEnum108.Comment:
				ginterface17_0.Method11617(ginterface7_0.CreateComment((string)gclass86_0.GetValue()));
				goto IL_174;
			}
			break;
			IL_174:
			if (!gclass86_0.Read())
			{
				return;
			}
		}
		if (tokenType - GEnum108.EndObject > 1)
		{
			throw GException3.Method1687(gclass86_0, "Unexpected JsonToken when deserializing node: " + gclass86_0.GetTokenType().ToString());
		}
		return;
		IL_1AF:
		throw GException3.Method1687(gclass86_0, "JSON root object has multiple properties. The root object must have a single property in order to create a valid XML document. Consider specifying a DeserializeRootElementName.");
	}

	// Token: 0x0600057D RID: 1405 RVA: 0x000483B4 File Offset: 0x000465B4
	private bool Method4258(string string_0, [GAttribute17(2)] [GAttribute16(true)] out string string_1)
	{
		if (string_0.StartsWith("xmlns", StringComparison.Ordinal))
		{
			if (string_0.Length == 5)
			{
				string_1 = string.Empty;
				return true;
			}
			if (string_0[5] == ':')
			{
				string_1 = string_0.Substring(6, string_0.Length - 6);
				return true;
			}
		}
		string_1 = null;
		return false;
	}

	// Token: 0x0600057E RID: 1406 RVA: 0x00048404 File Offset: 0x00046604
	private bool Method4259(List<GInterface17> list_0)
	{
		foreach (GInterface17 ginterface in list_0)
		{
			if (!(ginterface.Method13409() == "http://james.newtonking.com/projects/json") && (!(ginterface.Method13409() == "http://www.w3.org/2000/xmlns/") || !(ginterface.Method13406() == "http://james.newtonking.com/projects/json")))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600057F RID: 1407 RVA: 0x0000932F File Offset: 0x0000752F
	public override bool CanConvert(Type type_0)
	{
		if (type_0.Method6716("System.Xml.Linq.XObject", false))
		{
			return this.Method4260(type_0);
		}
		return type_0.Method6716("System.Xml.XmlNode", false) && this.Method4261(type_0);
	}

	// Token: 0x06000580 RID: 1408 RVA: 0x0000935E File Offset: 0x0000755E
	private bool Method4260(Type type_0)
	{
		return typeof(XObject).IsAssignableFrom(type_0);
	}

	// Token: 0x06000581 RID: 1409 RVA: 0x00009370 File Offset: 0x00007570
	private bool Method4261(Type type_0)
	{
		return typeof(XmlNode).IsAssignableFrom(type_0);
	}

	// Token: 0x04000417 RID: 1047
	internal static readonly List<GInterface17> list4 = new List<GInterface17>();

	// Token: 0x04000418 RID: 1048
	[GAttribute17(2)]
	private string text7;

	// Token: 0x04000419 RID: 1049
	private bool flag2;

	// Token: 0x0400041A RID: 1050
	private bool flag3;

	// Token: 0x0400041B RID: 1051
	private bool flag4;
}
