using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;

namespace System
{
	// Token: 0x0200014F RID: 335
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public class TypeLoadException : SystemException, ISerializable
	{
		// Token: 0x060014D6 RID: 5334 RVA: 0x0003DC4D File Offset: 0x0003BE4D
		[__DynamicallyInvokable]
		public TypeLoadException() : base(Environment.GetResourceString("Arg_TypeLoadException"))
		{
			base.SetErrorCode(-2146233054);
		}

		// Token: 0x060014D7 RID: 5335 RVA: 0x0003DC6A File Offset: 0x0003BE6A
		[__DynamicallyInvokable]
		public TypeLoadException(string message) : base(message)
		{
			base.SetErrorCode(-2146233054);
		}

		// Token: 0x060014D8 RID: 5336 RVA: 0x0003DC7E File Offset: 0x0003BE7E
		[__DynamicallyInvokable]
		public TypeLoadException(string message, Exception inner) : base(message, inner)
		{
			base.SetErrorCode(-2146233054);
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x060014D9 RID: 5337 RVA: 0x0003DC93 File Offset: 0x0003BE93
		[__DynamicallyInvokable]
		public override string Message
		{
			[SecuritySafeCritical]
			[__DynamicallyInvokable]
			get
			{
				this.SetMessageField();
				return this._message;
			}
		}

		// Token: 0x060014DA RID: 5338 RVA: 0x0003DCA4 File Offset: 0x0003BEA4
		[SecurityCritical]
		private void SetMessageField()
		{
			if (this._message == null)
			{
				if (this.ClassName == null && this.ResourceId == 0)
				{
					this._message = Environment.GetResourceString("Arg_TypeLoadException");
					return;
				}
				if (this.AssemblyName == null)
				{
					this.AssemblyName = Environment.GetResourceString("IO_UnknownFileName");
				}
				if (this.ClassName == null)
				{
					this.ClassName = Environment.GetResourceString("IO_UnknownFileName");
				}
				string format = null;
				TypeLoadException.GetTypeLoadExceptionMessage(this.ResourceId, JitHelpers.GetStringHandleOnStack(ref format));
				this._message = string.Format(CultureInfo.CurrentCulture, format, this.ClassName, this.AssemblyName, this.MessageArg);
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x060014DB RID: 5339 RVA: 0x0003DD44 File Offset: 0x0003BF44
		[__DynamicallyInvokable]
		public string TypeName
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.ClassName == null)
				{
					return string.Empty;
				}
				return this.ClassName;
			}
		}

		// Token: 0x060014DC RID: 5340 RVA: 0x0003DD5A File Offset: 0x0003BF5A
		[SecurityCritical]
		private TypeLoadException(string className, string assemblyName, string messageArg, int resourceId) : base(null)
		{
			base.SetErrorCode(-2146233054);
			this.ClassName = className;
			this.AssemblyName = assemblyName;
			this.MessageArg = messageArg;
			this.ResourceId = resourceId;
			this.SetMessageField();
		}

		// Token: 0x060014DD RID: 5341 RVA: 0x0003DD94 File Offset: 0x0003BF94
		protected TypeLoadException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.ClassName = info.GetString("TypeLoadClassName");
			this.AssemblyName = info.GetString("TypeLoadAssemblyName");
			this.MessageArg = info.GetString("TypeLoadMessageArg");
			this.ResourceId = info.GetInt32("TypeLoadResourceID");
		}

		// Token: 0x060014DE RID: 5342
		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		[DllImport("QCall", CharSet = CharSet.Unicode)]
		private static extern void GetTypeLoadExceptionMessage(int resourceId, StringHandleOnStack retString);

		// Token: 0x060014DF RID: 5343 RVA: 0x0003DDFC File Offset: 0x0003BFFC
		[SecurityCritical]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			base.GetObjectData(info, context);
			info.AddValue("TypeLoadClassName", this.ClassName, typeof(string));
			info.AddValue("TypeLoadAssemblyName", this.AssemblyName, typeof(string));
			info.AddValue("TypeLoadMessageArg", this.MessageArg, typeof(string));
			info.AddValue("TypeLoadResourceID", this.ResourceId);
		}

		// Token: 0x040006ED RID: 1773
		private string ClassName;

		// Token: 0x040006EE RID: 1774
		private string AssemblyName;

		// Token: 0x040006EF RID: 1775
		private string MessageArg;

		// Token: 0x040006F0 RID: 1776
		internal int ResourceId;
	}
}
