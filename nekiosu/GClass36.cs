using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

// Token: 0x02000039 RID: 57
[ComVisible(false)]
public sealed class GClass36 : IDisposable
{
	// Token: 0x06000184 RID: 388 RVA: 0x00007433 File Offset: 0x00005633
	public GClass36(int int_0)
	{
		this.frameCount = int_0;
		this.frameTimesMs = new double[this.frameCount];
		this.frameBuffers = new byte[this.frameCount][];
		GClass37.av_register_all();
		this.isOpen = false;
	}

	// Token: 0x06000185 RID: 389 RVA: 0x00007470 File Offset: 0x00005670
	public bool Method9948()
	{
		return (this.readIndex > 0 && this.hasNewFrame) || this.endOfStream;
	}

	// Token: 0x06000186 RID: 390 RVA: 0x00040440 File Offset: 0x0003E640
	public double GetDuration()
	{
		long duration = this.videoStream.duration;
		if (duration < 0L)
		{
			return 36000000.0;
		}
		return (double)duration * this.timeBaseSeconds * 1000.0;
	}

	// Token: 0x06000187 RID: 391 RVA: 0x0000748B File Offset: 0x0000568B
	public int GetWidth()
	{
		return this.codecContext.width;
	}

	// Token: 0x06000188 RID: 392 RVA: 0x00007498 File Offset: 0x00005698
	public int GetHeight()
	{
		return this.codecContext.height;
	}

	// Token: 0x06000189 RID: 393 RVA: 0x000074A5 File Offset: 0x000056A5
	public double GetCurrentFrameTime()
	{
		return this.currentFrameTime;
	}

	// Token: 0x0600018A RID: 394 RVA: 0x000074AD File Offset: 0x000056AD
	private double GetStartTime()
	{
		return (double)(1000L * this.videoStream.start_time) * this.timeBaseSeconds;
	}

	// Token: 0x0600018B RID: 395 RVA: 0x000074CC File Offset: 0x000056CC
	public void Dispose()
	{
		this.ReleaseResources(true);
	}

	// Token: 0x0600018C RID: 396 RVA: 0x00040484 File Offset: 0x0003E684
	~GClass36()
	{
		this.ReleaseResources(false);
	}

	// Token: 0x0600018D RID: 397 RVA: 0x000404B4 File Offset: 0x0003E6B4
	public void ReleaseResources(bool bool_0)
	{
		if (this.disposed)
		{
			return;
		}
		this.disposed = true;
		if (!this.isOpen)
		{
			return;
		}
		if (this.thread != null)
		{
			this.thread.Abort();
			while (this.thread.IsAlive)
			{
				Thread.Sleep(10);
			}
		}
		try
		{
			Marshal.FreeHGlobal(this.packet);
			Marshal.FreeHGlobal(this.rgbBuffer);
		}
		catch
		{
		}
		try
		{
			GClass37.av_free(this.rgbFrame);
			GClass37.av_free(this.decodedFrame);
		}
		catch
		{
		}
		try
		{
			this.pinnedBytes.Free();
		}
		catch
		{
		}
		this.gotPicture = 0;
		try
		{
			GClass37.avcodec_close(this.codecContextPtr);
			GClass37.av_close_input_file(this.formatContextPtr);
		}
		catch
		{
		}
	}

	// Token: 0x0600018E RID: 398 RVA: 0x000405A4 File Offset: 0x0003E7A4
	public bool Method9955(string string_0)
	{
		FileStream stream_ = File.OpenRead(string_0);
		this.OpenStream(stream_);
		return true;
	}

