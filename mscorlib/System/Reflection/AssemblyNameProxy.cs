using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x0200059B RID: 1435
	[ComVisible(true)]
	public class AssemblyNameProxy : MarshalByRefObject
	{
		// Token: 0x0600438A RID: 17290 RVA: 0x000F8352 File Offset: 0x000F6552
		public AssemblyName GetAssemblyName(string assemblyFile)
		{
			return AssemblyName.GetAssemblyName(assemblyFile);
		}
	}
}
