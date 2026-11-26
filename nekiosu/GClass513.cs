using System;
using System.IO;
using System.Reflection;
using System.Runtime;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;

// Token: 0x020003CA RID: 970
public static class GClass513
{
	// Token: 0x06001ED7 RID: 7895
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool SetProcessInformation(IntPtr intptr_0, int int_2, ref GClass513.Struct0 struct0_0, int int_3);

	// Token: 0x06001ED8 RID: 7896
	[DllImport("kernel32.dll")]
	private static extern IntPtr GetCurrentProcess();

	// Token: 0x06001ED9 RID: 7897 RVA: 0x0001976B File Offset: 0x0001796B
	public static void smethod_0()
	{
		GClass513.smethod_1();
		GClass513.smethod_3();
	}

	// Token: 0x06001EDA RID: 7898 RVA: 0x0009D9AC File Offset: 0x0009BBAC
	private static void smethod_1()
	{
		try
		{
			if (!GClass513.smethod_2(5U))
			{
				GClass513.smethod_2(1U);
			}
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x06001EDB RID: 7899 RVA: 0x0009D9E0 File Offset: 0x0009BBE0
	private static bool smethod_2(uint uint_2)
	{
		GClass513.Struct0 @struct = new GClass513.Struct0
		{
			uint_0 = 1U,
			uint_1 = uint_2,
			uint_2 = 0U
		};
		return GClass513.SetProcessInformation(GClass513.GetCurrentProcess(), 4, ref @struct, Marshal.SizeOf(typeof(GClass513.Struct0)));
	}

	// Token: 0x06001EDC RID: 7900 RVA: 0x0009DA2C File Offset: 0x0009BC2C
	private static void smethod_3()
	{
		try
		{
			string text = (GClass515.InstallDirectory != null) ? GClass515.CacheDirectory : Path.Combine(GClass515.ExecutableDirectory ?? AppDomain.CurrentDomain.BaseDirectory, "Data", "nekiosu");
			Directory.CreateDirectory(text);
			ProfileOptimization.SetProfileRoot(text);
			ProfileOptimization.StartProfile("startup.jitprofile");
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x06001EDD RID: 7901 RVA: 0x0009DA94 File Offset: 0x0009BC94
	internal static void smethod_4(GClass1095 gclass1095_0)
	{
		if (gclass1095_0 == null)
		{
			return;
		}
		if (GClass1187.genum113_1 == GEnum113.Play)
		{
			try
			{
				foreach (string text in GClass513.string_0)
				{
					GClass1380[] judgementTextures = gclass1095_0.GetJudgementTextures(text);
					if (judgementTextures != null && judgementTextures.Length != 0 && judgementTextures[0] != null)
					{
						string[] array2 = new string[]
						{
							"particle50",
							"particle100",
							"particle300"
						};
						for (int j = 0; j < array2.Length; j++)
						{
							GClass1422.smethod_1(array2[j], judgementTextures[0].genum199_0, null);
						}
					}
				}
				GClass1422.smethod_1("lighting", (GEnum199)7, null);
			}
			catch (Exception exception_)
			{
				GClass1479.smethod_3(exception_, "loading the judgement graphics ahead", GEnum206.Runtime);
			}
		}
		if (Interlocked.Exchange(ref GClass513.int_1, 1) == 0)
		{
			ThreadStart start;
			if ((start = GClass513.<>O.<0>__CompileGameplayCodeSafely) == null)
			{
				start = (GClass513.<>O.<0>__CompileGameplayCodeSafely = new ThreadStart(GClass513.smethod_5));
			}
			new Thread(start)
			{
				IsBackground = true,
				Priority = ThreadPriority.BelowNormal,
				Name = "Gameplay code warm-up"
			}.Start();
		}
	}

	// Token: 0x06001EDE RID: 7902 RVA: 0x0009DB9C File Offset: 0x0009BD9C
	private static void smethod_5()
	{
		try
		{
			GClass513.smethod_6();
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "compiling the gameplay code ahead", GEnum206.Runtime);
		}
	}

	// Token: 0x06001EDF RID: 7903 RVA: 0x0009DBD0 File Offset: 0x0009BDD0
	private static void smethod_6()
	{
		Type[] types;
		try
		{
			types = typeof(GClass513).Assembly.GetTypes();
		}
		catch (ReflectionTypeLoadException ex)
		{
			types = ex.Types;
		}
		foreach (Type type in types)
		{
			if (!(type == null) && !type.ContainsGenericParameters && !type.IsInterface && (GClass513.smethod_8(type.Namespace) || type.IsDefined(typeof(Attribute2), false)))
			{
				MethodInfo[] methods = type.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				for (int j = 0; j < methods.Length; j++)
				{
					GClass513.smethod_7(methods[j]);
				}
				ConstructorInfo[] constructors = type.GetConstructors(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				for (int j = 0; j < constructors.Length; j++)
				{
					GClass513.smethod_7(constructors[j]);
				}
			}
		}
	}

	// Token: 0x06001EE0 RID: 7904 RVA: 0x0009DCB0 File Offset: 0x0009BEB0
	private static void smethod_7(MethodBase methodBase_0)
	{
		if (!methodBase_0.IsAbstract && !methodBase_0.ContainsGenericParameters && (methodBase_0.MethodImplementationFlags & MethodImplAttributes.InternalCall) == MethodImplAttributes.IL && methodBase_0.GetMethodBody() != null)
		{
			try
			{
				RuntimeHelpers.PrepareMethod(methodBase_0.MethodHandle);
			}
			catch (Exception)
			{
			}
			return;
		}
	}

	// Token: 0x06001EE1 RID: 7905 RVA: 0x0009DD08 File Offset: 0x0009BF08
	private static bool smethod_8(string string_2)
	{
		if (string_2 == null)
		{
			return false;
		}
		foreach (string text in GClass513.string_1)
		{
			if (string_2 == text || string_2.StartsWith(text + ".", StringComparison.Ordinal))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x04000FD4 RID: 4052
	private const int int_0 = 4;

	// Token: 0x04000FD5 RID: 4053
	private const uint uint_0 = 1U;

	// Token: 0x04000FD6 RID: 4054
	private const uint uint_1 = 4U;

	// Token: 0x04000FD7 RID: 4055
	private static readonly string[] string_0 = new string[]
	{
		"hit0",
		"hit50",
		"hit100",
		"hit100k",
		"hit300",
		"hit300k",
		"hit300g"
	};

	// Token: 0x04000FD8 RID: 4056
	private static readonly string[] string_1 = new string[]
	{
		"",
		"",
		"",
		"",
		""
	};

	// Token: 0x04000FD9 RID: 4057
	private static int int_1;

	// Token: 0x020003CB RID: 971
	private struct Struct0
	{
		// Token: 0x04000FDA RID: 4058
		public uint uint_0;

		// Token: 0x04000FDB RID: 4059
		public uint uint_1;

		// Token: 0x04000FDC RID: 4060
		public uint uint_2;
	}

	// Token: 0x020003CC RID: 972
	[CompilerGenerated]
	private static class <>O
	{
		// Token: 0x04000FDD RID: 4061
		public static ThreadStart <0>__CompileGameplayCodeSafely;
	}
}
