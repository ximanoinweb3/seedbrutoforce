using System;
using System.Runtime.InteropServices;

namespace System.Globalization
{
	// Token: 0x020003A5 RID: 933
	[ComVisible(true)]
	[Serializable]
	public class TaiwanCalendar : Calendar
	{
		// Token: 0x06003053 RID: 12371 RVA: 0x000B9567 File Offset: 0x000B7767
		internal static Calendar GetDefaultInstance()
		{
			if (TaiwanCalendar.s_defaultInstance == null)
			{
				TaiwanCalendar.s_defaultInstance = new TaiwanCalendar();
			}
			return TaiwanCalendar.s_defaultInstance;
		}

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x06003054 RID: 12372 RVA: 0x000B9585 File Offset: 0x000B7785
		[ComVisible(false)]
		public override DateTime MinSupportedDateTime
		{
			get
			{
				return TaiwanCalendar.calendarMinValue;
			}
		}

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x06003055 RID: 12373 RVA: 0x000B958C File Offset: 0x000B778C
		[ComVisible(false)]
		public override DateTime MaxSupportedDateTime
		{
			get
			{
				return DateTime.MaxValue;
			}
		}

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x06003056 RID: 12374 RVA: 0x000B9593 File Offset: 0x000B7793
		[ComVisible(false)]
		public override CalendarAlgorithmType AlgorithmType
		{
			get
			{
				return CalendarAlgorithmType.SolarCalendar;
			}
		}

		// Token: 0x06003057 RID: 12375 RVA: 0x000B9598 File Offset: 0x000B7798
		public TaiwanCalendar()
		{
			try
			{
				new CultureInfo("zh-TW");
			}
			catch (ArgumentException innerException)
			{
				throw new TypeInitializationException(base.GetType().FullName, innerException);
			}
			this.helper = new GregorianCalendarHelper(this, TaiwanCalendar.taiwanEraInfo);
		}

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x06003058 RID: 12376 RVA: 0x000B95EC File Offset: 0x000B77EC
		internal override int ID
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x06003059 RID: 12377 RVA: 0x000B95EF File Offset: 0x000B77EF
		public override DateTime AddMonths(DateTime time, int months)
		{
			return this.helper.AddMonths(time, months);
		}

		// Token: 0x0600305A RID: 12378 RVA: 0x000B95FE File Offset: 0x000B77FE
		public override DateTime AddYears(DateTime time, int years)
		{
			return this.helper.AddYears(time, years);
		}

		// Token: 0x0600305B RID: 12379 RVA: 0x000B960D File Offset: 0x000B780D
		public override int GetDaysInMonth(int year, int month, int era)
		{
			return this.helper.GetDaysInMonth(year, month, era);
		}

		// Token: 0x0600305C RID: 12380 RVA: 0x000B961D File Offset: 0x000B781D
		public override int GetDaysInYear(int year, int era)
		{
			return this.helper.GetDaysInYear(year, era);
		}

		// Token: 0x0600305D RID: 12381 RVA: 0x000B962C File Offset: 0x000B782C
		public override int GetDayOfMonth(DateTime time)
		{
			return this.helper.GetDayOfMonth(time);
		}

		// Token: 0x0600305E RID: 12382 RVA: 0x000B963A File Offset: 0x000B783A
		public override DayOfWeek GetDayOfWeek(DateTime time)
		{
			return this.helper.GetDayOfWeek(time);
		}

		// Token: 0x0600305F RID: 12383 RVA: 0x000B9648 File Offset: 0x000B7848
		public override int GetDayOfYear(DateTime time)
		{
			return this.helper.GetDayOfYear(time);
		}

		// Token: 0x06003060 RID: 12384 RVA: 0x000B9656 File Offset: 0x000B7856
		public override int GetMonthsInYear(int year, int era)
		{
			return this.helper.GetMonthsInYear(year, era);
		}

		// Token: 0x06003061 RID: 12385 RVA: 0x000B9665 File Offset: 0x000B7865
		[ComVisible(false)]
		public override int GetWeekOfYear(DateTime time, CalendarWeekRule rule, DayOfWeek firstDayOfWeek)
		{
			return this.helper.GetWeekOfYear(time, rule, firstDayOfWeek);
		}

