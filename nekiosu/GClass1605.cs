using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Win32.SafeHandles;

// Token: 0x02000C52 RID: 3154
[ComVisible(false)]
public sealed class GClass1605 : IDisposable
{
	// Token: 0x0600548A RID: 21642 RVA: 0x00210494 File Offset: 0x0020E694
	public GClass1605()
	{
	}

	// Token: 0x0600548B RID: 21643 RVA: 0x002104FC File Offset: 0x0020E6FC
	internal GClass1605(string string_1)
	{
		this.string_0 = string_1;
	}

	// Token: 0x0600548C RID: 21644 RVA: 0x0003A0ED File Offset: 0x000382ED
	public void method_0()
	{
		if (string.IsNullOrEmpty(this.string_0))
		{
			GClass1605.smethod_0(new GClass1605.GDelegate138(this.method_1));
			return;
		}
		this.method_2(this.string_0);
	}

	// Token: 0x0600548D RID: 21645 RVA: 0x00210568 File Offset: 0x0020E768
	internal static void smethod_0(GClass1605.GDelegate138 gdelegate138_0)
	{
		int num = 0;
		bool flag = false;
		Guid guid;
		GClass1592.HidD_GetHidGuid(out guid);
		IntPtr intptr_ = GClass1592.SetupDiGetClassDevs(ref guid, null, IntPtr.Zero, 16U);
		GClass1592.GStruct171 gstruct = default(GClass1592.GStruct171);
		gstruct.int_0 = Marshal.SizeOf(gstruct);
		while (GClass1592.SetupDiEnumDeviceInterfaces(intptr_, IntPtr.Zero, ref guid, num, ref gstruct))
		{
			uint uint_;
			GClass1592.SetupDiGetDeviceInterfaceDetail(intptr_, ref gstruct, IntPtr.Zero, 0U, out uint_, IntPtr.Zero);
			GClass1592.GStruct170 gstruct2 = new GClass1592.GStruct170
			{
				uint_0 = ((IntPtr.Size == 8) ? 8U : 5U)
			};
			if (!GClass1592.SetupDiGetDeviceInterfaceDetail(intptr_, ref gstruct, ref gstruct2, uint_, out uint_, IntPtr.Zero))
			{
				throw new GException11("SetupDiGetDeviceInterfaceDetail failed on index " + num.ToString());
			}
			SafeFileHandle safeFileHandle = GClass1592.CreateFile(gstruct2.string_0, FileAccess.ReadWrite, FileShare.ReadWrite, IntPtr.Zero, FileMode.Open, (GClass1592.GEnum246)1073741824U, IntPtr.Zero);
			GClass1592.GStruct168 gstruct3 = default(GClass1592.GStruct168);
			gstruct3.int_0 = Marshal.SizeOf(gstruct3);
			if (GClass1592.HidD_GetAttributes(safeFileHandle.DangerousGetHandle(), ref gstruct3) && gstruct3.short_0 == 1406 && gstruct3.short_1 == 774)
			{
				flag = true;
				if (!gdelegate138_0(gstruct2.string_0))
				{
					break;
				}
			}
			safeFileHandle.Close();
			num++;
		}
		GClass1592.SetupDiDestroyDeviceInfoList(intptr_);
		if (!flag)
		{
			throw new GException23("No Wiimotes found in HID device list.");
		}
	}

	// Token: 0x0600548E RID: 21646 RVA: 0x0003A11A File Offset: 0x0003831A
	private bool method_1(string string_1)
	{
		this.string_0 = string_1;
		this.method_2(this.string_0);
		return false;
	}

	// Token: 0x0600548F RID: 21647 RVA: 0x002106C4 File Offset: 0x0020E8C4
	private void method_2(string string_1)
	{
		this.safeFileHandle_0 = GClass1592.CreateFile(string_1, FileAccess.ReadWrite, FileShare.ReadWrite, IntPtr.Zero, FileMode.Open, (GClass1592.GEnum246)1073741824U, IntPtr.Zero);
		GClass1592.GStruct168 gstruct = default(GClass1592.GStruct168);
		gstruct.int_0 = Marshal.SizeOf(gstruct);
		if (GClass1592.HidD_GetAttributes(this.safeFileHandle_0.DangerousGetHandle(), ref gstruct))
		{
			if (gstruct.short_0 == 1406)
			{
				if (gstruct.short_1 == 774)
				{
					this.fileStream_0 = new FileStream(this.safeFileHandle_0, FileAccess.ReadWrite, 22, true);
					this.method_3();
					try
					{
						this.method_14();
					}
					catch
					{
						this.bool_0 = true;
						this.method_14();
					}
					this.method_19();
					return;
				}
			}
			this.safeFileHandle_0.Close();
			throw new GException11("Attempted to open a non-Wiimote device.");
		}
	}

	// Token: 0x06005490 RID: 21648 RVA: 0x0003A130 File Offset: 0x00038330
	public void Disconnect()
	{
		if (this.fileStream_0 != null)
		{
			this.fileStream_0.Close();
		}
		if (this.safeFileHandle_0 != null)
		{
			this.safeFileHandle_0.Close();
		}
	}

	// Token: 0x06005491 RID: 21649 RVA: 0x0021079C File Offset: 0x0020E99C
	private void method_3()
	{
		if (this.fileStream_0 != null && this.fileStream_0.CanRead)
		{
			byte[] array = new byte[22];
			this.fileStream_0.BeginRead(array, 0, 22, new AsyncCallback(this.method_4), array);
		}
	}

	// Token: 0x06005492 RID: 21650 RVA: 0x002107E4 File Offset: 0x0020E9E4
	private void method_4(IAsyncResult iasyncResult_0)
	{
		byte[] byte_ = (byte[])iasyncResult_0.AsyncState;
		try
		{
			this.fileStream_0.EndRead(iasyncResult_0);
			if (this.method_5(byte_) && this.eventHandler_0 != null)
			{
				this.eventHandler_0(this, new GEventArgs2(this.gclass469_0));
			}
			this.method_3();
		}
		catch (OperationCanceledException)
		{
		}
	}

	// Token: 0x06005493 RID: 21651 RVA: 0x00210850 File Offset: 0x0020EA50
	private bool method_5(byte[] byte_2)
	{
		GEnum61 genum = (GEnum61)byte_2[0];
		switch (genum)
		{
		case (GEnum61)32:
		{
			this.method_7(byte_2);
			this.gclass469_0.BatteryRaw = byte_2[6];
			this.gclass469_0.Battery = 4800f * ((float)byte_2[6] / 48f) / 192f;
			this.gclass469_0.LEDState.LED1 = ((byte_2[3] & 16) > 0);
			this.gclass469_0.LEDState.LED2 = ((byte_2[3] & 32) > 0);
			this.gclass469_0.LEDState.LED3 = ((byte_2[3] & 64) > 0);
			this.gclass469_0.LEDState.LED4 = ((byte_2[3] & 128) > 0);
			bool flag = (byte_2[3] & 2) > 0;
			if (this.gclass469_0.Extension != flag)
			{
				this.gclass469_0.Extension = flag;
				if (flag)
				{
					this.method_3();
					this.method_6();
				}
				else
				{
					this.gclass469_0.ExtensionType = GEnum105.None;
				}
				if (this.eventHandler_1 != null && this.gclass469_0.ExtensionType != GEnum105.BalanceBoard)
				{
					this.eventHandler_1(this, new GEventArgs3(this.gclass469_0.ExtensionType, this.gclass469_0.Extension));
				}
			}
			this.autoResetEvent_2.Set();
			break;
		}
		case (GEnum61)33:
			this.method_7(byte_2);
			this.method_12(byte_2);
			break;
		case (GEnum61)34:
			this.autoResetEvent_1.Set();
			break;
		default:
			switch (genum)
			{
			case (GEnum61)48:
				this.method_7(byte_2);
				return true;
			case (GEnum61)49:
				this.method_7(byte_2);
				this.method_8(byte_2);
				return true;
			case (GEnum61)51:
				this.method_7(byte_2);
				this.method_8(byte_2);
				this.method_9(byte_2);
				return true;
			case (GEnum61)52:
				this.method_7(byte_2);
				this.method_10(byte_2, 3);
				return true;
			case (GEnum61)53:
				this.method_7(byte_2);
				this.method_8(byte_2);
				this.method_10(byte_2, 6);
				return true;
			case (GEnum61)55:
				this.method_7(byte_2);
				this.method_8(byte_2);
				this.method_9(byte_2);
				this.method_10(byte_2, 16);
				return true;
			}
			return false;
		}
		return true;
	}

