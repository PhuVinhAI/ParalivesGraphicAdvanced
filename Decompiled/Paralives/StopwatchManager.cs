using System;
using System.Diagnostics;
using UnityEngine;

public class StopwatchManager
{
	private static StopwatchTicket[] _currentStopWatchTickets = new StopwatchTicket[0];

	private static int _lastStopWatchID;

	private static bool _shouldUseStopWatch;

	private static bool _shouldUseStopWatchCached;

	public static bool ShouldUseStopwatch
	{
		get
		{
			if (!_shouldUseStopWatchCached)
			{
				_shouldUseStopWatch = Application.isEditor;
				_shouldUseStopWatchCached = true;
			}
			return _shouldUseStopWatch;
		}
	}

	public static int Start(StopwatchSubject stopwatchSubject, bool isAsyncOperation = false)
	{
		if (!ShouldUseStopwatch)
		{
			return -1;
		}
		StopwatchTicket stopwatchTicket = null;
		StopwatchTicket[] currentStopWatchTickets = _currentStopWatchTickets;
		foreach (StopwatchTicket stopwatchTicket2 in currentStopWatchTickets)
		{
			if (!stopwatchTicket2.IsActive)
			{
				stopwatchTicket = stopwatchTicket2;
				break;
			}
		}
		if (stopwatchTicket == null)
		{
			Array.Resize(ref _currentStopWatchTickets, _currentStopWatchTickets.Length + 1);
			stopwatchTicket = new StopwatchTicket();
			_currentStopWatchTickets[_currentStopWatchTickets.Length - 1] = stopwatchTicket;
		}
		stopwatchTicket.ID = ++_lastStopWatchID;
		stopwatchTicket.StopwatchSubject = stopwatchSubject;
		if (stopwatchTicket.Stopwatch == null)
		{
			stopwatchTicket.Stopwatch = new Stopwatch();
		}
		stopwatchTicket.Stopwatch.Start();
		return _lastStopWatchID;
	}

	public static float Stop(int stopwatchIndex)
	{
		if (!ShouldUseStopwatch)
		{
			return 0f;
		}
		StopwatchTicket stopwatchTicket = null;
		StopwatchTicket[] currentStopWatchTickets = _currentStopWatchTickets;
		foreach (StopwatchTicket stopwatchTicket2 in currentStopWatchTickets)
		{
			if (stopwatchTicket2.ID == stopwatchIndex)
			{
				stopwatchTicket = stopwatchTicket2;
				break;
			}
		}
		if (stopwatchTicket == null)
		{
			return 0f;
		}
		stopwatchTicket.Stopwatch.Stop();
		float result = (float)stopwatchTicket.Stopwatch.Elapsed.TotalMilliseconds;
		stopwatchTicket.Recycle();
		return result;
	}
}
