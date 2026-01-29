using System;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009D1 RID: 2513
	internal class IStringableHelper
	{
		// Token: 0x060063C9 RID: 25545 RVA: 0x00153234 File Offset: 0x00151434
		internal static string ToString(object obj)
		{
			IStringable stringable = obj as IStringable;
			if (stringable != null)
			{
				return stringable.ToString();
			}
			return obj.ToString();
		}
	}
}
