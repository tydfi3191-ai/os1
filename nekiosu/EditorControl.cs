using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

// Token: 0x020005A2 RID: 1442
public sealed class EditorControl : UserControl
{
	// Token: 0x06002C6E RID: 11374 RVA: 0x00021BCE File Offset: 0x0001FDCE
	private void designToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.method_25(GEnum134.Design);
	}

	// Token: 0x06002C6F RID: 11375 RVA: 0x00021BDC File Offset: 0x0001FDDC
	private void timingToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.method_25(GEnum134.Timing);
	}

	// Token: 0x06002C70 RID: 11376 RVA: 0x00021BEA File Offset: 0x0001FDEA
	private void mostSparseToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.method_26(GEnum135.Large, true);
	}

	// Token: 0x06002C71 RID: 11377 RVA: 0x00021BFA File Offset: 0x0001FDFA
	private void gridSize2ToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.method_26(GEnum135.Medium, true);
	}

	// Token: 0x06002C72 RID: 11378 RVA: 0x00021C0A File Offset: 0x0001FE0A
	private void gridSize3ToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.method_26(GEnum135.Small, true);
	}

	// Token: 0x06002C73 RID: 11379 RVA: 0x00021C19 File Offset: 0x0001FE19
	private void beatSnappingToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.gclass808_0.method_29(GEnum139.GridSnap);
	}

	// Token: 0x06002C74 RID: 11380 RVA: 0x00021C2C File Offset: 0x0001FE2C
	private void halfBeatsToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.gclass808_0.method_23(2);
	}

	// Token: 0x06002C75 RID: 11381 RVA: 0x00021C3F File Offset: 0x0001FE3F
	private void tripletsToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.gclass808_0.method_23(3);
	}

	// Token: 0x06002C76 RID: 11382 RVA: 0x001130E8 File Offset: 0x001112E8
	internal void method_0(int int_0)
	{
		this.fullBeatsToolStripMenuItem.Checked = (int_0 == 1);
		this.halfBeatsToolStripMenuItem.Checked = (int_0 == 2);
		this.quarterBeatsToolStripMenuItem.Checked = (int_0 == 4);
		this.eighthBeatsToolStripMenuItem.Checked = (int_0 == 8);
		this.tripletsToolStripMenuItem.Checked = (int_0 == 3);
		this.doubleTripletsToolStripMenuItem.Checked = (int_0 == 6);
	}

	// Token: 0x06002C77 RID: 11383 RVA: 0x00113150 File Offset: 0x00111350
	private void enableLiveMappingModeToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.bool_5 = !this.gclass572_0.bool_5;
		this.enableLiveMappingModeToolStripMenuItem.Checked = this.gclass572_0.bool_5;
		GClass1233.smethod_1(this.gclass572_0.bool_5 ? GClass1311.smethod_0(GEnum116.EditorModeCompose_LiveMappingEnabled) : GClass1311.smethod_0(GEnum116.EditorModeCompose_LiveMappingDisabled), 3000, (GEnum197)0);
	}

	// Token: 0x06002C78 RID: 11384 RVA: 0x00021C52 File Offset: 0x0001FE52
	private void sampleImportToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.method_36();
	}

	// Token: 0x06002C79 RID: 11385 RVA: 0x00021C5F File Offset: 0x0001FE5F
	private void autoToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.gclass808_0.method_56();
	}

	// Token: 0x06002C7A RID: 11386 RVA: 0x00021C71 File Offset: 0x0001FE71
	internal EditorControl()
	{
		this.InitializeComponent();
		this.method_12();
	}

	// Token: 0x06002C7B RID: 11387 RVA: 0x00021C85 File Offset: 0x0001FE85
	internal void method_1()
	{
		this.method_10();
		base.Parent = null;
		base.Dispose();
	}

	// Token: 0x06002C7C RID: 11388 RVA: 0x001131BC File Offset: 0x001113BC
	internal void method_2()
	{
		GClass1051 gclass1051_ = this.gclass572_0.gclass1095_0.gclass1051_0;
		this.thisBeatmapsInformationPageToolStripMenuItem.Enabled = (gclass1051_.int_2 != 0);
		this.thisBeatmapsThreadToolStripMenuItem.Enabled = (gclass1051_.int_2 != 0);
		this.packageForDistributionToolStripMenuItem.Enabled = !gclass1051_.bool_10;
		this.openSongFolder.Enabled = (!gclass1051_.bool_10 || gclass1051_.method_51() != null);
		this.submitToolStripMenuItem.Enabled = !gclass1051_.bool_10;
		this.extractMapPackageToolStripMenuItem.Enabled = gclass1051_.bool_10;
		this.openosbInNotepadToolStripMenuItem.Enabled = gclass1051_.method_50(gclass1051_.method_65());
		this.togglePlaytestDimMenuItem.Checked = GClass1486.gclass1491_64;
		this.showVideoToolStripMenuItem.Checked = GClass1486.gclass1491_63;
		this.snakingSlidersToolStripMenuItem.Checked = GClass1486.gclass1491_66;
		this.hitAnimationsToolStripMenuItem.Checked = GClass1486.gclass1491_67;
		this.followPointsToolStripMenuItem.Checked = GClass1486.gclass1491_68;
		this.stackingToolStripMenuItem.Checked = GClass1486.gclass1491_69;
		if (gclass1051_.method_2() == GEnum149.OsuMania)
		{
			this.autoToolStripMenuItem.Visible = true;
			this.sampleImportToolStripMenuItem.Enabled = true;
		}
		else
		{
			this.sampleImportToolStripMenuItem.Enabled = false;
		}
		this.method_3();
		if (GClass808.dictionary_0 != null)
		{
			this.beatSnappingToolStripMenuItem.Checked = GClass808.dictionary_0[GEnum139.GridSnap];
		}
	}

	// Token: 0x06002C7D RID: 11389 RVA: 0x00006E54 File Offset: 0x00005054
	private void method_3()
	{
	}

	// Token: 0x06002C7E RID: 11390 RVA: 0x00021C9A File Offset: 0x0001FE9A
	private void menuStrip1_MenuDeactivate(object sender, EventArgs e)
	{
		GClass1187.smethod_65(false);
	}

	// Token: 0x06002C7F RID: 11391 RVA: 0x00021CA2 File Offset: 0x0001FEA2
	internal void method_4(GEnum134 genum134_0)
	{
		this.composeToolStripMenuItem.Checked = (genum134_0 == GEnum134.Compose);
		this.designToolStripMenuItem.Checked = (genum134_0 == GEnum134.Design);
		this.timingToolStripMenuItem.Checked = (genum134_0 == GEnum134.Timing);
	}

	// Token: 0x06002C80 RID: 11392 RVA: 0x00113344 File Offset: 0x00111544
	internal void method_5(double double_0)
	{
		this.audioRate25ToolStripMenuItem.Checked = (double_0 == 25.0);
		this.audioRate50ToolStripMenuItem.Checked = (double_0 == 50.0);
		this.audioRate75ToolStripMenuItem.Checked = (double_0 == 75.0);
		this.audioRate100ToolStripMenuItem.Checked = (double_0 == 100.0);
	}

	// Token: 0x06002C81 RID: 11393 RVA: 0x00021CD1 File Offset: 0x0001FED1
	internal void method_6(GEnum135 genum135_0)
	{
		this.mostSparseToolStripMenuItem.Checked = (genum135_0 == GEnum135.Large);
		this.gridSize2ToolStripMenuItem.Checked = (genum135_0 == GEnum135.Medium);
		this.gridSize3ToolStripMenuItem.Checked = (genum135_0 == GEnum135.Small);
		this.mostPreciseToolStripMenuItem.Checked = (genum135_0 == GEnum135.Tiny);
	}

	// Token: 0x06002C82 RID: 11394 RVA: 0x00021D11 File Offset: 0x0001FF11
	internal void method_7(bool bool_0)
	{
		this.beatSnappingToolStripMenuItem.Checked = bool_0;
	}

	// Token: 0x06002C83 RID: 11395 RVA: 0x00021D11 File Offset: 0x0001FF11
	internal void method_8(bool bool_0)
	{
		this.beatSnappingToolStripMenuItem.Checked = bool_0;
	}

	// Token: 0x06002C84 RID: 11396 RVA: 0x00021D1F File Offset: 0x0001FF1F
	internal void method_9(GClass572 gclass572_1)
	{
		this.gclass572_0 = gclass572_1;
	}

	// Token: 0x06002C85 RID: 11397 RVA: 0x00021D28 File Offset: 0x0001FF28
	internal void method_10()
	{
		this.gclass572_0 = null;
	}

	// Token: 0x06002C86 RID: 11398 RVA: 0x001133B0 File Offset: 0x001115B0
	private void method_11(GDelegate130 gdelegate130_0)
	{
		DialogResult dialogResult;
		if (this.gclass572_0.gclass902_0.bool_3)
		{
			dialogResult = MessageBox.Show(GClass1311.smethod_0(GEnum116.EditorControl_BeatmapMustBeSavedDialog), "osu!", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
			if (dialogResult == DialogResult.Cancel)
			{
				return;
			}
			if (dialogResult == DialogResult.Yes)
			{
				this.gclass572_0.method_60();
			}
		}
		else
		{
			dialogResult = DialogResult.Yes;
		}
		gdelegate130_0();
		this.gclass572_0.method_32(this.gclass572_0.gclass1095_0.gclass1051_0, dialogResult == DialogResult.No, true);
	}

	// Token: 0x06002C87 RID: 11399 RVA: 0x00113428 File Offset: 0x00111628
	private void method_12()
	{
		this.fileToolStripMenu.Text = GClass1311.smethod_0(GEnum116.General_File);
		this.editToolStripMenu.Text = GClass1311.smethod_0(GEnum116.SongSelection_Edit);
		this.viewToolStripMenu.Text = GClass1311.smethod_0(GEnum116.General_View);
		this.composeToolStripMenu.Text = GClass1311.smethod_0(GEnum116.Editor_Compose);
		this.designToolStripMenu.Text = GClass1311.smethod_0(GEnum116.Editor_Design);
		this.timingToolStripMenu.Text = GClass1311.smethod_0(GEnum116.Editor_Timing);
		this.webToolStripMenu.Text = GClass1311.smethod_0(GEnum116.General_Web);
		this.helpToolStripMenu.Text = GClass1311.smethod_0(GEnum116.General_Help);
		this.newToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_File_ClearAllNotes);
		this.openToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_File_OpenDifficulty);
		this.totalLoadToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_File_ForEditing);
		this.asReferenceToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_File_ForReference);
		this.saveToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.General_Save);
		this.saveAsToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_File_SaveAsNewDifficulty);
		this.loadSoftToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_File_RevertToSaved);
		this.loadToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_File_RevertToSavedFull);
		this.testBeatmapToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_File_TestBeatmap);
		this.openAiModToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_File_OpenAiMod);
		this.submitToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_File_UploadBeatmap);
		this.packageForDistributionToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_File_ExportPackage);
		this.extractMapPackageToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_File_ExtractMapPackage);
		this.importBMSToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_File_ImportFrom);
		this.bmsbmeToolStripMenuItem.Text = "bms/bme";
		this.openSongFolder.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_File_OpenSongFolder);
		this.openOsuInNotepad.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_File_OpenOsuInNotepad);
		this.openosbInNotepadToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_File_OpenOsbInNotepad);
		this.exitToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_File_Exit);
		this.menuItemUndo.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Edit_Undo);
		this.menuItemRedo.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Edit_Redo);
		this.cutToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Edit_Cut);
		this.copyToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Edit_Copy);
		this.pasteToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Edit_Paste);
		this.deleteToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.General_Delete);
		this.selectAllToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Edit_SelectAll);
		this.cloneToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Edit_Clone);
		this.reverseSelectionToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Edit_ReverseSelection);
		this.flipHorizontallyToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Edit_FlipHorizontally);
		this.flipVerticallyToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Edit_FlipVertically);
		this.rotateClockwiseToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Edit_Rotate90Clockwise);
		this.rotateAnticlockwiseToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Edit_Rotate90Anticlockwise);
		this.rotationByToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Edit_RotateBy);
		this.scaleByToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Edit_ScaleBy);
		this.resetSliderStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Edit_ResetSelectedObjectsSamples);
		this.resetAllSamplesToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Edit_ResetAllSamples);
		this.resetComboColoursToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Edit_ResetComboColours);
		this.resetBreaksToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Edit_ResetBreaks);
		this.nudgeBackwardToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Edit_NudgeBackward);
		this.nudgeOneMeasureRightToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Edit_NudgeForward);
		this.composeToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.Editor_Compose);
		this.designToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.Editor_Design);
		this.timingToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.Editor_Timing);
		this.songSetupToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_View_SongSetup);
		this.timingSetupToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_View_TimingSetup);
		this.volumeToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.Options_Audio_Volume);
		this.gridLevelToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_View_GridLevel);
		this.mostSparseToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_View_MostSparse);
		this.gridSize2ToolStripMenuItem.Text = "2";
		this.gridSize3ToolStripMenuItem.Text = "3";
		this.mostPreciseToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_View_MostPrecise);
		this.showVideoToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_View_ShowVideo);
		this.showSampleNameToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_View_ShowSampleName);
		this.snakingSlidersToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.Options_Editor_Snaking_Sliders);
		this.hitAnimationsToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.Options_Editor_Hit_Animations);
		this.followPointsToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.Options_Editor_Follow_Points);
		this.stackingToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.Options_Editor_Stacking);
		this.snapDivisorToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Compose_SnapDivisor);
		this.fullBeatsToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Compose_FullBeats);
		this.halfBeatsToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Compose_HalfBeats);
		this.quarterBeatsToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Compose_QuarterBeats);
		this.eighthBeatsToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Compose_EighthBeats);
		this.tripletsToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Compose_Triplets);
		this.doubleTripletsToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Compose_DoubleTriplets);
		this.audioRateToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Compose_AudioRate);
		this.audioRate25ToolStripMenuItem.Text = "25%";
		this.audioRate50ToolStripMenuItem.Text = "50%";
		this.audioRate75ToolStripMenuItem.Text = "75%";
		this.audioRate100ToolStripMenuItem.Text = "100%";
		this.beatSnappingToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Compose_GridSnapping);
		this.polygonStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Compose_CreatePolygonCircles);
		this.convertSliderToStreamToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Compose_ConvertSliderToStream);
		this.enableLiveMappingModeToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Compose_EnableLiveMappingMode);
		this.sampleImportToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Compose_SampleImport);
		this.autoToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Compose_AutoVolumeBalance);
		this.moveAllElementsInTimeToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Design_MoveAllElementsInTime);
		this.timingSignatureToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Timing_TimeSignature);
		this.signature44.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Timing_44Time);
		this.signature34.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Timing_34Time);
		this.metronomeClicksToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Timing_MetronomeClicks);
		this.addTimingToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Timing_AddTimingSection);
		this.addTimingPointToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Timing_AddInheritingSection);
		this.retimeCurrentPointToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Timing_ResetCurrentSection);
		this.deleteTimingPointToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Timing_DeleteTimingSection);
		this.snapAllNotesToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Timing_ResnapCurrentSection);
		this.bPMOffsetToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_View_TimingSetup);
		this.resnapAllNotesToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Timing_ResnapAllNotes);
		this.moveAllNotesToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Timing_MoveAllNotesInTime);
		this.recalculateSlidersToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Timing_RecalculateSliderLengths);
		this.resetAllTimingsToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Timing_DeleteAllTimingSections);
		this.setPreviewPointToCurrentPositionToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Timing_SetCurrentPositionAsPreviewPoint);
		this.thisBeatmapsInformationPageToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Web_ThisBeatmapsInformationPage);
		this.thisBeatmapsThreadToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Web_ThisBeatmapsThread);
		this.displayInlineHlpeToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Help_ShowInGameHelp);
		this.viewFAQToolStripMenuItem.Text = GClass1311.smethod_0(GEnum116.EditorMenuItem_Help_ViewFAQ);
	}

	// Token: 0x06002C88 RID: 11400 RVA: 0x00021D31 File Offset: 0x0001FF31
	protected override void Dispose(bool disposing)
	{
		this.gclass572_0 = null;
		GClass1187.editorControl_0 = null;
		if (disposing && this.icontainer_0 != null)
		{
			this.icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	// Token: 0x06002C89 RID: 11401 RVA: 0x00113C84 File Offset: 0x00111E84
	private void InitializeComponent()
	{
		this.menuStrip1 = new MenuStrip();
		this.fileToolStripMenu = new ToolStripMenuItem();
		this.newToolStripMenuItem = new ToolStripMenuItem();
		this.openToolStripMenuItem = new ToolStripMenuItem();
		this.totalLoadToolStripMenuItem = new ToolStripMenuItem();
		this.asReferenceToolStripMenuItem = new ToolStripMenuItem();
		this.saveToolStripMenuItem = new ToolStripMenuItem();
		this.saveAsToolStripMenuItem = new ToolStripMenuItem();
		this.toolStripSeparator15 = new ToolStripSeparator();
		this.loadSoftToolStripMenuItem = new ToolStripMenuItem();
		this.loadToolStripMenuItem = new ToolStripMenuItem();
		this.toolStripSeparator12 = new ToolStripSeparator();
		this.testBeatmapToolStripMenuItem = new ToolStripMenuItem();
		this.openAiModToolStripMenuItem = new ToolStripMenuItem();
		this.toolStripSeparator17 = new ToolStripSeparator();
		this.submitToolStripMenuItem = new ToolStripMenuItem();
		this.packageForDistributionToolStripMenuItem = new ToolStripMenuItem();
		this.extractMapPackageToolStripMenuItem = new ToolStripMenuItem();
		this.importBMSToolStripMenuItem = new ToolStripMenuItem();
		this.bmsbmeToolStripMenuItem = new ToolStripMenuItem();
		this.toolStripSeparator13 = new ToolStripSeparator();
		this.openSongFolder = new ToolStripMenuItem();
		this.openOsuInNotepad = new ToolStripMenuItem();
		this.openosbInNotepadToolStripMenuItem = new ToolStripMenuItem();
		this.toolStripSeparator11 = new ToolStripSeparator();
		this.exitToolStripMenuItem = new ToolStripMenuItem();
		this.editToolStripMenu = new ToolStripMenuItem();
		this.menuItemUndo = new ToolStripMenuItem();
		this.menuItemRedo = new ToolStripMenuItem();
		this.toolStripSeparator9 = new ToolStripSeparator();
		this.cutToolStripMenuItem = new ToolStripMenuItem();
		this.copyToolStripMenuItem = new ToolStripMenuItem();
		this.pasteToolStripMenuItem = new ToolStripMenuItem();
		this.deleteToolStripMenuItem = new ToolStripMenuItem();
		this.toolStripSeparator1 = new ToolStripSeparator();
		this.selectAllToolStripMenuItem = new ToolStripMenuItem();
		this.cloneToolStripMenuItem = new ToolStripMenuItem();
		this.toolStripSeparator3 = new ToolStripSeparator();
		this.reverseSelectionToolStripMenuItem = new ToolStripMenuItem();
		this.flipHorizontallyToolStripMenuItem = new ToolStripMenuItem();
		this.flipVerticallyToolStripMenuItem = new ToolStripMenuItem();
		this.rotateClockwiseToolStripMenuItem = new ToolStripMenuItem();
		this.rotateAnticlockwiseToolStripMenuItem = new ToolStripMenuItem();
		this.rotationByToolStripMenuItem = new ToolStripMenuItem();
		this.scaleByToolStripMenuItem = new ToolStripMenuItem();
		this.toolStripSeparator14 = new ToolStripSeparator();
		this.resetSliderStripMenuItem = new ToolStripMenuItem();
		this.resetAllSamplesToolStripMenuItem = new ToolStripMenuItem();
		this.resetComboColoursToolStripMenuItem = new ToolStripMenuItem();
		this.resetBreaksToolStripMenuItem = new ToolStripMenuItem();
		this.toolStripSeparator2 = new ToolStripSeparator();
		this.nudgeBackwardToolStripMenuItem = new ToolStripMenuItem();
		this.nudgeOneMeasureRightToolStripMenuItem = new ToolStripMenuItem();
		this.viewToolStripMenu = new ToolStripMenuItem();
		this.composeToolStripMenuItem = new ToolStripMenuItem();
		this.designToolStripMenuItem = new ToolStripMenuItem();
		this.timingToolStripMenuItem = new ToolStripMenuItem();
		this.toolStripSeparator4 = new ToolStripSeparator();
		this.songSetupToolStripMenuItem = new ToolStripMenuItem();
		this.timingSetupToolStripMenuItem = new ToolStripMenuItem();
		this.toolStripSeparator16 = new ToolStripSeparator();
		this.volumeToolStripMenuItem = new ToolStripMenuItem();
		this.gridLevelToolStripMenuItem = new ToolStripMenuItem();
		this.mostSparseToolStripMenuItem = new ToolStripMenuItem();
		this.gridSize2ToolStripMenuItem = new ToolStripMenuItem();
		this.gridSize3ToolStripMenuItem = new ToolStripMenuItem();
		this.mostPreciseToolStripMenuItem = new ToolStripMenuItem();
		this.showVideoToolStripMenuItem = new ToolStripMenuItem();
		this.togglePlaytestDimMenuItem = new ToolStripMenuItem();
		this.showSampleNameToolStripMenuItem = new ToolStripMenuItem();
		this.snakingSlidersToolStripMenuItem = new ToolStripMenuItem();
		this.hitAnimationsToolStripMenuItem = new ToolStripMenuItem();
		this.followPointsToolStripMenuItem = new ToolStripMenuItem();
		this.stackingToolStripMenuItem = new ToolStripMenuItem();
		this.composeToolStripMenu = new ToolStripMenuItem();
		this.snapDivisorToolStripMenuItem = new ToolStripMenuItem();
		this.fullBeatsToolStripMenuItem = new ToolStripMenuItem();
		this.halfBeatsToolStripMenuItem = new ToolStripMenuItem();
		this.quarterBeatsToolStripMenuItem = new ToolStripMenuItem();
		this.eighthBeatsToolStripMenuItem = new ToolStripMenuItem();
		this.tripletsToolStripMenuItem = new ToolStripMenuItem();
		this.doubleTripletsToolStripMenuItem = new ToolStripMenuItem();
		this.audioRateToolStripMenuItem = new ToolStripMenuItem();
		this.audioRate25ToolStripMenuItem = new ToolStripMenuItem();
		this.audioRate50ToolStripMenuItem = new ToolStripMenuItem();
		this.audioRate75ToolStripMenuItem = new ToolStripMenuItem();
		this.audioRate100ToolStripMenuItem = new ToolStripMenuItem();
		this.beatSnappingToolStripMenuItem = new ToolStripMenuItem();
		this.toolStripSeparator5 = new ToolStripSeparator();
		this.polygonStripMenuItem = new ToolStripMenuItem();
		this.convertSliderToStreamToolStripMenuItem = new ToolStripMenuItem();
		this.enableLiveMappingModeToolStripMenuItem = new ToolStripMenuItem();
		this.sampleImportToolStripMenuItem = new ToolStripMenuItem();
		this.autoToolStripMenuItem = new ToolStripMenuItem();
		this.designToolStripMenu = new ToolStripMenuItem();
		this.moveAllElementsInTimeToolStripMenuItem = new ToolStripMenuItem();
		this.timingToolStripMenu = new ToolStripMenuItem();
		this.timingSignatureToolStripMenuItem = new ToolStripMenuItem();
		this.signature44 = new ToolStripMenuItem();
		this.signature34 = new ToolStripMenuItem();
		this.metronomeClicksToolStripMenuItem = new ToolStripMenuItem();
		this.toolStripSeparator6 = new ToolStripSeparator();
		this.addTimingToolStripMenuItem = new ToolStripMenuItem();
		this.addTimingPointToolStripMenuItem = new ToolStripMenuItem();
		this.retimeCurrentPointToolStripMenuItem = new ToolStripMenuItem();
		this.deleteTimingPointToolStripMenuItem = new ToolStripMenuItem();
		this.snapAllNotesToolStripMenuItem = new ToolStripMenuItem();
		this.toolStripSeparator8 = new ToolStripSeparator();
		this.bPMOffsetToolStripMenuItem = new ToolStripMenuItem();
		this.toolStripSeparator7 = new ToolStripSeparator();
		this.resnapAllNotesToolStripMenuItem = new ToolStripMenuItem();
		this.moveAllNotesToolStripMenuItem = new ToolStripMenuItem();
		this.recalculateSlidersToolStripMenuItem = new ToolStripMenuItem();
		this.resetAllTimingsToolStripMenuItem = new ToolStripMenuItem();
		this.toolStripSeparator10 = new ToolStripSeparator();
		this.setPreviewPointToCurrentPositionToolStripMenuItem = new ToolStripMenuItem();
		this.webToolStripMenu = new ToolStripMenuItem();
		this.thisBeatmapsInformationPageToolStripMenuItem = new ToolStripMenuItem();
		this.thisBeatmapsThreadToolStripMenuItem = new ToolStripMenuItem();
		this.helpToolStripMenu = new ToolStripMenuItem();
		this.displayInlineHlpeToolStripMenuItem = new ToolStripMenuItem();
		this.viewFAQToolStripMenuItem = new ToolStripMenuItem();
		this.menuStrip1.SuspendLayout();
		base.SuspendLayout();
		this.menuStrip1.Items.AddRange(new ToolStripItem[]
		{
			this.fileToolStripMenu,
			this.editToolStripMenu,
			this.viewToolStripMenu,
			this.composeToolStripMenu,
			this.designToolStripMenu,
			this.timingToolStripMenu,
			this.helpToolStripMenu
		});
		this.menuStrip1.Location = new Point(0, 0);
		this.menuStrip1.Name = "menuStrip1";
		this.menuStrip1.Size = new Size(800, 24);
		this.menuStrip1.TabIndex = 0;
		this.menuStrip1.Text = "menuStrip1";
		this.menuStrip1.MenuActivate += delegate(object sender, EventArgs e)
		{
			GClass1187.smethod_65(true);
			this.enableLiveMappingModeToolStripMenuItem.Checked = this.gclass572_0.bool_5;
		};
		this.menuStrip1.MenuDeactivate += this.menuStrip1_MenuDeactivate;
		this.fileToolStripMenu.DropDownItems.AddRange(new ToolStripItem[]
		{
			this.newToolStripMenuItem,
			this.openToolStripMenuItem,
			this.saveToolStripMenuItem,
			this.saveAsToolStripMenuItem,
			this.toolStripSeparator15,
			this.loadSoftToolStripMenuItem,
			this.loadToolStripMenuItem,
			this.toolStripSeparator12,
			this.testBeatmapToolStripMenuItem,
			this.openAiModToolStripMenuItem,
			this.toolStripSeparator17,
			this.packageForDistributionToolStripMenuItem,
			this.extractMapPackageToolStripMenuItem,
			this.importBMSToolStripMenuItem,
			this.toolStripSeparator13,
			this.openSongFolder,
			this.openOsuInNotepad,
			this.openosbInNotepadToolStripMenuItem,
			this.toolStripSeparator11,
			this.exitToolStripMenuItem
		});
		this.fileToolStripMenu.Name = "fileToolStripMenu";
		this.fileToolStripMenu.Size = new Size(37, 20);
		this.fileToolStripMenu.Text = "&File";
		this.fileToolStripMenu.DropDownOpening += this.fileToolStripMenu_DropDownOpening;
		this.newToolStripMenuItem.Name = "newToolStripMenuItem";
		this.newToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+N";
		this.newToolStripMenuItem.Size = new Size(257, 22);
		this.newToolStripMenuItem.Text = "Clear All &Notes";
		this.newToolStripMenuItem.Click += delegate(object sender, EventArgs e)
		{
			this.gclass572_0.method_23();
		};
		this.openToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[]
		{
			this.totalLoadToolStripMenuItem,
			this.asReferenceToolStripMenuItem
		});
		this.openToolStripMenuItem.Name = "openToolStripMenuItem";
		this.openToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+O";
		this.openToolStripMenuItem.Size = new Size(257, 22);
		this.openToolStripMenuItem.Text = "&Open Difficulty...";
		this.openToolStripMenuItem.Click += this.openToolStripMenuItem_Click;
		this.totalLoadToolStripMenuItem.Name = "totalLoadToolStripMenuItem";
		this.totalLoadToolStripMenuItem.Size = new Size(146, 22);
		this.totalLoadToolStripMenuItem.Text = "For Editing";
		this.totalLoadToolStripMenuItem.Click += this.totalLoadToolStripMenuItem_Click;
		this.asReferenceToolStripMenuItem.Enabled = false;
		this.asReferenceToolStripMenuItem.Name = "asReferenceToolStripMenuItem";
		this.asReferenceToolStripMenuItem.Size = new Size(146, 22);
		this.asReferenceToolStripMenuItem.Text = "For Reference";
		this.asReferenceToolStripMenuItem.Click += this.asReferenceToolStripMenuItem_Click;
		this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
		this.saveToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+S";
		this.saveToolStripMenuItem.Size = new Size(257, 22);
		this.saveToolStripMenuItem.Text = "&Save";
		this.saveToolStripMenuItem.Click += this.saveToolStripMenuItem_Click;
		this.saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
		this.saveAsToolStripMenuItem.Size = new Size(257, 22);
		this.saveAsToolStripMenuItem.Text = "Save &as New Difficulty...";
		this.saveAsToolStripMenuItem.Click += delegate(object sender, EventArgs e)
		{
			this.gclass572_0.method_64();
		};
		this.toolStripSeparator15.Name = "toolStripSeparator15";
		this.toolStripSeparator15.Size = new Size(254, 6);
		this.loadSoftToolStripMenuItem.Name = "loadSoftToolStripMenuItem";
		this.loadSoftToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+L";
		this.loadSoftToolStripMenuItem.Size = new Size(257, 22);
		this.loadSoftToolStripMenuItem.Text = "&Revert to Saved";
		this.loadSoftToolStripMenuItem.Click += delegate(object sender, EventArgs e)
		{
			this.gclass572_0.method_32(this.gclass572_0.gclass1095_0.gclass1051_0, true, false);
		};
		this.loadToolStripMenuItem.Name = "loadToolStripMenuItem";
		this.loadToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+Shift+L";
		this.loadToolStripMenuItem.Size = new Size(257, 22);
		this.loadToolStripMenuItem.Text = "Revert to Saved (Full)";
		this.loadToolStripMenuItem.Click += this.loadToolStripMenuItem_Click;
		this.toolStripSeparator12.Name = "toolStripSeparator12";
		this.toolStripSeparator12.Size = new Size(254, 6);
		this.testBeatmapToolStripMenuItem.Name = "testBeatmapToolStripMenuItem";
		this.testBeatmapToolStripMenuItem.ShortcutKeyDisplayString = "F5";
		this.testBeatmapToolStripMenuItem.Size = new Size(257, 22);
		this.testBeatmapToolStripMenuItem.Text = "&Test Beatmap";
		this.testBeatmapToolStripMenuItem.Click += delegate(object sender, EventArgs e)
		{
			this.gclass572_0.method_83();
		};
		this.openAiModToolStripMenuItem.Name = "openAiModToolStripMenuItem";
		this.openAiModToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+Shift+A";
		this.openAiModToolStripMenuItem.Size = new Size(257, 22);
		this.openAiModToolStripMenuItem.Text = "Open Ai&Mod";
		this.openAiModToolStripMenuItem.Click += this.openAiModToolStripMenuItem_Click;
		this.toolStripSeparator17.Name = "toolStripSeparator17";
		this.toolStripSeparator17.Size = new Size(254, 6);
		this.submitToolStripMenuItem.Name = "submitToolStripMenuItem";
		this.submitToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+Shift+U";
		this.submitToolStripMenuItem.Size = new Size(257, 22);
		this.submitToolStripMenuItem.Text = "&Upload Beatmap...";
		this.packageForDistributionToolStripMenuItem.Name = "packageForDistributionToolStripMenuItem";
		this.packageForDistributionToolStripMenuItem.Size = new Size(257, 22);
		this.packageForDistributionToolStripMenuItem.Text = "&Export Package...";
		this.packageForDistributionToolStripMenuItem.Click += this.packageForDistributionToolStripMenuItem_Click;
		this.extractMapPackageToolStripMenuItem.Name = "extractMapPackageToolStripMenuItem";
		this.extractMapPackageToolStripMenuItem.Size = new Size(257, 22);
		this.extractMapPackageToolStripMenuItem.Text = "Extract Map Package";
		this.extractMapPackageToolStripMenuItem.Click += delegate(object sender, EventArgs e)
		{
			GClass1051 gclass1051_ = this.gclass572_0.gclass1095_0.gclass1051_0;
			if (!gclass1051_.bool_10)
			{
				MessageBox.Show(GClass1311.smethod_0(GEnum116.EditorControl_BeatmapAlreadyExtracted));
				return;
			}
			if (!gclass1051_.method_69())
			{
				MessageBox.Show(GClass1311.smethod_0(GEnum116.EditorControl_BeatmapProtectedFromExtraction));
				return;
			}
			if (gclass1051_.method_60((GClass1051.GEnum214)0, false))
			{
				try
				{
					Class119.smethod_3(gclass1051_.method_51());
					return;
				}
				catch
				{
					return;
				}
			}
			MessageBox.Show(GClass1311.smethod_0(GEnum116.EditorControl_ExtractionFailed));
		};
		this.importBMSToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[]
		{
			this.bmsbmeToolStripMenuItem
		});
		this.importBMSToolStripMenuItem.Name = "importBMSToolStripMenuItem";
		this.importBMSToolStripMenuItem.Size = new Size(257, 22);
		this.importBMSToolStripMenuItem.Text = "Import from...";
		this.bmsbmeToolStripMenuItem.Name = "bmsbmeToolStripMenuItem";
		this.bmsbmeToolStripMenuItem.Size = new Size(126, 22);
		this.bmsbmeToolStripMenuItem.Text = "bms/bme";
		this.bmsbmeToolStripMenuItem.Click += this.bmsbmeToolStripMenuItem_Click;
		this.toolStripSeparator13.Name = "toolStripSeparator13";
		this.toolStripSeparator13.Size = new Size(254, 6);
		this.openSongFolder.Name = "openSongFolder";
		this.openSongFolder.Size = new Size(257, 22);
		this.openSongFolder.Text = "Open Song Fold&er";
		this.openSongFolder.Click += delegate(object sender, EventArgs e)
		{
			GClass1051 gclass1051_ = this.gclass572_0.gclass1095_0.gclass1051_0;
			GClass1187.smethod_51(gclass1051_.bool_10 ? gclass1051_.method_51() : gclass1051_.method_42());
		};
		this.openOsuInNotepad.Name = "openOsuInNotepad";
		this.openOsuInNotepad.Size = new Size(257, 22);
		this.openOsuInNotepad.Text = "Open .osu in Notepad";
		this.openOsuInNotepad.Click += this.openOsuInNotepad_Click;
		this.openosbInNotepadToolStripMenuItem.Name = "openosbInNotepadToolStripMenuItem";
		this.openosbInNotepadToolStripMenuItem.Size = new Size(257, 22);
		this.openosbInNotepadToolStripMenuItem.Text = "Open .osb in Notepad";
		this.openosbInNotepadToolStripMenuItem.Click += this.openosbInNotepadToolStripMenuItem_Click;
		this.toolStripSeparator11.Name = "toolStripSeparator11";
		this.toolStripSeparator11.Size = new Size(254, 6);
		this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
		this.exitToolStripMenuItem.ShortcutKeyDisplayString = "Esc";
		this.exitToolStripMenuItem.Size = new Size(257, 22);
		this.exitToolStripMenuItem.Text = "E&xit...";
		this.exitToolStripMenuItem.Click += this.exitToolStripMenuItem_Click;
		this.editToolStripMenu.DropDownItems.AddRange(new ToolStripItem[]
		{
			this.menuItemUndo,
			this.menuItemRedo,
			this.toolStripSeparator9,
			this.cutToolStripMenuItem,
			this.copyToolStripMenuItem,
			this.pasteToolStripMenuItem,
			this.deleteToolStripMenuItem,
			this.toolStripSeparator1,
			this.selectAllToolStripMenuItem,
			this.cloneToolStripMenuItem,
			this.toolStripSeparator3,
			this.reverseSelectionToolStripMenuItem,
			this.flipHorizontallyToolStripMenuItem,
			this.flipVerticallyToolStripMenuItem,
			this.rotateClockwiseToolStripMenuItem,
			this.rotateAnticlockwiseToolStripMenuItem,
			this.rotationByToolStripMenuItem,
			this.scaleByToolStripMenuItem,
			this.toolStripSeparator14,
			this.resetSliderStripMenuItem,
			this.resetAllSamplesToolStripMenuItem,
			this.resetComboColoursToolStripMenuItem,
			this.resetBreaksToolStripMenuItem,
			this.toolStripSeparator2,
			this.nudgeBackwardToolStripMenuItem,
			this.nudgeOneMeasureRightToolStripMenuItem
		});
		this.editToolStripMenu.Name = "editToolStripMenu";
		this.editToolStripMenu.Size = new Size(39, 20);
		this.editToolStripMenu.Text = "&Edit";
		this.editToolStripMenu.DropDownOpening += delegate(object sender, EventArgs e)
		{
			bool flag;
			if (this.gclass572_0.gclass808_0.list_1.Count != 0)
			{
				if (this.gclass572_0.genum134_0 == GEnum134.Compose)
				{
					flag = true;
					goto IL_2B;
				}
			}
			flag = false;
			IL_2B:
			bool flag2 = flag;
			this.reverseSelectionToolStripMenuItem.Enabled = flag2;
			this.flipHorizontallyToolStripMenuItem.Enabled = flag2;
			this.flipVerticallyToolStripMenuItem.Enabled = flag2;
			this.rotateClockwiseToolStripMenuItem.Enabled = flag2;
			this.rotateAnticlockwiseToolStripMenuItem.Enabled = flag2;
			this.rotationByToolStripMenuItem.Enabled = flag2;
			this.scaleByToolStripMenuItem.Enabled = flag2;
			if (flag2)
			{
				flag2 = (this.gclass572_0.genum134_0 == GEnum134.Compose);
			}
			this.cloneToolStripMenuItem.Enabled = flag2;
			this.nudgeBackwardToolStripMenuItem.Enabled = flag2;
			this.nudgeOneMeasureRightToolStripMenuItem.Enabled = flag2;
		};
		this.menuItemUndo.Enabled = false;
		this.menuItemUndo.Name = "menuItemUndo";
		this.menuItemUndo.ShortcutKeyDisplayString = "Ctrl+Z";
		this.menuItemUndo.Size = new Size(246, 22);
		this.menuItemUndo.Text = "Undo";
		this.menuItemUndo.Click += this.menuItemUndo_Click;
		this.menuItemRedo.Enabled = false;
		this.menuItemRedo.Name = "menuItemRedo";
		this.menuItemRedo.ShortcutKeyDisplayString = "Ctrl+Y";
		this.menuItemRedo.Size = new Size(246, 22);
		this.menuItemRedo.Text = "Redo";
		this.menuItemRedo.Click += delegate(object sender, EventArgs e)
		{
			this.gclass572_0.gclass902_0.Redo();
		};
		this.toolStripSeparator9.Name = "toolStripSeparator9";
		this.toolStripSeparator9.Size = new Size(243, 6);
		this.cutToolStripMenuItem.Name = "cutToolStripMenuItem";
		this.cutToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+X";
		this.cutToolStripMenuItem.Size = new Size(246, 22);
		this.cutToolStripMenuItem.Text = "Cu&t";
		this.cutToolStripMenuItem.Click += this.cutToolStripMenuItem_Click;
		this.copyToolStripMenuItem.Name = "copyToolStripMenuItem";
		this.copyToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+C";
		this.copyToolStripMenuItem.Size = new Size(246, 22);
		this.copyToolStripMenuItem.Text = "&Copy";
		this.copyToolStripMenuItem.Click += this.copyToolStripMenuItem_Click;
		this.pasteToolStripMenuItem.Name = "pasteToolStripMenuItem";
		this.pasteToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+V";
		this.pasteToolStripMenuItem.Size = new Size(246, 22);
		this.pasteToolStripMenuItem.Text = "&Paste";
		this.pasteToolStripMenuItem.Click += delegate(object sender, EventArgs e)
		{
			this.gclass572_0.Paste();
		};
		this.deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
		this.deleteToolStripMenuItem.ShortcutKeyDisplayString = "Del";
		this.deleteToolStripMenuItem.Size = new Size(246, 22);
		this.deleteToolStripMenuItem.Text = "&Delete";
		this.deleteToolStripMenuItem.Click += this.deleteToolStripMenuItem_Click;
		this.toolStripSeparator1.Name = "toolStripSeparator1";
		this.toolStripSeparator1.Size = new Size(243, 6);
		this.selectAllToolStripMenuItem.Name = "selectAllToolStripMenuItem";
		this.selectAllToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+A";
		this.selectAllToolStripMenuItem.Size = new Size(246, 22);
		this.selectAllToolStripMenuItem.Text = "Select &All";
		this.selectAllToolStripMenuItem.Click += this.selectAllToolStripMenuItem_Click;
		this.cloneToolStripMenuItem.Name = "cloneToolStripMenuItem";
		this.cloneToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+D";
		this.cloneToolStripMenuItem.Size = new Size(246, 22);
		this.cloneToolStripMenuItem.Text = "C&lone";
		this.cloneToolStripMenuItem.Click += this.cloneToolStripMenuItem_Click;
		this.toolStripSeparator3.Name = "toolStripSeparator3";
		this.toolStripSeparator3.Size = new Size(243, 6);
		this.reverseSelectionToolStripMenuItem.Name = "reverseSelectionToolStripMenuItem";
		this.reverseSelectionToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+G";
		this.reverseSelectionToolStripMenuItem.Size = new Size(246, 22);
		this.reverseSelectionToolStripMenuItem.Text = "&Reverse Selection";
		this.reverseSelectionToolStripMenuItem.Click += delegate(object sender, EventArgs e)
		{
			this.gclass572_0.gclass808_0.method_74();
		};
		this.flipHorizontallyToolStripMenuItem.Name = "flipHorizontallyToolStripMenuItem";
		this.flipHorizontallyToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+H";
		this.flipHorizontallyToolStripMenuItem.Size = new Size(246, 22);
		this.flipHorizontallyToolStripMenuItem.Text = "Flip &Horizontally";
		this.flipHorizontallyToolStripMenuItem.Click += this.flipHorizontallyToolStripMenuItem_Click;
		this.flipVerticallyToolStripMenuItem.Name = "flipVerticallyToolStripMenuItem";
		this.flipVerticallyToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+J";
		this.flipVerticallyToolStripMenuItem.Size = new Size(246, 22);
		this.flipVerticallyToolStripMenuItem.Text = "Flip &Vertically";
		this.flipVerticallyToolStripMenuItem.Click += delegate(object sender, EventArgs e)
		{
			this.gclass572_0.gclass808_0.FlipVertically();
		};
		this.rotateClockwiseToolStripMenuItem.Name = "rotateClockwiseToolStripMenuItem";
		this.rotateClockwiseToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+>";
		this.rotateClockwiseToolStripMenuItem.Size = new Size(246, 22);
		this.rotateClockwiseToolStripMenuItem.Text = "Rotate 90° Cl&ockwise";
		this.rotateClockwiseToolStripMenuItem.Click += this.rotateClockwiseToolStripMenuItem_Click;
		this.rotateAnticlockwiseToolStripMenuItem.Name = "rotateAnticlockwiseToolStripMenuItem";
		this.rotateAnticlockwiseToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+<";
		this.rotateAnticlockwiseToolStripMenuItem.Size = new Size(246, 22);
		this.rotateAnticlockwiseToolStripMenuItem.Text = "Rotate 90° Antic&lockwise";
		this.rotateAnticlockwiseToolStripMenuItem.Click += this.rotateAnticlockwiseToolStripMenuItem_Click;
		this.rotationByToolStripMenuItem.Name = "rotationByToolStripMenuItem";
		this.rotationByToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+Shift+R";
		this.rotationByToolStripMenuItem.Size = new Size(246, 22);
		this.rotationByToolStripMenuItem.Text = "Rotate by...";
		this.rotationByToolStripMenuItem.Click += this.rotationByToolStripMenuItem_Click;
		this.scaleByToolStripMenuItem.Name = "scaleByToolStripMenuItem";
		this.scaleByToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+Shift+S";
		this.scaleByToolStripMenuItem.Size = new Size(246, 22);
		this.scaleByToolStripMenuItem.Text = "Scale by...";
		this.scaleByToolStripMenuItem.Click += delegate(object sender, EventArgs e)
		{
			this.gclass572_0.method_39();
		};
		this.toolStripSeparator14.Name = "toolStripSeparator14";
		this.toolStripSeparator14.Size = new Size(243, 6);
		this.resetSliderStripMenuItem.Name = "resetSliderStripMenuItem";
		this.resetSliderStripMenuItem.ShortcutKeyDisplayString = string.Empty;
		this.resetSliderStripMenuItem.Size = new Size(246, 22);
		this.resetSliderStripMenuItem.Text = "Reset selected objects' samples";
		this.resetSliderStripMenuItem.Click += delegate(object sender, EventArgs e)
		{
			this.gclass572_0.gclass808_0.method_40();
		};
		this.resetAllSamplesToolStripMenuItem.ForeColor = Color.Red;
		this.resetAllSamplesToolStripMenuItem.Name = "resetAllSamplesToolStripMenuItem";
		this.resetAllSamplesToolStripMenuItem.Size = new Size(246, 22);
		this.resetAllSamplesToolStripMenuItem.Text = "Reset all samples";
		this.resetAllSamplesToolStripMenuItem.Click += this.resetAllSamplesToolStripMenuItem_Click;
		this.resetComboColoursToolStripMenuItem.ForeColor = Color.Red;
		this.resetComboColoursToolStripMenuItem.Name = "resetComboColoursToolStripMenuItem";
		this.resetComboColoursToolStripMenuItem.Size = new Size(246, 22);
		this.resetComboColoursToolStripMenuItem.Text = "Reset combo colours";
		this.resetComboColoursToolStripMenuItem.Click += this.resetComboColoursToolStripMenuItem_Click;
		this.resetBreaksToolStripMenuItem.ForeColor = Color.Red;
		this.resetBreaksToolStripMenuItem.Name = "resetBreaksToolStripMenuItem";
		this.resetBreaksToolStripMenuItem.Size = new Size(246, 22);
		this.resetBreaksToolStripMenuItem.Text = "Reset breaks";
		this.resetBreaksToolStripMenuItem.Click += delegate(object sender, EventArgs e)
		{
			List<GClass634> list = this.gclass572_0.gclass635_0.list_0.FindAll((GClass634 gclass634_0) => gclass634_0.bool_3 || gclass634_0.bool_4);
			if (list.Count > 0)
			{
				this.gclass572_0.gclass902_0.method_18((GEnum142)2, null);
				this.gclass572_0.gclass902_0.method_12((GEnum141)0, (GEnum140)2304);
				this.gclass572_0.gclass902_0.method_23<GClass634>(list, false);
				foreach (GClass634 gclass in list)
				{
					gclass.bool_3 = false;
					gclass.bool_4 = false;
				}
				this.gclass572_0.method_1(true);
				this.gclass572_0.method_16(true, false, false, true);
			}
		};
		this.toolStripSeparator2.Name = "toolStripSeparator2";
		this.toolStripSeparator2.Size = new Size(243, 6);
		this.nudgeBackwardToolStripMenuItem.Name = "nudgeBackwardToolStripMenuItem";
		this.nudgeBackwardToolStripMenuItem.ShortcutKeyDisplayString = "J";
		this.nudgeBackwardToolStripMenuItem.Size = new Size(246, 22);
		this.nudgeBackwardToolStripMenuItem.Text = "Nudge &Backward";
		this.nudgeBackwardToolStripMenuItem.Click += this.nudgeBackwardToolStripMenuItem_Click;
		this.nudgeOneMeasureRightToolStripMenuItem.Name = "nudgeOneMeasureRightToolStripMenuItem";
		this.nudgeOneMeasureRightToolStripMenuItem.ShortcutKeyDisplayString = "K";
		this.nudgeOneMeasureRightToolStripMenuItem.Size = new Size(246, 22);
		this.nudgeOneMeasureRightToolStripMenuItem.Text = "Nudge &Forward";
		this.nudgeOneMeasureRightToolStripMenuItem.Click += this.nudgeOneMeasureRightToolStripMenuItem_Click;
		this.viewToolStripMenu.DropDownItems.AddRange(new ToolStripItem[]
		{
			this.composeToolStripMenuItem,
			this.designToolStripMenuItem,
			this.timingToolStripMenuItem,
			this.toolStripSeparator4,
			this.songSetupToolStripMenuItem,
			this.timingSetupToolStripMenuItem,
			this.toolStripSeparator16,
			this.volumeToolStripMenuItem,
			this.gridLevelToolStripMenuItem,
			this.showVideoToolStripMenuItem,
			this.togglePlaytestDimMenuItem,
			this.showSampleNameToolStripMenuItem,
			this.snakingSlidersToolStripMenuItem,
			this.hitAnimationsToolStripMenuItem,
			this.followPointsToolStripMenuItem,
			this.stackingToolStripMenuItem
		});
		this.viewToolStripMenu.Name = "viewToolStripMenu";
		this.viewToolStripMenu.Size = new Size(44, 20);
		this.viewToolStripMenu.Text = "&View";
		this.viewToolStripMenu.DropDownOpening += this.viewToolStripMenu_DropDownOpening;
		this.composeToolStripMenuItem.Checked = true;
		this.composeToolStripMenuItem.CheckState = CheckState.Checked;
		this.composeToolStripMenuItem.Name = "composeToolStripMenuItem";
		this.composeToolStripMenuItem.ShortcutKeyDisplayString = "F1";
		this.composeToolStripMenuItem.Size = new Size(180, 22);
		this.composeToolStripMenuItem.Text = "&Compose";
		this.composeToolStripMenuItem.Click += delegate(object sender, EventArgs e)
		{
			this.gclass572_0.method_25(GEnum134.Compose);
		};
		this.designToolStripMenuItem.Name = "designToolStripMenuItem";
		this.designToolStripMenuItem.ShortcutKeyDisplayString = "F2";
		this.designToolStripMenuItem.Size = new Size(180, 22);
		this.designToolStripMenuItem.Text = "&Design";
		this.designToolStripMenuItem.Click += this.designToolStripMenuItem_Click;
		this.timingToolStripMenuItem.Name = "timingToolStripMenuItem";
		this.timingToolStripMenuItem.ShortcutKeyDisplayString = "F3";
		this.timingToolStripMenuItem.Size = new Size(180, 22);
		this.timingToolStripMenuItem.Text = "&Timing";
		this.timingToolStripMenuItem.Click += this.timingToolStripMenuItem_Click;
		this.toolStripSeparator4.Name = "toolStripSeparator4";
		this.toolStripSeparator4.Size = new Size(177, 6);
		this.songSetupToolStripMenuItem.Name = "songSetupToolStripMenuItem";
		this.songSetupToolStripMenuItem.ShortcutKeyDisplayString = "F4";
		this.songSetupToolStripMenuItem.Size = new Size(180, 22);
		this.songSetupToolStripMenuItem.Text = "Song &Setup...";
		this.songSetupToolStripMenuItem.Click += this.songSetupToolStripMenuItem_Click;
		this.timingSetupToolStripMenuItem.Name = "timingSetupToolStripMenuItem";
		this.timingSetupToolStripMenuItem.ShortcutKeyDisplayString = "F6";
		this.timingSetupToolStripMenuItem.Size = new Size(180, 22);
		this.timingSetupToolStripMenuItem.Text = "Timing Setup...";
		this.timingSetupToolStripMenuItem.Click += this.timingSetupToolStripMenuItem_Click;
		this.toolStripSeparator16.Name = "toolStripSeparator16";
		this.toolStripSeparator16.Size = new Size(177, 6);
		this.volumeToolStripMenuItem.Name = "volumeToolStripMenuItem";
		this.volumeToolStripMenuItem.Size = new Size(180, 22);
		this.volumeToolStripMenuItem.Text = "Volume";
		this.volumeToolStripMenuItem.Click += this.volumeToolStripMenuItem_Click;
		this.gridLevelToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[]
		{
			this.mostSparseToolStripMenuItem,
			this.gridSize2ToolStripMenuItem,
			this.gridSize3ToolStripMenuItem,
			this.mostPreciseToolStripMenuItem
		});
		this.gridLevelToolStripMenuItem.Name = "gridLevelToolStripMenuItem";
		this.gridLevelToolStripMenuItem.ShortcutKeyDisplayString = "G";
		this.gridLevelToolStripMenuItem.Size = new Size(180, 22);
		this.gridLevelToolStripMenuItem.Text = "&Grid Level";
		this.mostSparseToolStripMenuItem.Name = "mostSparseToolStripMenuItem";
		this.mostSparseToolStripMenuItem.Size = new Size(158, 22);
		this.mostSparseToolStripMenuItem.Text = "&1 (Most sparse)";
		this.mostSparseToolStripMenuItem.Click += this.mostSparseToolStripMenuItem_Click;
		this.gridSize2ToolStripMenuItem.Checked = true;
		this.gridSize2ToolStripMenuItem.CheckState = CheckState.Checked;
		this.gridSize2ToolStripMenuItem.Name = "gridSize2ToolStripMenuItem";
		this.gridSize2ToolStripMenuItem.Size = new Size(158, 22);
		this.gridSize2ToolStripMenuItem.Text = "&2";
		this.gridSize2ToolStripMenuItem.Click += this.gridSize2ToolStripMenuItem_Click;
		this.gridSize3ToolStripMenuItem.Name = "gridSize3ToolStripMenuItem";
		this.gridSize3ToolStripMenuItem.Size = new Size(158, 22);
		this.gridSize3ToolStripMenuItem.Text = "&3";
		this.gridSize3ToolStripMenuItem.Click += this.gridSize3ToolStripMenuItem_Click;
		this.mostPreciseToolStripMenuItem.Name = "mostPreciseToolStripMenuItem";
		this.mostPreciseToolStripMenuItem.Size = new Size(158, 22);
		this.mostPreciseToolStripMenuItem.Text = "&4 (Most precise)";
		this.mostPreciseToolStripMenuItem.Click += delegate(object sender, EventArgs e)
		{
			this.gclass572_0.method_26(GEnum135.Tiny, true);
		};
		this.showVideoToolStripMenuItem.Name = "showVideoToolStripMenuItem";
		this.showVideoToolStripMenuItem.Size = new Size(180, 22);
		this.showVideoToolStripMenuItem.Text = "Show Video/Storyboard";
		this.showVideoToolStripMenuItem.Click += this.showVideoToolStripMenuItem_Click;
		this.togglePlaytestDimMenuItem.Name = "togglePlaytestDimMenuItem";
		this.togglePlaytestDimMenuItem.Size = new Size(180, 22);
		this.togglePlaytestDimMenuItem.Text = "Dim Background";
		this.togglePlaytestDimMenuItem.Click += delegate(object sender, EventArgs e)
		{
			this.togglePlaytestDimMenuItem.Checked = !this.togglePlaytestDimMenuItem.Checked;
			GClass1486.gclass1491_64.method_1(this.togglePlaytestDimMenuItem.Checked);
		};
		this.showSampleNameToolStripMenuItem.Name = "showSampleNameToolStripMenuItem";
		this.showSampleNameToolStripMenuItem.Size = new Size(180, 22);
		this.showSampleNameToolStripMenuItem.Checked = true;
		this.showSampleNameToolStripMenuItem.Text = "Show Sample Name";
		this.showSampleNameToolStripMenuItem.Click += delegate(object sender, EventArgs e)
		{
			this.showSampleNameToolStripMenuItem.Checked = !this.showSampleNameToolStripMenuItem.Checked;
			this.gclass572_0.bool_6 = this.showSampleNameToolStripMenuItem.Checked;
		};
		this.snakingSlidersToolStripMenuItem.Name = "snakingSlidersToolStripMenuItem";
		this.snakingSlidersToolStripMenuItem.Size = new Size(180, 22);
		this.snakingSlidersToolStripMenuItem.Text = "Snaking Sliders";
		this.snakingSlidersToolStripMenuItem.Click += this.snakingSlidersToolStripMenuItem_Click;
		this.hitAnimationsToolStripMenuItem.Name = "hitAnimationsToolStripMenuItem";
		this.hitAnimationsToolStripMenuItem.Size = new Size(180, 22);
		this.hitAnimationsToolStripMenuItem.Text = "Hit Animations";
		this.hitAnimationsToolStripMenuItem.Click += delegate(object sender, EventArgs e)
		{
			this.method_11(new GDelegate130(this.method_17));
		};
		this.followPointsToolStripMenuItem.Name = "followPointsToolStripMenuItem";
		this.followPointsToolStripMenuItem.Size = new Size(180, 22);
		this.followPointsToolStripMenuItem.Text = "Follow Points";
		this.followPointsToolStripMenuItem.Click += delegate(object sender, EventArgs e)
		{
			this.followPointsToolStripMenuItem.Checked = !this.followPointsToolStripMenuItem.Checked;
			GClass1486.gclass1491_68.method_1(this.followPointsToolStripMenuItem.Checked);
		};
		this.stackingToolStripMenuItem.Name = "stackingToolStripMenuItem";
		this.stackingToolStripMenuItem.Size = new Size(180, 22);
		this.stackingToolStripMenuItem.Text = "Stacking";
		this.stackingToolStripMenuItem.Click += delegate(object sender, EventArgs e)
		{
			this.stackingToolStripMenuItem.Checked = !this.stackingToolStripMenuItem.Checked;
			GClass1486.gclass1491_69.method_1(this.stackingToolStripMenuItem.Checked);
			if (!this.stackingToolStripMenuItem.Checked)
			{
				this.gclass572_0.gclass1095_0.method_28();
			}
		};
		this.composeToolStripMenu.DropDownItems.AddRange(new ToolStripItem[]
		{
			this.snapDivisorToolStripMenuItem,
			this.audioRateToolStripMenuItem,
			this.beatSnappingToolStripMenuItem,
			this.toolStripSeparator5,
			this.polygonStripMenuItem,
			this.convertSliderToStreamToolStripMenuItem,
			this.enableLiveMappingModeToolStripMenuItem,
			this.sampleImportToolStripMenuItem,
			this.autoToolStripMenuItem
		});
		this.composeToolStripMenu.Name = "composeToolStripMenu";
		this.composeToolStripMenu.Size = new Size(70, 20);
		this.composeToolStripMenu.Text = "&Compose";
		this.composeToolStripMenu.DropDownOpening += delegate(object sender, EventArgs e)
		{
			if (this.gclass572_0.genum134_0 != GEnum134.Compose)
			{
				this.polygonStripMenuItem.Enabled = false;
				this.convertSliderToStreamToolStripMenuItem.Enabled = false;
				return;
			}
			this.polygonStripMenuItem.Enabled = true;
			if (this.gclass572_0.gclass808_0.gclass1058_1 != null)
			{
				this.convertSliderToStreamToolStripMenuItem.Enabled = true;
				return;
			}
			this.convertSliderToStreamToolStripMenuItem.Enabled = false;
		};
		this.snapDivisorToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[]
		{
			this.fullBeatsToolStripMenuItem,
			this.halfBeatsToolStripMenuItem,
			this.quarterBeatsToolStripMenuItem,
			this.eighthBeatsToolStripMenuItem,
			this.tripletsToolStripMenuItem,
			this.doubleTripletsToolStripMenuItem
		});
		this.snapDivisorToolStripMenuItem.Name = "snapDivisorToolStripMenuItem";
		this.snapDivisorToolStripMenuItem.ShortcutKeyDisplayString = "M";
		this.snapDivisorToolStripMenuItem.Size = new Size(269, 22);
		this.snapDivisorToolStripMenuItem.Text = "Snap Di&visor";
		this.fullBeatsToolStripMenuItem.Name = "fullBeatsToolStripMenuItem";
		this.fullBeatsToolStripMenuItem.Size = new Size(179, 22);
		this.fullBeatsToolStripMenuItem.Text = "1/1 Full Beats";
		this.fullBeatsToolStripMenuItem.Click += delegate(object sender, EventArgs e)
		{
			this.gclass572_0.gclass808_0.method_23(1);
		};
		this.halfBeatsToolStripMenuItem.Checked = true;
		this.halfBeatsToolStripMenuItem.CheckState = CheckState.Checked;
		this.halfBeatsToolStripMenuItem.Name = "halfBeatsToolStripMenuItem";
		this.halfBeatsToolStripMenuItem.Size = new Size(179, 22);
		this.halfBeatsToolStripMenuItem.Text = "1/2 Half Beats";
		this.halfBeatsToolStripMenuItem.Click += this.halfBeatsToolStripMenuItem_Click;
		this.quarterBeatsToolStripMenuItem.Name = "quarterBeatsToolStripMenuItem";
		this.quarterBeatsToolStripMenuItem.Size = new Size(179, 22);
		this.quarterBeatsToolStripMenuItem.Text = "1/4 Quarter Beats";
		this.quarterBeatsToolStripMenuItem.Click += delegate(object sender, EventArgs e)
		{
			this.gclass572_0.gclass808_0.method_23(4);
		};
		this.eighthBeatsToolStripMenuItem.Name = "eighthBeatsToolStripMenuItem";
		this.eighthBeatsToolStripMenuItem.Size = new Size(179, 22);
		this.eighthBeatsToolStripMenuItem.Text = "1/8 Eighth Beats";
		this.eighthBeatsToolStripMenuItem.Click += delegate(object sender, EventArgs e)
		{
			this.gclass572_0.gclass808_0.method_23(8);
		};
		this.tripletsToolStripMenuItem.Name = "tripletsToolStripMenuItem";
		this.tripletsToolStripMenuItem.Size = new Size(179, 22);
		this.tripletsToolStripMenuItem.Text = "1/3 Triplets*";
		this.tripletsToolStripMenuItem.Click += this.tripletsToolStripMenuItem_Click;
		this.doubleTripletsToolStripMenuItem.Name = "doubleTripletsToolStripMenuItem";
		this.doubleTripletsToolStripMenuItem.Size = new Size(179, 22);
		this.doubleTripletsToolStripMenuItem.Text = "1/6 Double Triplets*";
		this.doubleTripletsToolStripMenuItem.Click += delegate(object sender, EventArgs e)
		{
			this.gclass572_0.gclass808_0.method_23(6);
		};
		this.audioRateToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[]
		{
			this.audioRate25ToolStripMenuItem,
			this.audioRate50ToolStripMenuItem,
			this.audioRate75ToolStripMenuItem,
			this.audioRate100ToolStripMenuItem
		});
		this.audioRateToolStripMenuItem.Name = "audioRateToolStripMenuItem";
		this.audioRateToolStripMenuItem.Size = new Size(269, 22);
		this.audioRateToolStripMenuItem.Text = "Audio &Rate";
		this.audioRate25ToolStripMenuItem.Name = "audioRate25ToolStripMenuItem";
		this.audioRate25ToolStripMenuItem.Size = new Size(102, 22);
		this.audioRate25ToolStripMenuItem.Text = "25%";
		this.audioRate25ToolStripMenuItem.Click += this.audioRate25ToolStripMenuItem_Click;
		this.audioRate50ToolStripMenuItem.Name = "audioRate50ToolStripMenuItem";
		this.audioRate50ToolStripMenuItem.Size = new Size(102, 22);
		this.audioRate50ToolStripMenuItem.Text = "50%";
		this.audioRate50ToolStripMenuItem.Click += this.audioRate50ToolStripMenuItem_Click;
		this.audioRate75ToolStripMenuItem.Name = "audioRate75ToolStripMenuItem";
		this.audioRate75ToolStripMenuItem.Size = new Size(102, 22);
		this.audioRate75ToolStripMenuItem.Text = "75%";
		this.audioRate75ToolStripMenuItem.Click += this.audioRate75ToolStripMenuItem_Click;
		this.audioRate100ToolStripMenuItem.Checked = true;
		this.audioRate100ToolStripMenuItem.CheckState = CheckState.Checked;
		this.audioRate100ToolStripMenuItem.Name = "audioRate100ToolStripMenuItem";
		this.audioRate100ToolStripMenuItem.Size = new Size(102, 22);
		this.audioRate100ToolStripMenuItem.Text = "100%";
		this.audioRate100ToolStripMenuItem.Click += delegate(object sender, EventArgs e)
		{
			this.gclass572_0.method_71(100.0);
		};
		this.beatSnappingToolStripMenuItem.Name = "beatSnappingToolStripMenuItem";
		this.beatSnappingToolStripMenuItem.ShortcutKeyDisplayString = "T";
		this.beatSnappingToolStripMenuItem.Size = new Size(269, 22);
		this.beatSnappingToolStripMenuItem.Text = "&Grid Snapping";
		this.beatSnappingToolStripMenuItem.Click += this.beatSnappingToolStripMenuItem_Click;
		this.toolStripSeparator5.Name = "toolStripSeparator5";
		this.toolStripSeparator5.Size = new Size(266, 6);
		this.polygonStripMenuItem.Name = "polygonStripMenuItem";
		this.polygonStripMenuItem.ShortcutKeyDisplayString = "Ctrl+Shift+D";
		this.polygonStripMenuItem.Size = new Size(269, 22);
		this.polygonStripMenuItem.Text = "Create &Polygon Circles";
		this.polygonStripMenuItem.Click += delegate(object sender, EventArgs e)
		{
			this.gclass572_0.method_40();
		};
		this.convertSliderToStreamToolStripMenuItem.Name = "convertSliderToStreamToolStripMenuItem";
		this.convertSliderToStreamToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+Shift+F";
		this.convertSliderToStreamToolStripMenuItem.Size = new Size(272, 22);
		this.convertSliderToStreamToolStripMenuItem.Text = "Convert slider to &stream";
		this.convertSliderToStreamToolStripMenuItem.Click += delegate(object sender, EventArgs e)
		{
			this.gclass572_0.method_41();
		};
		this.enableLiveMappingModeToolStripMenuItem.Name = "enableLiveMappingModeToolStripMenuItem";
		this.enableLiveMappingModeToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+Tab";
		this.enableLiveMappingModeToolStripMenuItem.Size = new Size(269, 22);
		this.enableLiveMappingModeToolStripMenuItem.Text = "Enable live mapping mode";
		this.enableLiveMappingModeToolStripMenuItem.Click += this.enableLiveMappingModeToolStripMenuItem_Click;
		this.sampleImportToolStripMenuItem.Name = "sampleImportToolStripMenuItem";
		this.sampleImportToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+Shift+I";
		this.sampleImportToolStripMenuItem.Size = new Size(269, 22);
		this.sampleImportToolStripMenuItem.Text = "Sample import";
		this.sampleImportToolStripMenuItem.Click += this.sampleImportToolStripMenuItem_Click;
		this.autoToolStripMenuItem.Name = "autoToolStripMenuItem";
		this.autoToolStripMenuItem.Size = new Size(269, 22);
		this.autoToolStripMenuItem.Text = "Auto volume balance";
		this.autoToolStripMenuItem.Visible = false;
		this.autoToolStripMenuItem.Click += this.autoToolStripMenuItem_Click;
		this.designToolStripMenu.DropDownItems.AddRange(new ToolStripItem[]
		{
			this.moveAllElementsInTimeToolStripMenuItem
		});
		this.designToolStripMenu.Name = "designToolStripMenu";
		this.designToolStripMenu.Size = new Size(55, 20);
		this.designToolStripMenu.Text = "&Design";
		this.designToolStripMenu.DropDownOpening += delegate(object sender, EventArgs e)
		{
			if (this.gclass572_0.genum134_0 != GEnum134.Design)
			{
				this.moveAllElementsInTimeToolStripMenuItem.Enabled = false;
				return;
			}
			this.moveAllElementsInTimeToolStripMenuItem.Enabled = true;
		};
		this.moveAllElementsInTimeToolStripMenuItem.Name = "moveAllElementsInTimeToolStripMenuItem";
		this.moveAllElementsInTimeToolStripMenuItem.Size = new Size(219, 22);
		this.moveAllElementsInTimeToolStripMenuItem.Text = "Move all elements in time...";
		this.moveAllElementsInTimeToolStripMenuItem.Click += this.moveAllElementsInTimeToolStripMenuItem_Click;
		this.timingToolStripMenu.DropDownItems.AddRange(new ToolStripItem[]
		{
			this.timingSignatureToolStripMenuItem,
			this.metronomeClicksToolStripMenuItem,
			this.toolStripSeparator6,
			this.addTimingToolStripMenuItem,
			this.addTimingPointToolStripMenuItem,
			this.retimeCurrentPointToolStripMenuItem,
			this.deleteTimingPointToolStripMenuItem,
			this.snapAllNotesToolStripMenuItem,
			this.toolStripSeparator8,
			this.bPMOffsetToolStripMenuItem,
			this.toolStripSeparator7,
			this.resnapAllNotesToolStripMenuItem,
			this.moveAllNotesToolStripMenuItem,
			this.recalculateSlidersToolStripMenuItem,
			this.resetAllTimingsToolStripMenuItem,
			this.toolStripSeparator10,
			this.setPreviewPointToCurrentPositionToolStripMenuItem
		});
		this.timingToolStripMenu.Name = "timingToolStripMenu";
		this.timingToolStripMenu.Size = new Size(57, 20);
		this.timingToolStripMenu.Text = "&Timing";
		this.timingSignatureToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[]
		{
			this.signature44,
			this.signature34
		});
		this.timingSignatureToolStripMenuItem.Name = "timingSignatureToolStripMenuItem";
		this.timingSignatureToolStripMenuItem.Size = new Size(268, 22);
		this.timingSignatureToolStripMenuItem.Text = "Time Signature";
		this.signature44.Name = "signature44";
		this.signature44.Size = new Size(183, 22);
		this.signature44.Text = "4/4 (Common Time)";
		this.signature44.Click += this.signature44_Click;
		this.signature34.Name = "signature34";
		this.signature34.Size = new Size(183, 22);
		this.signature34.Text = "3/4 (Waltz/Triple)";
		this.signature34.Click += this.signature34_Click;
		this.metronomeClicksToolStripMenuItem.Checked = true;
		this.metronomeClicksToolStripMenuItem.CheckState = CheckState.Checked;
		this.metronomeClicksToolStripMenuItem.Name = "metronomeClicksToolStripMenuItem";
		this.metronomeClicksToolStripMenuItem.Size = new Size(268, 22);
		this.metronomeClicksToolStripMenuItem.Text = "&Metronome Clicks";
		this.metronomeClicksToolStripMenuItem.Click += this.metronomeClicksToolStripMenuItem_Click;
		this.toolStripSeparator6.Name = "toolStripSeparator6";
		this.toolStripSeparator6.Size = new Size(265, 6);
		this.addTimingToolStripMenuItem.Name = "addTimingToolStripMenuItem";
		this.addTimingToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+P";
		this.addTimingToolStripMenuItem.Size = new Size(268, 22);
		this.addTimingToolStripMenuItem.Text = "&Add Timing Section";
		this.addTimingToolStripMenuItem.Click += this.addTimingToolStripMenuItem_Click;
		this.addTimingPointToolStripMenuItem.Name = "addTimingPointToolStripMenuItem";
		this.addTimingPointToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+Shift+P";
		this.addTimingPointToolStripMenuItem.Size = new Size(268, 22);
		this.addTimingPointToolStripMenuItem.Text = "Add &Inheriting Section";
		this.addTimingPointToolStripMenuItem.Click += delegate(object sender, EventArgs e)
		{
			GClass1187.gclass621_0.Schedule(new GDelegate130(this.method_14), false);
		};
		this.retimeCurrentPointToolStripMenuItem.Name = "retimeCurrentPointToolStripMenuItem";
		this.retimeCurrentPointToolStripMenuItem.ShortcutKeyDisplayString = string.Empty;
		this.retimeCurrentPointToolStripMenuItem.Size = new Size(268, 22);
		this.retimeCurrentPointToolStripMenuItem.Text = "&Reset Current Section";
		this.retimeCurrentPointToolStripMenuItem.Click += this.retimeCurrentPointToolStripMenuItem_Click;
		this.deleteTimingPointToolStripMenuItem.Name = "deleteTimingPointToolStripMenuItem";
		this.deleteTimingPointToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+I";
		this.deleteTimingPointToolStripMenuItem.Size = new Size(268, 22);
		this.deleteTimingPointToolStripMenuItem.Text = "&Delete Timing Section";
		this.deleteTimingPointToolStripMenuItem.Click += this.deleteTimingPointToolStripMenuItem_Click;
		this.snapAllNotesToolStripMenuItem.ForeColor = Color.Black;
		this.snapAllNotesToolStripMenuItem.Name = "snapAllNotesToolStripMenuItem";
		this.snapAllNotesToolStripMenuItem.Size = new Size(268, 22);
		this.snapAllNotesToolStripMenuItem.Text = "Re&snap Current Section";
		this.snapAllNotesToolStripMenuItem.Click += this.snapAllNotesToolStripMenuItem_Click;
		this.toolStripSeparator8.Name = "toolStripSeparator8";
		this.toolStripSeparator8.Size = new Size(265, 6);
		this.bPMOffsetToolStripMenuItem.Name = "bPMOffsetToolStripMenuItem";
		this.bPMOffsetToolStripMenuItem.ShortcutKeyDisplayString = "F6";
		this.bPMOffsetToolStripMenuItem.Size = new Size(268, 22);
		this.bPMOffsetToolStripMenuItem.Text = "Timing &Setup...";
		this.bPMOffsetToolStripMenuItem.Click += delegate(object sender, EventArgs e)
		{
			GClass1187.gclass621_0.Schedule(new GDelegate130(this.method_15), false);
		};
		this.toolStripSeparator7.Name = "toolStripSeparator7";
		this.toolStripSeparator7.Size = new Size(265, 6);
		this.resnapAllNotesToolStripMenuItem.ForeColor = Color.Red;
		this.resnapAllNotesToolStripMenuItem.Name = "resnapAllNotesToolStripMenuItem";
		this.resnapAllNotesToolStripMenuItem.Size = new Size(268, 22);
		this.resnapAllNotesToolStripMenuItem.Text = "Res&nap All Notes";
		this.resnapAllNotesToolStripMenuItem.Click += this.resnapAllNotesToolStripMenuItem_Click;
		this.moveAllNotesToolStripMenuItem.ForeColor = Color.Red;
		this.moveAllNotesToolStripMenuItem.Name = "moveAllNotesToolStripMenuItem";
		this.moveAllNotesToolStripMenuItem.Size = new Size(268, 22);
		this.moveAllNotesToolStripMenuItem.Text = "Move all notes in time...";
		this.moveAllNotesToolStripMenuItem.Click += delegate(object sender, EventArgs e)
		{
			GClass1187.smethod_65(true);
			new MoveNotes().ShowDialog();
			GClass1187.smethod_65(false);
		};
		this.recalculateSlidersToolStripMenuItem.ForeColor = Color.Red;
		this.recalculateSlidersToolStripMenuItem.Name = "recalculateSlidersToolStripMenuItem";
		this.recalculateSlidersToolStripMenuItem.Size = new Size(268, 22);
		this.recalculateSlidersToolStripMenuItem.Text = "Re&calculate Slider Lengths";
		this.recalculateSlidersToolStripMenuItem.Click += this.recalculateSlidersToolStripMenuItem_Click;
		this.resetAllTimingsToolStripMenuItem.ForeColor = Color.Red;
		this.resetAllTimingsToolStripMenuItem.Name = "resetAllTimingsToolStripMenuItem";
		this.resetAllTimingsToolStripMenuItem.Size = new Size(268, 22);
		this.resetAllTimingsToolStripMenuItem.Text = "Delete All Timing Sections";
		this.resetAllTimingsToolStripMenuItem.Click += this.resetAllTimingsToolStripMenuItem_Click;
		this.toolStripSeparator10.Name = "toolStripSeparator10";
		this.toolStripSeparator10.Size = new Size(265, 6);
		this.setPreviewPointToCurrentPositionToolStripMenuItem.Name = "setPreviewPointToCurrentPositionToolStripMenuItem";
		this.setPreviewPointToCurrentPositionToolStripMenuItem.Size = new Size(268, 22);
		this.setPreviewPointToCurrentPositionToolStripMenuItem.Text = "Set Current Position as &Preview Point";
		this.setPreviewPointToCurrentPositionToolStripMenuItem.Click += this.setPreviewPointToCurrentPositionToolStripMenuItem_Click;
		this.webToolStripMenu.DropDownItems.AddRange(new ToolStripItem[]
		{
			this.thisBeatmapsInformationPageToolStripMenuItem,
			this.thisBeatmapsThreadToolStripMenuItem
		});
		this.webToolStripMenu.Name = "webToolStripMenu";
		this.webToolStripMenu.Size = new Size(43, 20);
		this.webToolStripMenu.Text = "&Web";
		this.thisBeatmapsInformationPageToolStripMenuItem.Name = "thisBeatmapsInformationPageToolStripMenuItem";
		this.thisBeatmapsInformationPageToolStripMenuItem.Size = new Size(249, 22);
		this.thisBeatmapsInformationPageToolStripMenuItem.Text = "This Beatmap's &Information Page";
		this.thisBeatmapsInformationPageToolStripMenuItem.Click += this.thisBeatmapsInformationPageToolStripMenuItem_Click;
		this.thisBeatmapsThreadToolStripMenuItem.Name = "thisBeatmapsThreadToolStripMenuItem";
		this.thisBeatmapsThreadToolStripMenuItem.Size = new Size(249, 22);
		this.thisBeatmapsThreadToolStripMenuItem.Text = "This Beatmap's &Thread";
		this.thisBeatmapsThreadToolStripMenuItem.Click += this.thisBeatmapsThreadToolStripMenuItem_Click;
		this.helpToolStripMenu.DropDownItems.AddRange(new ToolStripItem[]
		{
			this.displayInlineHlpeToolStripMenuItem
		});
		this.helpToolStripMenu.Name = "helpToolStripMenu";
		this.helpToolStripMenu.Size = new Size(44, 20);
		this.helpToolStripMenu.Text = "&Help";
		this.displayInlineHlpeToolStripMenuItem.Name = "displayInlineHlpeToolStripMenuItem";
		this.displayInlineHlpeToolStripMenuItem.Size = new Size(177, 22);
		this.displayInlineHlpeToolStripMenuItem.Text = "Show &in-game help";
		this.displayInlineHlpeToolStripMenuItem.Click += this.displayInlineHlpeToolStripMenuItem_Click;
		this.viewFAQToolStripMenuItem.Name = "viewFAQToolStripMenuItem";
		this.viewFAQToolStripMenuItem.Size = new Size(177, 22);
		this.viewFAQToolStripMenuItem.Text = "View &FAQ...";
		this.viewFAQToolStripMenuItem.Click += this.viewFAQToolStripMenuItem_Click;
		base.AutoScaleDimensions = new SizeF(96f, 96f);
		base.AutoScaleMode = AutoScaleMode.Dpi;
		base.Controls.Add(this.menuStrip1);
		base.Name = "EditorControl";
		base.Size = new Size(800, 24);
		this.menuStrip1.ResumeLayout(false);
		this.menuStrip1.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	// Token: 0x06002C8A RID: 11402 RVA: 0x00021D5D File Offset: 0x0001FF5D
	private void cutToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.gclass808_0.CutSelection();
	}

	// Token: 0x06002C8B RID: 11403 RVA: 0x00021D6F File Offset: 0x0001FF6F
	private void copyToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.method_27();
	}

	// Token: 0x06002C8C RID: 11404 RVA: 0x00021D7C File Offset: 0x0001FF7C
	private void cloneToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.gclass808_0.method_17();
	}

	// Token: 0x06002C8D RID: 11405 RVA: 0x00021D8E File Offset: 0x0001FF8E
	private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.gclass808_0.DeleteSelection();
	}

	// Token: 0x06002C8E RID: 11406 RVA: 0x00021DA0 File Offset: 0x0001FFA0
	private void selectAllToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.method_28();
	}

	// Token: 0x06002C8F RID: 11407 RVA: 0x00021DAD File Offset: 0x0001FFAD
	private void flipHorizontallyToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.gclass808_0.FlipHorizontally();
	}

	// Token: 0x06002C90 RID: 11408 RVA: 0x00021DBF File Offset: 0x0001FFBF
	private void rotateClockwiseToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.gclass808_0.method_76();
	}

	// Token: 0x06002C91 RID: 11409 RVA: 0x00021DD1 File Offset: 0x0001FFD1
	private void rotateAnticlockwiseToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.gclass808_0.method_75();
	}

	// Token: 0x06002C92 RID: 11410 RVA: 0x00021DE3 File Offset: 0x0001FFE3
	private void rotationByToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.method_38();
	}

	// Token: 0x06002C93 RID: 11411 RVA: 0x00021DF0 File Offset: 0x0001FFF0
	private void menuItemUndo_Click(object sender, EventArgs e)
	{
		this.gclass572_0.gclass902_0.Undo();
	}

	// Token: 0x06002C94 RID: 11412 RVA: 0x00021E02 File Offset: 0x00020002
	private void nudgeBackwardToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.gclass808_0.method_72();
	}

	// Token: 0x06002C95 RID: 11413 RVA: 0x00021E14 File Offset: 0x00020014
	private void nudgeOneMeasureRightToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.gclass808_0.method_73();
	}

	// Token: 0x06002C96 RID: 11414 RVA: 0x00021E26 File Offset: 0x00020026
	private void resetAllSamplesToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (DialogResult.OK == MessageBox.Show(GClass1311.smethod_0(GEnum116.EditorControl_ResetSamplesWarning), "osu!", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation))
		{
			this.gclass572_0.gclass808_0.method_45();
		}
	}

	// Token: 0x06002C97 RID: 11415 RVA: 0x00116DB8 File Offset: 0x00114FB8
	private void resetComboColoursToolStripMenuItem_Click(object sender, EventArgs e)
	{
		List<GClass1056> list = this.gclass572_0.gclass1095_0.list_3.FindAll(new Predicate<GClass1056>(EditorControl.GClass805.instance.method_0));
		if (list.Count <= 0)
		{
			return;
		}
		this.gclass572_0.gclass902_0.method_16<GClass1056>((GEnum142)0, (GEnum141)6, list);
		foreach (GClass1056 gclass in list)
		{
			gclass.int_4 = 0;
		}
		this.gclass572_0.gclass1095_0.method_0(false);
		this.gclass572_0.gclass902_0.method_19(false, false);
	}

	// Token: 0x06002C98 RID: 11416 RVA: 0x00021E52 File Offset: 0x00020052
	private void loadToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.method_32(this.gclass572_0.gclass1095_0.gclass1051_0, true, true);
	}

	// Token: 0x06002C99 RID: 11417 RVA: 0x00021E72 File Offset: 0x00020072
	private void saveToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.method_60();
	}

	// Token: 0x06002C9A RID: 11418 RVA: 0x00021E7F File Offset: 0x0002007F
	private void exitToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.method_30();
	}

	// Token: 0x06002C9B RID: 11419 RVA: 0x00006E54 File Offset: 0x00005054
	private void openToolStripMenuItem_Click(object sender, EventArgs e)
	{
	}

	// Token: 0x06002C9C RID: 11420 RVA: 0x00021E8D File Offset: 0x0002008D
	private void packageForDistributionToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.method_65();
	}

	// Token: 0x06002C9D RID: 11421 RVA: 0x00116E6C File Offset: 0x0011506C
	private void openOsuInNotepad_Click(object sender, EventArgs e)
	{
		GClass1051 gclass1051_ = this.gclass572_0.gclass1095_0.gclass1051_0;
		if (!gclass1051_.bool_10)
		{
			GClass1187.smethod_53("notepad.exe", gclass1051_.method_66());
			return;
		}
		string text = gclass1051_.method_59(gclass1051_.string_16, false);
		if (text != null)
		{
			GClass1187.smethod_53("notepad.exe", text);
		}
	}

	// Token: 0x06002C9E RID: 11422 RVA: 0x00021E9A File Offset: 0x0002009A
	private void openAiModToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.method_34();
	}

	// Token: 0x06002C9F RID: 11423 RVA: 0x00116EC0 File Offset: 0x001150C0
	private void openosbInNotepadToolStripMenuItem_Click(object sender, EventArgs e)
	{
		GClass1051 gclass1051_ = this.gclass572_0.gclass1095_0.gclass1051_0;
		if (!gclass1051_.method_50(gclass1051_.method_65()))
		{
			return;
		}
		if (!gclass1051_.bool_10)
		{
			GClass1187.smethod_53("notepad.exe", Path.Combine(gclass1051_.method_42(), gclass1051_.method_65()));
			return;
		}
		string text = gclass1051_.method_59(gclass1051_.method_65(), false);
		if (text != null)
		{
			GClass1187.smethod_53("notepad.exe", text);
		}
	}

	// Token: 0x06002CA0 RID: 11424 RVA: 0x00116F30 File Offset: 0x00115130
	private void bmsbmeToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (this.gclass572_0.gclass1095_0.gclass1051_0.method_2() != GEnum149.OsuMania)
		{
			GClass1233.smethod_1(GClass1311.smethod_0(GEnum116.EditorControl_OnlyAvailableForMania), 2000, (GEnum197)0);
			return;
		}
		GClass1187.smethod_65(true);
		new ImportBMS().ShowDialog();
		GClass1187.smethod_65(false);
	}

	// Token: 0x06002CA1 RID: 11425 RVA: 0x00021EA7 File Offset: 0x000200A7
	private void totalLoadToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.method_44(false);
	}

	// Token: 0x06002CA2 RID: 11426 RVA: 0x00021EB5 File Offset: 0x000200B5
	private void asReferenceToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.method_44(true);
	}

	// Token: 0x06002CA3 RID: 11427 RVA: 0x00021EC3 File Offset: 0x000200C3
	private void fileToolStripMenu_DropDownOpening(object sender, EventArgs e)
	{
		this.asReferenceToolStripMenuItem.Enabled = (this.gclass572_0.genum149_0 == GEnum149.OsuMania);
	}

	// Token: 0x06002CA4 RID: 11428 RVA: 0x00021EDE File Offset: 0x000200DE
	private void thisBeatmapsInformationPageToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.gclass1095_0.gclass1051_0.method_5();
	}

	// Token: 0x06002CA5 RID: 11429 RVA: 0x00021EF5 File Offset: 0x000200F5
	private void thisBeatmapsThreadToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.gclass1095_0.gclass1051_0.method_6();
	}

	// Token: 0x06002CA6 RID: 11430 RVA: 0x00021F0C File Offset: 0x0002010C
	private void displayInlineHlpeToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.method_24();
	}

	// Token: 0x06002CA7 RID: 11431 RVA: 0x00021F19 File Offset: 0x00020119
	private void viewFAQToolStripMenuItem_Click(object sender, EventArgs e)
	{
		GClass1187.smethod_52(GClass1285.smethod_9());
	}

	// Token: 0x06002CA8 RID: 11432 RVA: 0x00021F25 File Offset: 0x00020125
	private void moveAllElementsInTimeToolStripMenuItem_Click(object sender, EventArgs e)
	{
		GClass1187.smethod_65(true);
		new MoveEvents().ShowDialog();
		GClass1187.smethod_65(false);
	}

	// Token: 0x06002CA9 RID: 11433 RVA: 0x00021F3E File Offset: 0x0002013E
	private void resetAllTimingsToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (DialogResult.Yes != MessageBox.Show(GClass1311.smethod_0(GEnum116.EditorControl_ResetTimingsWarning), "osu!", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation))
		{
			return;
		}
		GClass1187.gclass621_0.Schedule(delegate()
		{
			if (GClass1519.smethod_80().Count != 0)
			{
				this.gclass572_0.gclass813_0.gclass902_0.method_16<GClass1539>((GEnum142)1, (GEnum141)9, GClass1519.smethod_80());
				GClass1519.smethod_80().Clear();
				this.gclass572_0.gclass813_0.gclass902_0.method_19(false, false);
			}
		}, false);
	}

	// Token: 0x06002CAA RID: 11434 RVA: 0x00021F73 File Offset: 0x00020173
	private void retimeCurrentPointToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (DialogResult.Yes == MessageBox.Show(GClass1311.smethod_0(GEnum116.EditorControl_ResetCurrentTimingWarning), "osu!", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation))
		{
			GClass1187.gclass621_0.Schedule(new GDelegate130(this.gclass572_0.gclass813_0.method_19), false);
		}
	}

	// Token: 0x06002CAB RID: 11435 RVA: 0x00021FB1 File Offset: 0x000201B1
	private void deleteTimingPointToolStripMenuItem_Click(object sender, EventArgs e)
	{
		GClass1187.gclass621_0.Schedule(new GDelegate130(this.gclass572_0.gclass813_0.method_18), false);
	}

	// Token: 0x06002CAC RID: 11436 RVA: 0x00116F84 File Offset: 0x00115184
	private void snapAllNotesToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (GClass1519.smethod_74())
		{
			if (DialogResult.Yes == MessageBox.Show(GClass1311.smethod_0(GEnum116.EditorControl_SnapNotesCurrentTimingWarning), "osu!", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation))
			{
				this.gclass572_0.gclass813_0.method_21(true, null);
				return;
			}
		}
		else
		{
			MessageBox.Show(GClass1311.smethod_0(GEnum116.EditorControl_OneSectionRequiredWarning), "osu!", MessageBoxButtons.OK);
		}
	}

	// Token: 0x06002CAD RID: 11437 RVA: 0x00116FE4 File Offset: 0x001151E4
	private void resnapAllNotesToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (DialogResult.Yes == MessageBox.Show(GClass1311.smethod_0(GEnum116.EditorControl_SnapAllNotesWarning), "osu!", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation))
		{
			this.gclass572_0.gclass813_0.method_21(false, null);
		}
	}

	// Token: 0x06002CAE RID: 11438 RVA: 0x00117028 File Offset: 0x00115228
	private void setPreviewPointToCurrentPositionToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (GClass1519.int_4 >= 0 && GClass1519.int_4 != this.gclass572_0.gclass1095_0.gclass1051_0.int_15)
		{
			this.gclass572_0.gclass902_0.method_17((GEnum142)4, (GEnum141)0, this.gclass572_0.gclass1095_0.gclass1051_0.int_15);
			this.gclass572_0.gclass1095_0.gclass1051_0.int_15 = GClass1519.int_4;
			this.gclass572_0.gclass902_0.method_19(false, false);
		}
	}

	// Token: 0x06002CAF RID: 11439 RVA: 0x00021FD5 File Offset: 0x000201D5
	private void recalculateSlidersToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (DialogResult.OK == MessageBox.Show(GClass1311.smethod_0(GEnum116.EditorControl_RecalculateSlidersMessage), "osu!", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation))
		{
			this.gclass572_0.gclass813_0.method_16();
		}
	}

	// Token: 0x06002CB0 RID: 11440 RVA: 0x00022001 File Offset: 0x00020201
	private void metronomeClicksToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.metronomeClicksToolStripMenuItem.Checked = !this.metronomeClicksToolStripMenuItem.Checked;
		this.gclass572_0.gclass813_0.gclass579_0.bool_0 = this.metronomeClicksToolStripMenuItem.Checked;
	}

	// Token: 0x06002CB1 RID: 11441 RVA: 0x0002203C File Offset: 0x0002023C
	private void signature44_Click(object sender, EventArgs e)
	{
		this.gclass572_0.gclass813_0.method_15((GEnum226)4);
	}

	// Token: 0x06002CB2 RID: 11442 RVA: 0x0002204F File Offset: 0x0002024F
	private void signature34_Click(object sender, EventArgs e)
	{
		this.gclass572_0.gclass813_0.method_15((GEnum226)3);
	}

	// Token: 0x06002CB3 RID: 11443 RVA: 0x00022062 File Offset: 0x00020262
	internal void method_13(GEnum226 genum226_0)
	{
		this.signature34.Checked = (genum226_0 == (GEnum226)3);
		this.signature44.Checked = (genum226_0 == (GEnum226)4);
	}

	// Token: 0x06002CB4 RID: 11444 RVA: 0x00022082 File Offset: 0x00020282
	private void addTimingToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.gclass813_0.method_17(true, null);
	}

	// Token: 0x06002CB5 RID: 11445 RVA: 0x00022096 File Offset: 0x00020296
	private void timingSetupToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.gclass813_0.method_2();
	}

	// Token: 0x06002CB6 RID: 11446 RVA: 0x000220A8 File Offset: 0x000202A8
	private void method_14()
	{
		this.gclass572_0.gclass813_0.method_17(false, null);
	}

	// Token: 0x06002CB7 RID: 11447 RVA: 0x000220BC File Offset: 0x000202BC
	private void method_15()
	{
		this.gclass572_0.gclass813_0.method_3((GEnum144)1);
	}

	// Token: 0x06002CB8 RID: 11448 RVA: 0x000220CF File Offset: 0x000202CF
	private void viewToolStripMenu_DropDownOpening(object sender, EventArgs e)
	{
		this.gridLevelToolStripMenuItem.Enabled = this.gclass572_0.method_21();
	}

	// Token: 0x06002CB9 RID: 11449 RVA: 0x000220E7 File Offset: 0x000202E7
	private void songSetupToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.method_42(true);
	}

	// Token: 0x06002CBA RID: 11450 RVA: 0x000220F5 File Offset: 0x000202F5
	private void showVideoToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.method_11(new GDelegate130(this.method_16));
	}

	// Token: 0x06002CBB RID: 11451 RVA: 0x00022109 File Offset: 0x00020309
	private void snakingSlidersToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.method_11(delegate
		{
			this.snakingSlidersToolStripMenuItem.Checked = !this.snakingSlidersToolStripMenuItem.Checked;
			GClass1486.gclass1491_66.method_1(this.snakingSlidersToolStripMenuItem.Checked);
		});
	}

	// Token: 0x06002CBC RID: 11452 RVA: 0x0002211D File Offset: 0x0002031D
	private void volumeToolStripMenuItem_Click(object sender, EventArgs e)
	{
		GClass1187.smethod_65(true);
		new VolumeDialog().Show(GClass1187.smethod_0());
		GClass1187.smethod_65(false);
	}

	// Token: 0x06002CBD RID: 11453 RVA: 0x0002213A File Offset: 0x0002033A
	private void audioRate25ToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.method_71(25.0);
	}

	// Token: 0x06002CBE RID: 11454 RVA: 0x00022150 File Offset: 0x00020350
	private void audioRate50ToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.method_71(50.0);
	}

	// Token: 0x06002CBF RID: 11455 RVA: 0x00022166 File Offset: 0x00020366
	private void audioRate75ToolStripMenuItem_Click(object sender, EventArgs e)
	{
		this.gclass572_0.method_71(75.0);
	}

	// Token: 0x06002CC0 RID: 11456 RVA: 0x0002217C File Offset: 0x0002037C
	private void method_16()
	{
		this.showVideoToolStripMenuItem.Checked = !this.showVideoToolStripMenuItem.Checked;
		GClass1486.gclass1491_63.method_1(this.showVideoToolStripMenuItem.Checked);
	}

	// Token: 0x06002CC1 RID: 11457 RVA: 0x000221AC File Offset: 0x000203AC
	private void method_17()
	{
		this.hitAnimationsToolStripMenuItem.Checked = !this.hitAnimationsToolStripMenuItem.Checked;
		GClass1486.gclass1491_67.method_1(this.hitAnimationsToolStripMenuItem.Checked);
	}

	// Token: 0x0400208D RID: 8333
	private GClass572 gclass572_0;

	// Token: 0x0400208E RID: 8334
	private IContainer icontainer_0;

	// Token: 0x0400208F RID: 8335
	private MenuStrip menuStrip1;

	// Token: 0x04002090 RID: 8336
	private ToolStripMenuItem fileToolStripMenu;

	// Token: 0x04002091 RID: 8337
	private ToolStripMenuItem editToolStripMenu;

	// Token: 0x04002092 RID: 8338
	private ToolStripMenuItem viewToolStripMenu;

	// Token: 0x04002093 RID: 8339
	private ToolStripMenuItem composeToolStripMenu;

	// Token: 0x04002094 RID: 8340
	private ToolStripMenuItem helpToolStripMenu;

	// Token: 0x04002095 RID: 8341
	private ToolStripMenuItem newToolStripMenuItem;

	// Token: 0x04002096 RID: 8342
	private ToolStripMenuItem loadToolStripMenuItem;

	// Token: 0x04002097 RID: 8343
	private ToolStripMenuItem saveToolStripMenuItem;

	// Token: 0x04002098 RID: 8344
	private ToolStripMenuItem exitToolStripMenuItem;

	// Token: 0x04002099 RID: 8345
	private ToolStripMenuItem cutToolStripMenuItem;

	// Token: 0x0400209A RID: 8346
	private ToolStripMenuItem copyToolStripMenuItem;

	// Token: 0x0400209B RID: 8347
	private ToolStripMenuItem pasteToolStripMenuItem;

	// Token: 0x0400209C RID: 8348
	private ToolStripMenuItem deleteToolStripMenuItem;

	// Token: 0x0400209D RID: 8349
	private ToolStripMenuItem selectAllToolStripMenuItem;

	// Token: 0x0400209E RID: 8350
	private ToolStripSeparator toolStripSeparator1;

	// Token: 0x0400209F RID: 8351
	private ToolStripMenuItem cloneToolStripMenuItem;

	// Token: 0x040020A0 RID: 8352
	private ToolStripSeparator toolStripSeparator2;

	// Token: 0x040020A1 RID: 8353
	private ToolStripMenuItem displayInlineHlpeToolStripMenuItem;

	// Token: 0x040020A2 RID: 8354
	private ToolStripMenuItem composeToolStripMenuItem;

	// Token: 0x040020A3 RID: 8355
	private ToolStripMenuItem designToolStripMenuItem;

	// Token: 0x040020A4 RID: 8356
	private ToolStripMenuItem timingToolStripMenuItem;

	// Token: 0x040020A5 RID: 8357
	private ToolStripMenuItem audioRateToolStripMenuItem;

	// Token: 0x040020A6 RID: 8358
	private ToolStripMenuItem audioRate25ToolStripMenuItem;

	// Token: 0x040020A7 RID: 8359
	private ToolStripMenuItem audioRate50ToolStripMenuItem;

	// Token: 0x040020A8 RID: 8360
	private ToolStripMenuItem audioRate75ToolStripMenuItem;

	// Token: 0x040020A9 RID: 8361
	private ToolStripMenuItem audioRate100ToolStripMenuItem;

	// Token: 0x040020AA RID: 8362
	private ToolStripMenuItem flipHorizontallyToolStripMenuItem;

	// Token: 0x040020AB RID: 8363
	private ToolStripMenuItem flipVerticallyToolStripMenuItem;

	// Token: 0x040020AC RID: 8364
	private ToolStripSeparator toolStripSeparator3;

	// Token: 0x040020AD RID: 8365
	private ToolStripMenuItem nudgeBackwardToolStripMenuItem;

	// Token: 0x040020AE RID: 8366
	private ToolStripMenuItem nudgeOneMeasureRightToolStripMenuItem;

	// Token: 0x040020AF RID: 8367
	private ToolStripMenuItem gridLevelToolStripMenuItem;

	// Token: 0x040020B0 RID: 8368
	private ToolStripMenuItem mostSparseToolStripMenuItem;

	// Token: 0x040020B1 RID: 8369
	private ToolStripMenuItem gridSize2ToolStripMenuItem;

	// Token: 0x040020B2 RID: 8370
	private ToolStripMenuItem gridSize3ToolStripMenuItem;

	// Token: 0x040020B3 RID: 8371
	private ToolStripMenuItem mostPreciseToolStripMenuItem;

	// Token: 0x040020B4 RID: 8372
	private ToolStripSeparator toolStripSeparator5;

	// Token: 0x040020B5 RID: 8373
	private ToolStripMenuItem beatSnappingToolStripMenuItem;

	// Token: 0x040020B6 RID: 8374
	private ToolStripMenuItem timingToolStripMenu;

	// Token: 0x040020B7 RID: 8375
	private ToolStripMenuItem bPMOffsetToolStripMenuItem;

	// Token: 0x040020B8 RID: 8376
	private ToolStripMenuItem snapDivisorToolStripMenuItem;

	// Token: 0x040020B9 RID: 8377
	private ToolStripMenuItem fullBeatsToolStripMenuItem;

	// Token: 0x040020BA RID: 8378
	private ToolStripMenuItem halfBeatsToolStripMenuItem;

	// Token: 0x040020BB RID: 8379
	private ToolStripMenuItem quarterBeatsToolStripMenuItem;

	// Token: 0x040020BC RID: 8380
	private ToolStripMenuItem eighthBeatsToolStripMenuItem;

	// Token: 0x040020BD RID: 8381
	private ToolStripMenuItem tripletsToolStripMenuItem;

	// Token: 0x040020BE RID: 8382
	private ToolStripSeparator toolStripSeparator6;

	// Token: 0x040020BF RID: 8383
	private ToolStripMenuItem addTimingPointToolStripMenuItem;

	// Token: 0x040020C0 RID: 8384
	private ToolStripMenuItem retimeCurrentPointToolStripMenuItem;

	// Token: 0x040020C1 RID: 8385
	private ToolStripMenuItem deleteTimingPointToolStripMenuItem;

	// Token: 0x040020C2 RID: 8386
	private ToolStripSeparator toolStripSeparator7;

	// Token: 0x040020C3 RID: 8387
	private ToolStripMenuItem resetAllTimingsToolStripMenuItem;

	// Token: 0x040020C4 RID: 8388
	private ToolStripMenuItem snapAllNotesToolStripMenuItem;

	// Token: 0x040020C5 RID: 8389
	private ToolStripSeparator toolStripSeparator8;

	// Token: 0x040020C6 RID: 8390
	private ToolStripMenuItem reverseSelectionToolStripMenuItem;

	// Token: 0x040020C7 RID: 8391
	private ToolStripMenuItem openToolStripMenuItem;

	// Token: 0x040020C8 RID: 8392
	private ToolStripMenuItem saveAsToolStripMenuItem;

	// Token: 0x040020C9 RID: 8393
	private ToolStripMenuItem packageForDistributionToolStripMenuItem;

	// Token: 0x040020CA RID: 8394
	private ToolStripMenuItem doubleTripletsToolStripMenuItem;

	// Token: 0x040020CB RID: 8395
	private ToolStripMenuItem rotateClockwiseToolStripMenuItem;

	// Token: 0x040020CC RID: 8396
	private ToolStripMenuItem rotateAnticlockwiseToolStripMenuItem;

	// Token: 0x040020CD RID: 8397
	internal ToolStripMenuItem menuItemUndo;

	// Token: 0x040020CE RID: 8398
	internal ToolStripMenuItem menuItemRedo;

	// Token: 0x040020CF RID: 8399
	private ToolStripSeparator toolStripSeparator9;

	// Token: 0x040020D0 RID: 8400
	private ToolStripMenuItem resnapAllNotesToolStripMenuItem;

	// Token: 0x040020D1 RID: 8401
	private ToolStripSeparator toolStripSeparator10;

	// Token: 0x040020D2 RID: 8402
	private ToolStripMenuItem setPreviewPointToCurrentPositionToolStripMenuItem;

	// Token: 0x040020D3 RID: 8403
	private ToolStripMenuItem recalculateSlidersToolStripMenuItem;

	// Token: 0x040020D4 RID: 8404
	private ToolStripMenuItem metronomeClicksToolStripMenuItem;

	// Token: 0x040020D5 RID: 8405
	private ToolStripMenuItem submitToolStripMenuItem;

	// Token: 0x040020D6 RID: 8406
	private ToolStripMenuItem timingSignatureToolStripMenuItem;

	// Token: 0x040020D7 RID: 8407
	private ToolStripMenuItem signature44;

	// Token: 0x040020D8 RID: 8408
	private ToolStripMenuItem signature34;

	// Token: 0x040020D9 RID: 8409
	private ToolStripMenuItem testBeatmapToolStripMenuItem;

	// Token: 0x040020DA RID: 8410
	private ToolStripMenuItem songSetupToolStripMenuItem;

	// Token: 0x040020DB RID: 8411
	private ToolStripSeparator toolStripSeparator12;

	// Token: 0x040020DC RID: 8412
	private ToolStripSeparator toolStripSeparator11;

	// Token: 0x040020DD RID: 8413
	private ToolStripMenuItem viewFAQToolStripMenuItem;

	// Token: 0x040020DE RID: 8414
	private ToolStripMenuItem webToolStripMenu;

	// Token: 0x040020DF RID: 8415
	private ToolStripMenuItem thisBeatmapsThreadToolStripMenuItem;

	// Token: 0x040020E0 RID: 8416
	private ToolStripMenuItem thisBeatmapsInformationPageToolStripMenuItem;

	// Token: 0x040020E1 RID: 8417
	private ToolStripMenuItem openSongFolder;

	// Token: 0x040020E2 RID: 8418
	private ToolStripSeparator toolStripSeparator13;

	// Token: 0x040020E3 RID: 8419
	private ToolStripMenuItem openOsuInNotepad;

	// Token: 0x040020E4 RID: 8420
	private ToolStripMenuItem resetSliderStripMenuItem;

	// Token: 0x040020E5 RID: 8421
	private ToolStripMenuItem rotationByToolStripMenuItem;

	// Token: 0x040020E6 RID: 8422
	private ToolStripMenuItem addTimingToolStripMenuItem;

	// Token: 0x040020E7 RID: 8423
	private ToolStripMenuItem timingSetupToolStripMenuItem;

	// Token: 0x040020E8 RID: 8424
	private ToolStripSeparator toolStripSeparator14;

	// Token: 0x040020E9 RID: 8425
	private ToolStripMenuItem resetAllSamplesToolStripMenuItem;

	// Token: 0x040020EA RID: 8426
	private ToolStripMenuItem openAiModToolStripMenuItem;

	// Token: 0x040020EB RID: 8427
	private ToolStripSeparator toolStripSeparator15;

	// Token: 0x040020EC RID: 8428
	private ToolStripMenuItem loadSoftToolStripMenuItem;

	// Token: 0x040020ED RID: 8429
	private ToolStripMenuItem designToolStripMenu;

	// Token: 0x040020EE RID: 8430
	private ToolStripMenuItem moveAllElementsInTimeToolStripMenuItem;

	// Token: 0x040020EF RID: 8431
	private ToolStripSeparator toolStripSeparator16;

	// Token: 0x040020F0 RID: 8432
	private ToolStripSeparator toolStripSeparator4;

	// Token: 0x040020F1 RID: 8433
	private ToolStripMenuItem extractMapPackageToolStripMenuItem;

	// Token: 0x040020F2 RID: 8434
	private ToolStripSeparator toolStripSeparator17;

	// Token: 0x040020F3 RID: 8435
	private ToolStripMenuItem resetComboColoursToolStripMenuItem;

	// Token: 0x040020F4 RID: 8436
	private ToolStripMenuItem resetBreaksToolStripMenuItem;

	// Token: 0x040020F5 RID: 8437
	private ToolStripMenuItem scaleByToolStripMenuItem;

	// Token: 0x040020F6 RID: 8438
	private ToolStripMenuItem openosbInNotepadToolStripMenuItem;

	// Token: 0x040020F7 RID: 8439
	private ToolStripMenuItem showVideoToolStripMenuItem;

	// Token: 0x040020F8 RID: 8440
	private ToolStripMenuItem togglePlaytestDimMenuItem;

	// Token: 0x040020F9 RID: 8441
	private ToolStripMenuItem polygonStripMenuItem;

	// Token: 0x040020FA RID: 8442
	private ToolStripMenuItem convertSliderToStreamToolStripMenuItem;

	// Token: 0x040020FB RID: 8443
	private ToolStripMenuItem enableLiveMappingModeToolStripMenuItem;

	// Token: 0x040020FC RID: 8444
	private ToolStripMenuItem sampleImportToolStripMenuItem;

	// Token: 0x040020FD RID: 8445
	private ToolStripMenuItem moveAllNotesToolStripMenuItem;

	// Token: 0x040020FE RID: 8446
	private ToolStripMenuItem importBMSToolStripMenuItem;

	// Token: 0x040020FF RID: 8447
	private ToolStripMenuItem bmsbmeToolStripMenuItem;

	// Token: 0x04002100 RID: 8448
	private ToolStripMenuItem totalLoadToolStripMenuItem;

	// Token: 0x04002101 RID: 8449
	private ToolStripMenuItem asReferenceToolStripMenuItem;

	// Token: 0x04002102 RID: 8450
	private ToolStripMenuItem autoToolStripMenuItem;

	// Token: 0x04002103 RID: 8451
	private ToolStripMenuItem showSampleNameToolStripMenuItem;

	// Token: 0x04002104 RID: 8452
	private ToolStripMenuItem volumeToolStripMenuItem;

	// Token: 0x04002105 RID: 8453
	private ToolStripMenuItem snakingSlidersToolStripMenuItem;

	// Token: 0x04002106 RID: 8454
	private ToolStripMenuItem hitAnimationsToolStripMenuItem;

	// Token: 0x04002107 RID: 8455
	private ToolStripMenuItem followPointsToolStripMenuItem;

	// Token: 0x04002108 RID: 8456
	private ToolStripMenuItem stackingToolStripMenuItem;

	// Token: 0x020005A3 RID: 1443
	[Serializable]
	public sealed class GClass805
	{
		// Token: 0x06002CE5 RID: 11493 RVA: 0x0002246E File Offset: 0x0002066E
		internal bool method_0(GClass1056 gclass1056_0)
		{
			return gclass1056_0.int_4 > 0;
		}

		// Token: 0x04002109 RID: 8457
		public static readonly EditorControl.GClass805 instance = new EditorControl.GClass805();

		// Token: 0x0400210A RID: 8458
		public static Predicate<GClass1056> cachedHasComboColourOffset;

		// Token: 0x0400210B RID: 8459
		public static Predicate<GClass634> cachedHasCustomFlag;
	}
}
