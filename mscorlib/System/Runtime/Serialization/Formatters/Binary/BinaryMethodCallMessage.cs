using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
using System.Security;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000779 RID: 1913
	[Serializable]
	internal sealed class BinaryMethodCallMessage
	{
		// Token: 0x060053C8 RID: 21448 RVA: 0x001295CC File Offset: 0x001277CC
		[SecurityCritical]
		internal BinaryMethodCallMessage(string uri, string methodName, string typeName, Type[] instArgs, object[] args, object methodSignature, LogicalCallContext callContext, object[] properties)
		{
			this._methodName = methodName;
			this._typeName = typeName;
			if (args == null)
			{
				args = new object[0];
			}
			this._inargs = args;
			this._args = args;
			this._instArgs = instArgs;
			this._methodSignature = methodSignature;
			if (callContext == null)
			{
				this._logicalCallContext = new LogicalCallContext();
			}
			else
			{
				this._logicalCallContext = callContext;
			}
			this._properties = properties;
		}

		// Token: 0x17000DCC RID: 3532
		// (get) Token: 0x060053C9 RID: 21449 RVA: 0x0012963A File Offset: 0x0012783A
		public string MethodName
		{
			get
			{
				return this._methodName;
			}
		}

		// Token: 0x17000DCD RID: 3533
		// (get) Token: 0x060053CA RID: 21450 RVA: 0x00129642 File Offset: 0x00127842
		public string TypeName
		{
			get
			{
				return this._typeName;
			}
		}

		// Token: 0x17000DCE RID: 3534
		// (get) Token: 0x060053CB RID: 21451 RVA: 0x0012964A File Offset: 0x0012784A
		public Type[] InstantiationArgs
		{
			get
			{
				return this._instArgs;
			}
		}

		// Token: 0x17000DCF RID: 3535
		// (get) Token: 0x060053CC RID: 21452 RVA: 0x00129652 File Offset: 0x00127852
		public object MethodSignature
		{
			get
			{
				return this._methodSignature;
			}
		}

		// Token: 0x17000DD0 RID: 3536
		// (get) Token: 0x060053CD RID: 21453 RVA: 0x0012965A File Offset: 0x0012785A
		public object[] Args
		{
			get
			{
				return this._args;
			}
		}

		// Token: 0x17000DD1 RID: 3537
		// (get) Token: 0x060053CE RID: 21454 RVA: 0x00129662 File Offset: 0x00127862
		public LogicalCallContext LogicalCallContext
		{
			[SecurityCritical]
			get
			{
				return this._logicalCallContext;
			}
		}

		// Token: 0x17000DD2 RID: 3538
		// (get) Token: 0x060053CF RID: 21455 RVA: 0x0012966A File Offset: 0x0012786A
		public bool HasProperties
		{
			get
			{
				return this._properties != null;
			}
		}

		// Token: 0x060053D0 RID: 21456 RVA: 0x00129678 File Offset: 0x00127878
		internal void PopulateMessageProperties(IDictionary dict)
		{
			foreach (DictionaryEntry dictionaryEntry in this._properties)
			{
				dict[dictionaryEntry.Key] = dictionaryEntry.Value;
			}
		}

		// Token: 0x04002656 RID: 9814
		private object[] _inargs;

		// Token: 0x04002657 RID: 9815
		private string _methodName;

		// Token: 0x04002658 RID: 9816
		private string _typeName;

		// Token: 0x04002659 RID: 9817
		private object _methodSignature;

		// Token: 0x0400265A RID: 9818
		private Type[] _instArgs;

		// Token: 0x0400265B RID: 9819
		private object[] _args;

		// Token: 0x0400265C RID: 9820
		[SecurityCritical]
		private LogicalCallContext _logicalCallContext;

		// Token: 0x0400265D RID: 9821
		private object[] _properties;
	}
}
