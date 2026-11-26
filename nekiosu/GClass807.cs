using System;

// Token: 0x020005A9 RID: 1449
public abstract class GClass807
{
	// Token: 0x06002CFE RID: 11518 RVA: 0x001184D8 File Offset: 0x001166D8
	internal GClass807(GClass572 gclass572_1)
	{
		this.gclass572_0 = gclass572_1;
		this.gclass1095_0 = gclass572_1.gclass1095_0;
		this.gclass1405_0 = new GClass1405(true);
		this.gclass902_0 = gclass572_1.gclass902_0;
		this.gclass806_0 = null;
	}

	// Token: 0x06002CFF RID: 11519 RVA: 0x00022584 File Offset: 0x00020784
	internal virtual bool IsInputEnabled()
	{
		return this.bool_1;
	}

	// Token: 0x06002D00 RID: 11520 RVA: 0x0002258C File Offset: 0x0002078C
	internal virtual void SetInputEnabled(bool bool_2)
	{
		this.bool_1 = bool_2;
		this.gclass1405_0.bool_6 = bool_2;
	}

	// Token: 0x06002D01 RID: 11521 RVA: 0x000090C4 File Offset: 0x000072C4
	internal virtual bool HasGrid()
	{
		return false;
	}

	// Token: 0x06002D02 RID: 11522 RVA: 0x000225A1 File Offset: 0x000207A1
	internal virtual void Initialize()
	{
		if (this.HasGrid())
		{
			this.CreateGrid();
		}
		this.CreateInterface();
		this.InitializeState();
		this.gclass1405_0.method_22();
	}

	// Token: 0x06002D03 RID: 11523 RVA: 0x00006E54 File Offset: 0x00005054
	protected virtual void CreateInterface()
	{
	}

	// Token: 0x06002D04 RID: 11524 RVA: 0x000225C8 File Offset: 0x000207C8
	internal virtual void Draw()
	{
		if (this.gclass806_0 != null)
		{
			this.gclass806_0.method_4();
		}
		this.gclass1405_0.method_21();
	}

	// Token: 0x06002D05 RID: 11525
	internal abstract void Update();

	// Token: 0x06002D06 RID: 11526
	internal abstract void UpdateTimelineObjects();

	// Token: 0x06002D07 RID: 11527 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void DrawTimelineOverlay()
	{
	}

	// Token: 0x06002D08 RID: 11528 RVA: 0x000090C4 File Offset: 0x000072C4
	internal virtual bool HandleClick()
	{
		return false;
	}

	// Token: 0x06002D09 RID: 11529 RVA: 0x000090C4 File Offset: 0x000072C4
	internal virtual bool HandleRelease()
	{
		return false;
	}

	// Token: 0x06002D0A RID: 11530 RVA: 0x000090C4 File Offset: 0x000072C4
	internal virtual bool HandleDragStart()
	{
		return false;
	}

	// Token: 0x06002D0B RID: 11531 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void HandleDragEnd()
	{
	}

	// Token: 0x06002D0C RID: 11532 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void OnBeatmapLoaded()
	{
	}

	// Token: 0x06002D0D RID: 11533 RVA: 0x000090C4 File Offset: 0x000072C4
	internal virtual bool HandleKey(GEnum104 genum104_0, bool bool_2)
	{
		return false;
	}

	// Token: 0x06002D0E RID: 11534 RVA: 0x00118524 File Offset: 0x00116724
	internal virtual void Activate()
	{
		this.bool_0 = true;
		this.gclass1405_0.float_0 = 1f;
		if (this.gclass806_0 != null)
		{
			this.gclass806_0.bool_0 = true;
			GClass1187.editorControl_0.method_6(this.gclass806_0.method_0());
		}
	}

	// Token: 0x06002D0F RID: 11535 RVA: 0x000225E9 File Offset: 0x000207E9
	internal virtual void Deactivate()
	{
		this.bool_0 = false;
		this.gclass1405_0.float_0 = 0f;
		if (this.gclass806_0 != null)
		{
			this.gclass806_0.bool_0 = false;
		}
	}

	// Token: 0x06002D10 RID: 11536 RVA: 0x00022616 File Offset: 0x00020816
	internal void method_0(GEnum135 genum135_0, bool bool_2)
	{
		if (this.gclass806_0 != null)
		{
			this.gclass806_0.method_2(genum135_0, bool_2);
		}
	}

	// Token: 0x06002D11 RID: 11537 RVA: 0x0002262D File Offset: 0x0002082D
	internal virtual void CreateGrid()
	{
		this.gclass806_0 = new GClass806(this.gclass572_0, GClass1486.gclass1493_7);
	}

	// Token: 0x06002D12 RID: 11538 RVA: 0x00022645 File Offset: 0x00020845
	internal virtual void Dispose()
	{
		this.gclass1405_0.Dispose();
	}

	// Token: 0x06002D13 RID: 11539 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void DrawTimelineContent()
	{
	}

	// Token: 0x06002D14 RID: 11540 RVA: 0x000090C4 File Offset: 0x000072C4
	internal virtual bool IsEditingSliderPath()
	{
		return false;
	}

	// Token: 0x06002D15 RID: 11541 RVA: 0x00009E06 File Offset: 0x00008006
	internal virtual bool HandleEscape()
	{
		return true;
	}

	// Token: 0x06002D16 RID: 11542 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void SelectAll()
	{
	}

	// Token: 0x06002D17 RID: 11543 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void ClearSelection()
	{
	}

	// Token: 0x06002D18 RID: 11544 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void CopySelection()
	{
	}

	// Token: 0x06002D19 RID: 11545 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void Paste()
	{
	}

	// Token: 0x06002D1A RID: 11546 RVA: 0x000090C4 File Offset: 0x000072C4
	internal virtual bool HandleDoubleClick()
	{
		return false;
	}

	// Token: 0x06002D1B RID: 11547
	protected abstract void InitializeState();

	// Token: 0x06002D1C RID: 11548 RVA: 0x000090C4 File Offset: 0x000072C4
	internal virtual bool HandleWheelDown()
	{
		return false;
	}

	// Token: 0x06002D1D RID: 11549 RVA: 0x000090C4 File Offset: 0x000072C4
	internal virtual bool HandleWheelUp()
	{
		return false;
	}

	// Token: 0x06002D1E RID: 11550 RVA: 0x000090C4 File Offset: 0x000072C4
	internal virtual bool HandleAltWheelUp()
	{
		return false;
	}

	// Token: 0x06002D1F RID: 11551 RVA: 0x000090C4 File Offset: 0x000072C4
	internal virtual bool HandleAltWheelDown()
	{
		return false;
	}

	// Token: 0x04002121 RID: 8481
	internal bool bool_0;

	// Token: 0x04002122 RID: 8482
	private bool bool_1 = true;

	// Token: 0x04002123 RID: 8483
	internal GClass572 gclass572_0;

	// Token: 0x04002124 RID: 8484
	internal GClass1095 gclass1095_0;

	// Token: 0x04002125 RID: 8485
	internal GClass1405 gclass1405_0;

	// Token: 0x04002126 RID: 8486
	internal GClass902 gclass902_0;

	// Token: 0x04002127 RID: 8487
	internal GClass806 gclass806_0;
}
