using System;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009DE RID: 2526
	[Guid("7C925755-3E48-42B4-8677-76372267033F")]
	[ComImport]
	internal interface ICustomPropertyProvider
	{
		// Token: 0x06006457 RID: 25687
		ICustomProperty GetCustomProperty(string name);

		// Token: 0x06006458 RID: 25688
		ICustomProperty GetIndexedProperty(string name, Type indexParameterType);

		// Token: 0x06006459 RID: 25689
		string GetStringRepresentation();

		// Token: 0x17001158 RID: 4440
		// (get) Token: 0x0600645A RID: 25690
		Type Type { get; }
	}
}
