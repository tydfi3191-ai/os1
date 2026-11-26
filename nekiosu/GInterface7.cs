using System;

// Token: 0x02000126 RID: 294
[GAttribute18(1)]
public interface GInterface7 : GInterface17
{
	// Token: 0x17000084 RID: 132
	// (get) Token: 0x06000A87 RID: 2695
	[GAttribute17(2)]
	GInterface14 RecoveredType15909193 { [GAttribute18(2)] get; }

	// Token: 0x06000A88 RID: 2696
	GInterface17 CreateComment([GAttribute17(2)] string string_0);

	// Token: 0x06000A89 RID: 2697
	GInterface17 CreateTextNode([GAttribute17(2)] string string_0);

	// Token: 0x06000A8A RID: 2698
	GInterface17 CreateCDataSection([GAttribute17(2)] string string_0);

	// Token: 0x06000A8B RID: 2699
	GInterface17 CreateWhitespace([GAttribute17(2)] string string_0);

	// Token: 0x06000A8C RID: 2700
	GInterface17 CreateSignificantWhitespace([GAttribute17(2)] string string_0);

	// Token: 0x06000A8D RID: 2701
	GInterface17 CreateXmlDeclaration(string string_0, [GAttribute17(2)] string string_1, [GAttribute17(2)] string string_2);

	// Token: 0x06000A8E RID: 2702
	[GAttribute18(2)]
	[return: GAttribute17(1)]
	GInterface17 CreateXmlDocumentType([GAttribute17(1)] string string_0, string string_1, string string_2, string string_3);

	// Token: 0x06000A8F RID: 2703
	GInterface17 CreateProcessingInstruction(string string_0, string string_1);

	// Token: 0x06000A90 RID: 2704
	GInterface14 Method116132(string string_0);

	// Token: 0x06000A91 RID: 2705
	GInterface14 Method116132(string string_0, string string_1);

	// Token: 0x06000A92 RID: 2706
	GInterface17 Method116152(string string_0, string string_1);

	// Token: 0x06000A93 RID: 2707
	GInterface17 Method116152(string string_0, string string_1, string string_2);
}
