using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using OpenTK.Graphics.OpenGL;

// Token: 0x020003E8 RID: 1000
internal static class Class4
{
	// Token: 0x06001F8A RID: 8074 RVA: 0x000A2600 File Offset: 0x000A0800
	internal static void smethod_0()
	{
		if (Environment.GetEnvironmentVariable("OSU_OFFLINE_SMOKE") != "1")
		{
			return;
		}
		Class4.bool_1 = (Environment.GetEnvironmentVariable("OSU_OFFLINE_SMOKE_EXTENDED") == "1");
		Class4.bool_2 = (Environment.GetEnvironmentVariable("OSU_OFFLINE_SMOKE_LOCAL") == "1");
		Class4.int_2 = Thread.CurrentThread.ManagedThreadId;
		Class4.string_0 = Path.Combine(Environment.CurrentDirectory, "offline-gameplay-smoke.json");
		Class4.string_1 = Path.Combine(Environment.CurrentDirectory, "Songs", "Offline Recovery Test", "Offline Recovery - Training (Offline) [Standard].osu");
		Class4.dictionary_0["status"] = "running";
		Class4.dictionary_0["suite"] = (Class4.bool_2 ? "local-workflow-regression" : (Class4.bool_1 ? "editor-roundtrip-regression" : "single-autoplay"));
		if (Class4.bool_1 && (Environment.GetEnvironmentVariable("OSU_OFFLINE_SMOKE_CASE_LIMIT") != null || Environment.GetEnvironmentVariable("OSU_OFFLINE_SMOKE_CASE_START") != null))
		{
			Class4.dictionary_0["suite"] = "editor-roundtrip-diagnostic";
		}
		Class4.dictionary_0["expectedObjects"] = 30;
		Class4.dictionary_0["fixture"] = Class4.string_1;
		Class4.dictionary_0["processId"] = Process.GetCurrentProcess().Id;
		Class4.dictionary_0["mainThread"] = Class4.int_2;
		Class4.dateTime_0 = DateTime.UtcNow;
		Class4.dictionary_0["startedUtc"] = Class4.dateTime_0.ToString("o");
		Class4.dictionary_0["stages"] = Class4.list_0;
		Class4.stopwatch_0.Start();
		Class4.dictionary_0["initialLocalState"] = Class4.smethod_5();
		Class4.smethod_13("armed", "Waiting for the recovered game's WinForms message pump.");
		if (Environment.GetEnvironmentVariable("OSU_OFFLINE_SMOKE_SLIDER_PATH") == "1")
		{
			try
			{
				Class4.smethod_12("sliderPathGeometry", Class4.smethod_21());
			}
			catch (Exception ex)
			{
				bool bool_ = false;
				string str = "Slider path geometry failed: ";
				Exception ex2 = ex;
				Class4.Finish(bool_, str + ((ex2 != null) ? ex2.ToString() : null), true);
			}
		}
		Class4.timer_1 = new System.Threading.Timer(delegate(object object_0)
		{
			Class4.Finish(false, "Gameplay watchdog expired before verified results.", true);
		}, null, (Class4.bool_1 || Class4.bool_2) ? 180000 : 60000, -1);
		Class4.timer_0 = new System.Windows.Forms.Timer
		{
			Interval = 200
		};
		System.Windows.Forms.Timer timer = Class4.timer_0;
		EventHandler value;
		if ((value = Class4.<>O.<0>__Tick) == null)
		{
			value = (Class4.<>O.<0>__Tick = new EventHandler(Class4.smethod_2));
		}
		timer.Tick += value;
		EventHandler value2;
		if ((value2 = Class4.<>O.<1>__ArmUiTimer) == null)
		{
			value2 = (Class4.<>O.<1>__ArmUiTimer = new EventHandler(Class4.smethod_1));
		}
		Application.Idle += value2;
	}

	// Token: 0x06001F8B RID: 8075 RVA: 0x00019CE1 File Offset: 0x00017EE1
	private static void smethod_1(object sender, EventArgs e)
	{
		EventHandler value;
		if ((value = Class4.<>O.<1>__ArmUiTimer) == null)
		{
			value = (Class4.<>O.<1>__ArmUiTimer = new EventHandler(Class4.smethod_1));
		}
		Application.Idle -= value;
		if (Volatile.Read(ref Class4.int_1) == 0)
		{
			Class4.timer_0.Start();
		}
	}

	// Token: 0x06001F8C RID: 8076 RVA: 0x000A28D0 File Offset: 0x000A0AD0
	private static void smethod_2(object sender, EventArgs e)
	{
		if (Volatile.Read(ref Class4.int_1) != 0)
		{
			return;
		}
		try
		{
			if (Thread.CurrentThread.ManagedThreadId != Class4.int_2)
			{
				throw new InvalidOperationException("Smoke callback ran outside the startup STA thread.");
			}
			Class4.smethod_7();
			if (Class4.bool_2)
			{
				Class4.Class6.smethod_0();
			}
			else if (Class4.bool_1)
			{
				Class4.Class5.smethod_4();
			}
			else
			{
				Type type_ = Class4.smethod_10("1662");
				object obj = Class4.Get(type_, null, "currentMode");
				object obj2 = Class4.Get(type_, null, "currentScreen");
				int num = Convert.ToInt32(Class4.Get(type_, null, "transitionState"));
				if (Class4.int_0 == 0)
				{
					if (Class4.stopwatch_0.Elapsed.TotalSeconds >= 3.0 && obj2 != null && !(obj.ToString() != "Menu"))
					{
						if (num == 2)
						{
							if (!File.Exists(Class4.string_1))
							{
								throw new FileNotFoundException("Generated smoke fixture is absent from this isolated run's Songs folder.", Class4.string_1);
							}
							if (Application.OpenForms.Count != 0)
							{
								Class4.smethod_13("menu-ready", "Recovered menu and window are running on the startup thread.");
								Class4.Invoke(type_, null, "SetMode", new object[]
								{
									GEnum113.SelectPlay,
									false
								});
								Class4.int_0 = 1;
							}
						}
					}
				}
				else if (Class4.int_0 == 1)
				{
					if (!(obj.ToString() != "SelectPlay") && obj2 != null && !(obj2.GetType().Name != "SongSelectionScreen"))
					{
						if (num == 2)
						{
							Type type_2 = Class4.smethod_10("1272");
							ICollection collection = Class4.Get(type_2, null, "beatmaps") as ICollection;
							if (collection != null && collection.Count != 0)
							{
								Class4.smethod_13("song-selection-ready", "Imported song database contains " + collection.Count.ToString() + " local difficulties.");
								Class4.object_1 = Class4.smethod_4(Class4.string_1, 30);
								int num2 = Convert.ToInt32(Class4.Get(Class4.object_1.GetType(), Class4.object_1, "hitObjectCount"));
								Class4.smethod_12("parsedObjects", num2);
								if (num2 != 30)
								{
									throw new InvalidOperationException("Recovered beatmap parser found " + num2.ToString() + " objects, expected 30.");
								}
								Class4.Invoke(type_2, null, "SetCurrentBeatmap", new object[]
								{
									Class4.object_1
								});
								Class4.Invoke(type_2, null, "LoadTrackFor", new object[]
								{
									Class4.object_1
								});
								Class4.Set(Class4.smethod_10("2019"), null, "enabledMods", GEnum148.Autoplay);
								Class4.smethod_13("fixture-selected", "Recovered parser read all 30 objects; local preview and Autoplay were enabled.");
								Class4.int_0 = 2;
							}
						}
					}
				}
				else if (Class4.int_0 == 2)
				{
					if (!(obj.ToString() != "SelectPlay"))
					{
						if (num == 2)
						{
							Class4.Invoke(obj2.GetType(), obj2, "StartPlay", Array.Empty<object>());
							Class4.smethod_13("play-requested", "Invoked the real song-selection start handler.");
							Class4.int_0 = 3;
						}
					}
				}
				else if (Class4.int_0 == 3)
				{
					if (obj.ToString() == "Play")
					{
						Class4.smethod_8();
						if (!Class4.bool_0)
						{
							object obj3 = Class4.Get(Class4.smethod_10("2486"), obj2, "ObjectManager");
							if (obj3 != null)
							{
								int num3 = Convert.ToInt32(Class4.Get(obj3.GetType(), obj3, "HitObjectCount"));
								if (num3 != 0)
								{
									Class4.smethod_12("gameplayObjects", num3);
									if (num3 != 30)
									{
										throw new InvalidOperationException("Gameplay loaded " + num3.ToString() + " objects, expected 30.");
									}
									Class4.bool_0 = true;
									Class4.smethod_13("gameplay-observed", "Recovered player loaded 30 hit objects and entered Play.");
								}
							}
						}
					}
					else if (obj.ToString() == "Rank" && Class4.bool_0 && num == 2)
					{
						Class4.smethod_8();
						if (Class4.object_2 == null)
						{
							throw new InvalidOperationException("Results appeared without a recovered score object.");
						}
						int num4 = Class4.smethod_9("Count300");
						int num5 = Class4.smethod_9("Count100");
						int num6 = Class4.smethod_9("Count50");
						int num7 = Class4.smethod_9("CountMiss");
						Class4.smethod_12("judgements", new Dictionary<string, object>
						{
							{
								"great300",
								num4
							},
							{
								"good100",
								num5
							},
							{
								"meh50",
								num6
							},
							{
								"miss",
								num7
							}
						});
						Class4.smethod_13("results-observed", "Recovered results screen reached after Autoplay.");
						Class4.Finish(num4 == 30 && num5 == 0 && num6 == 0 && num7 == 0, string.Concat(new string[]
						{
							"Results: ",
							num4.ToString(),
							" great, ",
							num5.ToString(),
							" good, ",
							num6.ToString(),
							" meh, ",
							num7.ToString(),
							" miss."
						}), false);
					}
				}
			}
		}
		catch (Exception innerException)
		{
			if (innerException is TargetInvocationException && innerException.InnerException != null)
			{
				innerException = innerException.InnerException;
			}
			Class4.smethod_12("exception", innerException.ToString());
			Class4.Finish(false, "Smoke stage failed: " + innerException.Message, false);
		}
	}

	// Token: 0x06001F8D RID: 8077 RVA: 0x00019D19 File Offset: 0x00017F19
	internal static bool smethod_3(out GStruct172 gstruct172_0)
	{
		gstruct172_0 = default(GStruct172);
		return (Class4.bool_1 || Class4.bool_2) && Volatile.Read(ref Class4.int_1) == 0 && (Class4.bool_2 || Class4.Class5.smethod_3(out gstruct172_0));
	}

	// Token: 0x06001F8E RID: 8078 RVA: 0x000A2E6C File Offset: 0x000A106C
	private static GClass1051 smethod_4(string string_2, int int_3)
	{
		if (!File.Exists(string_2))
		{
			throw new FileNotFoundException("Generated fixture is absent from the preserved game Songs folder.", string_2);
		}
		GClass1051 gclass = new GClass1051(string_2);
		if (gclass.int_12 != int_3)
		{
			string[] array = new string[5];
			array[0] = "Fixture parser count mismatch: ";
			int num = 1;
			int int_4 = gclass.int_12;
			array[num] = int_4.ToString();
			array[2] = " versus ";
			array[3] = int_3.ToString();
			array[4] = ".";
			throw new InvalidOperationException(string.Concat(array));
		}
		string fullPath = Path.GetFullPath(string_2);
		GClass1051 gclass2 = GClass1507.list_0.Find((GClass1051 gclass1051_0) => !gclass1051_0.bool_10 && string.Equals(Path.GetFullPath(gclass1051_0.method_66()), fullPath, StringComparison.OrdinalIgnoreCase));
		if (gclass2 == null)
		{
			throw new InvalidOperationException("Generated fixture has not been imported into the live song database: " + fullPath);
		}
		if (gclass2.int_12 != int_3)
		{
			string[] array2 = new string[5];
			array2[0] = "Imported fixture count mismatch: ";
			int num2 = 1;
			int int_4 = gclass2.int_12;
			array2[num2] = int_4.ToString();
			array2[2] = " versus ";
			array2[3] = int_3.ToString();
			array2[4] = ".";
			throw new InvalidOperationException(string.Concat(array2));
		}
		return gclass2;
	}

	// Token: 0x06001F8F RID: 8079 RVA: 0x000A2F80 File Offset: 0x000A1180
	private static Dictionary<string, object> smethod_5()
	{
		string currentDirectory = Environment.CurrentDirectory;
		SortedSet<string> sortedSet = new SortedSet<string>(StringComparer.OrdinalIgnoreCase)
		{
			"osu!.cfg",
			"osu!.db",
			"scores.db",
			"Data/compatibility-persistence-marker.txt"
		};
		foreach (string path in Directory.GetFiles(currentDirectory, "osu!*.cfg", SearchOption.TopDirectoryOnly))
		{
			sortedSet.Add(Path.GetFileName(path));
		}
		List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
		foreach (string text in sortedSet)
		{
			string text2 = Path.Combine(currentDirectory, text.Replace('/', Path.DirectorySeparatorChar));
			FileInfo fileInfo = new FileInfo(text2);
			Dictionary<string, object> dictionary = new Dictionary<string, object>
			{
				{
					"name",
					text
				},
				{
					"exists",
					fileInfo.Exists
				}
			};
			if (fileInfo.Exists)
			{
				dictionary["sha256"] = Class4.smethod_6(text2);
				dictionary["bytes"] = fileInfo.Length;
				dictionary["lastWriteUtc"] = fileInfo.LastWriteTimeUtc.ToString("o");
			}
			list.Add(dictionary);
		}
		string location = typeof(Class4).Assembly.Location;
		return new Dictionary<string, object>
		{
			{
				"capturedBeforeBootstrap",
				true
			},
			{
				"files",
				list
			},
			{
				"mainArtifact",
				new Dictionary<string, object>
				{
					{
						"name",
						Path.GetFileName(location)
					},
					{
						"sha256",
						Class4.smethod_6(location)
					}
				}
			}
		};
	}

	// Token: 0x06001F90 RID: 8080 RVA: 0x000A3160 File Offset: 0x000A1360
	private static string smethod_6(string string_2)
	{
		string result;
		using (FileStream fileStream = File.OpenRead(string_2))
		{
			using (SHA256 sha = SHA256.Create())
			{
				result = BitConverter.ToString(sha.ComputeHash(fileStream)).Replace("-", string.Empty).ToLowerInvariant();
			}
		}
		return result;
	}

