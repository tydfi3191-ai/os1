using System;
using System.Windows.Forms;

// Token: 0x02000A31 RID: 2609
public class InterProcessOsu : MarshalByRefObject
{
	// Token: 0x06004842 RID: 18498 RVA: 0x001D6A34 File Offset: 0x001D4C34
	public void HandleArguments(string string_0)
	{
		InterProcessOsu.GClass1319 handleArgumentsClosure = new InterProcessOsu.GClass1319();
		handleArgumentsClosure.string_0 = string_0;
		GClass1187.gclass621_0.Schedule(delegate()
		{
			GEnum113 genum = GClass1187.smethod_48(new string[]
			{
				handleArgumentsClosure.string_0
			});
			if (genum != GEnum113.Unknown)
			{
				if (GClass1187.bool_2 && GClass1187.smethod_0().Visible)
				{
					GClass1187.smethod_0().WindowState = FormWindowState.Normal;
					GClass1187.smethod_80();
				}
				GClass1187.SetMode(genum, true);
			}
		}, false);
	}

	// Token: 0x06004843 RID: 18499 RVA: 0x00032F56 File Offset: 0x00031156
	public bool WakeUp()
	{
		GClass1187.smethod_85(false);
		return true;
	}

	// Token: 0x06004844 RID: 18500 RVA: 0x00032F5F File Offset: 0x0003115F
	public void Quit()
	{
		GClass1313.smethod_2();
		GClass1187.gclass621_0.Schedule(delegate()
		{
			GClass1187.SetMode(GEnum113.Exit, false);
		}, true);
	}

	// Token: 0x06004845 RID: 18501 RVA: 0x001D6A78 File Offset: 0x001D4C78
	public InterProcessOsu.GClass1321 GetBulkClientData()
	{
		return new InterProcessOsu.GClass1321
		{
			Buffering = GClass1187.bool_9,
			AudioTime = this.GetCurrentTime(),
			ReplayTime = this.GetAvailableTime(),
			SpectatingID = this.GetSpectatingId(),
			Score = (this.lastScore = this.GetCurrentScore()),
			Mode = this.GetCurrentMode(),
			SkipCalculations = GClass1187.bool_10,
			BeatmapChecksum = ((GClass1507.smethod_4() == null) ? string.Empty : GClass1507.smethod_4().string_8),
			BeatmapId = ((GClass1507.smethod_4() == null) ? -1 : GClass1507.smethod_4().int_2),
			DimLevel = GClass635.int_2,
			MenuTime = GClass1519.int_4,
			AudioPlaying = !GClass1519.smethod_9(),
			LLastAction = GEnum187.Standard,
			LNextScoreSync = 0,
			LPlayerLoaded = (GClass567.gclass567_0 != null),
			LReplayMode = GClass1328.smethod_0(),
			LReplayStreaming = GClass1328.bool_16,
			LReplayFrame = GClass1328.int_1,
			LReplayToEnd = GClass1328.bool_17
		};
	}

	// Token: 0x06004846 RID: 18502 RVA: 0x00032F91 File Offset: 0x00031191
	public int GetCurrentTime()
	{
		return int.MaxValue;
	}

	// Token: 0x06004847 RID: 18503 RVA: 0x00032F91 File Offset: 0x00031191
	public int GetAvailableTime()
	{
		return int.MaxValue;
	}

	// Token: 0x06004848 RID: 18504 RVA: 0x00032F98 File Offset: 0x00031198
	public void ToggleClientBuffer()
	{
		if (GClass1187.bool_6)
		{
			GClass1187.gclass621_0.Schedule(new GDelegate130(InterProcessOsu.GClass1315.instance.method_0), false);
		}
	}

	// Token: 0x06004849 RID: 18505 RVA: 0x00032FBD File Offset: 0x000311BD
	public void ToggleSkipCalculations()
	{
		if (GClass1187.bool_6)
		{
			GClass1187.gclass621_0.Schedule(new GDelegate130(InterProcessOsu.GClass1315.instance.method_1), false);
		}
	}

	// Token: 0x0600484A RID: 18506 RVA: 0x001D6B8C File Offset: 0x001D4D8C
	public void SetMenuTime(int int_0)
	{
		InterProcessOsu.GClass1314 gclass = new InterProcessOsu.GClass1314();
		gclass.int_0 = int_0;
		if (GClass1187.bool_6 && GClass1187.genum102_0 == (GEnum102)2)
		{
			gclass.long_0 = GClass1187.stopwatch_0.ElapsedMilliseconds;
			GClass1187.gclass621_0.Schedule(new GDelegate130(gclass.method_0), false);
		}
	}

