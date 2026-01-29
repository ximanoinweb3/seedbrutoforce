using System;
using System.Resources;
using Microsoft.Reflection;

namespace System.Diagnostics.Tracing.Internal
{
	// Token: 0x0200045C RID: 1116
	internal static class Environment
	{
		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x06003641 RID: 13889 RVA: 0x000D09FC File Offset: 0x000CEBFC
		public static int TickCount
		{
			get
			{
				return Environment.TickCount;
			}
		}

		// Token: 0x06003642 RID: 13890 RVA: 0x000D0A04 File Offset: 0x000CEC04
		public static string GetResourceString(string key, params object[] args)
		{
			string @string = Environment.rm.GetString(key);
			if (@string != null)
			{
				return string.Format(@string, args);
			}
			string text = string.Empty;
			foreach (object obj in args)
			{
				if (text != string.Empty)
				{
					text += ", ";
				}
				text += obj.ToString();
			}
			return key + " (" + text + ")";
		}

		// Token: 0x06003643 RID: 13891 RVA: 0x000D0A7B File Offset: 0x000CEC7B
		public static string GetRuntimeResourceString(string key, params object[] args)
		{
			return Environment.GetResourceString(key, args);
		}

		// Token: 0x040017F7 RID: 6135
		public static readonly string NewLine = Environment.NewLine;

		// Token: 0x040017F8 RID: 6136
		private static ResourceManager rm = new ResourceManager("Microsoft.Diagnostics.Tracing.Messages", typeof(Environment).Assembly());
	}
}
