using System;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000A96 RID: 2710
internal static class Class154
{
	// Token: 0x06004B22 RID: 19234 RVA: 0x00034565 File Offset: 0x00032765
	private static bool smethod_0()
	{
		return !Class154.bool_0 && GClass1187.genum113_1 == GEnum113.Play && GControl1.bool_6 && !Class37.IsOpen && Math.Abs(Class152.smethod_0() - 1.0) > 0.005;
	}

	// Token: 0x06004B23 RID: 19235 RVA: 0x001E645C File Offset: 0x001E465C
	private static bool smethod_1()
	{
		bool result;
		try
		{
			GClass1391 gclass = Class154.gclass1391_0;
			if (gclass != null)
			{
				gclass.Dispose();
			}
			Class154.gclass1391_0 = new GClass1391(GClass1187.gclass1433_0.int_0, GClass1187.gclass1433_0.int_1, null);
			if (Class154.gclass1399_0 == null)
			{
				Class154.gclass1399_0 = GClass1398.smethod_4(GEnum202.Texture2D, "Gamma", Encoding.UTF8.GetBytes("#ifdef GL_ES\n    precision mediump float;\n#endif\n\nvarying vec4 v_Colour;\nvarying vec2 v_TexCoord;\n\nuniform sampler2D m_Sampler;\nuniform float gamma;\n\nvoid main(void)\n{\n    vec4 colour = texture2D(m_Sampler, v_TexCoord);\n    gl_FragColor = vec4(pow(colour.rgb, vec3(1.0 / gamma)), 1.0);\n}\n"));
				if (!Class154.gclass1399_0.bool_0)
				{
					throw new InvalidOperationException("the gamma shader did not link");
				}
			}
			GDelegate130 gdelegate130_;
			if ((gdelegate130_ = Class154.<>O.<0>__OnResized) == null)
			{
				gdelegate130_ = (Class154.<>O.<0>__OnResized = new GDelegate130(Class154.smethod_2));
			}
			GClass1187.smethod_60(gdelegate130_);
			GDelegate130 gdelegate130_2;
			if ((gdelegate130_2 = Class154.<>O.<0>__OnResized) == null)
			{
				gdelegate130_2 = (Class154.<>O.<0>__OnResized = new GDelegate130(Class154.smethod_2));
			}
			GClass1187.smethod_59(gdelegate130_2);
			result = true;
		}
		catch (Exception exception_)
		{
			Class154.bool_0 = true;
			GClass1479.smethod_3(exception_, "setting up gameplay gamma", GEnum206.Runtime);
			result = false;
		}
		return result;
	}

	// Token: 0x06004B24 RID: 19236 RVA: 0x000345A5 File Offset: 0x000327A5
	private static void smethod_2()
	{
		if (Class154.gclass1391_0 != null)
		{
			Class154.smethod_1();
		}
	}

	// Token: 0x06004B25 RID: 19237 RVA: 0x000345B4 File Offset: 0x000327B4
	internal static void smethod_3()
	{
		if (Class154.smethod_0() && (Class154.gclass1391_0 != null || Class154.smethod_1()))
		{
			Class154.gclass1391_0.method_5();
			Class154.bool_1 = true;
			return;
		}
	}

	// Token: 0x06004B26 RID: 19238 RVA: 0x001E6548 File Offset: 0x001E4748
	internal static void Apply()
	{
		if (!Class154.bool_1)
		{
			return;
		}
		Class154.bool_1 = false;
		Class154.gclass1391_0.method_6();
		try
		{
			GControl1.smethod_22(1, 0);
			Class154.gclass1399_0.method_2();
			Class154.gclass1399_0.gclass608_0["gamma"] = (float)Math.Max(0.1, Math.Min(3.0, Class152.smethod_0()));
			Class154.gclass1391_0.method_0().Draw(GStruct84.Zero, GStruct84.Zero, GStruct88.White, new GStruct84(1f, -1f), 0f, null, null);
			Class154.gclass1399_0.method_3();
		}
		catch (Exception exception_)
		{
			Class154.bool_0 = true;
			GClass1479.smethod_3(exception_, "drawing gameplay gamma", GEnum206.Runtime);
		}
		finally
		{
			GControl1.smethod_22(770, 771);
		}
	}

	// Token: 0x0400380F RID: 14351
	private const string string_0 = "#ifdef GL_ES\n    precision mediump float;\n#endif\n\nvarying vec4 v_Colour;\nvarying vec2 v_TexCoord;\n\nuniform sampler2D m_Sampler;\nuniform float gamma;\n\nvoid main(void)\n{\n    vec4 colour = texture2D(m_Sampler, v_TexCoord);\n    gl_FragColor = vec4(pow(colour.rgb, vec3(1.0 / gamma)), 1.0);\n}\n";

	// Token: 0x04003810 RID: 14352
	private static GClass1391 gclass1391_0;

	// Token: 0x04003811 RID: 14353
	private static GClass1399 gclass1399_0;

	// Token: 0x04003812 RID: 14354
	private static bool bool_0;

	// Token: 0x04003813 RID: 14355
	private static bool bool_1;

	// Token: 0x02000A97 RID: 2711
	[CompilerGenerated]
	private static class <>O
	{
		// Token: 0x04003814 RID: 14356
		public static GDelegate130 <0>__OnResized;
	}
}
