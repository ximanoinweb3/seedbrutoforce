using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000952 RID: 2386
	[Obsolete("Use System.Runtime.InteropServices.ComTypes.IEnumerator instead. http://go.microsoft.com/fwlink/?linkid=14202", false)]
	[Guid("496B0ABF-CDEE-11d3-88E8-00902754C43A")]
	internal interface UCOMIEnumerator
	{
		// Token: 0x06006160 RID: 24928
		bool MoveNext();

		// Token: 0x170010FF RID: 4351
		// (get) Token: 0x06006161 RID: 24929
		object Current { get; }

		// Token: 0x06006162 RID: 24930
		void Reset();
	}
}
