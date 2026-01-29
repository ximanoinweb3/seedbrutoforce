using System;
using System.Runtime.Serialization;
using System.Security;

namespace System.Text
{
	// Token: 0x02000A2F RID: 2607
	[Serializable]
	internal sealed class CodePageEncoding : ISerializable, IObjectReference
	{
		// Token: 0x06006635 RID: 26165 RVA: 0x00158764 File Offset: 0x00156964
		internal CodePageEncoding(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.m_codePage = (int)info.GetValue("m_codePage", typeof(int));
			try
			{
				this.m_isReadOnly = (bool)info.GetValue("m_isReadOnly", typeof(bool));
				this.encoderFallback = (EncoderFallback)info.GetValue("encoderFallback", typeof(EncoderFallback));
				this.decoderFallback = (DecoderFallback)info.GetValue("decoderFallback", typeof(DecoderFallback));
			}
			catch (SerializationException)
			{
				this.m_deserializedFromEverett = true;
				this.m_isReadOnly = true;
			}
		}

		// Token: 0x06006636 RID: 26166 RVA: 0x00158828 File Offset: 0x00156A28
		[SecurityCritical]
		public object GetRealObject(StreamingContext context)
		{
			this.realEncoding = Encoding.GetEncoding(this.m_codePage);
			if (!this.m_deserializedFromEverett && !this.m_isReadOnly)
			{
				this.realEncoding = (Encoding)this.realEncoding.Clone();
				this.realEncoding.EncoderFallback = this.encoderFallback;
				this.realEncoding.DecoderFallback = this.decoderFallback;
			}
			return this.realEncoding;
		}

		// Token: 0x06006637 RID: 26167 RVA: 0x00158894 File Offset: 0x00156A94
		[SecurityCritical]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			throw new ArgumentException(Environment.GetResourceString("Arg_ExecutionEngineException"));
		}

		// Token: 0x04002D79 RID: 11641
		[NonSerialized]
		private int m_codePage;

		// Token: 0x04002D7A RID: 11642
		[NonSerialized]
		private bool m_isReadOnly;

		// Token: 0x04002D7B RID: 11643
		[NonSerialized]
		private bool m_deserializedFromEverett;

		// Token: 0x04002D7C RID: 11644
		[NonSerialized]
		private EncoderFallback encoderFallback;

		// Token: 0x04002D7D RID: 11645
		[NonSerialized]
		private DecoderFallback decoderFallback;

		// Token: 0x04002D7E RID: 11646
		[NonSerialized]
		private Encoding realEncoding;

		// Token: 0x02000C77 RID: 3191
		[Serializable]
		internal sealed class Decoder : ISerializable, IObjectReference
		{
			// Token: 0x0600701B RID: 28699 RVA: 0x00181333 File Offset: 0x0017F533
			internal Decoder(SerializationInfo info, StreamingContext context)
			{
				if (info == null)
				{
					throw new ArgumentNullException("info");
				}
				this.realEncoding = (Encoding)info.GetValue("encoding", typeof(Encoding));
			}

			// Token: 0x0600701C RID: 28700 RVA: 0x00181369 File Offset: 0x0017F569
			[SecurityCritical]
			public object GetRealObject(StreamingContext context)
			{
				return this.realEncoding.GetDecoder();
			}

			// Token: 0x0600701D RID: 28701 RVA: 0x00181376 File Offset: 0x0017F576
			[SecurityCritical]
			void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
			{
				throw new ArgumentException(Environment.GetResourceString("Arg_ExecutionEngineException"));
			}

			// Token: 0x040037AD RID: 14253
			[NonSerialized]
			private Encoding realEncoding;
		}
	}
}
