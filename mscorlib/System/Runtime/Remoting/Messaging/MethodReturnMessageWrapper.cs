using System;
using System.Collections;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x02000847 RID: 2119
	[SecurityCritical]
	[ComVisible(true)]
	[SecurityPermission(SecurityAction.InheritanceDemand, Flags = SecurityPermissionFlag.Infrastructure)]
	public class MethodReturnMessageWrapper : InternalMessageWrapper, IMethodReturnMessage, IMethodMessage, IMessage
	{
		// Token: 0x06005AE9 RID: 23273 RVA: 0x0013E2E4 File Offset: 0x0013C4E4
		public MethodReturnMessageWrapper(IMethodReturnMessage msg) : base(msg)
		{
			this._msg = msg;
			this._args = this._msg.Args;
			this._returnValue = this._msg.ReturnValue;
			this._exception = this._msg.Exception;
		}

		// Token: 0x17000FB3 RID: 4019
		// (get) Token: 0x06005AEA RID: 23274 RVA: 0x0013E332 File Offset: 0x0013C532
		// (set) Token: 0x06005AEB RID: 23275 RVA: 0x0013E33F File Offset: 0x0013C53F
		public string Uri
		{
			[SecurityCritical]
			get
			{
				return this._msg.Uri;
			}
			set
			{
				this._msg.Properties[Message.UriKey] = value;
			}
		}

		// Token: 0x17000FB4 RID: 4020
		// (get) Token: 0x06005AEC RID: 23276 RVA: 0x0013E357 File Offset: 0x0013C557
		public virtual string MethodName
		{
			[SecurityCritical]
			get
			{
				return this._msg.MethodName;
			}
		}

		// Token: 0x17000FB5 RID: 4021
		// (get) Token: 0x06005AED RID: 23277 RVA: 0x0013E364 File Offset: 0x0013C564
		public virtual string TypeName
		{
			[SecurityCritical]
			get
			{
				return this._msg.TypeName;
			}
		}

		// Token: 0x17000FB6 RID: 4022
		// (get) Token: 0x06005AEE RID: 23278 RVA: 0x0013E371 File Offset: 0x0013C571
		public virtual object MethodSignature
		{
			[SecurityCritical]
			get
			{
				return this._msg.MethodSignature;
			}
		}

		// Token: 0x17000FB7 RID: 4023
		// (get) Token: 0x06005AEF RID: 23279 RVA: 0x0013E37E File Offset: 0x0013C57E
		public virtual LogicalCallContext LogicalCallContext
		{
			[SecurityCritical]
			get
			{
				return this._msg.LogicalCallContext;
			}
		}

		// Token: 0x17000FB8 RID: 4024
		// (get) Token: 0x06005AF0 RID: 23280 RVA: 0x0013E38B File Offset: 0x0013C58B
		public virtual MethodBase MethodBase
		{
			[SecurityCritical]
			get
			{
				return this._msg.MethodBase;
			}
		}

		// Token: 0x17000FB9 RID: 4025
		// (get) Token: 0x06005AF1 RID: 23281 RVA: 0x0013E398 File Offset: 0x0013C598
		public virtual int ArgCount
		{
			[SecurityCritical]
			get
			{
				if (this._args != null)
				{
					return this._args.Length;
				}
				return 0;
			}
		}

		// Token: 0x06005AF2 RID: 23282 RVA: 0x0013E3AC File Offset: 0x0013C5AC
		[SecurityCritical]
		public virtual string GetArgName(int index)
		{
			return this._msg.GetArgName(index);
		}

		// Token: 0x06005AF3 RID: 23283 RVA: 0x0013E3BA File Offset: 0x0013C5BA
		[SecurityCritical]
		public virtual object GetArg(int argNum)
		{
			return this._args[argNum];
		}

		// Token: 0x17000FBA RID: 4026
		// (get) Token: 0x06005AF4 RID: 23284 RVA: 0x0013E3C4 File Offset: 0x0013C5C4
		// (set) Token: 0x06005AF5 RID: 23285 RVA: 0x0013E3CC File Offset: 0x0013C5CC
		public virtual object[] Args
		{
			[SecurityCritical]
			get
			{
				return this._args;
			}
			set
			{
				this._args = value;
			}
		}

		// Token: 0x17000FBB RID: 4027
		// (get) Token: 0x06005AF6 RID: 23286 RVA: 0x0013E3D5 File Offset: 0x0013C5D5
		public virtual bool HasVarArgs
		{
			[SecurityCritical]
			get
			{
				return this._msg.HasVarArgs;
			}
		}

		// Token: 0x17000FBC RID: 4028
		// (get) Token: 0x06005AF7 RID: 23287 RVA: 0x0013E3E2 File Offset: 0x0013C5E2
		public virtual int OutArgCount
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

		// Token: 0x06005AF8 RID: 23288 RVA: 0x0013E404 File Offset: 0x0013C604
		[SecurityCritical]
		public virtual object GetOutArg(int argNum)
		{
			if (this._argMapper == null)
			{
				this._argMapper = new ArgMapper(this, true);
			}
			return this._argMapper.GetArg(argNum);
		}

		// Token: 0x06005AF9 RID: 23289 RVA: 0x0013E427 File Offset: 0x0013C627
		[SecurityCritical]
		public virtual string GetOutArgName(int index)
		{
			if (this._argMapper == null)
			{
				this._argMapper = new ArgMapper(this, true);
			}
			return this._argMapper.GetArgName(index);
		}

		// Token: 0x17000FBD RID: 4029
		// (get) Token: 0x06005AFA RID: 23290 RVA: 0x0013E44A File Offset: 0x0013C64A
		public virtual object[] OutArgs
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

		// Token: 0x17000FBE RID: 4030
		// (get) Token: 0x06005AFB RID: 23291 RVA: 0x0013E46C File Offset: 0x0013C66C
		// (set) Token: 0x06005AFC RID: 23292 RVA: 0x0013E474 File Offset: 0x0013C674
		public virtual Exception Exception
		{
			[SecurityCritical]
			get
			{
				return this._exception;
			}
			set
			{
				this._exception = value;
			}
		}

		// Token: 0x17000FBF RID: 4031
		// (get) Token: 0x06005AFD RID: 23293 RVA: 0x0013E47D File Offset: 0x0013C67D
		// (set) Token: 0x06005AFE RID: 23294 RVA: 0x0013E485 File Offset: 0x0013C685
		public virtual object ReturnValue
		{
			[SecurityCritical]
			get
			{
				return this._returnValue;
			}
			set
			{
				this._returnValue = value;
			}
		}

		// Token: 0x17000FC0 RID: 4032
		// (get) Token: 0x06005AFF RID: 23295 RVA: 0x0013E48E File Offset: 0x0013C68E
		public virtual IDictionary Properties
		{
			[SecurityCritical]
			get
			{
				if (this._properties == null)
				{
					this._properties = new MethodReturnMessageWrapper.MRMWrapperDictionary(this, this._msg.Properties);
				}
				return this._properties;
			}
		}

		// Token: 0x040028DD RID: 10461
		private IMethodReturnMessage _msg;

		// Token: 0x040028DE RID: 10462
		private IDictionary _properties;

		// Token: 0x040028DF RID: 10463
		private ArgMapper _argMapper;

		// Token: 0x040028E0 RID: 10464
		private object[] _args;

		// Token: 0x040028E1 RID: 10465
		private object _returnValue;

		// Token: 0x040028E2 RID: 10466
		private Exception _exception;

		// Token: 0x02000C42 RID: 3138
		private class MRMWrapperDictionary : Hashtable
		{
			// Token: 0x06006F81 RID: 28545 RVA: 0x0017FE34 File Offset: 0x0017E034
			public MRMWrapperDictionary(IMethodReturnMessage msg, IDictionary idict)
			{
				this._mrmsg = msg;
				this._idict = idict;
			}

			// Token: 0x17001339 RID: 4921
			public override object this[object key]
			{
				[SecuritySafeCritical]
				get
				{
					string text = key as string;
					if (text != null)
					{
						if (text == "__Uri")
						{
							return this._mrmsg.Uri;
						}
						if (text == "__MethodName")
						{
							return this._mrmsg.MethodName;
						}
						if (text == "__MethodSignature")
						{
							return this._mrmsg.MethodSignature;
						}
						if (text == "__TypeName")
						{
							return this._mrmsg.TypeName;
						}
						if (text == "__Return")
						{
							return this._mrmsg.ReturnValue;
						}
						if (text == "__OutArgs")
						{
							return this._mrmsg.OutArgs;
						}
					}
					return this._idict[key];
				}
				[SecuritySafeCritical]
				set
				{
					string text = key as string;
					if (text != null)
					{
						if (text == "__MethodName" || text == "__MethodSignature" || text == "__TypeName" || text == "__Return" || text == "__OutArgs")
						{
							throw new RemotingException(Environment.GetResourceString("Remoting_Default"));
						}
						this._idict[key] = value;
					}
				}
			}

			// Token: 0x04003714 RID: 14100
			private IMethodReturnMessage _mrmsg;

			// Token: 0x04003715 RID: 14101
			private IDictionary _idict;
		}
	}
}
