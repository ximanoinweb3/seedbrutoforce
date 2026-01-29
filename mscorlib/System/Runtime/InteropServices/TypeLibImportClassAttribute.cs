using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008EC RID: 2284
	[AttributeUsage(AttributeTargets.Interface, Inherited = false)]
	[ComVisible(true)]
	public sealed class TypeLibImportClassAttribute : Attribute
	{
		// Token: 0x06005ED8 RID: 24280 RVA: 0x00146C18 File Offset: 0x00144E18
		public TypeLibImportClassAttribute(Type importClass)
		{
			this._importClassName = importClass.ToString();
		}

		// Token: 0x170010BF RID: 4287
		// (get) Token: 0x06005ED9 RID: 24281 RVA: 0x00146C2C File Offset: 0x00144E2C
		public string Value
		{
			get
			{
				return this._importClassName;
			}
		}

		// Token: 0x040029B7 RID: 10679
		internal string _importClassName;
	}
}
