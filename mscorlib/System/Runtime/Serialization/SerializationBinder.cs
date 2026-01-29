using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Serialization
{
	// Token: 0x02000711 RID: 1809
	[ComVisible(true)]
	[Serializable]
	public abstract class SerializationBinder
	{
		// Token: 0x060050A8 RID: 20648 RVA: 0x0011B377 File Offset: 0x00119577
		public virtual void BindToName(Type serializedType, out string assemblyName, out string typeName)
		{
			assemblyName = null;
			typeName = null;
		}

		// Token: 0x060050A9 RID: 20649
		public abstract Type BindToType(string assemblyName, string typeName);
	}
}
