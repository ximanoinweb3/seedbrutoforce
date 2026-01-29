using System;
using System.Collections;
using System.Reflection;
using System.Runtime.Remoting.Activation;
using System.Runtime.Remoting.Proxies;
using System.Security;
using System.Threading;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x02000833 RID: 2099
	internal class ConstructorCallMessage : IConstructionCallMessage, IMethodCallMessage, IMethodMessage, IMessage
	{
		// Token: 0x060059B1 RID: 22961 RVA: 0x0013A196 File Offset: 0x00138396
		private ConstructorCallMessage()
		{
		}

		// Token: 0x060059B2 RID: 22962 RVA: 0x0013A19E File Offset: 0x0013839E
		[SecurityCritical]
		internal ConstructorCallMessage(object[] callSiteActivationAttributes, object[] womAttr, object[] typeAttr, RuntimeType serverType)
		{
			this._activationType = serverType;
			this._activationTypeName = RemotingServices.GetDefaultQualifiedTypeName(this._activationType);
			this._callSiteActivationAttributes = callSiteActivationAttributes;
			this._womGlobalAttributes = womAttr;
			this._typeAttributes = typeAttr;
		}

		// Token: 0x060059B3 RID: 22963 RVA: 0x0013A1D4 File Offset: 0x001383D4
		[SecurityCritical]
		public object GetThisPtr()
		{
			if (this._message != null)
			{
				return this._message.GetThisPtr();
			}
			throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_InternalState"));
		}

		// Token: 0x17000F2E RID: 3886
		// (get) Token: 0x060059B4 RID: 22964 RVA: 0x0013A1F9 File Offset: 0x001383F9
		public object[] CallSiteActivationAttributes
		{
			[SecurityCritical]
			get
			{
				return this._callSiteActivationAttributes;
			}
		}

		// Token: 0x060059B5 RID: 22965 RVA: 0x0013A201 File Offset: 0x00138401
		internal object[] GetWOMAttributes()
		{
			return this._womGlobalAttributes;
		}

		// Token: 0x060059B6 RID: 22966 RVA: 0x0013A209 File Offset: 0x00138409
		internal object[] GetTypeAttributes()
		{
			return this._typeAttributes;
		}

		// Token: 0x17000F2F RID: 3887
		// (get) Token: 0x060059B7 RID: 22967 RVA: 0x0013A211 File Offset: 0x00138411
		public Type ActivationType
		{
			[SecurityCritical]
			get
			{
				if (this._activationType == null && this._activationTypeName != null)
				{
					this._activationType = RemotingServices.InternalGetTypeFromQualifiedTypeName(this._activationTypeName, false);
				}
				return this._activationType;
			}
		}

		// Token: 0x17000F30 RID: 3888
		// (get) Token: 0x060059B8 RID: 22968 RVA: 0x0013A241 File Offset: 0x00138441
		public string ActivationTypeName
		{
			[SecurityCritical]
			get
			{
				return this._activationTypeName;
			}
		}

		// Token: 0x17000F31 RID: 3889
		// (get) Token: 0x060059B9 RID: 22969 RVA: 0x0013A249 File Offset: 0x00138449
		public IList ContextProperties
		{
			[SecurityCritical]
			get
			{
				if (this._contextProperties == null)
				{
					this._contextProperties = new ArrayList();
				}
				return this._contextProperties;
			}
		}

		// Token: 0x17000F32 RID: 3890
		// (get) Token: 0x060059BA RID: 22970 RVA: 0x0013A264 File Offset: 0x00138464
		// (set) Token: 0x060059BB RID: 22971 RVA: 0x0013A289 File Offset: 0x00138489
		public string Uri
		{
			[SecurityCritical]
			get
			{
				if (this._message != null)
				{
					return this._message.Uri;
				}
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_InternalState"));
			}
			set
			{
				if (this._message != null)
				{
					this._message.Uri = value;
					return;
				}
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_InternalState"));
			}
		}

		// Token: 0x17000F33 RID: 3891
		// (get) Token: 0x060059BC RID: 22972 RVA: 0x0013A2AF File Offset: 0x001384AF
		public string MethodName
		{
			[SecurityCritical]
			get
			{
				if (this._message != null)
				{
					return this._message.MethodName;
				}
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_InternalState"));
			}
		}

		// Token: 0x17000F34 RID: 3892
		// (get) Token: 0x060059BD RID: 22973 RVA: 0x0013A2D4 File Offset: 0x001384D4
		public string TypeName
		{
			[SecurityCritical]
			get
			{
				if (this._message != null)
				{
					return this._message.TypeName;
				}
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_InternalState"));
			}
		}

		// Token: 0x17000F35 RID: 3893
		// (get) Token: 0x060059BE RID: 22974 RVA: 0x0013A2F9 File Offset: 0x001384F9
		public object MethodSignature
		{
			[SecurityCritical]
			get
			{
				if (this._message != null)
				{
					return this._message.MethodSignature;
				}
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_InternalState"));
			}
		}

		// Token: 0x17000F36 RID: 3894
		// (get) Token: 0x060059BF RID: 22975 RVA: 0x0013A31E File Offset: 0x0013851E
		public MethodBase MethodBase
		{
			[SecurityCritical]
			get
			{
				if (this._message != null)
				{
					return this._message.MethodBase;
				}
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_InternalState"));
			}
		}

		// Token: 0x17000F37 RID: 3895
		// (get) Token: 0x060059C0 RID: 22976 RVA: 0x0013A343 File Offset: 0x00138543
		public int InArgCount
		{
			[SecurityCritical]
			get
			{
				if (this._argMapper == null)
				{
					this._argMapper = new ArgMapper(this, false);
				}
				return this._argMapper.ArgCount;
			}
		}

		// Token: 0x060059C1 RID: 22977 RVA: 0x0013A365 File Offset: 0x00138565
		[SecurityCritical]
		public object GetInArg(int argNum)
		{
			if (this._argMapper == null)
			{
				this._argMapper = new ArgMapper(this, false);
			}
			return this._argMapper.GetArg(argNum);
		}

		// Token: 0x060059C2 RID: 22978 RVA: 0x0013A388 File Offset: 0x00138588
		[SecurityCritical]
		public string GetInArgName(int index)
		{
			if (this._argMapper == null)
			{
				this._argMapper = new ArgMapper(this, false);
			}
			return this._argMapper.GetArgName(index);
		}

		// Token: 0x17000F38 RID: 3896
		// (get) Token: 0x060059C3 RID: 22979 RVA: 0x0013A3AB File Offset: 0x001385AB
		public object[] InArgs
		{
			[SecurityCritical]
			get
			{
				if (this._argMapper == null)
				{
					this._argMapper = new ArgMapper(this, false);
				}
				return this._argMapper.Args;
			}
		}

		// Token: 0x17000F39 RID: 3897
		// (get) Token: 0x060059C4 RID: 22980 RVA: 0x0013A3CD File Offset: 0x001385CD
		public int ArgCount
		{
			[SecurityCritical]
			get
			{
				if (this._message != null)
				{
					return this._message.ArgCount;
				}
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_InternalState"));
			}
		}

		// Token: 0x060059C5 RID: 22981 RVA: 0x0013A3F2 File Offset: 0x001385F2
		[SecurityCritical]
		public object GetArg(int argNum)
		{
			if (this._message != null)
			{
				return this._message.GetArg(argNum);
			}
			throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_InternalState"));
		}

		// Token: 0x060059C6 RID: 22982 RVA: 0x0013A418 File Offset: 0x00138618
		[SecurityCritical]
		public string GetArgName(int index)
		{
			if (this._message != null)
			{
				return this._message.GetArgName(index);
			}
			throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_InternalState"));
		}

		// Token: 0x17000F3A RID: 3898
		// (get) Token: 0x060059C7 RID: 22983 RVA: 0x0013A43E File Offset: 0x0013863E
		public bool HasVarArgs
		{
			[SecurityCritical]
			get
			{
				if (this._message != null)
				{
					return this._message.HasVarArgs;
				}
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_InternalState"));
			}
		}

		// Token: 0x17000F3B RID: 3899
		// (get) Token: 0x060059C8 RID: 22984 RVA: 0x0013A463 File Offset: 0x00138663
		public object[] Args
		{
			[SecurityCritical]
			get
			{
				if (this._message != null)
				{
					return this._message.Args;
				}
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_InternalState"));
			}
		}

		// Token: 0x17000F3C RID: 3900
		// (get) Token: 0x060059C9 RID: 22985 RVA: 0x0013A488 File Offset: 0x00138688
		public IDictionary Properties
		{
			[SecurityCritical]
			get
			{
				if (this._properties == null)
				{
					object value = new CCMDictionary(this, new Hashtable());
					Interlocked.CompareExchange(ref this._properties, value, null);
				}
				return (IDictionary)this._properties;
			}
		}

		// Token: 0x17000F3D RID: 3901
		// (get) Token: 0x060059CA RID: 22986 RVA: 0x0013A4C2 File Offset: 0x001386C2
		// (set) Token: 0x060059CB RID: 22987 RVA: 0x0013A4CA File Offset: 0x001386CA
		public IActivator Activator
		{
			[SecurityCritical]
			get
			{
				return this._activator;
			}
			[SecurityCritical]
			set
			{
				this._activator = value;
			}
		}

		// Token: 0x17000F3E RID: 3902
		// (get) Token: 0x060059CC RID: 22988 RVA: 0x0013A4D3 File Offset: 0x001386D3
		public LogicalCallContext LogicalCallContext
		{
			[SecurityCritical]
			get
			{
				return this.GetLogicalCallContext();
			}
		}

		// Token: 0x17000F3F RID: 3903
		// (get) Token: 0x060059CD RID: 22989 RVA: 0x0013A4DB File Offset: 0x001386DB
		// (set) Token: 0x060059CE RID: 22990 RVA: 0x0013A4E8 File Offset: 0x001386E8
		internal bool ActivateInContext
		{
			get
			{
				return (this._iFlags & 1) != 0;
			}
			set
			{
				this._iFlags = (value ? (this._iFlags | 1) : (this._iFlags & -2));
			}
		}

		// Token: 0x060059CF RID: 22991 RVA: 0x0013A506 File Offset: 0x00138706
		[SecurityCritical]
		internal void SetFrame(MessageData msgData)
		{
			this._message = new Message();
			this._message.InitFields(msgData);
		}

		// Token: 0x060059D0 RID: 22992 RVA: 0x0013A51F File Offset: 0x0013871F
		[SecurityCritical]
		internal LogicalCallContext GetLogicalCallContext()
		{
			if (this._message != null)
			{
				return this._message.GetLogicalCallContext();
			}
			throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_InternalState"));
		}

		// Token: 0x060059D1 RID: 22993 RVA: 0x0013A544 File Offset: 0x00138744
		[SecurityCritical]
		internal LogicalCallContext SetLogicalCallContext(LogicalCallContext ctx)
		{
			if (this._message != null)
			{
				return this._message.SetLogicalCallContext(ctx);
			}
			throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_InternalState"));
		}

		// Token: 0x060059D2 RID: 22994 RVA: 0x0013A56A File Offset: 0x0013876A
		internal Message GetMessage()
		{
			return this._message;
		}

		// Token: 0x04002871 RID: 10353
		private object[] _callSiteActivationAttributes;

		// Token: 0x04002872 RID: 10354
		private object[] _womGlobalAttributes;

		// Token: 0x04002873 RID: 10355
		private object[] _typeAttributes;

		// Token: 0x04002874 RID: 10356
		[NonSerialized]
		private RuntimeType _activationType;

		// Token: 0x04002875 RID: 10357
		private string _activationTypeName;

		// Token: 0x04002876 RID: 10358
		private IList _contextProperties;

		// Token: 0x04002877 RID: 10359
		private int _iFlags;

		// Token: 0x04002878 RID: 10360
		private Message _message;

		// Token: 0x04002879 RID: 10361
		private object _properties;

		// Token: 0x0400287A RID: 10362
		private ArgMapper _argMapper;

		// Token: 0x0400287B RID: 10363
		private IActivator _activator;

		// Token: 0x0400287C RID: 10364
		private const int CCM_ACTIVATEINCONTEXT = 1;
	}
}
