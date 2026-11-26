using System;
using System.Collections.Generic;
using OpenTK.Graphics;
using OpenTK.Graphics.ES20;

// Token: 0x0200037F RID: 895
internal static class Class0
{
	// Token: 0x06001A9E RID: 6814 RVA: 0x0008CF78 File Offset: 0x0008B178
	internal static object Run()
	{
		GControl1 gcontrol = GClass1187.gclass1187_0.method_0();
		IGraphicsContext graphicsContext = gcontrol.method_6();
		if ((gcontrol.method_8() & 4) != null)
		{
			throw new InvalidOperationException("The nonshared desktop-context test requires the desktop GL backend.");
		}
		GraphicsContext graphicsContext2 = null;
		GClass1430<GStruct144> gclass = null;
		GClass1431<GStruct144> gclass2 = null;
		object result;
		try
		{
			graphicsContext2 = Class0.NewContext(gcontrol);
			gclass = new GClass1430<GStruct144>(1, 35048);
			gclass2 = new GClass1431<GStruct144>(3, 4, 35048);
			gclass.gparam_0[0] = Class0.Vertex(-1f, -1f);
			gclass.gparam_0[1] = Class0.Vertex(1f, -1f);
			gclass.gparam_0[2] = Class0.Vertex(1f, 1f);
			gclass.gparam_0[3] = Class0.Vertex(-1f, 1f);
			gclass2.gparam_0[0] = Class0.Vertex(-1f, -1f);
			gclass2.gparam_0[1] = Class0.Vertex(1f, -1f);
			gclass2.gparam_0[2] = Class0.Vertex(0f, 1f);
			gclass.method_5();
			gclass2.method_5();
			int bufferContextGeneration = GControl1.BufferContextGeneration;
			graphicsContext2.Dispose();
			graphicsContext2 = null;
			graphicsContext2 = Class0.NewContext(gcontrol);
			int bufferContextGeneration2 = GControl1.BufferContextGeneration;
			Class0.Require(bufferContextGeneration2 > bufferContextGeneration, "Fresh context did not advance buffer generation.");
			int num = Class0.Program();
			try
			{
				GL.UseProgram(num);
				GL.Disable(3089);
				GL.Disable(3042);
				GL.Disable(2929);
				GL.Viewport(0, 0, 8, 8);
				object value = Class0.DrawAndCheck(gclass, 4, 6, "quad-after-context-loss");
				object value2 = Class0.DrawAndCheck(gclass2, 3, 3, "sequential-after-context-loss");
				GL.BindBuffer(34962, 0);
				GL.BindBuffer(34963, 0);
				GControl1.smethod_18();
				object value3 = Class0.DrawAndCheck(gclass, 4, 6, "quad-after-external-unbind");
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["firstGeneration"] = bufferContextGeneration;
				dictionary["secondGeneration"] = bufferContextGeneration2;
				dictionary["quadEvidence"] = value;
				dictionary["triangleEvidence"] = value2;
				dictionary["bindingEvidence"] = value3;
				result = dictionary;
			}
			finally
			{
				GL.DeleteProgram(num);
			}
		}
		finally
		{
			if (gclass != null)
			{
				gclass.Dispose();
			}
			if (gclass2 != null)
			{
				gclass2.Dispose();
			}
			if (graphicsContext2 != null)
			{
				graphicsContext2.Dispose();
			}
			graphicsContext.MakeCurrent(gcontrol.method_9());
			((IGraphicsContextInternal)graphicsContext).LoadAll();
			GControl1.smethod_9(graphicsContext);
			GControl1.smethod_10();
		}
		return result;
	}

	// Token: 0x06001A9F RID: 6815 RVA: 0x0008D224 File Offset: 0x0008B424
	private static GraphicsContext NewContext(GControl1 gcontrol1_0)
	{
		GraphicsContext graphicsContext = new GraphicsContext(gcontrol1_0.method_7(), gcontrol1_0.method_9(), null, 2, 0, 0);
		GraphicsContext result;
		try
		{
			graphicsContext.MakeCurrent(gcontrol1_0.method_9());
			graphicsContext.LoadAll();
			GControl1.smethod_9(graphicsContext);
			Class0.Require(GL.GetError() == 0, "GL context initialisation returned an error.");
			result = graphicsContext;
		}
		catch
		{
			graphicsContext.Dispose();
			throw;
		}
		return result;
	}