	// Token: 0x06005494 RID: 21652 RVA: 0x00210A84 File Offset: 0x0020EC84
	private void method_6()
	{
		this.method_25(77857008, 85);
		this.method_25(77857019, 0);
		this.method_3();
		byte[] array = this.method_24(77857018, 6);
		long num = (long)((ulong)array[0] << 40 | (ulong)array[1] << 32 | (ulong)array[2] << 24 | (ulong)array[3] << 16 | (ulong)array[4] << 8 | (ulong)array[5]);
		GEnum105 genum = (GEnum105)num;
		if (genum <= GEnum105.Guitar)
		{
			if (genum <= GEnum105.Nunchuk)
			{
				if (genum != GEnum105.None)
				{
					if (genum != GEnum105.Nunchuk)
					{
						goto IL_102;
					}
					goto IL_11E;
				}
			}
			else
			{
				if (genum != GEnum105.ClassicController && genum != GEnum105.Guitar)
				{
					goto IL_102;
				}
				goto IL_11E;
			}
		}
		else if (genum <= GEnum105.BalanceBoard)
		{
			if (genum != GEnum105.TaikoDrum && genum != GEnum105.BalanceBoard)
			{
				goto IL_102;
			}
			goto IL_11E;
		}
		else
		{
			if (genum == GEnum105.Drums)
			{
				goto IL_11E;
			}
			if (genum != GEnum105.ParitallyInserted)
			{
				goto IL_102;
			}
		}
		this.gclass469_0.Extension = false;
		this.gclass469_0.ExtensionType = GEnum105.None;
		return;
		IL_102:
		throw new GException11("Unknown extension controller found: " + num.ToString("x"));
		IL_11E:
		this.gclass469_0.ExtensionType = (GEnum105)num;
		this.method_15((GEnum61)52, true);
		GEnum105 extensionType = this.gclass469_0.ExtensionType;
		if (extensionType == GEnum105.Nunchuk)
		{
			array = this.method_24(77856800, 16);
			this.gclass469_0.NunchukState.CalibrationInfo.AccelCalibration.X0 = array[0];
			this.gclass469_0.NunchukState.CalibrationInfo.AccelCalibration.Y0 = array[1];
			this.gclass469_0.NunchukState.CalibrationInfo.AccelCalibration.Z0 = array[2];
			this.gclass469_0.NunchukState.CalibrationInfo.AccelCalibration.XG = array[4];
			this.gclass469_0.NunchukState.CalibrationInfo.AccelCalibration.YG = array[5];
			this.gclass469_0.NunchukState.CalibrationInfo.AccelCalibration.ZG = array[6];
			this.gclass469_0.NunchukState.CalibrationInfo.MaxX = array[8];
			this.gclass469_0.NunchukState.CalibrationInfo.MinX = array[9];
			this.gclass469_0.NunchukState.CalibrationInfo.MidX = array[10];
			this.gclass469_0.NunchukState.CalibrationInfo.MaxY = array[11];
			this.gclass469_0.NunchukState.CalibrationInfo.MinY = array[12];
			this.gclass469_0.NunchukState.CalibrationInfo.MidY = array[13];
			return;
		}
		if (extensionType == GEnum105.ClassicController)
		{
			array = this.method_24(77856800, 16);
			this.gclass469_0.ClassicControllerState.CalibrationInfo.MaxXL = (byte)(array[0] >> 2);
			this.gclass469_0.ClassicControllerState.CalibrationInfo.MinXL = (byte)(array[1] >> 2);
			this.gclass469_0.ClassicControllerState.CalibrationInfo.MidXL = (byte)(array[2] >> 2);
			this.gclass469_0.ClassicControllerState.CalibrationInfo.MaxYL = (byte)(array[3] >> 2);
			this.gclass469_0.ClassicControllerState.CalibrationInfo.MinYL = (byte)(array[4] >> 2);
			this.gclass469_0.ClassicControllerState.CalibrationInfo.MidYL = (byte)(array[5] >> 2);
			this.gclass469_0.ClassicControllerState.CalibrationInfo.MaxXR = (byte)(array[6] >> 3);
			this.gclass469_0.ClassicControllerState.CalibrationInfo.MinXR = (byte)(array[7] >> 3);
			this.gclass469_0.ClassicControllerState.CalibrationInfo.MidXR = (byte)(array[8] >> 3);
			this.gclass469_0.ClassicControllerState.CalibrationInfo.MaxYR = (byte)(array[9] >> 3);
			this.gclass469_0.ClassicControllerState.CalibrationInfo.MinYR = (byte)(array[10] >> 3);
			this.gclass469_0.ClassicControllerState.CalibrationInfo.MidYR = (byte)(array[11] >> 3);
			this.gclass469_0.ClassicControllerState.CalibrationInfo.MinTriggerL = 0;
			this.gclass469_0.ClassicControllerState.CalibrationInfo.MaxTriggerL = 31;
			this.gclass469_0.ClassicControllerState.CalibrationInfo.MinTriggerR = 0;
			this.gclass469_0.ClassicControllerState.CalibrationInfo.MaxTriggerR = 31;
			return;
		}
		if (extensionType != GEnum105.BalanceBoard)
		{
			return;
		}
		array = this.method_24(77856800, 32);
		this.gclass469_0.BalanceBoardState.CalibrationInfo.Kg0.TopRight = (short)((int)array[4] << 8 | (int)array[5]);
		this.gclass469_0.BalanceBoardState.CalibrationInfo.Kg0.BottomRight = (short)((int)array[6] << 8 | (int)array[7]);
		this.gclass469_0.BalanceBoardState.CalibrationInfo.Kg0.TopLeft = (short)((int)array[8] << 8 | (int)array[9]);
		this.gclass469_0.BalanceBoardState.CalibrationInfo.Kg0.BottomLeft = (short)((int)array[10] << 8 | (int)array[11]);
		this.gclass469_0.BalanceBoardState.CalibrationInfo.Kg17.TopRight = (short)((int)array[12] << 8 | (int)array[13]);
		this.gclass469_0.BalanceBoardState.CalibrationInfo.Kg17.BottomRight = (short)((int)array[14] << 8 | (int)array[15]);
		this.gclass469_0.BalanceBoardState.CalibrationInfo.Kg17.TopLeft = (short)((int)array[16] << 8 | (int)array[17]);
		this.gclass469_0.BalanceBoardState.CalibrationInfo.Kg17.BottomLeft = (short)((int)array[18] << 8 | (int)array[19]);
		this.gclass469_0.BalanceBoardState.CalibrationInfo.Kg34.TopRight = (short)((int)array[20] << 8 | (int)array[21]);
		this.gclass469_0.BalanceBoardState.CalibrationInfo.Kg34.BottomRight = (short)((int)array[22] << 8 | (int)array[23]);
		this.gclass469_0.BalanceBoardState.CalibrationInfo.Kg34.TopLeft = (short)((int)array[24] << 8 | (int)array[25]);
		this.gclass469_0.BalanceBoardState.CalibrationInfo.Kg34.BottomLeft = (short)((int)array[26] << 8 | (int)array[27]);
	}

