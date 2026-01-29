using System;
using System.Runtime.Serialization;
using System.Security;

namespace System.Runtime.CompilerServices
{
	// Token: 0x020008B7 RID: 2231
	[Serializable]
	public sealed class RuntimeWrappedException : Exception
	{
		// Token: 0x06005CBB RID: 23739 RVA: 0x00144FA2 File Offset: 0x001431A2
		private RuntimeWrappedException(object thrownObject) : base(Environment.GetResourceString("RuntimeWrappedException"))
		{
			base.SetErrorCode(-2146233026);
			this.m_wrappedException = thrownObject;
		}

		// Token: 0x1700100A RID: 4106
		// (get) Token: 0x06005CBC RID: 23740 RVA: 0x00144FC6 File Offset: 0x001431C6
		public object WrappedException
		{
			get
			{
				return this.m_wrappedException;
			}
		}

		// Token: 0x06005CBD RID: 23741 RVA: 0x00144FCE File Offset: 0x001431CE
		[SecurityCritical]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			base.GetObjectData(info, context);
			info.AddValue("WrappedException", this.m_wrappedException, typeof(object));
		}

		// Token: 0x06005CBE RID: 23742 RVA: 0x00145001 File Offset: 0x00143201
		internal RuntimeWrappedException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
			this.m_wrappedException = info.GetValue("WrappedException", typeof(object));
		}

		// Token: 0x04002982 RID: 10626
		private object m_wrappedException;
	}
}
