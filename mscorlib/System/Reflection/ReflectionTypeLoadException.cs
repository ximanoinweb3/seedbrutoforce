using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;

namespace System.Reflection
{
	// Token: 0x020005F1 RID: 1521
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public sealed class ReflectionTypeLoadException : SystemException, ISerializable
	{
		// Token: 0x06004779 RID: 18297 RVA: 0x00102A77 File Offset: 0x00100C77
		private ReflectionTypeLoadException() : base(Environment.GetResourceString("ReflectionTypeLoad_LoadFailed"))
		{
			base.SetErrorCode(-2146232830);
		}

		// Token: 0x0600477A RID: 18298 RVA: 0x00102A94 File Offset: 0x00100C94
		private ReflectionTypeLoadException(string message) : base(message)
		{
			base.SetErrorCode(-2146232830);
		}

		// Token: 0x0600477B RID: 18299 RVA: 0x00102AA8 File Offset: 0x00100CA8
		[__DynamicallyInvokable]
		public ReflectionTypeLoadException(Type[] classes, Exception[] exceptions) : base(null)
		{
			this._classes = classes;
			this._exceptions = exceptions;
			base.SetErrorCode(-2146232830);
		}

		// Token: 0x0600477C RID: 18300 RVA: 0x00102ACA File Offset: 0x00100CCA
		[__DynamicallyInvokable]
		public ReflectionTypeLoadException(Type[] classes, Exception[] exceptions, string message) : base(message)
		{
			this._classes = classes;
			this._exceptions = exceptions;
			base.SetErrorCode(-2146232830);
		}

		// Token: 0x0600477D RID: 18301 RVA: 0x00102AEC File Offset: 0x00100CEC
		internal ReflectionTypeLoadException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
			this._classes = (Type[])info.GetValue("Types", typeof(Type[]));
			this._exceptions = (Exception[])info.GetValue("Exceptions", typeof(Exception[]));
		}

		// Token: 0x17000B3C RID: 2876
		// (get) Token: 0x0600477E RID: 18302 RVA: 0x00102B41 File Offset: 0x00100D41
		[__DynamicallyInvokable]
		public Type[] Types
		{
			[__DynamicallyInvokable]
			get
			{
				return this._classes;
			}
		}

		// Token: 0x17000B3D RID: 2877
		// (get) Token: 0x0600477F RID: 18303 RVA: 0x00102B49 File Offset: 0x00100D49
		[__DynamicallyInvokable]
		public Exception[] LoaderExceptions
		{
			[__DynamicallyInvokable]
			get
			{
				return this._exceptions;
			}
		}

		// Token: 0x06004780 RID: 18304 RVA: 0x00102B54 File Offset: 0x00100D54
		[SecurityCritical]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			base.GetObjectData(info, context);
			info.AddValue("Types", this._classes, typeof(Type[]));
			info.AddValue("Exceptions", this._exceptions, typeof(Exception[]));
		}

		// Token: 0x04001D5C RID: 7516
		private Type[] _classes;

		// Token: 0x04001D5D RID: 7517
		private Exception[] _exceptions;
	}
}
