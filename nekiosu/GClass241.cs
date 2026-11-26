using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

// Token: 0x020001D0 RID: 464
public sealed class GClass241
{
	// Token: 0x06000ECE RID: 3790 RVA: 0x0000FC75 File Offset: 0x0000DE75
	public GClass241(GClass224 gclass224_0)
	{
		this.iList = new List<GClass154>();
		this.iDictionary = new Dictionary<string, GClass154>();
		this.resolver = gclass224_0;
	}

	// Token: 0x06000ECF RID: 3791 RVA: 0x0000FC9A File Offset: 0x0000DE9A
	private void Push(GClass154 gclass154_0)
	{
		this.currentSchema = gclass154_0;
		this.iList.Add(gclass154_0);
		this.resolver.GetIList9362_11936().Add(gclass154_0);
		this.iDictionary.Add(gclass154_0.GetText5124_6436(), gclass154_0);
	}

	// Token: 0x06000ED0 RID: 3792 RVA: 0x0000FCD2 File Offset: 0x0000DED2
	private GClass154 Pop()
	{
		GClass154 result = this.currentSchema;
		this.iList.RemoveAt(this.iList.Count - 1);
		this.currentSchema = this.iList.LastOrDefault<GClass154>();
		return result;
	}

	// Token: 0x06000ED1 RID: 3793 RVA: 0x0000FD03 File Offset: 0x0000DF03
	private GClass154 GetCurrentSchema()
	{
		return this.currentSchema;
	}

	// Token: 0x06000ED2 RID: 3794 RVA: 0x00060F0C File Offset: 0x0005F10C
	internal GClass154 Read(GClass86 gclass86_0)
	{
		GClass495 gclass = GClass495.ReadFrom(gclass86_0);
		this.rootObject = (gclass as GClass499);
		GClass154 gclass2 = this.BuildSchema(gclass);
		this.ResolveReferences(gclass2);
		return gclass2;
	}

	// Token: 0x06000ED3 RID: 3795 RVA: 0x0000FD0B File Offset: 0x0000DF0B
	private string UnescapeReference(string string_0)
	{
		return GClass164.Method6842(GClass164.Method6842(Uri.UnescapeDataString(string_0), "~1", "/"), "~0", "~");
	}

	// Token: 0x06000ED4 RID: 3796 RVA: 0x00060F40 File Offset: 0x0005F140
	private GClass154 ResolveReferences(GClass154 gclass154_0)
	{
		if (gclass154_0.GetText5126_6439() != null)
		{
			string text = gclass154_0.GetText5126_6439();
			bool flag;
			if (flag = text.StartsWith("#", StringComparison.Ordinal))
			{
				text = this.UnescapeReference(text);
			}
			GClass154 gclass = this.resolver.Method11938(text);
			if (gclass == null)
			{
				if (flag)
				{
					string[] array = gclass154_0.GetText5126_6439().TrimStart(new char[]
					{
						'#'
					}).Split(new char[]
					{
						'/'
					}, StringSplitOptions.RemoveEmptyEntries);
					GClass495 gclass2 = this.rootObject;
					foreach (string string_ in array)
					{
						string text2 = this.UnescapeReference(string_);
						if (gclass2.Type == GEnum49.Object)
						{
							gclass2 = gclass2[text2];
						}
						else if (gclass2.Type == GEnum49.Array || gclass2.Type == GEnum49.Constructor)
						{
							int num;
							gclass2 = ((!int.TryParse(text2, out num) || num < 0 || num >= gclass2.Count<GClass495>()) ? null : gclass2[num]);
						}
						if (gclass2 == null)
						{
							break;
						}
					}
					if (gclass2 != null)
					{
						gclass = this.BuildSchema(gclass2);
					}
				}
				if (gclass == null)
				{
					throw new GException0("Could not resolve schema reference '{0}'.".Method6825(CultureInfo.InvariantCulture, gclass154_0.GetText5126_6439()));
				}
			}
			gclass154_0 = gclass;
		}
		if (gclass154_0.GetFlag5127_6441())
		{
			return gclass154_0;
		}
		gclass154_0.SetFlag5127_6442(true);
		if (gclass154_0.GetIList5122_6432() != null)
		{
			for (int j = 0; j < gclass154_0.GetIList5122_6432().Count; j++)
			{
				gclass154_0.GetIList5122_6432()[j] = this.ResolveReferences(gclass154_0.GetIList5122_6432()[j]);
			}
		}
		if (gclass154_0.GetIList5109_6406() != null)
		{
			for (int k = 0; k < gclass154_0.GetIList5109_6406().Count; k++)
			{
				gclass154_0.GetIList5109_6406()[k] = this.ResolveReferences(gclass154_0.GetIList5109_6406()[k]);
			}
		}
		if (gclass154_0.GetRecoveredType11435111_6410() != null)
		{
			gclass154_0.SetRecoveredType11435111_6411(this.ResolveReferences(gclass154_0.GetRecoveredType11435111_6410()));
		}
		if (gclass154_0.GetIDictionary5116_6420() != null)
		{
			foreach (KeyValuePair<string, GClass154> keyValuePair in gclass154_0.GetIDictionary5116_6420().ToList<KeyValuePair<string, GClass154>>())
			{
				gclass154_0.GetIDictionary5116_6420()[keyValuePair.Key] = this.ResolveReferences(keyValuePair.Value);
			}
		}
		if (gclass154_0.GetIDictionary5114_6416() != null)
		{
			foreach (KeyValuePair<string, GClass154> keyValuePair2 in gclass154_0.GetIDictionary5114_6416().ToList<KeyValuePair<string, GClass154>>())
			{
				gclass154_0.GetIDictionary5114_6416()[keyValuePair2.Key] = this.ResolveReferences(keyValuePair2.Value);
			}
		}
		if (gclass154_0.GetRecoveredType11435115_6418() != null)
		{
			gclass154_0.SetRecoveredType11435115_6419(this.ResolveReferences(gclass154_0.GetRecoveredType11435115_6418()));
		}
		return gclass154_0;
	}

