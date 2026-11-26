using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x020000FE RID: 254
public sealed class GClass99
{
	// Token: 0x06000893 RID: 2195 RVA: 0x0000B680 File Offset: 0x00009880
	public GClass99(GClass92 gclass92_0, GClass224 gclass224_0)
	{
		GClass228.Method12216(gclass92_0, "writer");
		this.jsonWriter2 = gclass92_0;
		this._recoveredType21665502 = gclass224_0;
	}

	// Token: 0x06000894 RID: 2196 RVA: 0x00050B90 File Offset: 0x0004ED90
	private void Method6918(GClass154 gclass154_0)
	{
		if (gclass154_0.GetText5091_6370() != null && this._recoveredType21665502.Method11938(gclass154_0.GetText5091_6370()) != null)
		{
			this.jsonWriter2.WriteStartObject();
			this.jsonWriter2.WritePropertyName("$ref");
			this.jsonWriter2.WriteValue(gclass154_0.GetText5091_6370());
			this.jsonWriter2.WriteEndObject();
			return;
		}
		this.Method6919(gclass154_0);
	}

	// Token: 0x06000895 RID: 2197 RVA: 0x00050BF8 File Offset: 0x0004EDF8
	public void Method6919(GClass154 gclass154_0)
	{
		GClass228.Method12216(gclass154_0, "schema");
		if (!this._recoveredType21665502.GetIList9362_11936().Contains(gclass154_0))
		{
			this._recoveredType21665502.GetIList9362_11936().Add(gclass154_0);
		}
		this.jsonWriter2.WriteStartObject();
		this.Method6923(this.jsonWriter2, "id", gclass154_0.GetText5091_6370());
		this.Method6923(this.jsonWriter2, "title", gclass154_0.GetText5092_6372());
		this.Method6923(this.jsonWriter2, "description", gclass154_0.GetText5097_6382());
		this.Method6923(this.jsonWriter2, "required", gclass154_0.GetNullable5093_6374());
		this.Method6923(this.jsonWriter2, "readonly", gclass154_0.GetNullable5094_6376());
		this.Method6923(this.jsonWriter2, "hidden", gclass154_0.GetNullable5095_6378());
		this.Method6923(this.jsonWriter2, "transient", gclass154_0.GetNullable5096_6380());
		if (gclass154_0.GetNullable5098_6384() != null)
		{
			this.Method6922("type", this.jsonWriter2, gclass154_0.GetNullable5098_6384().GetValueOrDefault());
		}
		if (!gclass154_0.GetFlag5117_6422())
		{
			this.jsonWriter2.WritePropertyName("additionalProperties");
			this.jsonWriter2.WriteValue(gclass154_0.GetFlag5117_6422());
		}
		else if (gclass154_0.GetRecoveredType11435115_6418() != null)
		{
			this.jsonWriter2.WritePropertyName("additionalProperties");
			this.Method6918(gclass154_0.GetRecoveredType11435115_6418());
		}
		if (!gclass154_0.GetFlag5112_6412())
		{
			this.jsonWriter2.WritePropertyName("additionalItems");
			this.jsonWriter2.WriteValue(gclass154_0.GetFlag5112_6412());
		}
		else if (gclass154_0.GetRecoveredType11435111_6410() != null)
		{
			this.jsonWriter2.WritePropertyName("additionalItems");
			this.Method6918(gclass154_0.GetRecoveredType11435111_6410());
		}
		this.Method6920(this.jsonWriter2, "properties", gclass154_0.GetIDictionary5114_6416());
		this.Method6920(this.jsonWriter2, "patternProperties", gclass154_0.GetIDictionary5116_6420());
		this.Method6921(gclass154_0);
		this.Method6923(this.jsonWriter2, "minimum", gclass154_0.GetNullable5103_6394());
		this.Method6923(this.jsonWriter2, "maximum", gclass154_0.GetNullable5104_6396());
		this.Method6923(this.jsonWriter2, "exclusiveMinimum", gclass154_0.GetNullable5105_6398());
		this.Method6923(this.jsonWriter2, "exclusiveMaximum", gclass154_0.GetNullable5106_6400());
		this.Method6923(this.jsonWriter2, "minLength", gclass154_0.GetNullable5100_6388());
		this.Method6923(this.jsonWriter2, "maxLength", gclass154_0.GetNullable5101_6390());
		this.Method6923(this.jsonWriter2, "minItems", gclass154_0.GetNullable5107_6402());
		this.Method6923(this.jsonWriter2, "maxItems", gclass154_0.GetNullable5108_6404());
		this.Method6923(this.jsonWriter2, "divisibleBy", gclass154_0.GetNullable5102_6392());
		this.Method6923(this.jsonWriter2, "format", gclass154_0.GetText5123_6434());
		this.Method6923(this.jsonWriter2, "pattern", gclass154_0.GetText5099_6386());
		if (gclass154_0.GetIList5119_6426() != null)
		{
			this.jsonWriter2.WritePropertyName("enum");
			this.jsonWriter2.WriteStartArray();
			foreach (GClass495 gclass in gclass154_0.GetIList5119_6426())
			{
				gclass.WriteTo(this.jsonWriter2, Array.Empty<GClass470>());
			}
			this.jsonWriter2.WriteEndArray();
		}
		if (gclass154_0.GetJToken5121_6430() != null)
		{
			this.jsonWriter2.WritePropertyName("default");
			gclass154_0.GetJToken5121_6430().WriteTo(this.jsonWriter2, Array.Empty<GClass470>());
		}
		if (gclass154_0.GetNullable5120_6428() != null)
		{
			this.Method6922("disallow", this.jsonWriter2, gclass154_0.GetNullable5120_6428().GetValueOrDefault());
		}
		if (gclass154_0.GetIList5122_6432() != null && gclass154_0.GetIList5122_6432().Count > 0)
		{
			this.jsonWriter2.WritePropertyName("extends");
			if (gclass154_0.GetIList5122_6432().Count == 1)
			{
				this.Method6918(gclass154_0.GetIList5122_6432()[0]);
			}
			else
			{
				this.jsonWriter2.WriteStartArray();
				foreach (GClass154 gclass154_ in gclass154_0.GetIList5122_6432())
				{
					this.Method6918(gclass154_);
				}
				this.jsonWriter2.WriteEndArray();
			}
		}
		this.jsonWriter2.WriteEndObject();
	}

