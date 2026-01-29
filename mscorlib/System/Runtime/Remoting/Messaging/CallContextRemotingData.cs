using System;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x02000863 RID: 2147
	[Serializable]
	internal class CallContextRemotingData : ICloneable
	{
		// Token: 0x17000FE2 RID: 4066
		// (get) Token: 0x06005BB8 RID: 23480 RVA: 0x00140EAC File Offset: 0x0013F0AC
		// (set) Token: 0x06005BB9 RID: 23481 RVA: 0x00140EB4 File Offset: 0x0013F0B4
		internal string LogicalCallID
		{
			get
			{
				return this._logicalCallID;
			}
			set
			{
				this._logicalCallID = value;
			}
		}

		// Token: 0x17000FE3 RID: 4067
		// (get) Token: 0x06005BBA RID: 23482 RVA: 0x00140EBD File Offset: 0x0013F0BD
		internal bool HasInfo
		{
			get
			{
				return this._logicalCallID != null;
			}
		}

		// Token: 0x06005BBB RID: 23483 RVA: 0x00140EC8 File Offset: 0x0013F0C8
		public object Clone()
		{
			return new CallContextRemotingData
			{
				LogicalCallID = this.LogicalCallID
			};
		}

		// Token: 0x04002928 RID: 10536
		private string _logicalCallID;
	}
}
