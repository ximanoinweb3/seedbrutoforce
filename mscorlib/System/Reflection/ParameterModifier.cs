using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020005EB RID: 1515
	[ComVisible(true)]
	[Serializable]
	public struct ParameterModifier
	{
		// Token: 0x06004720 RID: 18208 RVA: 0x0010218E File Offset: 0x0010038E
		public ParameterModifier(int parameterCount)
		{
			if (parameterCount <= 0)
			{
				throw new ArgumentException(Environment.GetResourceString("Arg_ParmArraySize"));
			}
			this._byRef = new bool[parameterCount];
		}

		// Token: 0x17000B25 RID: 2853
		// (get) Token: 0x06004721 RID: 18209 RVA: 0x001021B0 File Offset: 0x001003B0
		internal bool[] IsByRefArray
		{
			get
			{
				return this._byRef;
			}
		}

		// Token: 0x17000B26 RID: 2854
		public bool this[int index]
		{
			get
			{
				return this._byRef[index];
			}
			set
			{
				this._byRef[index] = value;
			}
		}

		// Token: 0x04001D44 RID: 7492
		private bool[] _byRef;
	}
}
