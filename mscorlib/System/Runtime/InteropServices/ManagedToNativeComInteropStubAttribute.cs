using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000914 RID: 2324
	[AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
	[ComVisible(false)]
	public sealed class ManagedToNativeComInteropStubAttribute : Attribute
	{
		// Token: 0x06005F39 RID: 24377 RVA: 0x00147503 File Offset: 0x00145703
		public ManagedToNativeComInteropStubAttribute(Type classType, string methodName)
		{
			this._classType = classType;
			this._methodName = methodName;
		}

		// Token: 0x170010DD RID: 4317
		// (get) Token: 0x06005F3A RID: 24378 RVA: 0x00147519 File Offset: 0x00145719
		public Type ClassType
		{
			get
			{
				return this._classType;
			}
		}

		// Token: 0x170010DE RID: 4318
		// (get) Token: 0x06005F3B RID: 24379 RVA: 0x00147521 File Offset: 0x00145721
		public string MethodName
		{
			get
			{
				return this._methodName;
			}
		}

		// Token: 0x04002A76 RID: 10870
		internal Type _classType;

		// Token: 0x04002A77 RID: 10871
		internal string _methodName;
	}
}
