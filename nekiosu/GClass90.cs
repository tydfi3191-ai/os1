using System;
using System.Globalization;
using System.IO;

// Token: 0x0200010E RID: 270
[GAttribute18(1)]
[GAttribute17(0)]
public sealed class GClass90 : GClass86, GInterface5
{
	// Token: 0x060009AB RID: 2475 RVA: 0x0000C1AD File Offset: 0x0000A3AD
	[GAttribute18(2)]
	[GAttribute17(2)]
	public override object GetValue()
	{
		return this.jsonReader2.GetValue();
	}

	// Token: 0x060009AC RID: 2476 RVA: 0x0000C1BA File Offset: 0x0000A3BA
	[GAttribute18(2)]
	[GAttribute17(2)]
	public override Type GetValueType()
	{
		return this.jsonReader2.GetValueType();
	}

	// Token: 0x060009AD RID: 2477 RVA: 0x000573E4 File Offset: 0x000555E4
	public GClass90(GClass86 gclass86_0)
	{
		this.jsonReader2 = gclass86_0;
		this.stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		this.stringWriter.Write("Deserialized JSON: " + Environment.NewLine);
		this.jsonTextWriter = new GClass94(this.stringWriter);
		this.jsonTextWriter.SetFormatting((GEnum20)1);
	}

	// Token: 0x060009AE RID: 2478 RVA: 0x0000C1C7 File Offset: 0x0000A3C7
	public string Method1186()
	{
		return this.stringWriter.ToString();
	}

	// Token: 0x060009AF RID: 2479 RVA: 0x0000C1D4 File Offset: 0x0000A3D4
	public override bool Read()
	{
		bool result = this.jsonReader2.Read();
		this.Method1196();
		return result;
	}

	// Token: 0x060009B0 RID: 2480 RVA: 0x0000C1E7 File Offset: 0x0000A3E7
	public override int? ReadAsInt32()
	{
		int? result = this.jsonReader2.ReadAsInt32();
		this.Method1196();
		return result;
	}

	// Token: 0x060009B1 RID: 2481 RVA: 0x0000C1FA File Offset: 0x0000A3FA
	[GAttribute18(2)]
	public override string ReadAsString()
	{
		string result = this.jsonReader2.ReadAsString();
		this.Method1196();
		return result;
	}

	// Token: 0x060009B2 RID: 2482 RVA: 0x0000C20D File Offset: 0x0000A40D
	[GAttribute18(2)]
	public override byte[] ReadAsBytes()
	{
		byte[] result = this.jsonReader2.ReadAsBytes();
		this.Method1196();
		return result;
	}

	// Token: 0x060009B3 RID: 2483 RVA: 0x0000C220 File Offset: 0x0000A420
	public override decimal? ReadAsDecimal()
	{
		decimal? result = this.jsonReader2.ReadAsDecimal();
		this.Method1196();
		return result;
	}

	// Token: 0x060009B4 RID: 2484 RVA: 0x0000C233 File Offset: 0x0000A433
	public override double? ReadAsDouble()
	{
		double? result = this.jsonReader2.ReadAsDouble();
		this.Method1196();
		return result;
	}

	// Token: 0x060009B5 RID: 2485 RVA: 0x0000C246 File Offset: 0x0000A446
	public override bool? ReadAsBoolean()
	{
		bool? result = this.jsonReader2.ReadAsBoolean();
		this.Method1196();
		return result;
	}

	// Token: 0x060009B6 RID: 2486 RVA: 0x0000C259 File Offset: 0x0000A459
	public override DateTime? ReadAsDateTime()
	{
		DateTime? result = this.jsonReader2.ReadAsDateTime();
		this.Method1196();
		return result;
	}

	// Token: 0x060009B7 RID: 2487 RVA: 0x0000C26C File Offset: 0x0000A46C
	public override DateTimeOffset? ReadAsDateTimeOffset()
	{
		DateTimeOffset? result = this.jsonReader2.ReadAsDateTimeOffset();
		this.Method1196();
		return result;
	}

	// Token: 0x060009B8 RID: 2488 RVA: 0x0000C27F File Offset: 0x0000A47F
	public void Method1196()
	{
		this.jsonTextWriter.WriteToken(this.jsonReader2, false, false, true);
	}

	// Token: 0x060009B9 RID: 2489 RVA: 0x0000C295 File Offset: 0x0000A495
	public override int GetDepth()
	{
		return this.jsonReader2.GetDepth();
	}

	// Token: 0x060009BA RID: 2490 RVA: 0x0000C2A2 File Offset: 0x0000A4A2
	public string Method1198()
	{
		return this.jsonReader2.Path;
	}

	// Token: 0x060009BB RID: 2491 RVA: 0x0000C2AF File Offset: 0x0000A4AF
	public override char GetQuoteChar()
	{
		return this.jsonReader2.GetQuoteChar();
	}

	// Token: 0x060009BC RID: 2492 RVA: 0x0000C2BC File Offset: 0x0000A4BC
	protected internal override void SetQuoteChar(char char_0)
	{
		this.jsonReader2.SetQuoteChar(char_0);
	}

	// Token: 0x060009BD RID: 2493 RVA: 0x0000C2CA File Offset: 0x0000A4CA
	public override GEnum108 GetTokenType()
	{
		return this.jsonReader2.GetTokenType();
	}

	// Token: 0x060009BE RID: 2494 RVA: 0x0000C2D7 File Offset: 0x0000A4D7
	public override void Close()
	{
		this.jsonReader2.Close();
	}

	// Token: 0x060009BF RID: 2495 RVA: 0x00057448 File Offset: 0x00055648
	private bool Method1203()
	{
		GInterface5 ginterface = this.jsonReader2 as GInterface5;
		return ginterface != null && ginterface.HasLineInfo();
	}

	// Token: 0x060009C0 RID: 2496 RVA: 0x0000C2E4 File Offset: 0x0000A4E4
	bool GInterface5.HasLineInfo()
	{
		return this.Method1203();
	}

	// Token: 0x060009C1 RID: 2497 RVA: 0x0005746C File Offset: 0x0005566C
	private int Method1205()
	{
		GInterface5 ginterface = this.jsonReader2 as GInterface5;
		if (ginterface == null)
		{
			return 0;
		}
		return ginterface.GetLineNumber();
	}

	// Token: 0x060009C2 RID: 2498 RVA: 0x0000C2EC File Offset: 0x0000A4EC
	int GInterface5.GetLineNumber()
	{
		return this.Method1205();
	}

	// Token: 0x060009C3 RID: 2499 RVA: 0x00057490 File Offset: 0x00055690
	private int Method1207()
	{
		GInterface5 ginterface = this.jsonReader2 as GInterface5;
		if (ginterface == null)
		{
			return 0;
		}
		return ginterface.GetLinePosition();
	}

	// Token: 0x060009C4 RID: 2500 RVA: 0x0000C2F4 File Offset: 0x0000A4F4
	int GInterface5.GetLinePosition()
	{
		return this.Method1207();
	}

	// Token: 0x04000503 RID: 1283
	private readonly GClass86 jsonReader2;

	// Token: 0x04000504 RID: 1284
	private readonly GClass94 jsonTextWriter;

	// Token: 0x04000505 RID: 1285
	private readonly StringWriter stringWriter;
}