		// Token: 0x06003062 RID: 12386 RVA: 0x000B9675 File Offset: 0x000B7875
		public override int GetEra(DateTime time)
		{
			return this.helper.GetEra(time);
		}

		// Token: 0x06003063 RID: 12387 RVA: 0x000B9683 File Offset: 0x000B7883
		public override int GetMonth(DateTime time)
		{
			return this.helper.GetMonth(time);
		}

		// Token: 0x06003064 RID: 12388 RVA: 0x000B9691 File Offset: 0x000B7891
		public override int GetYear(DateTime time)
		{
			return this.helper.GetYear(time);
		}

		// Token: 0x06003065 RID: 12389 RVA: 0x000B969F File Offset: 0x000B789F
		public override bool IsLeapDay(int year, int month, int day, int era)
		{
			return this.helper.IsLeapDay(year, month, day, era);
		}

		// Token: 0x06003066 RID: 12390 RVA: 0x000B96B1 File Offset: 0x000B78B1
		public override bool IsLeapYear(int year, int era)
		{
			return this.helper.IsLeapYear(year, era);
		}

		// Token: 0x06003067 RID: 12391 RVA: 0x000B96C0 File Offset: 0x000B78C0
		[ComVisible(false)]
		public override int GetLeapMonth(int year, int era)
		{
			return this.helper.GetLeapMonth(year, era);
		}

		// Token: 0x06003068 RID: 12392 RVA: 0x000B96CF File Offset: 0x000B78CF
		public override bool IsLeapMonth(int year, int month, int era)
		{
			return this.helper.IsLeapMonth(year, month, era);
		}

		// Token: 0x06003069 RID: 12393 RVA: 0x000B96E0 File Offset: 0x000B78E0
		public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era)
		{
			return this.helper.ToDateTime(year, month, day, hour, minute, second, millisecond, era);
		}

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x0600306A RID: 12394 RVA: 0x000B9705 File Offset: 0x000B7905
		public override int[] Eras
		{
			get
			{
				return this.helper.Eras;
			}
		}

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x0600306B RID: 12395 RVA: 0x000B9712 File Offset: 0x000B7912
		// (set) Token: 0x0600306C RID: 12396 RVA: 0x000B9738 File Offset: 0x000B7938
		public override int TwoDigitYearMax
		{
			get
			{
				if (this.twoDigitYearMax == -1)
				{
					this.twoDigitYearMax = Calendar.GetSystemTwoDigitYearSetting(this.ID, 99);
				}
				return this.twoDigitYearMax;
			}
			set
			{
				base.VerifyWritable();
				if (value < 99 || value > this.helper.MaxYear)
				{
					throw new ArgumentOutOfRangeException("year", string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("ArgumentOutOfRange_Range"), 99, this.helper.MaxYear));
				}
				this.twoDigitYearMax = value;
			}
		}

		// Token: 0x0600306D RID: 12397 RVA: 0x000B979C File Offset: 0x000B799C
		public override int ToFourDigitYear(int year)
		{
			if (year <= 0)
			{
				throw new ArgumentOutOfRangeException("year", Environment.GetResourceString("ArgumentOutOfRange_NeedPosNum"));
			}
			if (year > this.helper.MaxYear)
			{
				throw new ArgumentOutOfRangeException("year", string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("ArgumentOutOfRange_Range"), 1, this.helper.MaxYear));
			}
			return year;
		}

		// Token: 0x04001465 RID: 5221
		internal static EraInfo[] taiwanEraInfo = new EraInfo[]
		{
			new EraInfo(1, 1912, 1, 1, 1911, 1, 8088)
		};

		// Token: 0x04001466 RID: 5222
		internal static volatile Calendar s_defaultInstance;

		// Token: 0x04001467 RID: 5223
		internal GregorianCalendarHelper helper;

		// Token: 0x04001468 RID: 5224
		internal static readonly DateTime calendarMinValue = new DateTime(1912, 1, 1);

		// Token: 0x04001469 RID: 5225
		private const int DEFAULT_TWO_DIGIT_YEAR_MAX = 99;
	}
}
