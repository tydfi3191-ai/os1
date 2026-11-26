using System;
using System.Runtime.InteropServices;

// Token: 0x020000ED RID: 237
[GAttribute18(1)]
[ComVisible(false)]
[GAttribute17(0)]
public sealed class GClass89 : GClass86, GInterface5
{
	// Token: 0x17000074 RID: 116
	// (get) Token: 0x06000817 RID: 2071 RVA: 0x0000B0BC File Offset: 0x000092BC
	[GAttribute17(2)]
	public GClass495 JToken6023
	{
		[GAttribute18(2)]
		get
		{
			return this.jToken4;
		}
	}

	// Token: 0x06000818 RID: 2072 RVA: 0x0000B0C4 File Offset: 0x000092C4
	public GClass89(GClass495 gclass495_0)
	{
		GClass228.Method12216(gclass495_0, "token");
		this.jToken2 = gclass495_0;
	}

	// Token: 0x06000819 RID: 2073 RVA: 0x0000B0DE File Offset: 0x000092DE
	public GClass89(GClass495 gclass495_0, string string_0) : this(gclass495_0)
	{
		this.text2 = string_0;
	}

	// Token: 0x0600081A RID: 2074 RVA: 0x0004FE38 File Offset: 0x0004E038
	public override bool Read()
	{
		if (base.GetReaderState() != GClass86.GEnum22.Start)
		{
			if (this.jToken4 == null)
			{
				return false;
			}
			GClass496 gclass = this.jToken4 as GClass496;
			if (gclass != null && this.jToken3 != gclass)
			{
				return this.Method7735(gclass);
			}
			return this.Method7732(this.jToken4);
		}
		else
		{
			if (this.jToken4 == this.jToken2)
			{
				return false;
			}
			this.jToken4 = this.jToken2;
			this.Method7737(this.jToken4);
			return true;
		}
	}

	// Token: 0x0600081B RID: 2075 RVA: 0x0004FEB0 File Offset: 0x0004E0B0
	private bool Method7732(GClass495 gclass495_0)
	{
		if (gclass495_0 == this.jToken2)
		{
			return this.Method7733();
		}
		GClass495 next = gclass495_0.Next;
		if (next != null && next != gclass495_0)
		{
			if (gclass495_0 != gclass495_0.Parent.Last)
			{
				this.jToken4 = next;
				this.Method7737(this.jToken4);
				return true;
			}
		}
		if (gclass495_0.Parent == null)
		{
			return this.Method7733();
		}
		return this.Method7736(gclass495_0.Parent);
	}

	// Token: 0x0600081C RID: 2076 RVA: 0x0000B0EE File Offset: 0x000092EE
	private bool Method7733()
	{
		this.jToken4 = null;
		base.SetToken(GEnum108.None);
		return false;
	}

	// Token: 0x0600081D RID: 2077 RVA: 0x0004FF1C File Offset: 0x0004E11C
	private GEnum108? Method7734(GClass496 gclass496_0)
	{
		GEnum108? result;
		switch (gclass496_0.Type)
		{
		case GEnum49.Object:
			result = new GEnum108?(GEnum108.EndObject);
			break;
		case GEnum49.Array:
			result = new GEnum108?(GEnum108.EndArray);
			break;
		case GEnum49.Constructor:
			result = new GEnum108?(GEnum108.EndConstructor);
			break;
		case GEnum49.Property:
			result = null;
			break;
		default:
			throw GClass221.Method11629("Type", gclass496_0.Type, "Unexpected JContainer type.");
		}
		return result;
	}

	// Token: 0x0600081E RID: 2078 RVA: 0x0004FF8C File Offset: 0x0004E18C
	private bool Method7735(GClass496 gclass496_0)
	{
		GClass495 first = gclass496_0.First;
		if (first == null)
		{
			return this.Method7736(gclass496_0);
		}
		this.Method7737(first);
		this.jToken4 = first;
		this.jToken3 = gclass496_0;
		return true;
	}

	// Token: 0x0600081F RID: 2079 RVA: 0x0004FFC4 File Offset: 0x0004E1C4
	private bool Method7736(GClass496 gclass496_0)
	{
		GEnum108? genum = this.Method7734(gclass496_0);
		if (genum != null)
		{
			base.SetToken(genum.GetValueOrDefault());
			this.jToken4 = gclass496_0;
			this.jToken3 = gclass496_0;
			return true;
		}
		return this.Method7732(gclass496_0);
	}

