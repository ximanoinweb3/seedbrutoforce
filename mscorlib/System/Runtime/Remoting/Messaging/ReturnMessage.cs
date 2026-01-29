using System;
using System.Collections;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Metadata;
using System.Security;
using System.Security.Permissions;
using System.Threading;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x0200083B RID: 2107
	[SecurityCritical]
	[ComVisible(true)]
	[SecurityPermission(SecurityAction.InheritanceDemand, Flags = SecurityPermissionFlag.Infrastructure)]
	public class ReturnMessage : IMethodReturnMessage, IMethodMessage, IMessage
	{
		// Token: 0x06005A21 RID: 23073 RVA: 0x0013B4A4 File Offset: 0x001396A4
		[SecurityCritical]
		public ReturnMessage(object ret, object[] outArgs, int outArgsCount, LogicalCallContext callCtx, IMethodCallMessage mcm)
		{
			this._ret = ret;
			this._outArgs = outArgs;
			this._outArgsCount = outArgsCount;
			if (callCtx != null)
			{
				this._callContext = callCtx;
			}
			else
			{
				this._callContext = Thread.CurrentThread.GetMutableExecutionContext().LogicalCallContext;
			}
			if (mcm != null)
			{
				this._URI = mcm.Uri;
				this._methodName = mcm.MethodName;
				this._methodSignature = null;
				this._typeName = mcm.TypeName;
				this._hasVarArgs = mcm.HasVarArgs;
				this._methodBase = mcm.MethodBase;
			}
		}

		// Token: 0x06005A22 RID: 23074 RVA: 0x0013B53C File Offset: 0x0013973C
		[SecurityCritical]
		public ReturnMessage(Exception e, IMethodCallMessage mcm)
		{
			this._e = (ReturnMessage.IsCustomErrorEnabled() ? new RemotingException(Environment.GetResourceString("Remoting_InternalError")) : e);
			this._callContext = Thread.CurrentThread.GetMutableExecutionContext().LogicalCallContext;
			if (mcm != null)
			{
				this._URI = mcm.Uri;
				this._methodName = mcm.MethodName;
				this._methodSignature = null;
				this._typeName = mcm.TypeName;
				this._hasVarArgs = mcm.HasVarArgs;
				this._methodBase = mcm.MethodBase;
			}
		}

		// Token: 0x17000F5D RID: 3933
		// (get) Token: 0x06005A23 RID: 23075 RVA: 0x0013B5C9 File Offset: 0x001397C9
		// (set) Token: 0x06005A24 RID: 23076 RVA: 0x0013B5D1 File Offset: 0x001397D1
		public string Uri
		{
			[SecurityCritical]
			get
			{
				return this._URI;
			}
			set
			{
				this._URI = value;
			}
		}

		// Token: 0x17000F5E RID: 3934
		// (get) Token: 0x06005A25 RID: 23077 RVA: 0x0013B5DA File Offset: 0x001397DA
		public string MethodName
		{
			[SecurityCritical]
			get
			{
				return this._methodName;
			}
		}

		// Token: 0x17000F5F RID: 3935
		// (get) Token: 0x06005A26 RID: 23078 RVA: 0x0013B5E2 File Offset: 0x001397E2
		public string TypeName
		{
			[SecurityCritical]
			get
			{
				return this._typeName;
			}
		}

		// Token: 0x17000F60 RID: 3936
		// (get) Token: 0x06005A27 RID: 23079 RVA: 0x0013B5EA File Offset: 0x001397EA
		public object MethodSignature
		{
			[SecurityCritical]
			get
			{
				if (this._methodSignature == null && this._methodBase != null)
				{
					this._methodSignature = Message.GenerateMethodSignature(this._methodBase);
				}
				return this._methodSignature;
			}
		}

		// Token: 0x17000F61 RID: 3937
		// (get) Token: 0x06005A28 RID: 23080 RVA: 0x0013B619 File Offset: 0x00139819
		public MethodBase MethodBase
		{
			[SecurityCritical]
			get
			{
				return this._methodBase;
			}
		}

		// Token: 0x17000F62 RID: 3938
		// (get) Token: 0x06005A29 RID: 23081 RVA: 0x0013B621 File Offset: 0x00139821
		public bool HasVarArgs
		{
			[SecurityCritical]
			get
			{
				return this._hasVarArgs;
			}
		}

		// Token: 0x17000F63 RID: 3939
		// (get) Token: 0x06005A2A RID: 23082 RVA: 0x0013B629 File Offset: 0x00139829
		public int ArgCount
		{
			[SecurityCritical]
			get
			{
				if (this._outArgs == null)
				{
					return this._outArgsCount;
				}
				return this._outArgs.Length;
			}
		}

		// Token: 0x06005A2B RID: 23083 RVA: 0x0013B644 File Offset: 0x00139844
		[SecurityCritical]
		public object GetArg(int argNum)
		{
			if (this._outArgs == null)
			{
				if (argNum < 0 || argNum >= this._outArgsCount)
				{
					throw new ArgumentOutOfRangeException("argNum");
				}
				return null;
			}
			else
			{
				if (argNum < 0 || argNum >= this._outArgs.Length)
				{
					throw new ArgumentOutOfRangeException("argNum");
				}
				return this._outArgs[argNum];
			}
		}

		// Token: 0x06005A2C RID: 23084 RVA: 0x0013B698 File Offset: 0x00139898
		[SecurityCritical]
		public string GetArgName(int index)
		{
			if (this._outArgs == null)
			{
				if (index < 0 || index >= this._outArgsCount)
				{
					throw new ArgumentOutOfRangeException("index");
				}
			}
			else if (index < 0 || index >= this._outArgs.Length)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (this._methodBase != null)
			{
				RemotingMethodCachedData reflectionCachedData = InternalRemotingServices.GetReflectionCachedData(this._methodBase);
				return reflectionCachedData.Parameters[index].Name;
			}
			return "__param" + index.ToString();
		}

		// Token: 0x17000F64 RID: 3940
		// (get) Token: 0x06005A2D RID: 23085 RVA: 0x0013B718 File Offset: 0x00139918
		public object[] Args
		{
			[SecurityCritical]
			get
			{
				if (this._outArgs == null)
				{
					return new object[this._outArgsCount];
				}
				return this._outArgs;
			}
		}

		// Token: 0x17000F65 RID: 3941
		// (get) Token: 0x06005A2E RID: 23086 RVA: 0x0013B734 File Offset: 0x00139934
		public int OutArgCount
		{
			[SecurityCritical]
			get
			{
				if (this._argMapper == null)
				{
					this._argMapper = new ArgMapper(this, true);
				}
				return this._argMapper.ArgCount;
			}
		}

		// Token: 0x06005A2F RID: 23087 RVA: 0x0013B756 File Offset: 0x00139956
		[SecurityCritical]
		public object GetOutArg(int argNum)
		{
			if (this._argMapper == null)
			{
				this._argMapper = new ArgMapper(this, true);
			}
			return this._argMapper.GetArg(argNum);
		}

		// Token: 0x06005A30 RID: 23088 RVA: 0x0013B779 File Offset: 0x00139979
		[SecurityCritical]
		public string GetOutArgName(int index)
		{
			if (this._argMapper == null)
			{
				this._argMapper = new ArgMapper(this, true);
			}
			return this._argMapper.GetArgName(index);
		}

		// Token: 0x17000F66 RID: 3942
		// (get) Token: 0x06005A31 RID: 23089 RVA: 0x0013B79C File Offset: 0x0013999C
		public object[] OutArgs
		{
			[SecurityCritical]
			get
			{
				if (this._argMapper == null)
				{
					this._argMapper = new ArgMapper(this, true);
				}
				return this._argMapper.Args;
			}
		}

		// Token: 0x17000F67 RID: 3943
		// (get) Token: 0x06005A32 RID: 23090 RVA: 0x0013B7BE File Offset: 0x001399BE
		public Exception Exception
		{
			[SecurityCritical]
			get
			{
				return this._e;
			}
		}

		// Token: 0x17000F68 RID: 3944
		// (get) Token: 0x06005A33 RID: 23091 RVA: 0x0013B7C6 File Offset: 0x001399C6
		public virtual object ReturnValue
		{
			[SecurityCritical]
			get
			{
				return this._ret;
			}
		}

		// Token: 0x17000F69 RID: 3945
		// (get) Token: 0x06005A34 RID: 23092 RVA: 0x0013B7CE File Offset: 0x001399CE
		public virtual IDictionary Properties
		{
			[SecurityCritical]
			get
			{
				if (this._properties == null)
				{
					this._properties = new MRMDictionary(this, null);
				}
				return (MRMDictionary)this._properties;
			}
		}

		// Token: 0x17000F6A RID: 3946
		// (get) Token: 0x06005A35 RID: 23093 RVA: 0x0013B7F0 File Offset: 0x001399F0
		public LogicalCallContext LogicalCallContext
		{
			[SecurityCritical]
			get
			{
				return this.GetLogicalCallContext();
			}
		}

		// Token: 0x06005A36 RID: 23094 RVA: 0x0013B7F8 File Offset: 0x001399F8
		[SecurityCritical]
		internal LogicalCallContext GetLogicalCallContext()
		{
			if (this._callContext == null)
			{
				this._callContext = new LogicalCallContext();
			}
			return this._callContext;
		}

		// Token: 0x06005A37 RID: 23095 RVA: 0x0013B814 File Offset: 0x00139A14
		internal LogicalCallContext SetLogicalCallContext(LogicalCallContext ctx)
		{
			LogicalCallContext callContext = this._callContext;
			this._callContext = ctx;
			return callContext;
		}

		// Token: 0x06005A38 RID: 23096 RVA: 0x0013B830 File Offset: 0x00139A30
		internal bool HasProperties()
		{
			return this._properties != null;
		}

		// Token: 0x06005A39 RID: 23097 RVA: 0x0013B83C File Offset: 0x00139A3C
		[SecurityCritical]
		internal static bool IsCustomErrorEnabled()
		{
			object data = CallContext.GetData("__CustomErrorsEnabled");
			return data != null && (bool)data;
		}

		// Token: 0x04002892 RID: 10386
		internal object _ret;

		// Token: 0x04002893 RID: 10387
		internal object _properties;

		// Token: 0x04002894 RID: 10388
		internal string _URI;

		// Token: 0x04002895 RID: 10389
		internal Exception _e;

		// Token: 0x04002896 RID: 10390
		internal object[] _outArgs;

		// Token: 0x04002897 RID: 10391
		internal int _outArgsCount;

		// Token: 0x04002898 RID: 10392
		internal string _methodName;

		// Token: 0x04002899 RID: 10393
		internal string _typeName;

		// Token: 0x0400289A RID: 10394
		internal Type[] _methodSignature;

		// Token: 0x0400289B RID: 10395
		internal bool _hasVarArgs;

		// Token: 0x0400289C RID: 10396
		internal LogicalCallContext _callContext;

		// Token: 0x0400289D RID: 10397
		internal ArgMapper _argMapper;

		// Token: 0x0400289E RID: 10398
		internal MethodBase _methodBase;
	}
}