	// Token: 0x06001AA0 RID: 6816 RVA: 0x0008D290 File Offset: 0x0008B490
	private static GStruct144 Vertex(float float_0, float float_1)
	{
		return new GStruct144
		{
			Position = new GStruct84(float_0, float_1),
			Colour = GStruct88.Red
		};
	}

	// Token: 0x06001AA1 RID: 6817 RVA: 0x0008D2C0 File Offset: 0x0008B4C0
	private static object DrawAndCheck(GClass1429<GStruct144> gclass1429_0, int int_0, int int_1, string string_0)
	{
		GL.ClearColor(0f, 0f, 0f, 1f);
		GL.Clear(16384);
		gclass1429_0.BindVertexBuffer(true);
		int integer = GL.GetInteger(34964);
		int integer2 = GL.GetInteger(34965);
		int num;
		GL.GetBufferParameter(34962, 34660, ref num);
		int num2;
		GL.GetBufferParameter(34963, 34660, ref num2);
		int num3;
		GL.GetVertexAttrib(0, 34338, ref num3);
		int num4;
		GL.GetVertexAttrib(1, 34338, ref num4);
		Class0.Require(integer != 0 && integer2 != 0 && GL.IsBuffer(integer) && GL.IsBuffer(integer2), string_0 + ": unbound/invalid GPU buffers.");
		Class0.Require(num == int_0 * GStruct144.Stride && num2 >= int_1 * 2, string_0 + ": missing buffer data.");
		Class0.Require(num3 == 1 && num4 == 1, string_0 + ": disabled vertex attributes.");
		gclass1429_0.method_4(0, int_0);
		byte[] array = new byte[4];
		GL.ReadPixels<byte>(4, 3, 1, 1, 6408, 5121, array);
		ErrorCode error = GL.GetError();
		Class0.Require(error == 0, string_0 + ": " + error.ToString());
		Class0.Require(array[0] > 220 && array[1] < 20 && array[2] < 20, string_0 + ": retained red vertices were not drawn.");
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary["stage"] = string_0;
		dictionary["vertexId"] = integer;
		dictionary["indexId"] = integer2;
		dictionary["vertexBytes"] = num;
		dictionary["indexBytes"] = num2;
		dictionary["positionEnabled"] = num3;
		dictionary["colourEnabled"] = num4;
		dictionary["pixel"] = new object[]
		{
			array[0],
			array[1],
			array[2],
			array[3]
		};
		dictionary["error"] = error.ToString();
		return dictionary;
	}

	// Token: 0x06001AA2 RID: 6818 RVA: 0x0008D510 File Offset: 0x0008B710
	private static int Program()
	{
		int num = Class0.Shader(35633, "#version 120\nattribute vec2 position; attribute vec4 colour; varying vec4 v_colour; void main(){gl_Position=vec4(position,0.0,1.0);v_colour=colour;}");
		int num2 = Class0.Shader(35632, "#version 120\nvarying vec4 v_colour; void main(){gl_FragColor=v_colour;}");
		int num3 = GL.CreateProgram();
		GL.AttachShader(num3, num);
		GL.AttachShader(num3, num2);
		GL.BindAttribLocation(num3, 0, "position");
		GL.BindAttribLocation(num3, 1, "colour");
		GL.LinkProgram(num3);
		int num4;
		GL.GetProgram(num3, 35714, ref num4);
		GL.DeleteShader(num);
		GL.DeleteShader(num2);
		Class0.Require(num4 == 1, "Regression shader link failed.");
		return num3;
	}

	// Token: 0x06001AA3 RID: 6819 RVA: 0x0008D598 File Offset: 0x0008B798
	private static int Shader(ShaderType shaderType_0, string string_0)
	{
		int num = GL.CreateShader(shaderType_0);
		GL.ShaderSource(num, 1, new string[]
		{
			string_0
		}, new int[]
		{
			string_0.Length
		});
		GL.CompileShader(num);
		int num2;
		GL.GetShader(num, 35713, ref num2);
		Class0.Require(num2 == 1, "Regression shader compilation failed.");
		return num;
	}

	// Token: 0x06001AA4 RID: 6820 RVA: 0x0001707B File Offset: 0x0001527B
	private static void Require(bool bool_0, string string_0)
	{
		if (!bool_0)
		{
			throw new InvalidOperationException(string_0);
		}
	}
}
