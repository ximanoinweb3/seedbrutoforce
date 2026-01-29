using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;

namespace System
{
	// Token: 0x02000119 RID: 281
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public class ObjectDisposedException : InvalidOperationException
	{
		// Token: 0x060010B2 RID: 4274 RVA: 0x0003269B File Offset: 0x0003089B
		private ObjectDisposedException() : this(null, Environment.GetResourceString("ObjectDisposed_Generic"))
		{
		}

		// Token: 0x060010B3 RID: 4275 RVA: 0x000326AE File Offset: 0x000308AE
		[__DynamicallyInvokable]
		public ObjectDisposedException(string objectName) : this(objectName, Environment.GetResourceString("ObjectDisposed_Generic"))
		{
		}

		// Token: 0x060010B4 RID: 4276 RVA: 0x000326C1 File Offset: 0x000308C1
		[__DynamicallyInvokable]
		public ObjectDisposedException(string objectName, string message) : base(message)
		{
			base.SetErrorCode(-2146232798);
			this.objectName = objectName;
		}

		// Token: 0x060010B5 RID: 4277 RVA: 0x000326DC File Offset: 0x000308DC
		[__DynamicallyInvokable]
		public ObjectDisposedException(string message, Exception innerException) : base(message, innerException)
		{
			base.SetErrorCode(-2146232798);
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x060010B6 RID: 4278 RVA: 0x000326F4 File Offset: 0x000308F4
		[__DynamicallyInvokable]
		public override string Message
		{
			[__DynamicallyInvokable]
			get
			{
				string text = this.ObjectName;
				if (text == null || text.Length == 0)
				{
					return base.Message;
				}
				string resourceString = Environment.GetResourceString("ObjectDisposed_ObjectName_Name", new object[]
				{
					text
				});
				return base.Message + Environment.NewLine + resourceString;
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x060010B7 RID: 4279 RVA: 0x00032740 File Offset: 0x00030940
		[__DynamicallyInvokable]
		public string ObjectName
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.objectName == null && !CompatibilitySwitches.IsAppEarlierThanWindowsPhone8)
				{
					return string.Empty;
				}
				return this.objectName;
			}
		}

		// Token: 0x060010B8 RID: 4280 RVA: 0x0003275D File Offset: 0x0003095D
		protected ObjectDisposedException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
			this.objectName = info.GetString("ObjectName");
		}

		// Token: 0x060010B9 RID: 4281 RVA: 0x00032778 File Offset: 0x00030978
		[SecurityCritical]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			info.AddValue("ObjectName", this.ObjectName, typeof(string));
		}

		// Token: 0x040005CC RID: 1484
		private string objectName;
	}
}