	// Token: 0x0600484B RID: 18507 RVA: 0x001D6BE0 File Offset: 0x001D4DE0
	public void SetSpectate(int int_0)
	{
		InterProcessOsu.GClass1316 gclass = new InterProcessOsu.GClass1316();
		gclass.int_0 = int_0;
		if (GClass1187.bool_6 && GClass1187.genum102_0 == (GEnum102)2)
		{
			GClass1187.gclass621_0.Schedule(new GDelegate130(gclass.method_0), false);
		}
	}

	// Token: 0x0600484C RID: 18508 RVA: 0x001D6C24 File Offset: 0x001D4E24
	public void SetBeatmap(string string_0)
	{
		InterProcessOsu.GClass1318 gclass = new InterProcessOsu.GClass1318();
		gclass.string_0 = string_0;
		if (GClass1187.bool_6 && GClass1187.genum102_0 == (GEnum102)2 && GClass1187.genum113_1 != GEnum113.Play)
		{
			GClass1187.gclass621_0.Schedule(new GDelegate130(gclass.method_0), false);
		}
	}

	// Token: 0x0600484D RID: 18509 RVA: 0x00032FE2 File Offset: 0x000311E2
	public void PlayAudio()
	{
		if (GClass1519.smethod_9())
		{
			GClass1187.gclass621_0.Schedule(new GDelegate130(InterProcessOsu.GClass1315.instance.method_2), false);
		}
	}

	// Token: 0x0600484E RID: 18510 RVA: 0x001D6C70 File Offset: 0x001D4E70
	public int GetCurrentScore()
	{
		if (!GClass1187.bool_6)
		{
			return 0;
		}
		GClass567 gclass567_ = GClass567.gclass567_0;
		if (gclass567_ != null && gclass567_.genum99_0 == (GEnum99)0)
		{
			return 0;
		}
		GClass934 gclass934_ = GClass567.gclass934_0;
		if (gclass934_ == null)
		{
			return this.lastScore;
		}
		if (!GClass567.bool_0)
		{
			return gclass934_.GetScore();
		}
		return 0;
	}

	// Token: 0x0600484F RID: 18511 RVA: 0x001D6CB8 File Offset: 0x001D4EB8
	public void SetUserDim(int int_0)
	{
		InterProcessOsu.GClass1320 gclass = new InterProcessOsu.GClass1320();
		gclass.int_0 = int_0;
		if (GClass1187.bool_6)
		{
			GClass1187.gclass621_0.Schedule(new GDelegate130(gclass.method_0), false);
		}
	}

	// Token: 0x06004850 RID: 18512 RVA: 0x00033007 File Offset: 0x00031207
	public GEnum113 GetCurrentMode()
	{
		GClass1313.int_0 = GClass1187.int_2;
		return GClass1187.genum113_1;
	}

	// Token: 0x06004851 RID: 18513 RVA: 0x00026CE5 File Offset: 0x00024EE5
	public int GetSpectatingId()
	{
		return -1;
	}

	// Token: 0x06004852 RID: 18514 RVA: 0x001D6CF4 File Offset: 0x001D4EF4
	public void ChangeMode(GEnum113 genum113_0)
	{
		InterProcessOsu.GClass1317 gclass = new InterProcessOsu.GClass1317();
		gclass.genum113_0 = genum113_0;
		if (GClass1187.bool_6)
		{
			GClass1187.gclass621_0.Schedule(new GDelegate130(gclass.method_0), false);
		}
	}

	// Token: 0x0400354C RID: 13644
	private int lastScore;

	// Token: 0x02000A32 RID: 2610
	public sealed class GClass1314
	{
		// Token: 0x06004854 RID: 18516 RVA: 0x001D6D30 File Offset: 0x001D4F30
		internal void method_0()
		{
			long num = GClass1187.stopwatch_0.ElapsedMilliseconds - this.long_0;
			if (GClass1187.genum113_1 == GEnum113.Menu)
			{
				GClass1519.smethod_3(this.int_0 + (int)num, false, true);
			}
		}

		// Token: 0x0400354D RID: 13645
		public long long_0;

		// Token: 0x0400354E RID: 13646
		public int int_0;
	}

	// Token: 0x02000A33 RID: 2611
	[Serializable]
	public sealed class GClass1315
	{
		// Token: 0x06004856 RID: 18518 RVA: 0x00033018 File Offset: 0x00031218
		internal void method_0()
		{
			GClass1187.bool_9 = !GClass1187.bool_9;
		}

