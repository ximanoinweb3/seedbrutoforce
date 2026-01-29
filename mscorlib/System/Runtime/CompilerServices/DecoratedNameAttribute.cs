using System;
using System.Runtime.InteropServices;

namespace System.Runtime.CompilerServices
{
	// Token: 0x020008B2 RID: 2226
	[AttributeUsage(AttributeTargets.All)]
	[ComVisible(false)]
	internal sealed class DecoratedNameAttribute : Attribute
	{
		// Token: 0x06005CAE RID: 23726 RVA: 0x00144ED3 File Offset: 0x001430D3
		public DecoratedNameAttribute(string decoratedName)
		{
		}
	}
}
