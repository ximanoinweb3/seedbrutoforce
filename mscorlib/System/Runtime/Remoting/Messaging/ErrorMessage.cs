using System;
using System.Collections;
using System.Reflection;
using System.Security;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x02000844 RID: 2116
	internal class ErrorMessage : IMethodCallMessage, IMethodMessage, IMessage
	{
		// Token: 0x17000F9B RID: 3995
		// (get) Token: 0x06005AC2 RID: 23234 RVA: 0x0013E055 File Offset: 0x0013C255
		public IDictionary Properties
		{
			[SecurityCritical]
			get
			{
				return null;
			}
		}

		// Token: 0x17000F9C RID: 3996
		// (get) Token: 0x06005AC3 RID: 23235 RVA: 0x0013E058 File Offset: 0x0013C258
		public string Uri
		{
			[SecurityCritical]
			get
			{
				return this.m_URI;
			}
		}

		// Token: 0x17000F9D RID: 3997
		// (get) Token: 0x06005AC4 RID: 23236 RVA: 0x0013E060 File Offset: 0x0013C260
		public string MethodName
		{
			[SecurityCritical]
			get
			{
				return this.m_MethodName;
			}
		}

		// Token: 0x17000F9E RID: 3998
		// (get) Token: 0x06005AC5 RID: 23237 RVA: 0x0013E068 File Offset: 0x0013C268
		public string TypeName
		{
			[SecurityCritical]
			get
			{
				return this.m_TypeName;
			}
		}

		// Token: 0x17000F9F RID: 3999
		// (get) Token: 0x06005AC6 RID: 23238 RVA: 0x0013E070 File Offset: 0x0013C270
		public object MethodSignature
		{
			[SecurityCritical]
			get
			{
				return this.m_MethodSignature;
			}
		}

		// Token: 0x17000FA0 RID: 4000
		// (get) Token: 0x06005AC7 RID: 23239 RVA: 0x0013E078 File Offset: 0x0013C278
		public MethodBase MethodBase
		{
			[SecurityCritical]
			get
			{
				return null;
			}
		}

		// Token: 0x17000FA1 RID: 4001
		// (get) Token: 0x06005AC8 RID: 23240 RVA: 0x0013E07B File Offset: 0x0013C27B
		public int ArgCount
		{
			[SecurityCritical]
			get
			{
				return this.m_ArgCount;
			}
		}

		// Token: 0x06005AC9 RID: 23241 RVA: 0x0013E083 File Offset: 0x0013C283
		[SecurityCritical]
		public string GetArgName(int index)
		{
			return this.m_ArgName;
		}

		// Token: 0x06005ACA RID: 23242 RVA: 0x0013E08B File Offset: 0x0013C28B
		[SecurityCritical]
		public object GetArg(int argNum)
		{
			return null;
		}

		// Token: 0x17000FA2 RID: 4002
		// (get) Token: 0x06005ACB RID: 23243 RVA: 0x0013E08E File Offset: 0x0013C28E
		public object[] Args
		{
			[SecurityCritical]
			get
			{
				return null;
			}
		}

		// Token: 0x17000FA3 RID: 4003
		// (get) Token: 0x06005ACC RID: 23244 RVA: 0x0013E091 File Offset: 0x0013C291
		public bool HasVarArgs
		{
			[SecurityCritical]
			get
			{
				return false;
			}
		}

		// Token: 0x17000FA4 RID: 4004
		// (get) Token: 0x06005ACD RID: 23245 RVA: 0x0013E094 File Offset: 0x0013C294
		public int InArgCount
		{
			[SecurityCritical]
			get
			{
				return this.m_ArgCount;
			}
		}

		// Token: 0x06005ACE RID: 23246 RVA: 0x0013E09C File Offset: 0x0013C29C
		[SecurityCritical]
		public string GetInArgName(int index)
		{
			return null;
		}

		// Token: 0x06005ACF RID: 23247 RVA: 0x0013E09F File Offset: 0x0013C29F
		[SecurityCritical]
		public object GetInArg(int argNum)
		{
			return null;
		}

		// Token: 0x17000FA5 RID: 4005
		// (get) Token: 0x06005AD0 RID: 23248 RVA: 0x0013E0A2 File Offset: 0x0013C2A2
		public object[] InArgs
		{
			[SecurityCritical]
			get
			{
				return null;
			}
		}

		// Token: 0x17000FA6 RID: 4006
		// (get) Token: 0x06005AD1 RID: 23249 RVA: 0x0013E0A5 File Offset: 0x0013C2A5
		public LogicalCallContext LogicalCallContext
		{
			[SecurityCritical]
			get
			{
				return null;
			}
		}

		// Token: 0x040028D2 RID: 10450
		private string m_URI = "Exception";

		// Token: 0x040028D3 RID: 10451
		private string m_MethodName = "Unknown";

		// Token: 0x040028D4 RID: 10452
		private string m_TypeName = "Unknown";

		// Token: 0x040028D5 RID: 10453
		private object m_MethodSignature;

		// Token: 0x040028D6 RID: 10454
		private int m_ArgCount;

		// Token: 0x040028D7 RID: 10455
		private string m_ArgName = "Unknown";
	}
}
