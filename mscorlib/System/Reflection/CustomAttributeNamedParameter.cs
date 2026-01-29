using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020005AD RID: 1453
	[Serializable]
	[StructLayout(LayoutKind.Auto)]
	internal struct CustomAttributeNamedParameter
	{
		// Token: 0x06004441 RID: 17473 RVA: 0x000FAA88 File Offset: 0x000F8C88
		public CustomAttributeNamedParameter(string argumentName, CustomAttributeEncoding fieldOrProperty, CustomAttributeType type)
		{
			if (argumentName == null)
			{
				throw new ArgumentNullException("argumentName");
			}
			this.m_argumentName = argumentName;
			this.m_fieldOrProperty = fieldOrProperty;
			this.m_padding = fieldOrProperty;
			this.m_type = type;
			this.m_encodedArgument = default(CustomAttributeEncodedArgument);
		}

		// Token: 0x17000A40 RID: 2624
		// (get) Token: 0x06004442 RID: 17474 RVA: 0x000FAAC0 File Offset: 0x000F8CC0
		public CustomAttributeEncodedArgument EncodedArgument
		{
			get
			{
				return this.m_encodedArgument;
			}
		}

		// Token: 0x04001BC4 RID: 7108
		private string m_argumentName;

		// Token: 0x04001BC5 RID: 7109
		private CustomAttributeEncoding m_fieldOrProperty;

		// Token: 0x04001BC6 RID: 7110
		private CustomAttributeEncoding m_padding;

		// Token: 0x04001BC7 RID: 7111
		private CustomAttributeType m_type;

		// Token: 0x04001BC8 RID: 7112
		private CustomAttributeEncodedArgument m_encodedArgument;
	}
}