	// Token: 0x0600018F RID: 399 RVA: 0x000405C4 File Offset: 0x0003E7C4
	public bool Method9955(byte[] byte_0)
	{
		if (byte_0 == null || byte_0.Length == 0)
		{
			return false;
		}
		this.pinnedBytes = GCHandle.Alloc(byte_0, GCHandleType.Pinned);
		IntPtr intPtr = this.pinnedBytes.AddrOfPinnedObject();
		if (this.isOpen)
		{
			return false;
		}
		this.isOpen = true;
		string string_ = "memory:" + intPtr.ToString() + "|" + byte_0.Length.ToString();
		if (GClass37.av_open_input_file(out this.formatContextPtr, string_, IntPtr.Zero, byte_0.Length, IntPtr.Zero) != 0)
		{
			throw new Exception("Couldn't open input file");
		}
		if (GClass37.av_find_stream_info(this.formatContextPtr) < 0)
		{
			throw new Exception("Couldn't find stream info");
		}
		GClass37.dump_format(this.formatContextPtr, 0, string_, 0);
		this.formatContext = (GClass37.GStruct24)Marshal.PtrToStructure(this.formatContextPtr, typeof(GClass37.GStruct24));
		this.videoStreamIndex = -1;
		int nb_streams = this.formatContext.nb_streams;
		int i = 0;
		while (i < nb_streams)
		{
			GClass37.GStruct28 gstruct = (GClass37.GStruct28)Marshal.PtrToStructure(this.formatContext.streams[i], typeof(GClass37.GStruct28));
			GClass37.GStruct23 gstruct2 = (GClass37.GStruct23)Marshal.PtrToStructure(gstruct.codec, typeof(GClass37.GStruct23));
			if (gstruct2.codec_type != GClass37.GEnum8.CODEC_TYPE_VIDEO)
			{
				i++;
			}
			else
			{
				this.videoStreamIndex = i;
				this.videoStream = gstruct;
				this.codecContext = gstruct2;
				this.codecContextPtr = this.videoStream.codec;
				IL_15F:
				if (this.videoStreamIndex == -1)
				{
					throw new Exception("couldn't find video stream");
				}
				this.timeBaseSeconds = GClass37.Method14387(this.videoStream.time_base);
				this.decoder = GClass37.avcodec_find_decoder(this.codecContext.codec_id);
				if (this.decoder == IntPtr.Zero)
				{
					throw new Exception("couldn't find decoder");
				}
				if (GClass37.avcodec_open(this.codecContextPtr, this.decoder) < 0)
				{
					throw new Exception("couldn't open codec");
				}
				this.decodedFrame = GClass37.avcodec_alloc_frame();
				this.rgbFrame = GClass37.avcodec_alloc_frame();
				if (this.rgbFrame == IntPtr.Zero)
				{
					throw new Exception("couldn't allocate RGB frame");
				}
				int cb = GClass37.avpicture_get_size(6, this.codecContext.width, this.codecContext.height);
				this.rgbBuffer = Marshal.AllocHGlobal(cb);
				GClass37.avpicture_fill(this.rgbFrame, this.rgbBuffer, 6, this.codecContext.width, this.codecContext.height);
				this.packet = Marshal.AllocHGlobal(57);
				for (int j = 0; j < this.frameCount; j++)
				{
					this.frameBuffers[j] = new byte[this.GetWidth() * this.GetHeight() * 4];
				}
				this.thread = new Thread(new ThreadStart(this.DecodeFrames));
				this.thread.IsBackground = true;
				this.thread.Start();
				return true;
			}
		}
		goto IL_15F;
	}

	// Token: 0x06000190 RID: 400 RVA: 0x000408A4 File Offset: 0x0003EAA4
	private unsafe static void SwapRedAndBlue(byte[] byte_0, int int_0)
	{
		fixed (byte* ptr = &byte_0[0])
		{
			byte* ptr3;
			byte* ptr2 = (ptr3 = ptr) + int_0;
			while (ptr3 < ptr2)
			{
				*(int*)ptr3 = ((int)ptr3[2] | (int)ptr3[1] << 8 | (int)(*ptr3) << 16 | (int)ptr3[3] << 24);
				ptr3 += 4;
			}
		}
	}

