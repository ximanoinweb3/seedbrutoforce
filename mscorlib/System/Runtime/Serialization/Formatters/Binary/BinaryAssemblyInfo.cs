using System;
using System.Reflection;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000754 RID: 1876
	internal sealed class BinaryAssemblyInfo
	{
		// Token: 0x0600529A RID: 21146 RVA: 0x00122373 File Offset: 0x00120573
		internal BinaryAssemblyInfo(string assemblyString)
		{
			this.assemblyString = assemblyString;
		}

		// Token: 0x0600529B RID: 21147 RVA: 0x00122382 File Offset: 0x00120582
		internal BinaryAssemblyInfo(string assemblyString, Assembly assembly)
		{
			this.assemblyString = assemblyString;
			this.assembly = assembly;
		}

		// Token: 0x0600529C RID: 21148 RVA: 0x00122398 File Offset: 0x00120598
		internal Assembly GetAssembly()
		{
			if (this.assembly == null)
			{
				this.assembly = FormatterServices.LoadAssemblyFromStringNoThrow(this.assemblyString);
				if (this.assembly == null)
				{
					throw new SerializationException(Environment.GetResourceString("Serialization_AssemblyNotFound", new object[]
					{
						this.assemblyString
					}));
				}
			}
			return this.assembly;
		}

		// Token: 0x040024FD RID: 9469
		internal string assemblyString;

		// Token: 0x040024FE RID: 9470
		private Assembly assembly;
	}
}
