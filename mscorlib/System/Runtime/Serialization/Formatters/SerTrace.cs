using System;
using System.Diagnostics;

namespace System.Runtime.Serialization.Formatters
{
	// Token: 0x02000737 RID: 1847
	internal static class SerTrace
	{
		// Token: 0x060051EA RID: 20970 RVA: 0x0011F1EE File Offset: 0x0011D3EE
		[Conditional("_LOGGING")]
		internal static void InfoLog(params object[] messages)
		{
		}

		// Token: 0x060051EB RID: 20971 RVA: 0x0011F1F0 File Offset: 0x0011D3F0
		[Conditional("SER_LOGGING")]
		internal static void Log(params object[] messages)
		{
			if (!(messages[0] is string))
			{
				messages[0] = messages[0].GetType().Name + " ";
				return;
			}
			int num = 0;
			object obj = messages[0];
			messages[num] = ((obj != null) ? obj.ToString() : null) + " ";
		}
	}
}