	// Token: 0x06005495 RID: 21653 RVA: 0x002110D0 File Offset: 0x0020F2D0
	private void method_7(byte[] byte_2)
	{
		this.gclass469_0.ButtonState.A = ((byte_2[2] & 8) > 0);
		this.gclass469_0.ButtonState.B = ((byte_2[2] & 4) > 0);
		this.gclass469_0.ButtonState.Minus = ((byte_2[2] & 16) > 0);
		this.gclass469_0.ButtonState.Home = ((byte_2[2] & 128) > 0);
		this.gclass469_0.ButtonState.Plus = ((byte_2[1] & 16) > 0);
		this.gclass469_0.ButtonState.One = ((byte_2[2] & 2) > 0);
		this.gclass469_0.ButtonState.Two = ((byte_2[2] & 1) > 0);
		this.gclass469_0.ButtonState.Up = ((byte_2[1] & 8) > 0);
		this.gclass469_0.ButtonState.Down = ((byte_2[1] & 4) > 0);
		this.gclass469_0.ButtonState.Left = ((byte_2[1] & 1) > 0);
		this.gclass469_0.ButtonState.Right = ((byte_2[1] & 2) > 0);
	}

	// Token: 0x06005496 RID: 21654 RVA: 0x002111EC File Offset: 0x0020F3EC
	private void method_8(byte[] byte_2)
	{
		this.gclass469_0.AccelState.RawValues.X = (int)byte_2[3];
		this.gclass469_0.AccelState.RawValues.Y = (int)byte_2[4];
		this.gclass469_0.AccelState.RawValues.Z = (int)byte_2[5];
		this.gclass469_0.AccelState.Values.X = ((float)this.gclass469_0.AccelState.RawValues.X - (float)this.gclass469_0.AccelCalibrationInfo.X0) / ((float)this.gclass469_0.AccelCalibrationInfo.XG - (float)this.gclass469_0.AccelCalibrationInfo.X0);
		this.gclass469_0.AccelState.Values.Y = ((float)this.gclass469_0.AccelState.RawValues.Y - (float)this.gclass469_0.AccelCalibrationInfo.Y0) / ((float)this.gclass469_0.AccelCalibrationInfo.YG - (float)this.gclass469_0.AccelCalibrationInfo.Y0);
		this.gclass469_0.AccelState.Values.Z = ((float)this.gclass469_0.AccelState.RawValues.Z - (float)this.gclass469_0.AccelCalibrationInfo.Z0) / ((float)this.gclass469_0.AccelCalibrationInfo.ZG - (float)this.gclass469_0.AccelCalibrationInfo.Z0);
	}

	// Token: 0x06005497 RID: 21655 RVA: 0x00211364 File Offset: 0x0020F564
	private void method_9(byte[] byte_2)
	{
		this.gclass469_0.IRState.IRSensors[0].RawPosition.X = ((int)byte_2[6] | (byte_2[8] >> 4 & 3) << 8);
		this.gclass469_0.IRState.IRSensors[0].RawPosition.Y = ((int)byte_2[7] | (byte_2[8] >> 6 & 3) << 8);
		GEnum107 mode = this.gclass469_0.IRState.Mode;
		if (mode != GEnum107.Basic)
		{
			if (mode == GEnum107.Extended)
			{
				this.gclass469_0.IRState.IRSensors[1].RawPosition.X = ((int)byte_2[9] | (byte_2[11] >> 4 & 3) << 8);
				this.gclass469_0.IRState.IRSensors[1].RawPosition.Y = ((int)byte_2[10] | (byte_2[11] >> 6 & 3) << 8);
				this.gclass469_0.IRState.IRSensors[2].RawPosition.X = ((int)byte_2[12] | (byte_2[14] >> 4 & 3) << 8);
				this.gclass469_0.IRState.IRSensors[2].RawPosition.Y = ((int)byte_2[13] | (byte_2[14] >> 6 & 3) << 8);
				this.gclass469_0.IRState.IRSensors[3].RawPosition.X = ((int)byte_2[15] | (byte_2[17] >> 4 & 3) << 8);
				this.gclass469_0.IRState.IRSensors[3].RawPosition.Y = ((int)byte_2[16] | (byte_2[17] >> 6 & 3) << 8);
				this.gclass469_0.IRState.IRSensors[0].Size = (int)(byte_2[8] & 15);
				this.gclass469_0.IRState.IRSensors[1].Size = (int)(byte_2[11] & 15);
				this.gclass469_0.IRState.IRSensors[2].Size = (int)(byte_2[14] & 15);
				this.gclass469_0.IRState.IRSensors[3].Size = (int)(byte_2[17] & 15);
				this.gclass469_0.IRState.IRSensors[0].Found = (byte_2[6] != byte.MaxValue || byte_2[7] != byte.MaxValue || byte_2[8] != byte.MaxValue);
				this.gclass469_0.IRState.IRSensors[1].Found = (byte_2[9] != byte.MaxValue || byte_2[10] != byte.MaxValue || byte_2[11] != byte.MaxValue);
				this.gclass469_0.IRState.IRSensors[2].Found = (byte_2[12] != byte.MaxValue || byte_2[13] != byte.MaxValue || byte_2[14] != byte.MaxValue);
				this.gclass469_0.IRState.IRSensors[3].Found = (byte_2[15] != byte.MaxValue || byte_2[16] != byte.MaxValue || byte_2[17] != byte.MaxValue);
			}
		}
		else
		{
			this.gclass469_0.IRState.IRSensors[1].RawPosition.X = ((int)byte_2[9] | (int)(byte_2[8] & 3) << 8);
			this.gclass469_0.IRState.IRSensors[1].RawPosition.Y = ((int)byte_2[10] | (byte_2[8] >> 2 & 3) << 8);
			this.gclass469_0.IRState.IRSensors[2].RawPosition.X = ((int)byte_2[11] | (byte_2[13] >> 4 & 3) << 8);
			this.gclass469_0.IRState.IRSensors[2].RawPosition.Y = ((int)byte_2[12] | (byte_2[13] >> 6 & 3) << 8);
			this.gclass469_0.IRState.IRSensors[3].RawPosition.X = ((int)byte_2[14] | (int)(byte_2[13] & 3) << 8);
			this.gclass469_0.IRState.IRSensors[3].RawPosition.Y = ((int)byte_2[15] | (byte_2[13] >> 2 & 3) << 8);
			this.gclass469_0.IRState.IRSensors[0].Size = 0;
			this.gclass469_0.IRState.IRSensors[1].Size = 0;
			this.gclass469_0.IRState.IRSensors[2].Size = 0;
			this.gclass469_0.IRState.IRSensors[3].Size = 0;
			this.gclass469_0.IRState.IRSensors[0].Found = (byte_2[6] != byte.MaxValue || byte_2[7] != byte.MaxValue);
			this.gclass469_0.IRState.IRSensors[1].Found = (byte_2[9] != byte.MaxValue || byte_2[10] != byte.MaxValue);
			this.gclass469_0.IRState.IRSensors[2].Found = (byte_2[11] != byte.MaxValue || byte_2[12] != byte.MaxValue);
			this.gclass469_0.IRState.IRSensors[3].Found = (byte_2[14] != byte.MaxValue || byte_2[15] != byte.MaxValue);
		}
		this.gclass469_0.IRState.IRSensors[0].Position.X = (float)this.gclass469_0.IRState.IRSensors[0].RawPosition.X / 1023.5f;
		this.gclass469_0.IRState.IRSensors[1].Position.X = (float)this.gclass469_0.IRState.IRSensors[1].RawPosition.X / 1023.5f;
		this.gclass469_0.IRState.IRSensors[2].Position.X = (float)this.gclass469_0.IRState.IRSensors[2].RawPosition.X / 1023.5f;
		this.gclass469_0.IRState.IRSensors[3].Position.X = (float)this.gclass469_0.IRState.IRSensors[3].RawPosition.X / 1023.5f;
		this.gclass469_0.IRState.IRSensors[0].Position.Y = (float)this.gclass469_0.IRState.IRSensors[0].RawPosition.Y / 767.5f;
		this.gclass469_0.IRState.IRSensors[1].Position.Y = (float)this.gclass469_0.IRState.IRSensors[1].RawPosition.Y / 767.5f;
		this.gclass469_0.IRState.IRSensors[2].Position.Y = (float)this.gclass469_0.IRState.IRSensors[2].RawPosition.Y / 767.5f;
		this.gclass469_0.IRState.IRSensors[3].Position.Y = (float)this.gclass469_0.IRState.IRSensors[3].RawPosition.Y / 767.5f;
		if (this.gclass469_0.IRState.IRSensors[0].Found && this.gclass469_0.IRState.IRSensors[1].Found)
		{
			this.gclass469_0.IRState.RawMidpoint.X = (this.gclass469_0.IRState.IRSensors[1].RawPosition.X + this.gclass469_0.IRState.IRSensors[0].RawPosition.X) / 2;
			this.gclass469_0.IRState.RawMidpoint.Y = (this.gclass469_0.IRState.IRSensors[1].RawPosition.Y + this.gclass469_0.IRState.IRSensors[0].RawPosition.Y) / 2;
			this.gclass469_0.IRState.Midpoint.X = (this.gclass469_0.IRState.IRSensors[1].Position.X + this.gclass469_0.IRState.IRSensors[0].Position.X) / 2f;
			this.gclass469_0.IRState.Midpoint.Y = (this.gclass469_0.IRState.IRSensors[1].Position.Y + this.gclass469_0.IRState.IRSensors[0].Position.Y) / 2f;
			return;
		}
		GClass469 gclass = this.gclass469_0;
		GClass469 gclass2 = this.gclass469_0;
		float y = 0f;
		float x = 0f;
		gclass2.IRState.Midpoint.Y = y;
		gclass.IRState.Midpoint.X = x;
	}

