using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;

namespace System.Globalization
{
	// Token: 0x0200037D RID: 893
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public class CultureNotFoundException : ArgumentException, ISerializable
	{
		// Token: 0x06002D7D RID: 11645 RVA: 0x000AD95C File Offset: 0x000ABB5C
		[__DynamicallyInvokable]
		public CultureNotFoundException() : base(CultureNotFoundException.DefaultMessage)
		{
		}

		// Token: 0x06002D7E RID: 11646 RVA: 0x000AD969 File Offset: 0x000ABB69
		[__DynamicallyInvokable]
		public CultureNotFoundException(string message) : base(message)
		{
		}

		// Token: 0x06002D7F RID: 11647 RVA: 0x000AD972 File Offset: 0x000ABB72
		[__DynamicallyInvokable]
		public CultureNotFoundException(string paramName, string message) : base(message, paramName)
		{
		}

		// Token: 0x06002D80 RID: 11648 RVA: 0x000AD97C File Offset: 0x000ABB7C
		[__DynamicallyInvokable]
		public CultureNotFoundException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06002D81 RID: 11649 RVA: 0x000AD986 File Offset: 0x000ABB86
		public CultureNotFoundException(string paramName, int invalidCultureId, string message) : base(message, paramName)
		{
			this.m_invalidCultureId = new int?(invalidCultureId);
		}

		// Token: 0x06002D82 RID: 11650 RVA: 0x000AD99C File Offset: 0x000ABB9C
		public CultureNotFoundException(string message, int invalidCultureId, Exception innerException) : base(message, innerException)
		{
			this.m_invalidCultureId = new int?(invalidCultureId);
		}

		// Token: 0x06002D83 RID: 11651 RVA: 0x000AD9B2 File Offset: 0x000ABBB2
		[__DynamicallyInvokable]
		public CultureNotFoundException(string paramName, string invalidCultureName, string message) : base(message, paramName)
		{
			this.m_invalidCultureName = invalidCultureName;
		}

		// Token: 0x06002D84 RID: 11652 RVA: 0x000AD9C3 File Offset: 0x000ABBC3
		[__DynamicallyInvokable]
		public CultureNotFoundException(string message, string invalidCultureName, Exception innerException) : base(message, innerException)
		{
			this.m_invalidCultureName = invalidCultureName;
		}

		// Token: 0x06002D85 RID: 11653 RVA: 0x000AD9D4 File Offset: 0x000ABBD4
		protected CultureNotFoundException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
			this.m_invalidCultureId = (int?)info.GetValue("InvalidCultureId", typeof(int?));
			this.m_invalidCultureName = (string)info.GetValue("InvalidCultureName", typeof(string));
		}

		// Token: 0x06002D86 RID: 11654 RVA: 0x000ADA2C File Offset: 0x000ABC2C
		[SecurityCritical]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			base.GetObjectData(info, context);
			int? num = null;
			num = this.m_invalidCultureId;
			info.AddValue("InvalidCultureId", num, typeof(int?));
			info.AddValue("InvalidCultureName", this.m_invalidCultureName, typeof(string));
		}

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x06002D87 RID: 11655 RVA: 0x000ADA94 File Offset: 0x000ABC94
		public virtual int? InvalidCultureId
		{
			get
			{
				return this.m_invalidCultureId;
			}
		}

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x06002D88 RID: 11656 RVA: 0x000ADA9C File Offset: 0x000ABC9C
		[__DynamicallyInvokable]
		public virtual string InvalidCultureName
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_invalidCultureName;
			}
		}

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x06002D89 RID: 11657 RVA: 0x000ADAA4 File Offset: 0x000ABCA4
		private static string DefaultMessage
		{
			get
			{
				return Environment.GetResourceString("Argument_CultureNotSupported");
			}
		}

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x06002D8A RID: 11658 RVA: 0x000ADAB0 File Offset: 0x000ABCB0
		private string FormatedInvalidCultureId
		{
			get
			{
				if (this.InvalidCultureId != null)
				{
					return string.Format(CultureInfo.InvariantCulture, "{0} (0x{0:x4})", this.InvalidCultureId.Value);
				}
				return this.InvalidCultureName;
			}
		}

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x06002D8B RID: 11659 RVA: 0x000ADAF8 File Offset: 0x000ABCF8
		[__DynamicallyInvokable]
		public override string Message
		{
			[__DynamicallyInvokable]
			get
			{
				string message = base.Message;
				if (this.m_invalidCultureId == null && this.m_invalidCultureName == null)
				{
					return message;
				}
				string resourceString = Environment.GetResourceString("Argument_CultureInvalidIdentifier", new object[]
				{
					this.FormatedInvalidCultureId
				});
				if (message == null)
				{
					return resourceString;
				}
				return message + Environment.NewLine + resourceString;
			}
		}

		// Token: 0x0400129B RID: 4763
		private string m_invalidCultureName;

		// Token: 0x0400129C RID: 4764
		private int? m_invalidCultureId;
	}
}
