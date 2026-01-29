using System;
using System.Collections;
using System.Reflection;
using System.Security;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x0200083A RID: 2106
	internal class StackBasedReturnMessage : IMethodReturnMessage, IMethodMessage, IMessage, IInternalMessage
	{
		// Token: 0x06005A04 RID: 23044 RVA: 0x0013B284 File Offset: 0x00139484
		internal StackBasedReturnMessage()
		{
		}

		// Token: 0x06005A05 RID: 23045 RVA: 0x0013B28C File Offset: 0x0013948C
		internal void InitFields(Message m)
		{
			this._m = m;
			if (this._h != null)
			{
				this._h.Clear();
			}
			if (this._d != null)
			{
				this._d.Clear();
			}
		}

		// Token: 0x17000F4D RID: 3917
		// (get) Token: 0x06005A06 RID: 23046 RVA: 0x0013B2BB File Offset: 0x001394BB
		public string Uri
		{
			[SecurityCritical]
			get
			{
				return this._m.Uri;
			}
		}

		// Token: 0x17000F4E RID: 3918
		// (get) Token: 0x06005A07 RID: 23047 RVA: 0x0013B2C8 File Offset: 0x001394C8
		public string MethodName
		{
			[SecurityCritical]
			get
			{
				return this._m.MethodName;
			}
		}

		// Token: 0x17000F4F RID: 3919
		// (get) Token: 0x06005A08 RID: 23048 RVA: 0x0013B2D5 File Offset: 0x001394D5
		public string TypeName
		{
			[SecurityCritical]
			get
			{
				return this._m.TypeName;
			}
		}

		// Token: 0x17000F50 RID: 3920
		// (get) Token: 0x06005A09 RID: 23049 RVA: 0x0013B2E2 File Offset: 0x001394E2
		public object MethodSignature
		{
			[SecurityCritical]
			get
			{
				return this._m.MethodSignature;
			}
		}

		// Token: 0x17000F51 RID: 3921
		// (get) Token: 0x06005A0A RID: 23050 RVA: 0x0013B2EF File Offset: 0x001394EF
		public MethodBase MethodBase
		{
			[SecurityCritical]
			get
			{
				return this._m.MethodBase;
			}
		}

		// Token: 0x17000F52 RID: 3922
		// (get) Token: 0x06005A0B RID: 23051 RVA: 0x0013B2FC File Offset: 0x001394FC
		public bool HasVarArgs
		{
			[SecurityCritical]
			get
			{
				return this._m.HasVarArgs;
			}
		}

		// Token: 0x17000F53 RID: 3923
		// (get) Token: 0x06005A0C RID: 23052 RVA: 0x0013B309 File Offset: 0x00139509
		public int ArgCount
		{
			[SecurityCritical]
			get
			{
				return this._m.ArgCount;
			}
		}

		// Token: 0x06005A0D RID: 23053 RVA: 0x0013B316 File Offset: 0x00139516
		[SecurityCritical]
		public object GetArg(int argNum)
		{
			return this._m.GetArg(argNum);
		}

		// Token: 0x06005A0E RID: 23054 RVA: 0x0013B324 File Offset: 0x00139524
		[SecurityCritical]
		public string GetArgName(int index)
		{
			return this._m.GetArgName(index);
		}

		// Token: 0x17000F54 RID: 3924
		// (get) Token: 0x06005A0F RID: 23055 RVA: 0x0013B332 File Offset: 0x00139532
		public object[] Args
		{
			[SecurityCritical]
			get
			{
				return this._m.Args;
			}
		}

		// Token: 0x17000F55 RID: 3925
		// (get) Token: 0x06005A10 RID: 23056 RVA: 0x0013B33F File Offset: 0x0013953F
		public LogicalCallContext LogicalCallContext
		{
			[SecurityCritical]
			get
			{
				return this._m.GetLogicalCallContext();
			}
		}

		// Token: 0x06005A11 RID: 23057 RVA: 0x0013B34C File Offset: 0x0013954C
		[SecurityCritical]
		internal LogicalCallContext GetLogicalCallContext()
		{
			return this._m.GetLogicalCallContext();
		}

		// Token: 0x06005A12 RID: 23058 RVA: 0x0013B359 File Offset: 0x00139559
		[SecurityCritical]
		internal LogicalCallContext SetLogicalCallContext(LogicalCallContext callCtx)
		{
			return this._m.SetLogicalCallContext(callCtx);
		}

		// Token: 0x17000F56 RID: 3926
		// (get) Token: 0x06005A13 RID: 23059 RVA: 0x0013B367 File Offset: 0x00139567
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

		// Token: 0x06005A14 RID: 23060 RVA: 0x0013B389 File Offset: 0x00139589
		[SecurityCritical]
		public object GetOutArg(int argNum)
		{
			if (this._argMapper == null)
			{
				this._argMapper = new ArgMapper(this, true);
			}
			return this._argMapper.GetArg(argNum);
		}

		// Token: 0x06005A15 RID: 23061 RVA: 0x0013B3AC File Offset: 0x001395AC
		[SecurityCritical]
		public string GetOutArgName(int index)
		{
			if (this._argMapper == null)
			{
				this._argMapper = new ArgMapper(this, true);
			}
			return this._argMapper.GetArgName(index);
		}

		// Token: 0x17000F57 RID: 3927
		// (get) Token: 0x06005A16 RID: 23062 RVA: 0x0013B3CF File Offset: 0x001395CF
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

		// Token: 0x17000F58 RID: 3928
		// (get) Token: 0x06005A17 RID: 23063 RVA: 0x0013B3F1 File Offset: 0x001395F1
		public Exception Exception
		{
			[SecurityCritical]
			get
			{
				return null;
			}
		}

		// Token: 0x17000F59 RID: 3929
		// (get) Token: 0x06005A18 RID: 23064 RVA: 0x0013B3F4 File Offset: 0x001395F4
		public object ReturnValue
		{
			[SecurityCritical]
			get
			{
				return this._m.GetReturnValue();
			}
		}

		// Token: 0x17000F5A RID: 3930
		// (get) Token: 0x06005A19 RID: 23065 RVA: 0x0013B404 File Offset: 0x00139604
		public IDictionary Properties
		{
			[SecurityCritical]
			get
			{
				IDictionary d;
				lock (this)
				{
					if (this._h == null)
					{
						this._h = new Hashtable();
					}
					if (this._d == null)
					{
						this._d = new MRMDictionary(this, this._h);
					}
					d = this._d;
				}
				return d;
			}
		}

		// Token: 0x17000F5B RID: 3931
		// (get) Token: 0x06005A1A RID: 23066 RVA: 0x0013B470 File Offset: 0x00139670
		// (set) Token: 0x06005A1B RID: 23067 RVA: 0x0013B473 File Offset: 0x00139673
		ServerIdentity IInternalMessage.ServerIdentityObject
		{
			[SecurityCritical]
			get
			{
				return null;
			}
			[SecurityCritical]
			set
			{
			}
		}

		// Token: 0x17000F5C RID: 3932
		// (get) Token: 0x06005A1C RID: 23068 RVA: 0x0013B475 File Offset: 0x00139675
		// (set) Token: 0x06005A1D RID: 23069 RVA: 0x0013B478 File Offset: 0x00139678
		Identity IInternalMessage.IdentityObject
		{
			[SecurityCritical]
			get
			{
				return null;
			}
			[SecurityCritical]
			set
			{
			}
		}

		// Token: 0x06005A1E RID: 23070 RVA: 0x0013B47A File Offset: 0x0013967A
		[SecurityCritical]
		void IInternalMessage.SetURI(string val)
		{
			this._m.Uri = val;
		}

		// Token: 0x06005A1F RID: 23071 RVA: 0x0013B488 File Offset: 0x00139688
		[SecurityCritical]
		void IInternalMessage.SetCallContext(LogicalCallContext newCallContext)
		{
			this._m.SetLogicalCallContext(newCallContext);
		}

		// Token: 0x06005A20 RID: 23072 RVA: 0x0013B497 File Offset: 0x00139697
		[SecurityCritical]
		bool IInternalMessage.HasProperties()
		{
			return this._h != null;
		}

		// Token: 0x0400288E RID: 10382
		private Message _m;

		// Token: 0x0400288F RID: 10383
		private Hashtable _h;

		// Token: 0x04002890 RID: 10384
		private MRMDictionary _d;

		// Token: 0x04002891 RID: 10385
		private ArgMapper _argMapper;
	}
}