	// Token: 0x06005498 RID: 21656 RVA: 0x00211D0C File Offset: 0x0020FF0C
	private void method_10(byte[] byte_2, int int_1)
	{
		GEnum105 extensionType = this.gclass469_0.ExtensionType;
		if (extensionType <= GEnum105.Guitar)
		{
			if (extensionType != GEnum105.Nunchuk)
			{
				if (extensionType != GEnum105.ClassicController)
				{
					if (extensionType != GEnum105.Guitar)
					{
						return;
					}
					this.gclass469_0.GuitarState.GuitarType = (((byte_2[int_1] & 128) == 0) ? GEnum106.GuitarHeroWorldTour : GEnum106.GuitarHero3);
					this.gclass469_0.GuitarState.ButtonState.Plus = ((byte_2[int_1 + 4] & 4) == 0);
					this.gclass469_0.GuitarState.ButtonState.Minus = ((byte_2[int_1 + 4] & 16) == 0);
					this.gclass469_0.GuitarState.ButtonState.StrumDown = ((byte_2[int_1 + 4] & 64) == 0);
					this.gclass469_0.GuitarState.ButtonState.StrumUp = ((byte_2[int_1 + 5] & 1) == 0);
					this.gclass469_0.GuitarState.FretButtonState.Yellow = ((byte_2[int_1 + 5] & 8) == 0);
					this.gclass469_0.GuitarState.FretButtonState.Green = ((byte_2[int_1 + 5] & 16) == 0);
					this.gclass469_0.GuitarState.FretButtonState.Blue = ((byte_2[int_1 + 5] & 32) == 0);
					this.gclass469_0.GuitarState.FretButtonState.Red = ((byte_2[int_1 + 5] & 64) == 0);
					this.gclass469_0.GuitarState.FretButtonState.Orange = ((byte_2[int_1 + 5] & 128) == 0);
					this.gclass469_0.GuitarState.RawJoystick.X = (int)(byte_2[int_1] & 63);
					this.gclass469_0.GuitarState.RawJoystick.Y = (int)(byte_2[int_1 + 1] & 63);
					this.gclass469_0.GuitarState.RawWhammyBar = (byte_2[int_1 + 3] & 31);
					this.gclass469_0.GuitarState.Joystick.X = (float)(this.gclass469_0.GuitarState.RawJoystick.X - 31) / 63f;
					this.gclass469_0.GuitarState.Joystick.Y = (float)(this.gclass469_0.GuitarState.RawJoystick.Y - 31) / 63f;
					this.gclass469_0.GuitarState.WhammyBar = (float)this.gclass469_0.GuitarState.RawWhammyBar / 10f;
					this.gclass469_0.GuitarState.TouchbarState.Yellow = false;
					this.gclass469_0.GuitarState.TouchbarState.Green = false;
					this.gclass469_0.GuitarState.TouchbarState.Blue = false;
					this.gclass469_0.GuitarState.TouchbarState.Red = false;
					this.gclass469_0.GuitarState.TouchbarState.Orange = false;
					int num = (int)(byte_2[int_1 + 2] & 31);
					switch (num)
					{
					case 4:
						this.gclass469_0.GuitarState.TouchbarState.Green = true;
						return;
					case 5:
					case 6:
					case 8:
					case 9:
					case 11:
					case 14:
					case 15:
					case 16:
					case 17:
					case 22:
					case 25:
						break;
					case 7:
						this.gclass469_0.GuitarState.TouchbarState.Green = true;
						this.gclass469_0.GuitarState.TouchbarState.Red = true;
						return;
					case 10:
						this.gclass469_0.GuitarState.TouchbarState.Red = true;
						return;
					case 12:
					case 13:
						this.gclass469_0.GuitarState.TouchbarState.Red = true;
						this.gclass469_0.GuitarState.TouchbarState.Yellow = true;
						return;
					case 18:
					case 19:
						this.gclass469_0.GuitarState.TouchbarState.Yellow = true;
						return;
					case 20:
					case 21:
						this.gclass469_0.GuitarState.TouchbarState.Yellow = true;
						this.gclass469_0.GuitarState.TouchbarState.Blue = true;
						return;
					case 23:
					case 24:
						this.gclass469_0.GuitarState.TouchbarState.Blue = true;
						return;
					case 26:
						this.gclass469_0.GuitarState.TouchbarState.Blue = true;
						this.gclass469_0.GuitarState.TouchbarState.Orange = true;
						return;
					default:
						if (num != 31)
						{
							return;
						}
						this.gclass469_0.GuitarState.TouchbarState.Orange = true;
						return;
					}
				}
				else
				{
					this.gclass469_0.ClassicControllerState.RawJoystickL.X = (int)(byte_2[int_1] & 63);
					this.gclass469_0.ClassicControllerState.RawJoystickL.Y = (int)(byte_2[int_1 + 1] & 63);
					this.gclass469_0.ClassicControllerState.RawJoystickR.X = (int)((byte)(byte_2[int_1 + 2] >> 7 | (byte_2[int_1 + 1] & 192) >> 5 | (byte_2[int_1] & 192) >> 3));
					this.gclass469_0.ClassicControllerState.RawJoystickR.Y = (int)(byte_2[int_1 + 2] & 31);
					this.gclass469_0.ClassicControllerState.RawTriggerL = (byte)((byte_2[int_1 + 2] & 96) >> 2 | byte_2[int_1 + 3] >> 5);
					this.gclass469_0.ClassicControllerState.RawTriggerR = (byte_2[int_1 + 3] & 31);
					this.gclass469_0.ClassicControllerState.ButtonState.TriggerR = ((byte_2[int_1 + 4] & 2) == 0);
					this.gclass469_0.ClassicControllerState.ButtonState.Plus = ((byte_2[int_1 + 4] & 4) == 0);
					this.gclass469_0.ClassicControllerState.ButtonState.Home = ((byte_2[int_1 + 4] & 8) == 0);
					this.gclass469_0.ClassicControllerState.ButtonState.Minus = ((byte_2[int_1 + 4] & 16) == 0);
					this.gclass469_0.ClassicControllerState.ButtonState.TriggerL = ((byte_2[int_1 + 4] & 32) == 0);
					this.gclass469_0.ClassicControllerState.ButtonState.Down = ((byte_2[int_1 + 4] & 64) == 0);
					this.gclass469_0.ClassicControllerState.ButtonState.Right = ((byte_2[int_1 + 4] & 128) == 0);
					this.gclass469_0.ClassicControllerState.ButtonState.Up = ((byte_2[int_1 + 5] & 1) == 0);
					this.gclass469_0.ClassicControllerState.ButtonState.Left = ((byte_2[int_1 + 5] & 2) == 0);
					this.gclass469_0.ClassicControllerState.ButtonState.ZR = ((byte_2[int_1 + 5] & 4) == 0);
					this.gclass469_0.ClassicControllerState.ButtonState.X = ((byte_2[int_1 + 5] & 8) == 0);
					this.gclass469_0.ClassicControllerState.ButtonState.A = ((byte_2[int_1 + 5] & 16) == 0);
					this.gclass469_0.ClassicControllerState.ButtonState.Y = ((byte_2[int_1 + 5] & 32) == 0);
					this.gclass469_0.ClassicControllerState.ButtonState.B = ((byte_2[int_1 + 5] & 64) == 0);
					this.gclass469_0.ClassicControllerState.ButtonState.ZL = ((byte_2[int_1 + 5] & 128) == 0);
					if (this.gclass469_0.ClassicControllerState.CalibrationInfo.MaxXL != 0)
					{
						this.gclass469_0.ClassicControllerState.JoystickL.X = ((float)this.gclass469_0.ClassicControllerState.RawJoystickL.X - (float)this.gclass469_0.ClassicControllerState.CalibrationInfo.MidXL) / (float)(this.gclass469_0.ClassicControllerState.CalibrationInfo.MaxXL - this.gclass469_0.ClassicControllerState.CalibrationInfo.MinXL);
					}
					if (this.gclass469_0.ClassicControllerState.CalibrationInfo.MaxYL != 0)
					{
						this.gclass469_0.ClassicControllerState.JoystickL.Y = ((float)this.gclass469_0.ClassicControllerState.RawJoystickL.Y - (float)this.gclass469_0.ClassicControllerState.CalibrationInfo.MidYL) / (float)(this.gclass469_0.ClassicControllerState.CalibrationInfo.MaxYL - this.gclass469_0.ClassicControllerState.CalibrationInfo.MinYL);
					}
					if (this.gclass469_0.ClassicControllerState.CalibrationInfo.MaxXR != 0)
					{
						this.gclass469_0.ClassicControllerState.JoystickR.X = ((float)this.gclass469_0.ClassicControllerState.RawJoystickR.X - (float)this.gclass469_0.ClassicControllerState.CalibrationInfo.MidXR) / (float)(this.gclass469_0.ClassicControllerState.CalibrationInfo.MaxXR - this.gclass469_0.ClassicControllerState.CalibrationInfo.MinXR);
					}
					if (this.gclass469_0.ClassicControllerState.CalibrationInfo.MaxYR != 0)
					{
						this.gclass469_0.ClassicControllerState.JoystickR.Y = ((float)this.gclass469_0.ClassicControllerState.RawJoystickR.Y - (float)this.gclass469_0.ClassicControllerState.CalibrationInfo.MidYR) / (float)(this.gclass469_0.ClassicControllerState.CalibrationInfo.MaxYR - this.gclass469_0.ClassicControllerState.CalibrationInfo.MinYR);
					}
					if (this.gclass469_0.ClassicControllerState.CalibrationInfo.MaxTriggerL != 0)
					{
						this.gclass469_0.ClassicControllerState.TriggerL = (float)this.gclass469_0.ClassicControllerState.RawTriggerL / (float)(this.gclass469_0.ClassicControllerState.CalibrationInfo.MaxTriggerL - this.gclass469_0.ClassicControllerState.CalibrationInfo.MinTriggerL);
					}
					if (this.gclass469_0.ClassicControllerState.CalibrationInfo.MaxTriggerR != 0)
					{
						this.gclass469_0.ClassicControllerState.TriggerR = (float)this.gclass469_0.ClassicControllerState.RawTriggerR / (float)(this.gclass469_0.ClassicControllerState.CalibrationInfo.MaxTriggerR - this.gclass469_0.ClassicControllerState.CalibrationInfo.MinTriggerR);
						return;
					}
				}
			}
			else
			{
				this.gclass469_0.NunchukState.RawJoystick.X = (int)byte_2[int_1];
				this.gclass469_0.NunchukState.RawJoystick.Y = (int)byte_2[int_1 + 1];
				this.gclass469_0.NunchukState.AccelState.RawValues.X = (int)byte_2[int_1 + 2];
				this.gclass469_0.NunchukState.AccelState.RawValues.Y = (int)byte_2[int_1 + 3];
				this.gclass469_0.NunchukState.AccelState.RawValues.Z = (int)byte_2[int_1 + 4];
				this.gclass469_0.NunchukState.C = ((byte_2[int_1 + 5] & 2) == 0);
				this.gclass469_0.NunchukState.Z = ((byte_2[int_1 + 5] & 1) == 0);
				this.gclass469_0.NunchukState.AccelState.Values.X = ((float)this.gclass469_0.NunchukState.AccelState.RawValues.X - (float)this.gclass469_0.NunchukState.CalibrationInfo.AccelCalibration.X0) / ((float)this.gclass469_0.NunchukState.CalibrationInfo.AccelCalibration.XG - (float)this.gclass469_0.NunchukState.CalibrationInfo.AccelCalibration.X0);
				this.gclass469_0.NunchukState.AccelState.Values.Y = ((float)this.gclass469_0.NunchukState.AccelState.RawValues.Y - (float)this.gclass469_0.NunchukState.CalibrationInfo.AccelCalibration.Y0) / ((float)this.gclass469_0.NunchukState.CalibrationInfo.AccelCalibration.YG - (float)this.gclass469_0.NunchukState.CalibrationInfo.AccelCalibration.Y0);
				this.gclass469_0.NunchukState.AccelState.Values.Z = ((float)this.gclass469_0.NunchukState.AccelState.RawValues.Z - (float)this.gclass469_0.NunchukState.CalibrationInfo.AccelCalibration.Z0) / ((float)this.gclass469_0.NunchukState.CalibrationInfo.AccelCalibration.ZG - (float)this.gclass469_0.NunchukState.CalibrationInfo.AccelCalibration.Z0);
				if (this.gclass469_0.NunchukState.CalibrationInfo.MaxX != 0)
				{
					this.gclass469_0.NunchukState.Joystick.X = ((float)this.gclass469_0.NunchukState.RawJoystick.X - (float)this.gclass469_0.NunchukState.CalibrationInfo.MidX) / ((float)this.gclass469_0.NunchukState.CalibrationInfo.MaxX - (float)this.gclass469_0.NunchukState.CalibrationInfo.MinX);
				}
				if (this.gclass469_0.NunchukState.CalibrationInfo.MaxY != 0)
				{
					this.gclass469_0.NunchukState.Joystick.Y = ((float)this.gclass469_0.NunchukState.RawJoystick.Y - (float)this.gclass469_0.NunchukState.CalibrationInfo.MidY) / ((float)this.gclass469_0.NunchukState.CalibrationInfo.MaxY - (float)this.gclass469_0.NunchukState.CalibrationInfo.MinY);
					return;
				}
			}
		}
		else
		{
			if (extensionType == GEnum105.TaikoDrum)
			{
				this.gclass469_0.TaikoDrumState.OuterLeft = ((byte_2[int_1 + 5] & 32) == 0);
				this.gclass469_0.TaikoDrumState.InnerLeft = ((byte_2[int_1 + 5] & 64) == 0);
				this.gclass469_0.TaikoDrumState.InnerRight = ((byte_2[int_1 + 5] & 16) == 0);
				this.gclass469_0.TaikoDrumState.OuterRight = ((byte_2[int_1 + 5] & 8) == 0);
				return;
			}
			if (extensionType != GEnum105.BalanceBoard)
			{
				if (extensionType != GEnum105.Drums)
				{
					return;
				}
				this.gclass469_0.DrumsState.RawJoystick.X = (int)(byte_2[int_1] & 63);
				this.gclass469_0.DrumsState.RawJoystick.Y = (int)(byte_2[int_1 + 1] & 63);
				this.gclass469_0.DrumsState.Plus = ((byte_2[int_1 + 4] & 4) == 0);
				this.gclass469_0.DrumsState.Minus = ((byte_2[int_1 + 4] & 16) == 0);
				this.gclass469_0.DrumsState.Pedal = ((byte_2[int_1 + 5] & 4) == 0);
				this.gclass469_0.DrumsState.Blue = ((byte_2[int_1 + 5] & 8) == 0);
				this.gclass469_0.DrumsState.Green = ((byte_2[int_1 + 5] & 16) == 0);
				this.gclass469_0.DrumsState.Yellow = ((byte_2[int_1 + 5] & 32) == 0);
				this.gclass469_0.DrumsState.Red = ((byte_2[int_1 + 5] & 64) == 0);
				this.gclass469_0.DrumsState.Orange = ((byte_2[int_1 + 5] & 128) == 0);
				this.gclass469_0.DrumsState.Joystick.X = (float)(this.gclass469_0.DrumsState.RawJoystick.X - 31) / 63f;
				this.gclass469_0.DrumsState.Joystick.Y = (float)(this.gclass469_0.DrumsState.RawJoystick.Y - 31) / 63f;
				if ((byte_2[int_1 + 2] & 64) == 0)
				{
					int num2 = byte_2[int_1 + 2] >> 1 & 31;
					int num3 = byte_2[int_1 + 3] >> 5;
					if (num3 != 7)
					{
						switch (num2)
						{
						case 14:
							this.gclass469_0.DrumsState.OrangeVelocity = num3;
							return;
						case 15:
							this.gclass469_0.DrumsState.BlueVelocity = num3;
							return;
						case 16:
							break;
						case 17:
							this.gclass469_0.DrumsState.YellowVelocity = num3;
							return;
						case 18:
							this.gclass469_0.DrumsState.GreenVelocity = num3;
							return;
						default:
							if (num2 == 25)
							{
								this.gclass469_0.DrumsState.RedVelocity = num3;
								return;
							}
							if (num2 == 27)
							{
								this.gclass469_0.DrumsState.PedalVelocity = num3;
								return;
							}
							break;
						}
					}
				}
			}
			else
			{
				this.gclass469_0.BalanceBoardState.SensorValuesRaw.TopRight = (short)((int)byte_2[int_1] << 8 | (int)byte_2[int_1 + 1]);
				this.gclass469_0.BalanceBoardState.SensorValuesRaw.BottomRight = (short)((int)byte_2[int_1 + 2] << 8 | (int)byte_2[int_1 + 3]);
				this.gclass469_0.BalanceBoardState.SensorValuesRaw.TopLeft = (short)((int)byte_2[int_1 + 4] << 8 | (int)byte_2[int_1 + 5]);
				this.gclass469_0.BalanceBoardState.SensorValuesRaw.BottomLeft = (short)((int)byte_2[int_1 + 6] << 8 | (int)byte_2[int_1 + 7]);
				this.gclass469_0.BalanceBoardState.SensorValuesKg.TopLeft = this.method_11(this.gclass469_0.BalanceBoardState.SensorValuesRaw.TopLeft, this.gclass469_0.BalanceBoardState.CalibrationInfo.Kg0.TopLeft, this.gclass469_0.BalanceBoardState.CalibrationInfo.Kg17.TopLeft, this.gclass469_0.BalanceBoardState.CalibrationInfo.Kg34.TopLeft);
				this.gclass469_0.BalanceBoardState.SensorValuesKg.TopRight = this.method_11(this.gclass469_0.BalanceBoardState.SensorValuesRaw.TopRight, this.gclass469_0.BalanceBoardState.CalibrationInfo.Kg0.TopRight, this.gclass469_0.BalanceBoardState.CalibrationInfo.Kg17.TopRight, this.gclass469_0.BalanceBoardState.CalibrationInfo.Kg34.TopRight);
				this.gclass469_0.BalanceBoardState.SensorValuesKg.BottomLeft = this.method_11(this.gclass469_0.BalanceBoardState.SensorValuesRaw.BottomLeft, this.gclass469_0.BalanceBoardState.CalibrationInfo.Kg0.BottomLeft, this.gclass469_0.BalanceBoardState.CalibrationInfo.Kg17.BottomLeft, this.gclass469_0.BalanceBoardState.CalibrationInfo.Kg34.BottomLeft);
				this.gclass469_0.BalanceBoardState.SensorValuesKg.BottomRight = this.method_11(this.gclass469_0.BalanceBoardState.SensorValuesRaw.BottomRight, this.gclass469_0.BalanceBoardState.CalibrationInfo.Kg0.BottomRight, this.gclass469_0.BalanceBoardState.CalibrationInfo.Kg17.BottomRight, this.gclass469_0.BalanceBoardState.CalibrationInfo.Kg34.BottomRight);
				this.gclass469_0.BalanceBoardState.SensorValuesLb.TopLeft = this.gclass469_0.BalanceBoardState.SensorValuesKg.TopLeft * 2.2046225f;
				this.gclass469_0.BalanceBoardState.SensorValuesLb.TopRight = this.gclass469_0.BalanceBoardState.SensorValuesKg.TopRight * 2.2046225f;
				this.gclass469_0.BalanceBoardState.SensorValuesLb.BottomLeft = this.gclass469_0.BalanceBoardState.SensorValuesKg.BottomLeft * 2.2046225f;
				this.gclass469_0.BalanceBoardState.SensorValuesLb.BottomRight = this.gclass469_0.BalanceBoardState.SensorValuesKg.BottomRight * 2.2046225f;
				this.gclass469_0.BalanceBoardState.WeightKg = (this.gclass469_0.BalanceBoardState.SensorValuesKg.TopLeft + this.gclass469_0.BalanceBoardState.SensorValuesKg.TopRight + this.gclass469_0.BalanceBoardState.SensorValuesKg.BottomLeft + this.gclass469_0.BalanceBoardState.SensorValuesKg.BottomRight) / 4f;
				this.gclass469_0.BalanceBoardState.WeightLb = (this.gclass469_0.BalanceBoardState.SensorValuesLb.TopLeft + this.gclass469_0.BalanceBoardState.SensorValuesLb.TopRight + this.gclass469_0.BalanceBoardState.SensorValuesLb.BottomLeft + this.gclass469_0.BalanceBoardState.SensorValuesLb.BottomRight) / 4f;
				float num4 = (this.gclass469_0.BalanceBoardState.SensorValuesKg.TopLeft + this.gclass469_0.BalanceBoardState.SensorValuesKg.BottomLeft) / (this.gclass469_0.BalanceBoardState.SensorValuesKg.TopRight + this.gclass469_0.BalanceBoardState.SensorValuesKg.BottomRight);
				float num5 = (this.gclass469_0.BalanceBoardState.SensorValuesKg.TopLeft + this.gclass469_0.BalanceBoardState.SensorValuesKg.TopRight) / (this.gclass469_0.BalanceBoardState.SensorValuesKg.BottomLeft + this.gclass469_0.BalanceBoardState.SensorValuesKg.BottomRight);
				this.gclass469_0.BalanceBoardState.CenterOfGravity.X = (num4 - 1f) / (num4 + 1f) * -21f;
				this.gclass469_0.BalanceBoardState.CenterOfGravity.Y = (num5 - 1f) / (num5 + 1f) * -12f;
			}
		}
	}

