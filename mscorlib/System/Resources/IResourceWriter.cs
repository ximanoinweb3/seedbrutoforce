using System;
using System.Runtime.InteropServices;

namespace System.Resources
{
	// Token: 0x02000362 RID: 866
	[ComVisible(true)]
	public interface IResourceWriter : IDisposable
	{
		// Token: 0x06002BC8 RID: 11208
		void AddResource(string name, string value);

		// Token: 0x06002BC9 RID: 11209
		void AddResource(string name, object value);

		// Token: 0x06002BCA RID: 11210
		void AddResource(string name, byte[] value);

		// Token: 0x06002BCB RID: 11211
		void Close();

		// Token: 0x06002BCC RID: 11212
		void Generate();
	}
}
