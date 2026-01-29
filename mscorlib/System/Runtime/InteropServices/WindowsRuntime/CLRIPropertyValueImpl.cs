using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Security;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009D3 RID: 2515
	internal class CLRIPropertyValueImpl : IPropertyValue
	{
		// Token: 0x060063D5 RID: 25557 RVA: 0x00153309 File Offset: 0x00151509
		internal CLRIPropertyValueImpl(PropertyType type, object data)
		{
			this._type = type;
			this._data = data;
		}

		// Token: 0x17001147 RID: 4423
		// (get) Token: 0x060063D6 RID: 25558 RVA: 0x00153320 File Offset: 0x00151520
		private static Tuple<Type, PropertyType>[] NumericScalarTypes
		{
			get
			{
				if (CLRIPropertyValueImpl.s_numericScalarTypes == null)
				{
					Tuple<Type, PropertyType>[] array = new Tuple<Type, PropertyType>[]
					{
						new Tuple<Type, PropertyType>(typeof(byte), PropertyType.UInt8),
						new Tuple<Type, PropertyType>(typeof(short), PropertyType.Int16),
						new Tuple<Type, PropertyType>(typeof(ushort), PropertyType.UInt16),
						new Tuple<Type, PropertyType>(typeof(int), PropertyType.Int32),
						new Tuple<Type, PropertyType>(typeof(uint), PropertyType.UInt32),
						new Tuple<Type, PropertyType>(typeof(long), PropertyType.Int64),
						new Tuple<Type, PropertyType>(typeof(ulong), PropertyType.UInt64),
						new Tuple<Type, PropertyType>(typeof(float), PropertyType.Single),
						new Tuple<Type, PropertyType>(typeof(double), PropertyType.Double)
					};
					CLRIPropertyValueImpl.s_numericScalarTypes = array;
				}
				return CLRIPropertyValueImpl.s_numericScalarTypes;
			}
		}

		// Token: 0x17001148 RID: 4424
		// (get) Token: 0x060063D7 RID: 25559 RVA: 0x001533FC File Offset: 0x001515FC
		public PropertyType Type
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x17001149 RID: 4425
		// (get) Token: 0x060063D8 RID: 25560 RVA: 0x00153404 File Offset: 0x00151604
		public bool IsNumericScalar
		{
			get
			{
				return CLRIPropertyValueImpl.IsNumericScalarImpl(this._type, this._data);
			}
		}

		// Token: 0x060063D9 RID: 25561 RVA: 0x00153417 File Offset: 0x00151617
		public override string ToString()
		{
			if (this._data != null)
			{
				return this._data.ToString();
			}
			return base.ToString();
		}

		// Token: 0x060063DA RID: 25562 RVA: 0x00153433 File Offset: 0x00151633
		public byte GetUInt8()
		{
			return this.CoerceScalarValue<byte>(PropertyType.UInt8);
		}

		// Token: 0x060063DB RID: 25563 RVA: 0x0015343C File Offset: 0x0015163C
		public short GetInt16()
		{
			return this.CoerceScalarValue<short>(PropertyType.Int16);
		}

		// Token: 0x060063DC RID: 25564 RVA: 0x00153445 File Offset: 0x00151645
		public ushort GetUInt16()
		{
			return this.CoerceScalarValue<ushort>(PropertyType.UInt16);
		}

		// Token: 0x060063DD RID: 25565 RVA: 0x0015344E File Offset: 0x0015164E
		public int GetInt32()
		{
			return this.CoerceScalarValue<int>(PropertyType.Int32);
		}

		// Token: 0x060063DE RID: 25566 RVA: 0x00153457 File Offset: 0x00151657
		public uint GetUInt32()
		{
			return this.CoerceScalarValue<uint>(PropertyType.UInt32);
		}

		// Token: 0x060063DF RID: 25567 RVA: 0x00153460 File Offset: 0x00151660
		public long GetInt64()
		{
			return this.CoerceScalarValue<long>(PropertyType.Int64);
		}

		// Token: 0x060063E0 RID: 25568 RVA: 0x00153469 File Offset: 0x00151669
		public ulong GetUInt64()
		{
			return this.CoerceScalarValue<ulong>(PropertyType.UInt64);
		}

		// Token: 0x060063E1 RID: 25569 RVA: 0x00153472 File Offset: 0x00151672
		public float GetSingle()
		{
			return this.CoerceScalarValue<float>(PropertyType.Single);
		}

		// Token: 0x060063E2 RID: 25570 RVA: 0x0015347B File Offset: 0x0015167B
		public double GetDouble()
		{
			return this.CoerceScalarValue<double>(PropertyType.Double);
		}

		// Token: 0x060063E3 RID: 25571 RVA: 0x00153488 File Offset: 0x00151688
		public char GetChar16()
		{
			if (this.Type != PropertyType.Char16)
			{
				throw new InvalidCastException(Environment.GetResourceString("InvalidCast_WinRTIPropertyValueElement", new object[]
				{
					this.Type,
					"Char16"
				}), -2147316576);
			}
			return (char)this._data;
		}

		// Token: 0x060063E4 RID: 25572 RVA: 0x001534DC File Offset: 0x001516DC
		public bool GetBoolean()
		{
			if (this.Type != PropertyType.Boolean)
			{
				throw new InvalidCastException(Environment.GetResourceString("InvalidCast_WinRTIPropertyValueElement", new object[]
				{
					this.Type,
					"Boolean"
				}), -2147316576);
			}
			return (bool)this._data;
		}

		// Token: 0x060063E5 RID: 25573 RVA: 0x0015352F File Offset: 0x0015172F
		public string GetString()
		{
			return this.CoerceScalarValue<string>(PropertyType.String);
		}

		// Token: 0x060063E6 RID: 25574 RVA: 0x0015353C File Offset: 0x0015173C
		public object GetInspectable()
		{
			if (this.Type != PropertyType.Inspectable)
			{
				throw new InvalidCastException(Environment.GetResourceString("InvalidCast_WinRTIPropertyValueElement", new object[]
				{
					this.Type,
					"Inspectable"
				}), -2147316576);
			}
			return this._data;
		}

		// Token: 0x060063E7 RID: 25575 RVA: 0x0015358A File Offset: 0x0015178A
		public Guid GetGuid()
		{
			return this.CoerceScalarValue<Guid>(PropertyType.Guid);
		}

		// Token: 0x060063E8 RID: 25576 RVA: 0x00153594 File Offset: 0x00151794
		public DateTimeOffset GetDateTime()
		{
			if (this.Type != PropertyType.DateTime)
			{
				throw new InvalidCastException(Environment.GetResourceString("InvalidCast_WinRTIPropertyValueElement", new object[]
				{
					this.Type,
					"DateTime"
				}), -2147316576);
			}
			return (DateTimeOffset)this._data;
		}

		// Token: 0x060063E9 RID: 25577 RVA: 0x001535E8 File Offset: 0x001517E8
		public TimeSpan GetTimeSpan()
		{
			if (this.Type != PropertyType.TimeSpan)
			{
				throw new InvalidCastException(Environment.GetResourceString("InvalidCast_WinRTIPropertyValueElement", new object[]
				{
					this.Type,
					"TimeSpan"
				}), -2147316576);
			}
			return (TimeSpan)this._data;
		}

		// Token: 0x060063EA RID: 25578 RVA: 0x0015363C File Offset: 0x0015183C
		[SecuritySafeCritical]
		public Point GetPoint()
		{
			if (this.Type != PropertyType.Point)
			{
				throw new InvalidCastException(Environment.GetResourceString("InvalidCast_WinRTIPropertyValueElement", new object[]
				{
					this.Type,
					"Point"
				}), -2147316576);
			}
			return this.Unbox<Point>(IReferenceFactory.s_pointType);
		}

		// Token: 0x060063EB RID: 25579 RVA: 0x00153690 File Offset: 0x00151890
		[SecuritySafeCritical]
		public Size GetSize()
		{
			if (this.Type != PropertyType.Size)
			{
				throw new InvalidCastException(Environment.GetResourceString("InvalidCast_WinRTIPropertyValueElement", new object[]
				{
					this.Type,
					"Size"
				}), -2147316576);
			}
			return this.Unbox<Size>(IReferenceFactory.s_sizeType);
		}

		// Token: 0x060063EC RID: 25580 RVA: 0x001536E4 File Offset: 0x001518E4
		[SecuritySafeCritical]
		public Rect GetRect()
		{
			if (this.Type != PropertyType.Rect)
			{
				throw new InvalidCastException(Environment.GetResourceString("InvalidCast_WinRTIPropertyValueElement", new object[]
				{
					this.Type,
					"Rect"
				}), -2147316576);
			}
			return this.Unbox<Rect>(IReferenceFactory.s_rectType);
		}

		// Token: 0x060063ED RID: 25581 RVA: 0x00153737 File Offset: 0x00151937
		public byte[] GetUInt8Array()
		{
			return this.CoerceArrayValue<byte>(PropertyType.UInt8Array);
		}

		// Token: 0x060063EE RID: 25582 RVA: 0x00153744 File Offset: 0x00151944
		public short[] GetInt16Array()
		{
			return this.CoerceArrayValue<short>(PropertyType.Int16Array);
		}

		// Token: 0x060063EF RID: 25583 RVA: 0x00153751 File Offset: 0x00151951
		public ushort[] GetUInt16Array()
		{
			return this.CoerceArrayValue<ushort>(PropertyType.UInt16Array);
		}

		// Token: 0x060063F0 RID: 25584 RVA: 0x0015375E File Offset: 0x0015195E
		public int[] GetInt32Array()
		{
			return this.CoerceArrayValue<int>(PropertyType.Int32Array);
		}

		// Token: 0x060063F1 RID: 25585 RVA: 0x0015376B File Offset: 0x0015196B
		public uint[] GetUInt32Array()
		{
			return this.CoerceArrayValue<uint>(PropertyType.UInt32Array);
		}

		// Token: 0x060063F2 RID: 25586 RVA: 0x00153778 File Offset: 0x00151978
		public long[] GetInt64Array()
		{
			return this.CoerceArrayValue<long>(PropertyType.Int64Array);
		}

		// Token: 0x060063F3 RID: 25587 RVA: 0x00153785 File Offset: 0x00151985
		public ulong[] GetUInt64Array()
		{
			return this.CoerceArrayValue<ulong>(PropertyType.UInt64Array);
		}

		// Token: 0x060063F4 RID: 25588 RVA: 0x00153792 File Offset: 0x00151992
		public float[] GetSingleArray()
		{
			return this.CoerceArrayValue<float>(PropertyType.SingleArray);
		}

		// Token: 0x060063F5 RID: 25589 RVA: 0x0015379F File Offset: 0x0015199F
		public double[] GetDoubleArray()
		{
			return this.CoerceArrayValue<double>(PropertyType.DoubleArray);
		}

		// Token: 0x060063F6 RID: 25590 RVA: 0x001537AC File Offset: 0x001519AC
		public char[] GetChar16Array()
		{
			if (this.Type != PropertyType.Char16Array)
			{
				throw new InvalidCastException(Environment.GetResourceString("InvalidCast_WinRTIPropertyValueElement", new object[]
				{
					this.Type,
					"Char16[]"
				}), -2147316576);
			}
			return (char[])this._data;
		}

		// Token: 0x060063F7 RID: 25591 RVA: 0x00153804 File Offset: 0x00151A04
		public bool[] GetBooleanArray()
		{
			if (this.Type != PropertyType.BooleanArray)
			{
				throw new InvalidCastException(Environment.GetResourceString("InvalidCast_WinRTIPropertyValueElement", new object[]
				{
					this.Type,
					"Boolean[]"
				}), -2147316576);
			}
			return (bool[])this._data;
		}

		// Token: 0x060063F8 RID: 25592 RVA: 0x0015385A File Offset: 0x00151A5A
		public string[] GetStringArray()
		{
			return this.CoerceArrayValue<string>(PropertyType.StringArray);
		}

		// Token: 0x060063F9 RID: 25593 RVA: 0x00153868 File Offset: 0x00151A68
		public object[] GetInspectableArray()
		{
			if (this.Type != PropertyType.InspectableArray)
			{
				throw new InvalidCastException(Environment.GetResourceString("InvalidCast_WinRTIPropertyValueElement", new object[]
				{
					this.Type,
					"Inspectable[]"
				}), -2147316576);
			}
			return (object[])this._data;
		}

		// Token: 0x060063FA RID: 25594 RVA: 0x001538BE File Offset: 0x00151ABE
		public Guid[] GetGuidArray()
		{
			return this.CoerceArrayValue<Guid>(PropertyType.GuidArray);
		}

		// Token: 0x060063FB RID: 25595 RVA: 0x001538CC File Offset: 0x00151ACC
		public DateTimeOffset[] GetDateTimeArray()
		{
			if (this.Type != PropertyType.DateTimeArray)
			{
				throw new InvalidCastException(Environment.GetResourceString("InvalidCast_WinRTIPropertyValueElement", new object[]
				{
					this.Type,
					"DateTimeOffset[]"
				}), -2147316576);
			}
			return (DateTimeOffset[])this._data;
		}

		// Token: 0x060063FC RID: 25596 RVA: 0x00153924 File Offset: 0x00151B24
		public TimeSpan[] GetTimeSpanArray()
		{
			if (this.Type != PropertyType.TimeSpanArray)
			{
				throw new InvalidCastException(Environment.GetResourceString("InvalidCast_WinRTIPropertyValueElement", new object[]
				{
					this.Type,
					"TimeSpan[]"
				}), -2147316576);
			}
			return (TimeSpan[])this._data;
		}

		// Token: 0x060063FD RID: 25597 RVA: 0x0015397C File Offset: 0x00151B7C
		[SecuritySafeCritical]
		public Point[] GetPointArray()
		{
			if (this.Type != PropertyType.PointArray)
			{
				throw new InvalidCastException(Environment.GetResourceString("InvalidCast_WinRTIPropertyValueElement", new object[]
				{
					this.Type,
					"Point[]"
				}), -2147316576);
			}
			return this.UnboxArray<Point>(IReferenceFactory.s_pointType);
		}

		// Token: 0x060063FE RID: 25598 RVA: 0x001539D4 File Offset: 0x00151BD4
		[SecuritySafeCritical]
		public Size[] GetSizeArray()
		{
			if (this.Type != PropertyType.SizeArray)
			{
				throw new InvalidCastException(Environment.GetResourceString("InvalidCast_WinRTIPropertyValueElement", new object[]
				{
					this.Type,
					"Size[]"
				}), -2147316576);
			}
			return this.UnboxArray<Size>(IReferenceFactory.s_sizeType);
		}

		// Token: 0x060063FF RID: 25599 RVA: 0x00153A2C File Offset: 0x00151C2C
		[SecuritySafeCritical]
		public Rect[] GetRectArray()
		{
			if (this.Type != PropertyType.RectArray)
			{
				throw new InvalidCastException(Environment.GetResourceString("InvalidCast_WinRTIPropertyValueElement", new object[]
				{
					this.Type,
					"Rect[]"
				}), -2147316576);
			}
			return this.UnboxArray<Rect>(IReferenceFactory.s_rectType);
		}

		// Token: 0x06006400 RID: 25600 RVA: 0x00153A84 File Offset: 0x00151C84
		private T[] CoerceArrayValue<T>(PropertyType unboxType)
		{
			if (this.Type == unboxType)
			{
				return (!!0[])this._data;
			}
			Array array = this._data as Array;
			if (array == null)
			{
				throw new InvalidCastException(Environment.GetResourceString("InvalidCast_WinRTIPropertyValueElement", new object[]
				{
					this.Type,
					typeof(!!0).MakeArrayType().Name
				}), -2147316576);
			}
			PropertyType type = this.Type - 1024;
			T[] array2 = new !!0[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				try
				{
					array2[i] = CLRIPropertyValueImpl.CoerceScalarValue<T>(type, array.GetValue(i));
				}
				catch (InvalidCastException ex)
				{
					Exception ex2 = new InvalidCastException(Environment.GetResourceString("InvalidCast_WinRTIPropertyValueArrayCoersion", new object[]
					{
						this.Type,
						typeof(!!0).MakeArrayType().Name,
						i,
						ex.Message
					}), ex);
					ex2.SetErrorCode(ex._HResult);
					throw ex2;
				}
			}
			return array2;
		}

		// Token: 0x06006401 RID: 25601 RVA: 0x00153BB0 File Offset: 0x00151DB0
		private T CoerceScalarValue<T>(PropertyType unboxType)
		{
			if (this.Type == unboxType)
			{
				return (!!0)((object)this._data);
			}
			return CLRIPropertyValueImpl.CoerceScalarValue<T>(this.Type, this._data);
		}

		// Token: 0x06006402 RID: 25602 RVA: 0x00153BD8 File Offset: 0x00151DD8
		private static T CoerceScalarValue<T>(PropertyType type, object value)
		{
			if (!CLRIPropertyValueImpl.IsCoercable(type, value) && type != PropertyType.Inspectable)
			{
				throw new InvalidCastException(Environment.GetResourceString("InvalidCast_WinRTIPropertyValueElement", new object[]
				{
					type,
					typeof(!!0).Name
				}), -2147316576);
			}
			try
			{
				if (type == PropertyType.String && typeof(!!0) == typeof(Guid))
				{
					return (!!0)((object)Guid.Parse((string)value));
				}
				if (type == PropertyType.Guid && typeof(!!0) == typeof(string))
				{
					return (!!0)((object)((Guid)value).ToString("D", CultureInfo.InvariantCulture));
				}
				foreach (Tuple<Type, PropertyType> tuple in CLRIPropertyValueImpl.NumericScalarTypes)
				{
					if (tuple.Item1 == typeof(!!0))
					{
						return (!!0)((object)Convert.ChangeType(value, typeof(!!0), CultureInfo.InvariantCulture));
					}
				}
			}
			catch (FormatException)
			{
				throw new InvalidCastException(Environment.GetResourceString("InvalidCast_WinRTIPropertyValueElement", new object[]
				{
					type,
					typeof(!!0).Name
				}), -2147316576);
			}
			catch (InvalidCastException)
			{
				throw new InvalidCastException(Environment.GetResourceString("InvalidCast_WinRTIPropertyValueElement", new object[]
				{
					type,
					typeof(!!0).Name
				}), -2147316576);
			}
			catch (OverflowException)
			{
				throw new InvalidCastException(Environment.GetResourceString("InvalidCast_WinRTIPropertyValueCoersion", new object[]
				{
					type,
					value,
					typeof(!!0).Name
				}), -2147352566);
			}
			IPropertyValue propertyValue = value as IPropertyValue;
			if (type == PropertyType.Inspectable && propertyValue != null)
			{
				if (typeof(!!0) == typeof(byte))
				{
					return (!!0)((object)propertyValue.GetUInt8());
				}
				if (typeof(!!0) == typeof(short))
				{
					return (!!0)((object)propertyValue.GetInt16());
				}
				if (typeof(!!0) == typeof(ushort))
				{
					return (!!0)((object)propertyValue.GetUInt16());
				}
				if (typeof(!!0) == typeof(int))
				{
					return (!!0)((object)propertyValue.GetUInt32());
				}
				if (typeof(!!0) == typeof(uint))
				{
					return (!!0)((object)propertyValue.GetUInt32());
				}
				if (typeof(!!0) == typeof(long))
				{
					return (!!0)((object)propertyValue.GetInt64());
				}
				if (typeof(!!0) == typeof(ulong))
				{
					return (!!0)((object)propertyValue.GetUInt64());
				}
				if (typeof(!!0) == typeof(float))
				{
					return (!!0)((object)propertyValue.GetSingle());
				}
				if (typeof(!!0) == typeof(double))
				{
					return (!!0)((object)propertyValue.GetDouble());
				}
			}
			throw new InvalidCastException(Environment.GetResourceString("InvalidCast_WinRTIPropertyValueElement", new object[]
			{
				type,
				typeof(!!0).Name
			}), -2147316576);
		}

		// Token: 0x06006403 RID: 25603 RVA: 0x00153FAC File Offset: 0x001521AC
		private static bool IsCoercable(PropertyType type, object data)
		{
			return type == PropertyType.Guid || type == PropertyType.String || CLRIPropertyValueImpl.IsNumericScalarImpl(type, data);
		}

		// Token: 0x06006404 RID: 25604 RVA: 0x00153FC4 File Offset: 0x001521C4
		private static bool IsNumericScalarImpl(PropertyType type, object data)
		{
			if (data.GetType().IsEnum)
			{
				return true;
			}
			foreach (Tuple<Type, PropertyType> tuple in CLRIPropertyValueImpl.NumericScalarTypes)
			{
				if (tuple.Item2 == type)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06006405 RID: 25605 RVA: 0x00154004 File Offset: 0x00152204
		[SecurityCritical]
		private unsafe T Unbox<T>(Type expectedBoxedType) where T : struct
		{
			if (this._data.GetType() != expectedBoxedType)
			{
				throw new InvalidCastException(Environment.GetResourceString("InvalidCast_WinRTIPropertyValueElement", new object[]
				{
					this._data.GetType(),
					expectedBoxedType.Name
				}), -2147316576);
			}
			T t = Activator.CreateInstance<T>();
			fixed (byte* ptr = &JitHelpers.GetPinningHelper(this._data).m_data)
			{
				byte* src = ptr;
				byte* dest = (byte*)((void*)JitHelpers.UnsafeCastToStackPointer<T>(ref t));
				Buffer.Memcpy(dest, src, Marshal.SizeOf<T>(t));
			}
			return t;
		}

		// Token: 0x06006406 RID: 25606 RVA: 0x00154090 File Offset: 0x00152290
		[SecurityCritical]
		private unsafe T[] UnboxArray<T>(Type expectedArrayElementType) where T : struct
		{
			Array array = this._data as Array;
			if (array == null || this._data.GetType().GetElementType() != expectedArrayElementType)
			{
				throw new InvalidCastException(Environment.GetResourceString("InvalidCast_WinRTIPropertyValueElement", new object[]
				{
					this._data.GetType(),
					expectedArrayElementType.MakeArrayType().Name
				}), -2147316576);
			}
			T[] array2 = new !!0[array.Length];
			if (array2.Length != 0)
			{
				fixed (byte* ptr = &JitHelpers.GetPinningHelper(array).m_data)
				{
					byte* ptr2 = ptr;
					fixed (byte* ptr3 = &JitHelpers.GetPinningHelper(array2).m_data)
					{
						byte* ptr4 = ptr3;
						byte* src = (byte*)((void*)Marshal.UnsafeAddrOfPinnedArrayElement(array, 0));
						byte* dest = (byte*)((void*)Marshal.UnsafeAddrOfPinnedArrayElement<T>(array2, 0));
						Buffer.Memcpy(dest, src, checked(Marshal.SizeOf(typeof(!!0)) * array2.Length));
					}
				}
			}
			return array2;
		}

		// Token: 0x04002C76 RID: 11382
		private PropertyType _type;

		// Token: 0x04002C77 RID: 11383
		private object _data;

		// Token: 0x04002C78 RID: 11384
		private static volatile Tuple<Type, PropertyType>[] s_numericScalarTypes;
	}
}