	// Token: 0x06005499 RID: 21657 RVA: 0x0003A158 File Offset: 0x00038358
	private float method_11(short short_1, short short_2, short short_3, short short_4)
	{
		if (short_4 != short_3)
		{
			if (short_3 != short_2)
			{
				if (short_1 < short_3)
				{
					return 68f * ((float)(short_1 - short_2) / (float)(short_3 - short_2));
				}
				return 68f * ((float)(short_1 - short_3) / (float)(short_4 - short_3)) + 68f;
			}
		}
		return 0f;
	}

	// Token: 0x0600549A RID: 21658 RVA: 0x00213278 File Offset: 0x00211478
	private void method_12(byte[] byte_2)
	{
		if ((byte_2[3] & 8) != 0)
		{
			throw new GException11("Error reading data from Wiimote: Bytes do not exist.");
		}
		if ((byte_2[3] & 7) != 0)
		{
			throw new GException11("Error reading data from Wiimote: Attempt to read from write-only registers.");
		}
		int num = (byte_2[3] >> 4) + 1;
		int num2 = (int)byte_2[4] << 8 | (int)byte_2[5];
		Array.Copy(byte_2, 6, this.byte_1, num2 - this.int_0, num);
		if (this.int_0 + (int)this.short_0 == num2 + num)
		{
			this.autoResetEvent_0.Set();
		}
	}