	// Token: 0x06000820 RID: 2080 RVA: 0x00050008 File Offset: 0x0004E208
	private void Method7737(GClass495 gclass495_0)
	{
		switch (gclass495_0.Type)
		{
		case GEnum49.Object:
			base.SetToken(GEnum108.StartObject);
			return;
		case GEnum49.Array:
			base.SetToken(GEnum108.StartArray);
			return;
		case GEnum49.Constructor:
			base.SetToken(GEnum108.StartConstructor, ((GClass498)gclass495_0).Name);
			return;
		case GEnum49.Property:
			base.SetToken(GEnum108.PropertyName, ((GClass500)gclass495_0).Name);
			return;
		case GEnum49.Comment:
			base.SetToken(GEnum108.Comment, ((GClass501)gclass495_0).Value);
			return;
		case GEnum49.Integer:
			base.SetToken(GEnum108.Integer, ((GClass501)gclass495_0).Value);
			return;
		case GEnum49.Float:
			base.SetToken(GEnum108.Float, ((GClass501)gclass495_0).Value);
			return;
		case GEnum49.String:
			base.SetToken(GEnum108.String, ((GClass501)gclass495_0).Value);
			return;
		case GEnum49.Boolean:
			base.SetToken(GEnum108.Boolean, ((GClass501)gclass495_0).Value);
			return;
		case GEnum49.Null:
			base.SetToken(GEnum108.Null, ((GClass501)gclass495_0).Value);
			return;
		case GEnum49.Undefined:
			base.SetToken(GEnum108.Undefined, ((GClass501)gclass495_0).Value);
			return;
		case GEnum49.Date:
		{
			object obj = ((GClass501)gclass495_0).Value;
			if (obj is DateTime)
			{
				DateTime dateTime_ = (DateTime)obj;
				obj = GClass125.Method2108(dateTime_, base.GetDateTimeZoneHandling());
			}
			base.SetToken(GEnum108.Date, obj);
			return;
		}
		case GEnum49.Raw:
			base.SetToken(GEnum108.Raw, ((GClass501)gclass495_0).Value);
			return;
		case GEnum49.Bytes:
			base.SetToken(GEnum108.Bytes, ((GClass501)gclass495_0).Value);
			return;
		case GEnum49.Guid:
			base.SetToken(GEnum108.String, this.Method7738(((GClass501)gclass495_0).Value));
			return;
		case GEnum49.Uri:
		{
			object value = ((GClass501)gclass495_0).Value;
			GEnum108 genum108_ = GEnum108.String;
			Uri uri = value as Uri;
			base.SetToken(genum108_, (uri != null) ? uri.OriginalString : this.Method7738(value));
			return;
		}
		case GEnum49.TimeSpan:
			base.SetToken(GEnum108.String, this.Method7738(((GClass501)gclass495_0).Value));
			return;
		default:
			throw GClass221.Method11629("Type", gclass495_0.Type, "Unexpected JTokenType.");
		}
	}

	// Token: 0x06000821 RID: 2081 RVA: 0x0000B0FF File Offset: 0x000092FF
	[GAttribute18(2)]
	private string Method7738(object object_0)
	{
		if (object_0 == null)
		{
			return null;
		}
		return object_0.ToString();
	}

	// Token: 0x06000822 RID: 2082 RVA: 0x0000B10C File Offset: 0x0000930C
	private bool Method7739()
	{
		if (base.GetReaderState() == GClass86.GEnum22.Start)
		{
			return false;
		}
		GClass495 gclass = this.jToken4;
		return gclass != null && ((GInterface5)gclass).HasLineInfo();
	}

	// Token: 0x06000823 RID: 2083 RVA: 0x0000B129 File Offset: 0x00009329
	bool GInterface5.HasLineInfo()
	{
		return this.Method7739();
	}

	// Token: 0x06000824 RID: 2084 RVA: 0x0000B131 File Offset: 0x00009331
	private int Method7741()
	{
		if (base.GetReaderState() == GClass86.GEnum22.Start)
		{
			return 0;
		}
		GClass495 gclass = this.jToken4;
		if (gclass == null)
		{
			return 0;
		}
		return ((GInterface5)gclass).GetLineNumber();
	}

	// Token: 0x06000825 RID: 2085 RVA: 0x0000B14E File Offset: 0x0000934E
	int GInterface5.GetLineNumber()
	{
		return this.Method7741();
	}

	// Token: 0x06000826 RID: 2086 RVA: 0x0000B156 File Offset: 0x00009356
	private int Method7743()
	{
		if (base.GetReaderState() == GClass86.GEnum22.Start)
		{
			return 0;
		}
		GClass495 gclass = this.jToken4;
		if (gclass == null)
		{
			return 0;
		}
		return ((GInterface5)gclass).GetLinePosition();
	}

	// Token: 0x06000827 RID: 2087 RVA: 0x0000B173 File Offset: 0x00009373
	int GInterface5.GetLinePosition()
	{
		return this.Method7743();
	}

	// Token: 0x06000828 RID: 2088 RVA: 0x00050204 File Offset: 0x0004E404
	public string Method7745()
	{
		string text = base.Path;
		if (this.text2 == null)
		{
			this.text2 = this.jToken2.Path;
		}
		if (!GClass164.Method6824(this.text2))
		{
			if (GClass164.Method6824(text))
			{
				return this.text2;
			}
			text = ((!text.Method6843('[')) ? (this.text2 + "." + text) : (this.text2 + text));
		}
		return text;
	}

	// Token: 0x040004AE RID: 1198
	private readonly GClass495 jToken2;

	// Token: 0x040004AF RID: 1199
	[GAttribute17(2)]
	private string text2;

	// Token: 0x040004B0 RID: 1200
	[GAttribute17(2)]
	private GClass495 jToken3;

	// Token: 0x040004B1 RID: 1201
	[GAttribute17(2)]
	private GClass495 jToken4;
}