		// Token: 0x06004857 RID: 18519 RVA: 0x00033027 File Offset: 0x00031227
		internal void method_1()
		{
			GClass1187.bool_10 = !GClass1187.bool_10;
		}

		// Token: 0x06004858 RID: 18520 RVA: 0x000205FD File Offset: 0x0001E7FD
		internal void method_2()
		{
			GClass1519.Pause();
		}

		// Token: 0x0400354F RID: 13647
		public static readonly InterProcessOsu.GClass1315 instance = new InterProcessOsu.GClass1315();

		// Token: 0x04003550 RID: 13648
		public static GDelegate130 voidDelegate;

		// Token: 0x04003551 RID: 13649
		public static GDelegate130 voidDelegate2;

		// Token: 0x04003552 RID: 13650
		public static GDelegate130 voidDelegate3;
	}

	// Token: 0x02000A34 RID: 2612
	public sealed class GClass1316
	{
		// Token: 0x0600485B RID: 18523 RVA: 0x00006E54 File Offset: 0x00005054
		internal void method_0()
		{
		}

		// Token: 0x04003553 RID: 13651
		public int int_0;
	}

	// Token: 0x02000A35 RID: 2613
	public sealed class GClass1317
	{
		// Token: 0x0600485D RID: 18525 RVA: 0x00033042 File Offset: 0x00031242
		internal void method_0()
		{
			GClass1187.SetMode(this.genum113_0, false);
		}

		// Token: 0x04003554 RID: 13652
		public GEnum113 genum113_0;
	}

	// Token: 0x02000A36 RID: 2614
	public sealed class GClass1318
	{
		// Token: 0x0600485F RID: 18527 RVA: 0x001D6D68 File Offset: 0x001D4F68
		internal void method_0()
		{
			GClass1051 gclass = GClass1507.smethod_7(this.string_0);
			if (gclass == null)
			{
				GClass1507.smethod_27(true);
				gclass = GClass1507.smethod_7(this.string_0);
			}
			if (GClass1507.smethod_4() != gclass && gclass != null)
			{
				GClass1507.SetCurrentBeatmap(gclass);
				GClass1519.smethod_105(GClass1507.smethod_4(), true, true, false);
			}
		}

		// Token: 0x04003555 RID: 13653
		public string string_0;
	}

	// Token: 0x02000A37 RID: 2615
	public sealed class GClass1319
	{
		// Token: 0x04003556 RID: 13654
		public string string_0;
	}

	// Token: 0x02000A38 RID: 2616
	public sealed class GClass1320
	{
		// Token: 0x06004862 RID: 18530 RVA: 0x00033050 File Offset: 0x00031250
		internal void method_0()
		{
			GClass635.int_2 = this.int_0;
		}

		// Token: 0x04003557 RID: 13655
		public int int_0;
	}

	// Token: 0x02000A39 RID: 2617
	[Serializable]
	public class GClass1321
	{
		// Token: 0x04003558 RID: 13656
		public bool Buffering;

		// Token: 0x04003559 RID: 13657
		public GEnum113 Mode;

		// Token: 0x0400355A RID: 13658
		public int SpectatingID;

		// Token: 0x0400355B RID: 13659
		public int Score;

		// Token: 0x0400355C RID: 13660
		public int AudioTime;

		// Token: 0x0400355D RID: 13661
		public int ReplayTime;

		// Token: 0x0400355E RID: 13662
		[NonSerialized]
		public bool pausedByAudioStop;

		// Token: 0x0400355F RID: 13663
		public bool SkipCalculations;

		// Token: 0x04003560 RID: 13664
		public string BeatmapChecksum;

		// Token: 0x04003561 RID: 13665
		public int BeatmapId;

		// Token: 0x04003562 RID: 13666
		public int DimLevel;

		// Token: 0x04003563 RID: 13667
		public int MenuTime;

		// Token: 0x04003564 RID: 13668
		public bool AudioPlaying;

		// Token: 0x04003565 RID: 13669
		public GEnum187 LLastAction;

		// Token: 0x04003566 RID: 13670
		public int LNextScoreSync;

		// Token: 0x04003567 RID: 13671
		public bool LReplayToEnd;

		// Token: 0x04003568 RID: 13672
		public bool LPlayerLoaded;

		// Token: 0x04003569 RID: 13673
		public bool LReplayMode;

		// Token: 0x0400356A RID: 13674
		public bool LReplayStreaming;

		// Token: 0x0400356B RID: 13675
		public int LReplayFrame;

		// Token: 0x0400356C RID: 13676
		[NonSerialized]
		public double stateTimeAtPoll;
	}
}