	// Token: 0x06000ED5 RID: 3797 RVA: 0x00061208 File Offset: 0x0005F408
	private GClass154 BuildSchema(GClass495 gclass495_0)
	{
		GClass499 gclass = gclass495_0 as GClass499;
		if (gclass == null)
		{
			throw GException0.Method8331(gclass495_0, gclass495_0.Path, "Expected object while parsing schema object, got {0}.".Method6825(CultureInfo.InvariantCulture, gclass495_0.Type));
		}
		GClass495 gclass495_;
		if (gclass.TryGetValue("$ref", out gclass495_))
		{
			GClass154 gclass2 = new GClass154();
			gclass2.SetText5126_6440((string)gclass495_);
			return gclass2;
		}
		string text = gclass495_0.Path;
		text = GClass164.Method6842(text, ".", "/");
		text = GClass164.Method6842(text, "[", "/");
		text = GClass164.Method6842(text, "]", string.Empty);
		if (!GClass164.Method6824(text))
		{
			text = "/" + text;
		}
		text = "#" + text;
		GClass154 result;
		if (this.iDictionary.TryGetValue(text, out result))
		{
			return result;
		}
		GClass154 gclass3 = new GClass154();
		gclass3.SetText5124_6437(text);
		this.Push(gclass3);
		this.ProcessSchemaProperties(gclass);
		return this.Pop();
	}

