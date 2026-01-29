using System;
using System.Reflection;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000777 RID: 1911
	internal sealed class SerObjectInfoCache
	{
		// Token: 0x060053C2 RID: 21442 RVA: 0x0012953A File Offset: 0x0012773A
		internal SerObjectInfoCache(string typeName, string assemblyName, bool hasTypeForwardedFrom)
		{
			this.fullTypeName = typeName;
			this.assemblyString = assemblyName;
			this.hasTypeForwardedFrom = hasTypeForwardedFrom;
		}

		// Token: 0x060053C3 RID: 21443 RVA: 0x00129558 File Offset: 0x00127758
		internal SerObjectInfoCache(Type type)
		{
			TypeInformation typeInformation = BinaryFormatter.GetTypeInformation(type);
			this.fullTypeName = typeInformation.FullTypeName;
			this.assemblyString = typeInformation.AssemblyString;
			this.hasTypeForwardedFrom = typeInformation.HasTypeForwardedFrom;
		}

		// Token: 0x0400264D RID: 9805
		internal string fullTypeName;

		// Token: 0x0400264E RID: 9806
		internal string assemblyString;

		// Token: 0x0400264F RID: 9807
		internal bool hasTypeForwardedFrom;

		// Token: 0x04002650 RID: 9808
		internal MemberInfo[] memberInfos;

		// Token: 0x04002651 RID: 9809
		internal string[] memberNames;

		// Token: 0x04002652 RID: 9810
		internal Type[] memberTypes;
	}
}