	// Token: 0x0600549B RID: 21659 RVA: 0x0003A195 File Offset: 0x00038395
	private byte method_13()
	{
		return (this.gclass469_0.Rumble > false) ? 1 : 0;
	}

	// Token: 0x0600549C RID: 21660 RVA: 0x002132F0 File Offset: 0x002114F0
	private void method_14()
	{
		byte[] array = this.method_24(22, 7);
		this.gclass469_0.AccelCalibrationInfo.X0 = array[0];
		this.gclass469_0.AccelCalibrationInfo.Y0 = array[1];
		this.gclass469_0.AccelCalibrationInfo.Z0 = array[2];
		this.gclass469_0.AccelCalibrationInfo.XG = array[4];
		this.gclass469_0.AccelCalibrationInfo.YG = array[5];
		this.gclass469_0.AccelCalibrationInfo.ZG = array[6];
	}

	// Token: 0x0600549D RID: 21661 RVA: 0x0003A1A6 File Offset: 0x000383A6
	public void method_15(GEnum61 genum61_0, bool bool_1)
	{
		this.method_16(genum61_0, (GEnum250)5, bool_1);
	}

	// Token: 0x0600549E RID: 21662 RVA: 0x0021337C File Offset: 0x0021157C
	public void method_16(GEnum61 genum61_0, GEnum250 genum250_0, bool bool_1)
	{
		if (this.gclass469_0.ExtensionType == GEnum105.BalanceBoard)
		{
			genum61_0 = (GEnum61)52;
		}
		if (genum61_0 != (GEnum61)51)
		{
			if (genum61_0 != (GEnum61)55)
			{
				this.method_21();
			}
			else
			{
				this.method_20(GEnum107.Basic, genum250_0);
			}
		}
		else
		{
			this.method_20(GEnum107.Extended, genum250_0);
		}
		this.method_22();
		this.byte_0[0] = 18;
		this.byte_0[1] = ((bool_1 ? 4 : 0) | ((this.gclass469_0.Rumble > false) ? 1 : 0));
		this.byte_0[2] = (byte)genum61_0;
		this.method_23();
	}

