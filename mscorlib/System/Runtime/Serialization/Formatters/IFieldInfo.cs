using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Serialization.Formatters
{
	// Token: 0x02000734 RID: 1844
	[ComVisible(true)]
	public interface IFieldInfo
	{
		// Token: 0x17000DA7 RID: 3495
		// (get) Token: 0x060051DC RID: 20956
		// (set) Token: 0x060051DD RID: 20957
		string[] FieldNames { [SecurityCritical] get; [SecurityCritical] set; }

		// Token: 0x17000DA8 RID: 3496
		// (get) Token: 0x060051DE RID: 20958
		// (set) Token: 0x060051DF RID: 20959
		Type[] FieldTypes { [SecurityCritical] get; [SecurityCritical] set; }
	}
}
