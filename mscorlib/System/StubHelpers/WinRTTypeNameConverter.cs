using System;
using System.Runtime.CompilerServices;

namespace System.StubHelpers
{
	// Token: 0x02000578 RID: 1400
	internal static class WinRTTypeNameConverter
	{
		// Token: 0x060041FB RID: 16891
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern string ConvertToWinRTTypeName(Type managedType, out bool isPrimitive);

		// Token: 0x060041FC RID: 16892
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern Type GetTypeFromWinRTTypeName(string typeName, out bool isPrimitive);
	}
}