	// Token: 0x06001F91 RID: 8081 RVA: 0x000A31D0 File Offset: 0x000A13D0
	private static void smethod_7()
	{
		if (Class4.stopwatch_0.Elapsed.TotalSeconds - Class4.double_0 < 1.0)
		{
			return;
		}
		Class4.double_0 = Class4.stopwatch_0.Elapsed.TotalSeconds;
		string path = Path.Combine(Environment.CurrentDirectory, "Logs", "runtime.log");
		if (!File.Exists(path))
		{
			return;
		}
		using (FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Write | FileShare.Delete))
		{
			using (StreamReader streamReader = new StreamReader(fileStream))
			{
				DateTime t = new DateTime(Class4.dateTime_0.Ticks - Class4.dateTime_0.Ticks % 10000000L, DateTimeKind.Utc);
				string text;
				while ((text = streamReader.ReadLine()) != null)
				{
					DateTime t2;
					if (text.Length >= 22 && DateTime.TryParseExact(text.Substring(0, 19), "yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out t2) && !(t2 < t))
					{
						string text2 = text.Substring(21);
						if (text2.StartsWith("ERROR", StringComparison.Ordinal) || text2.Contains("Exception:"))
						{
							Class4.smethod_12("runtimeError", text);
							throw new InvalidOperationException("Current gameplay run logged an error: " + text2);
						}
					}
				}
			}
		}
	}

	// Token: 0x06001F92 RID: 8082 RVA: 0x000A332C File Offset: 0x000A152C
	private static void smethod_8()
	{
		object obj = Class4.Get(Class4.smethod_10("2486"), null, "CurrentScore");
		if (obj != null)
		{
			Class4.object_2 = obj;
		}
		if (Class4.object_2 != null)
		{
			Class4.smethod_12("observedGreat300", Class4.smethod_9("Count300"));
		}
	}

	// Token: 0x06001F93 RID: 8083 RVA: 0x00019D4D File Offset: 0x00017F4D
	private static int smethod_9(string string_2)
	{
		return Convert.ToInt32(Class4.Get(Class4.object_2.GetType(), Class4.object_2, string_2));
	}

	// Token: 0x06001F94 RID: 8084 RVA: 0x00019D69 File Offset: 0x00017F69
	private static Type smethod_10(string string_2)
	{
		return typeof(Class4).Assembly.GetType(string_2, true);
	}

	// Token: 0x06001F95 RID: 8085 RVA: 0x000A3378 File Offset: 0x000A1578
	private static FieldInfo smethod_11(Type type_0, string string_2)
	{
		Type type = type_0;
		while (type != null)
		{
			FieldInfo field = type.GetField(string_2, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null)
			{
				return field;
			}
			type = type.BaseType;
		}
		throw new MissingFieldException(type_0.FullName, string_2);
	}

	// Token: 0x06001F96 RID: 8086 RVA: 0x00019D81 File Offset: 0x00017F81
	private static object Get(Type type_0, object object_3, string string_2)
	{
		return Class4.smethod_11(type_0, string_2).GetValue(object_3);
	}

	// Token: 0x06001F97 RID: 8087 RVA: 0x00019D90 File Offset: 0x00017F90
	private static void Set(Type type_0, object object_3, string string_2, object object_4)
	{
		Class4.smethod_11(type_0, string_2).SetValue(object_3, object_4);
	}

	// Token: 0x06001F98 RID: 8088 RVA: 0x000A33BC File Offset: 0x000A15BC
	private static object Invoke(Type type_0, object object_3, string string_2, params object[] object_4)
	{
		foreach (MethodInfo methodInfo in type_0.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
		{
			if (methodInfo.Name == string_2 && methodInfo.GetParameters().Length == object_4.Length)
			{
				return methodInfo.Invoke(object_3, object_4);
			}
		}
		throw new MissingMethodException(type_0.FullName, string_2);
	}

	// Token: 0x06001F99 RID: 8089 RVA: 0x000A3418 File Offset: 0x000A1618
	private static void smethod_12(string string_2, object object_3)
	{
		object obj = Class4.object_0;
		lock (obj)
		{
			Class4.dictionary_0[string_2] = object_3;
			Class4.Save();
		}
	}

	// Token: 0x06001F9A RID: 8090 RVA: 0x000A3464 File Offset: 0x000A1664
	private static void smethod_13(string string_2, string string_3)
	{
		object obj = Class4.object_0;
		lock (obj)
		{
			Class4.list_0.Add(new Dictionary<string, object>
			{
				{
					"stage",
					string_2
				},
				{
					"elapsedSeconds",
					Class4.stopwatch_0.Elapsed.TotalSeconds
				},
				{
					"detail",
					string_3
				}
			});
			Class4.Save();
		}
	}

	// Token: 0x06001F9B RID: 8091 RVA: 0x00019DA0 File Offset: 0x00017FA0
	private static void Save()
	{
		File.WriteAllText(Class4.string_0, Class4.smethod_14(Class4.dictionary_0));
	}

	// Token: 0x06001F9C RID: 8092 RVA: 0x000A34EC File Offset: 0x000A16EC
	private static string smethod_14(object object_3)
	{
		if (object_3 == null)
		{
			return "null";
		}
		if (object_3 is string)
		{
			StringBuilder stringBuilder = new StringBuilder("\"");
			string text = (string)object_3;
			int i = 0;
			while (i < text.Length)
			{
				char c = text[i];
				if (c == '\\')
				{
					goto IL_77;
				}
				if (c == '"')
				{
					goto IL_77;
				}
				if (c < ' ')
				{
					StringBuilder stringBuilder2 = stringBuilder.Append("\\u");
					int num = (int)c;
					stringBuilder2.Append(num.ToString("x4"));
				}
				else
				{
					stringBuilder.Append(c);
				}
				IL_87:
				i++;
				continue;
				IL_77:
				stringBuilder.Append('\\').Append(c);
				goto IL_87;
			}
			return stringBuilder.Append('"').ToString();
		}
		if (object_3 is bool)
		{
			if (!(bool)object_3)
			{
				return "false";
			}
			return "true";
		}
		else
		{
			IDictionary dictionary = object_3 as IDictionary;
			if (dictionary != null)
			{
				StringBuilder stringBuilder3 = new StringBuilder("{");
				foreach (object obj in dictionary)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					if (stringBuilder3.Length > 1)
					{
						stringBuilder3.Append(',');
					}
					stringBuilder3.Append(Class4.smethod_14(dictionaryEntry.Key.ToString())).Append(':').Append(Class4.smethod_14(dictionaryEntry.Value));
				}
				return stringBuilder3.Append('}').ToString();
			}
			IEnumerable enumerable = object_3 as IEnumerable;
			if (enumerable != null)
			{
				StringBuilder stringBuilder4 = new StringBuilder("[");
				foreach (object object_4 in enumerable)
				{
					if (stringBuilder4.Length > 1)
					{
						stringBuilder4.Append(',');
					}
					stringBuilder4.Append(Class4.smethod_14(object_4));
				}
				return stringBuilder4.Append(']').ToString();
			}
			return ((IFormattable)object_3).ToString(null, CultureInfo.InvariantCulture);
		}
	}

	// Token: 0x06001F9D RID: 8093 RVA: 0x000A370C File Offset: 0x000A190C
	private static void Finish(bool bool_3, string string_2, bool bool_4)
	{
		if (Interlocked.CompareExchange(ref Class4.int_1, 1, 0) != 0)
		{
			return;
		}
		object obj = Class4.object_0;
		lock (obj)
		{
			Class4.dictionary_0["status"] = (bool_3 ? "passed" : "failed");
			Class4.dictionary_0["reason"] = string_2;
			Class4.dictionary_0["timedOut"] = bool_4;
			Class4.dictionary_0["observedPlay"] = Class4.bool_0;
			Class4.dictionary_0["elapsedSeconds"] = Class4.stopwatch_0.Elapsed.TotalSeconds;
			try
			{
				Class4.Save();
			}
			catch
			{
			}
		}
		if (!bool_4)
		{
			Class4.timer_0.Stop();
			for (int i = Application.OpenForms.Count - 1; i >= 0; i--)
			{
				try
				{
					Application.OpenForms[i].Close();
				}
				catch
				{
				}
			}
		}
		Class4.timer_1.Dispose();
		Environment.Exit(bool_3 ? 0 : 2);
	}

	// Token: 0x06001F9E RID: 8094 RVA: 0x000A3848 File Offset: 0x000A1A48
	private static void smethod_15(Action<string, bool> action_0)
	{
		GClass935 gclass = new GClass935();
		action_0("empty taiko accuracy", gclass.CalculateAccuracy() == 0f);
		gclass.ushort_1 = 3;
		gclass.ushort_0 = 2;
		gclass.ushort_5 = 1;
		action_0("taiko judgement totals", gclass.GetJudgementCount() == 6 && gclass.GetSuccessfulJudgementCount() == 5);
		action_0("taiko half-weight good accuracy", Math.Abs(gclass.CalculateAccuracy() - 0.6666667f) < 1E-06f);
		GClass938 gclass2 = new GClass938();
		action_0("empty catch accuracy", gclass2.CalculateAccuracy() == 1f);
		gclass2.ushort_1 = 2;
		gclass2.ushort_0 = 3;
		gclass2.ushort_2 = 4;
		gclass2.ushort_4 = 2;
		gclass2.ushort_5 = 1;
		action_0("catch accuracy counts fruit and droplets equally", gclass2.GetJudgementCount() == 12 && gclass2.GetSuccessfulJudgementCount() == 9 && gclass2.CalculateAccuracy() == 0.75f);
		GClass937 gclass3 = new GClass937();
		action_0("empty mania accuracy", gclass3.CalculateAccuracy() == 1f);
		gclass3.ushort_1 = 1;
		gclass3.ushort_3 = 1;
		gclass3.ushort_4 = 1;
		gclass3.ushort_0 = 1;
		gclass3.ushort_2 = 1;
		gclass3.ushort_5 = 1;
		action_0("mania legacy accuracy weights", Math.Abs(gclass3.CalculateAccuracy() - 0.5277778f) < 1E-06f);
		gclass3.gclass615_0 = GEnum148.ScoreV2;
		action_0("mania ScoreV2 accuracy weights", Math.Abs(gclass3.CalculateAccuracy() - 0.5218579f) < 1E-06f);
		foreach (bool flag in new bool[]
		{
			default(bool),
			true
		})
		{
			GStruct116 gstruct = new GStruct116
			{
				int_1 = 1234,
				ushort_1 = 3,
				ushort_0 = 2,
				ushort_2 = 1,
				ushort_3 = 4,
				ushort_4 = 5,
				ushort_5 = 6,
				int_2 = 45678,
				ushort_6 = 7,
				ushort_7 = 8,
				bool_1 = false,
				int_0 = 123,
				bool_0 = true,
				bool_2 = flag,
				double_0 = 321.5,
				double_1 = 987.25
			};
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (GClass1289 gclass4 = new GClass1289(memoryStream))
				{
					gstruct.WriteTo(gclass4);
					gclass4.Flush();
					byte[] array2 = memoryStream.ToArray();
					action_0("snapshot serialized size V2=" + flag.ToString(), array2.Length == (flag ? 45 : 29));
					GStruct116 gstruct2 = new GStruct116(new MemoryStream(array2));
					action_0("snapshot score and judgement roundtrip V2=" + flag.ToString(), gstruct2.int_1 == 1234 && gstruct2.int_2 == 45678 && gstruct2.ushort_1 == 3 && gstruct2.ushort_0 == 2 && gstruct2.ushort_2 == 1 && gstruct2.ushort_3 == 4 && gstruct2.ushort_4 == 5 && gstruct2.ushort_5 == 6);
					action_0("snapshot health and combo roundtrip V2=" + flag.ToString(), gstruct2.int_0 == 123 && gstruct2.bool_0 && gstruct2.ushort_6 == 7 && gstruct2.ushort_7 == 8 && !gstruct2.bool_1);
					action_0("snapshot optional ScoreV2 roundtrip V2=" + flag.ToString(), gstruct2.bool_2 == flag && gstruct2.double_0 == (flag ? 321.5 : 0.0) && gstruct2.double_1 == (flag ? 987.25 : 0.0));
				}
			}
		}
		GClass1042 gclass5 = new GClass1042(new GClass934());
		action_0("ScoreV2 without captured baseline has zero score", gclass5.GetScore() == 0);
		GClass1046 gclass6 = new GClass1046((GEnum162)1024, true, true);
		GClass1046 gclass7 = new GClass1046((GEnum162)1024, true, true);
		GClass1046 gclass8 = new GClass1046((GEnum162)8192, false, false);
		gclass5.method_1(gclass6);
		gclass5.method_1(gclass7);
		gclass5.method_1(gclass8);
		action_0("ScoreV2 combo advances only on combo events", gclass6.int_0 == 1 && gclass7.int_0 == 2 && gclass8.int_0 == 2);
		action_0("ScoreV2 separates combo and bonus score", gclass5.double_0 == 690.0 && gclass5.double_1 == 100.0);
		gclass5.Reset(true);
		action_0("ScoreV2 baseline capture clears live accumulators", gclass5.double_0 == 0.0 && gclass5.double_1 == 0.0);
		action_0("ScoreV2 captures judgement and combo baselines", (int)typeof(GClass1040).GetField("BaselineJudgementCount", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(gclass5) == 2 && (int)typeof(GClass1040).GetField("BaselineCombo", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(gclass5) == 2 && (double)typeof(GClass1040).GetField("BaselineComboScore", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(gclass5) == 690.0);
		GClass1046 gclass9 = new GClass1046((GEnum162)1024, true, true);
		gclass5.method_1(gclass9);
		action_0("ScoreV2 starts a fresh live combo after reset", gclass9.int_0 == 1 && gclass5.double_0 == 330.0);
		gclass5.Reset(false);
		action_0("ScoreV2 retry reset preserves captured baseline", gclass5.double_0 == 0.0 && (double)typeof(GClass1040).GetField("BaselineComboScore", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(gclass5) == 690.0);
		GEnum186[] array3 = new GEnum186[]
		{
			GEnum186.Left1,
			GEnum186.Left2,
			GEnum186.Right1,
			GEnum186.Right2,
			GEnum186.Smoke
		};
		for (int j = 0; j < 32; j++)
		{
			GEnum186 genum = GEnum186.None;
			for (int k = 0; k < array3.Length; k++)
			{
				if ((j & 1 << k) != 0)
				{
					genum |= array3[k];
				}
			}
			action_0("replay pointer flags mask " + j.ToString(), GClass1340.smethod_40((j & 1) != 0, (j & 2) != 0, (j & 4) != 0, (j & 8) != 0, (j & 16) != 0) == genum);
		}
		Dictionary<FieldInfo, object> dictionary = new Dictionary<FieldInfo, object>();
		foreach (string name in new string[]
		{
			"leftButton",
			"rightButton",
			"middleButton",
			"backButton",
			"forwardButton",
			"pendingLeftButton",
			"pendingRightButton",
			"pendingMiddleButton",
			"pendingBackButton",
			"pendingForwardButton"
		})
		{
			FieldInfo field = typeof(GClass1340).GetField(name, BindingFlags.Static | BindingFlags.NonPublic);
			dictionary.Add(field, field.GetValue(null));
			field.SetValue(null, GEnum103.Released);
		}
		try
		{
			GClass1340.smethod_2(GEnum103.Pressed);
			GClass1340.smethod_2(GEnum103.Released);
			action_0("pointer press remains latched until advance", GClass1340.smethod_1() == GEnum103.Pressed);
			action_0("pending pointer release advances", GClass1340.smethod_45() && GClass1340.smethod_1() == GEnum103.Released);
			action_0("unchanged pointer advance reports false", !GClass1340.smethod_45());
		}
		finally
		{
			foreach (KeyValuePair<FieldInfo, object> keyValuePair in dictionary)
			{
				keyValuePair.Key.SetValue(null, keyValuePair.Value);
			}
		}
		GClass1600 gclass10 = (GClass1600)FormatterServices.GetUninitializedObject(typeof(GClass1600));
		GClass1599 gclass11 = (GClass1599)FormatterServices.GetUninitializedObject(typeof(GClass1599));
		try
		{
			GStruct84 gstruct3 = new GStruct84(123.25f, -45.5f);
			gclass10.SetPosition(gstruct3);
			gclass11.SetPosition(gstruct3);
			action_0("system mouse position setter stores coordinates", gclass10.GetPosition() == gstruct3);
			action_0("raw mouse position setter stores coordinates", gclass11.GetPosition() == gstruct3);
		}
		finally
		{
			GC.SuppressFinalize(gclass10);
			GC.SuppressFinalize(gclass11);
		}
	}

	// Token: 0x06001F9F RID: 8095 RVA: 0x000A4138 File Offset: 0x000A2338
	private static Dictionary<string, object> smethod_16(GClass1095 gclass1095_0)
	{
		List<string> checks = new List<string>();
		Action<string, bool> action = delegate(string string_0, bool bool_0)
		{
			if (!bool_0)
			{
				throw new InvalidOperationException("Gameplay scoring/locking: " + string_0);
			}
			checks.Add(string_0);
		};
		int int_ = GClass1519.int_4;
		bool bool_ = GClass567.bool_11;
		List<GClass1056> list_ = gclass1095_0.list_4;
		int count = gclass1095_0.list_3.Count;
		GClass1095 gclass = (GClass1095)typeof(object).GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(gclass1095_0, null);
		gclass.gclass1405_0 = null;
		gclass.list_4 = new List<GClass1056>();
		GClass1076 gclass2 = new GClass1076(gclass)
		{
			int_0 = 900,
			int_1 = 996
		};
		GClass1076 gclass3 = new GClass1076(gclass)
		{
			int_0 = 1000,
			int_1 = 1000
		};
		GClass724 gclass4 = (GClass724)FormatterServices.GetUninitializedObject(typeof(GClass724));
		gclass4.gclass1095_0 = gclass;
		Dictionary<string, object> result;
		try
		{
			GClass934 gclass5 = new GClass934();
			action("empty standard accuracy is one", gclass5.CalculateAccuracy() == 1f);
			gclass5.ushort_1 = 3;
			gclass5.ushort_0 = 2;
			gclass5.ushort_2 = 1;
			gclass5.ushort_5 = 4;
			action("standard judgement counts include misses", gclass5.GetJudgementCount() == 10 && gclass5.GetSuccessfulJudgementCount() == 6);
			action("standard accuracy applies 300/100/50 weights", Math.Abs(gclass5.CalculateAccuracy() - 0.38333333f) < 1E-06f);
			gclass5.SetRawScore(12345);
			action("raw score roundtrip without ScoreV2", gclass5.GetScore() == 12345);
			gclass5.ushort_1 = 100;
			gclass5.ushort_0 = 0;
			gclass5.ushort_2 = 0;
			gclass5.ushort_5 = 0;
			gclass5.bool_1 = false;
			action("incomplete play grades F", gclass5.CalculateGrade() == GEnum146.F);
			gclass5.bool_1 = true;
			gclass5.gclass615_0 = GEnum148.None;
			action("all greats grade X", gclass5.CalculateGrade() == GEnum146.X);
			gclass5.gclass615_0 = GEnum148.Hidden;
			action("Hidden all greats grade XH", gclass5.CalculateGrade() == GEnum146.XH);
			gclass5.gclass615_0 = GEnum148.Flashlight;
			action("Flashlight all greats grade XH", gclass5.CalculateGrade() == GEnum146.XH);
			gclass5.gclass615_0 = GEnum148.None;
			gclass5.ushort_1 = 95;
			gclass5.ushort_0 = 5;
			action("high great ratio without misses grades S", gclass5.CalculateGrade() == GEnum146.S);
			gclass5.gclass615_0 = GEnum148.Hidden;
			action("Hidden S grade becomes SH", gclass5.CalculateGrade() == GEnum146.SH);
			gclass5.gclass615_0 = GEnum148.None;
			gclass5.ushort_1 = 85;
			gclass5.ushort_0 = 15;
			action("clean lower ratio grades A", gclass5.CalculateGrade() == GEnum146.A);
			gclass5.ushort_1 = 75;
			gclass5.ushort_0 = 25;
			action("clean mid ratio grades B", gclass5.CalculateGrade() == GEnum146.B);
			gclass5.ushort_1 = 65;
			gclass5.ushort_0 = 35;
			action("lower ratio grades C", gclass5.CalculateGrade() == GEnum146.C);
			gclass5.ushort_1 = 50;
			gclass5.ushort_0 = 50;
			action("low ratio grades D", gclass5.CalculateGrade() == GEnum146.D);
			GClass717 gclass6 = (GClass717)FormatterServices.GetUninitializedObject(typeof(GClass717));
			gclass6.SetCombo(25);
			action("combo getter preserves assigned combo", gclass6.GetCombo() == 25);
			gclass6.method_1(50);
			action("combo display reconciliation preserves actual combo", gclass6.GetCombo() == 50);
			GClass567.bool_11 = false;
			GClass1519.int_4 = 1000;
			gclass.list_4.Add(gclass3);
			action("single current circle permits judgement", gclass4.GetHitAttemptDisposition(gclass3) == (GEnum164)2);
			gclass.list_4.Insert(0, gclass2);
			action("earlier unresolved object locks a later circle", gclass4.GetHitAttemptDisposition(gclass3) == (GEnum164)1);
			gclass2.int_1 = 997;
			action("exact three millisecond overlap permits judgement", gclass4.GetHitAttemptDisposition(gclass3) == (GEnum164)2);
			gclass2.int_1 = 996;
			gclass2.bool_1 = true;
			action("judged previous object releases lock", gclass4.GetHitAttemptDisposition(gclass3) == (GEnum164)2);
			gclass2.bool_1 = false;
			gclass2.int_3 = 1;
			action("stack probe previous circle is active", gclass2.IsActive());
			action("active unjudged stacked predecessor suppresses attempt", gclass4.GetHitAttemptDisposition(gclass3) == (GEnum164)0);
			gclass2.bool_1 = true;
			action("judged stacked predecessor releases lock", gclass4.GetHitAttemptDisposition(gclass3) == (GEnum164)2);
			GClass934 gclass934_ = GClass567.gclass934_0;
			try
			{
				GClass567.gclass934_0 = new GClass934(null, "smoke")
				{
					bool_6 = true
				};
				gclass2.bool_1 = false;
				GClass1519.int_4 = 899;
				action("lazer notelock locks a later circle before the earlier start time", gclass4.GetHitAttemptDisposition(gclass3) == (GEnum164)1);
				GClass1519.int_4 = 900;
				action("lazer notelock releases at the earlier start time", gclass4.GetHitAttemptDisposition(gclass3) == (GEnum164)2);
				GClass1519.int_4 = 899;
				gclass2.bool_1 = true;
				action("lazer notelock releases when the earlier object is judged", gclass4.GetHitAttemptDisposition(gclass3) == (GEnum164)2);
				gclass2.bool_1 = false;
				GClass1519.int_4 = 950;
				action("lazer notelock ignores the classic end time and stack suppression", gclass4.GetHitAttemptDisposition(gclass3) == (GEnum164)2);
			}
			finally
			{
				GClass567.gclass934_0 = gclass934_;
				gclass2.bool_1 = true;
				GClass1519.int_4 = 1000;
			}
			gclass.list_4.Remove(gclass2);
			foreach (int num in new int[]
			{
				-400,
				-399,
				399,
				400
			})
			{
				GClass1519.int_4 = gclass3.int_0 + num;
				action("normal early-window boundary " + num.ToString(), gclass4.GetHitAttemptDisposition(gclass3) == ((Math.Abs(num) >= 400) ? ((GEnum164)1) : ((GEnum164)2)));
			}
			GClass567.bool_11 = true;
			foreach (int num2 in new int[]
			{
				-200,
				-199,
				199,
				200
			})
			{
				GClass1519.int_4 = gclass3.int_0 + num2;
				action("Relax2 early-window boundary " + num2.ToString(), gclass4.GetHitAttemptDisposition(gclass3) == ((Math.Abs(num2) >= 200) ? ((GEnum164)1) : ((GEnum164)2)));
			}
			Class4.smethod_15(action);
			action("source manager lists preserved", gclass1095_0.list_4 == list_ && gclass1095_0.list_3.Count == count);
			result = new Dictionary<string, object>
			{
				{
					"passed",
					true
				},
				{
					"checkCount",
					checks.Count
				},
				{
					"checks",
					checks
				}
			};
		}
		finally
		{
			GClass1519.int_4 = int_;
			GClass567.bool_11 = bool_;
			gclass2.Dispose();
			gclass3.Dispose();
			GC.SuppressFinalize(gclass);
			GC.SuppressFinalize(gclass4);
		}
		return result;
	}

	// Token: 0x06001FA0 RID: 8096 RVA: 0x000A4868 File Offset: 0x000A2A68
	private static Dictionary<string, object> smethod_17(GClass1095 gclass1095_0)
	{
		List<string> checks = new List<string>();
		Action<string, bool> check = delegate(string string_0, bool bool_0)
		{
			if (!bool_0)
			{
				throw new InvalidOperationException("Slider path construction: " + string_0);
			}
			checks.Add(string_0);
		};
		Func<GStruct84, GStruct84, bool> func = (GStruct84 gstruct84_0, GStruct84 gstruct84_1) => GStruct84.DistanceSquared(gstruct84_0, gstruct84_1) < 0.001f;
		int count = gclass1095_0.list_3.Count;
		object gclass1405_ = gclass1095_0.gclass1405_0;
		GClass1095 manager = (GClass1095)typeof(object).GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(gclass1095_0, null);
		manager.gclass1405_0 = null;
		List<GClass1058> owned = new List<GClass1058>();
		Func<GEnum167, double, int, GStruct84[], GClass1058> func2 = delegate(GEnum167 genum167_0, double double_0, int int_0, GStruct84[] gstruct84_0)
		{
			GClass1058 gclass12 = new GClass1058(manager, gstruct84_0[0], 1000, false, GEnum223.None, genum167_0, int_0, double_0, new List<GStruct84>(gstruct84_0), null, 0);
			owned.Add(gclass12);
			gclass12.double_4 = 100.0;
			gclass12.bool_9 = true;
			gclass12.RebuildPathAndTiming(true);
			return gclass12;
		};
		Action<string, GClass1058, double> action = delegate(string string_0, GClass1058 gclass1058_0, double double_0)
		{
			check(string_0 + " populated segments", gclass1058_0.list_6 != null && gclass1058_0.list_6.Count > 0);
			check(string_0 + " matching cumulative lengths", gclass1058_0.list_7.Count == gclass1058_0.list_6.Count);
			double num = 0.0;
			bool flag = true;
			for (int i = 0; i < gclass1058_0.list_6.Count; i++)
			{
				double num2 = gclass1058_0.list_7[i];
				flag &= (!double.IsNaN(num2) && num2 >= num && Math.Abs(num2 - num - (double)gclass1058_0.list_6[i].method_0()) < 0.001);
				num = num2;
			}
			check(string_0 + " finite cumulative distances", flag);
			check(string_0 + " corrected beatmap length", Math.Abs(num - double_0) < 0.01);
		};
		Dictionary<string, object> result;
		try
		{
			GClass1058 gclass = func2(GEnum167.Linear, 200.0, 2, new GStruct84[]
			{
				new GStruct84(100f, 100f),
				new GStruct84(300f, 100f)
			});
			action("linear", gclass, 200.0);
			check("linear start", func(gclass.method_28(0f), new GStruct84(100f, 100f)));
			check("linear midpoint", func(gclass.method_28(100f), new GStruct84(200f, 100f)));
			check("linear beyond-end clamp", func(gclass.method_28(500f), new GStruct84(300f, 100f)));
			check("progress lower clamp", func(gclass.method_26(-1.0), GStruct84.Zero));
			check("progress upper clamp", func(gclass.method_26(2.0), new GStruct84(200f, 0f)));
			check("distance to absolute time", gclass.method_27(250f) == 3500);
			check("repeat duration", gclass.int_1 == 5000);
			check("first-span midpoint", func(gclass.GetPositionAtTime(2000), new GStruct84(200f, 100f)));
			check("repeat turnaround", func(gclass.GetPositionAtTime(3000), new GStruct84(300f, 100f)));
			check("reverse-span midpoint", func(gclass.GetPositionAtTime(4000), new GStruct84(200f, 100f)));
			check("repeat final endpoint", func(gclass.GetPositionAtTime(5000), new GStruct84(100f, 100f)));
			check("before-start position", func(gclass.GetPositionAtTime(999), new GStruct84(100f, 100f)));
			check("after-end position", func(gclass.GetPositionAtTime(5001), gclass.GetEndPosition()));
			object list_ = gclass.list_6;
			gclass.RebuildPathAndTiming(false);
			check("nonforced clean path preserved", list_ == gclass.list_6);
			gclass.RebuildPathAndTiming(true);
			check("forced path rebuilt", list_ != gclass.list_6);
			check("rebuild interpolation stable", func(gclass.method_28(100f), new GStruct84(200f, 100f)));
			GClass1058 gclass2 = func2(GEnum167.Linear, 150.0, 1, new GStruct84[]
			{
				new GStruct84(100f, 100f),
				new GStruct84(300f, 100f)
			});
			action("trimmed", gclass2, 150.0);
			check("calculated length precedes correction", Math.Abs(gclass2.double_3 - 200.0) < 0.001);
			check("trimmed endpoint", func(gclass2.method_28(150f), new GStruct84(250f, 100f)));
			GClass1058 gclass3 = func2(GEnum167.Linear, 250.0, 1, new GStruct84[]
			{
				new GStruct84(100f, 100f),
				new GStruct84(300f, 100f)
			});
			action("extended", gclass3, 250.0);
			check("extended endpoint", func(gclass3.method_28(250f), new GStruct84(350f, 100f)));
			GClass1058 gclass4 = func2(GEnum167.Linear, 200.0, 1, new GStruct84[]
			{
				new GStruct84(100f, 100f),
				new GStruct84(200f, 100f),
				new GStruct84(200f, 200f)
			});
			action("corner", gclass4, 200.0);
			check("exact cumulative boundary", func(gclass4.method_28(100f), new GStruct84(200f, 100f)));
			check("second segment interpolation", func(gclass4.method_28(150f), new GStruct84(200f, 150f)));
			GClass1058 gclass5 = func2(GEnum167.Bezier, 180.0, 1, new GStruct84[]
			{
				new GStruct84(100f, 200f),
				new GStruct84(200f, 100f),
				new GStruct84(300f, 200f)
			});
			action("bezier", gclass5, 180.0);
			check("bezier resolved type", gclass5.genum167_1 == GEnum167.Bezier);
			check("bezier curves away from chord", gclass5.method_28(90f).Y < 180f);
			GClass1058 gclass6 = func2(GEnum167.Catmull, 180.0, 1, new GStruct84[]
			{
				new GStruct84(100f, 200f),
				new GStruct84(200f, 100f),
				new GStruct84(300f, 200f)
			});
			action("catmull", gclass6, 180.0);
			check("catmull resolved type", gclass6.genum167_1 == GEnum167.Catmull);
			check("catmull sampling", gclass6.list_6.Count > 2);
			GClass1058 gclass7 = func2(GEnum167.PerfectCurve, 300.0, 1, new GStruct84[]
			{
				new GStruct84(100f, 200f),
				new GStruct84(200f, 100f),
				new GStruct84(300f, 200f)
			});
			action("arc", gclass7, 300.0);
			check("arc resolved type", gclass7.genum167_1 == GEnum167.PerfectCurve);
			check("arc passes near middle control point", GStruct84.Distance(gclass7.method_28(157f), new GStruct84(200f, 100f)) < 1f);
			GClass1058 gclass8 = func2(GEnum167.PerfectCurve, 180.0, 1, new GStruct84[]
			{
				new GStruct84(100f, 200f),
				new GStruct84(150f, 100f),
				new GStruct84(250f, 100f),
				new GStruct84(300f, 200f)
			});
			action("perfect to bezier fallback", gclass8, 180.0);
			check("more-than-three-point fallback", gclass8.genum167_1 == GEnum167.Bezier);
			GClass1058 gclass9 = func2(GEnum167.PerfectCurve, 180.0, 1, new GStruct84[]
			{
				new GStruct84(100f, 100f),
				new GStruct84(200f, 100f),
				new GStruct84(300f, 100f)
			});
			action("collinear perfect", gclass9, 180.0);
			check("collinear geometry fallback", func(gclass9.method_28(90f), new GStruct84(190f, 100f)));
			check("collinear resolved type preserved", gclass9.genum167_1 == GEnum167.PerfectCurve);
			GClass1058 gclass10 = func2(GEnum167.Linear, 0.0, 1, new GStruct84[]
			{
				new GStruct84(100f, 100f),
				new GStruct84(100f, 100f)
			});
			action("zero-length", gclass10, 0.0);
			check("zero-length distance sampling", func(gclass10.method_28(30f), new GStruct84(100f, 100f)));
			gclass.list_6 = null;
			gclass.list_7 = null;
			check("lazy rebuild from distance sampling", func(gclass.method_28(100f), new GStruct84(200f, 100f)));
			check("source manager object count preserved", gclass1095_0.list_3.Count == count);
			check("source renderer preserved", gclass1095_0.gclass1405_0 == gclass1405_);
			result = new Dictionary<string, object>
			{
				{
					"passed",
					true
				},
				{
					"checkCount",
					checks.Count
				},
				{
					"checks",
					checks
				}
			};
		}
		finally
		{
			foreach (GClass1058 gclass11 in owned)
			{
				gclass11.Dispose();
			}
			GC.SuppressFinalize(manager);
		}
		return result;
	}

	// Token: 0x06001FA1 RID: 8097 RVA: 0x000A53C4 File Offset: 0x000A35C4
	private static Dictionary<string, object> smethod_18(GClass1095 gclass1095_0)
	{
		List<string> checks = new List<string>();
		Action<string, bool> action = delegate(string string_0, bool bool_0)
		{
			if (!bool_0)
			{
				throw new InvalidOperationException("Slider edit/sample check: " + string_0);
			}
			checks.Add(string_0);
		};
		Func<GStruct84, GStruct84, bool> func = (GStruct84 gstruct84_0, GStruct84 gstruct84_1) => GStruct84.DistanceSquared(gstruct84_0, gstruct84_1) < 0.001f;
		int count = gclass1095_0.list_3.Count;
		object gclass1405_ = gclass1095_0.gclass1405_0;
		GClass1095 manager = (GClass1095)typeof(object).GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(gclass1095_0, null);
		manager.gclass1405_0 = null;
		List<GClass1058> owned = new List<GClass1058>();
		List<GClass1076> ownedHeads = new List<GClass1076>();
		Func<GClass1058> func2 = delegate()
		{
			GClass1058 gclass7 = new GClass1058(manager, new GStruct84(100f, 100f), 1000, false, GEnum223.Whistle, GEnum167.Linear, 2, 200.0, new List<GStruct84>
			{
				new GStruct84(100f, 100f),
				new GStruct84(300f, 100f)
			}, null, 0);
			owned.Add(gclass7);
			gclass7.double_4 = 100.0;
			gclass7.bool_9 = true;
			gclass7.RebuildPathAndTiming(true);
			manager.gclass1405_0 = gclass1095_0.gclass1405_0;
			try
			{
				gclass7.gclass1076_0 = new GClass1076(manager, gclass7.gstruct84_0, gclass7.int_0, false, gclass7.genum223_0, 0);
			}
			finally
			{
				manager.gclass1405_0 = null;
			}
			ownedHeads.Add(gclass7.gclass1076_0);
			return gclass7;
		};
		Dictionary<string, object> result;
		try
		{
			GStruct146 gstruct = new GStruct146(GEnum223.Clap, GEnum225.Soft, GEnum224.Default, 70, GEnum225.Drum);
			action("sample sound flags", gstruct.genum223_0 == GEnum223.Clap);
			action("sample normal bank", gstruct.genum225_0 == GEnum225.Soft);
			action("sample addition bank", gstruct.genum225_1 == GEnum225.Drum);
			action("sample index", gstruct.genum224_0 == GEnum224.Default);
			action("sample volume", gstruct.int_0 == 70);
			GStruct146 gstruct2 = GStruct146.smethod_0(GEnum223.None, GEnum225.Soft, GEnum224.Default, 65, GEnum225.Drum);
			action("silent flags receive normal fallback", (gstruct2.genum223_0 & GEnum223.Normal) > GEnum223.None);
			action("fallback preserves banks and volume", gstruct2.genum225_0 == GEnum225.Soft && gstruct2.genum225_1 == GEnum225.Drum && gstruct2.int_0 == 65);
			GClass1058 gclass = func2();
			action("new slider uses default edge samples", gclass.bool_14 && gclass.list_10.Count == 0);
			gclass.genum225_0 = GEnum225.Soft;
			gclass.genum225_1 = GEnum225.Drum;
			gclass.method_40();
			action("edge sample expansion includes head and two span ends", !gclass.bool_14 && gclass.list_10.Count == 3 && gclass.list_11.Count == 3 && gclass.list_12.Count == 3);
			Action<string, bool> action2 = action;
			string arg = "edge sample expansion preserves flags and banks";
			bool arg2;
			if (gclass.list_10.TrueForAll((GEnum223 genum223_0) => genum223_0 == GEnum223.Whistle))
			{
				if (gclass.list_11.TrueForAll((GEnum225 genum225_0) => genum225_0 == GEnum225.Soft))
				{
					arg2 = gclass.list_12.TrueForAll((GEnum225 genum225_0) => genum225_0 == GEnum225.Drum);
					goto IL_2A0;
				}
			}
			arg2 = false;
			IL_2A0:
			action2(arg, arg2);
			gclass.method_40();
			action("explicit samples are not expanded twice", gclass.list_10.Count == 3);
			gclass.list_10[1] = GEnum223.Clap;
			gclass.list_11[1] = GEnum225.Drum;
			gclass.list_12[1] = GEnum225.Soft;
			GStruct146 gstruct3 = gclass.method_38(0);
			GStruct146 gstruct4 = gclass.method_38(1);
			GStruct146 gstruct5 = gclass.method_38(2);
			action("head sample resolves explicit banks", gstruct3.genum225_0 == GEnum225.Soft && gstruct3.genum225_1 == GEnum225.Drum && (gstruct3.genum223_0 & GEnum223.Whistle) > GEnum223.None);
			action("repeat sample resolves its own banks", gstruct4.genum225_0 == GEnum225.Drum && gstruct4.genum225_1 == GEnum225.Soft && (gstruct4.genum223_0 & GEnum223.Clap) > GEnum223.None);
			action("tail sample retains last edge banks", gstruct5.genum225_0 == GEnum225.Soft && gstruct5.genum225_1 == GEnum225.Drum);
			manager.gclass1405_0 = gclass1095_0.gclass1405_0;
			GClass1058 gclass2;
			try
			{
				gclass2 = (GClass1058)gclass.Clone();
			}
			finally
			{
				manager.gclass1405_0 = null;
			}
			owned.Add(gclass2);
			ownedHeads.Add(gclass2.gclass1076_0);
			action("copy preserves position and timing", func(gclass2.gstruct84_0, gclass.gstruct84_0) && gclass2.int_0 == gclass.int_0 && gclass2.int_1 == gclass.int_1);
			action("copy preserves slider path metadata", gclass2.int_2 == gclass.int_2 && gclass2.double_0 == gclass.double_0 && gclass2.genum167_0 == gclass.genum167_0);
			action("copy owns control point list", gclass2.list_5 != gclass.list_5 && gclass2.list_5.Count == gclass.list_5.Count);
			action("copy owns edge sample lists", gclass2.list_10 != gclass.list_10 && gclass2.list_11 != gclass.list_11 && gclass2.list_12 != gclass.list_12);
			gclass2.list_5[1] = new GStruct84(350f, 100f);
			gclass2.list_10[0] = GEnum223.Finish;
			action("editing copy preserves source points and flags", func(gclass.list_5[1], new GStruct84(300f, 100f)) && gclass.list_10[0] == GEnum223.Whistle);
			gclass.method_41();
			action("edge reset restores implicit defaults", gclass.bool_14 && gclass.genum225_0 == GEnum225.None && gclass.genum225_1 == GEnum225.None);
			action("edge reset clears all lists", gclass.list_10.Count == 0 && gclass.list_11.Count == 0 && gclass.list_12.Count == 0);
			GStruct146 gstruct6 = gclass.method_38(0);
			action("implicit sample resolves a normal bank", gstruct6.genum225_0 != GEnum225.None && gstruct6.genum225_1 == gstruct6.genum225_0);
			GStruct84 currentPosition = gclass.GetCurrentPosition();
			GStruct84 endPosition = gclass.GetEndPosition();
			gclass.SetPosition(new GStruct84(120f, 130f), false);
			action("translation updates head and unstacked position", func(gclass.gclass1076_0.gstruct84_0, gclass.gstruct84_0) && func(gclass.gstruct84_1, gclass.gstruct84_0));
			action("translation moves all control points", func(gclass.list_5[0], new GStruct84(120f, 130f)) && func(gclass.list_5[1], new GStruct84(320f, 130f)));
			action("translation moves sampled path", func(gclass.method_28(100f), new GStruct84(220f, 130f)));
			action("translation moves cached current and end positions", func(gclass.GetCurrentPosition(), currentPosition + new GStruct84(20f, 30f)) && func(gclass.GetEndPosition(), endPosition + new GStruct84(20f, 30f)));
			gclass.method_12(2000, false);
			action("unrebuilt start time resets end and head time", gclass.int_0 == 2000 && gclass.int_1 == 2000 && gclass.gclass1076_0.int_0 == 2000);
			gclass.SetStartTime(2000);
			action("rebuilt start time retains two-span duration", gclass.int_1 == 6000 && gclass.list_8.Count == 1);
			gclass.method_13(6001);
			action("creation extension uses enclosing span", gclass.int_2 == 3 && gclass.int_1 == 8000);
			gclass.method_14(4999);
			action("repeat drag rounds below half-span boundary", gclass.int_2 == 1 && gclass.int_1 == 4000);
			gclass.method_14(5001);
			action("repeat drag rounds above half-span boundary", gclass.int_2 == 2 && gclass.int_1 == 6000);
			GClass1058 gclass3 = func2();
			gclass3.method_17(new GStruct84(350f, 150f), 1);
			action("control point edit measures new geometry", func(gclass3.list_5[1], new GStruct84(350f, 150f)) && Math.Abs(gclass3.double_3 - (double)GStruct84.Distance(new GStruct84(100f, 100f), new GStruct84(350f, 150f))) < 0.01 && gclass3.double_0 > 0.0);
			float num = (float)(gclass3.double_0 / 2.0);
			action("control point edit rebuilds interpolation", func(gclass3.method_28(num), new GStruct84(100f, 100f) + GStruct84.Normalize(new GStruct84(250f, 50f)) * num));
			GClass1058 gclass4 = func2();
			gclass4.SetCurrentPosition(new GStruct84(300f, 100f));
			gclass4.method_19();
			action("linear reversal swaps path endpoints", func(gclass4.list_5[0], new GStruct84(300f, 100f)) && func(gclass4.list_5[1], new GStruct84(100f, 100f)));
			action("linear reversal updates head and sampling", func(gclass4.gclass1076_0.gstruct84_0, new GStruct84(300f, 100f)) && func(gclass4.method_28(100f), new GStruct84(200f, 100f)));
			action("source object collection preserved", gclass1095_0.list_3.Count == count);
			action("source renderer preserved", gclass1095_0.gclass1405_0 == gclass1405_);
			result = new Dictionary<string, object>
			{
				{
					"passed",
					true
				},
				{
					"checkCount",
					checks.Count
				},
				{
					"checks",
					checks
				}
			};
		}
		finally
		{
			foreach (GClass1076 gclass5 in ownedHeads)
			{
				gclass5.Dispose();
			}
			foreach (GClass1058 gclass6 in owned)
			{
				gclass6.Dispose();
			}
			GC.SuppressFinalize(manager);
		}
		return result;
	}

	// Token: 0x06001FA2 RID: 8098 RVA: 0x000A5F28 File Offset: 0x000A4128
	private static Dictionary<string, object> smethod_19(GClass1095 gclass1095_0)
	{
		List<string> checks = new List<string>();
		Action<string, bool> action = delegate(string string_0, bool bool_0)
		{
			if (!bool_0)
			{
				throw new InvalidOperationException("Slider judgement: " + string_0);
			}
			checks.Add(string_0);
		};
		GClass1095 gclass = (GClass1095)typeof(object).GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(gclass1095_0, null);
		gclass.gclass1405_0 = null;
		GClass934 gclass934_ = GClass567.gclass934_0;
		int int_ = GClass1519.int_4;
		bool flag = GClass1340.bool_2;
		bool bool_ = GClass567.bool_10;
		List<Class4.Class113> list = new List<Class4.Class113>();
		int[] array = new int[]
		{
			0,
			256,
			512,
			1024
		};
		int[,] array2 = new int[,]
		{
			{
				-131072,
				256,
				512,
				512
			},
			{
				256,
				512,
				512,
				1024
			},
			{
				256,
				512,
				512,
				1024
			},
			{
				256,
				512,
				512,
				1024
			}
		};
		int[,] array3 = new int[,]
		{
			{
				-131072,
				256,
				256,
				256
			},
			{
				256,
				256,
				256,
				256
			},
			{
				256,
				512,
				512,
				512
			},
			{
				256,
				512,
				512,
				1024
			}
		};
		Dictionary<string, object> result;
		try
		{
			for (int i = 0; i < 2; i++)
			{
				GClass934 gclass2 = new GClass934();
				if (i == 1)
				{
					gclass2.gclass1040_0 = (GClass1040)FormatterServices.GetUninitializedObject(typeof(GClass1044));
				}
				GClass567.gclass934_0 = gclass2;
				for (int j = 0; j < array.Length; j++)
				{
					for (int k = 0; k < 4; k++)
					{
						Class4.Class113 @class = new Class4.Class113(gclass);
						list.Add(@class);
						@class.gclass1076_0.genum162_0 = (GEnum162)array[j];
						@class.int_19 = k;
						int num = (i == 0) ? array2[j, k] : array3[j, k];
						string str = string.Concat(new string[]
						{
							"mode ",
							i.ToString(),
							", head ",
							array[j].ToString(),
							", checkpoints ",
							k.ToString()
						});
						action(str + " final result", @class.GetOrCalculateJudgement() == (GEnum162)num);
						action(str + " head counted once", @class.int_19 == k + ((j != 0) ? 1 : 0));
						action(str + " finalised", @class.bool_1);
						action(str + " sound stop", @class.int_24 == 1);
						action(str + " collected sound", @class.int_23 == ((num != -131072) ? 1 : 0));
					}
				}
			}
			GClass1340.bool_2 = false;
			GClass567.bool_10 = false;
			Class4.Class113 class2 = new Class4.Class113(gclass);
			list.Add(class2);
			GClass1519.int_4 = 999;
			action("before-start guard", class2.JudgeAtPosition(GStruct84.Zero) == (GEnum162)0 && class2.int_22 == 0);
			GClass1519.int_4 = 1050;
			action("no checkpoint due", class2.JudgeAtPosition(GStruct84.Zero) == (GEnum162)0 && class2.int_22 == 0);
			GClass1519.int_4 = 1300;
			action("first overdue miss", class2.JudgeAtPosition(GStruct84.Zero) == (GEnum162)(-262144) && class2.int_22 == 1);
			action("second overdue miss", class2.JudgeAtPosition(GStruct84.Zero) == (GEnum162)(-262144) && class2.int_22 == 2);
			action("terminal overdue miss", class2.JudgeAtPosition(GStruct84.Zero) == (GEnum162)(-524288) && class2.int_22 == 3);
			action("overdue processed once", class2.JudgeAtPosition(GStruct84.Zero) == (GEnum162)0 && class2.int_22 == 3);
			action("misses not collected", class2.int_19 == 0 && !class2.bool_17[0] && !class2.bool_17[1] && !class2.bool_17[2]);
			class2.bool_1 = true;
			action("already-judged guard", class2.JudgeAtPosition(GStruct84.Zero) == (GEnum162)0 && class2.int_22 == 3);
			GClass1058.GClass977 gclass3 = new GClass1058.GClass977();
			GClass1413 gclass1413_ = new GClass1413(new GStruct84(100f, 100f), new GStruct84(200f, 100f), 1000, 2000, (GEnum264)0);
			foreach (int num2 in new int[]
			{
				999,
				1000,
				1500,
				2000,
				2001
			})
			{
				gclass3.int_0 = num2;
				action("animation interval " + num2.ToString(), gclass3.method_0(gclass1413_) == (num2 != 999 && num2 != 2001));
			}
			result = new Dictionary<string, object>
			{
				{
					"passed",
					true
				},
				{
					"checkCount",
					checks.Count
				},
				{
					"checks",
					checks
				}
			};
		}
		finally
		{
			GClass567.gclass934_0 = gclass934_;
			GClass1519.int_4 = int_;
			GClass1340.bool_2 = flag;
			GClass567.bool_10 = bool_;
			foreach (Class4.Class113 class3 in list)
			{
				class3.gclass1076_0.Dispose();
				class3.Dispose();
			}
			GC.SuppressFinalize(gclass);
		}
		return result;
	}

	// Token: 0x06001FA3 RID: 8099 RVA: 0x000A6494 File Offset: 0x000A4694
	private static Dictionary<string, object> smethod_20(GClass1095 gclass1095_0)
	{
		List<string> checks = new List<string>();
		Action<string, bool> action = delegate(string string_0, bool bool_0)
		{
			if (!bool_0)
			{
				throw new InvalidOperationException("Slider lifecycle check: " + string_0);
			}
			checks.Add(string_0);
		};
		Func<GStruct84, GStruct84, bool> func = (GStruct84 gstruct84_0, GStruct84 gstruct84_1) => GStruct84.DistanceSquared(gstruct84_0, gstruct84_1) < 0.001f;
		int count = gclass1095_0.list_3.Count;
		GClass1405 renderer = gclass1095_0.gclass1405_0;
		GClass1095 manager = (GClass1095)typeof(object).GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(gclass1095_0, null);
		manager.gclass1405_0 = null;
		manager.gclass615_0 = GEnum148.None;
		List<GClass1056> owned = new List<GClass1056>();
		GClass572 editor = GClass572.gclass572_0;
		GClass902 gclass902_ = editor.gclass902_0;
		bool bool_ = editor.bool_12;
		FieldInfo field = typeof(GClass572).GetField("isUndoCommitDeferred", BindingFlags.Instance | BindingFlags.NonPublic);
		object value = field.GetValue(editor);
		GEnum113 genum113_ = GClass1187.genum113_1;
		Func<GClass1058> func2 = delegate()
		{
			GClass1058 gclass12 = new GClass1058(manager, new GStruct84(100f, 100f), 1000, false, GEnum223.Whistle, GEnum167.Linear, 2, 200.0, new List<GStruct84>
			{
				new GStruct84(100f, 100f),
				new GStruct84(300f, 100f)
			}, null, 0);
			owned.Add(gclass12);
			gclass12.double_4 = 100.0;
			gclass12.bool_9 = true;
			gclass12.RebuildPathAndTiming(true);
			manager.gclass1405_0 = renderer;
			try
			{
				gclass12.gclass1076_0 = new GClass1080(manager, gclass12.gstruct84_0, gclass12.int_0, false, gclass12.genum223_0, 0);
			}
			finally
			{
				manager.gclass1405_0 = null;
			}
			owned.Add(gclass12.gclass1076_0);
			return gclass12;
		};
		Func<GClass902> func3 = delegate()
		{
			GClass902 gclass12 = new GClass902(null);
			gclass12.gclass1095_0 = manager;
			gclass12.gclass635_0 = editor.gclass635_0;
			editor.gclass902_0 = gclass12;
			return gclass12;
		};
		Func<GClass902, GClass852> func4 = delegate(GClass902 gclass902_0)
		{
			GClass894 gclass12 = (GClass894)typeof(GClass902).GetField("currentHandler", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(gclass902_0);
			if (gclass12 != null)
			{
				return (GClass852)typeof(GClass894).GetField("currentAction", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(gclass12);
			}
			return null;
		};
		Dictionary<string, object> result;
		try
		{
			GClass1058 gclass = func2();
			action("head uses sliderstartcircle texture vocabulary", gclass.gclass1076_0.GetCircleTextureName() == "sliderstartcircle");
			action("body selection starts clear", !gclass.method_10());
			gclass.method_11(true);
			action("body selection toggles on", gclass.method_10());
			gclass.method_11(false);
			action("body selection toggles off", !gclass.method_10());
			manager.gclass1405_0 = renderer;
			GClass1081 gclass2;
			try
			{
				gclass2 = new GClass1081(manager, new GStruct84(300f, 100f), 3000, 500, true, true, 0f, gclass);
			}
			finally
			{
				manager.gclass1405_0 = null;
			}
			owned.Add(gclass2);
			gclass.list_4.Add(gclass2);
			action("endpoint uses sliderendcircle texture vocabulary", gclass2.GetCircleTextureName() == "sliderendcircle");
			action("edge list preserves head and endpoint order", gclass.method_8().Count == 2 && gclass.method_8()[0] == gclass.gclass1076_0 && gclass.method_8()[1] == gclass2);
			action("no edge initially selected", !gclass.method_9());
			gclass2.method_3(true);
			action("endpoint selection is recognized", gclass.method_9() && GClass1058.GClass973.Instance.method_1(gclass2));
			GClass1058.GClass973.Instance.method_4(gclass2);
			action("endpoint callback clears selection", !gclass2.method_2() && !gclass.method_9());
			GClass1081.GClass1114 instance = GClass1081.GClass1114.Instance;
			GClass1413 gclass1413_ = new GClass1413(GEnum201.Fade, 0f, 1f, 10, 20, (GEnum264)0);
			GClass1413 gclass3 = new GClass1413(GEnum201.Fade, 1f, 0f, 10, 20, (GEnum264)0);
			action("circle and overlay predicates select fade-in", instance.method_0(gclass1413_) && instance.method_1(gclass1413_) && !instance.method_0(gclass3));
			action("fade-out callback selects ending alpha zero", GClass1058.GClass973.Instance.method_2(gclass3) && !GClass1058.GClass973.Instance.method_2(gclass1413_));
			gclass3.byte_0 = 148;
			action("judgement predicates use tag 148", instance.method_2(gclass3) && instance.method_3(gclass3) && !instance.method_2(gclass1413_));
			gclass2.ResetJudgementState();
			action("reset leaves one tagged circle fade", gclass2.gclass1360_1.list_0.Count((GClass1413 gclass1413_0) => gclass1413_0.byte_0 == 148) == 1);
			int count2 = gclass2.gclass1360_1.list_0.Count;
			gclass2.ApplyJudgementAnimation(false);
			action("miss leaves endpoint animation unchanged", gclass2.gclass1360_1.list_0.Count == count2);
			GClass1187.genum113_1 = GEnum113.Play;
			try
			{
				GClass1058.GClass973.Instance.method_6(gclass2);
			}
			finally
			{
				GClass1187.genum113_1 = genum113_;
			}
			action("collected endpoint adds fade and scale", gclass2.gclass1360_1.list_0.Count((GClass1413 gclass1413_0) => gclass1413_0.byte_0 == 148) == 2);
			GClass1058.GClass973.Instance.method_8(gclass2);
			action("reset callback removes collected scale", gclass2.gclass1360_1.list_0.Count((GClass1413 gclass1413_0) => gclass1413_0.byte_0 == 148) == 1);
			manager.gclass615_0 = GEnum148.Hidden;
			gclass2.ApplyJudgementAnimation(true);
			action("Hidden suppresses collected endpoint animation", gclass2.gclass1360_1.list_0.Count((GClass1413 gclass1413_0) => gclass1413_0.byte_0 == 148) == 1);
			manager.gclass615_0 = GEnum148.None;
			GClass1058 eventSlider = func2();
			action("raw event span count initially matches constructor", eventSlider.method_20() == 2);
			eventSlider.method_21(3);
			action("raw event span setter preserves normalized span count", eventSlider.method_20() == 3 && eventSlider.int_2 == 2);
			eventSlider.method_21(2);
			List<GClass1105> list = new List<GClass1105>();
			eventSlider.method_23(list);
			action("event list setter retains supplied list", eventSlider.method_22() == list);
			eventSlider.GenerateSliderEvents();
			action("events include one head, one repeat and one tail", list.OfType<GClass1107>().Count<GClass1107>() == 1 && list.OfType<GClass1108>().Count<GClass1108>() == 1 && list.OfType<GClass1109>().Count<GClass1109>() == 1);
			action("every generated event owns the slider", list.Count > 0 && list.All((GClass1105 gclass1105_0) => gclass1105_0.gclass1056_0 == eventSlider));
			action("event head has start time and position", list.OfType<GClass1107>().Single<GClass1107>().GetTime() == (double)eventSlider.int_0 && func(list.OfType<GClass1107>().Single<GClass1107>().GetPosition(), eventSlider.gstruct84_0));
			action("event tail has end position and later time", list.OfType<GClass1109>().Single<GClass1109>().GetTime() > (double)eventSlider.int_0 && func(list.OfType<GClass1109>().Single<GClass1109>().GetPosition(), eventSlider.GetEndPosition()));
			int count3 = list.Count;
			eventSlider.GenerateSliderEvents();
			action("event generation preserves existing append behavior", list.Count == count3 * 2);
			GClass1058 gclass4 = func2();
			gclass4.method_16(new GStruct84(400f, 100f));
			action("pending point ignored outside creation", gclass4.list_5.Count == 2 && !gclass4.bool_12);
			gclass4.bool_10 = true;
			gclass4.method_16(new GStruct84(400f, 100f));
			action("creation queues preview until next rebuild", gclass4.list_5.Count == 2 && !gclass4.bool_12);
			gclass4.RebuildPathAndTiming(true);
			action("creation retains trailing preview point", gclass4.bool_12 && gclass4.list_5.Count == 3 && func(gclass4.list_5.Last<GStruct84>(), new GStruct84(400f, 100f)));
			gclass4.method_16(new GStruct84(500f, 100f));
			action("replacement removes previous preview before rebuild", gclass4.list_5.Count == 2 && !gclass4.bool_12);
			gclass4.RebuildPathAndTiming(true);
			action("new pending point replaces old preview", gclass4.bool_12 && gclass4.list_5.Count == 3 && func(gclass4.list_5.Last<GStruct84>(), new GStruct84(500f, 100f)));
			GClass902 arg = func3();
			gclass4.method_15(false, false);
			action("advance commits preview and continues creation", !gclass4.bool_12 && gclass4.bool_10 && gclass4.list_5.Count == 3);
			action("preview commit records insertion operation", func4(arg) != null);
			GClass1058 gclass5 = func2();
			GClass902 arg2 = func3();
			gclass5.method_18(1, new GStruct84(200f, 100f));
			action("insertion preserves requested index and geometry", gclass5.list_5.Count == 3 && func(gclass5.list_5[1], new GStruct84(200f, 100f)) && gclass5.double_3 > 0.0);
			GClass852 gclass6 = func4(arg2);
			action("insertion creates control-point undo record", gclass6 != null);
			GClass896.GClass829 gclass7 = (GClass896.GClass829)typeof(GClass852).GetField("sliderControlPointRef2", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(gclass6);
			action("undo snapshot identifies owned slider, index and position", gclass7 != null && gclass7.method_0() == gclass5 && gclass7.method_2() == 1 && func(gclass7.gstruct84_0, new GStruct84(200f, 100f)));
			object value2 = typeof(GClass852).GetField("nullable2", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(gclass6);
			action("undo captures prior linear path type", value2 != null && (GEnum167)value2 == GEnum167.Linear);
			GClass1058 gclass8 = func2();
			gclass8.bool_10 = true;
			gclass8.method_15(false, true);
			action("discard branch removes unretained trailing point", gclass8.list_5.Count == 1 && gclass8.bool_10);
			GClass1058 gclass9 = func2();
			func3();
			gclass9.method_15(true, false);
			action("finish transition exits creation", !gclass9.bool_10);
			GClass1058.GClass975 gclass10 = new GClass1058.GClass975
			{
				gclass1058_0 = eventSlider,
				int_0 = eventSlider.list_7.Count - 1,
				float_0 = 40f
			};
			double num = eventSlider.list_7.Last<double>() - 40.0;
			action("path lookback excludes exact boundary", gclass10.method_0(num - 0.01) && !gclass10.method_0(num));
			eventSlider.list_6 = null;
			action("abnormal path diagnostic safely rejects absent geometry", !eventSlider.method_29());
			action("source objects and renderer preserved", gclass1095_0.list_3.Count == count && gclass1095_0.gclass1405_0 == renderer);
			result = new Dictionary<string, object>
			{
				{
					"passed",
					true
				},
				{
					"checkCount",
					checks.Count
				},
				{
					"checks",
					checks
				}
			};
		}
		finally
		{
			GClass1187.genum113_1 = genum113_;
			editor.gclass902_0 = gclass902_;
			editor.bool_12 = bool_;
			field.SetValue(editor, value);
			foreach (GClass1056 gclass11 in owned)
			{
				gclass11.Dispose();
			}
			GC.SuppressFinalize(manager);
		}
		return result;
	}

	// Token: 0x06001FA4 RID: 8100 RVA: 0x000A711C File Offset: 0x000A531C
	private static Dictionary<string, object> smethod_21()
	{
		List<string> checks = new List<string>();
		Action<string, bool> action = delegate(string string_0, bool bool_0)
		{
			if (!bool_0)
			{
				throw new InvalidOperationException(string_0);
			}
			checks.Add(string_0);
		};
		Func<float, float, bool> near = (float float_0, float float_1) => !float.IsNaN(float_0) && Math.Abs(float_0 - float_1) < 0.0001f;
		Func<GStruct84, GStruct84, bool> func = (GStruct84 gstruct84_0, GStruct84 gstruct84_1) => near(gstruct84_0.X, gstruct84_1.X) && near(gstruct84_0.Y, gstruct84_1.Y);
		GClass1612 gclass = new GClass1612(new GStruct84(2f, 3f), new GStruct84(5f, 7f));
		action("diagonal length", near(gclass.method_0(), 5f));
		action("diagonal angle in radians", near(gclass.method_1(), 0.9272952f));
		action("interior projection", func(gclass.method_4(new GStruct84(9.5f, 0.5f)), new GStruct84(3.5f, 5f)));
		action("start clamp", func(gclass.method_4(new GStruct84(-1f, -1f)), gclass.gstruct84_0));
		action("end clamp", func(gclass.method_4(new GStruct84(8f, 11f)), gclass.gstruct84_1));
		action("distance to interior", near(gclass.method_3(new GStruct84(9.5f, 0.5f)), 7.5f));
		action("squared distance to interior", near(gclass.method_2(new GStruct84(9.5f, 0.5f)), 56.25f));
		action("distance beyond endpoint", near(gclass.method_3(new GStruct84(8f, 11f)), 5f));
		action("start transform origin", func(GStruct84.Transform(GStruct84.Zero, gclass.method_5()), gclass.gstruct84_0));
		action("end transform origin", func(GStruct84.Transform(GStruct84.Zero, gclass.method_6()), gclass.gstruct84_1));
		action("start transform rotation", func(GStruct84.Transform(new GStruct84(1f, 0f), gclass.method_5()), new GStruct84(2.6f, 3.8f)));
		action("end transform rotation", func(GStruct84.Transform(new GStruct84(1f, 0f), gclass.method_6()), new GStruct84(5.6f, 7.8f)));
		GClass1612 gclass2 = new GClass1612(new GStruct84(0f, 4f), new GStruct84(10f, 4f));
		action("horizontal projection", func(gclass2.method_4(new GStruct84(6f, 20f)), new GStruct84(6f, 4f)));
		action("horizontal angle", near(gclass2.method_1(), 0f));
		GClass1612 gclass3 = new GClass1612(new GStruct84(3f, 0f), new GStruct84(3f, 10f));
		action("vertical projection", func(gclass3.method_4(new GStruct84(20f, 6f)), new GStruct84(3f, 6f)));
		action("vertical angle", near(gclass3.method_1(), 1.5707963f));
		GClass1612 gclass4 = new GClass1612(gclass.gstruct84_1, gclass.gstruct84_0);
		action("reversed projection", func(gclass4.method_4(new GStruct84(9.5f, 0.5f)), new GStruct84(3.5f, 5f)));
		action("reversed angle", near(gclass4.method_1(), -2.2142973f));
		GClass1612 gclass5 = new GClass1612(new GStruct84(2f, 3f), new GStruct84(2f, 3f));
		action("zero length", near(gclass5.method_0(), 0f));
		action("zero-length closest point", func(gclass5.method_4(new GStruct84(5f, 7f)), gclass5.gstruct84_0));
		action("zero-length distance", near(gclass5.method_3(new GStruct84(5f, 7f)), 5f));
		action("zero-length transform", func(GStruct84.Transform(GStruct84.Zero, gclass5.method_6()), gclass5.gstruct84_1));
		gclass.bool_0 = true;
		gclass.bool_1 = true;
		GClass1612 gclass6 = (GClass1612)gclass.Clone();
		action("clone distinct instance", gclass6 != gclass);
		action("clone endpoints", gclass6.gstruct84_0 == gclass.gstruct84_0 && gclass6.gstruct84_1 == gclass.gstruct84_1);
		action("clone rendering hints", gclass6.bool_0 && gclass6.bool_1);
		gclass6.gstruct84_0 = GStruct84.Zero;
		action("clone endpoint independence", gclass.gstruct84_0 == new GStruct84(2f, 3f));
		GClass1613 gclass7 = new GClass1613(gclass.gstruct84_0, gclass.gstruct84_1, GStruct88.Red);
		action("coloured endpoints", gclass7.gstruct84_0 == gclass.gstruct84_0 && gclass7.gstruct84_1 == gclass.gstruct84_1);
		action("supplied colour", gclass7.gstruct88_0.Equals(GStruct88.Red));
		GClass1613 gclass8 = (GClass1613)gclass7.Clone();
		action("clone retains subtype and colour", gclass7 != gclass8 && gclass8.gstruct88_0.Equals(GStruct88.Red));
		string[] array = new string[]
		{
			"Catmull",
			"Bezier",
			"Linear",
			"PerfectCurve"
		};
		action("path enum member count", Enum.GetNames(typeof(GEnum167)).Length == array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			Action<string, bool> action2 = action;
			string arg = "path enum value/name " + array[i];
			GEnum167 genum = (GEnum167)i;
			action2(arg, genum.ToString() == array[i]);
		}
		action("slider base inheritance", typeof(GClass1057).BaseType == typeof(GClass1056) && typeof(GClass1058).BaseType == typeof(GClass1057));
		return new Dictionary<string, object>
		{
			{
				"passed",
				true
			},
			{
				"checkCount",
				checks.Count
			},
			{
				"checks",
				checks
			}
		};
	}

	// Token: 0x04001050 RID: 4176
	private const BindingFlags bindingFlags_0 = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

	// Token: 0x04001051 RID: 4177
	private static readonly object object_0 = new object();

	// Token: 0x04001052 RID: 4178
	private static readonly Dictionary<string, object> dictionary_0 = new Dictionary<string, object>();

	// Token: 0x04001053 RID: 4179
	private static readonly List<Dictionary<string, object>> list_0 = new List<Dictionary<string, object>>();

	// Token: 0x04001054 RID: 4180
	private static readonly Stopwatch stopwatch_0 = new Stopwatch();

	// Token: 0x04001055 RID: 4181
	private static System.Windows.Forms.Timer timer_0;

	// Token: 0x04001056 RID: 4182
	private static System.Threading.Timer timer_1;

	// Token: 0x04001057 RID: 4183
	private static string string_0;

	// Token: 0x04001058 RID: 4184
	private static string string_1;

	// Token: 0x04001059 RID: 4185
	private static int int_0;

	// Token: 0x0400105A RID: 4186
	private static int int_1;

	// Token: 0x0400105B RID: 4187
	private static int int_2;

	// Token: 0x0400105C RID: 4188
	private static bool bool_0;

	// Token: 0x0400105D RID: 4189
	private static object object_1;

	// Token: 0x0400105E RID: 4190
	private static object object_2;

	// Token: 0x0400105F RID: 4191
	private static bool bool_1;

	// Token: 0x04001060 RID: 4192
	private static bool bool_2;

	// Token: 0x04001061 RID: 4193
	private static DateTime dateTime_0;

	// Token: 0x04001062 RID: 4194
	private static double double_0;

	// Token: 0x020003E9 RID: 1001
	private static class Class5
	{
		// Token: 0x06001FA6 RID: 8102 RVA: 0x000A785C File Offset: 0x000A5A5C
		private static int smethod_0()
		{
			string environmentVariable = Environment.GetEnvironmentVariable("OSU_OFFLINE_SMOKE_CASE_LIMIT");
			if (environmentVariable == null)
			{
				return Class4.Class5.string_0.Length;
			}
			int num;
			if (!int.TryParse(environmentVariable, out num) || num < 1 || num > Class4.Class5.string_0.Length)
			{
				throw new InvalidOperationException("Diagnostic case limit must be between one and five.");
			}
			return num;
		}

		// Token: 0x06001FA7 RID: 8103 RVA: 0x000A78A4 File Offset: 0x000A5AA4
		private static int smethod_1()
		{
			string environmentVariable = Environment.GetEnvironmentVariable("OSU_OFFLINE_SMOKE_CASE_START");
			if (environmentVariable == null)
			{
				return 0;
			}
			int num;
			if (!int.TryParse(environmentVariable, out num) || num < 0 || num >= Class4.Class5.int_1)
			{
				throw new InvalidOperationException("Diagnostic case start must be a zero-based index below the case limit.");
			}
			return num;
		}

		// Token: 0x06001FA8 RID: 8104 RVA: 0x000A78E4 File Offset: 0x000A5AE4
		private static void smethod_2(GEnum162 genum162_0, string string_3, GClass1056 gclass1056_0)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>
			{
				{
					"scenario",
					Class4.Class5.string_1[Class4.Class5.int_3]
				},
				{
					"retry",
					Class4.Class5.bool_1
				},
				{
					"clockMilliseconds",
					GClass1519.int_4
				},
				{
					"resultCode",
					(int)genum162_0
				},
				{
					"comboCode",
					string_3
				},
				{
					"objectType",
					(gclass1056_0 == null) ? null : gclass1056_0.GetType().Name
				}
			};
			if (gclass1056_0 != null)
			{
				dictionary["startMilliseconds"] = gclass1056_0.int_0;
				dictionary["endMilliseconds"] = gclass1056_0.int_1;
				dictionary["objectIndex"] = Class4.Class5.gclass1095_0.list_3.IndexOf(gclass1056_0);
				dictionary["judged"] = gclass1056_0.bool_1;
				GClass1058 gclass = gclass1056_0 as GClass1058;
				if (gclass != null)
				{
					dictionary["sliderCollected"] = gclass.int_19;
					dictionary["sliderRequired"] = gclass.list_9.Count + 1;
					dictionary["sliderHeadResult"] = (int)gclass.gclass1076_0.genum162_0;
				}
				GClass1063 gclass2 = gclass1056_0 as GClass1063;
				if (gclass2 != null)
				{
					dictionary["spinnerRequiredHalfTurns"] = gclass2.int_16;
					dictionary["spinnerActualHalfTurns"] = Class4.Get(typeof(GClass1063), gclass2, "ScoredHalfTurns");
					dictionary["spinnerMinimumHalfTurns"] = Class4.Invoke(typeof(GClass1063), gclass2, "GetMinimumHalfTurns", Array.Empty<object>());
				}
			}
			Class4.Class5.list_3.Add(dictionary);
		}

		// Token: 0x06001FA9 RID: 8105 RVA: 0x000A7AA0 File Offset: 0x000A5CA0
		internal static bool smethod_3(out GStruct172 gstruct172_0)
		{
			gstruct172_0 = default(GStruct172);
			if ((Class4.Class5.int_3 == 3 || Class4.Class5.int_3 == 4) && Class4.Class5.int_4 >= 20 && Class4.Class5.int_4 <= 25)
			{
				if (GClass1187.genum113_1 == GEnum113.Play)
				{
					if (Class4.Class5.int_3 == 3)
					{
						return true;
					}
					if (!GClass567.bool_6 && !GClass567.bool_23)
					{
						int num = GClass1519.int_4;
						for (int i = 0; i < 12; i++)
						{
							int num2 = 1000 + i * 750;
							if (num >= num2 - 15 && num <= num2 + 100)
							{
								GEnum104 genum = GClass1338.smethod_7((i % 2 == 0) ? GEnum189.OsuLeft : GEnum189.OsuRight);
								gstruct172_0.method_0((int)genum);
								int[] array = new int[]
								{
									128,
									256,
									384,
									128,
									256,
									384
								};
								int[] array2 = new int[]
								{
									128,
									256,
									128,
									256,
									128,
									256
								};
								GStruct84 gstruct = new GStruct84((float)array[i % 6], (float)array2[i % 6]);
								GStruct84 gstruct2 = GClass1187.gclass1387_0.method_16(gstruct);
								GClass1340.smethod_13(gstruct2);
								GClass1328.gstruct84_0 = gstruct2;
								GClass1328.gstruct84_1 = gstruct;
								if (!Class4.Class5.bool_0[i])
								{
									Class4.Class5.bool_0[i] = true;
									if (i % 2 == 0)
									{
										Class4.Class5.int_8++;
									}
									else
									{
										Class4.Class5.int_9++;
									}
								}
								return true;
							}
						}
						return true;
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001FAA RID: 8106 RVA: 0x000A7BE4 File Offset: 0x000A5DE4
		internal static void smethod_4()
		{
			GEnum113 genum113_ = GClass1187.genum113_1;
			GClass563 gclass = GClass1187.gclass563_0;
			bool flag = Convert.ToInt32(GClass1187.genum102_0) == 2;
			if (Class4.Class5.int_4 == 0)
			{
				if (Class4.stopwatch_0.Elapsed.TotalSeconds >= 3.0 && genum113_ == GEnum113.Menu && gclass != null && flag)
				{
					Class4.smethod_12("scenarioResults", Class4.Class5.list_0);
					Class4.smethod_12("scenarioLimit", Class4.Class5.int_1);
					Class4.smethod_12("scenarioStart", Class4.Class5.int_2);
					Class4.smethod_12("clockSamples", Class4.Class5.list_1);
					Class4.smethod_12("frameSamples", Class4.Class5.list_2);
					Class4.smethod_12("objectJudgements", Class4.Class5.list_3);
					Class4.smethod_13("suite-menu-ready", "Beginning editor roundtrip, native audio and repeated-play regression suite.");
					GClass1187.SetMode(GEnum113.SelectPlay, false);
					Class4.Class5.int_4 = 1;
					return;
				}
				return;
			}
			else if (Class4.Class5.int_4 == 1)
			{
				if (genum113_ != GEnum113.SelectPlay || !(gclass is GClass565) || !flag || GClass1507.list_0.Count == 0)
				{
					return;
				}
				string path = "Offline Recovery - Training (Offline) [" + Class4.Class5.string_0[Class4.Class5.int_3] + "].osu";
				Class4.string_1 = Path.Combine(Environment.CurrentDirectory, "Songs", "Offline Recovery Test", path);
				GClass1051 gclass2 = Class4.smethod_4(Class4.string_1, Class4.Class5.int_0[Class4.Class5.int_3]);
				if (gclass2.int_12 != Class4.Class5.int_0[Class4.Class5.int_3])
				{
					throw new InvalidOperationException("Fixture parser count mismatch for " + Class4.Class5.string_1[Class4.Class5.int_3]);
				}
				Class4.object_1 = gclass2;
				GClass1507.SetCurrentBeatmap(gclass2);
				GClass1507.LoadTrackFor(gclass2);
				Class4.smethod_12("currentScenario", Class4.Class5.string_1[Class4.Class5.int_3]);
				Class4.smethod_13("suite-enter-editor", Class4.Class5.string_1[Class4.Class5.int_3] + ": parsed " + Class4.Class5.int_0[Class4.Class5.int_3].ToString() + " objects; opening the real editor.");
				GClass1187.SetMode(GEnum113.Edit, false);
				Class4.Class5.int_4 = 10;
				return;
			}
			else if (Class4.Class5.int_4 == 10)
			{
				if (genum113_ != GEnum113.Edit || gclass == null || gclass.GetType().Name != "BeatmapEditorScreen" || !flag)
				{
					return;
				}
				object obj = Class4.Get(gclass.GetType(), gclass, "hitObjectManager");
				if (obj == null || Convert.ToInt32(Class4.Get(obj.GetType(), obj, "HitObjectCount")) == 0)
				{
					return;
				}
				if (Class4.Class5.int_3 == Class4.Class5.int_2 && Environment.GetEnvironmentVariable("OSU_OFFLINE_SMOKE_SLIDER_BUILD") == "1")
				{
					Class4.smethod_12("sliderPathConstruction", Class4.smethod_17((GClass1095)obj));
				}
				if (Class4.Class5.int_3 == Class4.Class5.int_2 && Environment.GetEnvironmentVariable("OSU_OFFLINE_SMOKE_SLIDER_JUDGEMENT") == "1")
				{
					Class4.smethod_12("sliderJudgementChecks", Class4.smethod_19((GClass1095)obj));
				}
				if (Class4.Class5.int_3 == Class4.Class5.int_2 && Environment.GetEnvironmentVariable("OSU_OFFLINE_SMOKE_SLIDER_EDIT") == "1")
				{
					Class4.smethod_12("sliderEditingChecks", Class4.smethod_18((GClass1095)obj));
				}
				if (Class4.Class5.int_3 == Class4.Class5.int_2 && Environment.GetEnvironmentVariable("OSU_OFFLINE_SMOKE_SLIDER_LIFECYCLE") == "1")
				{
					Class4.smethod_12("sliderLifecycleChecks", Class4.smethod_20((GClass1095)obj));
				}
				if (Class4.Class5.int_3 == Class4.Class5.int_2 && Environment.GetEnvironmentVariable("OSU_OFFLINE_SMOKE_GAMEPLAY_CORE") == "1")
				{
					Class4.smethod_12("gameplayScoringAndLocking", Class4.smethod_16((GClass1095)obj));
				}
				Class4.Class5.object_0 = gclass;
				int num = Class4.Class5.smethod_7();
				Class4.smethod_12("editorHandlersWhileOpen", num);
				if (num != 1)
				{
					throw new InvalidOperationException("Editor has " + num.ToString() + " live keyboard handlers; expected exactly one.");
				}
				Class4.Class5.genum104_0 = GClass1338.smethod_7(GEnum189.JumpToBegin);
				if (Class4.Class5.genum104_0 == GEnum104.None)
				{
					throw new InvalidOperationException("JumpToBegin input binding is absent.");
				}
				GClass1595.smethod_6(Class4.Class5.genum104_0);
				GClass1595.smethod_7(Class4.Class5.genum104_0);
				Class4.smethod_13("suite-editor-key-routed", "Dispatched the bound editor JumpToBegin key through the real keyboard dispatcher.");
				if (!((GClass572)gclass).method_30())
				{
					throw new InvalidOperationException("Normal editor exit did not complete for an unedited fixture.");
				}
				Class4.smethod_13("suite-editor-normal-exit", "Used the editor's real TryLeaveEditor exit route.");
				Class4.Class5.int_4 = 13;
				return;
			}
			else if (Class4.Class5.int_4 == 13)
			{
				if (genum113_ != GEnum113.SelectEdit || !flag)
				{
					return;
				}
				Class4.Class5.smethod_8();
				if (!Class4.Class5.smethod_9("editor-return-selection"))
				{
					return;
				}
				GClass1187.SetMode(GEnum113.Menu, false);
				Class4.Class5.int_4 = 11;
				return;
			}
			else if (Class4.Class5.int_4 == 11)
			{
				if (genum113_ != GEnum113.Menu || !flag)
				{
					return;
				}
				Class4.Class5.smethod_8();
				GClass1595.smethod_6(Class4.Class5.genum104_0);
				GClass1595.smethod_7(Class4.Class5.genum104_0);
				GClass1595.smethod_6(GEnum104.X);
				GClass1595.smethod_7(GEnum104.X);
				if (!Class4.Class5.smethod_9("menu-after-editor"))
				{
					return;
				}
				Class4.smethod_13("suite-editor-closed", "Editor disposed, no editor keyboard target remains, and the same key routes safely on the menu.");
				GClass1187.SetMode(GEnum113.SelectPlay, false);
				Class4.Class5.int_4 = 12;
				return;
			}
			else if (Class4.Class5.int_4 == 12)
			{
				if (genum113_ == GEnum113.SelectPlay && gclass is GClass565 && flag)
				{
					GClass1051 gclass3 = (GClass1051)Class4.object_1;
					GClass1507.SetCurrentBeatmap(gclass3);
					GClass1507.LoadTrackFor(gclass3);
					GClass942.genum148_0 = ((Class4.Class5.int_3 >= 3) ? GEnum148.NoFail : GEnum148.Autoplay);
					if (Class4.Class5.int_3 == 4)
					{
						if (GClass1338.smethod_7(GEnum189.OsuLeft) == GEnum104.None || GClass1338.smethod_7(GEnum189.OsuRight) == GEnum104.None)
						{
							throw new InvalidOperationException("Positive input fixture requires both configured osu keys.");
						}
						for (int i = 0; i < Application.OpenForms.Count; i++)
						{
							if (Application.OpenForms[i].Visible)
							{
								Application.OpenForms[i].Activate();
							}
						}
					}
					Class4.object_2 = null;
					Class4.Class5.bool_2 = false;
					Class4.Class5.int_5 = int.MinValue;
					Class4.Class5.int_6 = 2500;
					Class4.Class5.int_7 = 0;
					Class4.Class5.bool_1 = false;
					Class4.Class5.bool_3 = false;
					Class4.Class5.bool_4 = false;
					Class4.Invoke(gclass.GetType(), gclass, "StartPlay", Array.Empty<object>());
					Class4.smethod_13("suite-play-requested", Class4.Class5.string_1[Class4.Class5.int_3] + ": real song-selection start handler invoked.");
					Class4.Class5.int_4 = 20;
					return;
				}
				return;
			}
			else
			{
				if (Class4.Class5.int_4 == 21)
				{
					if (genum113_ == GEnum113.Play && flag)
					{
						if (Class4.Class5.gclass563_0 != gclass)
						{
							if (GClass1519.int_4 > 1500)
							{
								throw new InvalidOperationException("Retry did not reset the gameplay clock.");
							}
							Class4.Class5.bool_2 = false;
							Class4.Class5.int_5 = int.MinValue;
							Class4.object_2 = null;
							Class4.Class5.int_6 = 2500;
							Class4.smethod_13("suite-retry-reinitialized", "Retry created a fresh player and reset the audio/gameplay clock.");
							Class4.Class5.int_4 = 20;
							return;
						}
					}
					return;
				}
				if (Class4.Class5.int_4 == 22)
				{
					if (!GClass567.bool_6)
					{
						return;
					}
					Class4.Class5.int_10 = GClass1519.int_4;
					Class4.Class5.double_0 = Class4.stopwatch_0.Elapsed.TotalSeconds;
					Class4.smethod_13("suite-paused", "Real player pause froze native audio at " + Class4.Class5.int_10.ToString() + " ms.");
					Class4.Class5.int_4 = 23;
					return;
				}
				else if (Class4.Class5.int_4 == 23)
				{
					if (Math.Abs(GClass1519.int_4 - Class4.Class5.int_10) > 50)
					{
						throw new InvalidOperationException("Audio/gameplay clock advanced while paused.");
					}
					if (Class4.stopwatch_0.Elapsed.TotalSeconds - Class4.Class5.double_0 < 1.5)
					{
						return;
					}
					((GClass567)gclass).RequestPauseToggle();
					Class4.Class5.double_0 = Class4.stopwatch_0.Elapsed.TotalSeconds;
					Class4.Class5.int_4 = 24;
					return;
				}
				else if (Class4.Class5.int_4 == 24)
				{
					if (!GClass567.bool_6 && Class4.stopwatch_0.Elapsed.TotalSeconds - Class4.Class5.double_0 >= 0.7)
					{
						object obj2 = Class4.Get(typeof(GClass567), gclass, "_resumeCursor");
						Class4.Invoke(typeof(GClass567), gclass, "HandleResumeCursorClicked", new object[]
						{
							obj2,
							EventArgs.Empty
						});
						Class4.Class5.int_4 = 25;
						return;
					}
					return;
				}
				else if (Class4.Class5.int_4 == 25)
				{
					if (!GClass567.bool_23 && GClass1519.int_4 >= Class4.Class5.int_10 + 100)
					{
						Class4.Class5.bool_3 = true;
						Class4.smethod_13("suite-resumed", "Real click-to-resume callback released pause and native audio continued.");
						Class4.Class5.int_4 = 20;
						return;
					}
					return;
				}
				else
				{
					if (Class4.Class5.int_4 != 20)
					{
						return;
					}
					if (genum113_ == GEnum113.Play)
					{
						GClass567 gclass4 = gclass as GClass567;
						if (gclass4 == null || gclass4.gclass1095_0 == null || gclass4.gclass1095_0.int_18 == 0)
						{
							return;
						}
						if (!Class4.Class5.bool_2)
						{
							if (gclass4.gclass1095_0.int_18 != Class4.Class5.int_0[Class4.Class5.int_3])
							{
								throw new InvalidOperationException("Player hit-object count mismatch.");
							}
							GClass1531 gclass1531_ = GClass1519.gclass1531_0;
							if (!(gclass1531_ is GClass1532) || gclass1531_.method_0() == 0)
							{
								throw new InvalidOperationException("Fixture is not using a live native BASS audio stream; fallback clocks cannot validate playback.");
							}
							if (Class4.Class5.gclass1095_0 != null)
							{
								GClass1095 gclass5 = Class4.Class5.gclass1095_0;
								GClass1095.GDelegate87 gdelegate87_;
								if ((gdelegate87_ = Class4.Class5.<>O.<0>__ObserveJudgement) == null)
								{
									gdelegate87_ = (Class4.Class5.<>O.<0>__ObserveJudgement = new GClass1095.GDelegate87(Class4.Class5.smethod_2));
								}
								gclass5.method_21(gdelegate87_);
							}
							Class4.Class5.gclass1095_0 = gclass4.gclass1095_0;
							GClass1095 gclass6 = Class4.Class5.gclass1095_0;
							GClass1095.GDelegate87 gdelegate87_2;
							if ((gdelegate87_2 = Class4.Class5.<>O.<0>__ObserveJudgement) == null)
							{
								gdelegate87_2 = (Class4.Class5.<>O.<0>__ObserveJudgement = new GClass1095.GDelegate87(Class4.Class5.smethod_2));
							}
							gclass6.method_20(gdelegate87_2);
							Class4.Class5.smethod_8();
							Class4.Class5.bool_2 = true;
							Class4.bool_0 = true;
							Class4.smethod_13("suite-native-gameplay", Class4.Class5.string_1[Class4.Class5.int_3] + ": actual player loaded " + Class4.Class5.int_0[Class4.Class5.int_3].ToString() + " objects using native BASS.");
						}
						int num2 = GClass1519.int_4;
						if (!Class4.Class5.bool_4 && num2 > 3500 && flag)
						{
							Class4.Class5.bool_4 = Class4.Class5.smethod_9("gameplay-" + Class4.Class5.string_1[Class4.Class5.int_3]);
						}
						Class4.smethod_8();
						int num3 = Class4.smethod_9("Count300") + Class4.smethod_9("Count100") + Class4.smethod_9("Count50") + Class4.smethod_9("CountMiss");
						if (num3 > Class4.Class5.int_0[Class4.Class5.int_3])
						{
							throw new InvalidOperationException("Repeated judgements exceed fixture object count.");
						}
						if (Class4.Class5.int_5 != -2147483648 && num2 < Class4.Class5.int_5 - 100)
						{
							throw new InvalidOperationException(string.Concat(new string[]
							{
								"Gameplay clock jumped backwards: ",
								Class4.Class5.int_5.ToString(),
								" -> ",
								num2.ToString(),
								" ms."
							}));
						}
						Class4.Class5.list_1.Add(new Dictionary<string, object>
						{
							{
								"scenario",
								Class4.Class5.string_1[Class4.Class5.int_3]
							},
							{
								"retry",
								Class4.Class5.bool_1
							},
							{
								"elapsedSeconds",
								Class4.stopwatch_0.Elapsed.TotalSeconds
							},
							{
								"clockMilliseconds",
								num2
							},
							{
								"judgements",
								num3
							}
						});
						Class4.Class5.int_5 = num2;
						if (Class4.Class5.int_3 == 4 && !Class4.Class5.bool_3 && num2 >= 4250 && flag)
						{
							((GClass567)gclass).RequestPauseToggle();
							Class4.Class5.int_4 = 22;
							return;
						}
						if (Class4.Class5.int_3 == 2 && !Class4.Class5.bool_1 && num2 >= 4000 && flag)
						{
							Class4.Class5.gclass563_0 = gclass;
							Class4.Class5.bool_1 = true;
							Class4.smethod_13("suite-retry-requested", "Invoking the real retry route after 4 seconds of mixed-object gameplay.");
							GClass567.smethod_14(false);
							Class4.Class5.int_4 = 21;
							return;
						}
						if (num2 >= Class4.Class5.int_6 && flag)
						{
							Class4.Class5.smethod_8();
							GClass1595.smethod_6(Class4.Class5.genum104_0);
							GClass1595.smethod_7(Class4.Class5.genum104_0);
							GClass1595.smethod_6(GEnum104.X);
							GClass1595.smethod_7(GEnum104.X);
							if (GClass1519.int_4 < num2 - 100)
							{
								throw new InvalidOperationException("A retired editor input handler reset the gameplay clock.");
							}
							Class4.Class5.int_6 = num2 + 1000;
							Class4.Class5.int_7++;
							Class4.smethod_12("gameplayEditorKeyPresses", Class4.Class5.int_7);
						}
						return;
					}
					else
					{
						if (genum113_ != GEnum113.Rank || !flag || !Class4.Class5.bool_2)
						{
							return;
						}
						if (!Class4.Class5.smethod_9("results-" + Class4.Class5.string_1[Class4.Class5.int_3]))
						{
							return;
						}
						Class4.smethod_8();
						int num4 = Class4.smethod_9("Count300");
						int num5 = Class4.smethod_9("Count100");
						int num6 = Class4.smethod_9("Count50");
						int num7 = Class4.smethod_9("CountMiss");
						bool flag2 = (Class4.Class5.int_3 == 3) ? (num4 == 0 && num5 == 0 && num6 == 0 && num7 == Class4.Class5.int_0[Class4.Class5.int_3]) : (num4 == Class4.Class5.int_0[Class4.Class5.int_3] && num5 == 0 && num6 == 0 && num7 == 0);
						Class4.Class5.list_0.Add(new Dictionary<string, object>
						{
							{
								"scenario",
								Class4.Class5.string_1[Class4.Class5.int_3]
							},
							{
								"passed",
								flag2
							},
							{
								"expectedObjects",
								Class4.Class5.int_0[Class4.Class5.int_3]
							},
							{
								"great300",
								num4
							},
							{
								"good100",
								num5
							},
							{
								"meh50",
								num6
							},
							{
								"miss",
								num7
							},
							{
								"editorKeyPresses",
								Class4.Class5.int_7
							},
							{
								"retry",
								Class4.Class5.bool_1
							},
							{
								"nativeAudio",
								true
							}
						});
						if (Class4.Class5.int_3 == 4)
						{
							Class4.smethod_12("positiveInput", new Dictionary<string, object>
							{
								{
									"leftKeyNotes",
									Class4.Class5.int_8
								},
								{
									"rightKeyNotes",
									Class4.Class5.int_9
								},
								{
									"pauseResume",
									Class4.Class5.bool_3
								},
								{
									"physicalKeyboardPollingBypassed",
									true
								}
							});
							if (Class4.Class5.int_8 != 6 || Class4.Class5.int_9 != 6 || !Class4.Class5.bool_3 || GClass1328.smethod_0() || (GClass942.genum148_0 & GEnum148.Autoplay) != GEnum148.None)
							{
								throw new InvalidOperationException("Positive input scenario did not exercise both keys and pause/resume without Autoplay or replay.");
							}
						}
						Class4.smethod_13("suite-results", string.Concat(new string[]
						{
							Class4.Class5.string_1[Class4.Class5.int_3],
							": ",
							num4.ToString(),
							" great, ",
							num5.ToString(),
							" good, ",
							num6.ToString(),
							" meh, ",
							num7.ToString(),
							" miss."
						}));
						if (!flag2)
						{
							throw new InvalidOperationException("Recovered result judgements differ from expected " + Class4.Class5.string_1[Class4.Class5.int_3] + " outcome.");
						}
						if (Class4.Class5.int_7 < 1)
						{
							throw new InvalidOperationException("Gameplay completed without testing the retired editor key route.");
						}
						Class4.Class5.int_3++;
						if (Class4.Class5.int_3 == Class4.Class5.int_1)
						{
							Class4.Class5.smethod_5();
							bool flag3 = true;
							string text;
							if (Class4.Class5.int_2 == 0)
							{
								if (Class4.Class5.int_1 == Class4.Class5.string_0.Length)
								{
									text = "Five editor/menu/play roundtrips completed; mixed objects, retry, native audio, NoFail misses, alternating input-snapshot hits and pause/resume verified without clock reset or duplicate judgements.";
									goto IL_EB6;
								}
							}
							text = (Class4.Class5.int_1 - Class4.Class5.int_2).ToString() + " targeted editor/menu/play roundtrips completed; this is not the full regression suite.";
							IL_EB6:
							Class4.Finish(flag3, text, false);
							return;
						}
						GClass1187.SetMode(GEnum113.SelectPlay, false);
						Class4.Class5.int_4 = 1;
						return;
					}
				}
			}
		}

		// Token: 0x06001FAB RID: 8107 RVA: 0x000A8ABC File Offset: 0x000A6CBC
		private static void smethod_5()
		{
			if (!GClass1187.gclass1187_0.gclass1484_0.method_0(false))
			{
				throw new InvalidOperationException("Recovered background save failed.");
			}
			GClass928.smethod_3();
			GClass928.smethod_16(true);
			Class4.double_0 = double.NegativeInfinity;
			Class4.smethod_7();
			string text = GClass527.smethod_3();
			List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
			string[] files = Directory.GetFiles(text, "osu!*.cfg", SearchOption.TopDirectoryOnly);
			if (files.Length < 2)
			{
				throw new InvalidOperationException("Recovered save did not create both shared and user configuration files.");
			}
			string[] array = files;
			for (int i = 0; i < array.Length; i++)
			{
				Class4.Class5.smethod_6(array[i], 1L, list);
			}
			Class4.Class5.smethod_6(Path.Combine(text, "osu!.db"), 8L, list);
			string text2 = Path.Combine(text, "scores.db");
			Class4.Class5.smethod_6(text2, 8L, list);
			int num = 0;
			foreach (KeyValuePair<string, List<GClass934>> keyValuePair in GClass928.dictionary_1)
			{
				num += keyValuePair.Value.Count;
			}
			if (num == 0)
			{
				throw new InvalidOperationException("Ordinary gameplay completed without a persistent local score entry.");
			}
			using (BinaryReader binaryReader = new BinaryReader(File.OpenRead(text2)))
			{
				int num2 = binaryReader.ReadInt32();
				int num3 = binaryReader.ReadInt32();
				if (num2 != GClass526.int_1 || num3 != GClass928.dictionary_1.Count)
				{
					throw new InvalidOperationException("Persisted score database header differs from the recovered in-memory database.");
				}
				Class4.smethod_12("persistentSave", new Dictionary<string, object>
				{
					{
						"files",
						list
					},
					{
						"scoreEntries",
						num
					},
					{
						"scoreGroups",
						num3
					},
					{
						"scoreDatabaseVersion",
						num2
					},
					{
						"ordinarySaverSucceeded",
						true
					}
				});
			}
			Class4.smethod_13("suite-persistent-save", "Ordinary recovered saver persisted configuration, beatmap database and " + num.ToString() + " local scores.");
		}

		// Token: 0x06001FAC RID: 8108 RVA: 0x000A8CC8 File Offset: 0x000A6EC8
		private static void smethod_6(string string_3, long long_0, List<Dictionary<string, object>> list_4)
		{
			FileInfo fileInfo = new FileInfo(string_3);
			if (!fileInfo.Exists || fileInfo.Length < long_0 || fileInfo.LastWriteTimeUtc < Class4.dateTime_0)
			{
				throw new InvalidOperationException("Recovered saver did not write a current nonempty file: " + string_3);
			}
			list_4.Add(new Dictionary<string, object>
			{
				{
					"name",
					fileInfo.Name
				},
				{
					"bytes",
					fileInfo.Length
				},
				{
					"lastWriteUtc",
					fileInfo.LastWriteTimeUtc.ToString("o")
				}
			});
		}

		// Token: 0x06001FAD RID: 8109 RVA: 0x000A8D60 File Offset: 0x000A6F60
		private static int smethod_7()
		{
			Delegate @delegate = Class4.Get(typeof(GClass1595), null, "_keyChangedHandlers") as Delegate;
			if (@delegate == null)
			{
				return 0;
			}
			int num = 0;
			foreach (Delegate delegate2 in @delegate.GetInvocationList())
			{
				if (delegate2.Target != null && delegate2.Target.GetType().Name == "BeatmapEditorScreen")
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06001FAE RID: 8110 RVA: 0x000A8DD4 File Offset: 0x000A6FD4
		private static void smethod_8()
		{
			int num = Class4.Class5.smethod_7();
			Class4.smethod_12("editorHandlersAfterClose", num);
			if (num != 0)
			{
				throw new InvalidOperationException("Disposed editor retained " + num.ToString() + " keyboard handlers.");
			}
			Delegate @delegate = Class4.Get(typeof(GClass1595), null, "_keyChangedHandlers") as Delegate;
			if (@delegate != null)
			{
				Delegate[] invocationList = @delegate.GetInvocationList();
				for (int i = 0; i < invocationList.Length; i++)
				{
					if (invocationList[i].Target == Class4.Class5.object_0)
					{
						throw new InvalidOperationException("Disposed editor delegate target remains registered.");
					}
				}
			}
		}

		// Token: 0x06001FAF RID: 8111 RVA: 0x000A8E68 File Offset: 0x000A7068
		private static bool smethod_9(string string_3)
		{
			if (string.IsNullOrEmpty(GL.GetString(7938)))
			{
				Class4.Class5.list_2.Add(new Dictionary<string, object>
				{
					{
						"stage",
						string_3
					},
					{
						"available",
						false
					},
					{
						"reason",
						"No current GL context on timer thread."
					}
				});
				return Class4.Class5.string_2 == null || Class4.Class5.smethod_10(string_3);
			}
			int[] array = new int[4];
			GL.GetInteger(2978, array);
			int num = array[2];
			int num2 = array[3];
			if (num <= 0 || num2 <= 0 || (long)num * (long)num2 > 20000000L)
			{
				throw new InvalidOperationException("Invalid gameplay framebuffer dimensions.");
			}
			byte[] array2 = new byte[num * num2 * 4];
			int integer = GL.GetInteger(3074);
			string value = GL.GetError().ToString();
			string text;
			try
			{
				GL.ReadBuffer(1028);
				GL.ReadPixels<byte>(array[0], array[1], num, num2, 6408, 5121, array2);
				text = GL.GetError().ToString();
			}
			finally
			{
				GL.ReadBuffer(integer);
			}
			int num3 = 0;
			for (int i = 0; i < array2.Length; i += 16)
			{
				if (array2[i] > 8 || array2[i + 1] > 8 || array2[i + 2] > 8)
				{
					num3++;
				}
			}
			Form form = (Application.OpenForms.Count == 0) ? null : Application.OpenForms[0];
			Class4.Class5.list_2.Add(new Dictionary<string, object>
			{
				{
					"stage",
					string_3
				},
				{
					"available",
					true
				},
				{
					"width",
					num
				},
				{
					"height",
					num2
				},
				{
					"sampledNonblackPixels",
					num3
				},
				{
					"elapsedSeconds",
					Class4.stopwatch_0.Elapsed.TotalSeconds
				},
				{
					"blackDurationSeconds",
					(Class4.Class5.string_2 == null) ? 0.0 : (Class4.stopwatch_0.Elapsed.TotalSeconds - Class4.Class5.double_1)
				},
				{
					"windowState",
					(form == null) ? null : form.WindowState.ToString()
				},
				{
					"windowVisible",
					form != null && form.Visible
				},
				{
					"windowFocused",
					form != null && form.ContainsFocus
				},
				{
					"priorGlError",
					value
				},
				{
					"readGlError",
					text
				}
			});
			if (text != "NoError")
			{
				throw new InvalidOperationException(string.Concat(new string[]
				{
					"Framebuffer capture failed with ",
					text,
					" at ",
					string_3,
					"."
				}));
			}
			if (num3 < 20 && form != null && (!form.Visible || form.WindowState == FormWindowState.Minimized || !form.ContainsFocus))
			{
				throw new InvalidOperationException("Cannot verify displayed frame at " + string_3 + ": regression window is hidden, minimized or unfocused.");
			}
			if (num3 < 20)
			{
				return Class4.Class5.smethod_10(string_3);
			}
			Class4.Class5.string_2 = null;
			return true;
		}

		// Token: 0x06001FB0 RID: 8112 RVA: 0x000A91B4 File Offset: 0x000A73B4
		private static bool smethod_10(string string_3)
		{
			if (Class4.Class5.string_2 == null)
			{
				Class4.Class5.string_2 = string_3;
				Class4.Class5.double_1 = Class4.stopwatch_0.Elapsed.TotalSeconds;
			}
			if (Class4.stopwatch_0.Elapsed.TotalSeconds - Class4.Class5.double_1 >= 2.0)
			{
				throw new InvalidOperationException("Displayed framebuffer remained black for two seconds after " + Class4.Class5.string_2 + ".");
			}
			return false;
		}

		// Token: 0x04001063 RID: 4195
		private static readonly List<Dictionary<string, object>> list_0 = new List<Dictionary<string, object>>();

		// Token: 0x04001064 RID: 4196
		private static readonly List<Dictionary<string, object>> list_1 = new List<Dictionary<string, object>>();

		// Token: 0x04001065 RID: 4197
		private static readonly string[] string_0 = new string[]
		{
			"Standard",
			"Mixed",
			"Mixed",
			"Mixed",
			"Input"
		};

		// Token: 0x04001066 RID: 4198
		private static readonly int[] int_0 = new int[]
		{
			30,
			12,
			12,
			12,
			12
		};

		// Token: 0x04001067 RID: 4199
		private static readonly string[] string_1 = new string[]
		{
			"editor-menu-circles",
			"editor-menu-mixed",
			"mixed-retry",
			"nofail-misses",
			"input-snapshot-hits-pause"
		};

		// Token: 0x04001068 RID: 4200
		private static readonly int int_1 = Class4.Class5.smethod_0();

		// Token: 0x04001069 RID: 4201
		private static readonly int int_2 = Class4.Class5.smethod_1();

		// Token: 0x0400106A RID: 4202
		private static readonly List<Dictionary<string, object>> list_2 = new List<Dictionary<string, object>>();

		// Token: 0x0400106B RID: 4203
		private static readonly List<Dictionary<string, object>> list_3 = new List<Dictionary<string, object>>();

		// Token: 0x0400106C RID: 4204
		private static GClass1095 gclass1095_0;

		// Token: 0x0400106D RID: 4205
		private static readonly bool[] bool_0 = new bool[12];

		// Token: 0x0400106E RID: 4206
		private static int int_3 = Class4.Class5.int_2;

		// Token: 0x0400106F RID: 4207
		private static int int_4;

		// Token: 0x04001070 RID: 4208
		private static int int_5 = int.MinValue;

		// Token: 0x04001071 RID: 4209
		private static int int_6;

		// Token: 0x04001072 RID: 4210
		private static int int_7;

		// Token: 0x04001073 RID: 4211
		private static bool bool_1;

		// Token: 0x04001074 RID: 4212
		private static bool bool_2;

		// Token: 0x04001075 RID: 4213
		private static GClass563 gclass563_0;

		// Token: 0x04001076 RID: 4214
		private static object object_0;

		// Token: 0x04001077 RID: 4215
		private static GEnum104 genum104_0;

		// Token: 0x04001078 RID: 4216
		private static int int_8;

		// Token: 0x04001079 RID: 4217
		private static int int_9;

		// Token: 0x0400107A RID: 4218
		private static bool bool_3;

		// Token: 0x0400107B RID: 4219
		private static int int_10;

		// Token: 0x0400107C RID: 4220
		private static double double_0;

		// Token: 0x0400107D RID: 4221
		private static bool bool_4;

		// Token: 0x0400107E RID: 4222
		private static string string_2;

		// Token: 0x0400107F RID: 4223
		private static double double_1;

		// Token: 0x020003EA RID: 1002
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04001080 RID: 4224
			public static GClass1095.GDelegate87 <0>__ObserveJudgement;
		}
	}

	// Token: 0x020003EB RID: 1003
	private static class Class6
	{
		// Token: 0x06001FB2 RID: 8114 RVA: 0x000A930C File Offset: 0x000A750C
		internal static void smethod_0()
		{
			object gclass563_ = GClass1187.gclass563_0;
			bool flag = gclass563_ != null && Convert.ToInt32(GClass1187.genum102_0) == 2;
			if (Class4.Class6.string_0 == null)
			{
				Class4.Class6.string_0 = Environment.GetEnvironmentVariable("OSU_OFFLINE_LOCAL_TEST_ID");
				if (!string.IsNullOrEmpty(Class4.Class6.string_0))
				{
					if (Class4.Class6.string_0.All((char char_0) => char.IsLetterOrDigit(char_0)))
					{
						Class4.smethod_12("fixtureId", Class4.Class6.string_0);
						goto IL_88;
					}
				}
				throw new InvalidOperationException("Local workflow test requires an alphanumeric fixture ID.");
			}
			IL_88:
			if (Class4.Class6.int_0 == 0)
			{
				if (flag && GClass1187.genum113_1 == GEnum113.Menu && Class4.stopwatch_0.Elapsed.TotalSeconds >= 3.0)
				{
					GClass1187.SetMode(GEnum113.SelectPlay, false);
					Class4.Class6.Next("selection-requested");
					return;
				}
				return;
			}
			else
			{
				if (Class4.Class6.int_0 == 1)
				{
					if (flag)
					{
						if (GClass1187.genum113_1 == GEnum113.SelectPlay)
						{
							Class4.Class6.int_1 = Class4.Class6.smethod_2("Screenshots", "screenshot*.*").Length;
							GClass1595.bool_2 = (Class4.Class6.int_3 == 1);
							try
							{
								if (!GClass1187.smethod_66(null, GClass1338.smethod_7(GEnum189.Screenshot)))
								{
									throw new InvalidOperationException("Screenshot binding was not handled.");
								}
							}
							finally
							{
								GClass1595.bool_2 = false;
							}
							Class4.Class6.Next("screenshot-requested");
							return;
						}
					}
					return;
				}
				if (Class4.Class6.int_0 == 2)
				{
					if (Class4.Class6.smethod_2("Screenshots", "screenshot*.*").Length <= Class4.Class6.int_1)
					{
						return;
					}
					GClass1451 gclass = Class4.Class6.smethod_4();
					if (gclass != null && gclass.string_0.StartsWith("Saved screenshot to ") && gclass.list_0.Count != 0)
					{
						string text = gclass.string_0.Substring("Saved screenshot to ".Length);
						Class4.Class6.smethod_3(text, "Screenshots");
						Class4.Class6.list_0.Add(text);
						Class4.smethod_12("screenshotNotificationPaths", Class4.Class6.list_0);
						Class4.Class6.smethod_6(gclass);
						Class4.Class6.Next("screenshot-popup-clicked");
						return;
					}
					return;
				}
				else if (Class4.Class6.int_0 == 3)
				{
					if (Class4.stopwatch_0.Elapsed.TotalSeconds - Class4.Class6.double_0 < 2.0 || !Class4.Class6.smethod_7("screenshot-popup"))
					{
						return;
					}
					if (++Class4.Class6.int_3 < 3)
					{
						Class4.Class6.int_0 = 1;
						return;
					}
					Class4.smethod_13("screenshot-popup-passed", "Three real F12 captures and notification click callbacks remained rendered.");
					Class4.Invoke(typeof(GClass582), GClass1187.gclass582_0, "OpenGameFolder", new object[]
					{
						null,
						EventArgs.Empty
					});
					Class4.Class6.Next("game-folder-requested");
					return;
				}
				else if (Class4.Class6.int_0 == 4)
				{
					if (Class4.stopwatch_0.Elapsed.TotalSeconds - Class4.Class6.double_0 >= 2.0 && Class4.Class6.smethod_7("game-folder-action"))
					{
						Class4.smethod_13("waiting-visible-additions", "Parent must now add a new beatmap and skin to the visible game folder.");
						Class4.Class6.Next("awaiting-live-files");
						return;
					}
					return;
				}
				else if (Class4.Class6.int_0 == 5)
				{
					if (!File.Exists(Path.Combine("Songs", "Live Workflow " + Class4.Class6.string_0, "Live F5.osu")) || !File.Exists(Path.Combine("Skins", "Live Skin " + Class4.Class6.string_0, "skin.ini")))
					{
						return;
					}
					if (!flag)
					{
						return;
					}
					if (!GClass1595.smethod_6(GEnum104.F5))
					{
						throw new InvalidOperationException("F5 rescan was not handled.");
					}
					Class4.Class6.Next("f5-dispatched");
					return;
				}
				else if (Class4.Class6.int_0 == 6)
				{
					if (flag && GClass1187.genum113_1 == GEnum113.SelectPlay && Class4.Class6.smethod_5("Live F5.osu"))
					{
						Class4.smethod_13("f5-import-passed", "New visible-folder beatmap reached the live imported database after real F5.");
						bool flag2 = true;
						GClass1595.bool_2 = true;
						GClass1595.bool_1 = true;
						GClass1595.bool_0 = flag2;
						try
						{
							if (!GClass1187.smethod_66(null, GEnum104.S))
							{
								throw new InvalidOperationException("Skin reload chord was not handled.");
							}
						}
						finally
						{
							bool flag3 = false;
							GClass1595.bool_2 = false;
							GClass1595.bool_1 = false;
							GClass1595.bool_0 = flag3;
						}
						Class4.Class6.Next("skin-reload-dispatched");
						return;
					}
					return;
				}
				else if (Class4.Class6.int_0 == 7)
				{
					if (!flag || GClass651.list_0 == null || !GClass651.list_0.Contains("Live Skin " + Class4.Class6.string_0))
					{
						return;
					}
					if (!Class4.Class6.smethod_7("skin-reload"))
					{
						return;
					}
					Class4.smethod_13("skin-reload-passed", "New visible-folder skin appeared in the normal skin list after Ctrl+Alt+Shift+S.");
					GClass1187.SetMode(GEnum113.Menu, false);
					Class4.Class6.Next("menu-for-reentry");
					return;
				}
				else if (Class4.Class6.int_0 == 8)
				{
					if (!flag || GClass1187.genum113_1 != GEnum113.Menu)
					{
						return;
					}
					if (GClass1507.fileSystemWatcher_0 == null)
					{
						throw new InvalidOperationException("Song watcher is absent.");
					}
					Class4.Class6.bool_1 = GClass1507.fileSystemWatcher_0.EnableRaisingEvents;
					GClass1507.fileSystemWatcher_0.EnableRaisingEvents = false;
					Class4.smethod_13("waiting-reentry-addition", "Parent must add a second beatmap while song selection is closed.");
					Class4.Class6.Next("awaiting-reentry-file");
					return;
				}
				else if (Class4.Class6.int_0 == 9)
				{
					if (!File.Exists(Path.Combine("Songs", "Live Workflow " + Class4.Class6.string_0, "Live Reentry.osu")))
					{
						return;
					}
					GClass651.smethod_6();
					if (!GClass571.smethod_0())
					{
						throw new InvalidOperationException("Skin refresh consumed the map change without preserving a pending scan.");
					}
					Class4.smethod_13("skin-refresh-before-reentry", "Normal skin enumeration preserved map rescan while native song watcher delivery was suppressed for this test.");
					GClass1187.SetMode(GEnum113.SelectPlay, false);
					Class4.Class6.Next("selection-reentered");
					return;
				}
				else if (Class4.Class6.int_0 == 10)
				{
					if (!flag || GClass1187.genum113_1 != GEnum113.SelectPlay || !Class4.Class6.smethod_5("Live Reentry.osu"))
					{
						return;
					}
					GClass1507.fileSystemWatcher_0.EnableRaisingEvents = Class4.Class6.bool_1;
					Class4.smethod_13("selection-reentry-passed", "Second live-added beatmap imported on song-selection reentry.");
					if (Environment.GetEnvironmentVariable("OSU_OFFLINE_DROP_TEST") == "1")
					{
						Class4.smethod_13("waiting-drop-imports", "Parent coordinator must submit .osz and .osk through the native COM drop target.");
						Class4.Class6.int_0 = 101;
						Class4.Class6.double_0 = Class4.stopwatch_0.Elapsed.TotalSeconds;
						return;
					}
					Class4.Class6.smethod_1();
					return;
				}
				else if (Class4.Class6.int_0 == 101)
				{
					if (Class4.stopwatch_0.Elapsed.TotalSeconds - Class4.Class6.double_0 > 40.0)
					{
						throw new InvalidOperationException("Native archive drop imports did not complete.");
					}
					if (flag && Class4.Class6.smethod_5("Drop Map.osu") && GClass651.list_0.Contains("ArchiveSkin_" + Class4.Class6.string_0))
					{
						Class4.smethod_13("native-drop-imports-passed", "Registered native COM target delivered .osz/.osk; original game imported the beatmap and skin.");
						GClass1187.gclass582_0.method_11(false);
						GClass1187.SetMode(GEnum113.SelectPlay, false);
						Class4.Class6.int_0 = 102;
						return;
					}
					return;
				}
				else
				{
					if (Class4.Class6.int_0 == 102)
					{
						if (flag)
						{
							if (GClass1187.genum113_1 == GEnum113.SelectPlay)
							{
								Class4.Class6.smethod_1();
								return;
							}
						}
						return;
					}
					if (Class4.Class6.int_0 == 100)
					{
						if (flag && Class4.stopwatch_0.Elapsed.TotalSeconds - Class4.Class6.double_0 >= 0.8)
						{
							bool flag4 = false;
							GClass1595.bool_2 = false;
							GClass1595.bool_1 = false;
							GClass1595.bool_0 = flag4;
							if (Environment.GetEnvironmentVariable("OSU_OFFLINE_ACTIVATE_TEST") == "1")
							{
								File.WriteAllText(Path.Combine(Path.Combine(Environment.CurrentDirectory, ".offline-local"), "focus-test.request"), GClass1187.smethod_0().Handle.ToInt64().ToString());
							}
							Class4.Invoke(gclass563_.GetType(), gclass563_, "StartPlay", Array.Empty<object>());
							Class4.Class6.int_0 = 11;
							Class4.Class6.double_0 = Class4.stopwatch_0.Elapsed.TotalSeconds;
							Class4.smethod_13("failure-play-requested", "Real start handler after normal preview/selection callbacks.");
							return;
						}
						return;
					}
					else if (Class4.Class6.int_0 == 11)
					{
						if (Class4.stopwatch_0.Elapsed.TotalSeconds > Class4.Class6.double_3)
						{
							Class4.Class6.double_3 = Class4.stopwatch_0.Elapsed.TotalSeconds + 1.0;
							GClass934 gclass934_ = GClass567.gclass934_0;
							Class4.smethod_12("failureDiagnostics", new Dictionary<string, object>
							{
								{
									"mode",
									GClass1187.genum113_1.ToString()
								},
								{
									"screen",
									gclass563_.GetType().Name
								},
								{
									"paused",
									GClass567.bool_6
								},
								{
									"failed",
									GClass567.bool_0
								},
								{
									"clock",
									GClass1519.int_4
								},
								{
									"miss",
									(gclass934_ == null) ? -1 : ((int)gclass934_.ushort_5)
								},
								{
									"mods",
									(gclass934_ == null) ? "none" : gclass934_.gclass615_0.ToString()
								},
								{
									"windowActive",
									GClass1187.gclass1187_0.method_1()
								}
							});
						}
						if (Class4.stopwatch_0.Elapsed.TotalSeconds - Class4.Class6.double_0 > 40.0)
						{
							throw new InvalidOperationException("Failed-map test did not reach a genuine miss-driven failure in 40 seconds.");
						}
						GClass567 gclass2 = gclass563_ as GClass567;
						if (gclass2 != null && !GClass567.bool_0 && GClass1187.gclass1187_0.method_1())
						{
							if (GClass567.bool_6)
							{
								gclass2.RequestPauseToggle();
								return;
							}
							if (GClass567.bool_23)
							{
								Class4.Invoke(typeof(GClass567), gclass2, "HandleResumeCursorClicked", new object[]
								{
									Class4.Get(typeof(GClass567), gclass2, "_resumeCursor"),
									EventArgs.Empty
								});
								return;
							}
						}
						if (GClass1187.genum113_1 != GEnum113.Play || !(gclass563_ is GClass567) || !GClass567.bool_6)
						{
							return;
						}
						if (!Convert.ToBoolean(Class4.Get(typeof(GClass567), gclass563_, "HasFailed")))
						{
							return;
						}
						if (!GClass1595.smethod_6(GEnum104.F2))
						{
							throw new InvalidOperationException("Failed-play F2 replay save was not handled.");
						}
						Class4.Class6.Next("failed-play-f2-dispatched");
						return;
					}
					else
					{
						if (Class4.Class6.int_0 != 12)
						{
							if (Class4.Class6.int_0 == 13)
							{
								if (Class4.stopwatch_0.Elapsed.TotalSeconds - Class4.Class6.double_0 < 3.0 || !Class4.Class6.smethod_7("failed-replay-popup"))
								{
									return;
								}
								Class4.smethod_13("failed-replay-popup-passed", "Actual missed-note failure, F2 .osr serialization and notification click stayed rendered.");
								if (Environment.GetEnvironmentVariable("OSU_OFFLINE_GL_TEST") == "1")
								{
									Class4.smethod_12("graphicsContextLoss", Class0.Run());
									Class4.smethod_13("graphics-context-loss-passed", "Retained quad/sequential buffers rendered after actual nonshared context loss.");
								}
								GClass1187.gclass1187_0.gclass1484_0.method_0(false);
								Class4.Finish(true, "Screenshot popup clicks, local game folder action, live F5/reentry beatmap imports, skin reload and failed-play F2 replay popup passed.", false);
							}
							return;
						}
						if (Class4.Class6.smethod_2("Replays", "*.osr").Length <= Class4.Class6.int_2)
						{
							return;
						}
						GClass1451 gclass3 = Class4.Class6.smethod_4();
						if (gclass3 == null || gclass3 == Class4.Class6.gclass1451_0 || gclass3.gdelegate130_0 == null || gclass3.list_0.Count == 0)
						{
							return;
						}
						IEnumerable<string> source = Class4.Class6.smethod_2("Replays", "*.osr");
						Func<string, DateTime> keySelector;
						if ((keySelector = Class4.Class6.<>O.<0>__GetLastWriteTimeUtc) == null)
						{
							keySelector = (Class4.Class6.<>O.<0>__GetLastWriteTimeUtc = new Func<string, DateTime>(File.GetLastWriteTimeUtc));
						}
						string text2 = GClass516.smethod_1(Path.GetFullPath(source.OrderByDescending(keySelector).First<string>()));
						Class4.Class6.smethod_3(text2, "Replays");
						if (!gclass3.string_0.Contains(text2))
						{
							throw new InvalidOperationException("Replay notification does not show its persistent game path.");
						}
						Class4.smethod_12("replayNotificationPath", text2);
						Class4.Class6.smethod_6(gclass3);
						Class4.Class6.Next("failed-replay-popup-clicked");
						return;
					}
				}
			}
		}

		// Token: 0x06001FB3 RID: 8115 RVA: 0x000A9DB4 File Offset: 0x000A7FB4
		private static void smethod_1()
		{
			Class4.object_1 = Class4.smethod_4(Path.Combine(Environment.CurrentDirectory, "Songs", "Live Workflow " + Class4.Class6.string_0, "Live Fail.osu"), 24);
			GClass1507.SetCurrentBeatmap((GClass1051)Class4.object_1);
			GClass1507.LoadTrackFor((GClass1051)Class4.object_1);
			GClass942.genum148_0 = GEnum148.None;
			GClass1486.gclass1491_88.method_1(true);
			Class4.Class6.int_2 = Class4.Class6.smethod_2("Replays", "*.osr").Length;
			Class4.Class6.double_0 = Class4.stopwatch_0.Elapsed.TotalSeconds;
			Class4.smethod_13("failure-fixture-selected", "24 real circle misses with HP drain 10 and no assisting mods.");
			Class4.Class6.int_0 = 100;
		}

		// Token: 0x06001FB4 RID: 8116 RVA: 0x000A9E64 File Offset: 0x000A8064
		private static void Next(string string_2)
		{
			Class4.Class6.int_0++;
			Class4.Class6.double_0 = Class4.stopwatch_0.Elapsed.TotalSeconds;
			Class4.smethod_13(string_2, "Local workflow step " + Class4.Class6.int_0.ToString() + ".");
		}

		// Token: 0x06001FB5 RID: 8117 RVA: 0x00019DE0 File Offset: 0x00017FE0
		private static string[] smethod_2(string string_2, string string_3)
		{
			if (!Directory.Exists(string_2))
			{
				return new string[0];
			}
			return Directory.GetFiles(string_2, string_3);
		}

		// Token: 0x06001FB6 RID: 8118 RVA: 0x000A9EB4 File Offset: 0x000A80B4
		private static void smethod_3(string string_2, string string_3)
		{
			string value = Path.Combine(GClass516.VisibleGameRoot, string_3) + Path.DirectorySeparatorChar.ToString();
			if (!string_2.StartsWith(value, StringComparison.OrdinalIgnoreCase) || string_2.StartsWith(Environment.CurrentDirectory + Path.DirectorySeparatorChar.ToString(), StringComparison.OrdinalIgnoreCase))
			{
				throw new InvalidOperationException("Saved-file notification exposes a private run path: " + string_2);
			}
		}

		// Token: 0x06001FB7 RID: 8119 RVA: 0x00019DF8 File Offset: 0x00017FF8
		private static GClass1451 smethod_4()
		{
			return Class4.Get(typeof(GClass1233), null, "lastNotification") as GClass1451;
		}

		// Token: 0x06001FB8 RID: 8120 RVA: 0x000A9F1C File Offset: 0x000A811C
		private static bool smethod_5(string string_2)
		{
			foreach (GClass1051 gclass in GClass1507.list_0)
			{
				if (gclass != null && gclass.method_66() != null && Path.GetFileName(gclass.method_66()) == string_2 && gclass.method_66().Contains(Class4.Class6.string_0))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001FB9 RID: 8121 RVA: 0x000A9FA0 File Offset: 0x000A81A0
		private static void smethod_6(GClass1451 gclass1451_1)
		{
			if (GClass567.bool_7)
			{
				throw new InvalidOperationException("Popup action is still blocked by active gameplay.");
			}
			if (gclass1451_1.gdelegate130_0 == null)
			{
				throw new InvalidOperationException("Notification has no file-reveal action.");
			}
			GEnum103 genum103_ = GClass1328.genum103_0;
			try
			{
				GClass1328.genum103_0 = GEnum103.Pressed;
				Class4.Invoke(typeof(GClass1451), gclass1451_1, "OnClick", new object[]
				{
					gclass1451_1.list_0[0],
					EventArgs.Empty
				});
			}
			finally
			{
				GClass1328.genum103_0 = genum103_;
			}
			Class4.Class6.gclass1451_0 = gclass1451_1;
		}

		// Token: 0x06001FBA RID: 8122 RVA: 0x000AA030 File Offset: 0x000A8230
		private static bool smethod_7(string string_2)
		{
			if (Class4.Class6.string_1 != string_2 || (string_2 == "screenshot-popup" && Class4.Class6.int_3 > 0 && Class4.Class6.double_2 < Class4.Class6.double_0))
			{
				Class4.Class6.string_1 = string_2;
				Class4.Class6.double_2 = Class4.stopwatch_0.Elapsed.TotalSeconds;
				Form form = GClass1187.smethod_0();
				if (form.WindowState == FormWindowState.Minimized)
				{
					form.WindowState = FormWindowState.Normal;
				}
				form.Show();
				form.Activate();
				GClass1187.smethod_80();
				return false;
			}
			if (Class4.stopwatch_0.Elapsed.TotalSeconds - Class4.Class6.double_2 < 0.8)
			{
				return false;
			}
			int[] array = new int[4];
			GL.GetInteger(2978, array);
			int num = array[2];
			int num2 = array[3];
			if (num <= 0 || num2 <= 0 || (long)num * (long)num2 > 20000000L)
			{
				throw new InvalidOperationException("Invalid GL viewport.");
			}
			byte[] array2 = new byte[num * num2 * 4];
			int integer = GL.GetInteger(3074);
			try
			{
				GL.ReadBuffer(1028);
				GL.ReadPixels<byte>(array[0], array[1], num, num2, 6408, 5121, array2);
			}
			finally
			{
				GL.ReadBuffer(integer);
			}
			int num3 = 0;
			for (int i = 0; i < array2.Length; i += 16)
			{
				if (array2[i] > 8 || array2[i + 1] > 8 || array2[i + 2] > 8)
				{
					num3++;
				}
			}
			if (num3 >= 20)
			{
				Class4.Class6.bool_0 = false;
				Class4.smethod_12("lastRenderedAction", string_2);
				Class4.smethod_12("lastNonblackSamples", num3);
				return true;
			}
			if (!Class4.Class6.bool_0)
			{
				Class4.Class6.bool_0 = true;
				Class4.Class6.double_1 = Class4.stopwatch_0.Elapsed.TotalSeconds;
			}
			if (Class4.stopwatch_0.Elapsed.TotalSeconds - Class4.Class6.double_1 > 3.0)
			{
				throw new InvalidOperationException("Persistent black framebuffer after " + string_2);
			}
			return false;
		}

		// Token: 0x04001081 RID: 4225
		private static int int_0;

		// Token: 0x04001082 RID: 4226
		private static double double_0;

		// Token: 0x04001083 RID: 4227
		private static int int_1;

		// Token: 0x04001084 RID: 4228
		private static int int_2;

		// Token: 0x04001085 RID: 4229
		private static GClass1451 gclass1451_0;

		// Token: 0x04001086 RID: 4230
		private static int int_3;

		// Token: 0x04001087 RID: 4231
		private static bool bool_0;

		// Token: 0x04001088 RID: 4232
		private static double double_1;

		// Token: 0x04001089 RID: 4233
		private static string string_0;

		// Token: 0x0400108A RID: 4234
		private static string string_1;

		// Token: 0x0400108B RID: 4235
		private static double double_2;

		// Token: 0x0400108C RID: 4236
		private static double double_3;

		// Token: 0x0400108D RID: 4237
		private static bool bool_1;

		// Token: 0x0400108E RID: 4238
		private static readonly List<string> list_0 = new List<string>();

		// Token: 0x020003EC RID: 1004
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x0400108F RID: 4239
			public static Func<string, DateTime> <0>__GetLastWriteTimeUtc;
		}
	}

	// Token: 0x020003EE RID: 1006
	private sealed class Class113 : GClass1058
	{
		// Token: 0x06001FBF RID: 8127 RVA: 0x000AA238 File Offset: 0x000A8438
		internal Class113(GClass1095 gclass1095_1) : base(gclass1095_1, new GStruct84(100f, 100f), 1000, false, GEnum223.None, GEnum167.Linear, 1, 100.0, new List<GStruct84>
		{
			new GStruct84(100f, 100f),
			new GStruct84(200f, 100f)
		}, null, 0)
		{
			this.gclass1076_0 = new GClass1076(gclass1095_1);
			this.list_9 = new List<int>
			{
				1100,
				1200,
				1300
			};
			this.bool_17 = new bool[3];
		}

		// Token: 0x06001FC0 RID: 8128 RVA: 0x00019E34 File Offset: 0x00018034
		internal override void PlayHitSound()
		{
			this.int_23++;
		}

		// Token: 0x06001FC1 RID: 8129 RVA: 0x00019E44 File Offset: 0x00018044
		internal override void StopHitSounds()
		{
			this.int_24++;
		}

		// Token: 0x04001092 RID: 4242
		internal int int_23;

		// Token: 0x04001093 RID: 4243
		internal int int_24;
	}

	// Token: 0x020003EF RID: 1007
	[CompilerGenerated]
	private static class <>O
	{
		// Token: 0x04001094 RID: 4244
		public static EventHandler <0>__Tick;

		// Token: 0x04001095 RID: 4245
		public static EventHandler <1>__ArmUiTimer;
	}
}
