using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007BB RID: 1979
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapBase64Binary : ISoapXsd
	{
		// Token: 0x17000E5E RID: 3678
		// (get) Token: 0x06005652 RID: 22098 RVA: 0x001314DC File Offset: 0x0012F6DC
		public static string XsdType
		{
			get
			{
				return "base64Binary";
			}
		}

		// Token: 0x06005653 RID: 22099 RVA: 0x001314E3 File Offset: 0x0012F6E3
		public string GetXsdType()
		{
			return SoapBase64Binary.XsdType;
		}

		// Token: 0x06005654 RID: 22100 RVA: 0x001314EA File Offset: 0x0012F6EA
		public SoapBase64Binary()
		{
		}

		// Token: 0x06005655 RID: 22101 RVA: 0x001314F2 File Offset: 0x0012F6F2
		public SoapBase64Binary(byte[] value)
		{
			this._value = value;
		}

		// Token: 0x17000E5F RID: 3679
		// (get) Token: 0x06005656 RID: 22102 RVA: 0x00131501 File Offset: 0x0012F701
		// (set) Token: 0x06005657 RID: 22103 RVA: 0x00131509 File Offset: 0x0012F709
		public byte[] Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value;
			}
		}

		// Token: 0x06005658 RID: 22104 RVA: 0x00131512 File Offset: 0x0012F712
		public override string ToString()
		{
			if (this._value == null)
			{
				return null;
			}
			return SoapType.LineFeedsBin64(Convert.ToBase64String(this._value));
		}

		// Token: 0x06005659 RID: 22105 RVA: 0x00131530 File Offset: 0x0012F730
		public static SoapBase64Binary Parse(string value)
		{
			if (value == null || value.Length == 0)
			{
				return new SoapBase64Binary(new byte[0]);
			}
			byte[] value2;
			try
			{
				value2 = Convert.FromBase64String(SoapType.FilterBin64(value));
			}
			catch (Exception)
			{
				throw new RemotingException(string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Remoting_SOAPInteropxsdInvalid"), "base64Binary", value));
			}
			return new SoapBase64Binary(value2);
		}

		// Token: 0x0400275E RID: 10078
		private byte[] _value;
	}
}
