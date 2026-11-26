using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;

// Token: 0x020001DF RID: 479
[ComVisible(false)]
public sealed class GClass91 : GClass86, GInterface5
{
	// Token: 0x06000F07 RID: 3847 RVA: 0x0000FF03 File Offset: 0x0000E103
	public GClass91(GClass86 gclass86_0)
	{
		GClass228.Method12216(gclass86_0, "reader");
		this.innerReader = gclass86_0;
		this.stack = new Stack<GClass91.GClass251>();
	}

	// Token: 0x06000F08 RID: 3848 RVA: 0x000627A8 File Offset: 0x000609A8
	public void AddValidationEventHandler(GDelegate49 gdelegate49_0)
	{
		GDelegate49 gdelegate = this.validationEventHandler;
		GDelegate49 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate49 value = (GDelegate49)Delegate.Combine(gdelegate2, gdelegate49_0);
			gdelegate = Interlocked.CompareExchange<GDelegate49>(ref this.validationEventHandler, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06000F09 RID: 3849 RVA: 0x000627E0 File Offset: 0x000609E0
	public void RemoveValidationEventHandler(GDelegate49 gdelegate49_0)
	{
		GDelegate49 gdelegate = this.validationEventHandler;
		GDelegate49 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate49 value = (GDelegate49)Delegate.Remove(gdelegate2, gdelegate49_0);
			gdelegate = Interlocked.CompareExchange<GDelegate49>(ref this.validationEventHandler, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06000F0A RID: 3850 RVA: 0x0000FF28 File Offset: 0x0000E128
	public override object GetValue()
	{
		return this.innerReader.GetValue();
	}

	// Token: 0x06000F0B RID: 3851 RVA: 0x0000FF35 File Offset: 0x0000E135
	public override int GetDepth()
	{
		return this.innerReader.GetDepth();
	}

	// Token: 0x06000F0C RID: 3852 RVA: 0x0000FF42 File Offset: 0x0000E142
	public string Method1317()
	{
		return this.innerReader.Path;
	}

	// Token: 0x06000F0D RID: 3853 RVA: 0x0000FF4F File Offset: 0x0000E14F
	public override char GetQuoteChar()
	{
		return this.innerReader.GetQuoteChar();
	}

	// Token: 0x06000F0E RID: 3854 RVA: 0x00006E54 File Offset: 0x00005054
	protected internal override void SetQuoteChar(char char_0)
	{
	}

	// Token: 0x06000F0F RID: 3855 RVA: 0x0000FF5C File Offset: 0x0000E15C
	public override GEnum108 GetTokenType()
	{
		return this.innerReader.GetTokenType();
	}

	// Token: 0x06000F10 RID: 3856 RVA: 0x0000FF69 File Offset: 0x0000E169
	public override Type GetValueType()
	{
		return this.innerReader.GetValueType();
	}

	// Token: 0x06000F11 RID: 3857 RVA: 0x0000FF76 File Offset: 0x0000E176
	private void PushScope(GClass91.GClass251 gclass251_0)
	{
		this.stack.Push(gclass251_0);
		this.currentScope = gclass251_0;
	}

	// Token: 0x06000F12 RID: 3858 RVA: 0x0000FF8B File Offset: 0x0000E18B
	private GClass91.GClass251 PopScope()
	{
		GClass91.GClass251 result = this.stack.Pop();
		this.currentScope = ((this.stack.Count != 0) ? this.stack.Peek() : null);
		return result;
	}

	// Token: 0x06000F13 RID: 3859 RVA: 0x0000FFB9 File Offset: 0x0000E1B9
	private IList<GClass240> GetScopeSchemas()
	{
		return this.currentScope.GetSchemas();
	}

	// Token: 0x06000F14 RID: 3860 RVA: 0x00062818 File Offset: 0x00060A18
	private IList<GClass240> GetApplicableSchemas()
	{
		if (this.currentScope == null)
		{
			return new List<GClass240>(new GClass240[]
			{
				this.currentSchema
			});
		}
		if (this.currentScope.GetSchemas() == null || this.currentScope.GetSchemas().Count == 0)
		{
			return GClass91.emptySchemas;
		}
		switch (this.currentScope.GetTokenType())
		{
		case GEnum49.None:
			return this.currentScope.GetSchemas();
		case GEnum49.Object:
		{
			if (this.currentScope.GetCurrentPropertyName() == null)
			{
				throw new GException2("CurrentPropertyName has not been set on scope.");
			}
			IList<GClass240> list = new List<GClass240>();
			foreach (GClass240 gclass in this.GetScopeSchemas())
			{
				GClass240 item;
				if (gclass.GetProperties() != null && gclass.GetProperties().TryGetValue(this.currentScope.GetCurrentPropertyName(), out item))
				{
					list.Add(item);
				}
				if (gclass.GetPatternProperties() != null)
				{
					foreach (KeyValuePair<string, GClass240> keyValuePair in gclass.GetPatternProperties())
					{
						if (Regex.IsMatch(this.currentScope.GetCurrentPropertyName(), keyValuePair.Key))
						{
							list.Add(keyValuePair.Value);
						}
					}
				}
				if (list.Count == 0 && gclass.GetAllowAdditionalProperties() && gclass.GetAdditionalProperties() != null)
				{
					list.Add(gclass.GetAdditionalProperties());
				}
			}
			return list;
		}
		case GEnum49.Array:
		{
			IList<GClass240> list2 = new List<GClass240>();
			foreach (GClass240 gclass2 in this.GetScopeSchemas())
			{
				if (!gclass2.GetPositionalItemsValidation())
				{
					if (gclass2.GetItems() != null && gclass2.GetItems().Count > 0)
					{
						list2.Add(gclass2.GetItems()[0]);
					}
				}
				else
				{
					if (gclass2.GetItems() != null && gclass2.GetItems().Count > 0 && gclass2.GetItems().Count > this.currentScope.GetArrayItemCount() - 1)
					{
						list2.Add(gclass2.GetItems()[this.currentScope.GetArrayItemCount() - 1]);
					}
					if (gclass2.GetAllowAdditionalItems() && gclass2.GetAdditionalItems() != null)
					{
						list2.Add(gclass2.GetAdditionalItems());
					}
				}
			}
			return list2;
		}
		case GEnum49.Constructor:
			return GClass91.emptySchemas;
		default:
			throw new ArgumentOutOfRangeException("TokenType", "Unexpected token type: {0}".Method6825(CultureInfo.InvariantCulture, this.currentScope.GetTokenType()));
		}
	}

	// Token: 0x06000F15 RID: 3861 RVA: 0x00062ADC File Offset: 0x00060CDC
	private void ReportError(string string_0, GClass240 gclass240_0)
	{
		string string_ = ((GInterface5)this).HasLineInfo() ? (string_0 + " Line {0}, position {1}.".Method6825(CultureInfo.InvariantCulture, ((GInterface5)this).GetLineNumber(), ((GInterface5)this).GetLinePosition())) : string_0;
		this.RaiseValidationEvent(new GException1(string_, null, this.Path, ((GInterface5)this).GetLineNumber(), ((GInterface5)this).GetLinePosition()));
	}

	// Token: 0x06000F16 RID: 3862 RVA: 0x00062B40 File Offset: 0x00060D40
	private void RaiseValidationEvent(GException1 gexception1_0)
	{
		GDelegate49 gdelegate = this.validationEventHandler;
		if (gdelegate == null)
		{
			throw gexception1_0;
		}
		gdelegate(this, new GEventArgs0(gexception1_0));
	}

	// Token: 0x06000F17 RID: 3863 RVA: 0x0000FFC6 File Offset: 0x0000E1C6
	public GClass154 GetSchema()
	{
		return this.schema;
	}

	// Token: 0x06000F18 RID: 3864 RVA: 0x0000FFCE File Offset: 0x0000E1CE
	public void SetSchema(GClass154 gclass154_0)
	{
		if (this.GetTokenType() != GEnum108.None)
		{
			throw new InvalidOperationException("Cannot change schema while validating JSON.");
		}
		this.schema = gclass154_0;
		this.currentSchema = null;
	}

	// Token: 0x06000F19 RID: 3865 RVA: 0x0000FFF1 File Offset: 0x0000E1F1
	public GClass86 GetInnerReader()
	{
		return this.innerReader;
	}

	// Token: 0x06000F1A RID: 3866 RVA: 0x0000FFF9 File Offset: 0x0000E1F9
	public override void Close()
	{
		base.Close();
		if (base.GetCloseInput())
		{
			GClass86 gclass = this.innerReader;
			if (gclass == null)
			{
				return;
			}
			gclass.Close();
		}
	}

	// Token: 0x06000F1B RID: 3867 RVA: 0x00062B68 File Offset: 0x00060D68
	private void ValidateDisallowedType(GClass240 gclass240_0)
	{
		if (gclass240_0 != null)
		{
			GEnum109? currentSchemaType = this.GetCurrentSchemaType();
			if (currentSchemaType != null && GClass246.Method10028(new GEnum109?(gclass240_0.GetDisallow()), currentSchemaType.GetValueOrDefault()))
			{
				this.ReportError("Type {0} is disallowed.".Method6825(CultureInfo.InvariantCulture, currentSchemaType), gclass240_0);
			}
		}
	}

	// Token: 0x06000F1C RID: 3868 RVA: 0x00062BC0 File Offset: 0x00060DC0
	private GEnum109? GetCurrentSchemaType()
	{
		switch (this.innerReader.GetTokenType())
		{
		case GEnum108.StartObject:
			return new GEnum109?(GEnum109.Object);
		case GEnum108.StartArray:
			return new GEnum109?(GEnum109.Array);
		case GEnum108.Integer:
			return new GEnum109?(GEnum109.Integer);
		case GEnum108.Float:
			return new GEnum109?(GEnum109.Float);
		case GEnum108.String:
			return new GEnum109?(GEnum109.String);
		case GEnum108.Boolean:
			return new GEnum109?(GEnum109.Boolean);
		case GEnum108.Null:
			return new GEnum109?(GEnum109.Null);
		}
		return null;
	}

	// Token: 0x06000F1D RID: 3869 RVA: 0x00010019 File Offset: 0x0000E219
	public override int? ReadAsInt32()
	{
		int? result = this.innerReader.ReadAsInt32();
		this.ValidateToken();
		return result;
	}

	// Token: 0x06000F1E RID: 3870 RVA: 0x0001002C File Offset: 0x0000E22C
	public override byte[] ReadAsBytes()
	{
		byte[] result = this.innerReader.ReadAsBytes();
		this.ValidateToken();
		return result;
	}

	// Token: 0x06000F1F RID: 3871 RVA: 0x0001003F File Offset: 0x0000E23F
	public override decimal? ReadAsDecimal()
	{
		decimal? result = this.innerReader.ReadAsDecimal();
		this.ValidateToken();
		return result;
	}

	// Token: 0x06000F20 RID: 3872 RVA: 0x00010052 File Offset: 0x0000E252
	public override double? ReadAsDouble()
	{
		double? result = this.innerReader.ReadAsDouble();
		this.ValidateToken();
		return result;
	}

	// Token: 0x06000F21 RID: 3873 RVA: 0x00010065 File Offset: 0x0000E265
	public override bool? ReadAsBoolean()
	{
		bool? result = this.innerReader.ReadAsBoolean();
		this.ValidateToken();
		return result;
	}

	// Token: 0x06000F22 RID: 3874 RVA: 0x00010078 File Offset: 0x0000E278
	public override string ReadAsString()
	{
		string result = this.innerReader.ReadAsString();
		this.ValidateToken();
		return result;
	}

	// Token: 0x06000F23 RID: 3875 RVA: 0x0001008B File Offset: 0x0000E28B
	public override DateTime? ReadAsDateTime()
	{
		DateTime? result = this.innerReader.ReadAsDateTime();
		this.ValidateToken();
		return result;
	}

	// Token: 0x06000F24 RID: 3876 RVA: 0x0001009E File Offset: 0x0000E29E
	public override DateTimeOffset? ReadAsDateTimeOffset()
	{
		DateTimeOffset? result = this.innerReader.ReadAsDateTimeOffset();
		this.ValidateToken();
		return result;
	}

	// Token: 0x06000F25 RID: 3877 RVA: 0x000100B1 File Offset: 0x0000E2B1
	public override bool Read()
	{
		if (!this.innerReader.Read())
		{
			return false;
		}
		if (this.innerReader.GetTokenType() == GEnum108.Comment)
		{
			return true;
		}
		this.ValidateToken();
		return true;
	}

	// Token: 0x06000F26 RID: 3878 RVA: 0x00062C5C File Offset: 0x00060E5C
	private void ValidateToken()
	{
		if (this.currentSchema == null)
		{
			GClass128 gclass = new GClass128();
			this.currentSchema = gclass.Method2538(this.schema);
			if (!GClass71.IsStartToken(this.innerReader.GetTokenType()))
			{
				this.PushScope(new GClass91.GClass251(GEnum49.None, this.GetApplicableSchemas()));
			}
		}
		switch (this.innerReader.GetTokenType())
		{
		case GEnum108.None:
			return;
		case GEnum108.StartObject:
		{
			this.ValidateArrayItem();
			IList<GClass240> ilist_ = this.GetApplicableSchemas().Where(new Func<GClass240, bool>(this.IsObjectSchema)).ToList<GClass240>();
			this.PushScope(new GClass91.GClass251(GEnum49.Object, ilist_));
			this.CaptureTokenValue(this.GetScopeSchemas());
			return;
		}
		case GEnum108.StartArray:
		{
			this.ValidateArrayItem();
			IList<GClass240> ilist_2 = this.GetApplicableSchemas().Where(new Func<GClass240, bool>(this.IsArraySchema)).ToList<GClass240>();
			this.PushScope(new GClass91.GClass251(GEnum49.Array, ilist_2));
			this.CaptureTokenValue(this.GetScopeSchemas());
			return;
		}
		case GEnum108.StartConstructor:
			this.ValidateArrayItem();
			this.PushScope(new GClass91.GClass251(GEnum49.Constructor, null));
			this.CaptureTokenValue(this.GetScopeSchemas());
			return;
		case GEnum108.PropertyName:
			this.CaptureTokenValue(this.GetScopeSchemas());
			using (IEnumerator<GClass240> enumerator = this.GetScopeSchemas().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					GClass240 gclass240_ = enumerator.Current;
					this.ValidatePropertyName(gclass240_);
				}
				return;
			}
			break;
		case GEnum108.Raw:
			this.ValidateArrayItem();
			return;
		case GEnum108.Integer:
			this.ValidateArrayItem();
			this.CaptureTokenValue(this.GetApplicableSchemas());
			using (IEnumerator<GClass240> enumerator = this.GetApplicableSchemas().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					GClass240 gclass240_2 = enumerator.Current;
					this.ValidateInteger(gclass240_2);
				}
				return;
			}
			goto IL_1DE;
		case GEnum108.Float:
			goto IL_1DE;
		case GEnum108.String:
			goto IL_22B;
		case GEnum108.Boolean:
			goto IL_278;
		case GEnum108.Null:
			goto IL_2C2;
		case GEnum108.Undefined:
		case GEnum108.Date:
		case GEnum108.Bytes:
			this.CaptureTokenValue(this.GetApplicableSchemas());
			return;
		case GEnum108.EndObject:
			this.CaptureTokenValue(this.GetScopeSchemas());
			foreach (GClass240 gclass240_3 in this.GetScopeSchemas())
			{
				this.ValidateRequiredProperties(gclass240_3);
			}
			this.PopScope();
			return;
		case GEnum108.EndArray:
			this.CaptureTokenValue(this.GetScopeSchemas());
			foreach (GClass240 gclass240_4 in this.GetScopeSchemas())
			{
				this.ValidateArrayItemCount(gclass240_4);
			}
			this.PopScope();
			return;
		case GEnum108.EndConstructor:
			this.CaptureTokenValue(this.GetScopeSchemas());
			this.PopScope();
			return;
		}
		throw new ArgumentOutOfRangeException();
		IL_1DE:
		this.ValidateArrayItem();
		this.CaptureTokenValue(this.GetApplicableSchemas());
		using (IEnumerator<GClass240> enumerator = this.GetApplicableSchemas().GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GClass240 gclass240_5 = enumerator.Current;
				this.ValidateFloat(gclass240_5);
			}
			return;
		}
		IL_22B:
		this.ValidateArrayItem();
		this.CaptureTokenValue(this.GetApplicableSchemas());
		using (IEnumerator<GClass240> enumerator = this.GetApplicableSchemas().GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GClass240 gclass240_6 = enumerator.Current;
				this.ValidateString(gclass240_6);
			}
			return;
		}
		IL_278:
		this.ValidateArrayItem();
		this.CaptureTokenValue(this.GetApplicableSchemas());
		using (IEnumerator<GClass240> enumerator = this.GetApplicableSchemas().GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GClass240 gclass240_7 = enumerator.Current;
				this.ValidateBoolean(gclass240_7);
			}
			return;
		}
		IL_2C2:
		this.ValidateArrayItem();
		this.CaptureTokenValue(this.GetApplicableSchemas());
		foreach (GClass240 gclass240_8 in this.GetApplicableSchemas())
		{
			this.ValidateNull(gclass240_8);
		}
	}

	// Token: 0x06000F27 RID: 3879 RVA: 0x00063094 File Offset: 0x00061294
	private void CaptureTokenValue(IList<GClass240> ilist_0)
	{
		foreach (GClass91.GClass251 gclass in this.stack)
		{
			bool flag;
			if ((flag = (gclass.GetTokenType() == GEnum49.Array && gclass.IsUniqueArray() && gclass.GetArrayItemCount() > 0)) || ilist_0.Any(new Func<GClass240, bool>(GClass91.GClass250.Instance.HasEnumValues)))
			{
				if (gclass.GetTokenWriter() == null)
				{
					if (GClass71.IsEndToken(this.innerReader.GetTokenType()))
					{
						continue;
					}
					gclass.SetTokenWriter(new GClass95());
				}
				gclass.GetTokenWriter().WriteToken(this.innerReader, false);
				if (gclass.GetTokenWriter().GetTop() == 0 && this.innerReader.GetTokenType() != GEnum108.PropertyName)
				{
					GClass495 gclass2 = gclass.GetTokenWriter().Method11875();
					gclass.SetTokenWriter(null);
					if (flag)
					{
						if (gclass.GetArrayTokens().Contains(gclass2, GClass495.EqualityComparer))
						{
							this.ReportError("Non-unique array item at index {0}.".Method6825(CultureInfo.InvariantCulture, gclass.GetArrayItemCount() - 1), gclass.GetSchemas().First(new Func<GClass240, bool>(GClass91.GClass250.Instance.HasUniqueItems)));
						}
						gclass.GetArrayTokens().Add(gclass2);
					}
					else if (ilist_0.Any((GClass240 gclass240_0) => gclass240_0.GetEnumValues() != null))
					{
						foreach (GClass240 gclass3 in ilist_0)
						{
							if (gclass3.GetEnumValues() != null && !gclass3.GetEnumValues().Method3172(gclass2, GClass495.EqualityComparer))
							{
								StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
								gclass2.WriteTo(new GClass94(stringWriter), Array.Empty<GClass470>());
								this.ReportError("Value {0} is not defined in enum.".Method6825(CultureInfo.InvariantCulture, stringWriter.ToString()), gclass3);
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x06000F28 RID: 3880 RVA: 0x000632C8 File Offset: 0x000614C8
	private void ValidateRequiredProperties(GClass240 gclass240_0)
	{
		if (gclass240_0 != null)
		{
			Dictionary<string, bool> requiredProperties = this.currentScope.GetRequiredProperties();
			if (requiredProperties != null && requiredProperties.Values.Any(new Func<bool, bool>(GClass91.GClass250.Instance.IsNotSeen)))
			{
				IEnumerable<string> values = requiredProperties.Where(new Func<KeyValuePair<string, bool>, bool>(GClass91.GClass250.Instance.IsPropertyMissing)).Select(new Func<KeyValuePair<string, bool>, string>(GClass91.GClass250.Instance.GetPropertyName));
				this.ReportError("Required properties are missing from object: {0}.".Method6825(CultureInfo.InvariantCulture, string.Join(", ", values)), gclass240_0);
			}
		}
	}

	// Token: 0x06000F29 RID: 3881 RVA: 0x00063354 File Offset: 0x00061554
	private void ValidateArrayItemCount(GClass240 gclass240_0)
	{
		if (gclass240_0 != null)
		{
			int arrayItemCount = this.currentScope.GetArrayItemCount();
			if (gclass240_0.GetMaximumItems() != null)
			{
				int num = arrayItemCount;
				int? num2 = gclass240_0.GetMaximumItems();
				if (num > num2.GetValueOrDefault() & num2 != null)
				{
					this.ReportError("Array item count {0} exceeds maximum count of {1}.".Method6825(CultureInfo.InvariantCulture, arrayItemCount, gclass240_0.GetMaximumItems()), gclass240_0);
				}
			}
			if (gclass240_0.GetMinimumItems() != null)
			{
				int num3 = arrayItemCount;
				int? num2 = gclass240_0.GetMinimumItems();
				if (num3 < num2.GetValueOrDefault() & num2 != null)
				{
					this.ReportError("Array item count {0} is less than minimum count of {1}.".Method6825(CultureInfo.InvariantCulture, arrayItemCount, gclass240_0.GetMinimumItems()), gclass240_0);
				}
			}
		}
	}

	// Token: 0x06000F2A RID: 3882 RVA: 0x000100D9 File Offset: 0x0000E2D9
	private void ValidateNull(GClass240 gclass240_0)
	{
		if (gclass240_0 != null && this.ValidateType(gclass240_0, GEnum109.Null))
		{
			this.ValidateDisallowedType(gclass240_0);
		}
	}

	// Token: 0x06000F2B RID: 3883 RVA: 0x000100F0 File Offset: 0x0000E2F0
	private void ValidateBoolean(GClass240 gclass240_0)
	{
		if (gclass240_0 != null && this.ValidateType(gclass240_0, GEnum109.Boolean))
		{
			this.ValidateDisallowedType(gclass240_0);
		}
	}

	// Token: 0x06000F2C RID: 3884 RVA: 0x00063418 File Offset: 0x00061618
	private void ValidateString(GClass240 gclass240_0)
	{
		if (gclass240_0 == null || !this.ValidateType(gclass240_0, GEnum109.String))
		{
			return;
		}
		this.ValidateDisallowedType(gclass240_0);
		string text = this.innerReader.GetValue().ToString();
		if (gclass240_0.GetMaximumLength() != null)
		{
			int length = text.Length;
			int? num = gclass240_0.GetMaximumLength();
			if (length > num.GetValueOrDefault() & num != null)
			{
				this.ReportError("String '{0}' exceeds maximum length of {1}.".Method6825(CultureInfo.InvariantCulture, text, gclass240_0.GetMaximumLength()), gclass240_0);
			}
		}
		if (gclass240_0.GetMinimumLength() != null)
		{
			int length2 = text.Length;
			int? num = gclass240_0.GetMinimumLength();
			if (length2 < num.GetValueOrDefault() & num != null)
			{
				this.ReportError("String '{0}' is less than minimum length of {1}.".Method6825(CultureInfo.InvariantCulture, text, gclass240_0.GetMinimumLength()), gclass240_0);
			}
		}
		if (gclass240_0.GetPatterns() == null)
		{
			return;
		}
		foreach (string text2 in gclass240_0.GetPatterns())
		{
			if (!Regex.IsMatch(text, text2))
			{
				this.ReportError("String '{0}' does not match regex pattern '{1}'.".Method6825(CultureInfo.InvariantCulture, text, text2), gclass240_0);
			}
		}
	}

	// Token: 0x06000F2D RID: 3885 RVA: 0x0006355C File Offset: 0x0006175C
	private void ValidateInteger(GClass240 gclass240_0)
	{
		if (gclass240_0 != null && this.ValidateType(gclass240_0, GEnum109.Integer))
		{
			this.ValidateDisallowedType(gclass240_0);
			object value = this.innerReader.GetValue();
			if (gclass240_0.GetNullable4149_5314() != null)
			{
				if (GClass501.Method14358(GEnum49.Integer, value, gclass240_0.GetNullable4149_5314()) > 0)
				{
					this.ReportError("Integer {0} exceeds maximum value of {1}.".Method6825(CultureInfo.InvariantCulture, value, gclass240_0.GetNullable4149_5314()), gclass240_0);
				}
				if (gclass240_0.GetExclusiveMaximum() && GClass501.Method14358(GEnum49.Integer, value, gclass240_0.GetNullable4149_5314()) == 0)
				{
					this.ReportError("Integer {0} equals maximum value of {1} and exclusive maximum is true.".Method6825(CultureInfo.InvariantCulture, value, gclass240_0.GetNullable4149_5314()), gclass240_0);
				}
			}
			if (gclass240_0.GetNullable4148_5312() != null)
			{
				if (GClass501.Method14358(GEnum49.Integer, value, gclass240_0.GetNullable4148_5312()) < 0)
				{
					this.ReportError("Integer {0} is less than minimum value of {1}.".Method6825(CultureInfo.InvariantCulture, value, gclass240_0.GetNullable4148_5312()), gclass240_0);
				}
				if (gclass240_0.GetExclusiveMinimum() && GClass501.Method14358(GEnum49.Integer, value, gclass240_0.GetNullable4148_5312()) == 0)
				{
					this.ReportError("Integer {0} equals minimum value of {1} and exclusive minimum is true.".Method6825(CultureInfo.InvariantCulture, value, gclass240_0.GetNullable4148_5312()), gclass240_0);
				}
			}
			if (gclass240_0.GetNullable4147_5310() != null)
			{
				bool flag;
				if (value is BigInteger)
				{
					BigInteger bigInteger = (BigInteger)value;
					flag = (Math.Abs(gclass240_0.GetNullable4147_5310().Value - Math.Truncate(gclass240_0.GetNullable4147_5310().Value)).Equals(0.0) ? (bigInteger % new BigInteger(gclass240_0.GetNullable4147_5310().Value) != 0L) : (bigInteger != 0L));
				}
				else
				{
					flag = !GClass91.IsNearZero((double)Convert.ToInt64(value, CultureInfo.InvariantCulture) % gclass240_0.GetNullable4147_5310().GetValueOrDefault());
				}
				if (flag)
				{
					this.ReportError("Integer {0} is not evenly divisible by {1}.".Method6825(CultureInfo.InvariantCulture, GClass67.Method5202(value), gclass240_0.GetNullable4147_5310()), gclass240_0);
				}
			}
			return;
		}
	}

	// Token: 0x06000F2E RID: 3886 RVA: 0x0006377C File Offset: 0x0006197C
	private void ValidateArrayItem()
	{
		if (this.currentScope != null)
		{
			if (this.currentScope.GetTokenType() == GEnum49.Array)
			{
				GClass91.GClass251 gclass = this.currentScope;
				int arrayItemCount = gclass.GetArrayItemCount();
				gclass.SetArrayItemCount(arrayItemCount + 1);
				foreach (GClass240 gclass2 in this.GetScopeSchemas())
				{
					if (gclass2 != null && gclass2.GetPositionalItemsValidation() && !gclass2.GetAllowAdditionalItems() && (gclass2.GetItems() == null || this.currentScope.GetArrayItemCount() - 1 >= gclass2.GetItems().Count))
					{
						this.ReportError("Index {0} has not been defined and the schema does not allow additional items.".Method6825(CultureInfo.InvariantCulture, this.currentScope.GetArrayItemCount()), gclass2);
					}
				}
				return;
			}
		}
	}

	// Token: 0x06000F2F RID: 3887 RVA: 0x00063854 File Offset: 0x00061A54
	private void ValidateFloat(GClass240 gclass240_0)
	{
		if (gclass240_0 != null && this.ValidateType(gclass240_0, GEnum109.Float))
		{
			this.ValidateDisallowedType(gclass240_0);
			double num = Convert.ToDouble(this.innerReader.GetValue(), CultureInfo.InvariantCulture);
			if (gclass240_0.GetNullable4149_5314() != null)
			{
				double num2 = num;
				double? num3 = gclass240_0.GetNullable4149_5314();
				if (num2 > num3.GetValueOrDefault() & num3 != null)
				{
					this.ReportError("Float {0} exceeds maximum value of {1}.".Method6825(CultureInfo.InvariantCulture, GClass67.Method5202(num), gclass240_0.GetNullable4149_5314()), gclass240_0);
				}
				if (gclass240_0.GetExclusiveMaximum())
				{
					double num4 = num;
					num3 = gclass240_0.GetNullable4149_5314();
					if (num4 == num3.GetValueOrDefault() & num3 != null)
					{
						this.ReportError("Float {0} equals maximum value of {1} and exclusive maximum is true.".Method6825(CultureInfo.InvariantCulture, GClass67.Method5202(num), gclass240_0.GetNullable4149_5314()), gclass240_0);
					}
				}
			}
			if (gclass240_0.GetNullable4148_5312() != null)
			{
				double num5 = num;
				double? num3 = gclass240_0.GetNullable4148_5312();
				if (num5 < num3.GetValueOrDefault() & num3 != null)
				{
					this.ReportError("Float {0} is less than minimum value of {1}.".Method6825(CultureInfo.InvariantCulture, GClass67.Method5202(num), gclass240_0.GetNullable4148_5312()), gclass240_0);
				}
				if (gclass240_0.GetExclusiveMinimum())
				{
					double num6 = num;
					num3 = gclass240_0.GetNullable4148_5312();
					if (num6 == num3.GetValueOrDefault() & num3 != null)
					{
						this.ReportError("Float {0} equals minimum value of {1} and exclusive minimum is true.".Method6825(CultureInfo.InvariantCulture, GClass67.Method5202(num), gclass240_0.GetNullable4148_5312()), gclass240_0);
					}
				}
			}
			if (gclass240_0.GetNullable4147_5310() != null && !GClass91.IsNearZero(GClass91.FloatModulo(num, gclass240_0.GetNullable4147_5310().GetValueOrDefault())))
			{
				this.ReportError("Float {0} is not evenly divisible by {1}.".Method6825(CultureInfo.InvariantCulture, GClass67.Method5202(num), gclass240_0.GetNullable4147_5310()), gclass240_0);
			}
			return;
		}
	}

	// Token: 0x06000F30 RID: 3888 RVA: 0x00010106 File Offset: 0x0000E306
	private static double FloatModulo(double double_0, double double_1)
	{
		return double_0 - Math.Floor(double_0 / double_1) * double_1;
	}

	// Token: 0x06000F31 RID: 3889 RVA: 0x00010114 File Offset: 0x0000E314
	private static bool IsNearZero(double double_0)
	{
		return Math.Abs(double_0) < 4.440892098500626E-15;
	}

	// Token: 0x06000F32 RID: 3890 RVA: 0x00063A24 File Offset: 0x00061C24
	private void ValidatePropertyName(GClass240 gclass240_0)
	{
		if (gclass240_0 != null)
		{
			string text = Convert.ToString(this.innerReader.GetValue(), CultureInfo.InvariantCulture);
			if (this.currentScope.GetRequiredProperties().ContainsKey(text))
			{
				this.currentScope.GetRequiredProperties()[text] = true;
			}
			if (!gclass240_0.GetAllowAdditionalProperties() && !this.IsPropertyDefined(gclass240_0, text))
			{
				this.ReportError("Property '{0}' has not been defined and the schema does not allow additional properties.".Method6825(CultureInfo.InvariantCulture, text), gclass240_0);
			}
			this.currentScope.SetCurrentPropertyName(text);
		}
	}

	// Token: 0x06000F33 RID: 3891 RVA: 0x00063AA4 File Offset: 0x00061CA4
	private bool IsPropertyDefined(GClass240 gclass240_0, string string_0)
	{
		if (gclass240_0.GetProperties() != null && gclass240_0.GetProperties().ContainsKey(string_0))
		{
			return true;
		}
		if (gclass240_0.GetPatternProperties() != null)
		{
			using (IEnumerator<string> enumerator = gclass240_0.GetPatternProperties().Keys.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					string pattern = enumerator.Current;
					if (Regex.IsMatch(string_0, pattern))
					{
						return true;
					}
				}
				return false;
			}
			bool result;
			return result;
		}
		return false;
	}

	// Token: 0x06000F34 RID: 3892 RVA: 0x00010127 File Offset: 0x0000E327
	private bool IsArraySchema(GClass240 gclass240_0)
	{
		return gclass240_0 == null || this.ValidateType(gclass240_0, GEnum109.Array);
	}

	// Token: 0x06000F35 RID: 3893 RVA: 0x00010137 File Offset: 0x0000E337
	private bool IsObjectSchema(GClass240 gclass240_0)
	{
		return gclass240_0 == null || this.ValidateType(gclass240_0, GEnum109.Object);
	}

	// Token: 0x06000F36 RID: 3894 RVA: 0x00010147 File Offset: 0x0000E347
	private bool ValidateType(GClass240 gclass240_0, GEnum109 genum109_0)
	{
		if (!GClass246.Method10028(new GEnum109?(gclass240_0.GetSchemaType()), genum109_0))
		{
			this.ReportError("Invalid type. Expected {0} but got {1}.".Method6825(CultureInfo.InvariantCulture, gclass240_0.GetSchemaType(), genum109_0), gclass240_0);
			return false;
		}
		return true;
	}

	// Token: 0x06000F37 RID: 3895 RVA: 0x00063B20 File Offset: 0x00061D20
	private bool InnerReaderHasLineInfo()
	{
		GInterface5 ginterface = this.innerReader as GInterface5;
		return ginterface != null && ginterface.HasLineInfo();
	}

	// Token: 0x06000F38 RID: 3896 RVA: 0x00010186 File Offset: 0x0000E386
	bool GInterface5.HasLineInfo()
	{
		return this.InnerReaderHasLineInfo();
	}

	// Token: 0x06000F39 RID: 3897 RVA: 0x00063B44 File Offset: 0x00061D44
	private int InnerReaderLineNumber()
	{
		GInterface5 ginterface = this.innerReader as GInterface5;
		if (ginterface == null)
		{
			return 0;
		}
		return ginterface.GetLineNumber();
	}

	// Token: 0x06000F3A RID: 3898 RVA: 0x0001018E File Offset: 0x0000E38E
	int GInterface5.GetLineNumber()
	{
		return this.InnerReaderLineNumber();
	}

	// Token: 0x06000F3B RID: 3899 RVA: 0x00063B68 File Offset: 0x00061D68
	private int InnerReaderLinePosition()
	{
		GInterface5 ginterface = this.innerReader as GInterface5;
		if (ginterface == null)
		{
			return 0;
		}
		return ginterface.GetLinePosition();
	}

	// Token: 0x06000F3C RID: 3900 RVA: 0x00010196 File Offset: 0x0000E396
	int GInterface5.GetLinePosition()
	{
		return this.InnerReaderLinePosition();
	}

	// Token: 0x04000751 RID: 1873
	private readonly GClass86 innerReader;

	// Token: 0x04000752 RID: 1874
	private readonly Stack<GClass91.GClass251> stack;

	// Token: 0x04000753 RID: 1875
	private GClass154 schema;

	// Token: 0x04000754 RID: 1876
	private GClass240 currentSchema;

	// Token: 0x04000755 RID: 1877
	private GClass91.GClass251 currentScope;

	// Token: 0x04000756 RID: 1878
	private GDelegate49 validationEventHandler;

	// Token: 0x04000757 RID: 1879
	private static readonly IList<GClass240> emptySchemas = new List<GClass240>();

	// Token: 0x020001E0 RID: 480
	[Serializable]
	public sealed class GClass250
	{
		// Token: 0x06000F3E RID: 3902 RVA: 0x000101AA File Offset: 0x0000E3AA
		internal bool HasEnumValues(GClass240 gclass240_0)
		{
			return gclass240_0.GetEnumValues() != null;
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x000101B5 File Offset: 0x0000E3B5
		internal bool HasUniqueItems(GClass240 gclass240_0)
		{
			return gclass240_0.GetUniqueItems();
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x000101AA File Offset: 0x0000E3AA
		internal bool Method1292(GClass240 gclass240_0)
		{
			return gclass240_0.GetEnumValues() != null;
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x000101BD File Offset: 0x0000E3BD
		internal bool IsNotSeen(bool bool_0)
		{
			return !bool_0;
		}

		// Token: 0x06000F42 RID: 3906 RVA: 0x000101C3 File Offset: 0x0000E3C3
		internal bool IsPropertyMissing(KeyValuePair<string, bool> keyValuePair_0)
		{
			return !keyValuePair_0.Value;
		}

		// Token: 0x06000F43 RID: 3907 RVA: 0x000101CF File Offset: 0x0000E3CF
		internal string GetPropertyName(KeyValuePair<string, bool> keyValuePair_0)
		{
			return keyValuePair_0.Key;
		}

		// Token: 0x04000758 RID: 1880
		public static readonly GClass91.GClass250 Instance = new GClass91.GClass250();

		// Token: 0x04000759 RID: 1881
		public static Func<GClass240, bool> func;

		// Token: 0x0400075A RID: 1882
		public static Func<GClass240, bool> func2;

		// Token: 0x0400075B RID: 1883
		public static Func<GClass240, bool> func3;

		// Token: 0x0400075C RID: 1884
		public static Func<bool, bool> func4;

		// Token: 0x0400075D RID: 1885
		public static Func<KeyValuePair<string, bool>, bool> func5;

		// Token: 0x0400075E RID: 1886
		public static Func<KeyValuePair<string, bool>, string> func6;
	}

	// Token: 0x020001E1 RID: 481
	public sealed class GClass251
	{
		// Token: 0x06000F46 RID: 3910 RVA: 0x00063B8C File Offset: 0x00061D8C
		public GClass251(GEnum49 genum49_0, IList<GClass240> ilist_0)
		{
			this.tokenType = genum49_0;
			this.schemas = ilist_0;
			this.requiredProperties = ilist_0.SelectMany(new Func<GClass240, IEnumerable<string>>(this.GetRequiredPropertyNames)).Distinct<string>().ToDictionary((string string_0) => string_0, new Func<string, bool>(GClass91.GClass251.GClass252.Instance.ReturnFalse));
			if (genum49_0 == GEnum49.Array && ilist_0.Any(new Func<GClass240, bool>(GClass91.GClass251.GClass252.Instance.HasUniqueItems)))
			{
				this.isUniqueArray = true;
				this.arrayTokens = new List<GClass495>();
			}
		}

		// Token: 0x06000F47 RID: 3911 RVA: 0x000101E4 File Offset: 0x0000E3E4
		public string GetCurrentPropertyName()
		{
			return this.currentPropertyName;
		}

		// Token: 0x06000F48 RID: 3912 RVA: 0x000101EC File Offset: 0x0000E3EC
		public void SetCurrentPropertyName(string string_0)
		{
			this.currentPropertyName = string_0;
		}

		// Token: 0x06000F49 RID: 3913 RVA: 0x000101F5 File Offset: 0x0000E3F5
		public int GetArrayItemCount()
		{
			return this.arrayItemCount;
		}

		// Token: 0x06000F4A RID: 3914 RVA: 0x000101FD File Offset: 0x0000E3FD
		public void SetArrayItemCount(int int_0)
		{
			this.arrayItemCount = int_0;
		}

		// Token: 0x06000F4B RID: 3915 RVA: 0x00010206 File Offset: 0x0000E406
		public bool IsUniqueArray()
		{
			return this.isUniqueArray;
		}

		// Token: 0x06000F4C RID: 3916 RVA: 0x0001020E File Offset: 0x0000E40E
		public IList<GClass495> GetArrayTokens()
		{
			return this.arrayTokens;
		}

		// Token: 0x06000F4D RID: 3917 RVA: 0x00010216 File Offset: 0x0000E416
		public GClass95 GetTokenWriter()
		{
			return this.tokenWriter;
		}

		// Token: 0x06000F4E RID: 3918 RVA: 0x0001021E File Offset: 0x0000E41E
		public void SetTokenWriter(GClass95 gclass95_0)
		{
			this.tokenWriter = gclass95_0;
		}

		// Token: 0x06000F4F RID: 3919 RVA: 0x00010227 File Offset: 0x0000E427
		public IList<GClass240> GetSchemas()
		{
			return this.schemas;
		}

		// Token: 0x06000F50 RID: 3920 RVA: 0x0001022F File Offset: 0x0000E42F
		public Dictionary<string, bool> GetRequiredProperties()
		{
			return this.requiredProperties;
		}

		// Token: 0x06000F51 RID: 3921 RVA: 0x00010237 File Offset: 0x0000E437
		public GEnum49 GetTokenType()
		{
			return this.tokenType;
		}

		// Token: 0x06000F52 RID: 3922 RVA: 0x00063C2C File Offset: 0x00061E2C
		private IEnumerable<string> GetRequiredPropertyNames(GClass240 gclass240_0)
		{
			if (((gclass240_0 != null) ? gclass240_0.GetProperties() : null) == null)
			{
				return Enumerable.Empty<string>();
			}
			return gclass240_0.GetProperties().Where(new Func<KeyValuePair<string, GClass240>, bool>(GClass91.GClass251.GClass252.Instance.IsRequiredProperty)).Select(delegate(KeyValuePair<string, GClass240> keyValuePair_0)
			{
				KeyValuePair<string, GClass240> keyValuePair = keyValuePair_0;
				return keyValuePair.Key;
			});
		}

		// Token: 0x0400075F RID: 1887
		private readonly GEnum49 tokenType;

		// Token: 0x04000760 RID: 1888
		private readonly IList<GClass240> schemas;

		// Token: 0x04000761 RID: 1889
		private readonly Dictionary<string, bool> requiredProperties;

		// Token: 0x04000762 RID: 1890
		private string currentPropertyName;

		// Token: 0x04000763 RID: 1891
		private int arrayItemCount;

		// Token: 0x04000764 RID: 1892
		private readonly bool isUniqueArray;

		// Token: 0x04000765 RID: 1893
		private readonly IList<GClass495> arrayTokens;

		// Token: 0x04000766 RID: 1894
		private GClass95 tokenWriter;

		// Token: 0x020001E2 RID: 482
		[Serializable]
		public sealed class GClass252
		{
			// Token: 0x06000F53 RID: 3923 RVA: 0x0000BCE6 File Offset: 0x00009EE6
			internal string Identity(string string_0)
			{
				return string_0;
			}

			// Token: 0x06000F54 RID: 3924 RVA: 0x000090C4 File Offset: 0x000072C4
			internal bool ReturnFalse(string string_0)
			{
				return false;
			}

			// Token: 0x06000F55 RID: 3925 RVA: 0x000101B5 File Offset: 0x0000E3B5
			internal bool HasUniqueItems(GClass240 gclass240_0)
			{
				return gclass240_0.GetUniqueItems();
			}

			// Token: 0x06000F56 RID: 3926 RVA: 0x0001023F File Offset: 0x0000E43F
			internal bool IsRequiredProperty(KeyValuePair<string, GClass240> keyValuePair_0)
			{
				return keyValuePair_0.Value.GetIsRequired();
			}

			// Token: 0x06000F57 RID: 3927 RVA: 0x0001024D File Offset: 0x0000E44D
			internal string GetPropertyName(KeyValuePair<string, GClass240> keyValuePair_0)
			{
				return keyValuePair_0.Key;
			}

			// Token: 0x04000767 RID: 1895
			public static readonly GClass91.GClass251.GClass252 Instance = new GClass91.GClass251.GClass252();

			// Token: 0x04000768 RID: 1896
			public static Func<string, string> func;

			// Token: 0x04000769 RID: 1897
			public static Func<string, bool> func2;

			// Token: 0x0400076A RID: 1898
			public static Func<GClass240, bool> func3;

			// Token: 0x0400076B RID: 1899
			public static Func<KeyValuePair<string, GClass240>, bool> func4;

			// Token: 0x0400076C RID: 1900
			public static Func<KeyValuePair<string, GClass240>, string> func5;
		}
	}
}