	// Token: 0x06000191 RID: 401 RVA: 0x000408E8 File Offset: 0x0003EAE8
	private void DecodeFrames()
	{
		try
		{
			for (;;)
			{
				this.hasNewFrame = false;
				lock (this)
				{
					while (this.writeIndex - this.readIndex < this.frameCount && !(this.endOfStream = (GClass37.av_read_frame(this.formatContextPtr, this.packet) < 0)))
					{
						if (Marshal.ReadInt32(this.packet, 24) == this.videoStreamIndex)
						{
							double num = (double)Marshal.ReadInt64(this.packet, 8);
							IntPtr intptr_ = Marshal.ReadIntPtr(this.packet, 16);
							int int_ = Marshal.ReadInt32(this.packet, 20);
							GClass37.avcodec_decode_video(this.codecContextPtr, this.decodedFrame, ref this.gotPicture, intptr_, int_);
							if (this.gotPicture != 0 && Marshal.ReadIntPtr(this.packet, 16) != IntPtr.Zero && GClass37.img_convert(this.rgbFrame, 6, this.decodedFrame, (int)this.codecContext.pix_fmt, this.codecContext.width, this.codecContext.height) == 0)
							{
								byte[] array = this.frameBuffers[this.writeIndex % this.frameCount];
								Marshal.Copy(Marshal.ReadIntPtr(this.rgbFrame), array, 0, array.Length);
								this.frameTimesMs[this.writeIndex % this.frameCount] = (num - (double)this.videoStream.start_time) * this.timeBaseSeconds * 1000.0;
								GClass36.SwapRedAndBlue(array, array.Length);
								this.writeIndex++;
								this.lastDecodedTimestamp = num;
								this.hasNewFrame = true;
							}
						}
					}
					goto IL_1B0;
				}
				IL_1A4:
				Thread.Sleep(15);
				continue;
				IL_1B0:
				if (!this.hasNewFrame)
				{
					goto IL_1A4;
				}
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (Exception ex)
		{
			using (StreamWriter streamWriter = File.CreateText("video-debug.txt"))
			{
				streamWriter.WriteLine(ex.ToString());
			}
		}
	}

	// Token: 0x06000192 RID: 402 RVA: 0x00040B48 File Offset: 0x0003ED48
	public bool OpenStream(Stream stream_0)
	{
		byte[] array = new byte[stream_0.Length];
		stream_0.Read(array, 0, (int)stream_0.Length);
		return this.Method9955(array);
	}

	// Token: 0x06000193 RID: 403 RVA: 0x00040B7C File Offset: 0x0003ED7C
	public byte[] GetFrame(int int_0)
	{
		while (this.readIndex < this.writeIndex - 1 && this.frameTimesMs[(this.readIndex + 1) % this.frameCount] <= (double)int_0)
		{
			this.readIndex++;
		}
		if (this.readIndex < this.writeIndex && !this.endOfStream)
		{
			this.currentFrameTime = this.frameTimesMs[this.readIndex % this.frameCount];
			return this.frameBuffers[this.readIndex % this.frameCount];
		}
		return null;
	}

	// Token: 0x06000194 RID: 404 RVA: 0x00040C0C File Offset: 0x0003EE0C
	public void SeekTo(int int_0)
	{
		lock (this)
		{
			int int_ = 0;
			double num = (double)int_0 / 1000.0 / this.timeBaseSeconds + (double)this.videoStream.start_time;
			if (num < this.lastDecodedTimestamp)
			{
				int_ = 1;
			}
			GClass37.av_seek_frame(this.formatContextPtr, this.videoStreamIndex, (long)num, int_);
			this.readIndex = 0;
			this.writeIndex = 0;
		}
	}

	// Token: 0x0400008F RID: 143
	private IntPtr rgbBuffer;

	// Token: 0x04000090 RID: 144
	public int frameCount;

	// Token: 0x04000091 RID: 145
	private GClass37.GStruct23 codecContext;

	// Token: 0x04000092 RID: 146
	private double currentFrameTime;

	// Token: 0x04000093 RID: 147
	private Thread thread;

	// Token: 0x04000094 RID: 148
	private GClass37.GStruct24 formatContext;

	// Token: 0x04000095 RID: 149
	public double timeBaseSeconds;

	// Token: 0x04000096 RID: 150
	private int gotPicture;

	// Token: 0x04000097 RID: 151
	private bool disposed;

	// Token: 0x04000098 RID: 152
	private double lastDecodedTimestamp;

	// Token: 0x04000099 RID: 153
	private IntPtr packet;

	// Token: 0x0400009A RID: 154
	private IntPtr decoder;

	// Token: 0x0400009B RID: 155
	private IntPtr codecContextPtr;

	// Token: 0x0400009C RID: 156
	private IntPtr formatContextPtr;

	// Token: 0x0400009D RID: 157
	private IntPtr decodedFrame;

	// Token: 0x0400009E RID: 158
	private IntPtr rgbFrame;

	// Token: 0x0400009F RID: 159
	private GClass37.GStruct28 videoStream;

	// Token: 0x040000A0 RID: 160
	private GCHandle pinnedBytes;

	// Token: 0x040000A1 RID: 161
	private bool isOpen;

	// Token: 0x040000A2 RID: 162
	private int videoStreamIndex;

	// Token: 0x040000A3 RID: 163
	private double[] frameTimesMs;

	// Token: 0x040000A4 RID: 164
	private byte[][] frameBuffers;

	// Token: 0x040000A5 RID: 165
	private bool endOfStream;

	// Token: 0x040000A6 RID: 166
	private int writeIndex;

	// Token: 0x040000A7 RID: 167
	private int readIndex;

	// Token: 0x040000A8 RID: 168
	private bool hasNewFrame;

	// Token: 0x0200003A RID: 58
	// (Invoke) Token: 0x06000196 RID: 406
	public delegate void GDelegate2();
}
