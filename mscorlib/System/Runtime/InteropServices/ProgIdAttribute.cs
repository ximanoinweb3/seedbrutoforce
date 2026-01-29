using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008F0 RID: 2288
	[AttributeUsage(AttributeTargets.Class, Inherited = false)]
	[ComVisible(true)]
	public sealed class ProgIdAttribute : Attribute
	{
		// Token: 0x06005EDE RID: 24286 RVA: 0x00146C5B File Offset: 0x00144E5B
		public ProgIdAttribute(string progId)
		{
			this._val = progId;
		}

		// Token: 0x170010C1 RID: 4289
		// (get) Token: 0x06005EDF RID: 24287 RVA: 0x00146C6A File Offset: 0x00144E6A
		public string Value
		{
			get
			{
				return this._val;
			}
		}

		// Token: 0x040029B9 RID: 10681
		internal string _val;
	}
}
