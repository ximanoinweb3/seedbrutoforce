using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007BA RID: 1978
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapHexBinary : ISoapXsd
	{
		// Token: 0x17000E5C RID: 3676
		// (get) Token: 0x06005648 RID: 22088 RVA: 0x00131320 File Offset: 0x0012F520
		public static string XsdType
		{
			get
			{
				return "hexBinary";
			}
		}

		// Token: 0x06005649 RID: 22089 RVA: 0x00131327 File Offset: 0x0012F527
		public string GetXsdType()
		{
			return SoapHexBinary.XsdType;
		}

		// Token: 0x0600564A RID: 22090 RVA: 0x0013132E File Offset: 0x0012F52E
		public SoapHexBinary()
		{
		}

		// Token: 0x0600564B RID: 22091 RVA: 0x00131343 File Offset: 0x0012F543
		public SoapHexBinary(byte[] value)
		{
			this._value = value;
		}

		// Token: 0x17000E5D RID: 3677
		// (get) Token: 0x0600564C RID: 22092 RVA: 0x0013135F File Offset: 0x0012F55F
		// (set) Token: 0x0600564D RID: 22093 RVA: 0x00131367 File Offset: 0x0012F567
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

		// Token: 0x0600564E RID: 22094 RVA: 0x00131370 File Offset: 0x0012F570
		public override string ToString()
		{
			this.sb.Length = 0;
			for (int i = 0; i < this._value.Length; i++)
			{
				string text = this._value[i].ToString("X", CultureInfo.InvariantCulture);
				if (text.Length == 1)
				{
					this.sb.Append('0');
				}
				this.sb.Append(text);
			}
			return this.sb.ToString();
		}

		// Token: 0x0600564F RID: 22095 RVA: 0x001313E7 File Offset: 0x0012F5E7
		public static SoapHexBinary Parse(string value)
		{
			return new SoapHexBinary(SoapHexBinary.ToByteArray(SoapType.FilterBin64(value)));
		}

		// Token: 0x06005650 RID: 22096 RVA: 0x001313FC File Offset: 0x0012F5FC
		private static byte[] ToByteArray(string value)
		{
			char[] array = value.ToCharArray();
			if (array.Length % 2 != 0)
			{
				throw new RemotingException(string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Remoting_SOAPInteropxsdInvalid"), "xsd:hexBinary", value));
			}
			byte[] array2 = new byte[array.Length / 2];
			for (int i = 0; i < array.Length / 2; i++)
			{
				array2[i] = SoapHexBinary.ToByte(array[i * 2], value) * 16 + SoapHexBinary.ToByte(array[i * 2 + 1], value);
			}
			return array2;
		}

		// Token: 0x06005651 RID: 22097 RVA: 0x00131474 File Offset: 0x0012F674
		private static byte ToByte(char c, string value)
		{
			byte result = 0;
			string s = c.ToString();
			try
			{
				s = c.ToString();
				result = byte.Parse(s, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
			}
			catch (Exception)
			{
				throw new RemotingException(Environment.GetResourceString("Remoting_SOAPInteropxsdInvalid", new object[]
				{
					"xsd:hexBinary",
					value
				}));
			}
			return result;
		}

		// Token: 0x0400275C RID: 10076
		private byte[] _value;

		// Token: 0x0400275D RID: 10077
		private StringBuilder sb = new StringBuilder(100);
	}
}