	// Token: 0x0600549F RID: 21663 RVA: 0x00213408 File Offset: 0x00211608
	public void method_17(bool bool_1, bool bool_2, bool bool_3, bool bool_4)
	{
		this.gclass469_0.LEDState.LED1 = bool_1;
		this.gclass469_0.LEDState.LED2 = bool_2;
		this.gclass469_0.LEDState.LED3 = bool_3;
		this.gclass469_0.LEDState.LED4 = bool_4;
		this.method_22();
		this.byte_0[0] = 17;
		this.byte_0[1] = ((bool_1 ? 16 : 0) | (bool_2 ? 32 : 0) | (bool_3 ? 64 : 0) | (bool_4 ? 128 : 0) | this.method_13());
		this.method_23();
	}

	// Token: 0x060054A0 RID: 21664 RVA: 0x002134A8 File Offset: 0x002116A8
	public void method_18(bool bool_1)
	{
		this.gclass469_0.Rumble = bool_1;
		this.method_17(this.gclass469_0.LEDState.LED1, this.gclass469_0.LEDState.LED2, this.gclass469_0.LEDState.LED3, this.gclass469_0.LEDState.LED4);
	}

	// Token: 0x060054A1 RID: 21665 RVA: 0x00213508 File Offset: 0x00211708
	public void method_19()
	{
		this.method_22();
		this.byte_0[0] = 21;
		this.byte_0[1] = this.method_13();
		this.method_23();
		if (!this.autoResetEvent_2.WaitOne(3000, false))
		{
			throw new GException11("Timed out waiting for status report");
		}
	}

