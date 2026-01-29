using System;
using System.Text;

namespace System.IO
{
	// Token: 0x0200019F RID: 415
	internal class ReadLinesIterator : Iterator<string>
	{
		// Token: 0x06001965 RID: 6501 RVA: 0x00054963 File Offset: 0x00052B63
		private ReadLinesIterator(string path, Encoding encoding, StreamReader reader)
		{
			this._path = path;
			this._encoding = encoding;
			this._reader = reader;
		}

		// Token: 0x06001966 RID: 6502 RVA: 0x00054980 File Offset: 0x00052B80
		public override bool MoveNext()
		{
			if (this._reader != null)
			{
				this.current = this._reader.ReadLine();
				if (this.current != null)
				{
					return true;
				}
				base.Dispose();
			}
			return false;
		}

		// Token: 0x06001967 RID: 6503 RVA: 0x000549AC File Offset: 0x00052BAC
		protected override Iterator<string> Clone()
		{
			return ReadLinesIterator.CreateIterator(this._path, this._encoding, this._reader);
		}

		// Token: 0x06001968 RID: 6504 RVA: 0x000549C8 File Offset: 0x00052BC8
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && this._reader != null)
				{
					this._reader.Dispose();
				}
			}
			finally
			{
				this._reader = null;
				base.Dispose(disposing);
			}
		}

		// Token: 0x06001969 RID: 6505 RVA: 0x00054A0C File Offset: 0x00052C0C
		internal static ReadLinesIterator CreateIterator(string path, Encoding encoding)
		{
			return ReadLinesIterator.CreateIterator(path, encoding, null);
		}

		// Token: 0x0600196A RID: 6506 RVA: 0x00054A16 File Offset: 0x00052C16
		private static ReadLinesIterator CreateIterator(string path, Encoding encoding, StreamReader reader)
		{
			return new ReadLinesIterator(path, encoding, reader ?? new StreamReader(path, encoding));
		}

		// Token: 0x040008EC RID: 2284
		private readonly string _path;

		// Token: 0x040008ED RID: 2285
		private readonly Encoding _encoding;

		// Token: 0x040008EE RID: 2286
		private StreamReader _reader;
	}
}
