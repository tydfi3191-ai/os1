using System;
using System.Collections.Generic;

// Token: 0x02000C37 RID: 3127
public interface GInterface60
{
	// Token: 0x06005461 RID: 21601
	void SetPosition(GStruct84 gstruct84_0);

	// Token: 0x06005462 RID: 21602
	GStruct84 GetPosition();

	// Token: 0x06005463 RID: 21603
	GEnum103? GetLeftButton();

	// Token: 0x06005464 RID: 21604
	GEnum103? GetRightButton();

	// Token: 0x06005465 RID: 21605
	GEnum103? GetMiddleButton();

	// Token: 0x06005466 RID: 21606
	GEnum103? GetBackButton();

	// Token: 0x06005467 RID: 21607
	GEnum103? GetForwardButton();

	// Token: 0x06005468 RID: 21608
	List<GStruct84> GetPositionHistory();
}