	// Token: 0x060054A2 RID: 21666 RVA: 0x00213558 File Offset: 0x00211758
	private void method_20(GEnum107 genum107_0, GEnum250 genum250_0)
	{
		this.gclass469_0.IRState.Mode = genum107_0;
		this.method_22();
		this.byte_0[0] = 19;
		this.byte_0[1] = (4 | this.method_13());
		this.method_23();
		this.method_22();
		this.byte_0[0] = 26;
		this.byte_0[1] = (4 | this.method_13());
		this.method_23();
		this.method_25(78643248, 8);
		switch (genum250_0)
		{
		case (GEnum250)0:
			this.method_26(78643200, 9, new byte[]
			{
				2,
				0,
				0,
				113,
				1,
				0,
				100,
				0,
				254
			});
			this.method_26(78643226, 2, new byte[]
			{
				253,
				5
			});
			break;
		case (GEnum250)1:
			this.method_26(78643200, 9, new byte[]
			{
				2,
				0,
				0,
				113,
				1,
				0,
				150,
				0,
				180
			});
			this.method_26(78643226, 2, new byte[]
			{
				179,
				4
			});
			break;
		case (GEnum250)2:
			this.method_26(78643200, 9, new byte[]
			{
				2,
				0,
				0,
				113,
				1,
				0,
				170,
				0,
				100
			});
			this.method_26(78643226, 2, new byte[]
			{
				99,
				3
			});
			break;
		case (GEnum250)3:
			this.method_26(78643200, 9, new byte[]
			{
				2,
				0,
				0,
				113,
				1,
				0,
				200,
				0,
				54
			});
			this.method_26(78643226, 2, new byte[]
			{
				53,
				3
			});
			break;
		case (GEnum250)4:
			this.method_26(78643200, 9, new byte[]
			{
				7,
				0,
				0,
				113,
				1,
				0,
				114,
				0,
				32
			});
			this.method_26(78643226, 2, new byte[]
			{
				1,
				3
			});
			break;
		case (GEnum250)5:
		{
			this.method_26(78643200, 9, new byte[]
			{
				2,
				0,
				0,
				113,
				1,
				0,
				144,
				0,
				65
			});
			int int_ = 78643226;
			byte byte_ = 2;
			byte[] array = new byte[2];
			array[0] = 64;
			this.method_26(int_, byte_, array);
			break;
		}
		default:
			throw new ArgumentOutOfRangeException("irSensitivity");
		}
		this.method_25(78643251, (byte)genum107_0);
		this.method_25(78643248, 8);
	}

	// Token: 0x060054A3 RID: 21667 RVA: 0x00213784 File Offset: 0x00211984
	private void method_21()
	{
		this.gclass469_0.IRState.Mode = GEnum107.Off;
		this.method_22();
		this.byte_0[0] = 19;
		this.byte_0[1] = this.method_13();
		this.method_23();
		this.method_22();
		this.byte_0[0] = 26;
		this.byte_0[1] = this.method_13();
		this.method_23();
	}

	// Token: 0x060054A4 RID: 21668 RVA: 0x0003A1B1 File Offset: 0x000383B1
	private void method_22()
	{
		Array.Clear(this.byte_0, 0, 22);
	}

	// Token: 0x060054A5 RID: 21669 RVA: 0x002137EC File Offset: 0x002119EC
	private void method_23()
	{
		if (this.bool_0)
		{
			GClass1592.HidD_SetOutputReport(this.safeFileHandle_0.DangerousGetHandle(), this.byte_0, (uint)this.byte_0.Length);
		}
		else if (this.fileStream_0 != null)
		{
			this.fileStream_0.Write(this.byte_0, 0, 22);
		}
		if (this.byte_0[0] == 22)
		{
			this.autoResetEvent_1.WaitOne(1000, false);
		}
	}

	// Token: 0x060054A6 RID: 21670 RVA: 0x0021385C File Offset: 0x00211A5C
	public byte[] method_24(int int_1, short short_1)
	{
		this.method_22();
		this.byte_1 = new byte[(int)short_1];
		this.int_0 = (int_1 & 65535);
		this.short_0 = short_1;
		this.byte_0[0] = 23;
		this.byte_0[1] = (byte)(((long)int_1 & 4278190080L) >> 24 | (long)((ulong)this.method_13()));
		this.byte_0[2] = (byte)((int_1 & 16711680) >> 16);
		this.byte_0[3] = (byte)((int_1 & 65280) >> 8);
		this.byte_0[4] = (byte)int_1;
		this.byte_0[5] = (byte)(((int)short_1 & 65280) >> 8);
		this.byte_0[6] = (byte)short_1;
		this.method_23();
		if (!this.autoResetEvent_0.WaitOne(1000, false))
		{
			throw new GException11("Error reading data from Wiimote...is it connected?");
		}
		return this.byte_1;
	}

	// Token: 0x060054A7 RID: 21671 RVA: 0x0003A1C1 File Offset: 0x000383C1
	public void method_25(int int_1, byte byte_2)
	{
		this.method_26(int_1, 1, new byte[]
		{
			byte_2
		});
	}

	// Token: 0x060054A8 RID: 21672 RVA: 0x00213930 File Offset: 0x00211B30
	public void method_26(int int_1, byte byte_2, byte[] byte_3)
	{
		this.method_22();
		this.byte_0[0] = 22;
		this.byte_0[1] = (byte)(((long)int_1 & 4278190080L) >> 24 | (long)((ulong)this.method_13()));
		this.byte_0[2] = (byte)((int_1 & 16711680) >> 16);
		this.byte_0[3] = (byte)((int_1 & 65280) >> 8);
		this.byte_0[4] = (byte)int_1;
		this.byte_0[5] = byte_2;
		Array.Copy(byte_3, 0, this.byte_0, 6, (int)byte_2);
		this.method_23();
	}

	// Token: 0x060054A9 RID: 21673 RVA: 0x0003A1D5 File Offset: 0x000383D5
	public GClass469 method_27()
	{
		return this.gclass469_0;
	}

	// Token: 0x060054AA RID: 21674 RVA: 0x0003A1DD File Offset: 0x000383DD
	public void Dispose()
	{
		this.method_28(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060054AB RID: 21675 RVA: 0x0003A1EC File Offset: 0x000383EC
	protected void method_28(bool bool_1)
	{
		if (bool_1)
		{
			this.Disconnect();
		}
	}

	// Token: 0x040040FF RID: 16639
	private EventHandler<GEventArgs2> eventHandler_0;

	// Token: 0x04004100 RID: 16640
	private EventHandler<GEventArgs3> eventHandler_1;

	// Token: 0x04004101 RID: 16641
	private SafeFileHandle safeFileHandle_0;

	// Token: 0x04004102 RID: 16642
	private FileStream fileStream_0;

	// Token: 0x04004103 RID: 16643
	private readonly byte[] byte_0 = new byte[22];

	// Token: 0x04004104 RID: 16644
	private byte[] byte_1;

	// Token: 0x04004105 RID: 16645
	private int int_0;

	// Token: 0x04004106 RID: 16646
	private short short_0;

	// Token: 0x04004107 RID: 16647
	private readonly GClass469 gclass469_0 = new GClass469();

	// Token: 0x04004108 RID: 16648
	private readonly AutoResetEvent autoResetEvent_0 = new AutoResetEvent(false);

	// Token: 0x04004109 RID: 16649
	private readonly AutoResetEvent autoResetEvent_1 = new AutoResetEvent(false);

	// Token: 0x0400410A RID: 16650
	private readonly AutoResetEvent autoResetEvent_2 = new AutoResetEvent(false);

	// Token: 0x0400410B RID: 16651
	private bool bool_0;

	// Token: 0x0400410C RID: 16652
	private string string_0 = string.Empty;

	// Token: 0x0400410D RID: 16653
	private readonly Guid guid_0 = Guid.NewGuid();

	// Token: 0x02000C53 RID: 3155
	// (Invoke) Token: 0x060054AD RID: 21677
	public delegate bool GDelegate138(string string_0);
}
