using System;
using System.Collections.Generic;

// Token: 0x02000817 RID: 2071
[Attribute2]
public interface GInterface50 : IDisposable, GInterface61
{
	// Token: 0x06003C37 RID: 15415
	List<GStruct88> GetComboColours();

	// Token: 0x06003C38 RID: 15416
	void SetComboColours(List<GStruct88> list_0);

	// Token: 0x06003C39 RID: 15417
	GStruct88 GetFallbackColour();

	// Token: 0x06003C3A RID: 15418
	void SetFallbackColour(GStruct88 gstruct88_0);

	// Token: 0x06003C3B RID: 15419
	GStruct88 GetDefaultColour();

	// Token: 0x06003C3C RID: 15420
	void SetDefaultColour(GStruct88 gstruct88_0);

	// Token: 0x06003C3D RID: 15421
	GStruct88 GetBorderColour();

	// Token: 0x06003C3E RID: 15422
	void SetBorderColour(GStruct88 gstruct88_0);

	// Token: 0x06003C3F RID: 15423
	float GetBodyWidth();

	// Token: 0x06003C40 RID: 15424
	void SetBodyWidth(float float_0);

	// Token: 0x06003C41 RID: 15425
	void SetColours(List<GStruct88> list_0, GStruct88 gstruct88_0, GStruct88 gstruct88_1, GStruct88 gstruct88_2, float float_0);

	// Token: 0x06003C42 RID: 15426
	void DrawPath(List<GClass1612> list_0, GClass1612 gclass1612_0, float float_0, GStruct88 gstruct88_0, GStruct88 gstruct88_1);

	// Token: 0x06003C43 RID: 15427
	void DrawPath(List<GClass1612> list_0, GClass1612 gclass1612_0, float float_0, int int_0);

	// Token: 0x06003C44 RID: 15428
	void DrawPath(List<GClass1612> list_0, GClass1612 gclass1612_0, float float_0, int int_0, GStruct88 gstruct88_0);
}
