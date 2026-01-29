using System;
using System.Reflection;
using System.Security;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200093D RID: 2365
	[Guid("CCBD682C-73A5-4568-B8B0-C7007E11ABA2")]
	[ComVisible(true)]
	public interface IRegistrationServices
	{
		// Token: 0x06006104 RID: 24836
		[SecurityCritical]
		bool RegisterAssembly(Assembly assembly, AssemblyRegistrationFlags flags);

		// Token: 0x06006105 RID: 24837
		[SecurityCritical]
		bool UnregisterAssembly(Assembly assembly);

		// Token: 0x06006106 RID: 24838
		[SecurityCritical]
		Type[] GetRegistrableTypesInAssembly(Assembly assembly);

		// Token: 0x06006107 RID: 24839
		[SecurityCritical]
		string GetProgIdForType(Type type);

		// Token: 0x06006108 RID: 24840
		[SecurityCritical]
		void RegisterTypeForComClients(Type type, ref Guid g);

		// Token: 0x06006109 RID: 24841
		Guid GetManagedCategoryGuid();

		// Token: 0x0600610A RID: 24842
		[SecurityCritical]
		bool TypeRequiresRegistration(Type type);

		// Token: 0x0600610B RID: 24843
		bool TypeRepresentsComType(Type type);
	}
}