	// Token: 0x06000ED6 RID: 3798 RVA: 0x000612F8 File Offset: 0x0005F4F8
	private void ProcessSchemaProperties(GClass499 gclass499_0)
	{
		foreach (KeyValuePair<string, GClass495> keyValuePair in gclass499_0)
		{
			string key = keyValuePair.Key;
			uint num = GClass249.ComputeStringHash(key);
			if (num <= 2223801888U)
			{
				if (num <= 981021583U)
				{
					if (num <= 353304077U)
					{
						if (num != 299789532U)
						{
							if (num != 334560121U)
							{
								if (num == 353304077U)
								{
									if (key == "divisibleBy")
									{
										this.GetCurrentSchema().SetNullable5102_6393(new double?((double)keyValuePair.Value));
									}
								}
							}
							else if (key == "minItems")
							{
								this.GetCurrentSchema().SetNullable5107_6403(new int?((int)keyValuePair.Value));
							}
						}
						else if (key == "properties")
						{
							this.GetCurrentSchema().SetIDictionary5114_6417(this.ProcessProperties(keyValuePair.Value));
						}
					}
					else if (num <= 879704937U)
					{
						if (num != 479998177U)
						{
							if (num == 879704937U)
							{
								if (key == "description")
								{
									this.GetCurrentSchema().SetText5097_6383((string)keyValuePair.Value);
								}
							}
						}
						else if (key == "additionalProperties")
						{
							this.ProcessAdditionalProperties(keyValuePair.Value);
						}
					}
					else if (num != 926444256U)
					{
						if (num == 981021583U)
						{
							if (key == "items")
							{
								this.ProcessItems(keyValuePair.Value);
							}
						}
					}
					else if (key == "id")
					{
						this.GetCurrentSchema().SetText5091_6371((string)keyValuePair.Value);
					}
				}
				else if (num <= 1693958795U)
				{
					if (num != 1361572173U)
					{
						if (num != 1542649473U)
						{
							if (num == 1693958795U)
							{
								if (key == "exclusiveMaximum")
								{
									this.GetCurrentSchema().SetNullable5106_6401(new bool?((bool)keyValuePair.Value));
								}
							}
						}
						else if (key == "maximum")
						{
							this.GetCurrentSchema().SetNullable5104_6397(new double?((double)keyValuePair.Value));
						}
					}
					else if (key == "type")
					{
						this.GetCurrentSchema().SetNullable5098_6385(this.ProcessType(keyValuePair.Value));
					}
				}
				else if (num <= 2051482624U)
				{
					if (num != 1913005517U)
					{
						if (num == 2051482624U)
						{
							if (key == "additionalItems")
							{
								this.ProcessAdditionalItems(keyValuePair.Value);
							}
						}
					}
					else if (key == "exclusiveMinimum")
					{
						this.GetCurrentSchema().SetNullable5105_6399(new bool?((bool)keyValuePair.Value));
					}
				}
				else if (num != 2171383808U)
				{
					if (num == 2223801888U)
					{
						if (key == "required")
						{
							this.GetCurrentSchema().SetNullable5093_6375(new bool?((bool)keyValuePair.Value));
						}
					}
				}
				else if (key == "enum")
				{
					this.ProcessEnum(keyValuePair.Value);
				}
			}
			else if (num <= 2692244416U)
			{
				if (num <= 2474713847U)
				{
					if (num != 2268922153U)
					{
						if (num != 2470140894U)
						{
							if (num == 2474713847U)
							{
								if (key == "minimum")
								{
									this.GetCurrentSchema().SetNullable5103_6395(new double?((double)keyValuePair.Value));
								}
							}
						}
						else if (key == "default")
						{
							this.GetCurrentSchema().SetJToken5121_6431(keyValuePair.Value.DeepClone());
						}
					}
					else if (key == "pattern")
					{
						this.GetCurrentSchema().SetText5099_6387((string)keyValuePair.Value);
					}
				}
				else if (num <= 2609687125U)
				{
					if (num != 2556802313U)
					{
						if (num == 2609687125U)
						{
							if (key == "requires")
							{
								this.GetCurrentSchema().SetText5118_6425((string)keyValuePair.Value);
							}
						}
					}
					else if (key == "title")
					{
						this.GetCurrentSchema().SetText5092_6373((string)keyValuePair.Value);
					}
				}
				else if (num != 2642794062U)
				{
					if (num == 2692244416U)
					{
						if (key == "disallow")
						{
							this.GetCurrentSchema().SetNullable5120_6429(this.ProcessType(keyValuePair.Value));
						}
					}
				}
				else if (key == "extends")
				{
					this.ProcessExtends(keyValuePair.Value);
				}
			}
			else if (num <= 3522602594U)
			{
				if (num <= 3114108242U)
				{
					if (num != 2957261815U)
					{
						if (num == 3114108242U)
						{
							if (key == "format")
							{
								this.GetCurrentSchema().SetText5123_6435((string)keyValuePair.Value);
							}
						}
					}
					else if (key == "minLength")
					{
						this.GetCurrentSchema().SetNullable5100_6389(new int?((int)keyValuePair.Value));
					}
				}
				else if (num != 3456888823U)
				{
					if (num == 3522602594U)
					{
						if (key == "uniqueItems")
						{
							this.GetCurrentSchema().SetFlag5113_6415((bool)keyValuePair.Value);
						}
					}
				}
				else if (key == "readonly")
				{
					this.GetCurrentSchema().SetNullable5094_6377(new bool?((bool)keyValuePair.Value));
				}
			}
			else if (num <= 3947606640U)
			{
				if (num != 3526559937U)
				{
					if (num == 3947606640U)
					{
						if (key == "patternProperties")
						{
							this.GetCurrentSchema().SetIDictionary5116_6421(this.ProcessProperties(keyValuePair.Value));
						}
					}
				}
				else if (key == "maxLength")
				{
					this.GetCurrentSchema().SetNullable5101_6391(new int?((int)keyValuePair.Value));
				}
			}
			else if (num != 4128829753U)
			{
				if (num == 4244322099U)
				{
					if (key == "maxItems")
					{
						this.GetCurrentSchema().SetNullable5108_6405(new int?((int)keyValuePair.Value));
					}
				}
			}
			else if (key == "hidden")
			{
				this.GetCurrentSchema().SetNullable5095_6379(new bool?((bool)keyValuePair.Value));
			}
		}
	}