	// Token: 0x06000896 RID: 2198 RVA: 0x000510A0 File Offset: 0x0004F2A0
	private void Method6920(GClass92 gclass92_0, string string_0, IDictionary<string, GClass154> idictionary_0)
	{
		if (idictionary_0 == null)
		{
			return;
		}
		gclass92_0.WritePropertyName(string_0);
		gclass92_0.WriteStartObject();
		foreach (KeyValuePair<string, GClass154> keyValuePair in idictionary_0)
		{
			gclass92_0.WritePropertyName(keyValuePair.Key);
			this.Method6918(keyValuePair.Value);
		}
		gclass92_0.WriteEndObject();
	}

	// Token: 0x06000897 RID: 2199 RVA: 0x00051114 File Offset: 0x0004F314
	private void Method6921(GClass154 gclass154_0)
	{
		if (gclass154_0.GetIList5109_6406() == null && !gclass154_0.GetFlag5110_6408())
		{
			return;
		}
		this.jsonWriter2.WritePropertyName("items");
		if (gclass154_0.GetFlag5110_6408())
		{
			this.jsonWriter2.WriteStartArray();
			if (gclass154_0.GetIList5109_6406() != null)
			{
				foreach (GClass154 gclass154_ in gclass154_0.GetIList5109_6406())
				{
					this.Method6918(gclass154_);
				}
			}
			this.jsonWriter2.WriteEndArray();
			return;
		}
		if (gclass154_0.GetIList5109_6406() != null && gclass154_0.GetIList5109_6406().Count > 0)
		{
			this.Method6918(gclass154_0.GetIList5109_6406()[0]);
			return;
		}
		this.jsonWriter2.WriteStartObject();
		this.jsonWriter2.WriteEndObject();
	}

	// Token: 0x06000898 RID: 2200 RVA: 0x000511EC File Offset: 0x0004F3EC
	private void Method6922(string string_0, GClass92 gclass92_0, GEnum109 genum109_0)
	{
		if (Enum.IsDefined(typeof(GEnum109), genum109_2))
		{
			gclass92_0.WritePropertyName(string_0);
			gclass92_0.WriteValue(GClass241.Method4160(genum109_2));
			return;
		}
		IEnumerator<GEnum109> enumerator = (from genum109_0 in GClass275.Method5803<GEnum109>(genum109_2)
		where genum109_0 > GEnum109.None
		select genum109_0).GetEnumerator();
		if (!enumerator.MoveNext())
		{
			return;
		}
		gclass92_0.WritePropertyName(string_0);
		GEnum109 genum109_ = enumerator.Current;
		if (enumerator.MoveNext())
		{
			gclass92_0.WriteStartArray();
			gclass92_0.WriteValue(GClass241.Method4160(genum109_));
			do
			{
				gclass92_0.WriteValue(GClass241.Method4160(enumerator.Current));
			}
			while (enumerator.MoveNext());
			gclass92_0.WriteEndArray();
			return;
		}
		gclass92_0.WriteValue(GClass241.Method4160(genum109_));
	}

	// Token: 0x06000899 RID: 2201 RVA: 0x0000B6A1 File Offset: 0x000098A1
	private void Method6923(GClass92 gclass92_0, string string_0, object object_0)
	{
		if (object_0 != null)
		{
			gclass92_0.WritePropertyName(string_0);
			gclass92_0.WriteValue(object_0);
		}
	}

	// Token: 0x040004C3 RID: 1219
	private readonly GClass92 jsonWriter2;

	// Token: 0x040004C4 RID: 1220
	private readonly GClass224 _recoveredType21665502;

	// Token: 0x020000FF RID: 255
	[Serializable]
	public sealed class GClass100
	{
		// Token: 0x0600089A RID: 2202 RVA: 0x0000B6B4 File Offset: 0x000098B4
		internal bool Method6917(GEnum109 genum109_0)
		{
			return genum109_0 > GEnum109.None;
		}

		// Token: 0x040004C5 RID: 1221
		public static readonly GClass99.GClass100 instance = new GClass99.GClass100();

		// Token: 0x040004C6 RID: 1222
		public static Func<GEnum109, bool> func;
	}
}
