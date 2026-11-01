using System;

namespace Pea.Util.Statistics
{
	public interface IStatisticsArray
	{
		int Length { get; }
		RunningVariance[] StatisticVariables { get; }

		RunningVariance this[int index] { get; set;}

		void Add(ReadOnlySpan<double> values);
		void Remove(ReadOnlySpan<double> values);
	}
}