	// Token: 0x06000ED7 RID: 3799 RVA: 0x000619F4 File Offset: 0x0005FBF4
	private void ProcessExtends(GClass495 gclass495_0)
	{
		IList<GClass154> list = new List<GClass154>();
		if (gclass495_0.Type == GEnum49.Array)
		{
			using (IEnumerator<GClass495> enumerator = ((IEnumerable<GClass495>)gclass495_0).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					GClass495 gclass495_ = enumerator.Current;
					list.Add(this.BuildSchema(gclass495_));
				}
				goto IL_53;
			}
		}
		GClass154 gclass = this.BuildSchema(gclass495_0);
		if (gclass != null)
		{
			list.Add(gclass);
		}
		IL_53:
		if (list.Count > 0)
		{
			this.GetCurrentSchema().SetIList5122_6433(list);
		}
	}

	// Token: 0x06000ED8 RID: 3800 RVA: 0x00061A7C File Offset: 0x0005FC7C
	private void ProcessEnum(GClass495 gclass495_0)
	{
		if (gclass495_0.Type != GEnum49.Array)
		{
			throw GException0.Method8331(gclass495_0, gclass495_0.Path, "Expected Array token while parsing enum values, got {0}.".Method6825(CultureInfo.InvariantCulture, gclass495_0.Type));
		}
		this.GetCurrentSchema().SetIList5119_6427(new List<GClass495>());
		foreach (GClass495 gclass in ((IEnumerable<GClass495>)gclass495_0))
		{
			this.GetCurrentSchema().GetIList5119_6426().Add(gclass.DeepClone());
		}
	}

	// Token: 0x06000ED9 RID: 3801 RVA: 0x0000FD31 File Offset: 0x0000DF31
	private void ProcessAdditionalProperties(GClass495 gclass495_0)
	{
		if (gclass495_0.Type == GEnum49.Boolean)
		{
			this.GetCurrentSchema().SetFlag5117_6423((bool)gclass495_0);
			return;
		}
		this.GetCurrentSchema().SetRecoveredType11435115_6419(this.BuildSchema(gclass495_0));
	}

	// Token: 0x06000EDA RID: 3802 RVA: 0x0000FD61 File Offset: 0x0000DF61
	private void ProcessAdditionalItems(GClass495 gclass495_0)
	{
		if (gclass495_0.Type == GEnum49.Boolean)
		{
			this.GetCurrentSchema().SetFlag5112_6413((bool)gclass495_0);
			return;
		}
		this.GetCurrentSchema().SetRecoveredType11435111_6411(this.BuildSchema(gclass495_0));
	}

	// Token: 0x06000EDB RID: 3803 RVA: 0x00061B14 File Offset: 0x0005FD14
	private IDictionary<string, GClass154> ProcessProperties(GClass495 gclass495_0)
	{
		IDictionary<string, GClass154> dictionary = new Dictionary<string, GClass154>();
		if (gclass495_0.Type != GEnum49.Object)
		{
			throw GException0.Method8331(gclass495_0, gclass495_0.Path, "Expected Object token while parsing schema properties, got {0}.".Method6825(CultureInfo.InvariantCulture, gclass495_0.Type));
		}
		foreach (GClass495 gclass in ((IEnumerable<GClass495>)gclass495_0))
		{
			GClass500 gclass2 = (GClass500)gclass;
			if (dictionary.ContainsKey(gclass2.Name))
			{
				throw new GException0("Property {0} has already been defined in schema.".Method6825(CultureInfo.InvariantCulture, gclass2.Name));
			}
			dictionary.Add(gclass2.Name, this.BuildSchema(gclass2.Value));
		}
		return dictionary;
	}

	// Token: 0x06000EDC RID: 3804 RVA: 0x00061BD8 File Offset: 0x0005FDD8
	private void ProcessItems(GClass495 gclass495_0)
	{
		this.GetCurrentSchema().SetIList5109_6407(new List<GClass154>());
		GEnum49 type = gclass495_0.Type;
		if (type == GEnum49.Object)
		{
			this.GetCurrentSchema().GetIList5109_6406().Add(this.BuildSchema(gclass495_0));
			this.GetCurrentSchema().SetFlag5110_6409(false);
			return;
		}
		if (type != GEnum49.Array)
		{
			throw GException0.Method8331(gclass495_0, gclass495_0.Path, "Expected array or JSON schema object, got {0}.".Method6825(CultureInfo.InvariantCulture, gclass495_0.Type));
		}
		this.GetCurrentSchema().SetFlag5110_6409(true);
		foreach (GClass495 gclass495_ in ((IEnumerable<GClass495>)gclass495_0))
		{
			this.GetCurrentSchema().GetIList5109_6406().Add(this.BuildSchema(gclass495_));
		}
	}

	// Token: 0x06000EDD RID: 3805 RVA: 0x00061CA8 File Offset: 0x0005FEA8
	private GEnum109? ProcessType(GClass495 gclass495_0)
	{
		GEnum49 type = gclass495_0.Type;
		if (type == GEnum49.Array)
		{
			GEnum109? genum = new GEnum109?(GEnum109.None);
			foreach (GClass495 gclass in ((IEnumerable<GClass495>)gclass495_0))
			{
				if (gclass.Type != GEnum49.String)
				{
					throw GException0.Method8331(gclass, gclass.Path, "Expected JSON schema type string token, got {0}.".Method6825(CultureInfo.InvariantCulture, gclass495_0.Type));
				}
				genum |= GClass241.Method4160((string)gclass);
			}
			return genum;
		}
		if (type != GEnum49.String)
		{
			throw GException0.Method8331(gclass495_0, gclass495_0.Path, "Expected array or JSON schema type string token, got {0}.".Method6825(CultureInfo.InvariantCulture, gclass495_0.Type));
		}
		return new GEnum109?(GClass241.Method4160((string)gclass495_0));
	}

	// Token: 0x06000EDE RID: 3806 RVA: 0x00061DA4 File Offset: 0x0005FFA4
	internal static GEnum109 Method4160(string string_0)
	{
		GEnum109 result;
		if (!GClass235.iDictionary.TryGetValue(string_0, out result))
		{
			throw new GException0("Invalid JSON schema type: {0}".Method6825(CultureInfo.InvariantCulture, string_0));
		}
		return result;
	}

	// Token: 0x06000EDF RID: 3807 RVA: 0x00061DD8 File Offset: 0x0005FFD8
	internal static string Method4160(GEnum109 genum109_0)
	{
		GClass241.GClass242 gclass = new GClass241.GClass242();
		gclass.jsonSchemaType = genum109_0;
		return GClass235.iDictionary.Single(new Func<KeyValuePair<string, GEnum109>, bool>(gclass.Method4144)).Key;
	}

	// Token: 0x0400073A RID: 1850
	private readonly IList<GClass154> iList;

	// Token: 0x0400073B RID: 1851
	private readonly GClass224 resolver;

	// Token: 0x0400073C RID: 1852
	private readonly IDictionary<string, GClass154> iDictionary;

	// Token: 0x0400073D RID: 1853
	private GClass154 currentSchema;

	// Token: 0x0400073E RID: 1854
	private GClass499 rootObject;

	// Token: 0x020001D1 RID: 465
	public sealed class GClass242
	{
		// Token: 0x06000EE0 RID: 3808 RVA: 0x0000FD91 File Offset: 0x0000DF91
		internal bool Method4144(KeyValuePair<string, GEnum109> keyValuePair_0)
		{
			return keyValuePair_0.Value == this.jsonSchemaType;
		}

		// Token: 0x0400073F RID: 1855
		public GEnum109 jsonSchemaType;
	}
}
